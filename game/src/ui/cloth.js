// What panels are made of: travellers' paper, stitched leather, brass. Painted pixel by pixel at the size asked for, so nothing is ever stretched.
const rnd = (x, y, s) => { let h = (x * 374761393 + y * 668265263 + s * 2147483647) | 0; h = Math.imul(h ^ h >>> 13, 1274126177); return ((h ^ h >>> 16) >>> 0) / 4294967296; };
/** A slow wander along an edge, in whole pixels: 0 or 1, never two steps at once. */
const wander = (i, s, step = 7) => { const a = Math.floor(i / step), t = i / step - a, u = rnd(a, s, 3), v = rnd(a + 1, s, 3); return u + (v - u) * t > .56 ? 1 : 0; };

export function paint(style, w, h, colour, seed = 0) {
  const c = document.createElement('canvas'); c.width = w; c.height = h; const g = c.getContext('2d'), im = g.createImageData(w, h), d = im.data, cache = {};
  const rgb = n => cache[n] ??= (v => [parseInt(v.slice(1, 3), 16), parseInt(v.slice(3, 5), 16), parseInt(v.slice(5, 7), 16)])(colour(n));
  const set = (x, y, n, a = 255) => { if (x < 0 || y < 0 || x >= w || y >= h) return; const i = (y * w + x) * 4, [r, gg, b] = rgb(n); d[i] = r; d[i + 1] = gg; d[i + 2] = b; d[i + 3] = a; };
  const box = (x, y, W, H, n, a) => { for (let j = y; j < y + H; j++) for (let i = x; i < x + W; i++) set(i, j, n, a); };
  /** A box with its corners taken off. */
  const plate = (r, line, fill, hi, lo) => { for (let y = 0; y < h; y++) for (let x = 0; x < w; x++) { const ex = Math.min(x, w - 1 - x), ey = Math.min(y, h - 1 - y), k = ex + ey; if (k < r) continue; const edge = ex === 0 || ey === 0 || k === r; set(x, y, edge ? line : fill); if (!edge) { if (hi && (y === 1 || k === r + 1 && y < h / 2)) set(x, y, hi); if (lo && (y === h - 2 || k === r + 1 && y > h / 2)) set(x, y, lo); } } };
  const grain = (n, much, ok = () => true) => { for (let y = 2; y < h - 2; y++) for (let x = 2; x < w - 2; x++) if (rnd(x, y, seed + 11) < much && ok(x, y)) { set(x, y, n); if (rnd(x, y, seed + 12) < .4 && x < w - 3) set(x + 1, y, n); } };
  const stitches = (inset, n, under) => { const run = (len, f) => { const m = Math.floor(len / 6), off = Math.floor((len - m * 6 + 2) / 2); for (let i = 0; i < m; i++) for (let k = 0; k < 4; k++) f(off + i * 6 + k); }; run(w - inset * 2, i => { for (const y of [inset, h - 1 - inset]) { set(inset + i, y, n); if (under) set(inset + i, y + 1, under); } }); run(h - inset * 2, i => { for (const x of [inset, w - 1 - inset]) { set(x, inset + i, n); if (under) set(x + 1, inset + i, under); } }); };
  const corners = () => { const n = 9; for (const [sx, sy] of [[0, 0], [1, 0], [0, 1], [1, 1]]) for (let j = 0; j < n; j++) for (let i = 0; i < n; i++) { if (i + j < 1 || i + j > n - 1) continue; const x = sx ? w - 1 - i : i, y = sy ? h - 1 - j : j, edge = i === 0 || j === 0 || i + j === n - 1 || i + j === 1; set(x, y, edge ? 'ink2' : i === 3 && j === 3 ? 'gold1' : j === 1 && !sy && i + j < 6 ? 'fire3' : 'gold2'); } };

  if (style === 'paper' || style === 'note') {
    const L = y => wander(y, seed + 1), R = y => wander(y, seed + 2), T = x => wander(x, seed + 3), B = x => wander(x, seed + 4), sheet = (x, y) => { const k = Math.min(x - L(y), w - 1 - R(y) - x), m = Math.min(y - T(x), h - 1 - B(x) - y); return k < 0 || m < 0 || k + m < 2 ? -1 : Math.min(k, m, k + m - 2); };
    for (let y = 0; y < h; y++) for (let x = 0; x < w; x++) { const e = sheet(x, y); if (e < 0) continue; const low = x > w - 6 || y > h - 6; set(x, y, e === 0 ? 'earth2' : e === 1 ? low ? 'earth4' : 'light' : e === 2 && low ? 'earth5' : e < 7 && (x + y) % 2 === 0 && rnd(x >> 1, y >> 1, seed + 5) < .5 - e * .06 ? 'earth6' : 'stone6'); }
    grain('stone5', .003, (x, y) => sheet(x, y) > 4); if (style === 'paper' && w > 200 && h > 40) for (const x of [Math.round(w / 3), Math.round(w * 2 / 3)]) for (let y = 3; y < h - 4; y++) { if (sheet(x, y) < 3 || Math.min(y, h - y) > 16) continue; if (y % 3) set(x, y, 'stone5'); if (y & 1) set(x + 1, y, 'light'); }
  } else if (style === 'leather') { plate(3, 'ink2', 'wood1', 'wood2', 'earth1'); grain('earth1', .05); grain('wood2', .008); if (w > 26 && h > 26) { stitches(4, 'earth4', 'ink3'); corners(); } else if (h > 12) stitches(2, 'earth4');
  } else if (style === 'button') { plate(2, 'ink2', 'wood2', 'wood3', 'wood1'); box(3, h - 3, w - 6, 1, 'wood1'); grain('wood1', .03); if (w > 34 && h > 15) stitches(3, 'wood3'); set(4, 1, 'roof4'); set(5, 1, 'roof4');
  } else if (style === 'pressed') { plate(2, 'ink2', 'wood1', 'earth1', 'wood2'); grain('earth1', .03); if (w > 34 && h > 14) stitches(3, 'wood2');
  } else if (style === 'off') { plate(2, 'ink2', 'stone1', 'stone2', 'ink3');
  } else if (style === 'dark') { for (let y = 0; y < h; y++) for (let x = 0; x < w; x++) { const ex = Math.min(x, w - 1 - x), ey = Math.min(y, h - 1 - y), k = ex + ey; if (k < 3) continue; const edge = ex === 0 || ey === 0 || k === 3; set(x, y, edge ? 'ink1' : ex === 1 || ey === 1 || k === 4 ? 'ink3' : 'ink2', edge ? 235 : 218); }
  } else if (style === 'tag') { // a leather luggage tag with a brass eye
    const p = Math.min(8, Math.floor(h / 2) - 1), m = Math.floor(h / 2); for (let y = 0; y < h; y++) { const cut = Math.max(0, p - Math.min(y, h - 1 - y)); for (let x = cut; x < w; x++) { const ey = Math.min(y, h - 1 - y), er = w - 1 - x, k = er + ey; if (k < 1) continue; const edge = x === cut || ey === 0 || er === 0 || k === 1; set(x, y, edge ? 'ink2' : y === 1 ? 'wood3' : y === h - 2 ? 'wood1' : 'wood2'); } }
    grain('wood1', .03, x => x > p); for (let j = -2; j <= 2; j++) for (let i = -2; i <= 2; i++) if (Math.abs(i) + Math.abs(j) < 4) set(p + 1 + i, m + j, Math.abs(i) + Math.abs(j) < 2 ? 'ink1' : j < 0 ? 'fire3' : 'gold2'); for (let x = p + 7; x < w - 4; x++) if ((x - p) % 5 < 3) { set(x, 2, 'earth4'); set(x, h - 3, 'earth3'); }
  } else if (style === 'brass') { plate(2, 'ink2', 'gold2', 'fire4', 'gold1'); for (let y = 2; y < h / 2 - 1; y++) for (let x = 2; x < w - 2; x++) if (rnd(x, y >> 1, seed) < .3) set(x, y, 'fire3'); if (w > 24) for (const x of [4, w - 5]) { set(x, h >> 1, 'gold1'); set(x, (h >> 1) - 1, 'fire4'); }
  } else if (style === 'slot') { plate(2, 'earth4', 'stone6', 'light', 'stone5'); box(2, h - 1, w - 4, 1, 'earth3');
  } else if (style === 'lit') { plate(2, 'gold1', 'fire4', 'light', 'fire3'); for (let x = 3; x < w - 3; x += 2) set(x, 2, 'light');
  } else if (style === 'well') { plate(2, 'earth3', 'earth6', 'earth5', 'stone6'); grain('earth5', .004);
  } else if (style === 'night') { plate(3, 'ink1', 'ink2', 'ink1', 'ink3'); for (let y = 2; y < h - 2; y++) for (let x = 2; x < w - 2; x++) { const v = y / h; if (v > .35 && (x + y) % 2 === 0 || v > .65) set(x, y, 'ink3'); }
  } else if (style === 'tab' || style === 'tabon') { const on = style === 'tabon'; for (let y = 0; y < h; y++) for (let x = 0; x < w; x++) { const ex = Math.min(x, w - 1 - x), k = ex + y; if (k < 3) continue; const edge = ex === 0 || y === 0 || k === 3; set(x, y, edge ? on ? 'earth2' : 'ink2' : on ? y === 1 || k === 4 ? 'light' : 'stone6' : y === 1 || k === 4 ? 'wood3' : 'wood2'); } if (!on) { grain('wood1', .03); for (let x = 5; x < w - 5; x++) if (x % 5 < 3) set(x, 3, 'earth4'); box(1, h - 2, w - 2, 2, 'wood1'); }
  } else if (style === 'key') { plate(2, 'ink2', 'stone6', 'light', 'stone4'); box(2, h - 3, w - 4, 1, 'stone5'); box(1, h - 2, w - 2, 1, 'stone3');
  } else if (style === 'frame') { // brass round a picture, with a lamplit wall inside it
    plate(2, 'ink2', 'gold2', 'fire4', 'gold1'); for (let y = 0; y < h; y++) for (let x = 0; x < w; x++) { const e = Math.min(x, y, w - 1 - x, h - 1 - y); if (e === 2 && (x < w / 2 || y < 3)) set(x, y, 'fire3'); if (e === 3) set(x, y, 'ink2'); if (e > 3) { const v = y / h; set(x, y, v < .3 ? 'wood1' : v < .5 ? (x + y) % 2 ? 'wood1' : 'wood2' : v < .75 ? 'wood2' : (x + y) % 2 ? 'wood2' : 'wood3'); } }
  } else plate(2, 'ink2', style);
  g.putImageData(im, 0, 0); return c;
}

// Drawings of our own, in letters. One letter is one pixel.
const K = { k: 'ink2', d: 'gold1', g: 'gold2', b: 'fire3', y: 'fire4', w: 'light', o: 'fire2', r: 'fire1' };
const own = art => { const a = art.trim().split('\n').map(s => s.trim()); return { key: K, art: a, w: a[0].length, h: a.length }; };
export const OWN = {
  lamp: own(`
...kkk...
..k...k..
..kkkkk..
.kggbbdk.
kkkkkkkkk
.kyybook.
.kywyobk.
.kywwyok.
.kyywyok.
.kobyook.
kkkkkkkkk
.kdggddk.
..kkkkk..`),
  run: { key: { k: 'ink2', n: 'wood2', N: 'wood3', l: 'earth5', s: 'earth4' }, w: 12, h: 12, art: `
....kkkkkk..
....kllllk..
....knNNnk..
....knNnnk..
....knNnnk..
...knNNnk...
.kkknNNnk...
knNNNNnnk...
knNNnnnnnk..
kkkkkkkkkk..
ksskksskkk..
.kk..kk.....`.trim().split('\n') },
};
