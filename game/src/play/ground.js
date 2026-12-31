// What you can stand on, how high it is, and sliding along what you can't walk through.
import { footprint, NOT_WALKABLE } from "../world/kinds.js"; import { walkable } from "../world/walk.js";
const ROUND = { "tree-great": 1.55, "tree-oak": .34, "tree-birch": .28, "tree-pine": .34, "tree-apple": .32, "lamp-post": .22, "lamp-dead": .26, sign: .28, gatepost: .3, "string-post": .22, stump: .42, barrel: .4, well: .95, boulder: .92, beehive: .4, rock: .42, planter: .42, chair: .36, firepit: .45, haystack: .95 }, STEP = .55;
const clamp = (v, a, b) => v < a ? a : v > b ? b : v;
export class Ground {
  constructor(map, flags) { this.map = map; this.set(flags); }
  /** Again, when a gate has opened. */
  set(flags) {
    const m = this.map; this.walk = walkable(m, flags); this.shapes = new Map(); this.open = new Uint8Array(m.w * m.h); const { deck } = this.walk;
    for (let z = 0; z < m.h; z++) for (let x = 0; x < m.w; x++) { const i = z * m.w + x; this.open[i] = deck.has(i) || !NOT_WALKABLE.has(m.legend[m.ground[z][x]]) ? 1 : 0; }
    const add = p => { const b = footprint(p); if (!b.solid) return; const r = p.r ?? ROUND[p.kind], s = r ? { cx: p.x, cz: p.z, r, p } : { ...b, p }; for (let z = Math.floor(b.z0 - .5); z < b.z1 + .5; z++) for (let x = Math.floor(b.x0 - .5); x < b.x1 + .5; x++) { const k = z * m.w + x; if (!this.shapes.has(k)) this.shapes.set(k, []); this.shapes.get(k).push(s); } };
    for (const p of m.props) if (!p.wood || this.near(p)) add(p); for (const g of m.gates ?? []) if (!flags.has(g.opens)) add({ ...g, solid: true });
  }
  near(p) { for (let z = -1; z <= 1; z++) for (let x = -1; x <= 1; x++) if (this.openAt(Math.floor(p.x) + x, Math.floor(p.z) + z)) return true; return false; }
  openAt(x, z) { return x >= 0 && z >= 0 && x < this.map.w && z < this.map.h && this.open[z * this.map.w + x] === 1; }
  kind(x, z) { x = Math.floor(x); z = Math.floor(z); if (x < 0 || z < 0 || x >= this.map.w || z >= this.map.h) return "grass"; return this.walk.deck.has(z * this.map.w + x) ? "deck" : this.map.legend[this.map.ground[z][x]]; }
  y(x, z) { const m = this.map; return this.walk.y(clamp(x, .001, m.w - .001), clamp(z, .001, m.h - .001)); }
  /** Whether a cell is free of everything, for choosing where somebody may stand. */
  free(x, z) { return this.walk.free(Math.floor(x), Math.floor(z)); }
  /** A round body at b, put outside of whatever it overlaps. Says whether anything was in the way. */
  push(b, others) {
    let hit = false; const r = b.r;
    for (let n = 0; n < 4; n++) {
      let deep = 1e-4, mx = 0, mz = 0;
      const box = (x0, z0, x1, z1) => { const nx = clamp(b.x, x0, x1), nz = clamp(b.z, z0, z1), dx = b.x - nx, dz = b.z - nz, d = Math.hypot(dx, dz); if (d >= r) return; if (d > 1e-6) { if (r - d > deep) { deep = r - d; mx = dx / d; mz = dz / d; } return; } const l = b.x - x0, R = x1 - b.x, t = b.z - z0, o = z1 - b.z, w = Math.min(l, R, t, o); if (r + w > deep) { deep = r + w; mx = w === l ? -1 : w === R ? 1 : 0; mz = mx ? 0 : w === t ? -1 : 1; } };
      const round = (cx, cz, cr) => { const dx = b.x - cx, dz = b.z - cz, d = Math.hypot(dx, dz) || 1e-6; if (r + cr - d > deep) { deep = r + cr - d; mx = dx / d; mz = dz / d; } };
      const cx = Math.floor(b.x), cz = Math.floor(b.z), seen = new Set();
      for (let z = cz - 1; z <= cz + 1; z++) for (let x = cx - 1; x <= cx + 1; x++) {
        const own = x === cx && z === cz; let shut = !this.openAt(x, z);
        if (!shut && !own) { const nx = clamp(b.x, x + .001, x + .999), nz = clamp(b.z, z + .001, z + .999); if ((nx - b.x) ** 2 + (nz - b.z) ** 2 < r * r && Math.abs(this.walk.y(nx, nz) - b.y) > STEP) shut = true; }
        if (shut) box(x, z, x + 1, z + 1);
        for (const s of this.shapes.get(z * this.map.w + x) ?? []) { if (seen.has(s)) continue; seen.add(s); if (s.r) round(s.cx, s.cz, s.r); else box(s.x0, s.z0, s.x1, s.z1); }
      }
      if (others) for (const o of others) if (o !== b && o.solid !== false && Math.abs(o.y - b.y) < 1) round(o.x, o.z, o.r ?? .3);
      if (deep <= 1e-4) break; hit = true; b.x += mx * deep; b.z += mz * deep;
    }
    return hit;
  }
  /** Moves a body by dx, dz, sliding along what is in the way. Gives the distance it really went. */
  move(b, dx, dz, others) {
    const x0 = b.x, z0 = b.z, want = Math.hypot(dx, dz); if (want < 1e-9) return 0; const n = Math.ceil(want / .12); let hit = false;
    for (let i = 0; i < n; i++) { b.x += dx / n; b.z += dz / n; hit = this.push(b, others) || hit; b.y = this.y(b.x, b.z); }
    let went = Math.hypot(b.x - x0, b.z - z0); b.hit = hit;
    // Walking straight at a corner: slip round it instead of stopping.
    if (hit && went < want * .35 && (Math.abs(dx) < want * .3 || Math.abs(dz) < want * .3)) {
      const side = Math.abs(dx) < Math.abs(dz) ? [1, 0] : [0, 1], ux = dx / want, uz = dz / want;
      for (const s of [1, -1]) if ([.2, .35, .5, .65].some(w => this.clear(b, b.x + side[0] * s * w + ux * .3, b.z + side[1] * s * w + uz * .3, others))) { b.x += side[0] * s * want * .75; b.z += side[1] * s * want * .75; this.push(b, others); b.y = this.y(b.x, b.z); went = Math.hypot(b.x - x0, b.z - z0); break; }
    }
    return went;
  }
  clear(b, x, z, others) { if (!this.openAt(Math.floor(x), Math.floor(z)) || Math.abs(this.y(x, z) - b.y) > STEP) return false; const t = { x, z, r: b.r, y: this.y(x, z) }; this.push(t, others?.filter(o => o !== b)); return Math.hypot(t.x - x, t.z - z) < .02; }
  /** Where you would land if you hopped off the edge in front of you, or null. */
  landing(b, dx, dz) {
    for (const d of [1, 1.35, 1.7]) { const x = b.x + dx * d, z = b.z + dz * d, X = Math.floor(x), Z = Math.floor(z); if (!this.openAt(X, Z) || !this.walk.free(X, Z)) continue; const y = this.y(x, z), fall = b.y - y; if (fall < .9 || fall > 2.2) continue; const t = { x, z, y, r: b.r }; this.push(t); if (Math.hypot(t.x - x, t.z - z) > .35 || !this.reach(t.x, t.z)) continue; return { x: t.x, z: t.z, y: this.y(t.x, t.z) }; }
    return null;
  }
  /** Only ground that belongs to where you can walk, so that nobody hops into a place they can't leave. */
  reach(x, z) { return !this.home || this.home[Math.floor(z) * this.map.w + Math.floor(x)] >= 0; }
  settle(x, z) { this.home = this.walk.from(Math.floor(x), Math.floor(z)); }
  /** The nearest free cell to a place. */
  nearest(x, z, ok = () => true) { for (let r = 0; r < 9; r++) { let best = null, bd = 1e9; for (let j = -r; j <= r; j++) for (let i = -r; i <= r; i++) { if (Math.max(Math.abs(i), Math.abs(j)) !== r) continue; const X = Math.floor(x) + i, Z = Math.floor(z) + j; if (!this.walk.free(X, Z) || !ok(X + .5, Z + .5)) continue; const d = Math.hypot(X + .5 - x, Z + .5 - z); if (d < bd) { bd = d; best = { x: X + .5, z: Z + .5 }; } } if (best) return best; } return { x, z }; }
}
