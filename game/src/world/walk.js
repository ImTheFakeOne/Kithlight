// Where a person can walk on a map, cell by cell. For the checker, and for anything that needs to plan a way (people strolling, kith roaming).
import { footprint, NOT_WALKABLE } from "./kinds.js";
const UP = { n: [0, -1], s: [0, 1], w: [-1, 0], e: [1, 0] };
/** flags: a Set of story flags, for which gates stand open. "all" opens everything. */
export function walkable(map, flags = new Set()) {
  const { w, h } = map, solid = new Uint8Array(w * h), deck = new Map(), stairs = new Map(), at = (x, z) => z * w + x, inside = (x, z) => x >= 0 && z >= 0 && x < w && z < h;
  const cover = (b, f) => { for (let z = Math.floor(b.z0 + .01); z < b.z1 - .01; z++) for (let x = Math.floor(b.x0 + .01); x < b.x1 - .01; x++) if (inside(x, z)) f(x, z); };
  for (let z = 0; z < h; z++) for (let x = 0; x < w; x++) if (NOT_WALKABLE.has(map.legend[map.ground[z][x]])) solid[at(x, z)] = 1;
  for (const p of map.props) {
    if (/^bridge|^jetty|^stepping/.test(p.kind)) cover(footprint(p), (x, z) => { solid[at(x, z)] = 0; deck.set(at(x, z), p.y ?? +map.height[z][x]); });
  }
  for (const p of map.props) {
    const b = footprint(p); if (p.kind === "stair") cover(b, (x, z) => stairs.set(at(x, z), { p, b })); else if (b.solid) cover(b, (x, z) => { solid[at(x, z)] = 1; });
  }
  for (const g of map.gates ?? []) if (flags !== "all" && !flags.has(g.opens)) cover(footprint({ ...g, solid: true }), (x, z) => { solid[at(x, z)] = 1; });
  /** Height at a point of a cell: on a stair it climbs one step from its low edge to its high one. */
  const y = (x, z, px, pz) => {
    const s = stairs.get(at(x, z)); if (!s) return deck.get(at(x, z)) ?? +map.height[z][x];
    const { p, b } = s, t = p.up === "n" ? (b.z1 - pz) / (b.z1 - b.z0) : p.up === "s" ? (pz - b.z0) / (b.z1 - b.z0) : p.up === "e" ? (px - b.x0) / (b.x1 - b.x0) : (b.x1 - px) / (b.x1 - b.x0);
    return +map.height[z][x] + Math.max(0, Math.min(1, t));
  };
  const free = (x, z) => inside(x, z) && !solid[at(x, z)];
  const step = (x, z, dx, dz) => { if (!free(x, z) || !free(x + dx, z + dz)) return false; const px = x + .5 + dx / 2, pz = z + .5 + dz / 2; return Math.abs(y(x, z, px, pz) - y(x + dx, z + dz, px, pz)) < .55; };
  /** Steps from a cell to every other, -1 where you can't get. */
  const from = (x, z) => { const d = new Int32Array(w * h).fill(-1), q = [[x, z]]; if (!free(x, z)) return d; d[at(x, z)] = 0; for (let i = 0; i < q.length; i++) { const [a, b] = q[i]; for (const [dx, dz] of Object.values(UP)) if (step(a, b, dx, dz) && d[at(a + dx, b + dz)] < 0) { d[at(a + dx, b + dz)] = d[at(a, b)] + 1; q.push([a + dx, b + dz]); } } return d; };
  return { free, step, from, at, stairs, deck, y: (x, z) => y(Math.floor(x), Math.floor(z), x, z) };
}
