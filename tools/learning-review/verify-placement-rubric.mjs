import { readFile, writeFile, mkdir, mkdtemp, rm } from 'node:fs/promises';
import { execFile } from 'node:child_process';
import { resolve, join, dirname, basename } from 'node:path';
import { tmpdir } from 'node:os';
import { promisify } from 'node:util';

const root = new URL('../../', import.meta.url);
const read = async relative => (await readFile(new URL(relative, root), 'utf8')).replace(/^\uFEFF/, '');
const code = await read('Assets/_Project/Scripts/Game/RequiredIdeas.cs');
const reviewer = await read('Assets/_Project/Scripts/Game/LocalSpeechReview.cs');
const catalog = JSON.parse(await read('Assets/_Project/Resources/PlacementRubrics.json'));
const sampleFile = process.argv[3] || 'tools/learning-review/placement-rubric-holdout.json';
const samples = JSON.parse(await read(sampleFile));
const options = process.argv[2] ? resolve(process.argv[2]) : resolve('Logs/placement-rubric-holdout.json');
const run = promisify(execFile);
const tool = resolve('tools/.local-speech/llama/llama-cli.exe');
const model = resolve(process.argv[4] || 'tools/.local-speech/models/qwen2.5-1.5b-instruct-q4_k_m.gguf');
const promptCode = code.match(/const string Instruction =([\s\S]+?);\r?\n\r?\n/)[1];
const prompt = [...promptCode.matchAll(/"((?:[^"\\]|\\.)*)"/g)].map(match => JSON.parse('"' + match[1] + '"')).join('');
const grammar = code.match(/Grammar = @"([\s\S]+?)";\r?\n\r?\n/)[1].replaceAll('""', '"');
const temp = await mkdtemp(join(tmpdir(), 'placement-rubric-'));
const items = [];
try {
  const gbnf = join(temp, 'rubric.gbnf');
  const request = join(temp, 'prompt.txt');
  for (const sample of samples) {
    const task = catalog.tasks.find(entry => entry.id === sample.taskId);
    if (task?.criteria.length !== sample.expected.length) throw new Error('Invalid fixture ' + sample.id);
    const rows = task.criteria.map((_, i) => String.raw`"{" ws "\"id\"" ws ":" ws "${i + 1}" ws "," ws "\"status\"" ws ":" ws judgment ws "}"`);
    await writeFile(gbnf, grammar.replace('REQUIRED_ROWS', rows.join(' ws "," ws ')));
    const payload = JSON.stringify({
      task: sample.prompt ?? task.prompt, response: sample.response, criteria: task.criteria.map((idea, index) => (index + 1) + '. ' + idea),
    });
    await writeFile(request, '<|im_start|>system\n'+prompt+'<|im_end|>\n<|im_start|>user\n'+payload+'<|im_end|>\n<|im_start|>assistant\n');
    try {
      const { stdout } = await run(tool, [
        '-m',model,'-f',request,'--grammar-file',gbnf,'-c',reviewer.match(/ReviewContext = (\d+);/)[1],
        '-n',reviewer.match(/RubricTokens = (\d+);/)[1],'-t','4','-ngl','0','--temp','0',
        '--no-conversation','--no-display-prompt','--no-warmup','--no-perf',
      ], {cwd:dirname(tool),windowsHide:true,timeout:150_000,maxBuffer:1024*1024});
      const parsed = JSON.parse(stdout.slice(stdout.indexOf('{'), stdout.lastIndexOf('}') + 1));
      const actual = sample.expected.map((_, index) => {
        const rows = parsed.items.filter(row=>row.id===index+1);
        if (rows.length!==1) return 'unclear';
        const {status,quote}=rows[0];
        if (status==='met'||status==='conflict') {
          const escaped=quote.trim().replace(/[.*+?^${}()|[\]\\]/g,'\\$&');
          const exact=quote.trim().length<=240 && /[\p{L}\p{N}]/u.test(quote) &&
            new RegExp('(?<![\\p{L}\\p{N}])'+escaped+'(?![\\p{L}\\p{N}])','u').test(sample.response);
          return exact ? status : 'unclear';
        }
        return status==='missing' && !quote.trim() ? status : 'unclear';
      });
      items.push({ ...sample, actual, returned: parsed.items });
      console.log(sample.id, actual.join(', '));
    } catch (error) {
      items.push({ ...sample, error: error.message });
      console.log(sample.id, 'error');
    }
  }
} finally {
  await rm(temp,{recursive:true,force:true});
}
const verdict = row => row.includes('conflict')||row.includes('missing') ? 'issue' : row.every(item=>item==='met') ? 'ok' : 'unclear';
const total = items.reduce((count,row)=> count+row.expected.length,0);
const correct = items.reduce((count,row)=> count + row.expected.filter((status,i)=>row.actual?.[i]===status).length,0);
const falseAccepts = items.filter(row=>row.actual && verdict(row.actual)==='ok' && verdict(row.expected)!=='ok').length;
const complete = items.filter(row=>row.actual && row.expected.every((status,i)=>row.actual[i]===status)).length;
await mkdir(dirname(options),{recursive:true});
await writeFile(options,JSON.stringify({
  model: basename(model), total, correct, falseAccepts, complete, count:items.length, items,
},null,2)+'\n');
console.log(correct+'/'+total+' ideas; '+complete+'/'+items.length+' submissions; false accepts '+falseAccepts);
if (items.some(row=>row.error)) process.exitCode=1;
