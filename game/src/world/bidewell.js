// Bidewell. Travellers stop for a night and are still here years later. It has that effect.
// North is up. The road comes in over the bridge, goes round the old tree, up the steps, and out of the top as the Dawdle.
import { many, run, woods } from "./draw.js";

// T woods, g grass, m long meadow grass, p earth path, c cobbles, w water, s sand, f vegetable field
const ground = [
  "TTTTTTTTTTTTTTTTTTTTTTTTTTppppTTTTTTTTTTTTTTTTTTTTTTTTTT", // 0
  "TTTTTTTTTTTTTTTTTTTTTTTTTTppppTTTTTTTTTTTTTTTTTTTTTTTTTT", // 1
  "TTTTTTTTTTTTTTTTTTTTTTTTTTppppTTTTTTTTTTTTTTTTTTTTTTTTTT", // 2
  "TTTTTgggggggggggggggggggggppppggggggggggggggggggggggTTTT", // 3
  "TTTTTgggggggggggggggggggggppppggggggmmmmmmmmmgggggggTTTT", // 4
  "TTTggppgggggggggggggggggggppppggggmmmmmmmmmmmmmmggggTTTT", // 5
  "TTTggpppggggggggggggggggggppppgmmmmmmmmmmmmmmmmmmmmgTTTT", // 6
  "TTTgggpppgggggggggggggggggppppgmmmmmmmmmmmmmmmmmmmmmTTTT", // 7
  "TTTgggggpgggggggggggggggggppppmmmmmmmmmmmmmmmmmmppmmTTTT", // 8
  "TTTgggggpgggggggggggggggggppppmmmmmmmmmmmmmmmmmpppmmTTTT", // 9
  "TTTgggggpgggggggggggggggggppppgmmmmpppmmmmmmmpppmmmmTTTT", // 10
  "TTTgggggppppggggggggggggggppppgpppppppppppppppmmmmggTTTT", // 11
  "TTTTTgggppppppppppppppppppppppppppmmmmmmmmpppmmmmgTTTTTT", // 12
  "TTTTTggggggggpppppppppppppppppggggggmmmmmmmmmmggggTTTTTT", // 13
  "TTTTTgggggggggggggggggggggppppggggggggggggggggggggTTTTTT", // 14
  "TTTTTgggggggggggggggggggggccccggggggggggggggggggggTTTTTT", // 15
  "TTTTTgppggggggggggggggggggccccggggggggggggggggggggTTTTTT", // 16
  "TTTTTgppggggggggggggggggggccccggggggggggggggggggggggTTTT", // 17
  "TTTTTgppgggggggggggggggggccccccgggggggggggggggggggggTTTT", // 18
  "TTTTTgppgggggggggggggggccccccccccgggggggggggggggggggTTTT", // 19
  "TTTgggppggggggggggggggcccccccccccccggggggggggggggggTTTTT", // 20
  "TTTgggppgggggggggggggccccccccccccccgggggcccggggggggTTTTT", // 21
  "TTTgggppgggggcccggggccccccccccccccccggggcccggggggggTTTTT", // 22
  "TTTgggppmmmmgcccggggcccccccccccccccccccccccggggggggTTTTT", // 23
  "TTTTTgppmmmmmccccccccccccccccccccccccccccccggggggggTTTTT", // 24
  "TTTTTgpppppppcccccccccccccccccccccccgggggggggggggggTTTTT", // 25
  "TTTTTmppppppppmggggggccccccccccccccgggggggggggggggggTTTT", // 26
  "TTTTTmmmmmmmmmmggggggccccccccccccccggggggggggggfffffTTTT", // 27
  "TTTTTmmmmmmmmmmgggggggcccccccccccccggggggggggggfffffTTTT", // 28
  "TTTTTmmmmmmmmmmgggggggccccccccccccgggggggggggggfffffTTTT", // 29
  "TTTgggmmmmmmmmgggggggggggcccccccccgggggggggggggfffffTTTT", // 30
  "TTTggggmmmmmmmggggggggggggggggcccccggggggggpgggfffffTTTT", // 31
  "TTTgggggmmmmmgggggggggggggggggcccccggggggggpggggggggTTTT", // 32
  "TTTggggggggggppppppppppppppppppccccpppppppppggggggggTTTT", // 33
  "TTTTgggggggggppppppppppppppppppccccpppppppppggssssggTTTT", // 34
  "TTTTggwwwwwwwgggggwwwwwwwwwwwwwwwwwwwwwwwgggggssssggTTTT", // 35
  "wwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwww", // 36
  "wwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwww", // 37
  "wwwwwwwwwwwwwwwwwwsssggggggggggppppggggggwwwwwwwwwwwwwww", // 38
  "TTTTgwwwwwwwwwwggsssgggggggggggpppppgggggggggggggggTTTTT", // 39
  "TTTTggwwwwwwwmmmmmmmgggggggggggpppppgggggggggggggggTTTTT", // 40
  "TTTTggggggmmmmmmmmmmmmmgggggggggppppggfffffffffggggTTTTT", // 41
  "TTTTggggmmmmmmmmmmmmmmmmggggggggppppggfffffffffggggTTTTT", // 42
  "TTTTTTTTTmmmmmmmmmmmmmmmggggggggppppggfffffffffggggTTTTT", // 43
  "TTTTTTTTTgmmmmmmmmmmTTTTTgggggggppppggffffffffTTTTTTTTTT", // 44
  "TTTTTTTTTgggmmmmmmmmTTTTTgggggggppppggTTTgggggTTTTTTTTTT", // 45
  "TTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTppppTTTTTTTTTTTTTTTTTTTT", // 46
  "TTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTppppTTTTTTTTTTTTTTTTTTTT", // 47
];
// 1 the town, 2 the terrace, 3 the Lookout
const height = [
  "33333333333333222222222222222222222222222222222222222222", // 0
  "33333333333333222222222222222222222222222222222222222222", // 1
  "33333333333333222222222222222222222222222222222222222222", // 2
  "33333333333333222222222222222222222222222222222222222222", // 3
  "33333333333333222222222222222222222222222222222222222222", // 4
  "33333333333333222222222222222222222222222222222222222222", // 5
  "33333333333333222222222222222222222222222222222222222222", // 6
  "33333333333333222222222222222222222222222222222222222222", // 7
  "33333333333333222222222222222222222222222222222222222222", // 8
  "33333333333333222222222222222222222222222222222222222222", // 9
  "22222222222222222222222222222222222222222222222222222222", // 10
  "22222222222222222222222222222222222222222222222222222222", // 11
  "22222222222222222222222222222222222222222222222222222222", // 12
  "22222222222222222222222222222222222222222222222222222222", // 13
  "22222222222222222222222222222222222222222222222222222222", // 14
  "11111111111111111111111111111111111111111111111111111111", // 15
  "11111111111111111111111111111111111111111111111111111111", // 16
  "11111111111111111111111111111111111111111111111111111111", // 17
  "11111111111111111111111111111111111111111111111111111111", // 18
  "11111111111111111111111111111111111111111111111111111111", // 19
  "11111111111111111111111111111111111111111111111111111111", // 20
  "11111111111111111111111111111111111111111111111111111111", // 21
  "11111111111111111111111111111111111111111111111111111111", // 22
  "11111111111111111111111111111111111111111111111111111111", // 23
  "11111111111111111111111111111111111111111111111111111111", // 24
  "11111111111111111111111111111111111111111111111111111111", // 25
  "11111111111111111111111111111111111111111111111111111111", // 26
  "11111111111111111111111111111111111111111111111111111111", // 27
  "11111111111111111111111111111111111111111111111111111111", // 28
  "11111111111111111111111111111111111111111111111111111111", // 29
  "11111111111111111111111111111111111111111111111111111111", // 30
  "11111111111111111111111111111111111111111111111111111111", // 31
  "11111111111111111111111111111111111111111111111111111111", // 32
  "11111111111111111111111111111111111111111111111111111111", // 33
  "11111111111111111111111111111111111111111111111111111111", // 34
  "11111111111111111111111111111111111111111111111111111111", // 35
  "11111111111111111111111111111111111111111111111111111111", // 36
  "11111111111111111111111111111111111111111111111111111111", // 37
  "11111111111111111111111111111111111111111111111111111111", // 38
  "11111111111111111111111111111111111111111111111111111111", // 39
  "11111111111111111111111111111111111111111111111111111111", // 40
  "11111111111111111111111111111111111111111111111111111111", // 41
  "11111111111111111111111111111111111111111111111111111111", // 42
  "11111111111111111111111111111111111111111111111111111111", // 43
  "11111111111111111111111111111111111111111111111111111111", // 44
  "11111111111111111111111111111111111111111111111111111111", // 45
  "11111111111111111111111111111111111111111111111111111111", // 46
  "11111111111111111111111111111111111111111111111111111111", // 47
];

