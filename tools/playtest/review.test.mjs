import assert from 'node:assert/strict';
import { execFileSync } from 'node:child_process';
import { mkdtemp, rm, writeFile } from 'node:fs/promises';
import { tmpdir } from 'node:os';
import { join } from 'node:path';
import test from 'node:test';
import { fileURLToPath } from 'node:url';
import { reviewWithOpenAi } from './openai-review.mjs';
import { summarizeTrace } from './trace.mjs';

function sampleTrace() {
  return {
    schemaVersion: 1, durationMs: 1530, truncated: false,
    events: [
      { action: 'MenuOpened', elapsedMs: 180 },
      { action: 'VillageOpened', elapsedMs: 540 },
      { action: 'MovementInputStarted', elapsedMs: 600 },
      { action: 'MiraInRange', elapsedMs: 780 },
      { action: 'MiraInteracted', elapsedMs: 950 },
      { action: 'LearningOpened', elapsedMs: 1220 },
      { action: 'VillageOpened', elapsedMs: 1500 },
    ],
  };
}

function responseWith(content) {
  return new Response(JSON.stringify({
    status: 'completed', output: [{ type: 'message', content: [content] }],
  }));
}

test('computes checkpoint timing for each visit and drops unrelated trace fields', () => {
  const trace = sampleTrace();
  trace.playerEmail = 'ignore-me';
  trace.events[2].rawInput = 'ignore-me';
  const evidence = summarizeTrace(trace);

  assert.deepEqual(evidence.visits, [
    {
      entryEventId: 2,
      checkpoints: {
        MovementInputStarted: { eventId: 3, sinceEntryMs: 60 },
        MiraInRange: { eventId: 4, sinceEntryMs: 240 },
        MiraInteracted: { eventId: 5, sinceEntryMs: 410 },
        LearningOpened: { eventId: 6, sinceEntryMs: 680 },
      },
    },
    { entryEventId: 7, checkpoints: {} },
  ]);
  assert.ok(!JSON.stringify(evidence).includes('ignore-me'));
});

test('rejects an empty trace, unsupported event types and non-monotonic timestamps', () => {
  const trace = sampleTrace();
  assert.throws(() => summarizeTrace({ ...trace, events: [] }), /1–200 events/);
  trace.events[1].action = 'FreeText';
  assert.throws(() => summarizeTrace(trace), /position 2/);
  trace.events[1] = { action: 'VillageOpened', elapsedMs: 40 };
  assert.throws(() => summarizeTrace(trace), /position 2/);
});

test('requests structured output and accepts recommendations grounded in the trace', async () => {
  const evidence = summarizeTrace(sampleTrace());
  const review = {
    summary: 'Bản ghi mẫu.',
    findings: [{
      priority: 'verify', evidenceIds: [2, 6], observation: 'Có hai mốc vào làng và mở Learning.',
      suggestion: 'Lặp lại luồng trên Android.', verification: 'Ghi và so sánh mốc tương ứng.',
    }],
  };

  const result = await reviewWithOpenAi(evidence, {
    apiKey: 'dummy', model: 'test-model',
    request: async (url, options) => {
      assert.equal(url, 'https://api.openai.com/v1/responses');
      const body = JSON.parse(options.body);
      assert.equal(body.store, false);
      assert.equal(body.model, 'test-model');
      assert.equal(body.text.format.strict, true);
      assert.deepEqual(JSON.parse(body.input), evidence);
      return responseWith({ type: 'output_text', text: JSON.stringify(review) });
    },
  });
  assert.deepEqual(result, review);
});

test('does not present a refusal or ungrounded AI response as a review', async () => {
  const evidence = summarizeTrace(sampleTrace());
  const findings = [{
    priority: 'verify', evidenceIds: [999], observation: 'invalid', suggestion: 'test', verification: 'test',
  }];
  const options = { apiKey: 'dummy', model: 'test-model' };

  await assert.rejects(reviewWithOpenAi(evidence, {
    ...options, request: async () => responseWith({ type: 'refusal' }),
  }), /declined/);
  await assert.rejects(reviewWithOpenAi(evidence, {
    ...options, request: async () => responseWith({
      type: 'output_text', text: JSON.stringify({ summary: 'invalid', findings }),
    }),
  }), /outside this playtest/);
});

test('local CLI reports evidence when AI is off or configured without a key', async () => {
  const folder = await mkdtemp(join(tmpdir(), 'english-adventure-playtest-'));
  try {
    const path = join(folder, 'session.json');
    await writeFile(path, JSON.stringify(sampleTrace()));
    const cli = fileURLToPath(new URL('review.mjs', import.meta.url));
    const env = { ...process.env };
    delete env.OPENAI_API_KEY;

    const local = JSON.parse(execFileSync(process.execPath, [cli, path], { env, encoding: 'utf8' }));
    assert.equal(local.evidence.events.length, 7);
    assert.equal(local.ai, undefined);
    assert.throws(() => execFileSync(process.execPath, [cli, path, '--ai'], { env, encoding: 'utf8' }), (error) => {
      assert.equal(error.status, 1);
      const report = JSON.parse(error.stdout);
      assert.deepEqual(report.evidence, local.evidence);
      assert.match(report.ai.error, /OPENAI_API_KEY/);
      return true;
    });
  } finally {
    await rm(folder, { recursive: true, force: true });
  }
});
