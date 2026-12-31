// How much ground each kind of prop takes, in cells, before turning: [width, depth, solid].
// Drawing them is the engine's business (src/engine/props). This is only for walking and for checking maps.
// The sizes are those of src/engine/props/LIST.md.
export const KINDS = {
  "house-rest": [9, 6, 1], "house-lantern": [7, 5, 1], "house-baker": [8, 5, 1], "house-a": [6, 5, 1], "house-b": [7, 5, 1],
  "tree-great": [3, 3, 1], "tree-oak": [1, 1, 1], "tree-birch": [1, 1, 1], "tree-pine": [1, 1, 1], "tree-apple": [1, 1, 1],
  bush: [1, 1, 1], hedge: [1, 1, 1], rock: [1, 1, 1], boulder: [2, 2, 1], log: [2, 1, 1], stump: [1, 1, 1],
  reeds: [1, 1, 0], flowers: [1, 1, 0], mushrooms: [1, 1, 0], bramble: [2, 2, 1], "bramble-wall": [8, 2, 1],
  stair: [4, 1, 0], "bridge-wood": [4, 5, 0], "bridge-stone": [4, 6, 0], "stepping-stone": [1, 1, 0], plank: [1, 2, 0], jetty: [2, 3, 0],
  fence: [1, 1, 1], "gate-wood": [3, 1, 1], gatepost: [1, 1, 1],
  "lamp-dead": [1, 1, 1], "lamp-post": [1, 1, 1], cart: [3, 2, 1], well: [2, 2, 1], bench: [2, 1, 1], sign: [1, 1, 1],
  "market-stall": [3, 2, 1], barrel: [1, 1, 1], crate: [1, 1, 1], sacks: [1, 1, 1], "washing-line": [4, 1, 1], planter: [1, 1, 1],
  table: [2, 1, 1], chair: [1, 1, 1], firepit: [1, 1, 1], haystack: [2, 2, 1], "string-post": [1, 1, 1], chalk: [2, 2, 0], beehive: [1, 1, 1],
  "house-laundry": [7, 5, 1], "house-c": [5, 5, 1], "house-boat": [6, 5, 1], "house-hall": [9, 6, 1], "tree-blossom": [1, 1, 1], tallgrass: [1, 1, 0], lilypad: [1, 1, 0], wall: [1, 1, 1], "gate-arch": [5, 1, 0], "lantern-string": [6, 1, 0],
  pots: [1, 1, 1], scarecrow: [1, 1, 1], letterbox: [1, 1, 1], notice: [2, 1, 1], rowboat: [3, 2, 0],
  oven: [2, 2, 1], waterfall: [4, 1, 0],
  bed: [2, 2, 1], stove: [2, 1, 1], counter: [3, 1, 1], shelf: [2, 1, 1], rug: [3, 2, 0], "lantern-rack": [2, 1, 1], window: [1, 1, 0],
  hearth: [3, 1, 1], curtain: [2, 1, 0], "coat-stand": [1, 1, 1], sunbeam: [2, 2, 0], kegs: [2, 1, 1], stool: [1, 1, 1], armchair: [1, 1, 1], "lantern-wall": [4, 1, 1], "lantern-stand": [2, 1, 1], "lantern-case": [1, 1, 1],
  workbench: [3, 1, 1], "dough-cradle": [1, 1, 1], clock: [1, 1, 1], boots: [1, 1, 0], picture: [1, 1, 0],
  "stair-in": [2, 2, 1], bookcase: [2, 1, 1], hook: [1, 1, 0], "door-mat": [1, 1, 0],
};
/** The box of cells a prop stands on: its own w and d if it says so, else its kind's, turned. */
export function footprint(p) {
  const k = KINDS[p.kind]; if (!k) throw new Error(`no such kind of prop: ${p.kind}`);
  let w = p.w ?? k[0], d = p.d ?? k[1]; if (p.w === undefined && Math.abs((p.turn ?? 0) % 180) === 90) [w, d] = [d, w];
  return { x0: p.x - w / 2, z0: p.z - d / 2, x1: p.x + w / 2, z1: p.z + d / 2, solid: p.solid ?? !!k[2] };
}
/** Ground nobody walks on. Water takes a bridge, a jetty or a stepping-stone. Woods are too thick to push through. */
export const NOT_WALKABLE = new Set(["water", "woods", "wall"]);
