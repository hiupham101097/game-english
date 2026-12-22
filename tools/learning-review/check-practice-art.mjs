import assert from 'node:assert/strict';
import { readFileSync } from 'node:fs';

const read = path => readFileSync(new URL('../../Assets/_Project/' + path, import.meta.url));
const ui = read('Scripts/Game/FoundationUi.Course.cs').toString();
const subjects = new Map();
for (const group of ['Child', 'Teen', 'Adult', 'Shared']) {
    const match = ui.match(new RegExp(group + 'Art = \\{([^}]+)\\}'));
    assert(match, group);
    const cells = JSON.parse('[' + match[1] + ']');
    assert.equal(cells.length, 9);
    for (const id of cells) {
        assert(!subjects.has(id), id);
        subjects.set(id, group);
    }
    const file = 'Resources/Visuals/' + (group === 'Shared' ? 'LessonScenes' : 'Practice' + group) + '.png';
    const png = read(file);
    assert.equal(png.toString('ascii', 1, 4), 'PNG');
    assert.equal(png.readUInt32BE(16), 1536, file);
    assert.equal(png.readUInt32BE(20), 1024, file);
    assert.match(read(file + '.meta').toString(), /npotScale: 0/);
}
let count = 0;
const used = new Set();
for (const [bank, modes] of [['LibraryDrills', [0, 1, 2, 3, 4]], ['LibraryCourses', [6]]]) {
    const { sets } = JSON.parse(read('Resources/' + bank + '.json'));
    assert.equal(sets.length, 18);
    for (const set of sets) {
        const group = ['Child', 'Teen', 'Adult'].indexOf(set.age);
        assert(group >= 0);
        for (const index of modes) {
            const { illustration, prompt } = set.items[index];
            const owner = subjects.get(illustration);
            assert(owner === set.age || (owner === 'Shared' &&
                Math.floor(([...subjects.keys()].indexOf(illustration) - 27) / 3) === group), prompt);
            if (prompt.includes('máy in')) assert.equal(illustration, 'printer');
            if (prompt.includes('The seeds are ___')) assert.equal(illustration, 'seeds');
            if (prompt.includes('The map is in my bag')) assert.equal(illustration, 'backpack');
            used.add(illustration);
            count++;
        }
    }
}
for (const [subject, group] of subjects)
    if (group !== 'Shared') assert(used.has(subject), subject);
assert.equal(count, 108);
console.log(count + ' practice assignments, 27 new scenes, 4 texture sheets checked.');
