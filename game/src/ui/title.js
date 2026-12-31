// The title over the living town.
import { makeCanvas } from './kit.js';
import { MAPS } from '../world/index.js';
import { phone } from './hud.js';
import { settingsPage, savesPage } from './journal.js';
const ease = t => 1 - (1 - Math.min(1, Math.max(0, t))) ** 3, BAYER = [0, 8, 2, 10, 12, 4, 14, 6, 3, 11, 1, 9, 15, 7, 13, 5];

// ---------- the word ----------
// Strokes are [x, y, thickness] points; a list of four points after 'c' is a curve. The l is a lamp post that bends over, and what hangs from it is the dot of the i.
const LETTERS = [
  [[6, 14, 4.2], [6, 57, 4.4]], ['c', [27, 14, 3.2], [22, 26, 3.6], [15, 33, 3.8], [8, 37, 3.4]], ['c', [13, 34, 3.4], [18, 40, 4], [22, 54, 4.2], [31, 57, 2.6]], // K
  [[41, 35, 3.8], [41, 57, 4.2]], // i
  ['c', [57, 21, 3.4], [56, 40, 4], [54, 60, 4.2], [67, 56, 2.6]], [[49, 34, 2.8], [66, 33, 2.6]], // t
  [[77, 11, 3.6], [77, 57, 4.2]], ['c', [78, 43, 3], [83, 31, 3.6], [96, 30, 4], [95, 46, 4]], [[95, 45, 4], [95, 57, 4.2]], // h
  [[110, 57, 4.4], [110, 18, 3.6]], ['c', [110, 19, 3.6], [109, 2, 3], [128, -1, 2.6], [131, 9, 1.8]], // l, the lamp post
  [[131, 38, 3.8], [131, 57, 4.2]], // i
  ['c', [162, 37, 3], [148, 28, 3.8], [139, 40, 4.2], [144, 51, 4.2]], ['c', [144, 51, 4.2], [149, 60, 3.8], [160, 55, 3], [163, 44, 2.8]], ['c', [164, 34, 3.6], [165, 55, 4.2], [166, 74, 4], [152, 73, 3.4]], [[153, 73, 3.4], [143, 69, 2.2]], // g
  [[179, 11, 3.6], [179, 57, 4.2]], ['c', [180, 43, 3], [185, 31, 3.6], [198, 30, 4], [197, 46, 4]], [[197, 45, 4], [197, 57, 4.2]], // h
  ['c', [213, 21, 3.4], [212, 40, 4], [210, 60, 4.2], [223, 56, 2.6]], [[205, 34, 2.8], [222, 33, 2.6]], // t
], LW = 236, LH = 88, OX = 6, OY = 6, HANG = [131, 10];
const LANTERN = `
.....kkk.....
....k...k....
....k...k....
...kkkkkkk...
..kggbbbgdk..
.kgbbyybbgdk.
kkkkkkkkkkkkk
.kyybkyykbok.
.kywwkwwkyok.
.kywwkwwkyok.
.kywwkwwkyok.
.kyywkwykyok.
.kbyykyykbok.
kkkkkkkkkkkkk
.kdgggggddk..
..kkdgdkkk...
....kkkk.....`.trim().split('\n').map(s => s.trim()), LC = { k: 'ink1', d: 'gold1', g: 'gold2', b: 'fire3', y: 'fire4', w: 'light', o: 'fire2' };
let drawn = null;
function word(kit) {
  if (drawn) return drawn; const segs = []; for (const s of LETTERS) { let pts = s; if (s[0] === 'c') { const [, a, b, c, d] = s; pts = []; for (let i = 0; i <= 14; i++) { const t = i / 14, u = 1 - t; pts.push([0, 1, 2].map(k => u * u * u * a[k] + 3 * u * u * t * b[k] + 3 * u * t * t * c[k] + t * t * t * d[k])); } } for (let i = 1; i < pts.length; i++) segs.push([pts[i - 1], pts[i]]); }
  const field = new Float32Array(LW * LH).fill(99); for (let y = 0; y < LH; y++) for (let x = 0; x < LW; x++) { const px = x - OX, py = y - OY; let m = 99; for (const [a, b] of segs) { if (px < Math.min(a[0], b[0]) - 9 || px > Math.max(a[0], b[0]) + 9) continue; const dx = b[0] - a[0], dy = b[1] - a[1], t = Math.max(0, Math.min(1, ((px - a[0]) * dx + (py - a[1]) * dy) / (dx * dx + dy * dy || 1))), d = Math.hypot(px - a[0] - dx * t, py - a[1] - dy * t) - a[2] - (b[2] - a[2]) * t; if (d < m) m = d; } const spark = Math.abs(px - 41) + Math.abs(py - 23) - 4.4; field[y * LW + x] = Math.min(m, spark); }
  const c = makeCanvas(LW, LH), g = c.getContext('2d'), at = (x, y) => x < 0 || y < 0 || x >= LW || y >= LH ? 99 : field[y * LW + x], put = (x, y, n) => { g.fillStyle = kit.colour(n); g.fillRect(x, y, 1, 1); };
  for (let y = 0; y < LH; y++) for (let x = 0; x < LW; x++) {
    const d = at(x, y); if (d >= 0) { if (d < 2.1) put(x, y, 'ink1'); else if (at(x, y - 1) < 2.1 || at(x, y - 2) < 2.1 || at(x, y - 3) < 2.1) put(x, y, 'ink2'); continue; }
    // Lit by the lantern: brighter near it, and on the side that faces it.
    const lx = HANG[0] + OX - x, ly = HANG[1] + 12 + OY - y, l = Math.hypot(lx, ly), gx = at(x + 1, y) - at(x - 1, y), gy = at(x, y + 1) - at(x, y - 1), n = Math.hypot(gx, gy) || 1, facing = (gx * lx + gy * ly) / n / (l || 1), rim = Math.max(0, 1 + d / 2.2), q = 2.9 - l / 62 + facing * rim * 1.5 + ((BAYER[(y & 3) * 4 + (x & 3)] + .5) / 16 - .5) * .7; put(x, y, q > 3 ? 'light' : q > 2.05 ? 'fire4' : q > 1.2 ? 'fire3' : q > .4 ? 'gold2' : 'gold1');
  }
  return drawn = c;
}
/** Kithlight, with its lantern lit. x is the middle, y the top. */
export function logo(kit, x, y, a = 1) {
  const c = word(kit), X = Math.round(x - LW / 2), hx = X + OX + HANG[0], hy = y + OY + HANG[1], sway = Math.round(Math.sin(kit.t * 1.3) * .8), f = Math.sin(kit.t * 9) * .5 + Math.sin(kit.t * 5.3) * .5; kit.light(hx, hy + 11, 74, { alpha: .17 * a }); kit.light(hx, hy + 11, Math.round(36 + f), { alpha: .3 * a }); kit.ctx.globalAlpha = a; kit.ctx.drawImage(c, X, Math.round(y)); kit.ctx.globalAlpha = 1;
  if (a > .4) LANTERN.forEach((r, j) => [...r].forEach((q, i) => { if (q === '.') return; kit.rect(hx - 6 + i + (j > 3 ? sway : 0), hy - 1 + j, 1, 1, q === 'w' && f > .4 && j === 8 ? 'fire4' : LC[q]); }));
}

