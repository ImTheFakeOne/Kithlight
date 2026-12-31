// Hard pixels on the small picture: letters, panels, beads, discs, lines. Everything is a whole pixel, and nothing here needs a browser until it draws.
import { paint } from '../ui/cloth.js'; import { part, sizeOf } from '../ui/fine.js';
const INK = '#1d1626', isPage = typeof document !== 'undefined';
export const C = { ink: INK, plum: '#2e2238', dusk: '#47344d', paper: '#f1d9a2', cream: '#f6f0dc', light: '#fff7d6', tan: '#dcb578', earth: '#966544', bark: '#6e4739', gold: '#ffbd4a', amber: '#f58432', red: '#d9482f', rose: '#ee8ba8', green: '#6ea84e', leaf: '#a2c95a', deep: '#2f6145', blue: '#4fb3cc', sea: '#29528a', ice: '#8fdcdc', stone: '#928b8c', grey: '#6c6673', wine: '#9c3a3c' };
/** Four tones for every element, dark to bright, all from the master palette. */
export const TONES = {
  None: ['#4b4657', '#b9b09f', '#f6f0dc', '#fff7d6'], Fire: ['#9c3a3c', '#f58432', '#ffbd4a', '#fff7d6'], Water: ['#29528a', '#4fb3cc', '#8fdcdc', '#e6f3fb'], Plant: ['#2f6145', '#6ea84e', '#a2c95a', '#d6e27e'],
  Wind: ['#2f6f72', '#5fb0a0', '#a6e0c4', '#e6f3fb'], Earth: ['#4a2f33', '#966544', '#dcb578', '#f1d9a2'], Ice: ['#4c5f8f', '#7391b8', '#a9c5da', '#e6f3fb'], Shadow: ['#1d1626', '#3a2760', '#8f6cc4', '#c5a5e3'],
  Light: ['#c98f36', '#ffbd4a', '#ffe88c', '#fff7d6'], Storm: ['#4c5f8f', '#ffbd4a', '#ffe88c', '#fff7d6'], Metal: ['#4b4657', '#7391b8', '#a9c5da', '#f6f0dc'], Venom: ['#3a2760', '#8a2f63', '#8f6cc4', '#d6e27e'], Mind: ['#8a2f63', '#c2528a', '#ee8ba8', '#fbc6c4'],
};
const SIGNS = {
  None: ['.....', '.###.', '.#.#.', '.###.', '.....'], Fire: ['..#..', '..##.', '.###.', '##.##', '.###.'], Water: ['..#..', '.###.', '#####', '#####', '.###.'], Plant: ['...##', '.####', '.###.', '.##..', '#....'], Wind: ['.###.', '....#', '####.', '.....', '###..'],
  Earth: ['..#..', '.###.', '.###.', '#####', '#####'], Ice: ['#.#.#', '.###.', '##.##', '.###.', '#.#.#'], Shadow: ['.###.', '##...', '##...', '##..#', '.###.'], Light: ['..#..', '#.#.#', '.###.', '#.#.#', '..#..'], Storm: ['..##.', '.##..', '####.', '..#..', '.#...'],
  Metal: ['.###.', '##.##', '#...#', '##.##', '.###.'], Venom: ['.###.', '#.#.#', '#####', '.#.#.', '.#.#.'], Mind: ['.###.', '#...#', '#.#.#', '#..##', '.#...'],
};
const DIGITS = { 0: ['.####.', '##..##', '##..##', '##..##', '##..##', '##..##', '##..##', '.####.'], 1: ['..##..', '.###..', '..##..', '..##..', '..##..', '..##..', '..##..', '.####.'], 2: ['.####.', '##..##', '....##', '...##.', '..##..', '.##...', '##....', '######'], 3: ['.####.', '##..##', '....##', '..###.', '....##', '....##', '##..##', '.####.'], 4: ['...##.', '..###.', '.####.', '##.##.', '######', '...##.', '...##.', '...##.'], 5: ['######', '##....', '##....', '#####.', '....##', '....##', '##..##', '.####.'], 6: ['.####.', '##....', '##....', '#####.', '##..##', '##..##', '##..##', '.####.'], 7: ['######', '....##', '...##.', '...##.', '..##..', '..##..', '..##..', '..##..'], 8: ['.####.', '##..##', '##..##', '.####.', '##..##', '##..##', '##..##', '.####.'], 9: ['.####.', '##..##', '##..##', '.#####', '....##', '....##', '...##.', '.###..'], '+': ['......', '..##..', '..##..', '######', '######', '..##..', '..##..', '......'], '-': ['......', '......', '......', '######', '######', '......', '......', '......'] };

