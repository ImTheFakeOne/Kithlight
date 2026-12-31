// The band. Each voice makes one short sample for a pitch, the way a 16-bit console kept its instruments; a held voice has a stretch that repeats without a seam.
import { TAU, hz, chance, tail, peak, wave, at } from "./dsp.js";

// Partials that ring and die: [ratio, level, seconds to fall to a third]
function ring(sr, f, parts, len, attack = .003) {
  const n = Math.ceil(len * sr), o = new Float32Array(n);
  for (const [r, a, d] of parts) {
    const w = TAU * f * r / sr; if (f * r > sr * .45) continue; const k = 2 * Math.cos(w), g = Math.exp(-1 / (d * sr)); let y1 = Math.sin(-w), y2 = Math.sin(-2 * w), e = a;
    for (let i = 0; i < n; i++) { const y = k * y1 - y2; y2 = y1; y1 = y; o[i] += y * e; e *= g; }
  }
  const A = Math.max(1, Math.round(attack * sr)); for (let i = 0; i < A; i++) o[i] *= i / A; return tail(o, Math.round(sr * .06));
}
// A held sound: `lead` seconds of beginning, then a stretch that repeats exactly. The layers are [table, how many whole beats out of tune per repeat, level]
function held(sr, f, { layers, lead = .16, attack = .04, loop = .6, vib = 0, turns = 3, breath = 0, bloom = 0 }) {
  const cycles = Math.round(f * loop), L = Math.round(cycles / f * sr), A = Math.round(lead * sr), o = new Float32Array(A + L), step = cycles / L, r = chance(Math.round(f * 7)), depth = vib * f / (turns / loop) / TAU * .0578;
  for (const [name, off, v] of layers) { const t = wave(name, f, sr), s = step + off / L; for (let i = 0; i < o.length; i++) o[i] += at(t, i * s + (vib ? Math.sin(TAU * turns * (i - A) / L) * depth * Math.min(1, i / A) : 0)) * v; }
  const N = Math.round(attack * sr); for (let i = 0; i < N; i++) { const x = i / N; o[i] *= x * x * (3 - 2 * x); } let lp = 0; if (breath) for (let i = 0; i < A; i++) { lp += (r() * 2 - 1 - lp) * .5; o[i] += lp * breath * Math.sin(Math.PI * i / A); }
  if (bloom) { let y = 0; for (let i = 0; i < A; i++) { const c = .12 + .88 * Math.min(1, i / A) ** bloom; y += (o[i] - y) * c; o[i] = y + (o[i] - y) * Math.min(1, i / A); } }
  return { data: o, loop: [A / sr, (A + L) / sr] };
}
const harmonics = (n, slope, where, d, fall) => Array.from({ length: n }, (_, i) => [i + 1, Math.abs(Math.sin((i + 1) * Math.PI * where)) / (i + 1) ** slope, d / (1 + i * fall)]);
function hiss(sr, len, low, high, d, seed) { const n = Math.ceil(len * sr), o = new Float32Array(n), r = chance(seed); let a = 0, b = 0; for (let i = 0; i < n; i++) { const x = r() * 2 - 1; a += (x - a) * high; b += (a - b) * low; o[i] = (a - b) * Math.min(1, i / 40) * Math.exp(-i / sr / d); } return tail(o, 200); }
const add = (a, b, v = 1) => { for (let i = 0; i < a.length && i < b.length; i++) a[i] += b[i] * v; return a; };
function drop(sr, f0, f1, len, d) { const n = Math.ceil(len * sr), o = new Float32Array(n); let ph = 0; for (let i = 0; i < n; i++) { const x = i / sr; ph += (f1 + (f0 - f1) * Math.exp(-x / .03)) / sr; o[i] = Math.sin(TAU * ph) * Math.min(1, i / 50) * Math.exp(-x / d); } return tail(o, 300); }

