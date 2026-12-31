// The title over the living town, and making your Keeper.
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
  for (let i = 0; i < 6; i++) { kit.rect(0, i * H / 16, W, H / 16 + 1, 'ink1', [.6, .5, .42, .33, .22, .1][i]); kit.rect(0, H - (i + 1) * H / 22, W, H / 22 + 1, 'ink1', [.55, .45, .34, .24, .15, .07][i]); }
  if (S.page) { kit.dim(.8); return under(kit, p, ui); } const compact = H < 300, ly = Math.round(compact ? 8 : Math.max(14, H * .085)) - Math.round((1 - a) * 12); logo(kit, W / 2, ly, a);
  const live = d.last >= 0 && d.saves[d.last], rows = []; if (live) rows.push({ id: 'go', label: 'Continue', act: () => p.act({ do: 'load', slot: d.last }) }); rows.push({ id: 'new', label: live ? 'New journey' : 'Begin', act: () => { const free = d.saves.findIndex(s => !s); if (free >= 0) p.act({ do: 'new', slot: free }); else { S.page = 'saves'; S.picking = true; } } }); if (d.saves.some(Boolean)) rows.push({ id: 'saves', label: 'Journeys', act: () => { S.page = 'saves'; S.picking = false; } }); rows.push({ id: 'set', label: 'Settings', act: () => { S.page = 'settings'; } }); if (!live) rows.push({ id: 'saves', label: 'Bring one back', act: () => { S.page = 'saves'; S.picking = false; S.start = 'import'; } });
  const rh = Math.max(compact ? 20 : 22, kit.line('normal') + 9, kit.touch), two = rows.length * (rh + 5) > H - ly - 92 - 40, bw = two ? 142 : 156, cols = two ? 2 : 1, top = ly + 96 + (live && !two ? 4 : 0), n = Math.ceil(rows.length / cols), x0 = Math.round(W / 2 - (bw * cols + (cols - 1) * 10) / 2), by = Math.round(Math.max(top, top + (H - top - 30 - n * (rh + 5)) * .42)); if (a > .5) rows.forEach((r, i) => { const x = x0 + (i % cols) * (bw + 10), y = by + Math.floor(i / cols) * (rh + 5) + Math.round((1 - ease((p.age - .5 - i * .07) * 3)) * 10); if (p.age > .5 + i * .07 && kit.button('title.' + r.id, x, y, bw, rh, { label: r.label, first: i === 0 })) r.act(); });
  if (live && (kit.focused === 'title.go' || phone(kit))) { const s = d.saves[d.last], t = `${s.keeper || 'Keeper'}  •  ${place(s)}  •  ${since(s.seconds)}`, w = kit.measure(t, 'small'); kit.text(t, Math.round(W / 2 - w / 2), H - kit.line('small') - 26, { font: 'small', color: 'earth6', outline: 'ink1' }); } if (!d.kept) kit.text("This browser won't keep your journey. Copy it as text before you go.", 10, H - kit.line('small') - 6, { font: 'small', color: 'fire3', outline: 'ink1', align: 'center', w: W - 20 }); else kit.keys(W / 2, H - kit.capHeight() - 7, [['ok', 'Choose']], { align: 'center' });
}
function under(kit, p, ui) { const S = p.state, W = Math.min(kit.W - 16, 600), H = Math.min(kit.H - 14, 330), x = Math.round((kit.W - W) / 2), y = Math.round((kit.H - H) / 2); kit.panel('leather', x, y, W, H, { lift: 3 }); kit.panel('paper', x + 9, y + 9, W - 18, H - 18 - (phone(kit) ? 0 : 18)); const r = { x: x + 24, y: y + 20, w: W - 48, h: H - 40 - (phone(kit) ? 0 : 18) }; const back = () => { S.page = null; S.start = null; }; if (S.page === 'settings') settingsPage(kit, p, ui, r, { title: true }); else savesPage(kit, p, ui, r, { title: true, picking: S.picking }); close(kit, x + W - 5, y + 5, back); if (kit.took('back')) { kit.sound('Soft'); back(); } kit.keys(x + W - 16, y + H - kit.capHeight() - 8, [['ok', 'Choose'], ['back', 'Back']], { align: 'right' }); }
/** The little brass x at the corner of a page. */
export function close(kit, x, y, act) { const s = phone(kit) ? 30 : 17, X = x - s + 3, Y = y - 5, f = kit.area('close', X, Y, s, s, { nav: false }); kit.panel('brass', X, Y + (f.down ? 1 : 0), s, s); kit.middle('×', X, Y - 1 + (f.down ? 1 : 0), s, s, { color: 'ink2' }); if (f.pressed) act(); }
export const place = s => MAPS[s.map]?.name ?? 'on the road';
export const since = s => { const m = Math.floor((s ?? 0) / 60); return m < 60 ? `${m} min` : `${Math.floor(m / 60)} h ${String(m % 60).padStart(2, '0')}`; };

