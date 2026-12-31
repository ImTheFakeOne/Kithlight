// Where everybody stands: level, open ground near where they met, with nothing tall between them and the camera.
import { walkable } from '../world/walk.js'; import { footprint } from '../world/kinds.js';
const HOME = { own: { 1: [[-2.6, 1.3]], 2: [[-4, .4], [-1.4, 2.15]] }, foe: { 1: [[2.6, -1.05]], 2: [[1.5, -1.75], [4.2, -.2]] }, keeper: { 1: [-4.8, 2.3], 2: [-6, 2.2] }, rival: { 1: [4.9, -2.1], 2: [6.3, -1.9] } };
const TALL = /tree|house|lamp|sign|boulder|cart|stall|well|hedge|wall|washing|gate|haystack|bramble|post|shelf|bookcase|notice|scarecrow|oven|string|planter|bush/;
/** size: the small picture during the battle. low: how much of its bottom the menu takes. */
export function findGround(map, at, own, foes, { flags = new Set(), size = { w: 480, h: 270 }, low = 64, walk = walkable(map, flags) } = {}) {
  const sx = Math.min(1, (size.w / 24 - 1.6) / 14.6), room = (size.h - low) / 24, sz = Math.max(.85, Math.min(1.7, room / 8.3)), put = ([x, z]) => ({ x: x * sx, z: z * sz });
  const spots = { own: HOME.own[own].map(put), foe: HOME.foe[foes].map(put), keeper: put(HOME.keeper[own]), rival: put(HOME.rival[foes]) }, all = [...spots.own, ...spots.foe], extra = [spots.keeper, spots.rival];
  let ax = Math.floor(at.x), az = Math.floor(at.z); const inside = (x, z) => x >= 0 && z >= 0 && x < map.w && z < map.h;
  if (!inside(ax, az) || !walk.free(ax, az)) { let best = 1e9, to = null; for (let z = az - 6; z <= az + 6; z++) for (let x = ax - 6; x <= ax + 6; x++) if (inside(x, z) && walk.free(x, z)) { const d = (x - ax) ** 2 + (z - az) ** 2; if (d < best) { best = d; to = [x, z]; } } if (to) [ax, az] = to; }
  const far = walk.from(ax, az), y0 = inside(ax, az) ? walk.y(ax + .5, az + .5) : 0, bad = new Float32Array(map.w * map.h);
  // Things that would stand in front of somebody, seen from the south.
  for (const p of map.props) { let b; try { b = footprint(p); } catch { continue; } const tall = TALL.test(p.kind), deep = /tree-great|house/.test(p.kind) ? 6.5 : /tree/.test(p.kind) ? 5.4 : /lamp|post|gate/.test(p.kind) ? 3 : tall ? 1.6 : 0, wide = /tree-great/.test(p.kind) ? 3.2 : /tree/.test(p.kind) ? 1.9 : .3, much = /tree|house/.test(p.kind) ? 11 : 3; if (deep) for (let z = Math.floor(b.z0 - deep); z < b.z1; z++) for (let x = Math.floor(b.x0 - wide); x < b.x1 + wide; x++) if (inside(x, z)) { const i = z * map.w + x; bad[i] = Math.min(22, bad[i] + much); } }
  for (const t of map.thickets ?? []) for (const [x, z] of t.cells) if (inside(x, z)) { bad[z * map.w + x] += .9; if (z > 0) bad[(z - 1) * map.w + x] += .4; }
  const cell = (x, z) => Math.floor(z) * map.w + Math.floor(x), cost = (x, z) => { if (!inside(Math.floor(x), Math.floor(z))) return 60; const i = cell(x, z), X = Math.floor(x), Z = Math.floor(z); if (!walk.free(X, Z)) return 24; let c = bad[i]; if (far[i] < 0) c += 9; else c += Math.max(0, far[i] - 12) * .3; c += Math.abs(walk.y(x, z) - y0) * 3; if (walk.stairs.has(i)) c += 4; return c; };
  // The camera stops at the edge of a map, so standing near one would push everybody under the menu.
  const vw = size.w / 48, vh = size.h / 48, shift = low / 48, off = (x, z) => { if (map.free) return 0; const cx = map.w <= vw * 2 ? map.w / 2 : Math.max(vw, Math.min(map.w - vw, x)), want = z - y0 + shift - .5, cz = map.h <= vh * 2 ? map.h / 2 - .5 : Math.max(vh - +map.height[0][0], Math.min(map.h - vh - +map.height[map.h - 1][0], want)); return Math.abs(cx - x) * 1.2 + Math.abs(cz - want) * 1.6; };
  let best = null, least = Infinity; for (let r = 0; r <= 9; r += .5) for (const [x, z] of circle(at, r)) { const near = Math.hypot(x - at.x, z - at.z) * .55; if (near >= least) continue; let c = near + off(x, z); for (const s of all) { c += cost(x + s.x, z + s.z); if (c >= least) break; } if (c >= least) continue; for (const s of extra) c += cost(x + s.x, z + s.z) * .3; if (c < least) { least = c; best = { x, z }; } }
  best ??= { x: at.x, z: at.z }; const taken = new Set(), stand = (s, side) => {
    const X = best.x + s.x, Z = best.z + s.z; let to = null, w = Infinity; for (let j = -2; j <= 2; j++) for (let i = -2; i <= 2; i++) { const x = X + i, z = Z + j; if (taken.has(cell(x, z)) || (side && Math.sign(x - best.x) !== side && Math.abs(x - best.x) > .3)) continue; const c = cost(x, z) + Math.hypot(i, j) * 2.2; if (c < w) { w = c; to = { x, z }; } }
    to ??= { x: X, z: Z }; if (inside(Math.floor(to.x), Math.floor(to.z))) taken.add(cell(to.x, to.z)); return { x: to.x, z: to.z, ok: w < 24 };
  };
  return { x: best.x, z: best.z, y: y0, cost: least, own: spots.own.map(s => stand(s, -1)), foe: spots.foe.map(s => stand(s, 1)), keeper: stand(spots.keeper, -1), rival: stand(spots.rival, 1) };
}
function* circle(at, r) { if (!r) { yield [at.x, at.z]; return; } const n = Math.ceil(r * 5); for (let i = 0; i < n; i++) yield [at.x + Math.cos(i / n * 6.283) * r, at.z + Math.sin(i / n * 6.283) * r]; }
