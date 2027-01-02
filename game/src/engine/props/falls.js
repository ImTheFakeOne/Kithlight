// A waterfall over a ledge one unit high: the river's own pour is behind it, this is the curtain, the boil at its foot and the wet rocks that hold it.
// Its middle is half a unit in front of the ledge, y the lower ground. Water lies 4 pixels under its ground, here as in the engine.
import { Pix, rng, clamp } from './pix.js';
import { R, INK } from './ramps.js';
import { U } from './mesh.js';
const W = R.water, FRAMES = 8, FPS = 12, FALL = 3, LOOP = FRAMES * FALL, TAU = Math.PI * 2; // 8 pictures, 3 pixels a picture: the pattern repeats every 24
const film = (w, h, f) => () => { const p = new Pix(w * FRAMES, h); for (let k = 0; k < FRAMES; k++) { const q = new Pix(w, h); f(q, k); p.draw(q, k * w, 0); } return p; };
// strands of water, each with its own thickness and its own beat; the lip above the edge and the curtain below it share them
function strands(w) { const r = rng('strands' + w), l = []; for (let x = 0; x < w;) { const n = r.int(2, 5), thick = r(), beat = r.int(0, LOOP - 1), len = r.int(5, 10); for (let i = 0; i < n && x < w; i++, x++) l.push({ thick, beat: beat + (i === 0 || i === n - 1 ? 2 : 0), len: len + (thick > .6 ? 4 : 0) - (i === 0 ? 2 : 0), rim: i === n - 1 }); } return l; }
const tone = (s, v, k) => { const p = ((v - k * FALL + s.beat) % LOOP + LOOP) % LOOP; return p < s.len * .32 ? 5 : p < s.len ? 4 : p < s.len + 5 ? 3 : s.rim && s.thick < .45 ? 1 : s.thick > .3 ? 3 : 2; };
const curtain = (w, h) => film(w, h, (p, k) => { const S = strands(w); for (let x = 0; x < w; x++) { const s = S[x], low = h - 1 - (x * 7 % 3); for (let v = 0; v < h; v++) { let t = tone(s, v + 12, k); if (v < 2) t = Math.max(t, v ? 4 : 5 - (x * 5 % 4 === 0 ? 1 : 0)); if (v > low - 6 && (x + v + k) % 3) t = Math.min(4, t + 1); if (v > low - 3) t = 5; p.set(x, v, W[t]); } } });
const lip = (w, h) => film(w, h, (p, k) => { const S = strands(w); for (let x = 1; x < w - 1; x++) for (let v = 0; v < h; v++) { const t = tone(S[x], v + 12 - h, k), near = v / h; if (t === 5 && near > .15 || t === 4 && near > .4 || near > .8 && t > 2) p.set(x, v, W[t]); } });
// foam turns over at the foot and drifts off, thinning
const boil = (w, h) => { const r = rng('boil' + w), puffs = Array.from({ length: Math.round(w * .8) }, () => { const d = Math.pow(r(), 1.45); return { x: r() * w, y: 2 + d * (h - 6), q: 5 - d * 3, a: r(), d }; }).sort((a, b) => b.d - a.d); return film(w, h, (p, k) => {
  for (const o of puffs) { const t = (k / FRAMES + o.a) % 1, y = o.y + t * 5, big = .5 + .5 * Math.sin(t * Math.PI);
    if (o.d < .3) { const q = o.q * big; p.disc(o.x, y + 1, q, q * .6, W[4]); p.disc(o.x, y, q, q * .6, (u, v) => u + v < .5 ? W[5] : W[4]); continue; } // white where it lands
    const q = (3 + (1 - o.d) * 6) * big; for (let i = -q; i <= q; i++) { const e = Math.abs(i) / q, X = o.x + i, Y = y + (e > .6 ? 1 : 0); if (o.d > .6 && Math.round(i + 20) % 4 === 0) continue; p.set(X, Y, e < .35 && o.d < .6 ? W[5] : W[4]); if (o.d < .55 && e < .7) p.set(X, Y + 1, W[3]); } } // then rafts that stretch and part
  for (let x = 1; x < w - 1; x++) { const n = 2 + Math.round(1.2 + Math.sin(x * .7 + k / FRAMES * TAU) + Math.sin(x * .31 - k / FRAMES * TAU)); for (let y = 0; y < n; y++) p.set(x, y, W[5]); } }); };