// ---------- making your Keeper ----------
const TURN = ['s', 'se', 'e', 'ne', 'n', 'nw', 'w', 'sw'], NAMES = ['Wren', 'Alder', 'Bryn', 'Isla', 'Rowan', 'Tilda', 'Corwin', 'Maren', 'Fable', 'Juno', 'Hollis', 'Sorrel', 'Lumi', 'Teodor', 'Inês', 'Davi'], WORDS = { tousled: 'Tousled', bob: 'Bob', tail: 'Tail', braid: 'Braid', curls: 'Curls', crop: 'Crop' };
export function maker(kit, p, ui) {
  const d = p.data, S = p.state, L = S.look ??= { ...d.look }, w = ui.wardrobe, o = w.options, { W, H } = kit, name = S.name ??= d.name ?? ''; kit.dim(1); const tight = H < 330 || kit.touch > 26, pw = Math.min(W - 16, 560), ph = Math.min(H - 12, 318), x = Math.round((W - pw) / 2), y = Math.round((H - ph) / 2), change = q => { Object.assign(L, q); p.act({ do: 'look', look: { ...L } }); };
  kit.panel('leather', x, y, pw, ph, { lift: 3 }); const sw = Math.min(176, Math.round(pw * .32)), sx = x + 10, sy = y + 10, sh = ph - 20;
  // The little stage: a lantern on a post, and you, turning.
  kit.panel('night', sx, sy, sw, sh); const cx = sx + Math.round(sw / 2), foot = sy + Math.round(sh * .62); kit.clip(sx + 3, sy + 3, sw - 6, sh - 6, () => { for (let i = 0; i < 26; i++) kit.rect(sx + 5 + (i * 53) % (sw - 10), sy + 6 + (i * 37) % Math.round(sh * .34), 1, 1, i % 3 ? 'ink3' : 'light', (i + Math.floor(kit.t * 1.5)) % 7 ? .8 : .3); kit.rect(sx + 3, foot - 4, sw - 6, sh, 'pine1'); for (let i = 0; i < sw; i += 3) kit.rect(sx + 3 + i, foot - 5 - (i * 7) % 3, 2, 3, 'pine1'); for (let i = 0; i < 40; i++) kit.rect(sx + 6 + (i * 29) % (sw - 12), foot + 2 + (i * 17) % Math.round(sh * .34), 1, 2, i % 2 ? 'pine2' : 'grass2'); kit.light(cx, foot - 18, Math.round(sw * .56 + Math.sin(kit.t * 7) * 1.2), { alpha: .3 }); kit.light(cx, foot - 18, Math.round(sw * .3), { alpha: .3 }); });
  if (kit.has('thing/road-lamp')) kit.sprite('thing/road-lamp', cx - 42, foot - 3, { anim: 'lit', foot: true }); kit.rect(cx - 10, foot - 1, 21, 3, 'ink1', .5); kit.rect(cx - 7, foot - 2, 15, 5, 'ink1', .5); S.turn = (S.turn ?? 0) + kit.dt; const beat = Math.floor(S.turn / .8) % 12, face = TURN[beat < 8 ? beat : 0]; w.figure(L, cx, foot, { foot: true, face, anim: beat > 9 ? 'hold' : beat < 8 && beat ? 'idle' : 'idle' });
  kit.panel('frame', cx - 36, sy + sh - 79, 72, 72); kit.clip(cx - 32, sy + sh - 75, 64, 64, () => { kit.light(cx - 14, sy + sh - 50, 40, { alpha: .25 }); w.face(L, cx - 32, sy + sh - 75, S.glad > kit.t ? 'glad' : 'plain'); });
  const px = sx + sw + 8, qw = pw - sw - 28; kit.panel('paper', px, y + 10, qw, ph - 20); const ix = px + 16, iw = qw - 32; let Y = y + 18; if (!tight) { kit.text('Who is holding the lantern?', ix, Y, { font: 'big' }); Y += kit.line('big') + 6; } const foots = Math.max(24, kit.line('normal') + 9, kit.touch), space = y + ph - 22 - foots - 6 - Y, rh = Math.min(34, Math.floor(space / 6)), lab = Math.max(...['Name', 'Body', 'Skin', 'Hair', 'Colour', 'Coat'].map(s => kit.measure(s, 'small'))) + 10, bh = Math.max(20, Math.min(rh - 3, Math.max(24, kit.touch))), row = (k, i) => { const ry = Y + i * rh; kit.middle(k, ix, ry, lab, rh - 2, { font: 'small', color: 'earth2', align: 'left' }); return ry + Math.floor((rh - 2 - bh) / 2); };
  let r = row('Name', 0); const dice = kit.iconSize('swap')[0] + 14; ui.field.line('maker.name', ix + lab, r, iw - lab - dice - 5, bh, { value: name, max: 12, quiet: 'Write your name', label: 'Your name', first: true, change: v => { S.name = v; } }); if (kit.button('maker.any', ix + iw - dice, r, dice, bh, { icon: 'swap', style: 'paper', pad: 6, lamp: false })) { S.nameAt = ((S.nameAt ?? Math.floor(kit.t * 97)) + 1) % NAMES.length; S.name = NAMES[S.nameAt]; S.glad = kit.t + 1.4; }
  r = row('Body', 1); ['One', 'Two'].forEach((s, i) => { const bw = Math.min(74, Math.floor((iw - lab - 6) / 2)); if (kit.button('maker.body' + i, ix + lab + i * (bw + 6), r, bw, bh, { label: s, style: 'paper', chosen: L.body === i, lamp: false })) change({ body: i }); });
  const swatches = (k, i, label) => { const l = o[k], ry = row(label, i), cw = Math.min(26, Math.floor((iw - lab) / l.length)); l.forEach((c, j) => { const bx = ix + lab + j * cw, on = L[k] === c, f = kit.area(`maker.${k}${j}`, bx, ry, cw - 3, bh, {}); const s = Math.min(cw - 4, bh, 20), X = bx, Yy = ry + Math.floor((bh - s) / 2); kit.rect(X + 1, Yy, s - 2, s, 'ink2'); kit.rect(X, Yy + 1, s, s - 2, 'ink2'); kit.rect(X + 1, Yy + 1, s - 2, s - 2, w.swatch(k, c)); kit.rect(X + 2, Yy + s - 4, s - 4, 2, w.shade(k, c)); kit.rect(X + 2, Yy + 2, 3, 1, 'light', .7); if (on) { kit.rect(X + 1, Yy + s + 2, s - 2, 2, 'fire2'); } if (f.focus && kit.kind !== 'touch') kit.rim(X, Yy, s, s, { lamp: false }); if (f.pressed) change({ [k]: c }); }); };
  swatches('skin', 2, 'Skin'); r = row('Hair', 3); { const cur = o.hair.indexOf(L.hair), bw = iw - lab, f = kit.area('maker.hair', ix + lab + bh + 4, r, bw - bh * 2 - 8, bh, { side: true }), go = n => change({ hair: o.hair[(cur + n + o.hair.length) % o.hair.length] }); kit.panel(f.focus ? 'lit' : 'slot', ix + lab + bh + 4, r, bw - bh * 2 - 8, bh); kit.middle(WORDS[L.hair] ?? L.hair, ix + lab + bh + 4, r, bw - bh * 2 - 8, bh); if (f.focus && kit.kind !== 'touch') kit.rim(ix + lab + bh + 4, r, bw - bh * 2 - 8, bh, { lamp: false }); if (f.side) { kit.sound('Move'); go(f.side); } if (f.pressed) go(1); if (kit.button('maker.hl', ix + lab, r, bh, bh, { label: '←', style: 'paper', pad: 2, nav: false })) go(-1); if (kit.button('maker.hr', ix + iw - bh, r, bh, bh, { label: '→', style: 'paper', pad: 2, nav: false })) go(1); }
  swatches('hue', 4, 'Colour'); swatches('coat', 5, 'Coat'); const by = y + ph - 18 - foots, bw = Math.min(130, Math.floor(iw * .5)), back = () => { kit.sound('Soft'); p.act({ do: 'back' }); }; if (kit.button('maker.done', ix + iw - bw, by, bw, foots, { label: 'Light it' })) { const n = (S.name || '').trim(); if (n) p.act({ do: 'done', look: { ...L }, name: n }); else { S.ask = kit.t + 3; kit.focus('maker.name'); } } if (kit.button('maker.back', ix, by, Math.min(90, iw - bw - 8), foots, { label: 'Back', style: 'paper' })) back(); if (S.ask > kit.t) { const t = 'It wants a name.'; kit.panel('dark', ix + lab, Y + rh - 4, kit.measure(t, 'small') + 12, kit.line('small') + 5); kit.text(t, ix + lab + 6, Y + rh - 2, { font: 'small', color: 'fire4' }); }
  if (kit.took('back')) back();
}
