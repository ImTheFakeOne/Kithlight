// The ground, painted in code. materials() gives tiling pictures, 96 pixels for 4 units. paintGround() paints a whole map at once with grown-together borders.
import { Pix, rng, clamp, hash } from './props/pix.js';
import { R } from './props/ramps.js';
const S = 96;
const tile = (seed, f) => { const p = new Pix(S, S); p.wrap = true; f(p, rng(seed)); return p; };
// spots that keep their distance on the tile
function spots(r, n, gap) { const l = []; for (let i = 0; i < n * 30 && l.length < n; i++) { const x = r.int(0, S - 1), y = r.int(0, S - 1); if (l.every(([a, b]) => { const u = Math.min(Math.abs(a - x), S - Math.abs(a - x)), v = Math.min(Math.abs(b - y), S - Math.abs(b - y)); return u * u + v * v > gap * gap; })) l.push([x, y]); } return l; }
const BLADES = [['a...a', '.b.b.', '.bcb.', '..c..'], ['.a...', '.b.a.', 'cb.b.', '.cbc.'], ['a.a', 'bcb', '.c.'], ['..a.', 'a.b.', 'bcb.', '.cc.'], ['.a.a.a', '.b.b.b', 'cbcbc.', '.cccc.']];
const G = R.grass;
function turf(p, r, o = {}) {
  p.rect(0, 0, S, S, G[3]);
  for (const [x, y] of spots(r, o.patch ?? 7, 22)) { const n = r.int(3, 5); for (let k = 0; k < n; k++) { const a = x + r.int(-8, 8), b = y + r.int(-5, 5), w = r.int(5, 11); for (let j = 0; j < 3; j++) for (let i = j === 1 ? 0 : 2; i < (j === 1 ? w : w - 2); i++) if (r.chance(.93)) p.set(a + i, b + j, o.patchTone ?? 0x6ea84e); } }
  for (const [x, y] of spots(r, o.dark ?? 26, 11)) p.stamp(x, y, r.pick(BLADES), { a: G[3], b: G[2], c: G[2] }, r.chance(.5));
  for (const [x, y] of spots(r, o.light ?? 16, 14)) p.stamp(x, y, r.pick(BLADES), { a: G[4], b: G[4], c: G[2] }, r.chance(.5));
  for (const [x, y] of spots(r, 14, 12)) p.set(x, y, G[4]);
}
const FL = { white: [0xfff7d6, 0xffbd4a, 0xdcd3b8], rose: [0xee8ba8, 0xffe88c, 0xc2528a], blue: [0xc5a5e3, 0xfff7d6, 0x8f6cc4], gold: [0xffe88c, 0xf58432, 0xffbd4a] };
const CLOVER = [['.a.a.', 'aabaa', '.bcb.', '.aca.', '..b..'], ['aa.', 'aab', '.bc'], ['.aa.', 'abba', '.bc.']];
const bloom = (p, x, y, k, big) => { const c = FL[k]; big ? p.stamp(x, y, ['.a.', 'aba', '.c.'], { a: c[0], b: c[1], c: c[2] }) : p.stamp(x, y, ['aa', 'ac'], { a: c[0], c: c[2] }); p.set(x + 1, y + (big ? 3 : 2), G[2]); };
function pebbles(p, r, n, gap, c) { for (const [x, y] of spots(r, n, gap)) { const w = r.int(2, 4); p.rect(x, y, w, 1, c[1]); p.rect(x - (w > 2 ? 1 : 0), y + 1, w + (w > 2 ? 2 : 0), 1, c[0]); p.rect(x, y + 2, w, 1, c[2]); } }
function streaks(p, r, n, c, a = 4, b = 10) { for (const [x, y] of spots(r, n, 7)) { const w = r.int(a, b); p.rect(x, y, w, 1, c); if (w > 6) p.rect(x + 2, y + 1, w - 4, 1, c); } }
const P = R.path, T = R.stone, E = R.brown;
const PAINT = {
  grass: [1, 2, 3].map(k => () => tile('grass' + k, (p, r) => { turf(p, r, { dark: 20 + k * 4, light: 10 + k * 3 }); if (k === 2) for (const [x, y] of spots(r, 4, 30)) bloom(p, x, y, 'white'); })),
  meadow: [() => tile('meadow', (p, r) => { turf(p, r, { dark: 34, light: 30 }); for (const [x, y] of spots(r, 26, 13)) { const k = r.pick(['white', 'white', 'gold', 'rose', 'blue']); for (let i = 0; i < r.int(1, 3); i++) bloom(p, x + r.int(-5, 5), y + r.int(-4, 4), k, r.chance(.4)); } })],
  path: [() => tile('path', (p, r) => { p.rect(0, 0, S, S, P[3]); streaks(p, r, 34, P[4]); streaks(p, r, 22, P[2], 3, 7); pebbles(p, r, 9, 20, [P[2], P[5], P[1]]); })],
  dirt: [() => tile('dirt', (p, r) => { p.rect(0, 0, S, S, P[2]); streaks(p, r, 30, P[3]); streaks(p, r, 26, P[1], 3, 7); pebbles(p, r, 10, 18, [T[3], T[4], P[0]]); })],
  cobble: [() => tile('cobble', (p, r) => { p.rect(0, 0, S, S, T[2]); let y = 0; for (const rh of [8, 7, 8, 9, 8, 8, 7, 9, 8, 8, 8, 8]) { let x = r.int(0, 6); const e = x + S; while (x < e - 3) { let w = r.int(7, 13); if (e - x - w < 6) w = e - x; const t = r.pick([3, 3, 3, 3, 3, 4, 2]);
      for (let j = 0; j < rh - 1; j++) for (let i = 0; i < w - 1; i++) { if ((i === 0 || i === w - 2) && (j === 0 || j === rh - 2)) continue; p.set(x + i, y + j, T[t === 2 ? 2 : j === 0 && i < w * .6 ? t + 1 : t]); } if (t === 2) p.rect(x + 1, y, w - 3, 1, T[3]); for (let i = 1; i < w - 1; i++) p.set(x + i, y + rh - 1, T[1]); if (r.chance(.4)) p.set(x + w - 1, y + rh - 2, T[1]); if (r.chance(.2)) p.rect(x + 2, y + 2 + r.int(0, 2), r.int(2, 4), 1, T[Math.max(2, t - 1)]); x += w; } y += rh; }
    for (const [a, b] of spots(r, 9, 20)) for (let k = 0; k < 9; k++) { const x = a + r.int(-4, 4), q = b + r.int(-3, 3); if (p.get(x, q) === T[1]) p.set(x, q, G[2 + k % 2]); } })],
  plank: [() => tile('plank', (p, r) => boardsH(p, r, R.wood, 8))],
  'floor-wood': [() => tile('floorwood', (p, r) => boardsH(p, r, [0x5b3032, 0x874a38, 0x966544, 0xbd8b57, 0xdcb578, 0xf1d9a2], 12, true))],
  'floor-stone': [() => tile('floorstone', (p, r) => { p.rect(0, 0, S, S, T[1]); for (let j = 0; j < 4; j++) for (let i = 0; i < 4; i++) { const x = i * 24 + (j % 2 ? 12 : 0), t = r.pick([2, 3, 3]); for (let v = 0; v < 23; v++) for (let u = 0; u < 23; u++) p.set(x + u, j * 24 + v, T[v === 0 || u === 0 ? t + 1 : v === 22 || u === 22 ? t - 1 : t]); for (let k = 0; k < 4; k++) p.rect(x + r.int(3, 16), j * 24 + r.int(3, 19), r.int(2, 5), 1, T[t + (k % 2 ? 1 : -1)]); } })],
  sand: [() => tile('sand', (p, r) => { p.rect(0, 0, S, S, P[4]); for (const [x, y] of spots(r, 20, 15)) { const w = r.int(6, 14); for (let i = 0; i < w; i++) p.set(x + i, y + Math.round(Math.sin(i / w * Math.PI) * -2), P[3]); } for (const [x, y] of spots(r, 14, 14)) p.rect(x, y, r.int(2, 5), 1, P[5]); pebbles(p, r, 4, 26, [T[4], T[5], P[2]]); })],
  field: [() => tile('field', (p, r) => { for (let y = 0; y < S; y++) for (let x = 0; x < S; x++) { const q = (y + Math.round(Math.sin(x * Math.PI * 2 / S * 2) * .8) + S) % 12; p.set(x, y, E[q < 1 ? 4 : q < 5 ? 3 : q < 9 ? 2 : 1]); } for (const [x, y] of spots(r, 90, 6)) { const c = p.get(x, y); p.rect(x, y, r.int(2, 4), 1, c === E[3] ? E[4] : c === E[1] ? E[2] : E[3]); } })],
  water: [() => tile('water', (p, r) => { const W = R.water; p.rect(0, 0, S, S, W[3]); for (const [x, y] of spots(r, 18, 16)) { const w = r.int(7, 16); for (let i = 0; i < w; i++) { p.set(x + i, y + Math.round(-Math.sin(i / w * Math.PI) * 2), W[2]); } } for (const [x, y] of spots(r, 9, 22)) { p.rect(x, y, r.int(4, 8), 1, W[4]); p.rect(x + 2, y - 1, 2, 1, W[5]); } })],
  deep: [() => tile('deep', (p, r) => { const W = R.water; p.rect(0, 0, S, S, W[2]); for (const [x, y] of spots(r, 18, 16)) { const w = r.int(8, 18); for (let i = 0; i < w; i++) p.set(x + i, y + Math.round(-Math.sin(i / w * Math.PI) * 2), W[1]); } for (const [x, y] of spots(r, 6, 28)) p.rect(x, y, r.int(4, 8), 1, W[3]); })],
  stone: [() => tile('stone', (p, r) => { p.rect(0, 0, S, S, T[3]); for (const [x, y] of spots(r, 22, 13)) { const w = r.int(6, 15); p.rect(x, y, w, 1, T[4]); p.rect(x + 1, y + 1, w - 3, 1, T[4]); } for (const [x, y] of spots(r, 9, 22)) { let a = x, b = y; for (let k = 0; k < r.int(8, 18); k++) { p.set(a, b, T[1]); p.set(a, b + 1, T[2]); a += 1; b += r.int(-1, 1); } } streaks(p, r, 16, T[2], 3, 7); })],
  forest: [() => tile('forest', (p, r) => { p.rect(0, 0, S, S, E[2]); streaks(p, r, 26, E[1], 4, 9); streaks(p, r, 18, E[3], 3, 7); for (const [x, y] of spots(r, 46, 9)) { const c = r.pick([[G[1], G[2]], [G[2], G[3]], [0x8a5a2c, 0xc98f36], [0x874a38, 0xb56f45]]); p.stamp(x, y, r.pick([['.a.', 'aab', '.b.'], ['aa.', '.ab'], ['.aa', 'ab.']]), { a: c[1], b: c[0] }); } for (const [x, y] of spots(r, 8, 24)) p.stamp(x, y, r.pick(BLADES), { a: G[3], b: G[2], c: G[1] }); })],
  moss: [() => tile('moss', (p, r) => { p.rect(0, 0, S, S, G[2]); for (const [x, y] of spots(r, 40, 9)) { const w = r.int(3, 5); p.disc(x, y, w, w * .7, (u, v) => u + v < -.5 ? G[4] : u + v < .4 ? G[3] : G[1]); } for (const [x, y] of spots(r, 20, 12)) p.set(x, y, G[5]); })],
};
PAINT.woods = PAINT.forest; PAINT.board = PAINT.plank; PAINT['forest-floor'] = PAINT.forest; PAINT.tilled = PAINT.field; PAINT['water-deep'] = PAINT.deep; PAINT.shallow = PAINT.water;
function boardsH(p, r, c, bh, calm) { for (let b = 0; b < S / bh; b++) { const y = b * bh, t = 3 - (b % 3 === 1 ? 1 : 0) - (calm ? 0 : 0); p.rect(0, y, S, bh, c[t]); p.rect(0, y, S, 1, c[t + 1]); p.rect(0, y + bh - 1, S, 1, c[0]); const j = r.int(0, S); p.rect(j, y, 1, bh - 1, c[0]); p.rect(j + 1, y + 1, 1, bh - 2, c[t + 1]); p.set(j - 2, y + 2, c[1]); p.set(j + 3, y + 2, c[1]); for (let k = 0; k < (calm ? 4 : 6); k++) p.rect(r.int(0, S), y + r.int(1, bh - 2), r.int(5, 14), 1, c[k % 2 ? t - 1 : t + 1]); } }
// cliffs: 4 units wide, 4 high, the top row is the top of the cliff
const FACE = {
  earth: () => { const p = new Pix(S, S); p.wrap = true; const r = rng('cliffe'), c = R.cliff; cliff(p, r, c); return p; },
  stone: () => { const p = new Pix(S, S); p.wrap = true; const r = rng('cliffs'), c = [0x47344d, ...T]; cliff(p, r, c); return p; },
};
function cliff(p, r, c) { // upright slabs, broken into ledges every unit, light on the upper left
  for (let y = 0; y < S; y++) for (let x = 0; x < S; x++) p.set(x, y, c[2]);
  for (let row = 0; row < 4; row++) { let x = r.int(0, 8); const e = x + S; while (x < e) { let w = r.int(9, 19); if (e - x - w < 8) w = e - x; const y0 = row * 24 + r.int(-3, 3), h = 24 + r.int(0, 5), t = r.pick([3, 3, 4, 2]); for (let j = 0; j < h; j++) for (let i = 0; i < w; i++) { const cut = j < 3 && (i < 3 - j || i > w - 4 + j); if (cut) continue; const u = i / w; let k = u < .16 ? t + 1 : u < .55 ? t : u < .82 ? t - 1 : t - 2; if (j < 2) k = t + 2; if (j > h - 4) k--; p.set(x + i, y0 + j, c[clamp(k, 0, 5)]); } for (let q = 0; q < 3; q++) { const a = x + r.int(2, Math.max(3, w - 5)), b = y0 + r.int(5, 19); p.rect(a, b, r.int(2, 5), 1, c[clamp(t - 2, 0, 5)]); p.rect(a, b + 1, 2, 1, c[clamp(t + 1, 0, 5)]); } x += w; } }
}
function lip(seed) { const p = new Pix(S, 12), r = rng(seed); for (let x = 0; x < S; x++) { const h = 4 + Math.round(2 * Math.sin(x * Math.PI * 2 / 32 + 1) + Math.sin(x * Math.PI * 2 / 12)) + (x % 3 === 0 ? 2 : 0) + ((x * 7) % 5 === 0 ? 1 : 0); for (let y = 0; y < Math.min(12, h); y++) p.set(x, y, y === 0 ? G[4] : y >= h - 1 ? G[1] : y >= h - 3 ? G[2] : G[3]); } return p; }
const cache = new Map();
export function groundPix(name, k = 0) { const l = PAINT[name] || PAINT.grass, key = name + k % l.length; let p = cache.get(key); if (!p) cache.set(key, p = l[k % l.length]()); return p; }
export function materials() { const out = {}, side = { earth: FACE.earth().canvas(), stone: FACE.stone().canvas() }, edge = lip('lip').canvas(); for (const k in PAINT) { out[k] = { top: groundPix(k).canvas(), side: ['stone', 'cobble', 'floor-stone', 'moss'].includes(k) ? side.stone : side.earth }; if (['grass', 'meadow', 'moss', 'forest', 'woods'].includes(k)) out[k].edge = edge; } out.grass1 = out.grass; out.grass2 = { ...out.grass, top: groundPix('grass', 1).canvas() }; out.grass3 = { ...out.grass, top: groundPix('grass', 2).canvas() }; out['cliff-earth'] = { top: out.dirt.top, side: side.earth }; out['cliff-stone'] = { top: out.stone.top, side: side.stone }; return out; }

