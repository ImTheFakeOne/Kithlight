// The same small generator as the C# rules: xorshift64* started by splitmix64. Same seed, same numbers.
// 64-bit numbers are kept as two 32-bit halves, which is some twenty times faster than BigInt. BigInt is only used to hand whole ones in and out.

let H = 0, L = 0; // the high and low half of the last result

/** (ah:al) * (bh:bl), the lowest 64 bits, into H and L. */
function mul(ah, al, bh, bl) {
  const a0 = al & 0xffff, a1 = al >>> 16, b0 = bl & 0xffff, b1 = bl >>> 16;
  const p00 = a0 * b0, p01 = a0 * b1, p10 = a1 * b0, mid = (p00 >>> 16) + (p01 & 0xffff) + (p10 & 0xffff);
  L = ((mid << 16) | (p00 & 0xffff)) >>> 0;
  H = (a1 * b1 + (p01 >>> 16) + (p10 >>> 16) + (mid >>> 16) + Math.imul(ah, bl) + Math.imul(al, bh)) >>> 0;
}
/** splitmix64 of (h:l), into H and L. */
function mix(h, l) {
  let x = l + 0x7F4A7C15; l = x >>> 0; h = (h + 0x9E3779B9 + (x > 0xffffffff ? 1 : 0)) >>> 0;
  mul((h ^ (h >>> 30)) >>> 0, (l ^ ((l >>> 30) | (h << 2))) >>> 0, 0xBF58476D, 0x1CE4E5B9); h = H; l = L;
  mul((h ^ (h >>> 27)) >>> 0, (l ^ ((l >>> 27) | (h << 5))) >>> 0, 0x94D049BB, 0x133111EB); h = H; l = L;
  H = (h ^ (h >>> 31)) >>> 0; L = (l ^ ((l >>> 31) | (h << 1))) >>> 0;
}
/** Takes a whole number apart the way C# turns a long into a ulong. */
function split(x) {
  if (typeof x === 'bigint') { x = BigInt.asUintN(64, x); H = Number(x >> 32n); L = Number(x & 0xffffffffn); return; }
  L = x >>> 0; H = Math.floor(x / 4294967296) >>> 0;
}
function hashed(v) {
  let h = 0, l = 0x51ED270B;
  for (const x of v) { split(x); mix((H ^ h) >>> 0, (L ^ l) >>> 0); h = H; l = L; }
  H = h; L = l;
}
/** Mixes whole numbers into one of 64 bits, signed, as C#'s Rng.Hash. @param {...(number|bigint)} v @returns {bigint} */
export function hash(...v) { hashed(v); return BigInt.asIntN(64, (BigInt(H) << 32n) | BigInt(L)); }
/** The same, cut to 32 bits as C#'s (int)Rng.Hash. Use this one for seeds. @param {...(number|bigint)} v @returns {number} */
export function hash32(...v) { hashed(v); return L | 0; }
/** A seed nobody can guess, for a battle or a meeting. @returns {number} 0 to 2147483647 */
export const newSeed = () => Math.floor(Math.random() * 2147483648);

/** Whole-number and 0..1 draws from a seed. */
export class Rng {
  #h; #l;
  /** @param {number|bigint} seed */
  constructor(seed) { split(seed); mix(H, L); this.#h = H; this.#l = L; if (!(H | L)) { this.#h = 0x9E3779B9; this.#l = 0x7F4A7C15; } }
  #step() {
    let h = this.#h, l = this.#l;
    h ^= (h << 13) | (l >>> 19); l ^= l << 13;
    l ^= (l >>> 7) | (h << 25); h ^= h >>> 7;
    h ^= (h << 17) | (l >>> 15); l ^= l << 17;
    this.#h = h >>> 0; this.#l = l >>> 0; mul(this.#h, this.#l, 0x2545F491, 0x4F6CDD1D);
  }
  /** The next 64 bits. @returns {bigint} */
  next() { this.#step(); return (BigInt(H) << 32n) | BigInt(L); }
  /** 0 to max-1. Draws nothing when there is no choice. @param {number} max */
  int(max) { if (max <= 1) return 0; this.#step(); return (H >>> 1) % max; }
  /** Both ends included. @param {number} min @param {number} max */
  range(min, max) { return min + this.int(max - min + 1); }
  /** 0 up to, but never, 1. */
  float() { this.#step(); return (H >>> 8) / 16777216; }
  /** True p times in a hundred. @param {number} p */
  percent(p) { return this.int(100) < p; }
}
