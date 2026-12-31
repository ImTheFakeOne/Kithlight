// The parts houses are made of: walls, roofs, doors, windows, chimneys.
import { Pix, rng, clamp } from './pix.js';
import { R, INK } from './ramps.js';
import { region } from './atlas.js';
import { U, snap } from './mesh.js';
const px = v => Math.round(v * U);
export const WALL = { normal: [-.2, .2, .96] };

/* ---------- walls ---------- */
export function plaster(p, x, y, w, h, ramp, r) {
  p.rect(x, y, w, h, ramp[3]); const n = w * h / 160;
  for (let i = 0; i < n; i++) { const a = x + r.int(0, w - 1), b = y + r.int(0, h - 1), l = r.int(3, 8), k = b > y + h * .62 ? 2 : r.chance(.5) ? 4 : 2; for (let j = 0; j < r.int(1, 3); j++) { const s = r.int(0, 2); for (let q = s; q < l - s; q++) if (a + q < x + w && b + j < y + h) p.set(a + q, b + j, ramp[k]); } }
}
export function planks(p, x, y, w, h, ramp, r, bw = 6) { // upright boards
  for (let i = 0; i < w; i++) { const b = Math.floor(i / bw), q = i % bw, t = 2 + ((b * 7 + 3) % 5 === 0 ? 1 : 0) + ((b * 5 + 1) % 7 === 0 ? -1 : 0); for (let j = 0; j < h; j++) p.set(x + i, y + j, ramp[q === 0 ? 0 : q === 1 ? clamp(t + 1, 0, 5) : t]); }
  for (let i = 0; i < w * h / 70; i++) { const a = x + r.int(1, w - 2), b = y + r.int(1, h - 6), l = r.int(3, 6); if ((a - x) % bw > 1) for (let j = 0; j < l; j++) if (b + j < y + h) p.set(a, b + j, ramp[1]); }
}
export function boards(p, x, y, w, h, ramp, r, bh = 6) { // lying boards
  for (let j = 0; j < h; j++) { const b = Math.floor(j / bh), q = j % bh; for (let i = 0; i < w; i++) p.set(x + i, y + j, ramp[q === bh - 1 ? 0 : q === 0 ? 4 : 3 - ((b * 3 + 1) % 4 === 0 ? 1 : 0)]); let c = r.int(10, 40); while (c < w) { if (q !== bh - 1) p.set(x + c, y + j, ramp[1]); c += r.int(26, 50); } }
  for (let i = 0; i < w * h / 60; i++) { const a = x + r.int(0, w - 8), b = y + r.int(0, h - 1); if ((b - y) % bh > 0 && (b - y) % bh < bh - 1) for (let j = 0; j < r.int(3, 8); j++) if (a + j < x + w) p.set(a + j, b, ramp[2]); }
}
export function masonry(p, x, y, w, h, ramp, r, o = {}) { // rough stones in rows
  p.rect(x, y, w, h, ramp[0]); const rh = o.rh || 6; let j = 0, row = 0;
  while (j < h) { const hh = Math.min(h - j, rh + r.int(-1, 1)); let i = -r.int(0, 6); while (i < w) { const ww = r.int(o.min || 6, o.max || 12), a = Math.max(0, i), b = Math.min(w, i + ww - 1), t = r.pick([2, 2, 3, 3, 3, 1]); for (let v = 0; v < hh - 1; v++) for (let u = a; u < b; u++) { const cor = (u === i || u === i + ww - 2) && (v === 0 || v === hh - 2); if (cor) continue; p.set(x + u, y + j + v, ramp[clamp(v === 0 || u === i ? t + 1 : v === hh - 2 ? t - 1 : t, 0, 5)]); } i += ww; } j += hh; row++; }
}
export function beam(p, x0, y0, x1, y1, t = 4, ramp = R.wood) { // a timber, straight or slanting
  const n = Math.max(Math.abs(x1 - x0), Math.abs(y1 - y0)), up = Math.abs(y1 - y0) >= Math.abs(x1 - x0);
  for (let i = 0; i <= n; i++) { const x = Math.round(x0 + (x1 - x0) * i / n), y = Math.round(y0 + (y1 - y0) * i / n); for (let k = 0; k < t; k++) { const c = k === 0 ? 3 : k === t - 1 ? 1 : (i * 7 + k * 5) % 23 < 2 ? 1 : 2; up ? p.set(x + k, y, ramp[c]) : p.set(x, y + k, ramp[c]); } }
}
export const eaveShade = (p, y, n, x = 0, w = p.w) => { for (let j = 0; j < n; j++) for (let i = x; i < x + w; i++) { const c = p.get(i, y + j); if (c < 0) continue; if (j < n - 2 || (i + j) % 2) p.set(i, y + j, darker(c)); } };
const down = new Map(); for (const k of ['plaster', 'honey', 'blush', 'wood', 'brown', 'stone', 'red', 'blue', 'teal', 'thatch', 'leaf', 'grass']) R[k].forEach((c, i) => { if (!down.has(c)) down.set(c, R[k][Math.max(0, i - 1)]); });
export const darker = c => down.get(c) ?? c;

