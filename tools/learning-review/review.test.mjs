import assert from 'node:assert/strict';
import { spawnSync } from 'node:child_process';
import { mkdtemp, readFile, rm, writeFile } from 'node:fs/promises';
import { tmpdir } from 'node:os';
import { join } from 'node:path';
import test from 'node:test';
import { fileURLToPath } from 'node:url';
import { approveBank, auditBank, draftBank } from './ai.mjs';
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
  assert.throws(() => scoreBank({ ...bank, status: 'reviewed' }, answers), /identify its reviewer/);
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
      const questions = body.text.format.schema.properties.questions;
      assert.equal(questions.minItems, 1);
      assert.equal(questions.items.properties.options.maxItems, 4);
      assert.equal(Object.hasOwn(questions.items.properties, 'transcript'), false);
      assert.deepEqual(JSON.parse(body.input), { skill: 'reading', topic: 'Giờ mở cửa', count: 1 });
      return mockOutput({ status: 'reviewed', questions: [reading] });
    },
  });
  assert.equal(output.status, 'draft');
  assert.equal(output.questions[0].id, 'q1');
  assert.equal(output.questions[0].skill, 'reading');
  assert.equal(output.questions[0].transcript, null);
  await assert.rejects(draftBank({ skill: 'speaking', topic: 'Chào hỏi', count: 1 }, config), /Skill/);
  await assert.rejects(draftBank({ skill: 'reading', topic: 'Giờ mở cửa', count: 2 }, {
    ...config, request: async () => mockOutput({ questions: [reading] }),
  }), /unexpected number/);
});

