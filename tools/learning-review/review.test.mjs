import assert from 'node:assert/strict';
import { spawnSync } from 'node:child_process';
import { readFile } from 'node:fs/promises';
import test from 'node:test';
import { fileURLToPath } from 'node:url';
import { auditBank, draftBank } from './ai.mjs';
import { scoreBank, validateBank } from './quiz.mjs';

const bankPath = new URL('./sample-bank.json', import.meta.url);
const bank = JSON.parse(await readFile(bankPath, 'utf8'));
const answersPath = new URL('./sample-answers.json', import.meta.url);
const answers = JSON.parse(await readFile(answersPath, 'utf8'));
const config = { apiKey: 'fixture-key', model: 'fixture-model' };

function mockOutput(payload) {
  return new Response(JSON.stringify({
    status: 'completed', output: [{ type: 'message', content: [
      { type: 'output_text', text: JSON.stringify(payload) },
    ] }],
  }));
}

function verdict(id, value, selectedIndex) {
  return { id, verdict: value, selectedIndex, reason: 'Nhận xét mẫu.' };
}

test('scores by the declared key and labels draft scores as provisional', () => {
  const report = scoreBank(bank, answers);
  assert.equal(report.correct, 1);
  assert.equal(report.answered, 2);
  assert.equal(report.provisional, true);
  assert.deepEqual(report.items.map(({ outcome }) => outcome), ['correct', 'incorrect', 'unanswered']);
  assert.equal(scoreBank(bank, {}).answered, 0);

  assert.throws(() => scoreBank(bank, { q1: 3 }), /invalid answer/);
  assert.throws(() => scoreBank(bank, { q7: 0 }), /invalid answer/);
  assert.throws(() => scoreBank({ ...bank, status: 'reviewed' }, answers), /human reviewer/);
  assert.equal(scoreBank({ ...bank, status: 'reviewed', reviewer: 'Fixture reviewer' }, answers).provisional, false);
});

test('rejects duplicate options, duplicate prompts and listening without transcript', () => {
  const invalid = structuredClone(bank);
  invalid.questions[0].options = ['A', ' a ', 'C'];
  assert.throws(() => validateBank(invalid), /Invalid question/);
  invalid.questions[0] = { ...bank.questions[0], prompt: bank.questions[1].prompt };
  assert.throws(() => validateBank(invalid), /Duplicate question prompt/);
  invalid.questions[0] = bank.questions[0];
  invalid.questions[2].transcript = null;
  assert.throws(() => validateBank(invalid), /Invalid question/);
});

test('drafts the requested skill and forces the generated bank to remain a draft', async () => {
  const { id, skill, ...reading } = bank.questions[1];
  const output = await draftBank({ skill: 'reading', topic: 'Giờ mở cửa', count: 1 }, {
    ...config,
    request: async (url, options) => {
      assert.equal(url, 'https://api.openai.com/v1/responses');
      const body = JSON.parse(options.body);
      assert.equal(body.store, false);
      assert.equal(body.text.format.strict, true);
      assert.deepEqual(JSON.parse(body.input), { skill: 'reading', topic: 'Giờ mở cửa', count: 1 });
      return mockOutput({ status: 'reviewed', questions: [reading] });
    },
  });
  assert.equal(output.status, 'draft');
  assert.equal(output.questions[0].id, 'q1');
  assert.equal(output.questions[0].skill, 'reading');
  await assert.rejects(draftBank({ skill: 'speaking', topic: 'Chào hỏi', count: 1 }, config), /Skill/);
  await assert.rejects(draftBank({ skill: 'reading', topic: 'Giờ mở cửa', count: 2 }, {
    ...config, request: async () => mockOutput({ questions: [reading] }),
  }), /unexpected number/);
});

test('audit hides the key and reports agreement, disagreement and ambiguity by ID', async () => {
  const snapshot = structuredClone(bank);
  const report = await auditBank(bank, {
    ...config,
    request: async (_url, options) => {
      const { questions } = JSON.parse(JSON.parse(options.body).input);
      assert.ok(questions.every((question) => !Object.hasOwn(question, 'correctIndex') &&
        !Object.hasOwn(question, 'explanation')));
      return mockOutput({ items: [
        verdict('q2', 'unique', 0), verdict('q1', 'unique', 0), verdict('q3', 'ambiguous', -1),
      ] });
    },
  });
  assert.equal(report.status, 'advisory');
  assert.equal(report.needsReview, 2);
  assert.deepEqual(report.items.map(({ outcome }) => outcome), ['agreement', 'key-conflict', 'ambiguous']);
  assert.deepEqual(bank, snapshot);
});

test('audit rejects missing or duplicate IDs and AI refusals', async () => {
  const agreed = [verdict('q1', 'unique', 0), verdict('q2', 'unique', 1), verdict('q3', 'unique', 1)];
  await assert.rejects(auditBank(bank, {
    ...config, request: async () => mockOutput({ items: agreed.slice(0, 2) }),
  }), /missing/);
  await assert.rejects(auditBank(bank, {
    ...config, request: async () => mockOutput({ items: [agreed[0], agreed[0], agreed[1]] }),
  }), /duplicate/);
  await assert.rejects(auditBank(bank, {
    ...config, request: async () => new Response(JSON.stringify({
      status: 'completed', output: [{ type: 'message', content: [{ type: 'refusal' }] }],
    })),
  }), /declined/);
});

test('CLI scores without a key and reports missing AI configuration', () => {
  const cli = fileURLToPath(new URL('./run.mjs', import.meta.url));
  const env = { ...process.env };
  delete env.OPENAI_API_KEY;
  const run = (...args) => spawnSync(process.execPath, [cli, ...args], { env, encoding: 'utf8' });

  const local = run('score', fileURLToPath(bankPath), fileURLToPath(answersPath));
  assert.equal(local.status, 0);
  assert.deepEqual(JSON.parse(local.stdout), scoreBank(bank, answers));
  const missing = run('audit', fileURLToPath(bankPath));
  assert.equal(missing.status, 1);
  assert.match(missing.stderr, /OPENAI_API_KEY/);
});
