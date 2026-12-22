import assert from 'node:assert/strict';
import { readFileSync } from 'node:fs';
import { createHash } from 'node:crypto';

const root = new URL('../../Assets/_Project/Resources/', import.meta.url);
const read = path => readFileSync(new URL(path, root));
const { tasks } = JSON.parse(read('PlacementRubrics.json'));
const { packs } = JSON.parse(read('PlacementThird.json'));
const rubrics = new Map(tasks.map(task => [task.prompt, task]));
assert.equal(rubrics.size, 108);
assert.equal(new Set(tasks.map(task => task.id)).size, 108);
assert.equal(tasks.length, 108);
for (const { prompt, criteria } of tasks) {
    assert(prompt.trim() && criteria.length >= 2 && criteria.length <= 5, prompt);
    assert(criteria.every(c => c.trim()) && new Set(criteria).size === criteria.length, prompt);
}
const seen = new Set();
const audio = new Set();
const required = new Set(['Child', 'Teen', 'Adult'].flatMap(age =>
    ['A1', 'A2', 'B1', 'B2', 'C1', 'C2'].map(level => age + level)));
for (const pack of packs) {
    const { age, level, minimum, maximum, speakingPrompt, writingPrompt } = pack;
    const id = age + level;
    assert(required.delete(id), id);
    assert(minimum > 0 && minimum <= maximum && maximum <= 180, id);
    for (const [part, prompt] of [['speak', speakingPrompt], ['write', writingPrompt]]) {
        assert.equal(rubrics.get(prompt)?.id, [age, level, 3, part].join('-').toLowerCase(), id);
    }
    for (const skill of ['reading', 'listening']) {
        const options = pack[skill + 'Options'];
        assert(options.length === 3 && new Set(options).size === 3, id);
        assert(options.every(o => o.trim()) && options[pack[skill + 'Answer']], id);
    }
    for (const text of [pack.audioScript, pack.listeningPrompt, pack.readingPrompt, speakingPrompt, writingPrompt]) {
        assert(text.trim() && !seen.has(text), id + ' duplicate or blank prompt');
        seen.add(text);
    }
    const wav = read('LearningAudio/Placement' + (age === 'Adult' ? '' : age) + level + '3.wav');
    const hash = createHash('sha256').update(wav).digest('hex');
    assert(!audio.has(hash), id + ' duplicate recording');
    audio.add(hash);
    assert.equal(wav.toString('ascii', 0, 4), 'RIFF');
    assert.equal(wav.toString('ascii', 8, 12), 'WAVE');
    assert.equal(wav.readUInt16LE(20), 1);
    assert.equal(wav.readUInt16LE(22), 1);
    assert.equal(wav.readUInt16LE(34), 16);
    const start = wav.indexOf('data', 36) + 8;
    assert(start >= 44 && wav.readUInt32LE(start - 4) === wav.length - start, id);
    const count = (wav.length - start) / 2;
    const duration = count / wav.readUInt32LE(24);
    let energy = 0;
    for (let i = start; i < wav.length; i += 2) energy += wav.readInt16LE(i) ** 2;
    assert(duration > 1 && duration < 45 && Math.sqrt(energy / count) > 200, id);
}
assert.equal(required.size, 0);
console.log('Validated 108 rubrics, 18 third forms and 18 distinct PCM recordings.');