test('drafts listening only with a nonempty transcript', async () => {
  const request = { skill: 'listening', topic: 'Thư viện', count: 1 };
  const { id, skill, ...listening } = bank.questions[2];
  const output = await draftBank(request, {
    ...config,
    request: async (_url, options) => {
      const schema = JSON.parse(options.body).text.format.schema;
      assert.equal(schema.properties.questions.items.properties.transcript.type, 'string');
      return mockOutput({ questions: [listening] });
    },
  });
  assert.equal(output.questions[0].transcript, listening.transcript);
  await assert.rejects(draftBank(request, {
    ...config, request: async () => mockOutput({ questions: [{ ...listening, transcript: '' }] }),
  }), /Invalid question/);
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

test('Gemini requests schema-constrained JSON and rejects unfinished replies', async () => {
  const options = { ...config, provider: 'gemini' };
  const items = [verdict('q1', 'unique', 0), verdict('q2', 'unique', 1), verdict('q3', 'unique', 1)];
  const report = await auditBank(bank, {
    ...options,
    request: async (url, request) => {
      assert.equal(url, 'https://generativelanguage.googleapis.com/v1beta/models/fixture-model:generateContent');
      assert.equal(request.headers['x-goog-api-key'], config.apiKey);
      assert.equal(request.headers.Authorization, undefined);
      const body = JSON.parse(request.body);
      assert.equal(body.generationConfig.responseMimeType, 'application/json');
      assert.deepEqual(body.generationConfig.responseJsonSchema.required, ['items']);
      const input = JSON.parse(body.contents[0].parts[0].text);
      assert.ok(input.questions.every((question) => !Object.hasOwn(question, 'correctIndex')));
      return new Response(JSON.stringify({ candidates: [{ finishReason: 'STOP', content: { parts: [
        { text: 'Internal reasoning', thought: true }, { text: JSON.stringify({ items }) },
      ] } }] }));
    },
  });
  assert.equal(report.needsReview, 0);
  await assert.rejects(auditBank(bank, {
    ...options,
    request: async () => new Response(JSON.stringify({ candidates: [{ finishReason: 'MAX_TOKENS' }] })),
  }), /did not complete/);
});

test('Gemini retries a temporary 503 and stops on an authentication error', async () => {
  const statuses = [503, 401];
  await assert.rejects(auditBank(bank, {
    ...config, provider: 'gemini',
    request: async () => new Response(null, { status: statuses.shift() }),
  }), /HTTP 401/);
  assert.deepEqual(statuses, []);
});

test('AI approves only after two blind passes agree with the original and reordered keys', async () => {
  const snapshot = structuredClone(bank);
  const keys = [0, 1, 1];
  let pass = 0;
  let contextPass = false;
  const approved = await approveBank(bank, {
    ...config,
    request: async (_url, options) => {
      const body = JSON.parse(options.body);
      const input = JSON.parse(body.input);
      if (body.text.format.name === 'a1_context_audit') {
        contextPass = true;
        assert.deepEqual(input.questions, bank.questions.slice(1).map(({ id, prompt, skill, transcript }) =>
          ({ id, prompt, skill, transcript })));
        return mockOutput({ items: input.questions.map(({ id }) => verdict(id, 'clear')) });
      }
      const reordered = pass++ === 1;
      assert.deepEqual(input.questions, bank.questions.map(({ id, prompt, skill, options, transcript }) => ({
        id, prompt, skill, transcript, options: reordered ? [...options.slice(1), options[0]] : options,
      })));
      const indexes = reordered ? [2, 0, 0] : keys;
      return mockOutput({ items: input.questions.map((question, i) => verdict(question.id, 'unique', indexes[i])) });
    },
  });
  assert.equal(pass, 2);
  assert.equal(contextPass, true);
  assert.equal(approved.status, 'reviewed');
  assert.equal(approved.approval.status, 'approved');
  assert.equal(approved.reviewer, 'AI (fixture-model)');
  assert.deepEqual(approved.approval.flaggedIds, []);
  assert.deepEqual(approved.questions, bank.questions);
  assert.deepEqual(bank, snapshot);
  assert.deepEqual(scoreBank(approved, answers), {
    ...scoreBank(bank, answers), bankStatus: 'reviewed', provisional: false,
  });
  await assert.rejects(approveBank(approved, config), /requires a draft/);
});

test('AI blocks approval on any disagreement and fails closed on incomplete output', async () => {
  const original = [verdict('q1', 'unique', 0), verdict('q2', 'unique', 1), verdict('q3', 'ambiguous', -1)];
  const reordered = [verdict('q1', 'unique', 0), verdict('q2', 'unique', 0), verdict('q3', 'content-issue', -1)];
  const replies = [original, reordered];
  const result = await approveBank(bank, {
    ...config, request: async () =>
      mockOutput({ items: replies.shift() ?? [verdict('q2', 'clear'), verdict('q3', 'clear')] }),
  });
  assert.equal(result.status, 'draft');
  assert.equal(result.approval.status, 'needs-review');
  assert.deepEqual(result.approval.flaggedIds.sort(), ['q1', 'q3']);
  assert.equal(result.approval.passes.reordered[0].outcome, 'key-conflict');
  assert.equal(scoreBank(result, answers).provisional, true);

  const incomplete = [original, reordered.slice(1)];
  await assert.rejects(approveBank(bank, {
    ...config, request: async () => mockOutput({ items: incomplete.shift() }),
  }), /missing/);
});

test('context audit keeps a bank in draft even when both option passes agree', async () => {
  const replies = [
    [verdict('q1', 'unique', 0), verdict('q2', 'unique', 1), verdict('q3', 'unique', 1)],
    [verdict('q1', 'unique', 2), verdict('q2', 'unique', 0), verdict('q3', 'unique', 0)],
    [verdict('q2', 'ambiguous'), verdict('q3', 'clear')],
  ];
  const result = await approveBank(bank, {
    ...config, request: async () => mockOutput({ items: replies.shift() }),
  });
  assert.equal(result.status, 'draft');
  assert.deepEqual(result.approval.flaggedIds, ['q2']);
  assert.equal(result.approval.passes.context[0].outcome, 'ambiguous');
});

test('CLI scores without a key and reports missing AI configuration', () => {
  const cli = fileURLToPath(new URL('./run.mjs', import.meta.url));
  const env = { ...process.env };
  delete env.OPENAI_API_KEY;
  delete env.GEMINI_API_KEY;
  const run = (...args) => spawnSync(process.execPath, [cli, ...args], { env, encoding: 'utf8' });

  const local = run('score', fileURLToPath(bankPath), fileURLToPath(answersPath));
  assert.equal(local.status, 0);
  assert.deepEqual(JSON.parse(local.stdout), scoreBank(bank, answers));
  const missing = run('audit', fileURLToPath(bankPath));
  assert.equal(missing.status, 1);
  assert.match(missing.stderr, /OPENAI_API_KEY/);
  const approval = run('approve', fileURLToPath(bankPath));
  assert.equal(approval.status, 1);
  assert.equal(approval.stdout, '');
  assert.match(approval.stderr, /OPENAI_API_KEY/);
});

test('CLI drafts, approves and scores files with a simulated API', async (t) => {
  const directory = await mkdtemp(join(tmpdir(), 'english-a1-review-'));
  t.after(() => rm(directory, { recursive: true, force: true }));
  const draftPath = join(directory, 'draft.json');
  const approvedPath = join(directory, 'approved.json');
  const flaggedPath = join(directory, 'flagged.json');
  const choicesPath = join(directory, 'answers.json');
  const cli = fileURLToPath(new URL('./run.mjs', import.meta.url));
  const { id, skill, ...draftQuestion } = bank.questions[0];
  const setup = `
    globalThis.fetch = async (_url, request) => {
      const body = JSON.parse(request.body);
      const payload = body.text.format.name === 'a1_question_draft'
        ? { questions: [${JSON.stringify(draftQuestion)}] }
        : { items: JSON.parse(body.input).questions.map(({ id, options }) => ({
            id,
            verdict: process.env.A1_REVIEW_TEST_FLAG === '1' ? 'ambiguous' : 'unique',
            selectedIndex: process.env.A1_REVIEW_TEST_FLAG === '1' ? -1 : options.indexOf('Thư viện'),
            reason: 'Phản hồi mô phỏng',
          })) };
      return (${mockOutput.toString()})(payload);
    };
  `;
  const mock = 'data:text/javascript;base64,' + Buffer.from(setup).toString('base64');
  const env = { ...process.env, OPENAI_API_KEY: config.apiKey, OPENAI_LEARNING_MODEL: config.model };
  delete env.GEMINI_API_KEY;
  const run = (flag, ...args) => spawnSync(process.execPath, ['--import', mock, cli, ...args], {
    encoding: 'utf8',
    env: { ...env, A1_REVIEW_TEST_FLAG: flag },
  });

  const draft = run('0', 'draft', 'vocabulary', 'Thư viện', '--count', '1', '--out', draftPath);
  assert.equal(draft.status, 0, draft.stderr);
  const approved = run('0', 'approve', draftPath, '--out', approvedPath);
  assert.equal(approved.status, 0, approved.stderr);
  const flagged = run('1', 'approve', draftPath, '--out', flaggedPath);
  assert.equal(flagged.status, 1);
  assert.equal(JSON.parse(await readFile(draftPath, 'utf8')).status, 'draft');
  assert.equal(JSON.parse(await readFile(flaggedPath, 'utf8')).approval.status, 'needs-review');

  await writeFile(choicesPath, JSON.stringify({ q1: 0 }));
  const score = run('0', 'score', approvedPath, choicesPath);
  assert.equal(score.status, 0, score.stderr);
  const report = JSON.parse(score.stdout);
  assert.equal(report.provisional, false);
  assert.equal(report.correct, 1);
});
