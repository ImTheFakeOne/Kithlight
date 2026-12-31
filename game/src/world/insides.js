// The four places you can walk into. Each is one room, and the way out is at the bottom.
import { many } from "./draw.js";
const height = Array(9).fill("0".repeat(12)), legend = { "#": "wall", f: "floor-wood", s: "floor-stone", d: "floor-wood" };
const room = (id, name, out, rest) => ({ id, name, w: 12, h: 9, levels: [1, 1], music: "inside", inside: true, height, legend, thickets: [], spawns: [], zones: [], gates: [], stands: [], finds: [], marks: {}, exits: [{ x: 5, z: 8, w: 2, h: 1, to: "bidewell", at: out, face: "s" }], ...rest });

export const resthouse = room("resthouse", "The Second Helping", [14.5, 24.5], {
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
  props: [{ kind: "counter", x: 3.5, z: 3.5 }, { kind: "shelf", x: 3, z: 2.5 }, { kind: "stair-in", x: 10, z: 3 }, { kind: "stove", x: 7, z: 2.5 }, { kind: "table", x: 3, z: 6.5 }, { kind: "chair", x: 1.5, z: 6.5 }, { kind: "table", x: 9, z: 6.5 }, { kind: "chair", x: 10.5, z: 6.5 }, { kind: "rug", x: 6, z: 5 }, { kind: "bed", x: 10.5, z: 5, id: "your-bed" }, { kind: "door-mat", x: 6, z: 7.5 }, ...many("window", [3.5, 1.5], [8.5, 1.5])],
  people: [{ id: "posy", name: "Posy Dunnock", sheet: "folk/posy", x: 5.5, z: 3.5, face: "s" }],
  rests: [{ id: "resthouse", x: 9.5, z: 5, r: 1.2, name: "your bed" }], lamps: [{ x: 7, z: 2.8, y: 1, radius: 5, flicker: true }],
  finds: [{ id: "r-bed", x: 9.5, z: 4.5, item: "salve", count: 1, when: "one-night" }], marks: { posy: [5.5, 4.5] },
});
export const lanternshop = room("lanternshop", "Tansy's Lanterns", [41.5, 23.5], {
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
  props: [{ kind: "counter", x: 6.5, z: 4.5 }, ...many("lantern-rack", [2, 2.5], [5, 2.5], [9, 2.5], [2, 4.5]), { kind: "shelf", x: 10, z: 4.5 }, { kind: "crate", x: 1.5, z: 6.5 }, { kind: "crate", x: 10.5, z: 6.5, id: "locked-crate" }, { kind: "door-mat", x: 6, z: 7.5 }, { kind: "rug", x: 6, z: 6 }],
  people: [{ id: "fitch", name: "Fitch Tansy", sheet: "folk/fitch", x: 6.5, z: 3.5, face: "s", shop: ["paper", "salve"], over: true }],
  lamps: [{ x: 2, z: 2.6, y: 1.6, radius: 3 }, { x: 5, z: 2.6, y: 1.6, radius: 3 }, { x: 9, z: 2.6, y: 1.6, radius: 3 }], marks: { fitch: [6.5, 5.5] },
});
export const homeBatch = room("home-batch", "Batch's Bakery", [14.5, 34.5], {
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
  props: [{ kind: "stove", x: 3, z: 2.5 }, { kind: "shelf", x: 6, z: 2.5 }, { kind: "bed", x: 10.5, z: 3 }, ...many("sacks", [1.5, 4.5], [1.5, 3.5], [1.5, 2.5]), { kind: "table", x: 5, z: 4.5 }, { kind: "bookcase", x: 8, z: 2.5 }, { kind: "chair", x: 9.5, z: 6.5 }, { kind: "rug", x: 6, z: 6 }, { kind: "door-mat", x: 6, z: 7.5 }],
  people: [{ id: "olwen", name: "Olwen Batch", sheet: "folk/olwen", x: 7.5, z: 4.5, face: "s", hours: [19, 5] }], finds: [{ id: "h-bun", x: 10.5, z: 7.5, item: "salve", count: 1 }],
  lamps: [{ x: 3, z: 2.8, y: 1, radius: 4, flicker: true }],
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
  props: [{ kind: "bookcase", x: 2, z: 2.5 }, { kind: "bookcase", x: 4, z: 2.5 }, { kind: "bed", x: 10.5, z: 3 }, { kind: "table", x: 8, z: 5.5 }, { kind: "chair", x: 6.5, z: 5.5 }, { kind: "stove", x: 7, z: 2.5 }, { kind: "hook", x: 7.5, z: 7.5, id: "bare-hook" }, { kind: "rug", x: 3.5, z: 6 }, { kind: "door-mat", x: 6, z: 7.5 }],
  people: [{ id: "silas", name: "Silas Ambler", sheet: "folk/silas", x: 6.5, z: 4.5, face: "s", hours: [21, 7] }], finds: [{ id: "a-shelf", x: 1.5, z: 3.5, item: "paper", count: 1 }],
  lamps: [{ x: 8, z: 5.5, y: 1, radius: 4 }], marks: { hook: [7.5, 7.2] },
});
