// The houses of the town. Each has one thing you would describe it by.
import { Pix, rng, clamp } from './pix.js';
import { R, INK } from './ramps.js';
import { region } from './atlas.js';
import { U, snap } from './mesh.js';
import * as K from './housekit.js';
import { lanternPix, line, dark } from './town.js';
const px = v => Math.round(v * U);
const base = (p, h, r, ramp = R.stone) => K.masonry(p, 0, p.h - h, p.w, h, ramp, r);
const posts = (p, xs, y0, y1, t = 4, c) => xs.forEach(x => K.beam(p, x, y0, x, y1, t, c));
const step = (m, x, z, w, h = .16, d = .5) => { const f = region('step' + w + h, () => { const p = new Pix(px(w), Math.max(3, px(h))), r = rng(w * 99); p.rect(0, 0, p.w, p.h, R.stone[1]); p.rect(0, 0, p.w, 1, R.stone[3]); p.rect(0, p.h - 1, p.w, 1, R.stone[0]); for (let i = r.int(8, 14); i < p.w; i += r.int(10, 18)) p.rect(i, 1, 1, p.h - 1, R.stone[0]); return p; }), t = region('stept' + w + d, () => { const p = new Pix(px(w), px(d), R.stone[3]), r = rng(w * 7); for (let i = 0; i < p.w * p.h / 40; i++) p.rect(r.int(0, p.w), r.int(0, p.h), r.int(2, 5), 1, R.stone[r.pick([2, 4, 4])]); for (let i = r.int(8, 14); i < p.w; i += r.int(12, 20)) p.rect(i, 0, 1, p.h, R.stone[1]); p.rect(0, 0, p.w, 2, R.stone[1]); p.rect(0, p.h - 1, p.w, 1, R.stone[4]); return p; }); m.block(x, 0, z, f, t); };
const hang = (m, x, y, z, size, o = {}) => { m.card(x, y, z, 'lantern' + size + (o.c || ''), () => lanternPix(size, o.c), { sway: [size > 14 ? 1 : 2, 0], always: o.always }); if (o.light !== 0) m.lights.push({ x, y: y + size / U * .5, z: z + .3, colour: 0xffbd4a, radius: o.light || 3, flicker: .12 }); };

