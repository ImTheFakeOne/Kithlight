// The houses of the town. Each has one thing you would describe it by.
import { Pix, rng, clamp } from './pix.js';
import { R, INK } from './ramps.js';
import { region } from './atlas.js';
import { U, snap } from './mesh.js';
import * as K from './housekit.js';
import { lanternPix } from './town.js';
const px = v => Math.round(v * U);
const base = (p, h, r, ramp = R.stone) => K.masonry(p, 0, p.h - h, p.w, h, ramp, r);
const posts = (p, xs, y0, y1, t = 4, c) => xs.forEach(x => K.beam(p, x, y0, x, y1, t, c));
const step = (m, x, z, w, h = .16, d = .5) => { const f = region('step' + w + h, () => { const p = new Pix(px(w), Math.max(3, px(h))), r = rng(w * 99); p.rect(0, 0, p.w, p.h, R.stone[2]); p.rect(0, 0, p.w, 1, R.stone[4]); p.rect(0, p.h - 1, p.w, 1, R.stone[0]); for (let i = r.int(8, 14); i < p.w; i += r.int(10, 18)) p.rect(i, 1, 1, p.h - 1, R.stone[0]); return p; }), t = region('stept' + w + d, () => { const p = new Pix(px(w), px(d), R.stone[4]), r = rng(w * 7); for (let i = 0; i < p.w * p.h / 40; i++) p.rect(r.int(0, p.w), r.int(0, p.h), r.int(2, 5), 1, R.stone[r.pick([3, 5, 3])]); for (let i = r.int(8, 14); i < p.w; i += r.int(12, 20)) p.rect(i, 0, 1, p.h, R.stone[2]); p.rect(0, 0, p.w, 2, R.stone[2]); return p; }); m.block(x, 0, z, f, t); };
const hang = (m, x, y, z, size, o = {}) => { m.card(x, y, z, 'lantern' + size + (o.c || ''), () => lanternPix(size, o.c), { sway: [size > 14 ? 1 : 2, 0], always: o.always }); if (o.light !== 0) m.lights.push({ x, y: y + size / U * .5, z: z + .3, colour: 0xffbd4a, radius: o.light || 3, flicker: .12 }); };

export const houses = {
  // The Keeper's rest house: long blue roof, a tall gable with a balcony, and the big lantern
  'house-rest': m => {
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
    step(m, -1.9, 2.4, 1.6, .17, .6); K.chimney(m, 3, 3.4, -.9, 1.75); hang(m, -2.85, 1.3, 2.18, 12, { light: 2.5 });
    m.solid.push([-4.2, -2.6, 8.6, 4.05], [-3.9, 1.4, 4, .75], [.35, 2.45, .6, .4]); m.foot = [9, 6];
  },
};
