// How each element looks when it lands, in the picture's own pixels. Every drawing is a function of time, so nothing is left behind.
import { C, TONES } from './pix.js';
const h = (i, k = 0) => { let n = Math.imul(i + 1, 374761393) ^ Math.imul(k + 1, 668265263); n = Math.imul(n ^ (n >>> 13), 1274126177); n = Math.imul(n ^ (n >>> 15), 2246822519); return ((n ^ (n >>> 16)) >>> 0) / 4294967296; }, clamp = (x, a = 0, b = 1) => Math.min(b, Math.max(a, x)), out = t => 1 - (1 - t) ** 3, span = (t, a, b) => clamp((t - a) / (b - a)), TAU = 6.2832;
/** 1, 2 or 3 by a move's power. */
export const levelOf = m => m.power >= 96 ? 3 : m.power >= 64 ? 2 : 1;
/** Which mystic moves fly from the user, and which come from the sky or the ground. */
export const FLIES = { None: 1, Fire: 1, Water: 1, Wind: 1, Shadow: 1, Venom: 1, Metal: 1, Ice: 1 };
/** What bursts out in the real world, lit and falling. */
export const BURST = { None: ['dust', 6], Fire: ['sparks', 14], Water: ['drops', 16], Plant: ['leaves', 14], Wind: ['leaves', 6], Earth: ['stones', 12], Ice: ['snow', 14], Shadow: ['shade', 14], Light: ['motes', 14], Storm: ['sparks', 14], Metal: ['sparks', 10], Venom: ['shade', 10], Mind: ['hearts', 5] };

