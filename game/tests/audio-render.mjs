// Plays Kithlight's music into a sample buffer without a browser, by the same rules as src/audio/audio.js. For measuring only.
import { compile, notes } from "../src/audio/score.js"; import { VOICES, DRUMS, sampleOf, makeSample } from "../src/audio/voices.js"; import { ECHO } from "../src/audio/mix.js";
export const SR = 32000; const kept = new Map(); export const sample = k => { let s = kept.get(k); if (!s) kept.set(k, s = makeSample(k, SR)); return s; };
export function render(name, { seconds, parts, from = 0 } = {}) {
  const c = compile(name), len = seconds ?? c.seconds + (c.once ? 1.5 : 0), n = Math.ceil(len * SR), L = new Float32Array(n), R = new Float32Array(n), E = new Float32Array(n);
  for (const e of notes(c)) {
    if (e.t - from >= len) break; if (e.t < from || parts && !parts.includes(e.part)) continue; const { key, rate } = sampleOf(e.voice, e.midi), s = sample(key), v = VOICES[e.voice], d = s.data, s0 = Math.round((e.t - from) * SR);
    const hold = v ? (v.hold ? e.len : e.len * v.after) : 9, rel = v ? v.rel : .02, end = Math.min(n - s0, Math.ceil((hold + rel) * SR)), a = (e.pan + 1) * Math.PI / 4, gl = Math.cos(a) * e.vel, gr = Math.sin(a) * e.vel, H = hold * SR, Q = rel * SR, l0 = s.loop && s.loop[0] * SR, l1 = s.loop && s.loop[1] * SR; let p = 0;
    for (let i = 0; i < end; i++) { if (s.loop) { if (p >= l1) p -= l1 - l0; } else if (p >= d.length - 1) break; const k = p | 0, y = d[k], z = d[k + 1] ?? d[Math.round(l0) + k + 1 - d.length] ?? 0; let x = y + (z - y) * (p - k); if (i > H) x *= 1 - (i - H) / Q; L[s0 + i] += x * gl; R[s0 + i] += x * gr; E[s0 + i] += x * e.vel * e.wet; p += rate; }
  }
  const D = Math.round(c.echo[0] * SR), wet = c.echo[1], one = new Float32Array(n), two = new Float32Array(n); let lp = 0; const k = 1 - Math.exp(-2 * Math.PI * ECHO.cut / SR);
  for (let i = 0; i < n; i++) { const x = (i >= D ? E[i - D] + two[i - D] * ECHO.back : 0); lp += (x - lp) * k; one[i] = lp; two[i] = i >= D ? one[i - D] : 0; L[i] += (one[i] * .8 + two[i] * .3) * wet; R[i] += (one[i] * .3 + two[i] * .8) * wet; }
  return { L, R, c };
}
/** Loudness in LUFS (ITU BS.1770, gated), and the highest sample. */
export function lufs(L, R, sr = SR) {
  const shelf = (f0, G, Q) => { const K = Math.tan(Math.PI * f0 / sr), V = 10 ** (G / 20), Vb = V ** .4996667741545416, a0 = 1 + K / Q + K * K; return [(V + Vb * K / Q + K * K) / a0, 2 * (K * K - V) / a0, (V - Vb * K / Q + K * K) / a0, 2 * (K * K - 1) / a0, (1 - K / Q + K * K) / a0]; }, high = (f0, Q) => { const K = Math.tan(Math.PI * f0 / sr), a0 = 1 + K / Q + K * K; return [1, -2, 1, 2 * (K * K - 1) / a0, (1 - K / Q + K * K) / a0]; };
  const run = (x, [b0, b1, b2, a1, a2]) => { const y = new Float32Array(x.length); let p = 0, q = 0, r = 0, s = 0; for (let i = 0; i < x.length; i++) { const v = b0 * x[i] + b1 * p + b2 * q - a1 * r - a2 * s; q = p; p = x[i]; s = r; r = v; y[i] = v; } return y; };
  const c = [L, R].map(x => run(run(x, shelf(1681.974, 3.99984, .7071752)), high(38.13547, .5003270))), w = Math.round(sr * .4), h = Math.round(sr * .1), z = []; for (let i = 0; i + w <= L.length; i += h) { let s = 0; for (const x of c) for (let j = i; j < i + w; j++) s += x[j] * x[j]; z.push(s / w); }
  if (!z.length) { let s = 0; for (const x of c) for (const v of x) s += v * v; z.push(s / Math.max(1, L.length)); } const l = v => -.691 + 10 * Math.log10(v + 1e-15), mean = a => a.reduce((x, y) => x + y, 0) / Math.max(1, a.length); let g = z.filter(v => l(v) > -70); const rel = l(mean(g)) - 10; g = g.filter(v => l(v) > rel); let pk = 0; for (const x of [L, R]) for (const v of x) pk = Math.max(pk, Math.abs(v));
  return { lufs: l(mean(g)), peak: 20 * Math.log10(pk + 1e-9), blocks: z.map(l) };
}
