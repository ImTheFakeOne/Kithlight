// Things people put in a town, and what is left of the old road.
import { Pix, rng, clamp } from './pix.js';
import { R, INK } from './ramps.js';
import { region } from './atlas.js';
import { U, snap } from './mesh.js';
import * as K from './housekit.js';
// a hanging lantern: iron cap, glass ribs, a warm heart
export function lanternPix(s, tint) {
  const w = Math.round(s * .8) | 1, h = s, p = new Pix(w, h), c = w >> 1, g = tint ? R[tint] : R.lamp, I = R.iron, cap = Math.max(2, Math.round(h * .22)), foot = Math.max(1, Math.round(h * .1)), top = Math.max(1, Math.round(h * .08));
  p.rect(c, 0, 1, top, I[4]); for (let j = 0; j < cap - 1; j++) { const q = Math.round((w / 2) * (j + 1) / (cap - 1)); for (let i = -q; i <= q; i++) if (c + i >= 0 && c + i < w) p.set(c + i, top + j, i < -q * .3 ? I[4] : i < q * .4 ? I[2] : I[1]); } p.rect(0, top + cap - 1, w, 1, I[0]);
  const y0 = top + cap, y1 = h - foot; for (let y = y0; y < y1; y++) { const t = (y - y0) / (y1 - y0), q = Math.round(w / 2 - 1 - (t > .75 ? (t - .75) * 4 * w * .1 : 0)); for (let i = -q; i <= q; i++) { const u = i / (w / 2), v = t * 2 - 1.1, d = u * u + v * v * .8, k = d < .12 ? 4 : d < .4 ? 3 : d < .85 ? 2 : 1; p.set(c + i, y, g[k]); p.lit(c + i, y, g[Math.min(4, k + 1)]); } p.set(c - q, y, I[3]); p.set(c + q, y, I[1]); if (w > 12) { p.set(c - (q >> 1), y, I[2]); p.set(c + (q >> 1), y, I[2]); } }
  p.rect(1, h - foot, w - 2, foot, I[1]); p.rect(1, h - foot, w - 2, 1, I[3]); return p;
}
function wickLamp(m, lit) { // a lamp of the old Wickway: tall, a stone foot, a crook, eight-sided glass
  m.card(0, 0, 0, 'wick' + (lit ? 1 : 0), () => { const p = new Pix(38, 98), I = R.iron, S = R.stone;
    for (let y = 84; y < 98; y++) { const q = 5 + Math.floor((y - 84) / 3); for (let i = -q; i <= q; i++) p.set(12 + i, y, S[y === 84 || (y - 84) % 5 === 0 ? 4 : i < -q * .3 ? 3 : i < q * .5 ? 2 : 1]); } p.rect(3, 97, 19, 1, S[0]);
    for (let y = 14; y < 84; y++) { p.set(10, y, I[2]); p.set(11, y, I[4]); p.set(12, y, I[3]); p.set(13, y, I[1]); } for (const y of [26, 48, 70, 80]) { p.rect(8, y, 8, 3, I[2]); p.rect(8, y, 8, 1, I[5]); p.rect(8, y + 2, 8, 1, I[0]); }
    for (let i = 0; i <= 30; i++) { const a = Math.PI * (1 - i / 30), x = 19 + Math.cos(a) * 7.5, y = 14 - Math.sin(a) * 11; p.rect(Math.round(x), Math.round(y), 2, 2, i < 14 ? I[4] : I[2]); p.set(Math.round(x) + 1, Math.round(y) + 1, I[1]); } p.rect(26, 13, 2, 5, I[3]); K.beam(p, 13, 30, 20, 22, 2, I);
    const l = lanternPix(24); if (!lit) { l.g = null; l.each((x, y, c) => c === R.lamp[4] || c === R.lamp[3] ? R.blue[3] : c === R.lamp[2] ? R.blue[2] : c === R.lamp[1] ? R.blue[1] : undefined); l.line(5, 12, 9, 16, R.blue[5]); } p.draw(l, 17, 17);
    const r = rng(8); K.ivy(p, 11, 56, 95, 13, r); return p; }, { always: false });
  m.solid.push([-.62, -.3, .75, .5]); if (lit) m.lights.push({ x: .35, y: 2.8, z: .3, colour: 0xffd98a, radius: 7, flicker: .06 }); m.foot = [1, 1];
}
const fencePix = seed => { const p = new Pix(24, 23), r = rng('fence' + seed), c = R.wood; for (const y of [5, 13]) { p.rect(0, y, 24, 4, c[3]); p.rect(0, y, 24, 1, c[5]); p.rect(0, y + 3, 24, 1, c[1]); for (let i = 0; i < 4; i++) p.rect(r.int(0, 20), y + 1 + r.int(0, 1), r.int(2, 5), 1, c[2]); } return p; };
const postPix = seed => { const p = new Pix(7, 27), c = R.wood; p.rect(0, 2, 7, 25, c[3]); p.rect(0, 2, 2, 25, c[4]); p.rect(5, 2, 2, 25, c[1]); p.rect(1, 0, 5, 2, c[5]); p.rect(0, 2, 7, 1, c[5]); p.rect(3, 8 + seed * 3, 1, 5, c[2]); p.rect(0, 25, 7, 2, c[0]); return p; };
export const town = {
  'lamp-dead': (m, o) => wickLamp(m, o.lit),
  fence: (m, o) => { // turn 0: runs east to west; 90: runs north to south
    const s = o.seed || 0; if (o.turn % 180) { for (const z of [-.5, .5]) m.card(0, 0, z, 'post' + s % 2, () => postPix(s % 2)); const t = region('railtop', () => { const p = new Pix(4, 24), c = R.wood; p.rect(0, 0, 4, 24, c[4]); p.rect(0, 0, 1, 24, c[5]); p.rect(3, 0, 1, 24, c[2]); return p; }); for (const y of [.42, .74]) m.quad([-2 / U, y, .5], [2 / U, y, .5], [2 / U, y, -.5], [-2 / U, y, -.5], t); m.solid.push([-.15, -.5, .3, 1]); }
    else { m.card(0, 0, 0, 'fence' + s % 3, () => fencePix(s % 3)); for (const x of [-.5, .5]) m.card(x, 0, 2 / U, 'post' + (s % 2), () => postPix(s % 2)); m.solid.push([-.5, -.15, 1, .3]); } m.foot = [1, 1]; },
};