const fonts = { huge: null, big: null, small: null }, pictures = new Map(), cloth = new Map(); let atlas = {}, palette = null;
/** Letters, element signs, lanterns and small portraits. Everything still works while they load, or without them. */
let loading = null; export let artReady = !isPage;
export function loadArt(base = '', known = null) { return loading ??= load(base, known).finally(() => { artReady = true; }); }
async function load(base, known) { if (!isPage) return; await loadFonts(base); try { palette = (await (await fetch(base + 'art/palette.json')).json()).colors; } catch { /* plain boxes */ } try { atlas = known ?? await (await fetch(base + 'art/atlas.json')).json(); const files = new Set(Object.entries(atlas).filter(([k]) => /^icon(24)?\//.test(k)).map(([, d]) => d.image)); await Promise.all([...files].map(async f => { const im = new Image(); im.src = base + f; await im.decode(); pictures.set(f, im); })); } catch { /* names and plain shapes will do */ } }
const find = name => { const d = atlas[name], im = d && pictures.get(d.image); return im ? { im, d, x: (d.anims.idle.col ?? 0) * d.w, y: d.anims.idle.row * d.h, ...sizeOf(d) } : null; };
/** Loads the letters once. Until then, or without them, plain canvas text stands in. */
export async function loadFonts(base = '') {
  if (!isPage) return; await Promise.all([['huge', 'art/font-big'], ['big', 'art/font'], ['small', 'art/font-small']].map(async ([k, at]) => {
    if (fonts[k]) return; try { const r = await fetch(base + at + '.json'); if (!r.ok) return; const f = await r.json(), im = new Image(); im.src = base + f.image; await im.decode(); fonts[k] = { ...f, im, tint: new Map() }; } catch { /* the stand-in will do */ }
  }));
}
function inked(f, colour) { let c = f.tint.get(colour); if (c) return c; c = document.createElement('canvas'); c.width = f.im.width; c.height = f.im.height; const g = c.getContext('2d'); g.drawImage(f.im, 0, 0); g.globalCompositeOperation = 'source-in'; g.fillStyle = colour; g.fillRect(0, 0, c.width, c.height); if (f.tint.size > 60) f.tint.clear(); f.tint.set(colour, c); return c; }
export function widthOf(s, size = 'small') { const f = fonts[size]; s = String(s); if (!f) return s.length * (size === 'big' ? 6 : 5); let w = 0; for (const ch of s) w += (ch === ' ' ? f.space : (f.glyphs[ch] ?? f.glyphs['?'])[2]) + f.gap; return Math.max(0, w - f.gap); }
/** Cuts words into lines no wider than w. */
export function wrap(s, w, size = 'small', most = 9) { const out = []; let line = ''; for (const word of String(s).split(' ')) { const t = line ? line + ' ' + word : word; if (line && widthOf(t, size) > w) { out.push(line); line = word; } else line = t; } if (line) out.push(line); if (out.length > most) { out.length = most; out[most - 1] += '...'; } return out; }

export class Pix {
  /** ink: how many pixels the canvas has under each of ours, see src/ui/fine.js. */
  constructor(ctx, w, h, ink = 1) { this.g = ctx; this.w = w; this.h = h; this.ink = ink ?? 1; ctx.imageSmoothingEnabled = false; }
  box(x, y, w, h, c) { if (w <= 0 || h <= 0) return; this.g.fillStyle = c; this.g.fillRect(Math.round(x), Math.round(y), Math.round(w), Math.round(h)); }
  dot(x, y, c, s = 1) { this.g.fillStyle = c; this.g.fillRect(Math.round(x - (s - 1) / 2), Math.round(y - (s - 1) / 2), s, s); }
  /** y is the top of a capital letter. align: 0 left, .5 middle, 1 right. edge: a colour for a one-pixel outline. */
  text(s, x, y, c = C.ink, { size = 'small', align = 0, edge = null } = {}) {
    s = String(s); const f = fonts[size], w = widthOf(s, size); x = Math.round(x - w * align); y = Math.round(y);
    if (!f) { this.g.font = (size === 'big' ? 'bold 10' : '8') + 'px monospace'; this.g.textBaseline = 'top'; if (edge) { this.g.fillStyle = edge; for (const [a, b] of [[-1, 0], [1, 0], [0, -1], [0, 1]]) this.g.fillText(s, x + a, y + b); } this.g.fillStyle = c; this.g.fillText(s, x, y); return w; }
    y -= f.base - f.cap; const put = (col, dx, dy) => { const im = inked(f, col); let at = x + dx; for (const ch of s) { if (ch === ' ') { at += f.space + f.gap; continue; } const q = f.glyphs[ch] ?? f.glyphs['?']; this.g.drawImage(im, q[0], q[1], q[2], f.height, at, y + dy, q[2], f.height); at += q[2] + f.gap; } };
    if (edge) for (let a = -1; a <= 1; a++) for (let b = -1; b <= 1; b++) if (a || b) put(edge, a, b); put(c, 0, 0); return w;
  }
  /** A picture from the atlas, its corner at x,y. False if it isn't there. */
  icon(name, x, y, dim = false) { const q = find(name); if (!q) return false; const f = part(q.im, q.d, q.x, q.y, this.ink); if (dim) this.g.globalAlpha = .45; this.g.drawImage(f.pic, f.x, f.y, f.w, f.h, Math.round(x), Math.round(y), f.w / f.r, f.h / f.r); this.g.globalAlpha = 1; return true; }
  /** The heavy numbers that jump off a hit. */
  number(s, x, y, c, edge = INK) { s = String(s); const w = s.length * 7 - 1; x = Math.round(x - w / 2); y = Math.round(y); const put = (col, dx, dy) => { this.g.fillStyle = col; [...s].forEach((ch, i) => { const r = DIGITS[ch]; if (r) r.forEach((row, j) => { for (let k = 0; k < 6; k++) if (row[k] === '#') this.g.fillRect(x + i * 7 + k + dx, y + j + dy, 1, 1); }); }); }; for (let a = -1; a <= 1; a++) for (let b = -1; b <= 2; b++) if (a || b) put(edge, a, b); put(c, 0, 0); }
  /** One of the interface's own materials (src/ui/cloth.js), made to measure and kept. False without the palette. */
  cloth(style, x, y, w, h) { if (!palette) return false; const k = style + w + 'x' + h; let c = cloth.get(k); if (!c) { if (cloth.size > 160) cloth.clear(); c = paint(style, w, h, n => palette[n] ?? n, w); cloth.set(k, c); } this.g.drawImage(c, Math.round(x), Math.round(y)); return true; }
  /** A dark panel with its corners off. */
  panel(x, y, w, h) { x = Math.round(x); y = Math.round(y); if (this.cloth('dark', x, y, w, h)) return; this.box(x + 1, y, w - 2, h, INK); this.box(x, y + 1, w, h - 2, INK); this.box(x + 2, y + 2, w - 4, h - 4, C.plum); }
  /** A paper tag that hangs from the cord by a string. */
  tag(x, y, w, h, { lit = false, off = false, tone = null, hang = 0 } = {}) {
    x = Math.round(x); y = Math.round(y); if (hang) for (const m of [x + 9, x + w - 10]) { this.box(m, y - hang, 2, hang + 3, INK); this.box(m, y - hang, 1, hang + 2, C.tan); }
    this.box(x + 2, y + h, w - 2, 1, 'rgba(29,22,38,.5)'); if (!this.cloth(off ? 'well' : lit ? 'lit' : 'slot', x, y, w, h)) { this.box(x, y + 2, w, h - 4, C.earth); this.box(x + 2, y, w - 4, h, C.earth); this.box(x + 1, y + 1, w - 2, h - 2, off ? C.tan : lit ? '#ffe88c' : C.cream); }
    if (off) this.box(x + 1, y + 1, w - 2, h - 2, 'rgba(75,70,87,.42)'); if (tone) { this.box(x + 1, y + 2, 4, h - 4, off ? '#6c6673' : tone[0]); this.box(x + 1, y + 2, 3, h - 4, off ? '#928b8c' : tone[1]); this.box(x + 1, y + 2, 1, h - 4, off ? '#b9b09f' : tone[2]); } if (lit) this.rim(x, y, w, h);
  }
  rim(x, y, w, h) { for (const [g, c] of [[2, INK], [1, C.gold]]) { this.box(x - g + 2, y - g, w + g * 2 - 4, 1, c); this.box(x - g + 2, y + h + g - 1, w + g * 2 - 4, 1, c); this.box(x - g, y - g + 2, 1, h + g * 2 - 4, c); this.box(x + w + g - 1, y - g + 2, 1, h + g * 2 - 4, c); } for (const a of [x, x + w - 2]) for (const b of [y, y + h - 1]) this.box(a, b, 2, 1, C.gold); }
  bar(x, y, w, h, share, c, { back = C.dusk, hint = 0, blink = false } = {}) { x = Math.round(x); y = Math.round(y); this.box(x - 1, y - 1, w + 2, h + 2, INK); this.box(x, y, w, h, back); const n = share <= 0 ? 0 : Math.max(1, Math.round(w * Math.min(1, share))); this.box(x, y, n, h, c[1]); if (h > 1) this.box(x, y, n, 1, c[2]); if (hint > 0) { const k = Math.min(n, Math.max(1, Math.round(w * hint))); this.box(x + n - k, y, k, h, blink ? C.light : c[0]); } }
  bead(x, y, element, off = false) { if (this.icon('icon/' + (element === 'None' ? 'plain' : element.toLowerCase()), x - 1, y - 2, off)) return; const t = TONES[element] ?? TONES.None; x = Math.round(x); y = Math.round(y); this.disc(x + 4.5, y + 4.5, 5, INK); this.disc(x + 4.5, y + 4.5, 4, off ? '#928b8c' : t[1]); this.box(x + 2, y + 1, 4, 1, off ? '#b9b09f' : t[2]); this.sign(x + 2, y + 2, element, element === 'Shadow' || element === 'Venom' || element === 'Mind' ? '#fff7d6' : INK); }
  sign(x, y, element, c) { this.g.fillStyle = c; (SIGNS[element] ?? SIGNS.None).forEach((r, j) => { for (let i = 0; i < 5; i++) if (r[i] === '#') this.g.fillRect(x + i, y + j, 1, 1); }); }
  disc(x, y, r, c) { if (r <= 0) return; this.g.fillStyle = c; const a = Math.ceil(y - r), b = Math.floor(y + r); for (let j = a; j <= b; j++) { const s = Math.sqrt(Math.max(0, r * r - (j - y) ** 2)), l = Math.round(x - s), k = Math.round(x + s); if (k > l) this.g.fillRect(l, j, k - l, 1); } }
  /** A flat ring, as if lying on the ground when flat < 1. part: how much of it, and from where. */
  ring(x, y, r, c, thick = 1, flat = 1, from = 0, part = 1) { this.g.fillStyle = c; const n = Math.max(6, Math.ceil(r * 6.3 * part)); let px = 1e9, py = 1e9; for (let i = 0; i < n; i++) { const a = (from + part * i / n) * 6.2832, X = Math.round(x + Math.cos(a) * r), Y = Math.round(y + Math.sin(a) * r * flat); if (X === px && Y === py) continue; px = X; py = Y; this.g.fillRect(X, Y, thick, thick); } }
  /** A pool of lantern light round somebody's feet. It goes behind the body: b is { l, r, top } of what is drawn there. */
  halo(x, y, r, c, turn = 0, b = null) { const n = Math.ceil(r * 6.3); for (const [g, col] of [[1, INK], [0, null]]) for (let i = 0; i < n; i++) { const a = i / n * 6.2832, X = Math.round(x + Math.cos(a) * r), Y = Math.round(y + 1 + Math.sin(a) * r * .4); if (b && Y < y + 1 && X > x - b.l && X < x + b.r) continue; const k = (i / n * 8 + turn) % 1; if (!col && !g) this.box(X, Y, 2, 1, k < .6 ? c[3] : c[2]); else this.box(X - 1, Y - 1, 4, 3, col); } }
  line(x0, y0, x1, y1, c, t = 1) { x0 = Math.round(x0); y0 = Math.round(y0); x1 = Math.round(x1); y1 = Math.round(y1); this.g.fillStyle = c; const dx = Math.abs(x1 - x0), dy = -Math.abs(y1 - y0), sx = x0 < x1 ? 1 : -1, sy = y0 < y1 ? 1 : -1, o = t >> 1; let e = dx + dy; for (let i = 0; i < 2000; i++) { this.g.fillRect(x0 - o, y0 - o, t, t); if (x0 === x1 && y0 === y1) break; const q = 2 * e; if (q >= dy) { e += dy; x0 += sx; } if (q <= dx) { e += dx; y0 += sy; } } }
  /** A lantern, foot at x,y. open 0..1 lifts the lid, glow 0..1 lights it, tilt -2..2 sways it. */
  lantern(x, y, colour, { open = 0, glow = 1, tilt = 0, key = null } = {}) {
    const q = key && find('icon24/' + key); if (q) { x = Math.round(x) - 12; y = Math.round(y) - q.h + 1; const f = part(q.im, q.d, q.x, q.y, this.ink), lid = Math.round(open * 4), cut = 9; this.g.globalAlpha = 1; for (let j = 0; j < q.h; j++) { const dx = Math.round(tilt * (1 - j / q.h)); this.g.drawImage(f.pic, f.x, f.y + j * f.r, f.w, f.r, x + dx, y + j - (j < cut ? lid : 0), q.w, 1); } if (glow < .5) { this.g.globalAlpha = .55; this.g.globalCompositeOperation = 'source-over'; for (let j = 0; j < q.h; j++) if (j & 1) this.g.drawImage(f.pic, f.x, f.y + j * f.r, 1, 1, x, y, 1, 1); this.g.globalAlpha = 1; } return; }
    x = Math.round(x); y = Math.round(y); const row = (j, a, w, c) => this.box(x + a + Math.round(tilt * (j / 11)), y - j, w, 1, c), hot = glow > .5 ? C.light : glow > .15 ? C.gold : C.dusk, lid = Math.round(open * 4);
    row(0, -4, 8, INK); row(1, -4, 8, C.bark); for (let j = 2; j < 9; j++) { row(j, -5, 10, INK); row(j, -4, 8, glow > .15 ? colour : C.dusk); if (j > 2 && j < 8) row(j, -2, 4, hot); } row(9 + lid, -5, 10, INK); row(10 + lid, -4, 8, C.earth); row(11 + lid, -3, 6, C.bark); row(12 + lid, -1, 2, INK); row(13 + lid, -2, 1, INK); row(13 + lid, 1, 1, INK); row(14 + lid, -1, 2, INK);
  }
}