// ---------- the title ----------
export function title(kit, p, ui) {
  const d = p.data, S = p.state, a = ease(p.age / 1.2), { W, H } = kit;
  // The town stays bright; only the sky side and the foot are darker, so the words can be read.
  kit.fadeEdge(0, Math.round(H * .4), .62); kit.fadeEdge(H - Math.round(H * .2), Math.round(H * .2), .55, true);
  if (S.page) { kit.dim(.8); return under(kit, p, ui); } const compact = H < 300, ly = Math.round(compact ? 8 : Math.max(14, H * .085)) - Math.round((1 - a) * 12); logo(kit, W / 2, ly, a);
  const live = d.last >= 0 && d.saves[d.last], rows = []; if (live) rows.push({ id: 'go', label: 'Continue', two: true, act: () => p.act({ do: 'load', slot: d.last }) }); rows.push({ id: 'new', label: 'New game', act: () => { const free = d.saves.findIndex(s => !s); if (free >= 0) p.act({ do: 'new', slot: free }); else { S.page = 'saves'; S.picking = true; } } }); if (d.saves.some(Boolean)) rows.push({ id: 'saves', label: 'Saves', act: () => { S.page = 'saves'; S.picking = false; } }); rows.push({ id: 'set', label: 'Settings', act: () => { S.page = 'settings'; } }); if (!live) rows.push({ id: 'saves', label: 'Load from text', act: () => { S.page = 'saves'; S.picking = false; S.start = 'import'; } });
  const rh = Math.max(compact ? 20 : 22, kit.line('normal') + 9, kit.touch), extra = live ? Math.max(0, kit.line('normal') + kit.line('small') + 11 - rh) : 0, room = H - ly - 94 - 26, two = rows.length * (rh + 5) + extra > room, bw = two ? 150 : 176, cols = two ? 2 : 1, x0 = Math.round(W / 2 - (bw * cols + (cols - 1) * 8) / 2), wide = bw * cols + (cols - 1) * 8, list = live && two ? rows.slice(1) : rows, n = Math.ceil(list.length / cols) + (live && two ? 1 : 0), tall = n * (rh + 5) + extra, top = Math.round(ly + 92 + Math.max(0, (room - tall) * .4)), shown = i => ease((p.age - .5 - i * .07) * 3);
  if (a > .3) kit.shadow(x0 - 26, top - 16, wide + 52, tall + 28, ease((p.age - .3) * 2)); let y = top; if (p.age > .5) rows.forEach((r, i) => {
    const k = live && two ? i - 1 : i, whole = r.two && two, x = whole ? x0 : x0 + (k % cols) * (bw + 8), w = whole ? wide : bw, h = r.two ? rh + extra : rh, Y = y + Math.round((1 - shown(i)) * 8); if (kit.button('title.' + r.id, x, Y, w, h, { label: r.two ? '' : r.label, first: i === 0 })) r.act();
    if (r.two) { const s = d.saves[d.last], lit = kit.focused === 'title.go', lh = kit.line('normal'), Z = Y + Math.round((h - lh - kit.line('small')) / 2) + (kit.held === 'title.go' ? 1 : 0); kit.text(r.label, x, Z, { align: 'center', w, color: lit ? 'fire4' : 'earth6', shadow: 'ink1' }); const all = `${s.keeper || 'Keeper'}: ${where(s)}, ${since(s.seconds)}`; kit.text(kit.measure(all, 'small') <= w - 14 ? all : kit.fit(`${where(s)}, ${since(s.seconds)}`, w - 14, 'small'), x, Z + lh, { font: 'small', align: 'center', w, color: 'earth5', shadow: 'ink1' }); } if (whole || (k % cols) === cols - 1) y += h + 5;
  });
  if (!d.kept) kit.text("This browser won't keep your save. Copy it as text before you go.", 10, H - kit.line('small') - 6, { font: 'small', color: 'fire3', outline: 'ink1', align: 'center', w: W - 20 }); else kit.keys(W / 2, H - kit.capHeight() - 7, [['ok', 'Choose']], { align: 'center' });
}
function under(kit, p, ui) { const S = p.state, W = Math.min(kit.W - 16, 600), H = Math.min(kit.H - 14, 330), x = Math.round((kit.W - W) / 2), y = Math.round((kit.H - H) / 2); kit.panel('leather', x, y, W, H, { lift: 3 }); kit.panel('paper', x + 9, y + 9, W - 18, H - 18 - (phone(kit) ? 0 : 18)); const r = { x: x + 24, y: y + 20, w: W - 48, h: H - 40 - (phone(kit) ? 0 : 18) }; const back = () => { S.page = null; S.start = null; }; if (S.page === 'settings') settingsPage(kit, p, ui, r, { title: true }); else savesPage(kit, p, ui, r, { title: true, picking: S.picking }); close(kit, x + W - 5, y + 5, back); if (kit.took('back')) { kit.sound('Soft'); back(); } kit.keys(x + W - 16, y + H - kit.capHeight() - 8, [['ok', 'Choose'], ['back', 'Back']], { align: 'right' }); }
/** The little brass x at the corner of a page. */
export function close(kit, x, y, act) { const s = phone(kit) ? 30 : 17, X = x - s + 3, Y = y - 5, f = kit.area('close', X, Y, s, s, { nav: false }); kit.panel('brass', X, Y + (f.down ? 1 : 0), s, s); kit.middle('×', X, Y - 1 + (f.down ? 1 : 0), s, s, { color: 'ink2' }); if (f.pressed) act(); }
export const place = s => MAPS[s.map]?.name ?? 'on the road';
/** Where a save is, and at what time of day: 'Bidewell, evening'. */
export const where = s => `${place(s)}, ${(h => h < 5 || h >= 20 ? 'night' : h < 9 ? 'morning' : h < 16 ? 'daytime' : 'evening')(s.hour ?? 12)}`;
export const since = s => { const m = Math.floor((s ?? 0) / 60); return `${Math.floor(m / 60)}:${String(m % 60).padStart(2, '0')}`; };
