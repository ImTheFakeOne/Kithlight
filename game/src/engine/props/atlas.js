// Every prop's painting in one picture, so one material serves them all. Paintings are made when first asked for.
import { Pix } from './pix.js';
export const SIZE = 2048;
const shelves = [], made = new Map(); let top = 0;
export const sheet = { pix: new Pix(SIZE, SIZE), glow: new Uint32Array(SIZE * SIZE), version: 0 };
export function region(key, paint) {
  let r = made.get(key); if (r) return r; const p = paint(), w = p.w + 2, h = p.h + 2;
  let s = shelves.filter(s => s.h >= h && s.h <= h * 1.35 + 4 && s.x + w <= SIZE).sort((a, b) => a.h - b.h)[0];
  if (!s) { const sh = Math.ceil(h / 4) * 4; if (top + sh > SIZE) throw new Error('prop atlas is full at ' + key); s = { y: top, h: sh, x: 0 }; top += sh; shelves.push(s); }
  r = { x: s.x + 1, y: s.y + 1, w: p.w, h: p.h, key }; s.x += w;
  for (let y = 0; y < p.h; y++) { const o = (r.y + y) * SIZE + r.x; sheet.pix.d.set(p.d.subarray(y * p.w, (y + 1) * p.w), o); if (p.g) sheet.glow.set(p.g.subarray(y * p.w, (y + 1) * p.w), o); }
  sheet.version++; made.set(key, r); return r;
}
export const used = () => ({ rows: top, of: SIZE, paintings: made.size });
