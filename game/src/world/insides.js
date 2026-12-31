// The four places you can walk into. Each is one room, and the way out is at the bottom.
import { many } from "./draw.js";
const height = Array(9).fill("0".repeat(12)), legend = { "#": "wall", f: "floor-wood", s: "floor-stone", d: "floor-wood" };
const room = (id, name, out, rest) => ({ id, name, w: 12, h: 9, levels: [1, 1], music: "inside", inside: true, height, legend, thickets: [], spawns: [], zones: [], gates: [], stands: [], finds: [], marks: {}, exits: [{ x: 5, z: 8, w: 2, h: 1, to: "bidewell", at: out, face: "s" }], ...rest });

export const resthouse = room("resthouse", "The Second Helping", [12.5, 24.5], {
  ground: [
    "############",
    "############",
    "#ffffffffff#",
    "#ffffffffff#",
    "#ffffffffff#",
    "#ffffffffff#",
    "#ffffffffff#",
    "#ffffffffff#",
    "#####dd#####"],
  props: [{ kind: "stair-in", x: 2, z: 3 }, { kind: "window", x: 4.2, z: 2 }, { kind: "sunbeam", x: 4.5, z: 3 }, { kind: "hearth", x: 7, z: 2.5 }, { kind: "counter", x: 5.5, z: 4.5, with: "inn" }, { kind: "bed", x: 10, z: 3, seed: 2 }, { kind: "curtain", x: 10, z: 4.1, open: true }, { kind: "bed", x: 10, z: 5, id: "your-bed" }, { kind: "kegs", x: 2, z: 5.5 },
    { kind: "rug", x: 6.2, z: 6.2 }, { kind: "table", x: 2, z: 7.5 }, { kind: "stool", x: 3.5, z: 7.5 }, { kind: "table", x: 10, z: 7.5, with: "pie" }, { kind: "stool", x: 8.5, z: 7.5 }, { kind: "coat-stand", x: 4.5, z: 7.5 }, { kind: "door-mat", x: 6, z: 7.6 }],
  people: [{ id: "posy", name: "Posy Dunnock", sheet: "folk/posy", x: 5.5, z: 3.5, face: "s", over: true }],
  rests: [{ id: "resthouse", x: 8.5, z: 5, r: 1.2, name: "your bed" }], lamps: [],
  finds: [{ id: "r-bed", x: 8.5, z: 4.5, item: "salve", count: 1, when: "one-night" }], marks: { posy: [5.5, 5.5] },
});
export const lanternshop = room("lanternshop", "Tansy's Lanterns", [43.5, 23.5], {
  ground: [
    "############",
    "############",
    "#ffffffffff#",
    "#ffffffffff#",
    "#ffffffffff#",
    "#ffffffffff#",
    "#ffffffffff#",
    "#ffffffffff#",
    "#####dd#####"],
  // The whole back wall is lanterns, all eight you can buy. The ninth, the Everlight, stands under glass and is not for sale.
  props: [{ kind: "lantern-wall", x: 6, z: 2.5, w: 10 }, { kind: "counter", x: 6.5, z: 4.5, with: "shop" }, { kind: "workbench", x: 2.5, z: 4.5 }, { kind: "stool", x: 2.5, z: 5.5 }, { kind: "lantern-stand", x: 10, z: 4.5, seed: 1 }, { kind: "lantern-stand", x: 2, z: 7.5 }, { kind: "lantern-case", x: 8.5, z: 6.5 }, { kind: "crate", x: 10.5, z: 6.5, id: "locked-crate" }, { kind: "door-mat", x: 6, z: 7.6 }, { kind: "rug", x: 6, z: 6.2, seed: 1 }],
  people: [{ id: "fitch", name: "Fitch Tansy", sheet: "folk/fitch", x: 6.5, z: 3.5, face: "s", shop: ["paper", "salve"], over: true }],
  lamps: [], marks: { fitch: [6.5, 5.5] },
});
export const homeBatch = room("home-batch", "Batch's Bakery", [11.5, 34.5], {
  ground: [
    "############",
    "############",
    "#ssssssssss#",
    "#ssssssssss#",
    "#ssssssssss#",
    "#ffffffffff#",
    "#ffffffffff#",
    "#ffffffffff#",
    "#####dd#####"],
  // Olwen tucks her dough in at night, in the cradle by the bed. It is a very old dough.
  props: [{ kind: "hearth", x: 3, z: 2.5 }, { kind: "shelf", x: 6, z: 2.5, with: "bread" }, { kind: "window", x: 8, z: 2 }, { kind: "sunbeam", x: 8, z: 3, on: "stone" }, { kind: "bed", x: 10, z: 3, seed: 1 }, { kind: "dough-cradle", x: 10.25, z: 4.5 }, ...many("sacks", [1.5, 4.5], [2.5, 4.5]), { kind: "table", x: 5, z: 4.5, with: "dough" }, { kind: "armchair", x: 9.5, z: 6.5 }, { kind: "kegs", x: 2, z: 7.5 }, { kind: "rug", x: 6, z: 6.3 }, { kind: "door-mat", x: 6, z: 7.6 }],
  people: [{ id: "olwen", name: "Olwen Batch", sheet: "folk/olwen", x: 7.5, z: 4.5, face: "s", hours: [19, 5] }], finds: [{ id: "h-bun", x: 10.5, z: 7.5, item: "salve", count: 1 }],
  lamps: [],
});
export const homeAmbler = room("home-ambler", "Mr Ambler's", [20.5, 13.5], {
  ground: [
    "############",
    "############",
    "#ffffffffff#",
    "#ffffffffff#",
    "#ffffffffff#",
    "#ffffffffff#",
    "#ffffffffff#",
    "#ffffffffff#",
    "#####dd#####"],
  // The hook by the door is at just the right height for a lantern. Nothing hangs on it. He can't say why it's there.
  props: [{ kind: "bookcase", x: 2, z: 2.5 }, { kind: "bookcase", x: 4, z: 2.5 }, { kind: "clock", x: 5.5, z: 2.5 }, { kind: "stove", x: 7, z: 2.5 }, { kind: "picture", x: 8.4, z: 2 }, { kind: "bed", x: 10, z: 3, seed: 1 }, { kind: "window", x: 10, z: 2 }, { kind: "table", x: 9, z: 5.5, with: "tea" }, { kind: "chair", x: 7.5, z: 5.5 }, { kind: "chair", x: 10.5, z: 5.5 }, { kind: "armchair", x: 1.6, z: 5.5, seed: 1 }, { kind: "hook", x: 7.5, z: 7.5, id: "bare-hook" }, { kind: "boots", x: 8.5, z: 7.5 }, { kind: "rug", x: 3.5, z: 6.3, seed: 2 }, { kind: "door-mat", x: 6, z: 7.6 }],
  people: [{ id: "silas", name: "Silas Ambler", sheet: "folk/silas", x: 6.5, z: 4.5, face: "s", hours: [21, 7] }], finds: [{ id: "a-shelf", x: 1.5, z: 3.5, item: "paper", count: 1 }],
  lamps: [{ x: 8, z: 5.5, y: 1, radius: 4 }], marks: { hook: [7.5, 7.2] },
});