// x,y: the feet of whoever is hit. mid: half its height. L: 1..3. d: +1 when it comes from the left.
const LAND = {
  None(p, t, x, y, mid, L, d, T) {
    const c = y - mid, r = 4 + out(t) * (10 + L * 6), n = 5 + L * 2;
    for (let i = 0; i < n; i++) { const a = i / n * TAU + .4, r0 = r * (.35 + t * .5), r1 = r * (i % 2 ? 1 : .75); if (t < .8) p.line(x + Math.cos(a) * r0, c + Math.sin(a) * r0, x + Math.cos(a) * r1, c + Math.sin(a) * r1, t < .35 ? T[3] : T[1], t < .5 && L > 1 ? 2 : 1); }
    if (t < .3) p.disc(x, c, (3 + L * 2) * (1 - t * 2.5) + 2, T[3]);
  },
  Fire(p, t, x, y, mid, L, d, T) {
    if (L === 3 && t < .7) { const r = out(t) * 34; p.ring(x, y, r, T[1], 2, .38); p.ring(x, y, Math.max(1, r - 3), T[2], 1, .38); }
    const n = [4, 7, 11][L - 1], w = 7 + L * 6;
    for (let i = 0; i < n; i++) {
      const s = h(i) * .35, k = span(t, s, s + .62); if (k <= 0 || k >= 1) continue;
      const X = x + (h(i, 1) - .5) * 2 * w, H = (9 + h(i, 2) * 8 + L * 5) * Math.sin(k * Math.PI) * (1.15 - Math.abs(X - x) / w * .5), b = y - 1 - k * 9 + h(i, 5) * 5, r = 2.2 + L * .9 + h(i, 3) * 2;
      for (const [tone, q] of [[0, 1.25], [1, 1], [2, .66], [3, .34]]) for (let j = 0; j < H * q; j++) { const u = j / (H * q), W = r * q * Math.sqrt(Math.max(0, 1 - u)) * (.75 + .5 * Math.sin(u * 2.4 + .6)), sw = Math.sin(j * .42 - t * 26 + i * 2) * u * 2.6; if (W > .4) p.box(X + sw - W, b - j - (1 - q) * 1.5, W * 2, 1, T[tone]); }
    }
    for (let i = 0; i < 6 * L; i++) { const k = span(t, h(i, 7) * .5, .55 + h(i, 7) * .45); if (k > 0 && k < 1) p.dot(x + (h(i, 8) - .5) * w * 2.4 + Math.sin(k * 7 + i) * 3, y - k * (26 + L * 10), k < .5 ? T[3] : T[1], h(i, 9) > .6 ? 2 : 1); }
  },
  Water(p, t, x, y, mid, L, d, T) {
    // A wave runs in at full strength; then water stands up all round and falls back in drops.
    if (L === 3 && t < .6) { const k = t / .6, X = x - d * 46 + d * k * 78, H = 34 * Math.sin(Math.min(1, k * 1.2) * Math.PI * .84); for (let i = -17; i < 15; i++) { const u = (i + 17) / 32, q = H * (u < .74 ? (u / .74) ** 1.5 : 1 - ((u - .74) / .26) ** 2 * .7) + Math.sin(i * .8 + t * 30), Y = y + 6; if (q > 1) { p.box(X + i * d, Y - q - 1, 1, q + 1, T[0]); p.box(X + i * d, Y - q, 1, q * .8, T[1]); p.box(X + i * d, Y - q, 1, Math.min(q, 3 + (i & 1) * 2), i % 4 ? T[2] : T[3]); if ((i + 40) % 5 === 0) p.box(X + i * d, Y - q * .55, 2, 1, T[2]); } } }
    const n = [5, 7, 9][L - 1], R = 9 + L * 5, s0 = L === 3 ? .2 : 0, q = span(t, s0, s0 + .62), up = (mid * .9 + 6 + L * 7) * Math.sin(Math.min(1, q * 1.12) * Math.PI);
    if (q > 0 && q < 1) for (const back of [true, false]) for (let i = 0; i < n; i++) { const a = (i + .5) / n * Math.PI + (back ? Math.PI : 0), cx = x + Math.cos(a) * R * (.6 + q * .75), cy = y + 1 + Math.sin(a) * R * .34 * (.6 + q * .75), H = up * (.72 + h(i, back ? 3 : 4) * .5) * (back ? 1 : .72), lean = Math.cos(a) * 5 * q, w = 2.2 + L * .5; for (let j = 0; j < H; j++) { const u = j / H, W = w * (1 - u * .75); p.box(cx + lean * u * u - W - 1, cy - j, W * 2 + 2, 1, T[0]); } for (let j = 0; j < H; j++) { const u = j / H, W = w * (1 - u * .75); p.box(cx + lean * u * u - W, cy - j, W * 2, 1, u > .8 ? T[3] : T[1]); p.box(cx + lean * u * u - W, cy - j, Math.max(1, W * .8), 1, u > .5 ? T[3] : T[2]); } }
    for (let i = 0; i < 6 + L * 4; i++) { const k = span(t, s0 + .12 + h(i) * .1, s0 + .74); if (k > 0 && k < 1) { const a = h(i, 1) * TAU, X = x + Math.cos(a) * (6 + (16 + L * 8) * k), Y = y - Math.sin(k * Math.PI) * (mid + 8 + L * 6) * (.6 + h(i, 2) * .6) + Math.sin(a) * 6, z = h(i, 3) > .5 ? 3 : 2; p.dot(X, Y, T[0], z + 1); p.dot(X, Y, k < .6 ? T[3] : T[2], z - 1); } }
    for (let i = 0; i < 2; i++) { const k = span(t, s0 + i * .2, s0 + .6 + i * .2); if (k > 0 && k < 1) { p.ring(x, y + 2, 6 + out(k) * (14 + L * 7), k < .5 ? T[3] : T[2], 1, .36); p.ring(x, y + 3, 6 + out(k) * (14 + L * 7), T[1], 1, .36); } }
  },
  Plant(p, t, x, y, mid, L, d, T) {
    // Vines burst out of the ground, close round the body, then let go in a flurry of leaves.
    const n = [2, 4, 6][L - 1], g = out(span(t, 0, .4)), gone = span(t, .66, .92);
    for (let i = 0; i < n; i++) {
      const side = i % 2 ? 1 : -1, k = i >> 1, x0 = x + side * (15 + L * 2 + k * 5), H = mid * 1.6 + 8 + L * 5 - k * 7, N = Math.round(H * g), w = 2.4 + L * .35, at = u => x0 - side * (18 + k * 4) * Math.sin(u * 2.1) + Math.sin(u * 8 + i) * 1.4;
      for (const pass of [0, 1]) for (let j = Math.round(H * gone); j < N; j++) { const u = j / H, W = Math.max(1, w * (1 - u * .62)), X = at(u), Y = y + 3 - j + k; if (!pass) p.box(X - W - 1, Y - (j === N - 1 ? 1 : 0), W * 2 + 2, 1, T[0]); else { p.box(X - W, Y, W * 2, 1, T[1]); p.box(X - W, Y, Math.max(1, W * .8), 1, j % 5 ? T[2] : T[3]); if (j % 8 === 4) { const q = (j >> 3) % 2 ? 1 : -1; p.box(X + q * (W + 1) - 1, Y - 1, 3, 2, T[0]); p.dot(X + q * (W + 2), Y - 1, T[3]); } } }
      for (let j = 7; j < N; j += 11) if (j > H * gone) { const u = j / H, q = (j + i) % 2 ? 1 : -1, X = at(u) + q * 6, Y = y + 2 - j + k; p.disc(X, Y, 3.6, T[0]); p.disc(X, Y, 2.7, T[1]); p.box(X - 2, Y - 2, 3, 1, T[2]); p.box(X - 1, Y - 1, 1, 1, T[3]); }
    }
    for (let i = 0; i < 5 + L * 4; i++) { const k = span(t, .34 + h(i) * .22, .8 + h(i, 6) * .2); if (k > 0 && k < 1) { const X = x + (h(i, 2) - .5) * (30 + (26 + L * 10) * k) + Math.sin(k * 8 + i) * 3, Y = y - mid * 2 * h(i, 4) - 8 * Math.sin(k * Math.PI) + k * 12; p.box(X - 1, Y - 1, 5, 3, T[0]); p.box(X, Y, 3, 1, T[2]); p.box(X + 1, Y - 1, 2, 1, T[3]); } }
  },
  Wind(p, t, x, y, mid, L, d, T) {
    const n = [2, 3, 5][L - 1];
    for (let i = 0; i < n; i++) { const s = i * .11, k = span(t, s, s + .5); if (k <= 0 || k >= 1) continue; const Y = y - mid * .8 - (i - (n - 1) / 2) * 8, R = 13 + L * 4 + i * 2, a0 = (i % 2 ? .5 : 0) + k * .9 * d; for (const [r, c, w] of [[R, T[1], 2], [R - 2, T[2], 2], [R - 4, T[3], 1]]) p.ring(x, Y, r, c, w, .42, a0, .42 * Math.sin(k * Math.PI)); }
    if (L === 3) for (let i = 0; i < 22; i++) { const u = i / 22, a = u * 9 + t * 22, r = 4 + u * 20, Y = y + 2 - u * (mid * 2 + 16); if (t < .9 && t > u * .3) p.box(x + Math.cos(a) * r - 2, Y, 5, 1, i % 3 ? T[2] : T[3]); }
    for (let i = 0; i < 5 + L * 3; i++) { const k = (t * 1.4 + h(i)) % 1; if (t < .85) p.box(x - d * 34 + d * k * 68, y - mid * 1.7 * h(i, 2) - Math.sin(k * 3) * 5, 4 + h(i, 3) * 7, 1, h(i, 4) > .5 ? T[3] : T[2]); }
  },
  Earth(p, t, x, y, mid, L, d, T) {
    const n = [3, 5, 7][L - 1], down = span(t, .66, 1);
    for (let i = 0; i < n; i++) { const a = -1 + 2 * (i + .5) / n, s = Math.abs(a) * .12, g = out(span(t, s, s + .2)) * (1 - down), X = x + a * (11 + L * 6), H = (mid + 8 + L * 6) * (1.05 - Math.abs(a) * .55) * g, W = 4 + L; for (let j = 0; j < H; j++) { const w = W * (1 - j / H) ** .7, q = X + a * j * .35, Y = y + 4 - Math.round(Math.abs(a) * 3) - j; if (j < 3 && w > 2) { const cut = 3 - j; p.box(q - w + cut - 1, Y, (w - cut) * 2 + 2, 1, T[0]); p.box(q - w + cut, Y, (w - cut) * 2, 1, T[1]); continue; } p.box(q - w - 1, Y, w * 2 + 2, 1, T[0]); p.box(q - w, Y, w * 2, 1, T[1]); p.box(q - w, Y, w * .8, 1, T[2]); if (j > H - 4) p.box(q - w, Y, w, 1, T[3]); } }
    for (let i = 0; i < 6 + L * 4; i++) { const k = span(t, .06 + h(i) * .1, .8); if (k > 0 && k < 1) { const a = (h(i, 1) - .5) * 2, X = x + a * (24 + L * 8) * k, Y = y - Math.sin(k * Math.PI) * (16 + L * 8) * (.5 + h(i, 2) * .6), s = 2 + (h(i, 3) * 2 | 0); p.dot(X, Y, T[0], s + 2); p.dot(X, Y, T[1], s); p.dot(X - 1, Y - 1, T[2], Math.max(1, s - 1)); } }
    if (L === 3 && t < .4) p.ring(x, y + 3, 8 + out(t / .4) * 34, T[3], 2, .36);
  },
  Ice(p, t, x, y, mid, L, d, T) {
    const n = [4, 6, 8][L - 1], g = out(span(t, 0, .3)), broke = span(t, .6, 1), c = y - mid;
    for (let i = 0; i < n; i++) {
      const a = i / n * TAU + .5, R = 9 + L * 3, bx = x + Math.cos(a) * R, by = c + Math.sin(a) * R * .75, H = (8 + L * 4 + h(i) * 5) * g;
      if (broke <= 0) for (const [grow, dark] of [[2.4, true], [2, false]]) for (let j = 0; j < H - (dark ? 0 : 1); j++) { const u = j / H, w = (u < .3 ? u / .3 : 1 - (u - .3) / .7) * (grow + L * .5); p.dot(bx + Math.cos(a) * j, by + Math.sin(a) * j * .8, dark ? T[0] : u > .55 ? T[3] : T[2], Math.max(1, Math.round(dark ? w * 2 + 1 : w * 1.3))); }
      else if (broke < 1) for (let q = 0; q < 4; q++) p.dot(bx + Math.cos(a) * (H * q / 4 + broke * 16) + (h(i, q) - .5) * 8, by + Math.sin(a) * (H * q / 4 + broke * 10) + broke * broke * 22, q % 2 ? T[3] : T[2], broke < .5 ? 2 : 1);
    }
    if (t < .5) { const r = 6 + t * 40; for (let i = 0; i < 6; i++) { const a = i / 6 * TAU; p.line(x + Math.cos(a) * r * .6, c + Math.sin(a) * r * .5, x + Math.cos(a) * r, c + Math.sin(a) * r * .8, T[3]); } }
  },
  Shadow(p, t, x, y, mid, L, d, T) {
    const n = [5, 8, 11][L - 1], c = y - mid, k = span(t, 0, .45), R = (1 - k) * (26 + L * 7) + 5;
    for (let i = 0; i < n; i++) { const a = i / n * TAU + t * 4, r = R * (.85 + .3 * h(i)); if (t < .5) for (let j = 6; j >= 0; j--) { const q = r + j * 3, b = a - j * .13; p.dot(x + Math.cos(b) * q, c + Math.sin(b) * q * .72, j < 2 ? T[2] : j < 5 ? T[1] : T[0], Math.max(1, 5 - j)); } }
    if (t > .32) { const q = span(t, .32, 1), r = (5 + L * 4) * Math.sin(Math.min(1, q * 1.4) * Math.PI) + 1; if (q < .72) { for (const [g, col] of [[2, T[2]], [0, T[1]], [-2, T[0]]]) for (let j = -r - 3; j <= r + 3; j++) { const e = r + g + Math.sin(j * .9 + t * 24) * 1.6, z = e * e - j * j; if (z > 0) { const W = Math.sqrt(z); p.box(x - W + Math.sin(j * .7 + t * 18) * 1.4, c + j, W * 2, 1, col); } } for (const e of [-1, 1]) { p.box(x + e * r * .38 - 1, c - 1, 3, 2, T[3]); } } for (let i = 0; i < 5 + L * 3; i++) { const a = h(i) * TAU, z = 6 + out(q) * (16 + L * 9); if (q < .9) p.line(x + Math.cos(a) * z * .7, c + Math.sin(a) * z * .55, x + Math.cos(a) * z, c + Math.sin(a) * z * .8, q < .45 ? T[3] : T[2]); } }
  },
  Light(p, t, x, y, mid, L, d, T) {
    const n = L === 3 ? 3 : 1, s = [0, -17, 17];
    for (let i = 0; i < n; i++) { const q = span(t, i * .1, .62 + i * .12); if (q <= 0 || q >= 1) continue; const w = Math.sin(q * Math.PI) * (i ? 4 : 3 + L * 3), X = x + s[i]; for (let Y = -2; Y < y + 2; Y++) { const e = Y > y - 3 ? 2 : 0; if ((Y + (t * 60 | 0)) % 7 < 6) p.box(X - w - 2 + e, Y, (w + 2 - e) * 2, 1, T[1]); p.box(X - w + e, Y, (w - e) * 2, 1, T[2]); p.box(X - w * .45, Y, w * .9, 1, T[3]); } p.ring(X, y, w * 2.2 + 4, T[2], 2, .36); }
    for (let i = 0; i < 5 + L * 4; i++) { const k = span(t, .15 + h(i) * .35, .6 + h(i) * .4); if (k > 0 && k < 1) { const X = x + (h(i, 1) - .5) * (30 + L * 12), Y = y - h(i, 2) * mid * 2 - k * 10, r = Math.sin(k * Math.PI) * (2 + h(i, 3) * 2.4); p.line(X - r, Y, X + r, Y, T[3]); p.line(X, Y - r, X, Y + r, T[3]); p.dot(X, Y, T[2]); } }
  },
  Storm(p, t, x, y, mid, L, d, T) {
    for (let b = 0; b < L; b++) {
      const k = t - b * .17; if (k < 0 || k > .34 || (k > .12 && k < .17)) continue; const X = x + [0, -15, 13][b], ax = X + (h(b, 9) - .5) * 40, ay = -4, N = 8, top = y - 2, pts = [[ax, ay]];
      for (let i = 1; i <= N; i++) { const u = i / N; pts.push([i === N ? X : ax + (X - ax) * u + (h(i, b + (k > .15 ? 7 : 1)) - .5) * 24 * (1 - u * .5), ay + (top - ay) * u]); }
      for (const [c, w] of [[T[1], 5], [T[2], 3], [T[3], 1]]) for (let i = 0; i < N; i++) p.line(...pts[i], ...pts[i + 1], c, w);
      const m = pts[4]; if (L > 1) for (const [c, w] of [[T[2], 2], [T[3], 1]]) { p.line(...m, m[0] + 14, m[1] + 12, c, w); p.line(m[0] + 14, m[1] + 12, m[0] + 11, m[1] + 24, c, w); } p.ring(X, y, 5 + k * 50, T[3], 2, .36);
    }
    if (t > .3) for (let i = 0; i < 3 + L * 2; i++) { if (Math.floor(t * 22 + i * 3) % 3 || t > .92) continue; const a = h(i, 4) * TAU, X = x + Math.cos(a) * (8 + L * 3), Y = y - mid + Math.sin(a) * mid * .9; p.line(X, Y, X + 4, Y + 3, T[3]); p.line(X + 4, Y + 3, X + 2, Y + 5, T[2]); p.line(X + 2, Y + 5, X + 7, Y + 8, T[2]); }
  },
  Metal(p, t, x, y, mid, L, d, T) {
    const c = y - mid, cuts = [[[1, .7]], [[1, .7], [-1, .75]], [[1, .8], [-1, .8], [1, .05]]][L - 1];
    cuts.forEach(([a, b], i) => { const k = span(t, i * .16, .34 + i * .16), fade = span(t, .3 + i * .16, .62 + i * .16); if (k <= 0 || fade >= 1) return; const R = 17 + L * 6, l = out(k), x0 = x - a * R, y0 = c - b * R, w = Math.round((3 + L) * (1 - fade)); for (const [col, q] of [[T[1], w + 1], [T[2], w], [T[3], Math.max(1, w - 2)]]) if (q > 0) for (let j = 0; j <= 40 * l; j++) { const u = j / 40; p.dot(x0 + a * 2 * R * u, y0 + b * 2 * R * u - Math.sin(u * Math.PI) * 4, col, Math.max(1, Math.round(q * Math.sin((.08 + u * .84) * Math.PI)))); } });
    for (let i = 0; i < 6 + L * 4; i++) { const k = span(t, .12 + h(i) * .2, .62 + h(i) * .3); if (k > 0 && k < 1) { const a = h(i, 1) * TAU, r = 6 + out(k) * (18 + L * 6), X = x + Math.cos(a) * r, Y = c + Math.sin(a) * r * .8 + k * k * 14; p.line(X, Y, X + Math.cos(a) * 3, Y + Math.sin(a) * 3, k < .5 ? T[3] : C.gold); } }
  },
  Venom(p, t, x, y, mid, L, d, T) {
    const n = [6, 10, 15][L - 1], W = 10 + L * 6, k0 = out(span(t, 0, .3)) * (1 - span(t, .75, 1)); if (k0 > 0) for (let j = -4; j <= 4; j++) { const w = Math.sqrt(1 - (j / 5) ** 2) * (W + 6) * k0; p.box(x - w, y + 1 + j, w * 2, 1, j > 2 || j < -3 ? T[0] : j < -1 ? T[2] : T[1]); }
    for (let i = 0; i < n; i++) { const s = h(i) * .45, k = span(t, s, s + .5); if (k <= 0 || k >= 1) continue; const X = x + (h(i, 1) - .5) * 2 * W + Math.sin(k * 8 + i) * 2, Y = y + 2 - k * (mid * 1.3 + 8 + L * 5) * (.6 + h(i, 2) * .6), r = (2 + h(i, 3) * 2.6 + L * .5) * Math.min(1, k * 3); if (k < .84) { p.disc(X, Y, r + 1, T[0]); p.disc(X, Y, r, i % 3 ? T[2] : T[1]); p.dot(X - r * .4, Y - r * .5, T[3], r > 3 ? 2 : 1); } else for (let q = 0; q < 5; q++) { const a = q / 5 * TAU; p.dot(X + Math.cos(a) * (r + 3), Y + Math.sin(a) * (r + 3), T[3]); } }
  },
  Mind(p, t, x, y, mid, L, d, T) {
    // Rings that ripple like a thought, and a slow spiral behind the eyes.
    const c = y - mid, n = 1 + L;
    for (let i = 0; i < n; i++) { const k = span(t, i * .12, .6 + i * .12); if (k <= 0 || k >= 1) continue; const r = (L === 3 && i % 2 ? 1 - k : k) * (20 + L * 6) + 4, w = k < .55 ? 2 : 1; for (const [g, col] of [[w + 2, T[0]], [w, k < .35 ? T[3] : k < .7 ? T[2] : T[1]]]) for (let a = 0; a < 90; a++) { const b = a / 90 * TAU, q = r + Math.sin(b * 5 + t * 12 + i * 2) * 1.8; if (k > .72 && a % 4 > 1) continue; p.dot(x + Math.cos(b) * q, c + Math.sin(b) * q * .78, col, g); } }
    const q = Math.sin(span(t, 0, .8) * Math.PI); if (q > .05) for (const [g, col] of [[4, T[0]], [2, T[3]]]) for (let i = 0; i < 70; i++) { const u = i / 70, a = u * 11 + t * 16, r = u * (6 + L * 3.4) * q; p.dot(x + Math.cos(a) * r, c + Math.sin(a) * r * .85, g === 2 && u > .55 ? T[2] : col, g); }
  },
};
/** What a mystic move throws, at x,y after k of its way. (vx,vy) is where it is heading. */
function shot(p, el, k, x, y, vx, vy, L, T) {
  const r = 2.5 + L * 1.4, s = Math.hypot(vx, vy) || 1, ux = vx / s, uy = vy / s;
  if (el === 'Wind') { for (let j = 2; j >= 0; j--) p.ring(x - ux * j * 6, y - uy * j * 6, r + 4 - j, j ? T[1] : T[3], 2, 1, Math.atan2(uy, ux) / TAU - .2, .4); return; }
  if (el === 'Metal') { for (let j = -r; j < r + 5; j++) p.dot(x + ux * j, y + uy * j, j > r ? T[3] : T[2], Math.max(1, Math.round(4 - Math.abs(j) * .3))); return; }
  for (let j = 5 + L * 2; j > 0; j--) { const w = Math.sin(j * 1.7 + k * 30) * (el === 'Fire' || el === 'Shadow' ? 2.4 : 1.1); p.dot(x - ux * j * 3.4 - uy * w, y - uy * j * 3.4 + ux * w, j > 4 ? T[0] : j > 2 ? T[1] : T[2], Math.max(1, Math.round(r * 1.5 - j * .6))); }
  p.disc(x, y, r + 1.5, T[0]); p.disc(x, y, r + .5, T[1]); p.disc(x - .5, y - .5, r - 1, T[2]); p.dot(x - r * .3, y - r * .4, T[3], 2);
}

