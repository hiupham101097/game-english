import { access, mkdir, mkdtemp, readFile, rm, writeFile } from 'node:fs/promises';
import { execFile } from 'node:child_process';
import { availableParallelism, tmpdir } from 'node:os';
import { basename, dirname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';
import { promisify } from 'node:util';

const repo = fileURLToPath(new URL('../../', import.meta.url));
const run = promisify(execFile);
const sourcePath = resolve(process.argv[3] || join(repo, 'Assets/_Project/Scripts/Game/LocalSpeechReview.cs'));
const source = await readFile(sourcePath, 'utf8');
const corpus = JSON.parse((await readFile(new URL('./local-tutor-baseline.json', import.meta.url), 'utf8')).replace(/^\uFEFF/, ''));
const output = resolve(process.argv[2] || join(repo, 'Logs/local-tutor-baseline.json'));
const root = join(repo, 'tools/.local-speech');
const exe = join(root, 'llama', 'llama-cli.exe');
const modelName = source.match(/const string LanguageModel = "([^"]+)";/)[1];
const model = join(root, 'models', modelName);
const verdicts = new Set(['ok', 'issue', 'unclear']);
const threads = Math.max(1, Math.min(4, availableParallelism() - 1));

function required(source, pattern) {
  const match = source.match(pattern);
  if (!match) throw new Error('Cannot extract the current Unity tutor contract: ' + pattern);
  return match.slice(1).find(value => value !== undefined);
}

function csharpString(pattern) {
  return [...required(source, pattern).matchAll(/"((?:[^"\\]|\\.)*)"/g)]
    .map(match => JSON.parse('"' + match[1] + '"')).join('');
}

const grammar = required(source, /Grammar = @"([\s\S]*?)";\r?\n\s*private const string Teacher/).replaceAll('""', '"');
const instructions = {
  speaking: csharpString(/const string Teacher =([\s\S]*?);\r?\n\s*private const string Coaching/),
  writing: csharpString(/const string writingTeacher =([\s\S]*?);\r?\n\s*string output/),
};
const coaching = csharpString(/const string Coaching =([\s\S]*?);\r?\n/);
const context = required(source, /const int ReviewContext = (\d+)|\$"-c (\d+) -n \d+/);
const outputTokens = required(source, /const int GrammarTokens = (\d+)|\$"-c \d+ -n (\d+)/);

function readVerdict(stdout) {
  const start = stdout.indexOf('{');
  const end = stdout.lastIndexOf('}');
  if (start < 0 || end < start) throw new Error('Tutor output has no complete JSON object.');
  const result = JSON.parse(stdout.slice(start, end + 1));
  if (!verdicts.has(result.syntax) || !verdicts.has(result.meaning) ||
      !['quote', 'revision', 'reason', 'evidence'].every(field => typeof result[field] === 'string')) {
    throw new Error('Tutor output is missing a verdict or required text field.');
  }
  return result;
}

function evaluate(sample, actual) {
  const expected = sample.expected;
  const syntax = actual.syntax === expected.syntax;
  const meaning = actual.meaning === expected.meaning;
  const evidence = actual.meaning !== 'ok' || (actual.evidence.trim() !== '' && sample.response.includes(actual.evidence));
  let correction = null;
  if (expected.syntax === 'issue') {
    correction = actual.syntax === 'issue' && actual.quote.trim() !== '' && sample.response.includes(actual.quote) &&
      actual.quote.includes(expected.quote) && actual.revision.includes(expected.revision) && actual.rule === expected.rule;
  } else if (actual.syntax === 'issue') {
    correction = false;
  }
  return {
    syntax, meaning, evidence, correction,
    passed: syntax && meaning && evidence && correction !== false,
    wouldAccept: actual.syntax === 'ok' && actual.meaning === 'ok' && evidence,
  };
}

await Promise.all([access(exe), access(model), mkdir(dirname(output), { recursive: true })]);
const tmp = await mkdtemp(join(tmpdir(), 'english-adventure-tutor-bench-'));
const items = [];
try {
  const grammarFile = join(tmp, 'grammar.gbnf');
  await writeFile(grammarFile, grammar);
  for (const sample of corpus) {
    const started = Date.now();
    const input = JSON.stringify({ level: sample.level, task: sample.task, transcript: sample.response })
      .replaceAll('<', '\\u003c').replaceAll('>', '\\u003e');
    const prompt = '<|im_start|>system\n' + instructions[sample.skill] + coaching + '<|im_end|>\n' +
      '<|im_start|>user\n' + input + '<|im_end|>\n<|im_start|>assistant\n';
    const promptFile = join(tmp, 'request.txt');
    await writeFile(promptFile, prompt);

    try {
      const { stdout } = await run(exe, [
        '-m', model, '-f', promptFile, '--grammar-file', grammarFile, '-c', context, '-n', outputTokens,
        '-t', String(threads), '-ngl', '0', '--temp', '0', '--no-conversation', '--no-display-prompt', '--no-warmup', '--no-perf',
      ], { cwd: dirname(exe), windowsHide: true, timeout: 150_000, maxBuffer: 1024 * 1024 });
      const actual = readVerdict(stdout);
      items.push({ ...sample, actual, evaluation: evaluate(sample, actual), elapsedMs: Date.now() - started });
    } catch (error) {
      items.push({ ...sample, error: error.message, elapsedMs: Date.now() - started });
    }
    const item = items.at(-1);
    console.log(sample.id, item.error ? 'error' : item.evaluation.passed ? 'pass' : 'mismatch');
  }
} finally {
  await rm(tmp, { recursive: true, force: true });
}

const count = predicate => items.filter(predicate).length;
const report = {
  engine: basename(exe),
  model: modelName,
  scope: 'Offline language model with the Unity prompts, before C# rules; speaking input is an authored transcript.',
  total: items.length,
  pass: count(item => item.evaluation?.passed),
  modelErrors: count(item => item.error),
  syntaxMatches: count(item => item.evaluation?.syntax),
  meaningMatches: count(item => item.evaluation?.meaning),
  unsupportedEvidence: count(item => item.evaluation?.evidence === false),
  correctionsExpected: count(item => item.expected.syntax === 'issue'),
  correctionsMatched: count(item => item.expected.syntax === 'issue' && item.evaluation?.correction),
  falseAcceptances: count(item => item.evaluation?.wouldAccept &&
    (item.expected.syntax !== 'ok' || item.expected.meaning !== 'ok')),
  items,
};
await writeFile(output, JSON.stringify(report, null, 2) + '\n');
console.log(report.pass + '/' + report.total + ' complete matches. Report: ' + output);
if (report.modelErrors) process.exitCode = 1;
