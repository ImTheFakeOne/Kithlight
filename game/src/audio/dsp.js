// The small set of tools every Kithlight sound is made with. Plain arithmetic on sample arrays: the same in a browser and in node.
export const TAU = Math.PI * 2, hz = m => 440 * 2 ** ((m - 69) / 12), db = d => 10 ** (d / 20);
/** The same row of chances every time for the same seed. */
export function chance(seed) { let a = (seed | 0) ^ 0x6b697468; return () => { a = (a + 0x6d2b79f5) | 0; let t = Math.imul(a ^ (a >>> 15), 1 | a); t = (t + Math.imul(t ^ (t >>> 7), 61 | t)) ^ t; return ((t ^ (t >>> 14)) >>> 0) / 4294967296; }; }
export function hash(s) { let h = 2166136261; for (let i = 0; i < s.length; i++) h = Math.imul(h ^ s.charCodeAt(i), 16777619); h ^= h >>> 13; h = Math.imul(h, 0x5bd1e995); return (h ^ (h >>> 15)) >>> 0; }
/** Fades the last samples to nothing, so no sound ever ends on a step. */
export function tail(o, n) { n = Math.min(n, o.length); for (let i = 0; i < n; i++) o[o.length - 1 - i] *= i / n; return o; }
export function peak(o) { let p = 0; for (let i = 0; i < o.length; i++) { const a = Math.abs(o[i]); if (a > p) p = a; } return p; }

/** How loud a sound is at its loudest tenth of a second, in dB, weighted roughly as ears are: lows count less, highs a little more. */
export function loudest(o, sr, win = .1) {
  const n = Math.max(1, Math.round(sr * win)), hop = n >> 1, k = Math.exp(-TAU * 90 / sr), k2 = Math.exp(-TAU * 1500 / sr); let lo = 0, mid = 0, best = 0, sum = 0, half = 0;
  for (let i = 0, c = 0; i < o.length + hop; i++) { const x = i < o.length ? o[i] : 0; lo = x + (lo - x) * k; const h = x - lo; mid = h + (mid - h) * k2; const y = h + (h - mid) * .55; sum += y * y; if (++c === hop) { if (sum + half > best) best = sum + half; half = sum; sum = 0; c = 0; } }
  return 10 * Math.log10(best / n + 1e-12);
}

const WAVES = {
  sine: [1], soft: [1, .28, .1], reed: [1, .34, .52, .16, .24, .07, .1], tri: [1, 0, -.111, 0, .04, 0, -.02], saw: [1, .5, .333, .25, .2, .166, .143, .125, .11, .1], pulse: [1, .7, .33, 0, -.2, -.23, -.14, 0, .11, .14], brass: [1, .62, .4, .25, .16, .1, .07, .05], hollow: [1, 0, .5, 0, .28, 0, .14], glass: [1, 0, 0, .3, 0, 0, .12],
};
const tables = new Map();
/** One turn of a wave, kept as a table. Partials above what this pitch can hold are left out, so nothing folds back as a whine. */
export function wave(name, f = 100, sr = 32000) {
  const w = WAVES[name], top = Math.max(1, Math.min(w.length, Math.floor(sr * .45 / f))), key = name + top; let t = tables.get(key); if (t) return t;
  t = new Float32Array(1025); let m = 0; for (let i = 0; i <= 1024; i++) { let v = 0; for (let k = 0; k < top; k++) v += w[k] * Math.sin(TAU * (k + 1) * i / 1024); t[i] = v; m = Math.max(m, Math.abs(v)); } for (let i = 0; i <= 1024; i++) t[i] /= m; tables.set(key, t); return t;
}
export const at = (t, ph) => { const x = (ph - Math.floor(ph)) * 1024, i = x | 0; return t[i] + (t[i + 1] - t[i]) * (x - i); };

