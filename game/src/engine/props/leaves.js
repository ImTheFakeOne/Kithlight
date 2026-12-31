// Leaves in clumps: round masses built from small overlapping sprays, lit from the upper left.
import { Pix, rng, clamp } from './pix.js';
const SPRAY = {
  round: [['..aaa..', '.abbbb.', 'abbbbbb', 'bbbbbbc', '.bcbbc.', '..c.c..'], ['.aaa...', 'abbbba.', 'abbbbbb', '.bbbbbc', '..cbcc.', '...c...'], ['..aa..', '.abbb.', 'abbbbc', 'bbbbcc', '.cb.c.']],
  small: [['.aa..', 'abbb.', 'bbbbc', '.cbc.'], ['..a..', '.abb.', 'abbbc', '.bcc.', '..c..'], ['.a.', 'abb', 'bbc', '.c.']],
  needle: [['...a...', '..abb..', '.abbbb.', 'abbcbbb', 'bc.b.cb', 'c..c..c'], ['..aa...', '.abbb..', 'abbbbb.', 'bcbbcbb', 'c.bc.cc', '..c....']],
  broad: [['...aaa...', '.aabbbba.', 'abbbbbbbb', 'bbbbbbbbc', '.bbbcbbc.', '..cb.cc..', '...c.....'], ['..aaa...', '.abbbbb.', 'abbbbbbb', 'bbbbbbbc', '.cbbcbc.', '..c..c..']],
};
// blobs: [x, y, radius, (radius down)] back to front
export function leaves(w, h, blobs, ramp, seed, o = {}) {
  const p = new Pix(w, h), r = rng(seed), kinds = SPRAY[o.spray || 'round'], sw = kinds[0][0].length, sh = kinds[0].length, sx = o.gap || sw - 2, sy = Math.max(2, sh - 3), lo = o.lo ?? 0, hi = o.hi ?? 5;
  const X0 = Math.min(...blobs.map(b => b[0] - b[2])), X1 = Math.max(...blobs.map(b => b[0] + b[2])), Y0 = Math.min(...blobs.map(b => b[1] - (b[3] || b[2]))), Y1 = Math.max(...blobs.map(b => b[1] + (b[3] || b[2])));
  for (const [bx, by, rx, ry = rx] of blobs) {
    // shade this clump throws on those behind it, then its own dark heart
    p.disc(bx + 1, by + 2, rx + 1, ry + 1, (u, v, x, y) => p.get(x, y) >= 0 ? ramp[lo] : undefined); p.disc(bx, by, rx - 1.5, ry - 1.5, ramp[lo + 1]);
    const list = []; for (let y = by + ry - sh * .4; y > by - ry - 1; y -= sy) for (let x = bx - rx + r() * sx; x < bx + rx; x += sx * (.8 + r() * .5)) { const u = (x - bx) / rx, v = (y - by) / ry; if (u * u + v * v < .98) list.push([x + r() * 2 - 1, y + r() * 2 - 1, u, v]); }
    for (const [x, y, u, v] of list) {
      const all = ((x - X0) / (X1 - X0) - .5) * .5 + ((y - Y0) / (Y1 - Y0) - .5) * .9, L = -.45 * u - .85 * v - all * .8 + (r() - .5) * .5 + (o.bright || 0); let t = L < -.75 ? 1 : L < -.2 ? 2 : L < .42 ? 3 : 4; t = clamp(t + lo, lo + 1, hi - 1);
      const k = r.pick(kinds); p.stamp(Math.round(x - sw / 2), Math.round(y - sh / 2), k, { a: ramp[t + (L > .1 ? 1 : 0)], b: ramp[t], c: ramp[t - 1] }, r.chance(.5));
    }
  }
  p.edge((c, e) => e.b || e.r ? ramp[lo] : (e.l || e.t) && (e.x + e.y) % 5 ? ramp[lo + 1] : undefined);
  if (o.dots) for (let i = 0, n = 0; i < 400 && n < o.dots.n; i++) { const x = r.int(4, w - 5), y = r.int(4, h - 5); if (p.get(x, y) < 0 || p.get(x + 3, y + 3) < 0 || p.get(x - 2, y - 1) < 0) continue; const d = o.dots.d; p.stamp(x, y, d, o.dots.key); n++; }
  return p;
}
export function bark(p, x0, y0, x1, y1, w0, w1, ramp, r, bend = 0) { // a trunk from the bottom (x0,y0,w0) to the top (x1,y1,w1)
  const n = Math.abs(y1 - y0); for (let i = 0; i <= n; i++) { const t = i / n, y = Math.round(y0 + (y1 - y0) * t), w = w0 + (w1 - w0) * Math.pow(t, .55), cx = x0 + (x1 - x0) * t + Math.sin(t * Math.PI) * bend, a = Math.round(cx - w / 2), b = Math.round(cx + w / 2);
    for (let x = a; x < b; x++) { const u = (x - a) / (b - a); let k = u < .12 ? 2 : u < .38 ? 4 : u < .68 ? 3 : u < .86 ? 2 : 1; const g = Math.sin((x - cx) * 1.35 + Math.sin(y * .19 + x * .6) * 1.7); if (g > .72) k--; if (g < -.85 && u > .1 && u < .5) k++; p.set(x, y, ramp[clamp(k, 0, 5)]); } p.set(a, y, ramp[1]); p.set(b - 1, y, ramp[0]); }
  return p;
}
