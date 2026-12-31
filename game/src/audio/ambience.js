// The air of a place. Each has a bed, a stretch that repeats without a seam, and some have callers, who turn up now and then and never on a schedule.
import { Sheet, TAU, chance, hz, db, tail, loudest, peak } from "./dsp.js";
// Noise through a filter, run round twice and only the second kept: the end leads straight into the beginning. `f` and `v` are functions of the place in the loop, 0 to 1
function round(o, sr, seed, { f, q = 1, v = () => 1, type = "bp" }) {
  const n = o.length, r = chance(seed), x = new Float32Array(n); for (let i = 0; i < n; i++) x[i] = r() * 2 - 1; let z1 = 0, z2 = 0, a1 = 0, a2 = 0, a3 = 0, g, l = 0, l1 = 0; const k = 1 / q;
  for (let i = n - 8192; i < n * 2; i++) { const j = i % n; if (!(j & 31)) { g = Math.tan(Math.PI * Math.min(f(j / n), sr * .45) / sr); a1 = 1 / (1 + g * (g + k)); a2 = g * a1; a3 = g * a2; l = v(j / n); l1 = (v((j + 32) / n % 1) - l) / 32; } const v3 = x[j] - z2, b = a1 * z1 + a2 * v3, c = z2 + a2 * z1 + a3 * v3; z1 = 2 * b - z1; z2 = 2 * c - z2; if (i >= n) o[j] += (type === "bp" ? b * k : c) * (l + l1 * (j & 31)); }
}
// Small sounds dropped anywhere in the loop; one that runs over the end carries on at the start
function drops(o, sr, seed, count, len, make) { const s = new Sheet(len, sr, seed), r = s.r; for (let i = 0; i < count; i++) { s.o.fill(0); make(s, r, i); tail(s.o, 60); const at = Math.floor(r() * o.length); for (let j = 0; j < s.o.length; j++) o[(at + j) % o.length] += s.o[j]; } }
const wave = (n, ph = 0) => x => .5 + .5 * Math.sin(TAU * (x * n + ph)), gust = x => (wave(2, .1)(x) * .5 + wave(3, .6)(x) * .3 + wave(7, .2)(x) * .2);