export default {
  id: "bidewell", name: "Bidewell", w: 56, h: 48, levels: [1, 1], music: "town",
  start: { at: [33.5, 43.5], face: "n" }, ground, height,
  legend: { T: "woods", g: "grass", m: "meadow", p: "path", c: "cobble", w: "water", s: "sand", f: "field" },

  props: [
    // the square
    { kind: "tree-great", x: 28, z: 24.5, w: 5, d: 4, ring: true },
    // going up on the right: honey and beans, a table, the well, the notice board
    { kind: "market-stall", x: 37, z: 27, id: "stall" }, { kind: "table", x: 36, z: 29.5 }, ...many("chair", [34.5, 29.5], [37.5, 29.5]), { kind: "well", x: 36, z: 21 }, ...many("pots", [34.5, 18.5]), { kind: "notice", x: 33, z: 17.5, text: "notice-board" },
    // going up on the left: benches, Fitch's other stall, and a barrel for the cat
    ...many("bench", [21, 28.5], [22, 18.5]), { kind: "market-stall", x: 21.5, z: 21, seed: 1, id: "stall" }, { kind: "barrel", x: 20.5, z: 29.5 }, { kind: "sign", x: 24.5, z: 17.5, text: "sign-square" },
    { kind: "lantern-string", x: 33, z: 32.5, w: 6 }, { kind: "lantern-string", x: 28, z: 18.5, w: 8 }, // nobody has lit them in fifty years; they're for decoration
    ...many("lamp-post", [25.5, 16.5], [30.5, 16.5], [20.5, 26.5], [35.5, 31.5], [30.5, 34.5], [35.5, 34.5]),
    ...many("planter", [24.5, 31.5], [29.5, 32.5], [19.5, 23.5], [37.5, 23.5]),
    // the rest house, west side
    { kind: "house-rest", x: 14.5, z: 20 }, { kind: "barrel", x: 9.5, z: 22.5 }, { kind: "bench", x: 17.5, z: 23.5 }, { kind: "washing-line", x: 11, z: 26.5 }, { kind: "crate", x: 9.5, z: 21.5 },
    // Batch's bakery
    { kind: "house-baker", x: 14, z: 30.5 }, { kind: "oven", x: 21, z: 31 }, ...many("sacks", [19.5, 32.5], [9.5, 31.5]), { kind: "scarecrow", x: 50.5, z: 27.5 }, { kind: "stump", x: 8.5, z: 29.5 },
    // Tansy's lanterns, east side, with a yard behind
    { kind: "house-lantern", x: 41.5, z: 19.5 }, ...many("crate", [46.5, 18.5], [48.5, 16.5], [49.5, 20.5], [46.5, 21.5]), { kind: "barrel", x: 49.5, z: 18.5 }, { kind: "planter", x: 38.5, z: 22.5 },
    ...run("fence", 46, 23, 50, 23),
    // Mrs Marsh and her beans
    { kind: "house-a", x: 43, z: 29.5 }, ...run("fence", 46, 26, 51, 26), ...run("fence", 46, 27, 46, 30), { kind: "barrel", x: 39.5, z: 31.5 },
    // steps up to the terrace, and the two others you find later
    { kind: "stair", x: 28, z: 15.5, w: 4, d: 1, up: "n" }, { kind: "stair", x: 7, z: 15.5, w: 2, d: 1, up: "n", style: "wood" }, { kind: "stair", x: 47, z: 15.5, w: 2, d: 1, up: "n", style: "wood" },
    // the terrace: Ambler's house, the dead lamp, the north road
    { kind: "house-b", x: 20.5, z: 9.5 }, ...run("hedge", 16, 13, 16, 13), { kind: "bench", x: 23, z: 13.5 }, { kind: "planter", x: 16.5, z: 11.5 }, { kind: "tree-blossom", x: 15.5, z: 6.5 },
    { kind: "lamp-dead", x: 31.5, z: 13.5, id: "town-lamp" }, { kind: "sign", x: 25.5, z: 5.5, text: "sign-north" }, { kind: "lamp-post", x: 25.5, z: 10.5 }, { kind: "gate-arch", x: 28, z: 3.5 }, { kind: "letterbox", x: 24.5, z: 12.5 },
    ...run("fence", 5, 14, 5, 14), ...run("fence", 9, 14, 25, 14), ...run("fence", 32, 14, 45, 14), ...run("fence", 48, 14, 49, 14),
    // the orchard, and the garden behind its hedge
    ...many("tree-apple", [33.5, 8.5], [37.5, 8.5], [41.5, 8.5], [35.5, 10.5], [39.5, 10.5], [43.5, 10.5], [38.5, 13.5], [42.5, 13.5]), ...many("beehive", [46.5, 9.5], [47.5, 8.5]),
    ...run("hedge", 38, 6, 48, 6), ...run("hedge", 38, 3, 38, 5), { kind: "bench", x: 45, z: 3.5 }, ...many("mushrooms", [40.5, 3.5], [41.5, 5.5]), ...many("flowers", [42.5, 3.5], [44.5, 5.5], [46.5, 4.5], [33.5, 7.5]),
    { kind: "chalk", x: 42, z: 4.5, w: 1, d: 1, id: "ring" },
    // the Lookout
    { kind: "stair", x: 8.5, z: 10.5, w: 3, d: 1, up: "n" }, { kind: "bench", x: 6, z: 3.5 }, { kind: "rock", x: 3.5, z: 8.5 }, { kind: "sign", x: 12.5, z: 4.5, text: "sign-view" }, { kind: "tree-blossom", x: 10.5, z: 5.5 }, ...many("flowers", [10.5, 8.5], [4.5, 7.5]),
    // the Natter, its bridge and its pond
    { kind: "bridge-wood", x: 33, z: 36.5, w: 4, d: 5, y: 1 }, { kind: "jetty", x: 10, z: 39.5, w: 2, d: 3, y: 1 }, { kind: "rowboat", x: 6.5, z: 37 }, ...many("lilypad", [12.5, 37.5], [13.5, 36.5], [21.5, 37.5]), { kind: "house-boat", x: 19, z: 42.5 }, ...many("reeds", [5.5, 34.5], [13.5, 34.5], [5.5, 39.5], [14.5, 40.5], [36.5, 34.5], [40.5, 38.5]),
    ...many("stepping-stone", [45.5, 36.5], [45.5, 37.5], [45.5, 38.5]), { kind: "boulder", x: 51, z: 33 },
    // the south bank: the road you came by, and what's left of the cart
    { kind: "cart", x: 38.5, z: 42, id: "hodge-cart", broken: true }, { kind: "sign", x: 31.5, z: 44.5, text: "sign-south" }, ...many("crate", [37.5, 43.5], [40.5, 42.5]), { kind: "sacks", x: 38.5, z: 43.5 },
    ...many("haystack", [45, 40], [48, 43], [43, 44]), ...many("tree-birch", [24.5, 41.5], [28.5, 41.5]), ...many("bush", [29.5, 39.5], [9.5, 43.5], [49.5, 39.5], [26.5, 43.5]), ...many("flowers", [13.5, 43.5], [23.5, 40.5], [14.5, 42.5]),
    // green about the town
    ...many("tree-oak", [4.5, 25.5], [36.5, 31.5], [22.5, 17.5], [35.5, 18.5], [50.5, 13.5], [4.5, 33.5]), ...many("tree-birch", [34.5, 17.5], [21.5, 5.5], [14.5, 8.5], [8.5, 25.5]), ...many("bush", [12.5, 25.5], [24.5, 29.5], [38.5, 30.5], [44.5, 24.5], [33.5, 5.5], [24.5, 7.5]),
    ...many("flowers", [23.5, 18.5], [33.5, 18.5], [38.5, 25.5], [18.5, 26.5], [31.5, 5.5]),
    ...woods(ground, "T", 7, ["tree-oak", "tree-oak", "tree-birch", "bush"]),
  ],

  gates: [
    { id: "south-road", kind: "gate-wood", x: 34, z: 46.5, w: 4, d: 1, opens: "later", text: "gate-south" },
    { id: "north-gate", kind: "gate-wood", x: 28, z: 3.5, w: 3, d: 1, opens: "stowaways", text: "gate-north" },
    { id: "orchard-gate", kind: "gate-wood", x: 47, z: 14.5, w: 2, d: 1, opens: "cat-knows", text: "gate-orchard" }, // later: a short way from the orchard down to the lantern yard
  ],

  // door: true opens when you walk into the house from this cell, so nobody falls indoors by passing
  exits: [
    { x: 26, z: 0, w: 4, h: 1, to: "dawdle", at: [24, 107.5], face: "n" },
    { x: 12, z: 23, w: 1, h: 1, to: "resthouse", at: [6, 6.5], face: "n", door: true },
    { x: 43, z: 22, w: 1, h: 1, to: "lanternshop", at: [6, 6.5], face: "n", door: true },
    { x: 11, z: 33, w: 1, h: 1, to: "home-batch", at: [6, 6.5], face: "n", door: true },
    { x: 20, z: 12, w: 1, h: 1, to: "home-ambler", at: [6, 6.5], face: "n", door: true },
  ],

  thickets: [], spawns: [], zones: [],

  people: [
    { id: "hodge", name: "Hodge Tolliver", sheet: "folk/hodge", x: 36.5, z: 41.5, face: "w", until: "stowaways" },
    { id: "hodge", name: "Hodge Tolliver", sheet: "folk/hodge", x: 36.5, z: 41.5, face: "e", when: "good-morning-post" },
    { id: "tallow", name: "Tallow", sheet: "folk/tallow", x: 28.5, z: 27.5, face: "s", until: "stowaways" },
    { id: "etta", name: "Etta Quick", sheet: "folk/etta", x: 32.5, z: 26.5, face: "w", when: "one-night", until: "first-light", walk: [[32.5, 26.5], [33.5, 23.5], [32.5, 20.5], [28.5, 19.5], [24.5, 20.5], [23.5, 25.5], [25.5, 29.5], [30.5, 29.5]], fast: true },
    { id: "olwen", name: "Olwen Batch", sheet: "folk/olwen", x: 18.5, z: 33.5, face: "e", hours: [5, 19], walk: [[18.5, 33.5], [22.5, 33.5]] },
    { id: "marsh", name: "Mrs Marsh", sheet: "folk/marsh", x: 48.5, z: 28.5, face: "s", hours: [6, 20], walk: [[48.5, 28.5], [48.5, 30.5], [50.5, 30.5], [50.5, 28.5]] },
    { id: "tam", name: "Tam Weir", sheet: "folk/tam", x: 10, z: 39.5, face: "n" },
    { id: "dot", name: "Dot Dunnock", sheet: "folk/dot", x: 24.5, z: 28.5, face: "e", hours: [7, 20], walk: [[24.5, 28.5], [23.5, 25.5], [24.5, 21.5], [31.5, 20.5], [33.5, 24.5], [31.5, 28.5]], fast: true },
    { id: "silas", name: "Silas Ambler", sheet: "folk/silas", x: 27.5, z: 20.5, face: "n", hours: [7, 18], until: "somebody-home.home", walk: [[27.5, 20.5], [30.5, 20.5]] },
    { id: "silas", name: "Silas Ambler", sheet: "folk/silas", x: 32.5, z: 13.5, face: "w", hours: [18, 21], until: "somebody-home.home" }, // every dusk, by the dead lamp, one hand up
    { id: "silas", name: "Silas Ambler", sheet: "folk/silas", x: 27.5, z: 20.5, face: "n", hours: [7, 20], when: "somebody-home", walk: [[27.5, 20.5], [30.5, 20.5]] },
    { id: "silas", name: "Silas Ambler", sheet: "folk/silas", x: 32.5, z: 13.5, face: "w", when: "somebody-home.home", until: "somebody-home.silas" }, // and once more, for the end
    { id: "cat", name: "Tuppence", sheet: "folk/cat", x: 30.5, z: 13.5, face: "e", until: "cat-knows.lamp" },
    { id: "cat", name: "Tuppence", sheet: "folk/cat", x: 48.5, z: 21.5, face: "n", when: "cat-knows.lamp", until: "cat-knows.yard" },
    { id: "cat", name: "Tuppence", sheet: "folk/cat", x: 43.5, z: 4.5, face: "w", when: "cat-knows.yard", until: "cat-knows" },
    { id: "cat", name: "Tuppence", sheet: "folk/cat", x: 24.5, z: 26.5, face: "s", when: "cat-knows", anim: "sleep" },
  ],

  // Kith that belong to the story. The three stowaways stay where they are for good; the one you choose walks with you.
  stands: [
    { id: "kilnit", species: 1, x: 21.5, z: 32.5, face: "s", when: "one-night" },
    { id: "skatelet", species: 4, x: 26.5, z: 35.5, face: "n", when: "one-night" },
    { id: "burrling", species: 7, x: 47.5, z: 31.5, face: "n", when: "one-night" },
    { id: "yard-latchling", species: 31, x: 48.5, z: 19.5, face: "s", when: "cat-knows.lamp", until: "cat-knows" },
    { id: "ring-a", species: 16, x: 41.5, z: 4.5, face: "e", when: "cat-knows.yard", anim: "sleep" },
    { id: "ring-b", species: 14, x: 42.5, z: 5.5, face: "n", when: "cat-knows.yard", anim: "sleep" },
  ],

  finds: [
    { id: "b-lookout", x: 5.5, z: 4.5, item: "paper", count: 3 },
    { id: "b-behind-rest", x: 9.5, z: 17.5, item: "salve", count: 1, hidden: true },
    { id: "b-yard", x: 50.5, z: 17.5, item: "glimmer", count: 60 },
    { id: "b-garden", x: 39.5, z: 4.5, item: "glass", count: 2 },
    { id: "b-hay", x: 49.5, z: 40.5, item: "salve", count: 1, hidden: true },
    { id: "b-shore", x: 49.5, z: 34.5, item: "paper", count: 2, hidden: true },
    { id: "b-meadow", x: 18.5, z: 45.5, item: "glimmer", count: 40, hidden: true },
  ],
  lamps: [{ x: 21, z: 31.6, y: 1, radius: 3, flicker: true }],
  marks: { cart: [35.5, 41.5], tree: [28.5, 28.5], oven: [22.5, 32.5], shallows: [26.5, 34.5], beans: [48.5, 31.5], lamp: [30.5, 13.5], yard: [48.5, 20.5], ring: [42.5, 4.5], lookout: [6, 4.5], northgate: [28, 5] },
};