export const houses = {
  // The Keeper's rest house: long blue roof, a tall gable with a balcony, and the big lantern
  'house-rest': (m, o) => {
    const W = 8.5, r = rng('rest');
    K.body(m, 'rest', { x: .1, z: -.55, w: W, d: 4, H: 2.625, R: 2, ramp: R.blue, sag: 5, moss: 5, facade: (p, w, h) => {
      K.plaster(p, 0, 0, w, h, R.honey, r); base(p, 15, r); K.beam(p, 0, 11, w, 11, 4); K.beam(p, 0, h - 18, w, h - 18, 4); posts(p, [0, 112, 156, w - 4], 11, h - 18); K.beam(p, 160, 15, 170, h - 19, 3); K.beam(p, w - 14, 15, w - 5, h - 19, 3);
      K.windowAt(p, 121, 20, 28, 20, { shutters: R.teal, box: R.rose, panes: 3, curtain: { c: R.plaster, w: 4 } }); K.windowAt(p, 172, 20, 20, 20, { box: R.violet, curtain: { c: R.plaster } }); K.eaveShade(p, 0, 11); } });
    const g = K.gable(m, 'restg', { x: -1.9, zf: 2.1, w: 4, H: 3.75, R: 1.875, ramp: R.blue, len: 3.4, moss: 2, facade: (p, w, h, t) => {
      K.plaster(p, 0, 0, w, h, R.honey, r); base(p, 13, r); K.beam(p, 0, t + 4, w, t + 4, 5); K.beam(p, 0, h - 62, w, h - 62, 5); posts(p, [0, w - 4], t, h - 13, 4); K.beam(p, w / 2 - 2, 4, w / 2 - 2, 14, 4); K.beam(p, 22, t + 2, w / 2 - 2, 12, 3); K.beam(p, w - 25, t + 2, w / 2, 12, 3);
      K.windowAt(p, w / 2 - 12, 20, 24, 21, { curtain: { c: R.red, w: 4 }, panes: 2 }); // the balcony's tall window
      K.doorAt(p, w / 2 - 13, h, { ramp: R.teal, surround: R.stone, arch: 8 }); K.windowAt(p, 9, h - 46, 15, 20, { box: R.gold, curtain: { c: R.plaster } }); K.windowAt(p, w - 24, h - 46, 15, 20, { box: R.gold, curtain: { c: R.plaster } }); K.eaveShade(p, h - 57, 5); } });
    // balcony
    const by = 2.33, bz = 2.1; { const f = region('balc', () => { const p = new Pix(74, 22), c = R.wood; p.rect(0, 0, 74, 3, c[4]); p.rect(0, 0, 74, 1, c[5]); p.rect(0, 3, 74, 1, c[1]); for (let i = 1; i < 74; i += 6) { p.rect(i, 4, 3, 12, c[3]); p.rect(i, 4, 1, 12, c[4]); p.rect(i + 2, 4, 1, 12, c[1]); p.rect(i, 8, 3, 2, c[2]); } p.rect(0, 16, 74, 5, c[2]); p.rect(0, 16, 74, 1, c[4]); p.rect(0, 21, 74, 1, c[0]); return p; }), t = region('balct', () => { const p = new Pix(74, 14); K.boards(p, 0, 0, 74, 14, R.wood, rng(5), 5); return p; }); m.quad([-1.9 - 74 / 48, by, bz + .58], [-1.9 + 74 / 48, by, bz + .58], [-1.9 + 74 / 48, by + 22 / U, bz + .58], [-1.9 - 74 / 48, by + 22 / U, bz + .58], f); m.quad([-1.9 - 74 / 48, by + .2, bz + .58], [-1.9 + 74 / 48, by + .2, bz + .58], [-1.9 + 74 / 48, by + .2, bz], [-1.9 - 74 / 48, by + .2, bz], t);
      m.card(-2.9, by + .7, bz + .6, 'pot-trail', () => { const p = new Pix(20, 14), q = rng(3); K.ivy(p, 10, 2, 12, 16, q, R.rose); K.ivy(p, 10, 2, 10, 18, q, R.rose); return p; }); m.card(-.9, by + .7, bz + .6, 'pot-trail'); }
    // the big lantern on its bracket, in front of the long wall, and its post
    m.card(.62, 0, 2.62, 'restpost', () => { const p = new Pix(46, 92), c = R.wood; K.beam(p, 6, 6, 6, 91, 6, c); p.rect(3, 86, 12, 6, R.stone[2]); p.rect(3, 86, 12, 1, R.stone[4]); p.rect(3, 91, 12, 1, R.stone[0]); K.beam(p, 0, 9, 45, 9, 5, c); K.beam(p, 12, 26, 26, 13, 3, c); p.rect(4, 3, 10, 4, c[4]); p.rect(6, 1, 6, 2, c[5]); p.rect(33, 14, 1, 5, R.iron[3]); return p; });
    hang(m, 1.04, 1.88, 2.66, 27, { light: 6 });
    m.card(1.02, 1.32, 2.64, 'restsign', () => { const p = new Pix(32, 13), c = R.wood; p.rect(0, 1, 32, 11, c[1]); p.rect(1, 1, 30, 10, c[4]); p.rect(1, 1, 30, 1, c[5]); p.stamp(5, 3, ['..xx.....xx......xx...', '.x..x...x..x....x..x..', '.x..xxxxx..xxxxxx..xx.', '.x..x...x..x....x..x..', '..xx.....xx......xx...'], { x: c[1] }); return p; }, { sway: [1, 0] });
    if (o.enter) mat(m, -1.9, 3); step(m, -1.9, 2.4, 1.6, .17, .6); K.chimney(m, 3, 3.4, -.9, 1.75); hang(m, -2.85, 1.3, 2.18, 12, { light: 2.5 });
    m.solid.push([-4.2, -2.6, 8.6, 4.05], [-3.9, 1.4, 4, .75], [.35, 2.45, .6, .4]); m.foot = [9, 6];
  },
  // The lantern shop: violet roof, a wide window full of small lights, lanterns all along the eave
  'house-lantern': (m, o) => {
    const r = rng('lant'), D = R.dusk, b = K.body(m, 'lant', { x: 0, z: -.35, w: 6.2, d: 3.6, H: 2.75, R: 2, ramp: D, sag: 4, wob: 1.6, facade: (p, w, h) => {
      K.plaster(p, 0, 0, w, h, R.blush, r); base(p, 12, r); K.beam(p, 0, 9, w, 9, 4); posts(p, [0, 92, w - 4], 9, h - 12); K.beam(p, 0, h - 15, 92, h - 15, 4);
      const x = 12, y = 17, W = 72, H = 32; p.rect(x - 2, y - 2, W + 4, H + 4, R.wood[1]); p.rect(x - 1, y - 1, W + 2, H + 2, R.wood[4]); for (let j = 0; j < H; j++) for (let i = 0; i < W; i++) { p.set(x + i, y + j, j < 2 ? R.blue[1] : (i + j) % 34 < 3 ? R.blue[3] : R.blue[1 + (j > 18 ? 1 : 0)]); p.lit(x + i, y + j, j < 3 ? R.lamp[1] : R.lamp[2]); }
      for (const [i, s, t] of [[4, 15], [19, 12, 'teal'], [33, 17], [50, 12, 'violet'], [60, 14]]) p.draw(lanternPix(s, t), x + i, y + H - s); for (const [i, s, t] of [[12, 9], [28, 9, 'violet'], [44, 9], [57, 9, 'teal']]) { p.rect(x + i + 3, y, 1, 4, R.iron[2]); p.draw(lanternPix(s, t), x + i, y + 4); }
      p.rect(x + 23, y, 2, H, R.wood[3]); p.rect(x + 47, y, 2, H, R.wood[3]); p.rect(x - 3, y + H + 2, W + 6, 3, R.wood[4]); p.rect(x - 3, y + H + 2, W + 6, 1, R.wood[5]); p.rect(x - 3, y + H + 5, W + 6, 1, R.wood[0]);
      K.doorAt(p, 107, h, { ramp: D, surround: R.stone, arch: 9 }); K.eaveShade(p, 0, 9); } });
    for (const [x, s, q, l] of [[-2.8, 12], [-1.9, 15, , 2.6], [-1.0, 12, 'teal'], [-.1, 15, , 2.6], [.8, 12, 'violet'], [2.85, 15, , 2.6]]) hang(m, x, 2.45 - s / U, b.ze - .1, s, { light: l || 0, c: q });
    K.gable(m, 'lantd', { x: -1.4, zf: .62, w: 1.75, H: 1.1, base: 2.95, R: 1, ramp: D, len: 1.9, facade: (p, w, h, t) => { K.plaster(p, 0, 0, w, h, R.blush, r); posts(p, [0, w - 4], 0, h, 4); K.roundWindow(p, w / 2, h - 21, 7); } });
    door(m, o, 1.9, 1.62, 1.6); K.chimney(m, 2.3, 3.7, -.6, 1.5); m.card(-2.6, 0, 1.62, 'crate-lant', () => { const p = new Pix(26, 27); K.boards(p, 1, 13, 24, 14, R.wood, rng(4), 5); p.rect(1, 12, 24, 1, R.wood[5]); p.rect(1, 13, 2, 14, R.wood[1]); p.rect(23, 13, 2, 14, R.wood[1]); p.draw(lanternPix(13), 2, 1); p.draw(lanternPix(11, 'teal'), 14, 2); return p; });
    m.lights.push({ x: -.9, y: 1.4, z: 2, colour: 0xffbd4a, radius: 4, flicker: .08 }); m.solid.push([-3.1, -2.15, 6.2, 3.6], [-3.1, 1.3, 1.1, .5]); m.foot = [7, 5];
  },
  // The bakery: thatch thick as a loaf, a stone front, a striped awning over the bread
  'house-baker': (m, o) => {
    const r = rng('bake'); K.body(m, 'bake', { x: 0, z: -.4, w: 7.3, d: 3.7, H: 2.6, R: 2.15, ramp: R.thatch, style: 'thatch', sag: 5, wob: 2, facade: (p, w, h) => {
      K.masonry(p, 0, 0, w, h, R.stone, r, { rh: 7, min: 8, max: 15 }); K.plaster(p, 0, 0, w, 21, R.honey, r); for (let i = 0; i < w; i++) p.set(i, 21 + (i % 13 < 7 ? 0 : 1), R.stone[1]);
      const x = 78, y = 19, W = 56, H = 28; p.rect(x - 3, y - 3, W + 6, H + 6, R.wood[1]); p.rect(x - 2, y - 2, W + 4, H + 4, R.wood[4]); for (let j = 0; j < H; j++) for (let i = 0; i < W; i++) { p.set(x + i, y + j, j < 3 ? 0x4a2f33 : 0x6e4739); p.lit(x + i, y + j, j < 3 ? R.lamp[1] : R.lamp[2]); }
      for (const [sy, k] of [[y + 13, 0], [y + 26, 1]]) { p.rect(x, sy, W, 2, R.wood[5]); p.rect(x, sy + 1, W, 1, R.wood[2]); for (let i = 3; i < W - 8; i += k ? 12 : 9) loaf(p, x + i, sy, (i + k) % 3); } p.rect(x + 27, y, 2, H, R.wood[3]); p.rect(x - 5, y + H + 3, W + 10, 3, R.wood[4]); p.rect(x - 5, y + H + 3, W + 10, 1, R.wood[5]); p.rect(x - 5, y + H + 6, W + 10, 1, R.wood[0]);
      K.doorAt(p, 24, h, { ramp: R.red, surround: R.wood, arch: 7 }); K.windowAt(p, 147, 24, 20, 21, { box: R.rose, curtain: { c: R.red } }); K.eaveShade(p, 0, 10); } });
    K.awning(m, 'bakeaw', .77, 2.02, 1.5, 2.9, .62, .3, [0xdcd3b8, 0xf6f0dc, 0xfff7d6], [0x9c3a3c, 0xcf5c42, 0xee8f58]);
    m.card(-3.05, 1.35, 1.95, 'bakesign', () => { const p = new Pix(26, 22), c = R.wood; p.rect(0, 0, 26, 2, R.iron[1]); p.rect(0, 0, 26, 1, R.iron[3]); p.rect(6, 2, 1, 4, R.iron[3]); p.rect(20, 2, 1, 4, R.iron[3]); p.disc(13.5, 13, 11, 7.5, (u, v) => u * u + v * v > .8 ? c[1] : v < -.3 ? R.thatch[4] : v < .3 ? R.thatch[3] : R.thatch[2]); for (const x of [8, 13, 18]) p.line(x, 9, x - 2, 14, R.thatch[5], 1); return p; }, { sway: [1, 0] });
    door(m, o, -2.1, 1.7, 1.7, -.95); K.chimney(m, 2.6, 3.2, -.9, 1.9, { brick: true }); m.lights.push({ x: .8, y: 1.2, z: 1.9, colour: 0xffbd4a, radius: 3.6, flicker: .08 });
    m.solid.push([-3.65, -2.25, 7.3, 3.75]); m.foot = [8, 5];
  },
  // The laundry: whitewashed boards, grey slates, sheets drying at the front
  'house-laundry': (m, o) => {
    const r = rng('laun'); K.body(m, 'laun', { x: 0, z: -.75, w: 6.2, d: 3, H: 2.6, R: 1.8, ramp: R.slate, sag: 3, moss: 6, facade: (p, w, h) => {
      K.boards(p, 0, 0, w, h, [0x7391b8, 0xa9c5da, 0xa9c5da, 0xe6f3fb, 0xfff7d6, 0xfff7d6], r, 7); base(p, 10, r); posts(p, [0, w - 4], 0, h - 10, 4, R.blue); K.beam(p, 0, 7, w, 7, 3, R.blue);
      K.windowAt(p, 18, 18, 26, 22, { frame: R.blue, shutters: R.blue, curtain: { c: R.plaster, w: 4 }, panes: 2 }); K.windowAt(p, 66, 18, 20, 22, { frame: R.blue, box: R.violet, curtain: { c: R.plaster } }); K.doorAt(p, 101, h, { ramp: R.blue, surround: R.stone, arch: 0 }); K.eaveShade(p, 0, 9); } });
    m.lights.push({ x: -.5, y: 1.3, z: 1.3, colour: 0xffbd4a, radius: 3, flicker: .05 }); door(m, o, 1.7, 1, 1.6, 2.72); K.chimney(m, -2.1, 3.2, -1, 1.5);
    m.card(-.1, 0, 1.02, 'tub', () => { const p = new Pix(30, 24), c = R.wood; for (let y = 8; y < 24; y++) { const q = 14 - Math.floor((y - 8) / 7); for (let i = -q; i < q; i++) p.set(15 + i, y, c[(i + 40) % 5 === 0 ? 1 : i < -5 ? 4 : i < 6 ? 3 : 2]); p.set(15 - q, y, c[1]); p.set(14 + q, y, c[0]); } for (const y of [12, 20]) p.rect(2, y, 26, 2, R.iron[3]); p.disc(15, 8, 14, 4.5, (u, v) => u * u + v * v > .78 ? c[4] : R.water[4]); for (const [x, y, q] of [[9, 7, 3.5], [14, 6, 3], [19, 8, 3.4], [15, 9, 3]]) p.disc(x, y, q, q * .7, (u, v) => u + v < .3 ? 0xfff7d6 : R.cloth[1]); return p; });
    line(m, -1.75, 2.1, 2.6, 0); m.solid.push([-3.1, -2.25, 6.2, 3], [-.7, .8, 1.2, .5], [-3.2, 2, .3, .2], [-.6, 2, .3, .2]); m.foot = [7, 5];
  },
  // Cottage with a tall crooked red gable and a lean-to
  'house-a': (m, o) => {
    const r = rng('cota'); K.body(m, 'cotal', { x: 1.6, z: -.6, w: 2.2, d: 3, H: 1.95, R: 1.3, ramp: R.red, sag: 1, moss: 1, facade: (p, w, h) => { K.masonry(p, 0, 0, w, h, R.stone, r); K.windowAt(p, 22, 14, 20, 18, { box: R.gold, curtain: { c: R.red } }); K.eaveShade(p, 0, 9); } });
    K.gable(m, 'cota', { x: -.75, zf: 1.4, w: 3.9, H: 2.35, R: 2.3, ramp: R.red, len: 3.6, moss: 2, facade: (p, w, h, t) => { K.plaster(p, 0, 0, w, h, R.plaster, r); base(p, 11, r); K.beam(p, 0, t + 3, w, t + 6, 5); posts(p, [0, w - 4], t, h - 11, 4); K.beam(p, w / 2 - 2, 6, w / 2 - 2, 20, 4); K.beam(p, 24, t + 2, w / 2 - 8, 22, 3); K.beam(p, w - 26, t + 2, w / 2 + 6, 22, 3); K.beam(p, 54, t + 8, 54, h - 11, 4);
      K.windowAt(p, w / 2 - 10, 27, 20, 19, { curtain: { c: R.blue } }); K.doorAt(p, 17, h, { ramp: R.teal, surround: R.wood, arch: 5 }); K.windowAt(p, 64, h - 44, 20, 20, { box: R.rose, curtain: { c: R.plaster } }); K.ivy(p, w - 6, h - 80, h - 8, 12, r); K.eaveShade(p, t + 9, 4); } });
    door(m, o, -1.45, 1.62, 1.5, -.5); K.chimney(m, 1.5, 2.7, -.9, 1.5, { brick: true }); m.lights.push({ x: 1.2, y: 1.2, z: 1.5, colour: 0xffbd4a, radius: 2.4, flicker: .05 }); m.solid.push([-2.7, -2.2, 3.9, 3.6], [1.2, -2.1, 1.5, 3]); m.foot = [6, 5];
  },
  // Cottage under a thatch pulled down like a hat, two round windows for eyes
  'house-b': (m, o) => {
    const r = rng('cotb'); K.body(m, 'cotb', { x: 0, z: -.35, w: 6, d: 3.4, H: 2.4, R: 2.2, ramp: R.brown, style: 'thatch', sag: -3, wob: 2.4, over: .42, moss: 7, arch: [82, 38, 11], facade: (p, w, h) => { K.plaster(p, 0, 0, w, h, R.blush, r); base(p, 13, r); posts(p, [0, w - 4], 0, h - 13, 4, R.brown); K.roundWindow(p, 30, 27, 9, { box: R.rose }); K.roundWindow(p, w - 31, 27, 9, { box: R.violet }); K.doorAt(p, w / 2 - 13, h, { ramp: R.leaf, surround: R.stone, arch: 13, h: 45, window: 4 }); K.ivy(p, w - 6, 8, h - 10, 14, r, R.rose); K.eaveShade(p, 0, 8); } });
    door(m, o, 0, 1.6, 1.7, .95); K.chimney(m, 1.9, 3.3, -.7, 1.5); m.lights.push({ x: -1.7, y: 1.1, z: 1.9, colour: 0xffbd4a, radius: 2.4, flicker: .05 }); m.solid.push([-3, -2.05, 6, 3.4]); m.foot = [7, 5];
  },
  // Narrow cottage, two floors, ivy to the roof
  'house-c': (m, o) => {
    const r = rng('cotc'); K.body(m, 'cotcl', { x: -1.55, z: -.5, w: 1.5, d: 2.6, H: 1.8, R: 1.1, ramp: R.teal, sag: 0, facade: (p, w, h) => { K.planks(p, 0, 0, w, h, R.wood, r); K.windowAt(p, 8, 14, 15, 16); K.eaveShade(p, 0, 8); } });
    K.gable(m, 'cotc', { x: .45, zf: 1.3, w: 3.4, H: 3.9, R: 2, ramp: R.teal, len: 3.3, moss: 2, facade: (p, w, h, t) => { K.plaster(p, 0, 0, w, h, R.honey, r); base(p, 16, r); K.beam(p, 0, t + 1, w, t + 1, 4); K.beam(p, 0, h - 56, w, h - 56, 5); posts(p, [0, w - 4], t, h - 16, 4); K.beam(p, 5, h - 60, 24, t + 6, 3); K.beam(p, w - 8, h - 60, w - 27, t + 6, 3); K.roundWindow(p, w / 2, 32, 6); K.windowAt(p, w / 2 - 11, t + 9, 22, 21, { box: R.gold, curtain: { c: R.plaster }, shutters: R.red }); K.doorAt(p, 44, h, { ramp: R.wood, surround: R.stone, arch: 9 }); K.windowAt(p, 13, h - 43, 16, 20, { curtain: { c: R.red } }); K.ivy(p, 8, t - 10, h, 26, r, R.violet); K.eaveShade(p, h - 51, 5); } });
    door(m, o, 1.12, 1.52, 1.5, 1.9); K.chimney(m, 1.35, 4.6, -.9, 1.4); m.lights.push({ x: .2, y: 3, z: 1.9, colour: 0xffbd4a, radius: 2.4, flicker: .05 }); m.solid.push([-1.3, -2, 3.45, 3.3], [-2.3, -1.8, 1.1, 2.6]); m.foot = [5, 5];
  },
  // The boathouse: grey boards, a wide door on the water side
  'house-boat': (m, o) => {
    const r = rng('boat'); K.gable(m, 'boat', { x: 0, zf: 1.7, w: 5, H: 2.5, R: 1.7, ramp: R.brown, len: 3.9, moss: 6, facade: (p, w, h, t) => { K.planks(p, 0, 0, w, h, [0x4b4657, 0x6c6673, 0x928b8c, 0xb9b09f, 0xdcd3b8, 0xdcd3b8], r, 7); K.beam(p, 0, t + 2, w, t + 2, 5); posts(p, [0, w - 5], t, h, 5); p.rect(0, h - 6, w, 6, R.stone[1]); p.rect(0, h - 6, w, 1, R.stone[3]);
      K.doorAt(p, 34, h, { w: 52, h: 52, ramp: R.blue, surround: R.wood, arch: 0, window: 0, double: true }); for (const s of [3, 29]) K.beam(p, 34 + s, h - 14, 53 + s, h - 38, 3, R.blue); K.roundWindow(p, w / 2, 24, 7);
      p.stamp(8, h - 46, ['.a.....a.....a.', '..a...a.a...a..', '...a.a...a.a...', '....a.....a....', '...a.a...a.a...', '..a...a.a...a..', '.a.....a.....a.', '..a...a.a...a..', '...a.a...a.a...', '...oa.....ao...', '....o..o..o....'], { a: 0xf1d9a2, o: 0xcf5c42 }); K.eaveShade(p, t + 7, 4); } });
    m.card(2.15, 0, 1.78, 'oars', () => { const p = new Pix(26, 60), c = R.wood; for (const [a, b] of [[4, 14], [20, 11]]) { K.beam(p, a, 58, b, 14, 2, c); for (let y = 0; y < 17; y++) { const x = Math.round(b + (b - a) * (14 - y) / 44), q = y < 2 || y > 14 ? 1 : 2; p.rect(x - q, y, q * 2 + 2, 1, y < 6 ? R.red[4] : c[5]); p.set(x + q + 1, y, c[2]); } } return p; });
    if (o.enter) mat(m, 0, 2.05); hang(m, -1.52, 1.75, 1.8, 12, { light: 3 }); m.solid.push([-2.5, -2.2, 5, 3.9]); m.foot = [6, 5];
  },
  // The hall: long, a bell over the door
  'house-hall': (m, o) => {
    const r = rng('hall'); K.body(m, 'hall', { x: 0, z: -.6, w: 8.3, d: 4.1, H: 3, R: 2.25, ramp: R.red, sag: 4, moss: 4, facade: (p, w, h) => { K.plaster(p, 0, 0, w, h, R.plaster, r); base(p, 17, r); K.beam(p, 0, 10, w, 10, 4); posts(p, [0, 30, 58, w - 34, w - 62, w - 4], 10, h - 17); for (const x of [7, 36, w - 27, w - 56]) tall(p, x, 18, 20, 34); K.eaveShade(p, 0, 11); } });
    K.gable(m, 'hallg', { x: 0, zf: 2.1, w: 3.1, H: 2.9, R: 1.7, ramp: R.red, len: 3.4, facade: (p, w, h, t) => { K.masonry(p, 0, t + 6, w, h - t - 6, R.stone, r, { rh: 7, min: 8, max: 14 }); K.plaster(p, 0, 0, w, t + 6, R.plaster, r); K.beam(p, 0, t + 4, w, t + 4, 5); K.beam(p, w / 2 - 2, 4, w / 2 - 2, 12, 4); K.roundWindow(p, w / 2, 27, 8); K.doorAt(p, w / 2 - 20, h, { w: 40, h: 50, ramp: R.wood, surround: R.stone, arch: 12, window: 0, double: true }); K.eaveShade(p, t + 9, 3); } });
    { const y = snap(4.7), z = -.45; m.card(2.4, y, z + .5, 'turret', () => { const p = new Pix(30, 42); K.planks(p, 3, 26, 24, 16, R.wood, r); p.rect(3, 0, 24, 26, 0x1d1626); posts(p, [3, 23], 0, 42); p.rect(3, 24, 24, 3, R.wood[4]); p.rect(3, 26, 24, 1, R.wood[1]); p.stamp(9, 9, ['.....bb.....', '....aabb....', '...aabbbc...', '...aabbbc...', '..aaabbbcc..', '..aabbbbcc..', '..aabbbbcc..', '.aaabbbbccc.', '.aabbbbbccc.', 'aaaabbbbcccc', '.cccccccccc.', '.....dd.....'], { a: R.gold[4], b: R.gold[3], c: R.gold[1], d: R.iron[2] }); return p; });
      m.card(2.4, y + 1.5, z + .75, 'turroof', () => roofLet(42, 36)); }
    if (o.enter) mat(m, 0, 2.85); step(m, 0, 2.42, 2.4, .2, .6); for (const x of [-1.2, 1.2]) hang(m, x, 1.75, 2.2, 13, { light: 3 }); for (const x of [-3, 3]) m.lights.push({ x, y: 1.6, z: 2.2, colour: 0xffbd4a, radius: 3, flicker: .04 }); m.solid.push([-4.15, -2.65, 8.3, 4.1], [-1.55, 1.4, 3.1, .7]); m.foot = [9, 6];
  },
  // The bakers' outdoor oven
  oven: m => {
    m.card(0, 0, .45, 'oven', () => { const p = new Pix(46, 44), r = rng('oven'), q = new Pix(46, 44); p.disc(23, 25, 22, 24, 1); for (let y = 25; y < 44; y++) for (let x = 1; x < 45; x++) p.set(x, y, 1); K.masonry(q, 0, 0, 46, 28, R.red, r, { rh: 5, min: 7, max: 11 }); K.masonry(q, 0, 28, 46, 16, R.stone, r, { rh: 7 }); q.rect(0, 27, 46, 3, R.stone[4]); q.rect(0, 29, 46, 1, R.stone[1]); p.each((x, y, c) => { if (c < 0) return; const u = (x - 23) / 22, v = (y - 25) / 24, k = q.get(x, y); return y < 26 && u + v * .5 > .4 ? K.darker(k) : k; }); p.edge((c, e) => e.r || e.b ? INK : R.red[1]);
      p.disc(23, 27, 11, 12, (u, v, x, y) => { if (y > 26) return; if (u * u + v * v > .68) return R.stone[u < 0 ? 4 : 2]; p.set(x, y, v > -.3 ? R.lamp[1] : 0x6b2738); p.lit(x, y, v > -.25 ? R.lamp[3] : v > -.5 ? R.lamp[1] : R.lamp[0]); }); for (const [i, h] of [[15, 3], [18, 6], [21, 4], [24, 8], [27, 5], [30, 3]]) for (let j = 0; j < h; j++) for (let k = 0; k < (j > h - 3 ? 1 : 2); k++) { const c = R.lamp[j < 2 ? 3 : j < 5 ? 2 : 1]; p.set(i + k, 26 - j, c); p.lit(i + k, 26 - j, c); } return p; }, { always: true });
    m.hull(-.6, 0, -.2, 1.2, 1.1, .6); K.chimney(m, .1, 1.3, -.05, 1.1, { brick: true }); m.lights.push({ x: 0, y: .9, z: .9, colour: 0xf58432, radius: 3.4, flicker: .3, always: true }); m.solid.push([-.95, -.6, 1.9, 1.15]); m.foot = [2, 2];
  },
};
// a door you may walk through has a bright mat before its step and a lamp that is lit
function mat(m, x, z) { m.flat(x, 1 / U, z, 'mat', () => { const p = new Pix(32, 15), c = R.red, g = R.gold; p.rect(1, 0, 30, 14, c[3]); p.rect(3, 2, 26, 10, c[2]); p.rect(4, 3, 24, 8, c[3]); for (let i = 1; i < 31; i++) { p.set(i, 0, c[4]); p.set(i, 14, i % 2 ? g[3] : g[1]); p.set(i, 13, g[2]); p.set(i, 12, c[1]); } p.stamp(12, 3, ['...aa...', '..abba..', '.abccba.', '.abccba.', '.abccba.', '..abba..', '..aaaa..'], { a: g[2], b: g[3], c: g[4] }); for (const x of [6, 24]) p.stamp(x, 5, ['.a.', 'aba', 'aba', '.a.'], { a: g[2], b: g[4] }); p.edge((c, e) => e.l || e.r ? c === g[3] ? undefined : R.red[1] : undefined); p.each((x, y, c) => { if (c === g[2] || c === g[3] || c === g[4]) p.lit(x, y, R.lamp[1]); }); return p; }); m.lights.push({ x, y: .7, z: z + .1, colour: 0xffbd4a, radius: 2, flicker: .04 }); }
function door(m, o, x, z, w, lx = x + 1) { step(m, x, z, w); if (o.enter) { mat(m, x, z + .6); hang(m, lx, 1.4, z - .1, 11, { light: 2.6 }); } else m.card(lx, 1.4, z - .1, 'lamp-out', () => { const l = lanternPix(11); return dark(l); }); }
const loaf = (p, x, y, k) => p.stamp(x, y - [5, 6, 4][k], [['.aaaa..', 'abababa', 'bbbbbbb', 'bcbcbcc', '.ccccc.'], ['..aa..', '.abba.', 'abaabb', 'bbbbbb', 'bbbbcc', '.cccc.'], ['.aaaaaaa.', 'abcabcabb', 'bbbbbbbbc', '.ccccccc.']][k], { a: R.thatch[5], b: R.thatch[3], c: R.thatch[2] });
const roofLet = (w, h) => { const p = K.roofFront(w, h, R.red, { seed: 5, sag: 0, wob: 0 }); p.each((x, y, c) => c >= 0 && y < (Math.abs(x + .5 - w / 2) - 1) * 1.45 ? null : undefined); p.edge((c, e) => e.l || e.r || e.t ? R.red[e.l ? 2 : 1] : undefined); return p; };
function tall(p, x, y, w, h) { const q = w / 2, ins = (i, j, e) => { const u = (i + .5 - q) / (q - e), v = (j + .5 - q) / (q - e); return i >= e && i < w - e && j < h && (v > 0 || u * u + v * v <= 1); }; for (let j = 0; j < h; j++) for (let i = 0; i < w; i++) if (ins(i, j, 0)) { p.set(x + i, y + j, i < 2 || j < 4 ? R.wood[4] : R.wood[2]); if (ins(i, j, 2)) { const v = j / h; p.set(x + i, y + j, (i + j) % 26 < 3 ? R.blue[4] : v < .3 ? R.blue[2] : R.blue[3]); p.lit(x + i, y + j, v < .2 ? R.lamp[1] : v < .6 ? R.lamp[2] : R.lamp[3]); } } p.rect(x + q - 1, y + 2, 2, h - 2, R.wood[3]); for (const j of [.38, .69]) p.rect(x + 2, y + Math.round(h * j), w - 4, 1, R.wood[3]); p.rect(x - 1, y + h, w + 2, 2, R.wood[5]); p.rect(x - 1, y + h + 2, w + 2, 1, R.wood[1]); }
// these have an inside: their door shows it unless the map says enter: false
for (const k of ['house-rest', 'house-lantern', 'house-baker', 'house-b']) { const f = houses[k]; houses[k] = (m, o) => f(m, { ...o, enter: o.enter !== false }); }