const BEDS = {
  day: { len: 9, level: -52, make: (o, sr) => { round(o, sr, 3, { f: x => 900 + 500 * gust(x), q: .6, v: x => .5 + .5 * gust(x) }); } },
  evening: { len: 12, level: -42, make: (o, sr) => {
    // Three crickets, each with its own pitch and its own idea of the time
    const n = o.length; for (const [f, chirps, pulses, v, ph] of [[4180, 18, 3, .5, 0], [4460, 13, 4, .3, .37], [3890, 22, 2, .2, .61]]) for (let c = 0; c < chirps; c++) { const t0 = (c + ph + .12 * Math.sin(c * 2.4)) / chirps * n, gap = sr * .026, w = sr * .017; if (c % 7 === 5) continue; for (let p = 0; p < pulses; p++) for (let i = 0; i < w; i++) { const e = Math.sin(Math.PI * i / w); o[Math.floor(t0 + p * gap + i) % n] += Math.sin(TAU * f * i / sr) * e * e * v * (.7 + .3 * p / pulses); } }
    round(o, sr, 4, { f: x => 500 + 200 * gust(x), q: .6, v: () => .09 }); } },
  stream: { len: 10, level: -40, make: (o, sr) => { round(o, sr, 5, { f: x => 700 + 160 * wave(5)(x), q: .7, v: x => .5 + .16 * wave(3, .3)(x) }); round(o, sr, 6, { f: x => 2300 + 500 * wave(7, .2)(x), q: .8, v: x => .2 + .1 * wave(11, .5)(x) }); drops(o, sr, 7, 190, .09, (s, r) => { const f = 330 + r() ** 2 * 1300; s.bubble(0, f, .1 + r() * .22, .03 + r() * .045); }); } },
  wind: { len: 16, level: -41, make: (o, sr) => { round(o, sr, 8, { f: x => 260 + 520 * gust(x), q: .8, v: x => .35 + .9 * gust(x) ** 1.5, type: "lp" }); round(o, sr, 9, { f: x => 620 + 700 * gust((x + .03) % 1), q: 6, v: x => .5 * gust(x) ** 2 }); round(o, sr, 10, { f: x => 2600 + 900 * gust(x), q: .7, v: x => .16 * gust(x) ** 2 }); } },
  hearth: { len: 11, level: -42, make: (o, sr) => { round(o, sr, 11, { f: x => 170 + 60 * wave(9)(x), q: .7, v: x => 1.1 + .5 * wave(13, .2)(x) * wave(4)(x), type: "lp" }); round(o, sr, 12, { f: () => 900, q: .6, v: x => .1 + .08 * wave(5, .4)(x) }); drops(o, sr, 13, 150, .03, (s, r) => { const v = r() ** 3; s.noise({ len: .004 + r() * .012, f0: 1100 + r() * 3800, q: 1.6, a: .0008, d: .004, v: .25 + v * 1.7 }); }); drops(o, sr, 14, 7, .16, (s, r) => { s.noise({ len: .02, f0: 1700, f1: 700, q: .8, a: .001, d: .008, v: 1.6 }).struck(.002, 330 + r() * 200, .35, .09, [1, 2.4]); }); } },
};
// Birds of the Brae, none of them in any book: [seconds, notes in kHz from, to, seconds, gap]
const chirps = (s, list, wob = 0) => { let t = .01; for (const [f0, f1, len, gap, v = .5] of list) { s.tone({ t, f0: f0 * 1000, f1: f1 * 1000, len, a: .006, rel: .012, v, w: "sine", vib: wob ? [wob, .5] : undefined }).tone({ t, f0: f0 * 2000, f1: f1 * 2000, len, a: .01, rel: .01, v: v * .08, w: "sine" }); t += len + gap; } s.air(.2, .11, .19); };
const BIRDS = [
  s => chirps(s, [[3.1, 3.4, .05, .06], [3.1, 3.4, .05, .06], [3.9, 3.3, .2, .05]]), s => chirps(s, [[4.4, 3.5, .06, .05], [4.6, 3.7, .06, .05], [4.4, 3.5, .06, .05], [4.6, 3.7, .06, .05]]),
  s => chirps(s, [[2.5, 2.9, .12, .07], [2.9, 2.4, .16, .1], [2.5, 2.7, .1, .04]]), s => chirps(s, [[3.6, 4.6, .035, .035], [3.7, 4.7, .035, .035], [3.8, 4.8, .035, .035], [3.9, 4.9, .035, .035], [4.9, 3.6, .14, .02]]),
  s => chirps(s, [[2.2, 2.25, .16, .12], [2.6, 2.55, .22, .02]], 28), s => chirps(s, [[5.0, 4.2, .045, .16, .4], [5.0, 4.2, .045, .02, .4]]),
];
const CALLERS = {
  // In pairs, now one side, now the other
  day: { count: BIRDS.length, len: 1.1, level: -37, gap: [1.1, 5.5], make: (s, k) => BIRDS[k](s) },
  // Something in the great tree asks, two short and one long. Nobody remarks on it
  evening: { count: 1, len: 2.4, level: -43, gap: [16, 34], make: s => { for (const [t, l] of [[.02, .16], [.36, .16], [.7, .62]]) s.tone({ t, f0: 372, f1: 350, len: l, a: .05, rel: .12, v: .5, w: "sine", vib: [5, .12] }).noise({ t, len: l, f0: 380, q: 5, a: .05, rel: .1, v: .25 }); s.air(.35, .17, .29); } },
};
export const PLACES = Object.keys(BEDS);
/** Levels a sound: by how loud it is over all (a bed) or at its loudest (a caller). */
function set(o, level, sr, whole) { let g; if (whole) { let s = 0; for (const v of o) s += v * v; g = db(level) / Math.sqrt(s / o.length); } else g = db(level - loudest(o, sr)); const p = peak(o); g = Math.min(g, .5 / p); for (let i = 0; i < o.length; i++) o[i] *= g; return o; }
export function bed(name, sr) { const b = BEDS[name], o = new Float32Array(Math.round(b.len * sr)); b.make(o, sr); return set(o, b.level + 6, sr, true); }
export function caller(name, k, sr) { const c = CALLERS[name], s = new Sheet(c.len, sr, 77 + k); c.make(s, k); return set(tail(s.o, 400), c.level + 6, sr); }
export const callersOf = name => CALLERS[name];