/** Voices with a pitch. `hold` ones last as long as the note; the others ring, and are let go `after` times the note's length. */
export const VOICES = {
  // A soft gut string, the walking voice of Kithlight
  pluck: { rel: .22, after: 1.6, make: (sr, f) => { const d = .75 * (220 / f) ** .35, o = ring(sr, f, harmonics(9, 1.15, .22, d, .55), Math.min(1.5, d * 2.6)); return { data: add(o, hiss(sr, .02, .2, .6, .005, 5), .14) }; } },
  // The same, rounder and further back, for the patterns underneath
  harp: { rel: .3, after: 2, make: (sr, f) => { const d = .85 * (220 / f) ** .35; return { data: ring(sr, f, harmonics(5, 1.7, .3, d, .6), Math.min(1.5, d * 2.4), .005) }; } },
  bell: { rel: .7, after: 3, make: (sr, f) => { const d = 1.0 * (880 / f) ** .3; return { data: ring(sr, f, [[1, 1, d], [2.002, .3, d * .55], [3.006, .16, d * .35], [4.98, .09, d * .12], [7.1, .04, d * .05]], Math.min(2.4, d * 2.6), .002) }; } },
  bass: { rel: .09, after: 1, make: (sr, f) => ({ data: ring(sr, f, [[1, 1, .9], [2, .62, .55], [3, .3, .32], [4, .14, .2], [5, .07, .12]], 1.5, .006) }) },
  reed: { hold: true, rel: .12, make: (sr, f) => held(sr, f, { layers: [["reed", 0, 1]], attack: .035, lead: .22, loop: .6, vib: .13, breath: .1, bloom: .7 }) },
  horn: { hold: true, rel: .09, make: (sr, f) => held(sr, f, { layers: [["saw", 0, .62], ["pulse", 1, .4]], attack: .012, lead: .16, loop: .7, vib: .07, bloom: .5 }) },
  pad: { hold: true, rel: .55, make: (sr, f) => held(sr, f, { layers: [["soft", 0, .8], ["tri", 1, .3], ["tri", -1, .3]], attack: .28, lead: .3, loop: 1 }) },
  // The far lamp: a bell heard through a wood
  far: { rel: 1.2, after: 3, make: (sr, f) => ({ data: ring(sr, f, [[1, 1, 1.4], [2.002, .1, .5], [.5, .12, 1.2]], 3, .03) }) },
};
/** Percussion has no pitch: the light things a small town would have to hand. */
export const DRUMS = {
  kick: (sr) => drop(sr, 150, 52, .26, .08), thud: sr => drop(sr, 120, 44, .4, .13), tom: sr => drop(sr, 230, 118, .3, .1), low: sr => drop(sr, 170, 80, .4, .13),
  brush: sr => add(hiss(sr, .2, .1, .5, .05, 11), drop(sr, 260, 180, .2, .03), .5), snap: sr => add(hiss(sr, .22, .12, .75, .055, 12), drop(sr, 330, 190, .22, .045), .8),
  tick: sr => hiss(sr, .06, .6, .95, .012, 13), shake: sr => { const o = hiss(sr, .12, .5, .9, .03, 14); for (let i = 0; i < 500; i++) o[i] *= i / 500; return o; }, open: sr => hiss(sr, .3, .55, .95, .08, 15),
  block: sr => ring(sr, 820, [[1, 1, .03], [1.52, .5, .02], [2.7, .2, .01]], .16, .001), clap: sr => { const o = hiss(sr, .2, .2, .6, .045, 16); for (const s of [.011, .021]) { const k = Math.round(s * sr); for (let i = o.length - 1; i >= k; i--) o[i] += o[i - k] * .5; } return o; },
  crash: sr => add(hiss(sr, 1.3, .45, .9, .33, 17), ring(sr, 3110, [[1, .1, .3], [1.34, .1, .25], [1.71, .08, .2]], 1.3), .5),
};
const even = m => Math.round(m / 2) * 2;
/** Which sample a note uses: every second semitone is made, the ones between play it a touch faster. */
export const sampleOf = (voice, midi) => DRUMS[voice] ? { key: voice, rate: 1 } : { key: voice + ":" + even(midi), rate: 2 ** ((midi - even(midi)) / 12) };
/** Makes the sample for a key, at an even level. */
export function makeSample(key, sr) {
  const [v, m] = key.split(":"); if (DRUMS[v]) { const data = DRUMS[v](sr), p = peak(data); for (let i = 0; i < data.length; i++) data[i] /= p; return { data }; }
  const f = hz(+m), s = VOICES[v].make(sr, f); let sum = 0; const from = VOICES[v].hold ? Math.round(s.loop[0] * sr) : 0, n = Math.min(s.data.length - from, Math.round(sr * .25)); for (let i = from; i < from + n; i++) sum += s.data[i] ** 2; const g = .2 / Math.sqrt(sum / n) * Math.min(1.5, Math.max(.6, (330 / f) ** .22)); for (let i = 0; i < s.data.length; i++) s.data[i] *= g; return s;
}