/** Everything short-lived that is drawn over the world. at() gives the place each time, since the camera may shake. */
export class Effects {
  constructor() { this.all = []; }
  add(dur, draw, over = false) { const f = { t: 0, was: 0, s: 0, dur, draw, over }; this.all.push(f); return f; }
  step(dt) { for (let i = this.all.length - 1; i >= 0; i--) { const f = this.all[i]; f.t += dt; if (f.t >= f.dur) this.all.splice(i, 1); } }
  before() { for (const f of this.all) f.was = f.t; }
  show(a) { for (const f of this.all) f.s = f.was + (f.t - f.was) * a; }
  draw(p, over) { for (const f of this.all) if (f.over === over) f.draw(p, Math.min(1, f.s / f.dur), f.s); }
  clear() { this.all.length = 0; }
  land(element, L, at, d) { const T = TONES[element] ?? TONES.None, f = LAND[element] ?? LAND.None; this.add([.5, .6, .72][L - 1], (p, t) => { const q = at(); f(p, t, q.x, q.y, q.mid, L, d, T); }); }
  fly(element, L, from, to, dur) { const T = TONES[element] ?? TONES.None; this.add(dur, (p, t) => { const a = from(), b = to(), x0 = a.x, y0 = a.y - a.mid, x1 = b.x, y1 = b.y - b.mid, k = t * t * .5 + t * .5; shot(p, element, t, x0 + (x1 - x0) * k, y0 + (y1 - y0) * k - Math.sin(t * Math.PI) * 10, x1 - x0, y1 - y0 - Math.cos(t * Math.PI) * 20, L, T); }); }
  /** Light gathering round whoever is about to use a mystic move. */
  gather(element, at, dur = .22) { const T = TONES[element] ?? TONES.None; this.add(dur, (p, t) => { const q = at(); for (let i = 0; i < 9; i++) { const a = h(i) * TAU, r = (1 - t) * (15 + h(i, 1) * 9) + 2; p.dot(q.x + Math.cos(a) * r, q.y - q.mid + Math.sin(a) * r * .8, t > .6 ? T[3] : T[2], 1 + (i & 1)); } }); }
  /** Steps going up or down: arrows round the body. */
  lift(at, up, tones, n = 1) {
    this.add(.5, (p, t) => { const q = at(); for (let i = 0; i < 3 + Math.min(4, n); i++) { const k = span(t, i * .07, .62 + i * .07); if (k <= 0 || k >= 1) continue; const X = q.x + ((i % 3) - 1) * 11 + (i > 2 ? 5 : 0), Y = up ? q.y - 2 - k * (q.mid * 1.8) : q.y - q.mid * 1.8 + k * (q.mid * 1.7), s = up ? -1 : 1, c = k < .7 ? tones[2] : tones[1]; for (const [col, hi] of [[C.ink, 3], [c, 2]]) for (let j = 0; j < 4; j++) { p.box(X - j, Y - s * j, 1, hi, col); p.box(X + j, Y - s * j, 1, hi, col); } } });
  }
  glow(at, tones, dur = .5) { this.add(dur, (p, t) => { const q = at(); for (let i = 0; i < 12; i++) { const k = span(t, h(i) * .4, .55 + h(i) * .45); if (k <= 0 || k >= 1) continue; const X = q.x + (h(i, 1) - .5) * 28, Y = q.y - k * (q.mid * 1.9 + 4), r = Math.sin(k * Math.PI) * 2.6; p.line(X - r, Y, X + r, Y, tones[2]); p.line(X, Y - r, X, Y + r, tones[3]); } p.ring(q.x, q.y + 1, 6 + out(t) * 14, tones[t < .6 ? 3 : 2], 1, .38); }); }
  zeds(at) { this.add(.55, (p, t) => { const q = at(); for (let i = 0; i < 2; i++) { const k = span(t, i * .25, .75 + i * .25); if (k > 0 && k < 1) p.text('z', q.x + 6 + i * 5 + k * 4, q.y - q.mid * 1.6 - k * 10, C.light, { size: i ? 'big' : 'small', edge: C.ink }); } }); }
  /** A line of light between two who work together. */
  join(a, b, tones) { this.add(.42, (p, t) => { const u = a(), v = b(), y0 = u.y - u.mid, y1 = v.y - v.mid; for (let i = 0; i < 14; i++) { const k = i / 13, on = t * 1.7 - Math.abs(k - .5) * .6; if (on <= 0 || on > 1.25) continue; const X = u.x + (v.x - u.x) * k, Y = y0 + (y1 - y0) * k - Math.sin(k * Math.PI) * 9 + Math.sin(k * 12 + t * 20) * 1.6; p.dot(X, Y, tones[1], 4); p.dot(X, Y, tones[3], 2); } for (const q of [u, v]) p.ring(q.x, q.y + 1, 7 + t * 12, tones[2], 1, .38); }); }
  /** Bits of light being pulled into a lantern. */
  pullIn(from, to, colour, dur) { this.add(dur, (p, t) => { const a = from(), b = to(); for (let i = 0; i < 26; i++) { const s = h(i) * .45, k = span(t, s, s + .55); if (k <= 0 || k >= 1) continue; const e = k * k, X0 = a.x + (h(i, 1) - .5) * 30, Y0 = a.y - h(i, 2) * a.mid * 2, w = Math.sin(k * 5 + i) * 7 * (1 - k); p.dot(X0 + (b.x - X0) * e + w, Y0 + (b.y - 6 - Y0) * e - Math.sin(k * Math.PI) * 8, k > .6 ? C.light : colour, i % 3 ? 2 : 3); } }); }
  ringOut(at, tones, r = 40, dur = .5) { this.add(dur, (p, t) => { const q = at(), k = out(t); p.ring(q.x, q.y - 4, 4 + k * r, tones[3], t < .5 ? 2 : 1, .7); p.ring(q.x, q.y - 4, 2 + k * r * .8, tones[2], 1, .7); for (let i = 0; i < 12; i++) { const a = i / 12 * TAU, z = 5 + k * r * 1.05; if (t < .85) p.dot(q.x + Math.cos(a) * z, q.y - 4 + Math.sin(a) * z * .7, tones[i % 2 ? 2 : 3], t < .5 ? 3 : 1); } }); }
  /** Words and numbers that jump up and hang a moment. */
  word(at, s, colour, { big = false, up = 0, dur = .8, edge = C.ink } = {}) { this.add(dur, (p, t) => { if (t > .9 && Math.floor(t * 60) % 2) return; const q = at(), j = t < .16 ? Math.sin(t / .16 * Math.PI * .5) * 11 : 11 + Math.sin(Math.min(1, (t - .16) / .14) * Math.PI) * -2, y = Math.max(3, q.y - q.mid * 1.05 - up - j); if (big) p.number(s, q.x, y, colour, edge); else p.text(s, q.x, y, colour, { size: 'small', align: .5, edge }); }, true); }
}
