// Trees, bushes, flowers and stones.
import { Pix, rng, clamp } from './pix.js';
import { R, INK } from './ramps.js';
import { leaves, bark } from './leaves.js';
import { U } from './mesh.js';
import * as K from './housekit.js';
import { hangLamp } from './town.js';
// a root: leaves the trunk steeply, then runs out along the ground, thinner and thinner
export function root(p, x0, y0, x1, y1, w, c, r) { const n = 90; for (let i = 0; i <= n; i++) { const t = i / n, x = x0 + (x1 - x0) * Math.pow(t, 1.5), y = y0 + (y1 - y0) * Math.pow(t, .72), q = (w * (1 - t) * Math.min(1, .35 + t * 5) + 4) / 2; for (let k = -q; k <= q; k++) { const u = k / q, g = Math.sin(k * 1.5 + t * 5); p.set(Math.round(x + k), Math.round(y), c[clamp((u < -.75 ? 2 : u < -.15 ? 4 : u < .45 ? 3 : u < .8 ? 2 : 1) - (g > .8 ? 1 : 0), 0, 5)]); } p.set(Math.round(x + q), Math.round(y), c[0]); p.set(Math.round(x + q * .3), Math.round(y + 1), c[1]); } }
export const UP = { normal: [-.25, .8, .55] }; // leaves are lit as one soft mass
export const nature = {
  // The very old tree of the square. Eleven across.
  'tree-great': (m, o) => {
    const N = UP.normal;
    m.card(0, 0, .06, 'greattrunk', () => { const p = new Pix(132, 122), r = rng('gt'), c = R.brown;
      root(p, 50, 78, 4, 112, 20, c, r); root(p, 84, 78, 128, 110, 20, c, r); root(p, 66, 60, 100, 119, 24, c, r); root(p, 58, 60, 30, 120, 24, c, r); bark(p, 66, 112, 64, 26, 50, 32, c, r, -4); root(p, 62, 84, 58, 121, 20, c, r); root(p, 74, 86, 80, 121, 15, c, r);
      bark(p, 54, 48, 22, 2, 17, 10, c, r, 5); bark(p, 74, 46, 112, 0, 17, 9, c, r, -5); bark(p, 64, 40, 68, 0, 20, 14, c, r, 3);
      p.disc(60, 70, 7, 10, (u, v) => u * u + v * v > .62 ? c[u < 0 ? 4 : 2] : v < -.2 ? 0x1d1626 : INK);
      for (let i = 0; i < 60; i++) { const x = r.int(4, 126), y = r.int(84, 118); if (p.get(x, y) >= 0 && p.get(x + 3, y + 1) >= 0 && p.get(x, y - 3) < 0 + (i % 3 ? 1 : 1e9)) { p.rect(x, y, 4, 1, R.leaf[5]); p.rect(x, y + 1, 4, 1, R.leaf[4]); p.rect(x + 1, y + 2, 2, 1, R.leaf[2]); } } return p; });
    const back = [[60, 60, 46], [196, 62, 46], [128, 44, 52]], mid = [[34, 58, 32], [150, 50, 40], [84, 44, 42], [206, 60, 32]], front = [[46, 34, 28, 22], [102, 40, 34, 26], [160, 34, 32, 25], [204, 28, 24, 19]];
    m.card(0, 3.55, -.45, 'gt1', () => leaves(256, 112, back, R.leaf, 'gt1', { spray: 'broad', bright: .25 }), { ...UP, sway: [0, 1] });
    m.card(-.1, 3.05, .1, 'gt2', () => leaves(240, 100, mid, R.leaf, 'gt2', { spray: 'broad', bright: .05 }), { ...UP, sway: [1, 1] });
    m.card(.05, 2.55, .62, 'gt3', () => leaves(250, 68, front, R.leaf, 'gt3', { spray: 'broad' }), { ...UP, sway: [1, 0] });
    m.solid.push([-1.25, -.9, 2.5, 1.3]); m.foot = [3, 3];
    if (o.lanterns) for (const [x, y, s, t] of [[-3.75, 1.75, 13], [-2.3, 1.6, 11, 'teal'], [2.1, 1.6, 13], [3.35, 1.85, 11, 'violet'], [4.4, 2.1, 11]]) { m.card(x, y + s / U - .04, .7, 'treecord', () => new Pix(1, 26, INK), { sway: [1, 0] }); hangLamp(m, x, y, .72, s, t, o.lit, 3); }
    if (o.ring) { m.flat(0, 10 / U, .5, 'ringb', () => { const p = new Pix(112, 46), c = R.wood; p.disc(56, 23, 56, 23, (u, v) => { const d = u * u + v * v; if (d < .5 || v < -.15) return; return d > .94 ? c[1] : Math.abs(Math.sin(Math.atan2(v, u) * 8)) < .06 ? c[1] : d > .84 ? c[5] : d > .7 ? c[4] : d > .66 ? c[1] : c[3]; }); return p; }); for (const [x, z] of [[-2.2, .72], [2.2, .72], [-1.35, 1.2], [-.45, 1.38], [.45, 1.38], [1.35, 1.2]]) m.card(x, 0, z, 'ringl', () => { const p = new Pix(4, 10); K.beam(p, 0, 0, 0, 9, 4); return p; }); m.solid.push([-2.35, .1, 4.7, 1.35]); m.foot = [5, 3]; }
  },
  bush: (m, o) => { const s = (o.seed || 0) % 3; m.card(0, 0, .1, 'bush' + s, () => leaves(30, 25, [[[10, 12, 9], [20, 11, 9], [15, 16, 10, 8]], [[14, 11, 10], [21, 16, 8], [9, 17, 8, 7]], [[15, 13, 13, 11]]][s], R.leaf, 'bush' + s, { spray: 'small', dots: s === 1 ? { n: 6, d: ['ab', 'bc'], key: { a: R.rose[3], b: R.rose[2], c: R.rose[1] } } : null }), { ...UP, sway: [0, 1] }); m.solid.push([-.45, -.25, .9, .5]); },
};
const HEADS = { rose: [[['.a.', 'aba', '.a.'], { a: R.rose[2], b: R.lamp[3] }]], white: [[['.a.', 'aba', '.a.'], { a: 0xfff7d6, b: 0xffbd4a }]], blue: [[['a.a', '.b.', 'a.a'], { a: R.violet[3], b: R.violet[1] }]], gold: [[['aa', 'ab'], { a: 0xffe88c, b: 0xf58432 }]], red: [[['aab', 'abb', '.b.'], { a: 0xee8f58, b: 0xcf5c42 }]] };
nature.flowers = (m, o) => { const s = (o.seed || 0) % 6, cols = [['white', 'gold'], ['rose', 'white'], ['blue', 'white'], ['gold', 'red'], ['blue', 'rose'], ['red', 'white']][s]; for (const [i, z] of [[0, -.22], [1, .22]]) m.card(0, 0, z, 'fl' + s + i, () => { const p = new Pix(24, 13), r = rng('fl' + s * 3 + i); for (let k = 0; k < 7; k++) { const x = 1 + k * 3 + r.int(0, 2), h = r.int(4, 8); p.line(x + 1, 12, x + 1 + r.int(-1, 1), 12 - h, R.leaf[3]); p.set(x, 11 - r.int(0, 3), R.leaf[4]); p.set(x + 2, 10 - r.int(0, 3), R.leaf[4]); if (r.chance(.8)) { const [d, key] = HEADS[r.pick(cols)][0]; p.stamp(x, 12 - h - 2, d, key); } } return p; }, { ...UP, sway: [0, 1] }); };
