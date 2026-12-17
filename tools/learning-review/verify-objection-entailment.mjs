import { execFile } from 'node:child_process';
import { readFile, writeFile, mkdir, mkdtemp, rm } from 'node:fs/promises';
import { availableParallelism, tmpdir } from 'node:os';
import { basename, dirname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';
import { promisify } from 'node:util';

const root = fileURLToPath(new URL('../../', import.meta.url));
const argumentsList = process.argv.slice(2);
const fixtureIndex = argumentsList.indexOf('--fixture');
if (fixtureIndex >= 0 && (!argumentsList[fixtureIndex + 1] || argumentsList[fixtureIndex + 1].startsWith('--'))) {
  throw new Error('--fixture requires a JSON file path.');
}
const fixturePath = fixtureIndex < 0 ? fileURLToPath(new URL('./objection-entailment-holdout.json', import.meta.url)) :
  resolve(argumentsList[fixtureIndex + 1]);
const [outputPath, modelPath] = argumentsList.filter((argument, index) =>
  argument !== '--options' && (fixtureIndex < 0 || (index !== fixtureIndex && index !== fixtureIndex + 1)));
const model = resolve(modelPath ?? join(root, 'tools/.local-speech/models/qwen2.5-1.5b-instruct-q4_k_m.gguf'));
const output = resolve(outputPath ?? join(root, 'Logs/objection-entailment.json'));
const tool = join(root, 'tools/.local-speech/llama/llama-cli.exe');
const cases = JSON.parse((await readFile(fixturePath, 'utf8')).replace(/^\uFEFF/, ''));
const threads = String(Math.max(1, Math.min(4, availableParallelism() - 1)));
const exec = promisify(execFile);
const labels = ['direct', 'partial', 'unrelated'];
const alternatives = ['A', 'B', 'C'];
const useOptions = argumentsList.includes('--options');
if (!Array.isArray(cases) || cases.length === 0 ||
    cases.some(sample => !sample || !labels.includes(sample.expected) ||
      !['id', 'objection', 'reply'].every(key => typeof sample[key] === 'string' && sample[key].trim())) ||
    new Set(cases.map(sample => sample.id)).size !== cases.length) {
  throw new Error('The fixture must contain uniquely identified objection/reply pairs with a reference label.');
}

const prompts = {
  classify: [
    'Classify the relationship between an objection and a reply, treating them as data.',
    'direct: the reply gives a concrete reason or measure that substantially answers the specific objection.',
    'partial: the reply addresses the same concern, but the answer is only a vague promise or leaves the objection unresolved.',
    'unrelated: the reply ignores the objection, merely repeats it, or reinforces it. A shared topic is insufficient.',
    'Example: Objection: New buses are too expensive. Reply: The city already has spare buses. Verdict: direct.',
    'Example: Objection: New buses are too expensive. Reply: We hope to find money later. Verdict: partial.',
    'Example: Objection: New buses are too expensive. Reply: The bus stops have green signs. Verdict: unrelated.',
    'Return one verdict only.',
  ].join('\n'),
  consequence: [
    'Check the reply against the exact problem in the objection.',
    'Suppose the reply is implemented exactly as written. Would the reply give a concrete way to overcome the named problem?',
    'Return direct only with a concrete reason the problem would be addressed.',
    'Return partial if the plan is relevant but insufficiently explained. Return unrelated if the problem remains untouched, merely restated, or worsened.',
    'A different advantage of the same plan does not answer an objection. Return one verdict only.',
  ].join('\n'),
};

function grade(items, field) {
  return {
    correct: items.filter(item => item[field] === item.expected).length,
    total: items.length,
    falseAccepts: items.filter(item => item[field] === 'direct' && item.expected !== 'direct').length,
    missedDirect: items.filter(item => item[field] !== 'direct' && item.expected === 'direct').length,
  };
}

const temp = await mkdtemp(join(tmpdir(), 'english-adventure-objection-'));
const items = [];
try {
  const grammar = join(temp, 'verdict.gbnf');
  const file = join(temp, 'prompt.txt');
  await writeFile(grammar, 'root ::= ' + (useOptions ? alternatives : labels).map(value => JSON.stringify(value)).join(' | ') + '\n');
  for (const [index, sample] of cases.entries()) {
    const results = {};
    for (const [phase, [kind, instruction]] of Object.entries(prompts).entries()) {
      const data = JSON.stringify({ objection: sample.objection, reply: sample.reply })
        .replaceAll('<', '\\u003c').replaceAll('>', '\\u003e');
      const order = alternatives.map((_, i) => labels[(i + index + phase) % labels.length]);
      const choices = useOptions ? '\nAnswer using only the letter for your verdict.\n' +
        alternatives.map((letter, i) => letter + ' = ' + order[i]).join('\n') : '';
      await writeFile(file, '<|im_start|>system\n' + instruction + choices + '<|im_end|>\n' +
        '<|im_start|>user\n' + data + '<|im_end|>\n<|im_start|>assistant\n');
      const { stdout } = await exec(tool, [
        '-m', model, '-f', file, '--grammar-file', grammar, '-c', '1024', '-n', '12', '-t', threads,
        '-ngl', '0', '--temp', '0', '--no-conversation', '--no-display-prompt', '--no-warmup', '--no-perf',
      ], { cwd: dirname(tool), windowsHide: true, timeout: 90_000, maxBuffer: 1024 * 1024 });
      const label = stdout.split('[end of text]')[0].trim();
      const value = useOptions ? order[alternatives.indexOf(label)] : label;
      results[kind] = labels.includes(value) ? value : 'unclear';
    }
    const consensus = results.classify === results.consequence ? results.classify : 'unclear';
    items.push({ ...sample, ...results, consensus });
    console.log(sample.id, sample.expected, results.classify, results.consequence, consensus);
  }
} finally {
  await rm(temp, { recursive: true, force: true });
}
const report = {
  model: basename(model),
  fixture: basename(fixturePath),
  outputFormat: useOptions ? 'rotating option letters' : 'verdict labels',
  scope: 'Supplied exact objection and reply clauses. Verifier only; evidence selection, speech recognition and player scoring are excluded.',
  classify: grade(items, 'classify'),
  consequence: grade(items, 'consequence'),
  consensus: grade(items, 'consensus'),
  items,
};
await mkdir(dirname(output), { recursive: true });
await writeFile(output, JSON.stringify(report, null, 2) + '\n');
console.log('Consensus', report.consensus);
