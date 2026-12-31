// A voice for every kith, made from what it is: size sets the pitch, element the throat, its number the phrase. A family shares its phrase, so a grown one still sounds like itself.
import { hz, chance } from "./dsp.js";
// number: [first of its family, element, second element, height, stage]. Written by `node game/tests/effect-check.mjs --kith` from data/species.json.
export const KITH = { 1: [1,"Fire","None",0.6,1], 2: [1,"Fire","None",1.05,2], 3: [1,"Fire","Earth",1.75,3], 4: [4,"Water","None",0.6,1], 5: [4,"Water","None",1.05,2], 6: [4,"Water","Wind",1.75,3], 7: [7,"Plant","None",0.7,1], 8: [7,"Plant","None",1.25,2], 9: [7,"Plant","None",2.1,3], 10: [10,"Wind","None",0.55,1], 11: [10,"Wind","None",1.5,2], 12: [12,"Earth","None",0.65,1], 13: [12,"Earth","None",2.1,2], 14: [14,"Ice","None",0.6,1], 15: [14,"Ice","None",1.3,2], 16: [16,"Shadow","None",0.6,1], 17: [16,"Shadow","None",1.5,2], 18: [18,"Light","None",0.6,1], 19: [18,"Light","None",1.6,2], 20: [20,"Water","Plant",1.15,1], 21: [21,"Earth","Wind",1.35,1], 22: [22,"Fire","Shadow",1.4,1], 23: [23,"Ice","Light",1.3,1], 24: [24,"Light","Shadow",2.6,1], 25: [25,"Water","None",0.55,1], 26: [25,"Water","None",1.45,2], 27: [27,"Fire","None",0.55,1], 28: [27,"Fire","None",1.35,2], 29: [29,"Storm","None",0.55,1], 30: [29,"Storm","None",1.3,2], 31: [31,"Metal","None",0.55,1], 32: [31,"Metal","None",1.5,2], 33: [33,"Venom","None",0.6,1], 34: [33,"Venom","None",1.4,2], 35: [35,"Mind","None",0.55,1], 36: [35,"Mind","None",1.4,2], 37: [37,"Ice","Plant",0.6,1], 38: [37,"Ice","Plant",1.45,2], 39: [39,"Metal","Light",1.1,1], 40: [40,"Plant","Storm",0.65,1], 41: [40,"Plant","Storm",2,2], 42: [42,"Water","Metal",1.35,1], 43: [43,"Light","Mind",0.55,1], 44: [43,"Light","Mind",1.5,2], 45: [45,"Metal","Plant",1.95,1], 46: [46,"Mind","Venom",0.5,1], 47: [46,"Mind","Venom",1.45,2], 48: [48,"Light","Ice",1.3,1], 49: [49,"Plant","Water",0.85,1], 50: [49,"Plant","Water",1.6,2], 51: [51,"Storm","Ice",2.1,1] };
const THROAT = { None: ["soft", 1.4], Fire: ["reed", 1.1], Water: ["sine", 1.0], Plant: ["hollow", 1.2], Wind: ["tri", 1.7], Earth: ["hollow", .8], Ice: ["glass", 1.8], Shadow: ["reed", .8], Light: ["tri", 2], Storm: ["saw", 1.5], Metal: ["pulse", 1.3], Venom: ["saw", .9], Mind: ["sine", 1.5] };
// Shapes a syllable can take, in semitones: from, to, wobble
const SHAPES = [[0, 5, 0], [5, 0, 0], [0, 0, .5], [-3, 4, 0], [7, 2, .3], [0, -5, 0], [2, 9, 0], [0, 3, .8]], RHYTHMS = [[1], [1, 1], [.5, .5, 1.3], [.6, 1.4], [1.3, .6], [.45, .45, .45, 1], [1, .5, .8], [.5, 1.5, .5]];
export function kithSound(no) {
  const k = KITH[no]; if (!k) return null; const [first, el, el2, height, stage] = k, r = chance(first * 7919 + 13), base = Math.min(1500, 800 * (.6 / height) ** .82), rhythm = RHYTHMS[(first * 5 + (first >> 3)) % RHYTHMS.length], unit = .075 + .05 * Math.min(2.2, height), notes = rhythm.map(() => [SHAPES[Math.floor(r() * SHAPES.length)], Math.round(r() * 9 - 4), .8 + r() * .4]), bright = r();
  let t = .01; const at = rhythm.map(l => { const a = [t, l * unit]; t += l * unit + .02 + .012 * height; return a; });
  return { len: t + .2, level: -21, make: s => {
    const [w, reach] = THROAT[el]; at.forEach(([t, len], i) => {
      const [[a, b, wob], up, v] = notes[i], f0 = base * 2 ** ((a + up) / 12), f1 = base * 2 ** ((b + up) / 12), vib = wob ? [el === "Mind" ? 9 : 16, wob * 1.6] : undefined;
      s.tone({ t, f0, f1, len, a: .012, rel: .04 + .02 * height, v: .42 * v, w, vib }).tone({ t, f0: f0 * (bright > .5 ? 2 : 1.5), f1: f1 * (bright > .5 ? 2 : 1.5), len: len * .8, a: .02, rel: .03, v: .13 * v, w: "sine", vib });
      // The mouth: a narrow band of breath that opens and shuts
      s.noise({ t, len, f0: base * 1.8 * reach, via: base * 3.6 * reach, f1: base * 2 * reach, q: 5, a: .015, d: len, v: .32 }); touch(s, el, t, len, f0, f1, height, 1); if (el2 !== "None") touch(s, el2, t, len, f0, f1, height, .55);
    });
    if (stage > 1 || height > 1.2) s.tone({ t: .01, f0: base * .5, f1: base * .47, len: t - .05, a: .04, rel: .1, v: .16, w: "hollow", vib: [5, .2] });
    s.air(.14, .061, .097);
  } };
}
// What each element adds to a voice
function touch(s, el, t, len, f0, f1, h, v) {
  if (el === "Fire") s.scatter(t, len + .04, 5, (u, i, r) => s.noise({ t: u, len: .008, f0: 2200 + r() * 2600, q: 2, d: .004, v: .5 * v })).noise({ t, len, f0: 700, f1: 420, type: "lp", a: .02, d: len, v: .35 * v });
  else if (el === "Water") s.bubble(t + len * .7, f1 * .9, .3 * v, .05).bubble(t + len * .3, f0 * 1.2, .2 * v, .04);
  else if (el === "Plant") s.struck(t, f0 * .5, .3 * v, .07, [1, 2.4, 4.1]);
  else if (el === "Wind") s.noise({ t, len, f0: f0 * 2, f1: f1 * 2, q: 9, a: .02, v: .7 * v });
  else if (el === "Earth") s.struck(t, 260 / h ** .4, .4 * v, .08, [1, 1.63, 2.9]).noise({ t, len, f0: 400, type: "lp", d: len * .5, v: .5 * v });
  else if (el === "Ice") s.struck(t, f0 * 2, .2 * v, .2, [1, 1.51, 2.32]);
  else if (el === "Shadow") s.tone({ t, f0: f0 * .53, f1: f1 * .49, len, a: .03, rel: .06, v: .25 * v, w: "hollow" }).noise({ t, len, f0: 1100, f1: 500, q: 1, a: .03, v: .3 * v });
  else if (el === "Light") s.bell(t, 69 + 12 * Math.log2(f1 * 2 / 440), .2 * v, .3);
  else if (el === "Storm") s.tone({ t, f0: f0 * .5, f1: f1 * .5, len, a: .005, rel: .02, v: .22 * v, w: "saw", am: [48, 1] });
  else if (el === "Metal") s.struck(t, f0 * .75, .3 * v, .25, [1, 2.76, 5.4]);
  else if (el === "Venom") s.tone({ t, f0: f0 * .7, f1: f1 * .6, len, a: .01, rel: .03, v: .25 * v, w: "reed", am: [26, 1] });
  else if (el === "Mind") s.tone({ t, f0: f0 * 1.013, f1: f1 * 1.03, len: len * 1.1, a: .03, rel: .08, v: .3 * v, w: "sine", vib: [6, .8] });
}