/* ---------- a whole map in one painting ---------- */
const RANK = { deep: 0, water: 1, sand: 2, field: 3, dirt: 4, path: 5, stone: 6, cobble: 7, forest: 8, woods: 8, moss: 9, grass: 10, meadow: 11, plank: 20, 'floor-wood': 20, 'floor-stone': 20 };
const SOFT = new Set(['grass', 'meadow', 'moss', 'forest', 'woods']);
function field(seed) { const g = 64, r = rng(seed), v = Float32Array.from({ length: g * g }, () => r()); return (x, y) => { const a = Math.floor(x), b = Math.floor(y), u = x - a, w = y - b, s = t => t * t * (3 - 2 * t), q = (i, j) => v[((j % g + g) % g) * g + (i % g + g) % g]; const m = (p, q, t) => p + (q - p) * s(t); return m(m(q(a, b), q(a + 1, b), u), m(q(a, b + 1), q(a + 1, b + 1), u), w); }; }
export function paintGround({ w, h, at, seed = 1 }) {
  const W = w * 24, H = h * 24, out = new Pix(W, H), D = out.d, names = [], ids = new Map(), cw = w + 6, cell = new Int16Array(cw * (h + 6)), id = n => { if (!n) return -1; let i = ids.get(n); if (i === undefined) { i = names.length; ids.set(n, i); names.push(n); } return i; };
  for (let z = -3; z < h + 3; z++) for (let x = -3; x < w + 3; x++) cell[(z + 3) * cw + x + 3] = id(at(clamp(x, 0, w - 1), clamp(z, 0, h - 1)));
  const n1 = field(seed), n2 = field(seed + 7), n3 = field(seed + 13), own = new Int16Array(W * H), C = (x, z) => cell[(z + 3) * cw + x + 3], RK = n => n === 'meadow' ? 10 : RANK[n] ?? 10;
  const rankOf = Int8Array.from(names, RK), softOf = Uint8Array.from(names, n => SOFT.has(n) ? 1 : 0), hardOf = Uint8Array.from(names, n => (RANK[n] ?? 10) >= 20 ? 1 : 0), hard = i => i < 0 || hardOf[i] === 1;
  // most cells lie among their own kind: those take the tile as it is, only the others are worked out by pixel
  const same = new Uint8Array(w * h), pics = names.map(n => (PAINT[n] || PAINT.grass).map((_, k) => groundPix(n, k).d));
  for (let z = 0; z < h; z++) for (let x = 0; x < w; x++) { const v = C(x, z); let s = 1; for (let j = -1; j < 2 && s; j++) for (let i = -1; i < 2; i++) if (C(x + i, z + j) !== v) { s = 0; break; } same[z * w + x] = s; const y0 = z * 24, x0 = x * 24; for (let j = 0; j < 24; j++) own.fill(v, (y0 + j) * W + x0, (y0 + j) * W + x0 + 24); }
  for (let cz = 0; cz < h; cz++) for (let cx = 0; cx < w; cx++) { const here = C(cx, cz); if (same[cz * w + cx] || hard(here)) continue; const y0 = cz * 24, x0 = cx * 24;
    for (let y = y0; y < y0 + 24; y++) for (let x = x0; x < x0 + 24; x++) { // corners round off and lines wander: the four nearest cells vote, seen from a spot that drifts
      const jx = (n1(x / 46, y / 46) - .5) * 26 + (n2(x / 11, y / 11) - .5) * 3, jy = (n2(x / 46 + 9, y / 46) - .5) * 26 + (n1(x / 11, y / 11 + 9) - .5) * 3, X = (x + .5 + jx) / 24 - .5, Y = (y + .5 + jy) / 24 - .5, X0 = Math.floor(X), Y0 = Math.floor(Y), fu = X - X0, fv = Y - Y0;
      let a = C(X0, Y0), b = C(X0 + 1, Y0), c = C(X0, Y0 + 1), d = C(X0 + 1, Y0 + 1); if (hard(a)) a = here; if (hard(b)) b = here; if (hard(c)) c = here; if (hard(d)) d = here; let v = a;
      if (a !== b || a !== c || a !== d) { const qa = (1 - fu) * (1 - fv), qb = fu * (1 - fv), qc = (1 - fu) * fv, qd = fu * fv, sa = qa + (b === a ? qb : 0) + (c === a ? qc : 0) + (d === a ? qd : 0), sb = qb + (c === b ? qc : 0) + (d === b ? qd : 0), sc = qc + (d === c ? qd : 0); let best = sa; if (b !== a && sb > best) { best = sb; v = b; } if (c !== a && c !== b && sc > best) { best = sc; v = c; } if (d !== a && d !== b && d !== c && qd > best) v = d; }
      own[y * W + x] = v; } }
  for (let y = 0; y < H; y++) { const ty = y % S * S; let lk = 0, lv = -9; for (let x = 0; x < W; x++) { const v = own[y * W + x]; if (v < 0) continue; const l = pics[v]; let k = 0; if (l.length > 1) { if (v !== lv || (x & 3) === 0) { const q = n3(x / 90, y / 90); lk = q < .4 ? 0 : q < .62 ? 1 : 2; lv = v; } k = lk; } D[y * W + x] = l[k][ty + x % S]; } }
  // borders: the higher one overlaps, with a light lip and a shadow under it
  const rank = new Int8Array(W * H), nm = (x, y) => names[own[clamp(y, 0, H - 1) * W + clamp(x, 0, W - 1)]]; for (let i = 0; i < rank.length; i++) rank[i] = own[i] < 0 ? -1 : rankOf[own[i]];
  for (let cz = 0; cz < h; cz++) for (let cx = 0; cx < w; cx++) { if (same[cz * w + cx]) { let calm = 1; for (let j = -1; j < 2 && calm; j++) for (let i = -1; i < 2; i++) { const a = cx + i, b = cz + j; if (a >= 0 && b >= 0 && a < w && b < h && !same[b * w + a]) { calm = 0; break; } } if (calm) continue; }
    for (let y = cz * 24; y < cz * 24 + 24; y++) for (let x = cx * 24; x < cx * 24 + 24; x++) { const o = y * W + x, me = rank[o]; if (me < 0 || me >= 20) continue; const up = y ? rank[o - W] : me, dn = y < H - 1 ? rank[o + W] : me, lf = x ? rank[o - 1] : me, rt = x < W - 1 ? rank[o + 1] : me, d2 = y < H - 2 ? rank[o + 2 * W] : dn, u2 = y > 1 ? rank[o - 2 * W] : up;
      if (softOf[own[o]]) { if (dn < me && dn >= 0) out.set(x, y, G[1]); else if ((d2 < me && d2 >= 0) || (lf < me && lf >= 0) || (rt < me && rt >= 0)) out.set(x, y, G[2]); else if (up < me && up >= 0) out.set(x, y, G[4]); }
      else if (up > me && up < 20 && softOf[own[o - W]]) out.set(x, y, shade(out.get(x, y))); else if (u2 > me && u2 < 20 && softOf[own[o - 2 * W]] && (x + y) % 2) out.set(x, y, shade(out.get(x, y)));
      else if (names[own[o]] === 'cobble' && ((dn < me && dn >= 0) || (rt < me && rt >= 0))) out.set(x, y, T[1]); } }
  const r = rng(seed + 99), soft = (x, y) => SOFT.has(nm(x, y)), rim = (x, y) => { const b = nm(x, y); return b && !SOFT.has(b) && RANK[b] < 20 && RANK[b] > 1; }, blade = (x, y, d) => out.stamp(x, y, r.pick(BLADES), d ? { a: G[3], b: G[2], c: G[1] } : { a: G[4], b: G[3], c: G[2] }, r.chance(.5));
  // long grass, clover and flowers gather in patches; between them it stays calm
  for (let i = 0; i < W * H / 46; i++) { const x = r.int(3, W - 8), y = r.int(3, H - 7); if (nm(x, y) !== 'grass' || nm(x + 5, y + 4) !== 'grass') continue; const q = n1(x / 64 + 3, y / 52), k = n2(x / 40 + 20, y / 34);
    if (q > .68) blade(x, y, r.chance(.72)); else if (k > .74 && i % 2) { const c = r.pick(CLOVER); out.stamp(x, y, c, { a: G[4], b: G[3], c: G[2] }); if (r.chance(.12)) bloom(out, x + 1, y - 1, 'white'); } else if (q < .2 && i % 5 === 0) bloom(out, x, y, k > .5 ? 'white' : 'gold'); }
  // grass hangs over the rims, small stones lie along them
  const lone = new Uint8Array(w * h); for (let cz = 0; cz < h; cz++) for (let cx = 0; cx < w; cx++) { let c = 1; for (let j = -1; j < 2 && c; j++) for (let i = -1; i < 2; i++) if (!same[clamp(cz + j, 0, h - 1) * w + clamp(cx + i, 0, w - 1)]) { c = 0; break; } lone[cz * w + cx] = c; }
  for (let y = 4; y < H - 6; y++) for (let x = 4; x < W - 7; x++) { if (lone[Math.floor(y / 24) * w + Math.floor(x / 24)]) { x += 23 - x % 24; continue; } if (!soft(x, y)) { if (rim(x, y) && r.chance(.014) && (soft(x, y - 5) || soft(x - 5, y) || soft(x + 6, y) || soft(x, y + 5)) && nm(x, y) !== 'field') { const t = nm(x, y) === 'cobble' ? 0 : 1, w = r.int(2, 4); out.rect(x, y, w, 1, T[4 - (t ^ 1)]); out.rect(x - 1, y + 1, w + 1, 1, T[3 - (t ^ 1)]); out.rect(x, y + 2, w, 1, T[1]); } continue; }
    if (n3(x / 38, y / 38 + 30) < .5) continue; if (rim(x, y + 2) && r.chance(.3)) blade(x - 2, y + r.int(0, 2), r.chance(.3)); else if (rim(x, y - 2) && r.chance(.2)) blade(x - 2, y - 3, r.chance(.4)); else if ((rim(x + 2, y) || rim(x - 2, y)) && r.chance(.13)) blade(x - 2, y - 2, r.chance(.4)); }
  return out.canvas();
}
const DARK = new Map(); for (const k of ['path', 'stone', 'brown', 'water']) R[k].forEach((c, i) => DARK.set(c, R[k][Math.max(0, i - 1)])); DARK.set(P[0], E[1]);
const shade = c => DARK.get(c) ?? c;