const spray = (w, h) => { const r = rng('spray' + w), drops = Array.from({ length: Math.round(w * .5) }, () => ({ x: r() * (w - 2) + 1, a: r(), up: 3 + r() * (h - 4), side: r() * 4 - 2 })); return film(w, h, (p, k) => { for (let x = 0; x < w; x++) { const n = Math.round(2 + 1.5 * Math.sin(x * .55 + k / FRAMES * TAU) + 1.2 * Math.sin(x * .23 - k / FRAMES * TAU)); for (let y = 0; y < n; y++) p.set(x, h - 1 - y, y === n - 1 ? W[4] : W[5]); } for (const o of drops) { const t = (k / FRAMES + o.a) % 1; p.set(o.x + o.side * t, h - 1 - Math.sin(t * Math.PI) * o.up, t < .6 ? W[5] : W[4]); } }); };
// rock that is always wet: dark broken stone, the sky caught on its upper edges, a line of foam where it stands in the water
function wetRock(w, h, seed, moss) { const p = new Pix(w, h), r = rng(seed), c = [INK, 0x47344d, R.stone[1], R.stone[2]], n = 9, rim = Array.from({ length: n }, () => .8 + r() * .34), cx = w / 2, cy = h * .6;
  // faces of the stone: a few flat planes, each with one tone, the higher the lighter
  const top = h * (.2 + r() * .12), split = w * (.34 + r() * .25), slant = (r() - .5) * .7, crack = w * (.62 + r() * .2);
  for (let y = 0; y < h; y++) for (let x = 0; x < w; x++) { const u = (x + .5 - cx) / (w / 2), v = (y + .5 - cy) / (h * .6), t = (Math.atan2(v, u) / TAU + 1) % 1 * n, i = Math.floor(t), e = rim[i % n] + (rim[(i + 1) % n] - rim[i % n]) * (t - i); if (Math.pow(Math.abs(u), 2.6) + Math.pow(Math.abs(v), 2.6) > e) continue;
    const X = x - (y - top) * slant, cap = y < top + Math.abs(X - split) * .32; let k = cap ? 3 : X < split ? 2 : X < crack ? 1 : 0; if (!cap && Math.abs(X - split) < .8) k = 0; if (!cap && y > h * .72 && k > 1) k--; p.set(x, y, c[k]); }
  for (let i = 0; i < w * h / 34; i++) { const x = r.int(1, w - 4), y = r.int(2, h - 3), k = p.get(x, y); if (k >= 0 && p.get(x + 2, y) === k) p.rect(x, y, r.int(2, 3), 1, k === c[3] ? R.blue[3] : k === c[2] ? c[1] : c[2]); }
  p.edge((k, e) => e.r || e.b ? c[0] : e.t ? (e.x % 5 ? R.blue[3] : R.blue[4]) : e.l ? c[2] : undefined);
  if (moss) for (let x = 1; x < w - 1; x++) { let y = 0; while (y < h && p.get(x, y) < 0) y++; const q = 2 + (x * 5 % 7 < 3 ? 2 : 0) + (x % 4 === 0 ? 1 : 0); if (y < h * .45 && (x * 3 % 11) > 1) for (let j = 0; j < q; j++) p.over(x, y + j, R.leaf[j === 0 ? 4 : j < q - 1 ? 3 : 2]); }
  for (let x = 0; x < w; x++) if (p.get(x, h - 1) >= 0) { p.set(x, h - 1, W[(x * 3 % 5) < 3 ? 5 : 4]); if (x % 3 === 0) p.set(x, h - 2, W[4]); } return p; }
export const falls = {
  waterfall: (m, o) => {
    const w = Math.max(2, o.w || 3), wide = Math.round(w * U) + 8, x0 = -wide / 2 / U, x1 = x0 + wide / U, low = -4 / U, high = 20 / U, z = -8 / U, light = { normal: [-.2, .6, .75] }, up = { normal: [0, 1, .15] };
    m.film('fallS' + wide, curtain(wide, 24), FRAMES, FPS, [x0, low, z], [x1, low, z], [x1, high, z], [x0, high, z], light);
    m.film('fallL' + wide, lip(wide, 12), FRAMES, FPS, [x0, high + 1 / U, z], [x1, high + 1 / U, z], [x1, high + 1 / U, z - 12 / U], [x0, high + 1 / U, z - 12 / U], up);
    m.film('fallB' + wide, boil(wide + 8, 34), FRAMES, FPS, [x0 - 4 / U, low + 1 / U, z + 34 / U], [x1 + 4 / U, low + 1 / U, z + 34 / U], [x1 + 4 / U, low + 1 / U, z], [x0 - 4 / U, low + 1 / U, z], up);
    m.film('fallM' + wide, spray(wide, 11), FRAMES, FPS, [x0, low + 1 / U, z + 2 / U], [x1, low + 1 / U, z + 2 / U], [x1, low + 12 / U, z + 2 / U], [x0, low + 12 / U, z + 2 / U], light);
    const rock = (x, y, z, rw, rh, seed, moss) => m.card(x, y, z, 'wet' + seed, () => wetRock(rw, rh, 'wet' + seed, moss), { normal: [-.2, .55, .8] }), s = w / 2;
    // each side: a tall block against the bank, a lower one leaning on it, a small one in the pool
    rock(-s - .12, low, z + 2 / U, 19, 33, 'a', true); rock(-s + .2, low, z + 7 / U, 16, 19, 'c'); rock(-s - .1, low, z + 13 / U, 15, 11, 'g');
    rock(s + .3, low, z + 2 / U, 18, 35, 'b', true); rock(s - .1, low, z + 6 / U, 17, 23, 'd', true); rock(s + .22, low, z + 13 / U, 16, 13, 'h');
    rock(-s * .3, low, z + 5 / U, 13, 16, 'e'); rock(s * .3, high - 3 / U, z + 1 / U, 14, 9, 'f', true); m.foot = [w, 1];
  },
};
