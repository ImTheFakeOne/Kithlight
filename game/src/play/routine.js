// Things that take time, written in the order they happen. A routine is a generator:
//   yield 1.5        wait that many seconds
//   yield () => x    wait until x is true, and get it back
//   yield            wait one step
//   yield* other()   do that first
export class Routine {
  constructor(gen, done) { this.gen = gen; this.done = done; this.wait = 0; this.until = null; this.over = false; this.send = undefined; }
  step(dt) {
    if (this.over) return true;
    if (this.wait > 0) { this.wait -= dt; if (this.wait > 1e-9) return false; }
    for (let guard = 0; guard < 500; guard++) {
      if (this.until) { const r = this.until(); if (!r) return false; this.until = null; this.send = r; }
      const r = this.gen.next(this.send); this.send = undefined;
      if (r.done) { this.over = true; this.done?.(r.value); return true; }
      if (typeof r.value === "number") { this.wait += r.value; if (this.wait > 1e-9) return false; }
      else if (typeof r.value === "function") this.until = r.value; else return false;
    }
    return false;
  }
}
/** Several at once, until all are done. */
export function* together(...gens) { const l = gens.filter(Boolean).map(g => new Routine(g)); for (;;) { let left = 0; for (const r of l) if (!r.over && !r.step(1 / 60)) left++; if (!left) return; yield; } }
/** Calls f with 0 up to 1 over so many seconds. */
export function* over(seconds, f, ease = x => x) { let t = 0; while (t < seconds) { f(ease(t / seconds)); yield; t += 1 / 60; } f(ease(1)); }
export const smooth = x => x * x * (3 - 2 * x), out = x => 1 - (1 - x) ** 3;