/* ---------- openings ---------- */
export function windowAt(p, x, y, w, h, o = {}) { // outer size with frame
  const f = o.frame || R.wood, r = rng(x * 31 + y * 7 + w);
  if (o.shutters) for (const s of [0, 1]) { const sw = o.sw || 7, sx = s ? x + w : x - sw, c = o.shutters; p.rect(sx, y, sw, h, c[2]); for (let j = 1; j < h - 1; j++) { p.set(sx + (s ? 1 : 1), y + j, c[3]); if (j % 3 === 0) for (let q = 2; q < sw - 1; q++) p.set(sx + q, y + j, c[1]); } for (let j = 0; j < h; j++) { p.set(sx, y + j, c[1]); p.set(sx + sw - 1, y + j, c[1]); } for (let q = 0; q < sw; q++) { p.set(sx + q, y, c[4]); p.set(sx + q, y + h - 1, c[0]); } }
  p.rect(x, y, w, h, f[1]); p.rect(x + 1, y + 1, w - 2, h - 2, f[4]); p.rect(x + 1, y + h - 2, w - 2, 1, f[2]); const ix = x + 2, iy = y + 2, iw = w - 4, ih = h - 4;
  for (let j = 0; j < ih; j++) for (let i = 0; i < iw; i++) { const d = i + j * 1.0, sheen = (d > ih * .55 && d < ih * .55 + 3) || (d > ih * .55 + 5 && d < ih * .55 + 6); p.set(ix + i, iy + j, j < 2 ? R.blue[1] : sheen ? R.blue[4] : j > ih * .6 ? R.blue[3] : R.blue[2]); p.lit(ix + i, iy + j, j < 2 ? R.lamp[1] : j > ih * .45 && Math.abs(i - iw / 2) < iw * .34 ? R.lamp[3] : R.lamp[2]); }
  if (o.curtain) for (let j = 0; j < ih; j++) { const q = Math.max(1, Math.round((o.curtain.w || 3) * (1 - j / ih * .55))); for (let i = 0; i < q; i++) for (const s of [ix + i, ix + iw - 1 - i]) { p.set(s, iy + j, o.curtain.c[i % 2 ? 2 : 3]); p.lit(s, iy + j, R.lamp[1]); } }
  if (o.inside) { p.stamp(ix + Math.floor(iw / 2 - o.inside[0].length / 2), iy + ih - o.inside.length, o.inside, { x: INK }); o.inside.forEach((s, j) => { for (let i = 0; i < s.length; i++) if (s[i] === 'x') p.lit(ix + Math.floor(iw / 2 - s.length / 2) + i, iy + ih - o.inside.length + j, 0x874a38); }); }
  const mx = o.panes || (iw > 11 ? 2 : 1); for (let k = 1; k < mx + (iw > 6 ? 1 : 0) && k < 4; k++) { const cx = ix + Math.round(iw * k / (mx + (mx === 1 ? 1 : 0))); if (cx < ix + iw - 1) p.rect(cx, iy, 1, ih, f[3]); } p.rect(ix, iy + Math.round(ih * .42), iw, 1, f[3]);
  if (o.box) { const c = o.box, by = y + h; p.rect(x - 2, by, w + 4, 5, R.wood[2]); p.rect(x - 2, by, w + 4, 1, R.wood[4]); p.rect(x - 2, by + 4, w + 4, 1, R.wood[0]); for (let i = x - 3; i < x + w + 3; i++) { const g = 2 + r.int(0, 2); for (let j = 0; j < g; j++) p.set(i, by - 1 - j + (r.chance(.3) ? 2 : 0), R.leaf[r.int(2, 4)]); } for (let i = x - 2; i < x + w + 1; i += r.int(2, 4)) { const j = by - r.int(1, 4); p.set(i, j, c[3]); p.set(i + 1, j, c[2]); p.set(i, j + 1, c[2]); p.set(i + 1, j + 1, c[1]); } for (let i = x; i < x + w; i += r.int(4, 7)) { p.set(i, by + 2, R.leaf[4]); p.set(i, by + 3, R.leaf[3]); p.set(i, by + 4, R.leaf[2]); } }
  else { p.rect(x - 1, y + h, w + 2, 2, f[5]); p.rect(x - 1, y + h + 2, w + 2, 1, f[1]); }
}
export function doorAt(p, x, base, o = {}) { // bottom at base; 46 pixels high, 26 wide
  const w = o.w || 26, h = o.h || 46, y = base - h, c = o.ramp || R.wood, s = o.surround || R.wood, a = o.arch ?? 6, r = rng(x + w * 9);
  const top = i => { const u = (i + .5) / w * 2 - 1; return Math.round(a * (1 - Math.sqrt(Math.max(0, 1 - u * u * .96)))); };
  for (let i = -4; i < w + 4; i++) { const t = Math.round((a + 4) * (1 - Math.sqrt(Math.max(0, 1 - Math.pow((i + .5 - w / 2) / (w / 2 + 4.2), 2))))); for (let j = t - 4; j < h; j++) { const e = i < 0 ? i + 4 : w + 3 - i; const stone = o.surround ? Math.floor((j + 60) / 6) % 2 : 0; p.set(x + i, y + j, i === -4 || j === t - 4 ? s[o.surround ? 4 : 3] : i === w + 3 ? s[1] : o.surround && (j + 60) % 6 === 0 ? s[1] : s[(o.surround ? 3 : 2) - stone]); } }
  for (let i = 0; i < w; i++) for (let j = top(i); j < h; j++) { const b = i % 6, sh = j < top(i) + 3 || i < 2; p.set(x + i, y + j, c[clamp((b === 0 ? 1 : b === 1 ? 4 : 3) - (sh ? 2 : 0) - (j > h - 5 ? 1 : 0), 0, 5)]); }
  for (let i = 0; i < 18; i++) { const a = r.int(2, w - 2), b = r.int(12, h - 8); if (a % 6 > 1) for (let j = 0; j < 4; j++) p.set(x + a, y + b + j, c[2]); }
  for (const j of [Math.round(h * .3), Math.round(h * .78)]) { p.rect(x + 1, y + j, Math.round(w * .55), 2, R.iron[1]); p.rect(x + 1, y + j, Math.round(w * .55), 1, R.iron[3]); }
  if (o.window !== 0) { const cx = x + w / 2, cy = y + h * .34, q = o.window || 5; p.disc(cx, cy, q + 1.5, q + 1.5, c[1]); p.disc(cx, cy, q, q, (u, v, X, Y) => { p.set(X, Y, u + v < -.3 ? R.blue[4] : R.blue[2]); p.lit(X, Y, v > -.2 ? R.lamp[3] : R.lamp[2]); }); p.rect(cx - .5, cy - q, 1, q * 2, c[1]); p.rect(cx - q, cy - .5, q * 2, 1, c[1]); }
  if (o.double) { const c0 = x + (w >> 1); p.rect(c0 - 1, y + 1, 2, h - 1, c[0]); for (const s of [-6, 4]) { p.rect(c0 + s, y + Math.round(h * .5), 2, 6, R.gold[3]); p.set(c0 + s, y + Math.round(h * .5), R.gold[5]); } const n = Math.round(w * .32); for (const j of [Math.round(h * .3), Math.round(h * .78)]) { for (let i = 0; i < Math.round(w * .55); i++) for (let k = 0; k < 2; k++) if (i > n) p.set(x + 1 + i, y + j + k, c[i % 6 === 5 ? 1 : 3]); p.rect(x + w - 1 - n, y + j, n, 2, R.iron[1]); p.rect(x + w - 1 - n, y + j, n, 1, R.iron[3]); } return; }
  p.rect(x + w - 6, y + Math.round(h * .56), 3, 3, R.gold[3]); p.set(x + w - 6, y + Math.round(h * .56), R.gold[5]); p.set(x + w - 4, y + Math.round(h * .56) + 2, R.gold[1]);
}
export function roundWindow(p, cx, cy, q, o = {}) { const f = o.frame || R.wood; p.disc(cx, cy, q + 2.5, q + 2.5, (u, v) => u + v < -.5 ? f[5] : u + v < .5 ? f[3] : f[1]); p.disc(cx, cy, q, q, (u, v, X, Y) => { p.set(X, Y, v < -.55 ? R.blue[1] : Math.abs(u + v) < .22 ? R.blue[4] : v > .3 ? R.blue[3] : R.blue[2]); p.lit(X, Y, v > .1 && Math.abs(u) < .55 ? R.lamp[3] : R.lamp[2]); }); p.rect(cx - .5, cy - q, 1, q * 2, f[2]); p.rect(cx - q, cy - .5, q * 2, 1, f[2]);
  if (o.box) { const r = rng(cx * 3), y = cy + q; for (let i = cx - q - 3; i < cx + q + 3; i++) for (let j = 0; j < 3 + r.int(0, 2); j++) p.set(i, y + 4 - j, R.leaf[r.int(2, 5)]); p.rect(cx - q - 3, y + 5, q * 2 + 6, 4, R.wood[2]); p.rect(cx - q - 3, y + 5, q * 2 + 6, 1, R.wood[4]); p.rect(cx - q - 3, y + 8, q * 2 + 6, 1, R.wood[0]); for (let i = cx - q - 2; i < cx + q + 2; i += r.int(2, 4)) p.stamp(i, y + r.int(-1, 2), ['ab', 'bc'], { a: o.box[3], b: o.box[2], c: o.box[1] }); } }
