// The nine lanterns of the game (data/lanterns.json), each with its own shape and light. 17 wide, 21 high.
import { Pix } from './pix.js';
import { R } from './ramps.js';
const I = R.iron, W = R.wood, S = R.blue, G = R.gold;
// half widths from the top of the glass down; light: rim to heart
const KIND = {
  paper: { rows: [3, 5, 6, 7, 7, 8, 8, 8, 8, 7, 7, 6, 5, 3], light: R.lamp, cap: [W[4], W[2]], ribs: 3 },
  glass: { rows: [5, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 5], light: [0x29528a, 0x3580b0, 0x4fb3cc, 0x8fdcdc, 0xd3f5ea], cap: [I[4], I[2]], bars: [0], frame: I[2] },
  silver: { rows: [2, 3, 4, 5, 6, 7, 7, 7, 7, 6, 5, 4, 3, 2], light: [0x7391b8, 0xa9c5da, 0xe6f3fb, 0xe6f3fb, 0xfff7d6], cap: [S[5], S[3]], bars: [-4, 4], frame: S[4] },
  moonlit: { rows: [3, 5, 6, 7, 7, 7, 7, 7, 7, 7, 7, 6, 5, 3], light: [0x3a2760, 0x5f4396, 0x8f6cc4, 0xc5a5e3, 0xfff7d6], cap: [R.violet[2], R.violet[0]], moon: true, frame: R.violet[0] },
  dawn: { rows: [2, 3, 3, 4, 4, 5, 5, 6, 6, 7, 7, 8, 8, 8], light: [0x9c3a3c, 0xcf5c42, 0xee8f58, 0xf4c99b, 0xfff7d6], cap: [G[3], G[1]], rays: true, frame: G[2] },
  patient: { rows: [6, 6, 6, 5, 4, 3, 2, 2, 3, 4, 5, 6, 6, 6], light: [0x2f6145, 0x46844a, 0x6ea84e, 0xa2c95a, 0xd6e27e], cap: [W[4], W[2]], frame: W[2] },
  kindred: { rows: [6, 7, 8, 8, 8, 8, 7, 7, 6, 5, 4, 3, 2, 1], light: [0x8a2f63, 0xc2528a, 0xee8ba8, 0xfbc6c4, 0xfff7d6], cap: [G[3], G[1]], notch: true, frame: R.rose[0] },
  cradle: { rows: [4, 5, 5, 6, 6, 7, 7, 8, 8, 8, 8, 7, 6, 5], light: [0x8a5a2c, 0xc98f36, 0xdcb578, 0xf1d9a2, 0xfff7d6], cap: [W[5], W[3]], wicker: true, frame: R.path[0] },
  everlight: { rows: [1, 2, 3, 4, 6, 8, 8, 6, 5, 4, 3, 3, 2, 1], light: [0xffbd4a, 0xffe88c, 0xfff7d6, 0xfff7d6, 0xfff7d6], cap: [G[4], G[2]], frame: G[3] },
};
export const LANTERNS = Object.keys(KIND);
export function lanternOf(kind, lit = true) {
  const k = KIND[kind], p = new Pix(17, 21), c = 8, y0 = 5, n = k.rows.length;
  p.rect(c, 0, 1, 2, I[3]); p.rect(c - 1, 0, 3, 1, I[4]); p.rect(c - 2, 2, 5, 1, k.cap[0]); p.rect(c - 4, 3, 9, 1, k.cap[0]); p.rect(c - 4, 4, 9, 1, k.cap[1]);
  k.rows.forEach((q, j) => { const y = y0 + j; for (let i = -q; i <= q; i++) { const u = i / 8, v = (j - n * .55) / (n * .55), d = u * u * 1.1 + v * v; let t = d < .1 ? 4 : d < .36 ? 3 : d < .8 ? 2 : 1; let col = lit ? k.light[t] : [S[1], S[1], S[2], S[2], S[3]][t], glow = lit ? k.light[Math.max(0, t - (t > 3 ? 0 : 1))] : 0;
      if (k.ribs && j % k.ribs === 2) { col = lit ? k.light[Math.max(0, t - 1)] : S[1]; glow = lit ? k.light[0] : 0; }
      if (k.wicker && ((i + j * 2) & 3) === 0) { col = R.path[0]; glow = 0; }
      if (k.bars && k.bars.includes(i) || k.rays && (i === Math.round(q * .5) || i === -Math.round(q * .5))) { col = k.frame; glow = 0; }
      if (k.moon) { const a = (i + 1) * (i + 1) + (j - 7) * (j - 7) < 17, b = (i - 2) * (i - 2) + (j - 6) * (j - 6) < 13; if (a && !b) { col = lit ? k.light[4] : S[4]; glow = lit ? k.light[4] : 0; } else { col = lit ? k.light[d < .4 ? 2 : 1] : S[1]; glow = lit ? k.light[1] : 0; } }
      if (k.notch && j < 2 && Math.abs(i) < 2 - j) continue; if (k.frame && Math.abs(i) === q) { col = k.frame; glow = 0; }
      p.set(c + i, y, col); if (glow) p.lit(c + i, y, glow); } });
  const b = k.rows[n - 1]; p.rect(c - Math.max(b, 2), y0 + n, Math.max(b, 2) * 2 + 1, 1, k.cap[1]); if (kind !== 'kindred' && kind !== 'everlight') p.rect(c - 1, y0 + n + 1, 3, 1, k.cap[1]); else p.rect(c, y0 + n + 1, 1, 1, k.cap[0]); return p;
}
