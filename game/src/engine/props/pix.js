// A small picture made in memory, pixel by pixel. Works in the browser and in node. Colours are 0xRRGGBB; nothing is ever blended.
export function hash(s) { let h = 2166136261; for (let i = 0; i < s.length; i++) h = Math.imul(h ^ s.charCodeAt(i), 16777619); return h >>> 0; }
export function rng(seed) { let a = (typeof seed === 'string' ? hash(seed) : seed) >>> 0; const r = () => { a = a + 0x6D2B79F5 >>> 0; let t = Math.imul(a ^ a >>> 15, 1 | a); t = t + Math.imul(t ^ t >>> 7, 61 | t) ^ t; return ((t ^ t >>> 14) >>> 0) / 4294967296; };
  r.int = (a, b) => a + Math.floor(r() * (b - a + 1)); r.pick = l => l[Math.floor(r() * l.length)]; r.chance = p => r() < p; return r; }
export const clamp = (v, a, b) => v < a ? a : v > b ? b : v;
const enc = c => (0xff000000 | (c & 255) << 16 | c & 0xff00 | c >> 16 & 255) >>> 0, dec = v => (v & 255) << 16 | v & 0xff00 | v >>> 16 & 255;
export class Pix {
  constructor(w, h, fill) { this.w = w = Math.max(1, Math.round(w)); this.h = h = Math.max(1, Math.round(h)); this.d = new Uint32Array(w * h); this.g = null; this.wrap = false; if (fill !== undefined) this.d.fill(enc(fill)); }
  idx(x, y) { x = Math.floor(x); y = Math.floor(y); if (this.wrap) { x = (x % this.w + this.w) % this.w; y = (y % this.h + this.h) % this.h; } else if (x < 0 || y < 0 || x >= this.w || y >= this.h) return -1; return y * this.w + x; }
  set(x, y, c) { const i = this.idx(x, y); if (i >= 0) { this.d[i] = enc(c); if (this.g) this.g[i] = 0; } }
  get(x, y) { const i = this.idx(x, y); return i < 0 || !this.d[i] ? -1 : dec(this.d[i]); }
  clear(x, y) { const i = this.idx(x, y); if (i >= 0) { this.d[i] = 0; if (this.g) this.g[i] = 0; } }
  // the colour this pixel gives off at night
  lit(x, y, c) { if (!this.g) this.g = new Uint32Array(this.w * this.h); const i = this.idx(x, y); if (i >= 0) this.g[i] = enc(c); }
  rect(x, y, w, h, c) { for (let j = 0; j < h; j++) for (let i = 0; i < w; i++) this.set(x + i, y + j, c); return this; }
  litRect(x, y, w, h, c) { for (let j = 0; j < h; j++) for (let i = 0; i < w; i++) this.lit(x + i, y + j, c); return this; }
  over(x, y, c) { if (this.get(x, y) >= 0) this.set(x, y, c); }
  line(x0, y0, x1, y1, c, t = 1) { const n = Math.max(1, Math.ceil(Math.max(Math.abs(x1 - x0), Math.abs(y1 - y0)))); for (let i = 0; i <= n; i++) { const x = Math.round(x0 + (x1 - x0) * i / n), y = Math.round(y0 + (y1 - y0) * i / n); for (let a = 0; a < t; a++) for (let b = 0; b < t; b++) this.set(x + a, y + b, c); } return this; }
  disc(cx, cy, rx, ry, c) { for (let y = Math.floor(cy - ry); y <= cy + ry; y++) for (let x = Math.floor(cx - rx); x <= cx + rx; x++) { const u = (x + .5 - cx) / rx, v = (y + .5 - cy) / ry; if (u * u + v * v <= 1) { const k = typeof c === 'function' ? c(u, v, x, y) : c; if (k !== undefined) this.set(x, y, k); } } return this; }
  each(f) { for (let y = 0; y < this.h; y++) for (let x = 0; x < this.w; x++) { const c = this.get(x, y), n = f(x, y, c); if (n === null) this.clear(x, y); else if (n !== undefined) this.set(x, y, n); } return this; }
  draw(p, ox, oy, flip) { ox = Math.round(ox); oy = Math.round(oy); for (let y = 0; y < p.h; y++) for (let x = 0; x < p.w; x++) { const i = y * p.w + x; if (!p.d[i]) continue; const j = this.idx(ox + (flip ? p.w - 1 - x : x), oy + y); if (j < 0) continue; this.d[j] = p.d[i]; if (p.g || this.g) { if (!this.g) this.g = new Uint32Array(this.w * this.h); this.g[j] = p.g ? p.g[i] : 0; } } return this; }
  // letters of a map, one per pixel
  stamp(ox, oy, rows, key, flip) { rows.forEach((r, y) => { for (let x = 0; x < r.length; x++) { const k = key[r[flip ? r.length - 1 - x : x]]; if (k !== undefined) this.set(ox + x, oy + y, k); } }); return this; }
  // visit the rim: f(colour, {l,r,t,b: open on that side}) gives the new colour
  edge(f) { const o = []; for (let y = 0; y < this.h; y++) for (let x = 0; x < this.w; x++) if (this.get(x, y) >= 0) { const l = this.get(x - 1, y) < 0, r = this.get(x + 1, y) < 0, t = this.get(x, y - 1) < 0, b = this.get(x, y + 1) < 0; if (l || r || t || b) o.push([x, y, l, r, t, b]); } for (const [x, y, l, r, t, b] of o) { const c = f(this.get(x, y), { l, r, t, b, x, y }); if (c !== undefined) this.set(x, y, c); } return this; }
  bytes(glow) { const s = glow ? this.g : this.d; return new Uint8ClampedArray(s ? s.buffer : new ArrayBuffer(this.w * this.h * 4)); }
  canvas() { const c = typeof document === 'undefined' ? { width: this.w, height: this.h, pix: this } : document.createElement('canvas'); if (!c.pix) { c.width = this.w; c.height = this.h; c.getContext('2d').putImageData(new ImageData(this.bytes(), this.w, this.h), 0, 0); } return c; }
}