// cloth over a shop window: striped, with a scalloped hem
export function awning(m, key, x, y, z, w, out, drop, a, b) { const W = px(w), H = px(out + drop), r = region(key, () => { const p = new Pix(W, H + 5); for (let i = 0; i < W; i++) { const s = Math.floor(i / 8), q = i % 8, c = s % 2 ? a : b; for (let j = 0; j < H + (q === 0 || q === 7 ? 2 : q === 1 || q === 6 ? 4 : 5); j++) p.set(i, j, c[j < 2 ? 0 : j < H * .35 ? 1 : j < H ? 2 : 1]); p.set(i, H - 1, c[1]); } p.edge((c, e) => e.b ? INK : undefined); return p; }); const h = 5 / U; m.quad([x - W / 48, y - drop - h, z + out], [x + W / 48, y - drop - h, z + out], [x + W / 48, y, z], [x - W / 48, y, z], r); }
/* ---------- roofs ---------- */
// tile rows seen from the front. sag: how far the ridge hangs in the middle, in pixels
export function roofFront(w, h, ramp, o = {}) {
  const p = new Pix(w, h), r = rng(o.seed || w * 7 + h), sag = o.sag ?? 3, th = 7, tw = 8, wob = o.wob ?? 1.2, f1 = r() * 6, line = x => sag * Math.sin(Math.PI * x / w) + wob * Math.sin(x * .05 + f1), A = o.arch, eave = x => h - 3 + Math.round(.6 * line(x) - sag * .6 + Math.sin(x * .09 + f1) * .6) - (A && Math.abs(x - A[0]) < A[1] ? Math.round(A[2] * (.5 + .5 * Math.cos((x - A[0]) / A[1] * Math.PI))) : 0);
  const rows = Math.ceil(h / (th - 1)) + 1, tone = new Map();
  if (o.style === 'thatch') { const t = thatchFront(w, h, ramp, r, line, eave); mossy(t, r, w, h, o.moss); return t; }
  for (let j = 0; j < rows; j++) for (let i = -1; i <= w / tw + 1; i++) {
    const t = r(); const base = t < .16 ? 2 : t < .9 ? 3 : 4, x0 = i * tw + (j % 2 ? 4 : 0);
    for (let u = 0; u < tw; u++) { const x = x0 + u; if (x < 0 || x >= w) continue; const k = 1 - j / rows, bot = eave(x) - j * (th - 1) + Math.round(line(x) * (1 - k) * .9) - ((u === 0 || u === tw - 1) ? 1 : 0), dip = (i * 5 + j * 3) % 11 === 0 ? 1 : 0;
      for (let v = 0; v < th + 2; v++) { const y = bot - v + dip; if (y < 0) continue; p.set(x, y, ramp[clamp(v === 0 ? 1 : u === tw - 1 ? base - 1 : v === 1 ? base - 1 : u === 0 || (v === 4 && u < 4) ? base + 1 : base, 0, 5)]); } }
  }
  for (let x = 0; x < w; x++) { const t = 1 + Math.round(line(x) + sag * 0), e = eave(x); for (let y = 0; y < t; y++) p.clear(x, y); for (let y = e + 1; y < h; y++) p.clear(x, y); p.set(x, e, ramp[0]);
    const q = x % 11; for (let v = 0; v < 6; v++) p.set(x, t + v, ramp[v === 5 ? 1 : q === 10 ? 1 : v === 0 ? 4 : q === 0 || v === 1 ? 5 : v > 3 ? 3 : 4]); p.set(x, t, ramp[q === 10 ? 1 : 3]); p.set(x, t + 6, ramp[1]); }
  mossy(p, r, w, h, o.moss);
  for (let y = 0; y < h; y++) for (const [x, s] of [[0, 1], [w - 1, -1]]) if (p.get(x, y) >= 0) { p.set(x, y, R.wood[0]); p.set(x + s, y, R.wood[s > 0 ? 3 : 1]); p.set(x + 2 * s, y, R.wood[s > 0 ? 2 : 0]); }
  return p;
}
const mossy = (p, r, w, h, n) => { for (let i = 0; i < (n || 0); i++) { const cx = r.int(10, w - 10), cy = r.int(Math.round(h * .4), h - 14), m = r.int(6, 14); for (let k = 0; k < m; k++) { const x = cx + r.int(-7, 7), y = cy + r.int(-2, 2) + Math.round(Math.abs(x - cx) * .3); for (let q = 0; q < 3; q++) if (p.get(x + q, y) >= 0) { p.set(x + q, y, R.leaf[4 - (k % 2)]); p.over(x + q, y + 1, R.leaf[2]); } } } };
function thatchFront(w, h, ramp, r, line, eave) {
  const p = new Pix(w, h), sh = 20, cut = x => { const d = Math.min(x + .5, w - x - .5); return d >= sh ? 0 : Math.round(sh * (1 - Math.sqrt(1 - Math.pow(1 - d / sh, 2)))); }, drop = x => { const d = Math.min(x, w - 1 - x); return d < 9 ? Math.round((9 - d) * .5) : 0; };
  const T = x => 1 + Math.round(line(x)) + cut(x), E = x => eave(x) - drop(x); for (let x = 0; x < w; x++) for (let y = T(x); y <= E(x); y++) p.set(x, y, ramp[3]);
  for (let y = h; y > 0; y -= 2) for (let x = 0; x < w; x++) if (r.chance(.13)) { const l = r.int(5, 12), c = ramp[r.pick([4, 4, 4, 2, 3])], lean = (x / w - .5) * .25; for (let k = 0; k < l; k++) p.over(x + Math.round(lean * k), y + k, c); }
  for (let k = 1; k <= 2; k++) { const base = h * (.2 + .3 * k); for (let x = 0; x < w; x++) { const y = Math.round(base + line(x) * .8 + cut(x) * .35 + Math.sin(x * .31) * 1.1) + (x * 7 % 5 === 0 ? 2 : x * 3 % 7 === 0 ? 1 : 0); p.over(x, y, ramp[2]); p.over(x, y + 1, ramp[2]); if (x % 3) p.over(x, y + 2, ramp[2]); p.over(x, y - 1, ramp[4]); if (x % 2) p.over(x, y - 2, ramp[5]); } }
  for (let x = 0; x < w; x++) { const e = E(x); for (let v = 0; v < 8; v++) p.over(x, e - v, ramp[v === 0 ? 0 : v < 3 ? ((x * 5 + v) % 4 === 0 ? 0 : 1) : v < 6 ? ((x + v) % 3 ? 2 : 1) : 4]); const t = T(x), z = x % 14; for (let v = 0; v < 11; v++) p.over(x, t + v, ramp[v > 9 ? 1 : v === 0 ? 4 : Math.abs(z - 7) === Math.round(v * .7) ? 2 : v < 4 ? 5 : 4]); if (x % 3 === 0) p.over(x, t + 11, ramp[2]); }
  p.edge((c, e) => e.l ? ramp[2] : e.r ? ramp[1] : undefined); return p;
}
// one side of a gable that faces the player: left half from eave (left) to ridge (right). Seen sheared, so rows run back to front.
export function roofSide(w, h, ramp, o = {}) {
  const p = new Pix(w, h), r = rng(o.seed || w * 3 + h), tw = 7, tl = 9;
  if (o.style === 'thatch') { p.rect(0, 0, w, h, ramp[3]); for (let i = 0; i < w * h / 7; i++) { const x = r.int(0, w), y = r.int(0, h), l = r.int(4, 8), c = r.pick([2, 2, 4, 5, 3]); for (let k = 0; k < l; k++) p.over(x + k, y, ramp[c]); } for (let y = 0; y < h; y++) { for (let k = 0; k < 4; k++) p.set(k, y, ramp[k === 0 ? 0 : (y * 3 + k) % 4 ? 2 : 1]); } }
  else { const cols = Math.ceil(w / (tw - 1)) + 1; for (let j = 0; j < cols; j++) for (let i = -1; i <= h / tl + 1; i++) { const t = r(), base = t < .16 ? 2 : t < .92 ? 3 : 4, y0 = i * tl + (j % 2 ? 4 : 0); for (let v = 0; v < tl; v++) for (let u = 0; u < tw + 1; u++) { const x = j * (tw - 1) + u + (v === 0 || v === tl - 1 ? 1 : 0), y = y0 + v; if (x >= w) continue; p.set(x, y, ramp[clamp(u === 0 ? 1 : v === tl - 1 ? base - 1 : v === 0 ? base + 1 : u === 1 ? base - 1 : base, 0, 5)]); } } }
  if (o.moss) for (let i = 0; i < o.moss; i++) { const cx = r.int(2, w - 4), cy = r.int(4, h - 6); for (let k = 0; k < 10; k++) { const x = cx + r.int(-3, 3), y = cy + r.int(-5, 5); p.over(x, y, R.leaf[k % 3 ? 4 : 3]); p.over(x + 1, y, R.leaf[3]); p.over(x + 1, y + 1, R.leaf[2]); } }
  for (let y = 0; y < h; y++) { const q = y % 11; for (let v = 1; v <= 3; v++) p.set(w - v, y, ramp[q === 10 ? 1 : v === 3 ? 2 : v === 1 ? 5 : 4]); }
  if (!o.flip) return p; const f = new Pix(w, h); f.draw(p, 0, 0, true); return f;
}
/* ---------- putting them together ---------- */
// a house body with the ridge running east to west. x,z: middle. facade(p,W,H) paints the front wall
export function body(m, key, o) {
  const { x, z, w, d, H, R: rise, ramp } = o, ov = o.over ?? .33, x0 = snap(x - w / 2), zf = snap(z + d / 2);
  const f = region(key + ':wall', () => { const p = new Pix(px(w), px(H)); o.facade(p, p.w, p.h); return p; }); m.quad([x0, 0, zf], [x0 + w, 0, zf], [x0 + w, H, zf], [x0, H, zf], f, WALL);
  const ye = snap(H - .2), ze = snap(zf + ov), yr = snap(H + rise), hp = px(yr - ye + ze - z), wp = px(w + ov * 2), X0 = snap(x - wp / 48), X1 = X0 + wp / U, rr = region(key + ':roof', () => { const p = roofFront(wp, hp, ramp, { seed: key, sag: o.sag, moss: o.moss, style: o.style, wob: o.wob, arch: o.arch }); if (o.onRoof) o.onRoof(p); return p; });
  const zr = snap(ze - (hp / U - (yr - ye))); m.quad([X0, ye, ze], [X1, ye, ze], [X1, yr, zr], [X0, yr, zr], rr);
  // the unseen back: never higher on screen than the ridge
  const s = region('hull', () => new Pix(4, 4, 0x47344d)), yb = yr - .15, zb = Math.max(zf - d, zr - yr + H + .1); m.hull(x0, 0, zb, w, H - .1, zf - zb); const q = o.style === 'thatch' ? 1 : 0; m.quad([X1 - q, ye, zb], [X0 + q, ye, zb], [X0 + q, yb, zr], [X1 - q, yb, zr], s); if (q) return { zf, ze, zr, yr, ye }; m.quad([X0 + .1, ye, zb], [X0 + .1, ye, zf], [X0 + .1, yb - .1, zr], [X0 + .1, yb - .1, zr], s); m.quad([X1 - .1, ye, zf], [X1 - .1, ye, zb], [X1 - .1, yb - .1, zr], [X1 - .1, yb - .1, zr], s);
  return { zf, ze, zr, yr, ye };
}
// a gable facing the player, its roof running back `len`
export function gable(m, key, o) {
  const { x, zf, w, H, R: rise, ramp, len } = o, base = o.base || 0, ov = o.over ?? .29, s = rise / (w / 2), W = px(w), HH = px(H + rise), x0 = snap(x - w / 2), zz = snap(zf);
  const f = region(key + ':wall', () => { const p = new Pix(W, HH); o.facade(p, p.w, p.h, px(rise)); for (let i = 0; i < W; i++) { const t = Math.abs(i + .5 - W / 2) * s; for (let y = 0; y < t; y++) p.clear(i, y); } return p; });
  m.quad([x0, base, zz], [x0 + w, base, zz], [x0 + w, base + HH / U, zz], [x0, base + HH / U, zz], f, WALL); if (!o.open) m.hull(x0, base, zz - len, w, H, len - .05);
  const hw = px(w / 2 + ov), yr = snap(base + H + rise + .12), ye = snap(yr - hw / U * s), zo = snap(zz + ov), zb = zz - len, L = px(zo - zb), sag = 0;
  for (const side of [-1, 1]) { const t = region(key + ':side' + side, () => roofSide(hw, L, ramp, { seed: key + side, flip: side > 0, moss: o.moss, style: o.style })); const xe = snap(x + side * hw / U), xm = snap(x); side < 0 ? m.quad([xe, ye, zo], [xm, yr, zo], [xm, yr, zb], [xe, ye, zb], t) : m.quad([xm, yr, zo], [xe, ye, zo], [xe, ye, zb], [xm, yr, zb], t); }
  const bh = px(yr - ye) + 8, b = region(key + ':barge', () => { const p = new Pix(hw * 2, bh), c = o.barge || R.wood; for (let i = 0; i < hw * 2; i++) { const t = Math.round(Math.abs(i + .5 - hw) * s), q = i < hw; for (let k = 0; k < 6; k++) p.set(i, t + k, c[k === 0 ? (q ? 5 : 3) : k === 5 ? 0 : k < 3 ? (q ? 4 : 2) : q ? 3 : 1]); if (i % 9 === 4) p.set(i, t + 3, c[1]); } if (o.finial !== 0) { p.rect(hw - 3, 0, 6, 9, c[2]); p.rect(hw - 3, 0, 1, 9, c[4]); p.rect(hw + 2, 0, 1, 9, c[1]); p.rect(hw - 2, 9, 4, 2, c[1]); } return p; });
  const X = snap(x - hw / U), zq = zo + 1 / U; m.quad([X, yr - bh / U, zq], [X + hw * 2 / U, yr - bh / U, zq], [X + hw * 2 / U, yr, zq], [X, yr, zq], b);
  return { zo, yr, ye };
}
export function chimney(m, x, y, z, h, o = {}) { const k = 'chim' + h + (o.brick ? 'b' : ''), c = o.brick ? R.red : R.stone;
  const f = region(k, () => { const p = new Pix(16, px(h)), r = rng(k); masonry(p, 1, 4, 14, p.h - 4, c, r, { rh: 5, min: 5, max: 8 }); p.rect(0, 0, 16, 4, c[2]); p.rect(0, 0, 16, 1, c[4]); p.rect(0, 3, 16, 1, c[0]); p.rect(1, 4, 14, 2, c[1]); p.rect(14, 4, 1, p.h, c[1]); p.rect(1, 6, 1, p.h, c[3]); return p; }), t = region(k + 't', () => { const p = new Pix(16, 7, c[3]); p.rect(0, 0, 16, 1, c[4]); p.rect(0, 0, 1, 7, c[4]); return p; });
  m.block(x, snap(y), z, f, t); m.card(x, y + h, z + .02, 'chpot', () => { const p = new Pix(10, 10), q = R.red; p.rect(1, 2, 8, 8, q[2]); p.rect(1, 2, 2, 8, q[3]); p.rect(7, 2, 2, 8, q[1]); p.rect(0, 1, 10, 3, q[3]); p.rect(0, 1, 10, 1, q[4]); p.rect(0, 3, 10, 1, q[1]); p.rect(2, 0, 6, 2, INK); return p; }); m.smoke.push({ x, y: y + h + .4, z }); }
export function ivy(p, x, y0, y1, w, r, flowers) { for (let i = 0; i < (y1 - y0) * w / 9; i++) { const t = Math.pow(r(), .7), y = y1 - (y1 - y0) * t, q = w * (1 - t * .75), a = x + (r() - .5) * q + Math.sin(y * .15) * 3, c = r.int(1, 4); p.stamp(Math.round(a), Math.round(y), r.pick([['.a.', 'abb', '.c.'], ['aa', 'bc'], ['ab.', 'bbc', '.c.']]), { a: R.leaf[c + 1], b: R.leaf[c], c: R.leaf[c - 1] }); if (flowers && r.chance(.09)) { p.set(a, y, flowers[3]); p.set(a + 1, y, flowers[2]); p.set(a, y + 1, flowers[2]); } } }
