import assert from 'node:assert/strict';
import { readFileSync } from 'node:fs';
const file = new URL('../../Assets/_Project/Resources/GuardianQuests.json', import.meta.url);
const {items} = JSON.parse(readFileSync(file, 'utf8'));
const remaining = new Set(['Forest', 'Dungeon', 'Battlefield'].flatMap(area =>
    ['A1','A2','B1','B2','C1','C2'].map(level => area + level)));
const prompts = new Set();
const speaking = new Set();
for (const item of items) {
    const key = item.region + item.level;
    assert(remaining.delete(key), key);
    assert(item.speaking.trim().length >= 30 && item.speaking.length <= 145, key);
    assert(!speaking.has(item.speaking), key);
    speaking.add(item.speaking);
    assert(item.focus.trim().length > 24, key);
    assert(item.example.trim().length > 18 && /[.!?]$/.test(item.example), key);
    assert(item.firstNote.trim().length > 12, key);
    assert(item.note.trim().length > 12, key);
    for (const list of [item.lines, item.answers, item.others]) {
        assert.equal(list.length, 2, key);
        assert(list.every(s => s.trim().length > 0), key);
    }
    for (let i = 0; i < 2; i++) {
        assert(!prompts.has(item.lines[i]), key);
        prompts.add(item.lines[i]);
        assert.notEqual(item.answers[i].trim().toLowerCase(), item.others[i].trim().toLowerCase(), key);
        assert(Math.max(item.answers[i].length, item.others[i].length) <= 48, key);
    }
}
assert.equal(remaining.size, 0);
console.log(items.length + ' quests, ' + prompts.size + ' unique dialogue turns, ' + speaking.size + ' speaking tasks verified.');
