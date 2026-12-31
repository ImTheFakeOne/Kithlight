// Dense pictures on the overlay. Everything there is drawn in small-picture pixels, and the overlay keeps `engine.size.ink` pixels of its own under each (docs/GAME.md, "Dense sheets").
// A sheet with `dense: 2` has two pixels where a plain one has one: it is drawn at half its w and h, with all of them seen.
const made = new WeakMap();
/** How big a frame is on the small picture, and where its foot is. */
export const sizeOf = d => { const k = d.dense || 1; return { w: d.w / k, h: d.h / k, foot: d.foot ? [d.foot[0] / k, d.foot[1] / k] : [0, 0] }; };
/** Where to take a frame from, for a place with `ink` pixels to one of the small picture: { pic, x, y, w, h, r }, r pixels of pic to one of the small picture.
 *  Where they don't come out whole (three for two), the frame is made to measure once and kept: every pixel gets the same room, and one that two share is a mix of both. */
export function part(pic, d, x, y, ink = 1) {
  const k = d.dense || 1; if (k === 1 || ink % k === 0) return { pic, x, y, w: d.w, h: d.h, r: k };
  let all = made.get(pic); if (!all) made.set(pic, all = new Map()); const key = `${x},${y},${d.w},${d.h},${ink}`; let c = all.get(key); if (!c) all.set(key, c = measured(pic, x, y, d.w, d.h, ink / k)); return { pic: c, x: 0, y: 0, w: c.width, h: c.height, r: ink };
}
function measured(pic, x, y, w, h, by) {
  const canvas = (a, b) => { const c = document.createElement('canvas'); c.width = a; c.height = b; return [c, c.getContext('2d', { willReadFrequently: true })]; }, W = Math.max(1, Math.ceil(w * by - .01)), H = Math.max(1, Math.ceil(h * by - .01)), [, a] = canvas(w, h), [out, b] = canvas(W, H);
  a.drawImage(pic, x, y, w, h, 0, 0, w, h); const from = a.getImageData(0, 0, w, h).data, im = b.createImageData(W, H), to = im.data;
  // What each new row or column covers of the old ones.
  const cover = (n, most) => Array.from({ length: n }, (_, i) => { const p = i / by, q = Math.min(most, (i + 1) / by), l = []; for (let j = Math.floor(p + 1e-6); j < q - 1e-6; j++) l.push([j, (Math.min(q, j + 1) - Math.max(p, j)) * by]); return l; }), cols = cover(W, w), rows = cover(H, h);
  for (let j = 0; j < H; j++) for (let i = 0; i < W; i++) { let r = 0, g = 0, u = 0, s = 0; for (const [Y, m] of rows[j]) for (const [X, n] of cols[i]) { const o = (Y * w + X) * 4, v = m * n * from[o + 3] / 255; r += from[o] * v; g += from[o + 1] * v; u += from[o + 2] * v; s += v; } if (s < .004) continue; const o = (j * W + i) * 4; to[o] = r / s; to[o + 1] = g / s; to[o + 2] = u / s; to[o + 3] = by < 1 ? s >= .5 ? 255 : 0 : Math.min(1, s) * 255; }
  b.putImageData(im, 0, 0); return out;
}
/** Draws a frame with its corner at x, y of the small picture, `scale` times as big. */
export function put(g, pic, d, sx, sy, x, y, ink = 1, scale = 1) { const p = part(pic, d, sx, sy, ink * scale), k = scale / p.r; g.drawImage(p.pic, p.x, p.y, p.w, p.h, x, y, p.w * k, p.h * k); }