/** A sheet to paint one sound on. Times in seconds, pitches in Hz, everything is added to what is there. */
export class Sheet {
  constructor(seconds, sr, seed = 1) { this.sr = sr; this.o = new Float32Array(Math.ceil(seconds * sr)); this.r = chance(seed); }
  /** A pitched sound gliding f0 to f1. `a` attack, `d` how fast it dies away (0 holds it for `len`), `rel` its end, `vib` [rate, depth in semitones], `am` [rate, depth]. */
  tone({ t = 0, f0, f1 = f0, len = .2, a = .005, d = 0, rel = .03, v = .5, w = "soft", vib, am, curve = 1 }) {
    const { sr, o } = this, s = Math.round(t * sr), n = Math.round((len + rel) * sr), tab = wave(w, Math.max(f0, f1), sr), L = Math.log(f1 / f0); let ph = 0, f = f0;
    for (let i = 0; i < n && s + i < o.length; i++) {
      const x = i / sr; if (!(i & 15)) { f = f0 * Math.exp(L * Math.min(1, x / len) ** curve); if (vib) f *= 2 ** (Math.sin(TAU * vib[0] * x) * vib[1] / 12); }
      ph += f / sr; let e = Math.min(1, x / a); if (d) e *= Math.exp(-x / d); if (x > len) e *= 1 - (x - len) / rel; if (am) e *= 1 - am[1] * (.5 + .5 * Math.sin(TAU * am[0] * x)); o[s + i] += at(tab, ph) * v * e;
    } return this;
  }
  /** Coloured breath: noise through a filter gliding f0 to f1 (`via` in the middle if given). type "bp" (band), "lp", "hp". */
  noise({ t = 0, len = .2, f0 = 1000, f1 = f0, via, q = 1, type = "bp", a = .004, d = 0, rel = .03, v = .5, curve = 1 }) {
    const { sr, o, r } = this, s = Math.round(t * sr), n = Math.round((len + rel) * sr); let z1 = 0, z2 = 0, g = 0, k = 1 / q, a1 = 0, a2 = 0, a3 = 0;
    for (let i = 0; i < n && s + i < o.length; i++) {
      const x = i / sr; if (!(i & 15)) { const p = Math.min(1, x / len) ** curve, f = via ? (p < .5 ? f0 * (via / f0) ** (p * 2) : via * (f1 / via) ** (p * 2 - 1)) : f0 * (f1 / f0) ** p; g = Math.tan(Math.PI * Math.min(f, sr * .46) / sr); a1 = 1 / (1 + g * (g + k)); a2 = g * a1; a3 = g * a2; }
      const v0 = r() * 2 - 1, v3 = v0 - z2, v1 = a1 * z1 + a2 * v3, v2 = z2 + a2 * z1 + a3 * v3; z1 = 2 * v1 - z1; z2 = 2 * v2 - z2; let e = Math.min(1, x / a); if (d) e *= Math.exp(-x / d); if (x > len) e *= 1 - (x - len) / rel;
      o[s + i] += (type === "bp" ? v1 * k : type === "lp" ? v2 : v0 - k * v1 - v2) * v * e;
    } return this;
  }
  /** A small glassy bell. */
  bell(t, m, v = .4, len = .8) { const f = hz(m); for (const [r, a, d] of [[1, 1, 1], [2.003, .42, .6], [3.01, .2, .4], [5.4, .1, .16]]) if (f * r < this.sr * .45) this.tone({ t, f0: f * r, len: len * d, a: .002, d: len * d * .33, v: v * a, w: "sine", rel: .02 }); return this; }
  /** Something struck: stone, wood, iron. `r` its odd partials. */
  struck(t, f, v, len, r) { r.forEach((x, i) => { if (f * x < this.sr * .45) this.tone({ t, f0: f * x, len: len / (1 + i * .5), a: .0015, d: len / (3 + i), v: v / (1 + i * .6), w: "sine", rel: .015 }); }); return this; }
  thump(t, v, f = 110, len = .16) { return this.tone({ t, f0: f, f1: f * .42, len, a: .002, d: len * .5, v, w: "sine", curve: .5 }); }
  /** Many tiny sounds scattered between t and t + len. */
  scatter(t, len, n, make) { for (let i = 0; i < n; i++) make(t + len * this.r(), i, this.r); return this; }
  bubble(t, f, v, len = .06) { return this.tone({ t, f0: f, f1: f * 2.1, len, a: .006, d: len * .6, v, w: "sine", curve: 1.6 }); }
  /** A little air around the sound: two soft copies, later and lower. */
  air(v = .22, a = .083, b = .131) { const { o, sr } = this, c = o.slice(), A = Math.round(a * sr), B = Math.round(b * sr); let lp = 0; for (let i = A; i < o.length; i++) { const x = c[i - A] + (i >= B ? c[i - B] * .7 : 0); lp += (x - lp) * .35; o[i] += lp * v; } return this; }
}
