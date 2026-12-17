import { readFile, writeFile, mkdir } from 'node:fs/promises';
import { basename, dirname, resolve } from 'node:path';
import { pathToFileURL } from 'node:url';

const [dependencyEntry, cachePath, reportPath = 'Logs/objection-nli.json', checksPath] = process.argv.slice(2);
if (!dependencyEntry || !cachePath) {
  throw new Error('Pass the Transformers.js entry file, a model cache path, and optionally a report path.');
}
const { env, pipeline, AutoTokenizer, AutoModelForSequenceClassification } =
  await import(pathToFileURL(resolve(dependencyEntry)));
env.cacheDir = resolve(cachePath);
const model = 'Xenova/DeBERTa-v3-base-mnli-fever-anli';
const opts = { dtype: 'q8', device: 'cpu', revision: '72a1ce8' };

const hypotheses = {
  direct: 'The reply provides a practical measure or a reason that addresses the specific problem raised in the objection.',
  partial: 'The reply acknowledges the specific problem but leaves it unresolved or offers only a vague promise.',
  unrelated: 'The reply ignores, repeats, or worsens the specific problem raised in the objection.',
};
const labels = Object.entries(hypotheses);
const checks = checksPath ? JSON.parse((await readFile(resolve(checksPath), 'utf8')).replace(/^\uFEFF/, '')) : null;
const classifier = checks ? await AutoModelForSequenceClassification.from_pretrained(model, opts) :
  await pipeline('zero-shot-classification', model, opts);
const suites = [];
try {
  const tokenizer = checks ? await AutoTokenizer.from_pretrained(model, opts) : null;
  const entailment = checks ? Object.entries(classifier.config.id2label)
    .find(([, label]) => label.toLowerCase() === 'entailment')?.[0] : null;
  if (checks && entailment == null) throw new Error('Model has no entailment label.');
  for (const fixture of ['objection-entailment-holdout.json', 'objection-entailment-transfer.json']) {
    const cases = JSON.parse((await readFile(new URL(fixture, import.meta.url), 'utf8')).replace(/^\uFEFF/, ''));
    const items = [];
    for (const sample of cases) {
      if (checks) {
        const claim = checks[sample.id];
        if (!claim) throw new Error('Missing outcome statement for ' + sample.id);
        const { logits } = await classifier(tokenizer(sample.reply, { text_pair: claim, truncation: true }));
        const values = Array.from(logits.data);
        const peak = Math.max(...values);
        const weights = values.map(value => Math.exp(value - peak));
        const confidence = weights[entailment] / weights.reduce((sum, weight) => sum + weight, 0);
        const actual = confidence >= 0.8 ? 'direct' : 'unconfirmed';
        items.push({ ...sample, claim, actual, confidence });
        console.log(fixture, sample.id, sample.expected, actual, confidence.toFixed(3));
        continue;
      }
      const context = 'Objection: ' + sample.objection + '\nReply: ' + sample.reply;
      const result = await classifier(context, labels.map(([, text]) => text), { hypothesis_template: '{}' });
      const scores = Object.fromEntries(result.labels.map((label, i) =>
        [labels.find(([, text]) => text === label)[0], result.scores[i]]));
      const actual = labels.find(([, text]) => text === result.labels[0])[0];
      items.push({ ...sample, actual, scores });
      console.log(fixture, sample.id, sample.expected, actual);
    }
    suites.push({
      fixture, total: items.length,
      correct: items.filter(item => checks ?
        (item.actual === 'direct') === (item.expected === 'direct') : item.actual === item.expected).length,
      falseAccepts: items.filter(item => item.actual === 'direct' && item.expected !== 'direct').length,
      missedDirect: items.filter(item => item.actual !== 'direct' && item.expected === 'direct').length,
      items,
    });
  }
} finally {
  await classifier.dispose();
}
const output = resolve(reportPath);
await mkdir(dirname(output), { recursive: true });
await writeFile(output, JSON.stringify({
  model, revision: '72a1ce8',
  mode: checks ? 'Authored outcome check with binary decision' : 'Broad three-label classification',
  ...(checks ? { threshold: 0.8 } : { hypotheses }),
  scope: 'Verifier only. Objection and reply are supplied as exact excerpts.',
  suites,
}, null, 2) + '\n');
for (const { fixture, total, correct, falseAccepts, missedDirect } of suites) {
  console.log(basename(fixture), { total, correct, falseAccepts, missedDirect });
}
