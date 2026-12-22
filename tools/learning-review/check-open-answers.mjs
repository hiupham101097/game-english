import assert from 'node:assert/strict';
import { readFileSync } from 'node:fs';

const root = new URL('../../Assets/_Project/Resources/', import.meta.url);
const key = s => s.normalize('NFC').toLowerCase().replaceAll('’', "'")
    .replace(/[^\p{L}\p{M}\p{N}']+/gu, ' ').trim();
let items = 0, answers = 0;
for (const [file, indices] of [['LibraryDrills', [3, 4]], ['LibraryCourses', [6]]]) {
    const { sets } = JSON.parse(readFileSync(new URL(file + '.json', root), 'utf8'));
    const pending = new Set(['Child', 'Teen', 'Adult'].flatMap(age =>
        ['A1', 'A2', 'B1', 'B2', 'C1', 'C2'].map(level => age + level)));
    for (const set of sets) {
        const id = set.age + set.level;
        assert(pending.delete(id), id);
        for (const i of indices) {
            const { accepted, contrast, model, meaning, note } = set.items[i];
            const { example, original, replacement, reason } = contrast;
            const label = id + '/' + i;
            assert([example, original, replacement, reason, note, meaning, model, ...accepted]
                .every(s => s.trim().length && s.length <= 240), label);
            const keys = new Set(accepted.map(key));
            assert(keys.size >= 3 && keys.size === accepted.length, label);
            assert(keys.has(key(i === 3 ? meaning : model)), label);
            assert(!keys.has(key(example)), label);
            assert(example.includes(original), label);
            assert.equal(key(example.replace(original, replacement)), key(accepted[0]), label);
            items++;
            answers += accepted.length;
        }
    }
    assert.equal(pending.size, 0);
}
console.log(items + ' prompts, ' + answers + ' reference answers, ' + items + ' contrast examples checked.');
