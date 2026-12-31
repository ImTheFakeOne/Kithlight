// Small helpers that keep the map files readable. They run once, when a map is loaded, and always give the same answer.

/** Cells from a little drawing: patch(20, 88, ["####", ".##."]) is every # with its corner at 20,88. */
export function patch(x, z, rows) {
  const cells = []; rows.forEach((r, j) => [...r].forEach((c, i) => { if (c === "#") cells.push([x + i, z + j]); })); return cells;
}
/** The same prop at many places: many("bush", [3.5, 4.5], [5.5, 6.5]). A third number turns it. */
export const many = (kind, ...at) => at.map(([x, z, turn = 0]) => ({ kind, x, z, turn }));
/** A straight run of one-cell props, first and last cell included: run("hedge", 3, 4, 9, 4). */
export function run(kind, x0, z0, x1, z1) {
  const out = [], n = Math.max(Math.abs(x1 - x0), Math.abs(z1 - z0)), turn = x0 === x1 ? 90 : 0;
  for (let i = 0; i <= n; i++) out.push({ kind, x: x0 + Math.sign(x1 - x0) * i + .5, z: z0 + Math.sign(z1 - z0) * i + .5, turn }); return out;
}
const mix = (a, b, c) => { let h = Math.imul(a, 374761393) ^ Math.imul(b, 668265263) ^ Math.imul(c, 2147483647); h = Math.imul(h ^ (h >>> 13), 1274126177); return ((h ^ (h >>> 16)) >>> 0) / 4294967296; };
/** Trees on every patch of woods in the ground rows, picked from `kinds`. Close by open ground they stand thick, deeper in they thin out, since nobody sees them. */
export function woods(ground, letter, seed, kinds) {
  const out = [], is = (x, z) => ground[z]?.[x] === letter || ground[z]?.[x] === undefined;
  ground.forEach((row, z) => [...row].forEach((c, x) => {
    if (c !== letter || (x + z * 2) % 3) return;
    let edge = false; for (let j = -2; j <= 2; j++) for (let i = -2; i <= 2; i++) if (!is(x + i, z + j)) edge = true;
    if (mix(x, z, seed) > (edge ? .8 : .45)) return;
    out.push({ kind: kinds[Math.floor(mix(z, x, seed + 1) * kinds.length)], x: x + .5, z: z + .5, turn: Math.floor(mix(x, z, seed + 2) * 4) * 90, scale: .85 + mix(x, z, seed + 3) * .35, wood: true });
  })); return out;
}
