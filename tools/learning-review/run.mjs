import { readFile, stat, writeFile } from 'node:fs/promises';
import { parseArgs } from 'node:util';
import { auditBank, draftBank } from './ai.mjs';
import { scoreBank } from './quiz.mjs';

async function readJson(path) {
  const source = await stat(path);
  if (!source.isFile() || source.size > 64 * 1024) throw new Error('Expected a JSON file up to 64 KiB.');
  const contents = await readFile(path, 'utf8');
  return JSON.parse(contents.replace(/^\uFEFF/, ''));
}

const usage = [
  'node tools/learning-review/run.mjs draft <skill> <topic> [--count 3] [--out file.json]',
  'node tools/learning-review/run.mjs audit <bank.json> [--out file.json]',
  'node tools/learning-review/run.mjs score <bank.json> <answers.json> [--out file.json]',
].join('\n');

try {
  const { values, positionals } = parseArgs({
    allowPositionals: true,
    options: { count: { type: 'string' }, out: { type: 'string' }, help: { type: 'boolean' } },
  });

  if (values.help) {
    console.log(usage);
  } else {
    const [command, first, second, ...extra] = positionals;
    if (extra.length || !first || (command !== 'draft' && values.count !== undefined)) throw new Error(usage);
    const ai = { apiKey: process.env.OPENAI_API_KEY, model: process.env.OPENAI_LEARNING_MODEL || 'gpt-5.4-mini' };
    let result;
    if (command === 'draft' && second) {
      result = await draftBank({ skill: first, topic: second, count: Number(values.count ?? 3) }, ai);
    } else if (command === 'audit' && !second) {
      result = await auditBank(await readJson(first), ai);
    } else if (command === 'score' && second) {
      result = scoreBank(await readJson(first), await readJson(second));
    } else {
      throw new Error(usage);
    }

    const json = JSON.stringify(result, null, 2) + '\n';
    if (values.out) await writeFile(values.out, json, { encoding: 'utf8', flag: 'wx' });
    else process.stdout.write(json);
  }
} catch (error) {
  console.error(error.message);
  process.exitCode = 1;
}
