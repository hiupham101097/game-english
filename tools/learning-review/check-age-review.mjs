import assert from 'node:assert/strict';
import {readFileSync} from 'node:fs';

const root = new URL('../../Assets/_Project/Resources/', import.meta.url);
const {lessons} = JSON.parse(readFileSync(new URL('AgeReview.json', root), 'utf8'));
const required = new Set(['Child','Teen','Adult'].flatMap(age =>
    ['A1','A2','B1','B2','C1','C2'].map(level => age + level)));
const unique = new Set();
for (const {age, level, reading, listening, passage} of lessons) {
    const id = age + level;
    assert(required.delete(id), 'Duplicate or unknown age and level ' + id);
    for (const question of [reading, listening]) {
        const {options, answer, optionNotes, prompt} = question;
        assert.equal(options.length, 3, id);
        assert.equal(new Set(options).size, 3, id);
        assert(options.includes(answer), id);
        assert.equal(optionNotes.length, 3, id);
        for (const text of [...options, ...optionNotes, prompt]) assert(text.trim().length > 0, id);
        for (const text of [prompt, question === reading ? passage : listening.transcript]) {
            assert(text.trim() && !unique.has(text), id + ' repeated or empty text');
            unique.add(text);
        }
    }
    assert.equal(listening.audio, 'Review' + id);
    const wav = readFileSync(new URL('LearningAudio/' + listening.audio + '.wav', root));
    assert.equal(wav.toString('ascii', 0, 4), 'RIFF');
    assert.equal(wav.toString('ascii', 8, 12), 'WAVE');
    assert.equal(wav.readUInt16LE(20), 1);
    assert.equal(wav.readUInt16LE(22), 1);
    assert.equal(wav.readUInt16LE(34), 16);
    assert.equal(wav.toString('ascii', 36, 40), 'data');
    const count = wav.readUInt32LE(40) / 2;
    assert.equal(count * 2 + 44, wav.length);
    const duration = count / wav.readUInt32LE(24);
    let energy = 0;
    for (let i = 0; i < count; i++) energy += wav.readInt16LE(44 + 2 * i) ** 2;
    assert(duration > 1 && duration < 45 && Math.sqrt(energy / count) > 200, id);
}
assert.equal(required.size, 0, 'Incomplete age and level coverage');
console.log('Validated 36 questions, 108 option notes and 18 PCM recordings.');
