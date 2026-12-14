import { readFile, stat } from 'node:fs/promises';
import { parseArgs } from 'node:util';
import { reviewWithOpenAi } from './openai-review.mjs';
import { summarizeTrace } from './trace.mjs';

try {
  const { values, positionals } = parseArgs({
    allowPositionals: true,
    options: { ai: { type: 'boolean' } },
  });
  if (positionals.length !== 1) {
    throw new Error('Usage: node tools/playtest/review.mjs <session.json> [--ai]');
  }

  const [path] = positionals;
  const file = await stat(path);
  if (!file.isFile() || file.size > 128 * 1024) throw new Error('Expected a playtest JSON file up to 128 KiB.');

  const evidence = summarizeTrace(JSON.parse(await readFile(path, 'utf8')));
  const report = { evidence };
  if (values.ai) {
    const model = process.env.OPENAI_PLAYTEST_MODEL || 'gpt-5.4-mini';
    try {
      const review = await reviewWithOpenAi(evidence, { apiKey: process.env.OPENAI_API_KEY, model });
      report.ai = { model, review };
    } catch (error) {
      report.ai = { model, error: error.message };
      process.exitCode = 1;
    }
  }
  console.log(JSON.stringify(report, null, 2));
} catch (error) {
  console.error(error.message);
  process.exitCode = 1;
}
