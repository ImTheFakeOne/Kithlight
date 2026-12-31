// node game/tests/pace.mjs   How often each first companion wins against the Keepers on the road, with a second friend, no items and no training. An even chance is about right for Etta.
import { Battle } from "../src/rules/battle.js"; import { createKith, createTeam } from "../src/rules/kith.js"; import { getSpecies } from "../src/rules/data.js"; import dawdle from "../src/world/dawdle.js";
const N = 200, foes = Object.fromEntries(dawdle.people.filter(p => p.keeper).map(p => [p.id, p.keeper.team]));
for (const [id, levels] of [["pip", [[5, 4], [6, 5]]], ["wenna", [[7, 6], [8, 7]]], ["etta", [[7, 7], [8, 7], [8, 8], [7, 7, 6]]]]) for (const lv of levels) {
  const row = []; for (const st of [1, 4, 7]) for (const second of [10, 25]) { let w = 0; for (let i = 0; i < N; i++) { const t = [createKith(st, lv[0], i * 31 + 1), createKith(second, lv[1], i * 17 + 2)]; if (lv[2]) t.push(createKith(12, lv[2], i * 13 + 3)); const b = new Battle(t, createTeam(foes[id].map(([species, level]) => ({ species, level })), i + 9), { seed: i }); b.start(); for (let n = 0; n < 200 && !b.over; n++) b.resolve(b.choose(0), b.choose(1)); if (b.result === 0) w++; } row.push(`${getSpecies(st).name}+${getSpecies(second).name} ${Math.round(w / N * 100)}%`); }
  console.log(id.padEnd(6), "at", lv.join("/").padEnd(6), row.join("  "));
}
