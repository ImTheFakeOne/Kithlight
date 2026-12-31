// Every short sound, painted by hand on a Sheet. A sound is { len, level, seed?, kinds?, make(s, k) }: `level` is how loud its loudest moment comes out (dB), `kinds` how many versions it has.
import { Sheet, hz, tail, peak, loudest, db, hash } from "./dsp.js"; import { kithSound } from "./kith.js";
const IRON = [1, 2.76, 5.4, 8.93], WOOD = [1, 2.4, 4.1], STONE = [1, 1.63, 2.9], GLASS = [1, 1.51, 2.32, 3.17, 4.45];
const F = {}, def = (name, len, level, make, more) => { F[name] = { len, level, make, ...more }; };
const run = (s, list, gap, v, len, t0 = 0) => list.forEach((m, i) => s.bell(t0 + i * gap, m, v, len));

// ---- Feet: heel, then toe, each time a little different
const step = (name, make, level = -33) => def("step-" + name, .2, level, make, { kinds: 4 });
step("grass", (s, k) => { s.noise({ len: .06, f0: 2600 + k * 250, f1: 1500, q: .8, d: .03, v: .6 }).noise({ t: .045, len: .07, f0: 3400, f1: 2300, q: .8, a: .015, d: .03, v: .35 }).thump(0, .3, 95, .06); });
step("meadow", (s, k) => { s.noise({ len: .09, f0: 3300 + k * 300, f1: 1900, q: .7, a: .015, d: .04, v: .6 }).noise({ t: .06, len: .09, f0: 4200, f1: 3000, q: .9, a: .02, d: .03, v: .4 }).thump(0, .2, 90, .06); });
step("path", (s, k) => { s.thump(0, .45, 125 + k * 6, .06).noise({ len: .05, f0: 1500 + k * 120, f1: 800, q: .9, d: .02, v: .7 }).scatter(.01, .07, 5, (t, i, r) => s.noise({ t, len: .008, f0: 2500 + r() * 2500, q: 3, d: .004, v: .5 })); });
step("cobble", (s, k) => { s.struck(0, 700 + k * 65, .35, .05, STONE).noise({ len: .025, f0: 2300, f1: 1500, q: 1.2, d: .01, v: .6 }).thump(0, .35, 140, .05).struck(.055, 880 + k * 50, .14, .04, STONE); });
step("wood", (s, k) => { s.struck(0, 205 + k * 14, .5, .1, WOOD).noise({ len: .02, f0: 1400, f1: 700, d: .01, v: .5 }).struck(.06, 260 + k * 11, .18, .07, WOOD); });
step("sand", (s, k) => { s.noise({ len: .11, f0: 1700 + k * 130, f1: 900, q: .6, a: .02, d: .05, v: .7 }).noise({ t: .06, len: .08, f0: 5200, f1: 3600, q: .8, a: .02, d: .03, v: .22 }); });
step("moss", (s, k) => { s.noise({ len: .08, f0: 800 + k * 60, f1: 420, q: .7, a: .01, d: .04, v: .8 }).thump(0, .35, 80, .08); });
step("water", (s, k) => { s.noise({ len: .12, f0: 1900 + k * 200, f1: 900, q: .7, a: .008, d: .05, v: .6 }).bubble(.03, 420 + k * 70, .35, .06).bubble(.08, 640 + k * 50, .25, .05); }, -31);
step("thicket", (s, k) => { s.scatter(0, .13, 9, (t, i, r) => s.noise({ t, len: .02, f0: 2600 + r() * 3800, q: 1.6, a: .004, d: .01, v: .5 + r() * .4 })).noise({ len: .14, f0: 3000 + k * 200, f1: 2100, q: .5, a: .03, d: .07, v: .5 }); }, -30);

// ---- The menu: small wooden and glass things, all from the same drawer
def("move", .09, -31, s => s.struck(0, 1180, .5, .05, WOOD));
def("choose", .28, -26, s => { s.struck(0, 880, .3, .04, WOOD).bell(.0, 81, .35, .16).bell(.055, 86, .4, .22); });
def("back", .24, -28, s => { s.struck(0, 760, .3, .04, WOOD).bell(0, 81, .3, .12).bell(.055, 74, .35, .18); });
def("deny", .26, -26, s => { s.struck(0, 230, .6, .1, WOOD).struck(.095, 205, .6, .12, WOOD).tone({ f0: 196, len: .05, v: .15, w: "reed", rel: .03 }).tone({ t: .095, f0: 185, len: .08, v: .15, w: "reed", rel: .04 }); });
def("open", .42, -27, s => { s.noise({ len: .12, f0: 900, f1: 3400, q: .8, a: .03, d: .06, v: .4 }); run(s, [74, 81], .06, .3, .3, .02); });
def("close", .36, -28, s => { s.noise({ len: .11, f0: 3000, f1: 800, q: .8, a: .02, d: .06, v: .4 }); run(s, [81, 74], .055, .25, .25); s.struck(.12, 300, .3, .06, WOOD); });
// ---- Things
def("pickup", .5, -25, s => run(s, [83, 90], .07, .4, .4));
def("item", .4, -26, s => { s.struck(0, 430, .4, .05, WOOD); run(s, [78, 81], .06, .32, .3, .02); });
def("key-item", 1.3, -23, s => { run(s, [81, 83, 88], .13, .4, .9); s.tone({ t: .26, f0: hz(69), len: .5, a: .12, rel: .4, v: .16 }).tone({ t: .26, f0: hz(76), len: .5, a: .12, rel: .4, v: .13 }); s.air(); });
def("coin", .34, -26, s => { s.struck(0, 2350, .4, .12, [1, 1.52, 2.4]).struck(.065, 2790, .4, .22, [1, 1.52, 2.4]); });
def("salve", .75, -25, s => { s.noise({ len: .3, f0: 700, f1: 1600, q: 2, a: .1, d: .2, v: .3 }); run(s, [69, 74, 78, 81], .075, .3, .5, .06); s.air(); });
def("stamina", .6, -25, s => { s.bubble(0, 300, .4).bubble(.07, 380, .4).bubble(.14, 470, .4); run(s, [76, 83], .08, .3, .3, .2); });
def("cleanse", .8, -25, s => { s.noise({ len: .5, f0: 1800, f1: 6000, q: 1.4, a: .1, d: .3, v: .3 }); run(s, [86, 93, 98], .09, .25, .5, .08); s.air(); });
// ---- Doors, thickets, meetings
def("door", .62, -26, s => { s.struck(0, 520, .3, .04, IRON).noise({ t: .01, len: .03, f0: 2200, q: 2, d: .01, v: .5 }).tone({ t: .08, f0: 150, f1: 235, len: .3, a: .06, d: .3, v: .22, w: "saw", am: [31, .9], rel: .08 }).struck(.4, 130, .4, .16, WOOD); });
def("door-shut", .5, -25, s => { s.tone({ f0: 220, f1: 150, len: .13, a: .04, v: .12, w: "saw", am: [35, .9] }).struck(.17, 105, .8, .2, WOOD).thump(.17, .6, 100, .12).noise({ t: .17, len: .04, f0: 900, q: .8, d: .02, v: .5 }).struck(.23, 610, .2, .05, IRON); });
def("rustle", .62, -26, s => { for (const [t, v] of [[0, .7], [.13, .5], [.3, 1]]) s.scatter(t, .14, 12, (u, i, r) => s.noise({ t: u, len: .025, f0: 2400 + r() * 4200, q: 1.5, a: .005, d: .012, v: v * (.4 + r() * .5) })).noise({ t, len: .16, f0: 2600, f1: 3600, q: .5, a: .04, d: .07, v: v * .5 }); }, { kinds: 3 });
def("meet", .9, -20, s => { s.noise({ len: .2, f0: 500, f1: 4200, q: .8, a: .15, d: .3, v: .5 }).tone({ t: .02, f0: hz(76), len: .07, v: .3, w: "reed" }).tone({ t: .14, f0: hz(76), len: .07, v: .3, w: "reed" }).tone({ t: .26, f0: hz(83), len: .3, v: .34, w: "reed", rel: .2, vib: [6, .2] }).tone({ t: .26, f0: hz(78), len: .3, v: .2, w: "reed", rel: .2 }).bell(.26, 95, .3, .5).thump(.26, .7, 150, .2); s.air(.18); });
def("run", .5, -26, s => { for (let i = 0; i < 5; i++) s.noise({ t: i * .075, len: .05, f0: 1500 + i * 300, f1: 900, q: .8, d: .02, v: .7 - i * .11 }).thump(i * .075, .35 - i * .05, 130 + i * 12, .05); });
def("swap", .5, -26, s => { s.noise({ len: .18, f0: 2800, f1: 600, q: 1.2, a: .03, d: .1, v: .5 }).noise({ t: .17, len: .2, f0: 600, f1: 3200, q: 1.2, a: .08, d: .12, v: .5 }).bell(.3, 81, .25, .2); });
// ---- Blows. The softest is a pat, the strongest has a crack and a ring to it
def("hit-weak", .26, -24, s => { s.thump(0, .5, 190, .09).noise({ len: .07, f0: 1300, f1: 500, q: .7, d: .03, v: .9 }); }, { kinds: 2 });
def("hit", .32, -19, s => { s.thump(0, 1, 180, .14).noise({ len: .12, f0: 2400, f1: 420, q: .6, d: .05, v: .9 }); }, { kinds: 2 });
def("hit-strong", .7, -16, s => { s.thump(0, 1.1, 230, .22).noise({ len: .05, f0: 4200, f1: 2500, q: .5, d: .02, v: 1 }).noise({ t: .02, len: .3, f0: 2600, f1: 260, q: .5, d: .11, v: .9 }).struck(.02, 620, .3, .3, IRON).thump(.09, .6, 120, .22); s.air(.2); }, { kinds: 2 });
def("faint", 1, -23, s => { s.tone({ f0: hz(74), f1: hz(62), len: .5, a: .02, d: .5, v: .4, w: "soft", vib: [7, .35], rel: .15 }).tone({ t: .1, f0: hz(69), f1: hz(55), len: .5, a: .05, d: .5, v: .2, w: "hollow", rel: .15 }).thump(.56, .6, 90, .2).noise({ t: .56, len: .15, f0: 500, f1: 200, type: "lp", d: .06, v: .6 }); });

// ---- The elements: light comes quickly and strikes at .12, heavy draws breath and strikes at .30
const ELEMENTS = {
  none(s, H, t) { s.noise({ len: t, f0: 500, f1: 2400, q: 1.3, a: t * .8, v: .35 }).thump(t, 1, H ? 160 : 190, H ? .3 : .12).noise({ t, len: H ? .3 : .1, f0: 1500, f1: 300, q: .6, d: H ? .12 : .04, v: .8 }); if (H) s.struck(t, 180, .5, .3, WOOD); },
  fire(s, H, t) { const l = H ? .8 : .28; s.noise({ len: t, f0: 300, f1: 1500, type: "lp", a: t * .8, v: .5 }).noise({ t, len: l, f0: 900, via: 2800, f1: 350, q: .5, a: .015, d: l * .45, v: 1 }).noise({ t, len: l, f0: 300, f1: 90, type: "lp", a: .01, d: l * .5, v: 1.2 }).scatter(t + .03, l * .9, H ? 26 : 9, (u, i, r) => s.noise({ t: u, len: .008, f0: 2500 + r() * 4000, q: 2, d: .004, v: 1.1 })); if (H) s.thump(t, 1.1, 130, .4); },
  water(s, H, t) { const l = H ? .7 : .22; for (let i = 0; i < (H ? 5 : 2); i++) s.bubble(i * t / 5, 260 + i * 70, .35, .06); s.noise({ t, len: l, f0: 2600, f1: 700, q: .55, a: .01, d: l * .4, v: .9 }).scatter(t, l, H ? 16 : 6, (u, i, r) => s.bubble(u, 380 + r() * 900, .4 * r() + .15, .045)); if (H) s.noise({ t: t - .12, len: .7, f0: 240, via: 700, f1: 200, type: "lp", a: .12, d: .35, v: 1.4 }).thump(t, .7, 110, .35); },
  plant(s, H, t) { const l = H ? .5 : .16; s.noise({ len: t, f0: 700, f1: 3800, q: 2, a: t * .7, v: .5 }).noise({ t, len: .05, f0: 5200, f1: 2600, q: .8, d: .018, v: 1 }).struck(t, H ? 210 : 330, .55, H ? .25 : .1, WOOD).scatter(t + .02, l, H ? 22 : 8, (u, i, r) => s.noise({ t: u, len: .02, f0: 2600 + r() * 3600, q: 1.8, a: .003, d: .009, v: .7 })); if (H) s.struck(t + .1, 170, .5, .25, WOOD).struck(t + .2, 260, .4, .2, WOOD).thump(t, .8, 120, .25); },
  wind(s, H, t) { const l = H ? .75 : .26; s.noise({ len: t, f0: 500, f1: 2600, q: 2.6, a: t, v: .8, rel: .02 }).noise({ t, len: l, f0: 2600, f1: 600, q: 2, a: .004, d: l * .35, v: 1.1 }).noise({ t: t * .5, len: l, f0: 1100, via: 4200, f1: 1300, q: 6, a: t * .7, d: l * .5, v: .7 }); if (H) s.noise({ t, len: l, f0: 350, via: 900, f1: 260, q: 1.4, a: .02, d: .3, v: 1.3 }).thump(t, .7, 150, .2).noise({ t: t + .24, len: .3, f0: 1500, via: 4600, f1: 1600, q: 5, a: .1, d: .12, v: .35 }); },
  earth(s, H, t) { s.scatter(0, t, H ? 10 : 3, (u, i, r) => s.struck(u, 300 + r() * 380, .22, .04, STONE)).thump(t, 1.2, H ? 105 : 140, H ? .45 : .16).struck(t, H ? 240 : 380, .5, .14, STONE).noise({ t, len: H ? .6 : .14, f0: 900, f1: 160, type: "lp", d: H ? .2 : .06, v: 1.3 }).scatter(t + .04, H ? .55 : .12, H ? 16 : 4, (u, i, r) => s.struck(u, 350 + r() * 750, .3 * r() + .08, .05, STONE)); if (H) s.thump(t + .13, .9, 85, .4); },
  ice(s, H, t) { s.noise({ len: t, f0: 3000, f1: 7500, q: 3, a: t * .8, v: .3 }).struck(t, 1870, .4, H ? .5 : .2, GLASS).noise({ t, len: .05, f0: 6500, f1: 4200, q: .8, d: .02, v: .8 }).scatter(t + .01, H ? .5 : .14, H ? 14 : 5, (u, i, r) => s.struck(u, 2100 + r() * 2800, .22, .12, GLASS)); if (H) s.struck(t, 930, .5, .6, GLASS).thump(t, .8, 150, .2).noise({ t, len: .3, f0: 5200, f1: 2200, q: .6, d: .1, v: .6 }); },
  shadow(s, H, t) { const l = H ? .8 : .28; s.noise({ len: t, f0: 200, f1: 900, type: "lp", a: t, v: .8, rel: .01 }).tone({ t, f0: 210, f1: 88, len: l, a: .012, d: l * .5, v: .7, w: "hollow", vib: [9, .4], rel: .08 }).tone({ t, f0: 222, f1: 83, len: l, a: .02, d: l * .5, v: .55, w: "hollow", rel: .08 }).noise({ t, len: l, f0: 1300, f1: 260, q: 1.6, a: .02, d: l * .35, v: .7 }); if (H) s.tone({ t: t + .2, f0: 330, f1: 120, len: .45, a: .06, d: .3, v: .4, w: "hollow", vib: [6, .6] }); },
  light(s, H, t) { s.noise({ len: t, f0: 2000, f1: 6500, q: 4, a: t * .8, v: .35 }); run(s, H ? [74, 81, 86, 90, 93, 98] : [81, 88, 93], .028, .4, H ? .7 : .3, t); s.noise({ t, len: H ? .5 : .15, f0: 7000, f1: 4500, q: .8, d: H ? .2 : .06, v: .35 }); if (H) for (const m of [62, 69, 78]) s.tone({ t, f0: hz(m), len: .35, a: .01, d: .3, v: .3, rel: .2 }); },
  storm(s, H, t) { s.tone({ len: t, f0: 900, f1: 2100, v: .12, w: "saw", am: [60, 1], a: t * .8 }); const l = H ? .24 : .13; for (let i = 0; i < (H ? 9 : 5); i++) s.tone({ t: t + i * l / 9, f0: 500 + s.r() * 1500, f1: 160 + s.r() * 300, len: .025, a: .001, v: .45, w: "saw", rel: .01 }); s.noise({ t, len: .05, f0: 6000, f1: 2500, q: .4, a: .001, d: .02, v: 1 }); if (H) s.noise({ t: t + .05, len: .8, f0: 900, f1: 110, type: "lp", a: .02, d: .28, v: 2 }).thump(t + .03, 1, 95, .45).scatter(t + .1, .4, 9, (u, i, r) => s.noise({ t: u, len: .05, f0: 300 + r() * 500, type: "lp", d: .03, v: 1.4 })); },
  metal(s, H, t) { s.noise({ len: t, f0: 2500, f1: 4800, q: 5, a: t * .8, v: .4 }).struck(t, H ? 318 : 540, .7, H ? .9 : .35, IRON).struck(t + .004, H ? 377 : 655, .4, H ? .7 : .25, IRON).noise({ t, len: .03, f0: 4500, q: .7, d: .012, v: .9 }); if (H) s.thump(t, .9, 140, .3).struck(t + .12, 477, .35, .6, IRON); },
  venom(s, H, t) { const l = H ? .75 : .26; s.tone({ len: t, f0: 160, f1: 260, a: .02, v: .3, w: "reed", am: [24, .8] }).tone({ t, f0: 310, f1: 120, len: l, a: .01, d: l * .5, v: .5, w: "reed", am: [H ? 17 : 23, .9], vib: [11, 1.4], rel: .06 }).noise({ t, len: l, f0: 3400, f1: 1500, q: 1.1, a: .01, d: l * .35, v: .5 }).scatter(t, l, H ? 14 : 5, (u, i, r) => s.bubble(u, 200 + r() * 420, .42 * (1 - (u - t) / l * .7), .07)).noise({ t, len: .06, f0: 1500, f1: 600, q: .7, a: .002, d: .025, v: H ? 1.3 : .7 }); if (H) s.thump(t, 1, 170, .25).noise({ t: t + .1, len: .6, f0: 5200, f1: 3300, q: 1.2, a: .1, d: .3, v: .4 }); },
  mind(s, H, t) { const l = H ? .8 : .28; s.tone({ len: t, f0: hz(74), f1: hz(86), a: t * .7, v: .25, w: "sine" }).tone({ t, f0: hz(93), f1: hz(H ? 74 : 84), len: l, a: .01, d: l * .6, v: .4, w: "sine", vib: [H ? 8 : 13, .8], rel: .06 }).tone({ t, f0: hz(93.35), f1: hz(H ? 67 : 80), len: l, a: .01, d: l * .6, v: .32, w: "sine", vib: [6, .7], rel: .06 }).noise({ t, len: .06, f0: 1800, f1: 900, q: 1, d: .03, v: .6 }); if (H) for (let i = 0; i < 4; i++) s.tone({ t: t + .1 + i * .12, f0: hz(86 - i * 3), len: .08, a: .02, v: .22, w: "sine", rel: .06 }); },
};
for (const [e, make] of Object.entries(ELEMENTS)) { def(e + "-light", .52, -21, s => { make(s, 0, .12); }); def(e + "-heavy", 1.35, -17, s => { make(s, 1, .3); s.air(.16); }); }
// ---- Support
def("cast", .7, -25, s => { s.noise({ len: .4, f0: 500, f1: 3000, q: 1.6, a: .2, d: .3, v: .4 }).tone({ f0: hz(62), f1: hz(74), len: .35, a: .08, rel: .2, v: .3 }).bell(.34, 86, .25, .3); });
def("heal", 1.1, -24, s => { run(s, [74, 78, 81, 86], .09, .34, .7); for (const m of [62, 69]) s.tone({ t: .05, f0: hz(m), len: .5, a: .15, rel: .35, v: .18 }); s.air(); });
def("boost", .6, -23, s => { [62, 66, 69, 74].forEach((m, i) => s.tone({ t: i * .06, f0: hz(m), f1: hz(m + .6), len: .07, a: .008, rel: .05, v: .35, w: "reed" })); s.bell(.24, 90, .3, .3); });
def("drop", .6, -23, s => [69, 66, 62, 57].forEach((m, i) => s.tone({ t: i * .07, f0: hz(m), f1: hz(m - 1), len: .08, a: .008, rel: .06, v: .35, w: "reed" })));
def("guard", .6, -23, s => { s.struck(0, 392, .5, .3, IRON).bell(.015, 74, .3, .4).thump(0, .5, 150, .1); });
// ---- Conditions
def("scorched", .6, -24, s => s.noise({ len: .45, f0: 1500, f1: 5500, q: 1, a: .02, d: .2, v: .6 }).scatter(0, .4, 14, (u, i, r) => s.noise({ t: u, len: .008, f0: 2500 + r() * 3500, q: 2, d: .004, v: 1 })).tone({ f0: 300, f1: 420, len: .2, d: .1, v: .3, w: "reed" }));
def("blighted", .7, -24, s => { for (const [t, f] of [[0, 330], [.16, 277], [.32, 220]]) s.tone({ t, f0: f, f1: f * .8, len: .13, a: .01, v: .3, w: "reed", am: [28, .8], rel: .04 }).bubble(t + .06, 240, .4, .08); });
def("chilled", .7, -25, s => { run(s, [93, 92, 88], .1, .26, .35); s.noise({ len: .5, f0: 6000, f1: 3500, q: 2, a: .1, d: .25, v: .25 }); });
def("frozen", .9, -21, s => { s.scatter(0, .22, 10, (u, i, r) => s.struck(u, 1700 + r() * 2300, .25, .08, GLASS)).struck(.26, 740, .6, .5, GLASS).thump(.26, .7, 170, .1).noise({ t: .26, len: .06, f0: 5000, q: .8, d: .025, v: .7 }); });
def("dazed", .9, -24, s => { for (let i = 0; i < 6; i++) s.bell(i * .11, [86, 90, 87, 91, 86, 90][i], .25, .16); s.tone({ f0: 520, f1: 390, len: .7, a: .05, rel: .1, v: .2, w: "sine", vib: [4.5, 1.2] }); });
def("weary", .8, -25, s => s.tone({ f0: hz(62), f1: hz(55), len: .55, a: .1, rel: .2, v: .35, w: "hollow", vib: [3, .3] }).noise({ t: .05, len: .5, f0: 900, f1: 400, q: 1, a: .15, d: .3, v: .4 }));
def("rooted", .7, -23, s => { for (let i = 0; i < 4; i++) s.struck(i * .085, 160 + i * 22, .5, .09, WOOD).noise({ t: i * .085, len: .06, f0: 900 + i * 200, q: 3, d: .03, v: .6 }); s.thump(.34, .7, 90, .2); });
def("fading", 1.1, -25, s => { for (let i = 0; i < 4; i++) s.bell(i * .19, 78 - i * 2, .4 - i * .085, .3); s.tone({ f0: 185, f1: 139, len: .8, a: .2, rel: .2, v: .15, w: "hollow" }); });
def("alone", .9, -25, s => { s.tone({ f0: hz(76), len: .2, a: .03, rel: .1, v: .3, w: "hollow" }).tone({ t: .3, f0: hz(71), len: .3, a: .04, rel: .2, v: .25, w: "hollow", vib: [5, .2] }); s.air(.35, .19, .27); });
def("mending", .9, -25, s => { run(s, [78, 81, 85], .12, .28, .5); s.tone({ f0: hz(66), len: .5, a: .15, rel: .2, v: .2 }); });
def("veiled", .8, -25, s => { s.noise({ len: .6, f0: 5500, f1: 1200, q: 2.5, a: .15, d: .4, v: .45 }); run(s, [90, 85, 81], .1, .16, .3, .1); });
def("sheltered", .7, -23, s => { s.struck(0, 262, .5, .35, IRON).tone({ f0: hz(62), len: .35, a: .05, rel: .2, v: .3 }).tone({ f0: hz(69), len: .35, a: .05, rel: .2, v: .22 }).bell(.1, 86, .2, .4); });
def("eager", .55, -24, s => { for (const [t, m] of [[0, 81], [.07, 81], [.14, 88]]) s.tone({ t, f0: hz(m), f1: hz(m + 1), len: .04, a: .004, rel: .04, v: .3, w: "pulse" }); s.bell(.14, 93, .25, .3); });
def("unmoored", .8, -24, s => { s.tone({ f0: hz(74), f1: hz(81), len: .6, a: .05, rel: .12, v: .35, w: "sine", vib: [2.6, 2.4] }).tone({ f0: hz(69), f1: hz(62), len: .6, a: .05, rel: .12, v: .25, w: "sine", vib: [3.4, 2.2] }); });

// ---- The lantern: a flick of paper and a rising whirl; folds springing open; three shivers, each a step higher and less sure; then a gust, or a warm chord that settles
def("lantern-throw", .62, -24, s => s.noise({ len: .06, f0: 4500, f1: 2500, q: .7, d: .03, v: .9 }).tone({ t: .02, f0: hz(57), f1: hz(76), len: .34, a: .05, rel: .15, v: .35, am: [19, .5] }).noise({ t: .04, len: .45, f0: 700, f1: 3800, q: 1.6, a: .15, d: .25, v: .45 }));
def("lantern-open", 1.1, -24, s => { for (let i = 0; i < 4; i++) s.noise({ t: i * .045, len: .03, f0: 3000 + i * 900, q: .9, d: .014, v: .9 }); s.bell(.17, 74, .34, .6).bell(.25, 81, .32, .7).noise({ t: .2, len: .7, f0: 700, f1: 4200, q: 1.4, a: .2, d: .35, v: .28 }); s.air(); });
def("lantern-bright", 1.5, -20, s => { s.noise({ len: .06, f0: 4500, f1: 2500, q: .7, d: .03, v: .8 }); run(s, [74, 81, 86, 90, 93, 98], .075, .36, .9, .05); s.tone({ t: .05, f0: hz(62), f1: hz(74), len: .4, a: .05, rel: .5, v: .25 }); s.air(); });
for (const k of [0, 1, 2]) def("shiver-" + (k + 1), .75, -24 + k, s => { const n = 64 + k * 2.5; s.noise({ len: .04, f0: 2800, d: .02, v: .5 }).bell(0, n + 12, .4, .35).tone({ t: .02, f0: hz(n), f1: hz(n - 1.5), len: .1 + k * .06, a: .02, rel: .14, v: .3 }).bell(.21, n + 11, .3, .3); if (k) s.tone({ t: .1, f0: hz(n - 11.9 + k), len: .2 + k * .1, a: .08, rel: .15, v: .12 + k * .05, w: "reed", am: [14, .4] }); if (k === 2) s.thump(.46, .55, 85, .12).thump(.6, .42, 85, .12); });
def("lantern-lit", 2, -20, s => { run(s, [62, 69, 74, 78, 81], .075, .38, 1.1); s.bell(.55, 83, .3, .5).bell(.55 + .12, 86, .42, 1.2).bell(.55 + .12, 90, .26, 1.1); for (const [m, t] of [[50, .1], [57, .1], [66, .4]]) s.tone({ t, f0: hz(m), len: .8, a: .2, rel: .6, v: .17 }); s.air(); });
def("lantern-out", 1.1, -20, s => { s.noise({ len: .09, f0: 5000, f1: 2600, q: .5, d: .04, v: 1 }).noise({ t: .03, len: .6, f0: 2600, f1: 350, q: .7, a: .02, d: .25, v: .8 }).bell(0, 78, .3, .3).bell(.07, 73, .3, .3).bell(.15, 66, .32, .5).tone({ t: .05, f0: hz(60), f1: hz(50), len: .25, a: .01, rel: .2, v: .3 }); });
// ---- Lamps. One lamp's blink is one bell: short, or three times as long
def("lamp", .55, -23, s => s.bell(0, 81, .5, .4).tone({ f0: hz(69), len: .1, a: .01, rel: .2, v: .12 }));
def("lamp-long", 1.9, -23, s => { s.bell(0, 88, .5, 1.5).bell(.0, 76, .2, 1.2).tone({ f0: hz(76), len: .5, a: .03, rel: .9, v: .12 }); s.air(.2); });
def("lamp-light", 1.5, -23, s => { s.noise({ len: .05, f0: 3500, q: 2, d: .02, v: .7 }).noise({ t: .06, len: .4, f0: 400, f1: 1800, q: .8, a: .08, d: .2, v: .7 }); run(s, [69, 74, 78], .1, .32, .8, .14); for (const m of [50, 57]) s.tone({ t: .15, f0: hz(m), len: .5, a: .2, rel: .5, v: .16 }); s.air(); });
// ---- The good moments, all in the road's own key
def("rest", 1.8, -24, s => { run(s, [79, 76, 74, 67], .19, .34, .8); s.tone({ t: .3, f0: hz(55), len: .7, a: .3, rel: .6, v: .16 }); s.air(.3, .17, .29); });
def("save", .9, -25, s => { s.noise({ len: .09, f0: 2600, f1: 3800, q: 1.6, a: .02, d: .05, v: .5 }).noise({ t: .1, len: .12, f0: 2300, f1: 3500, q: 1.6, a: .02, d: .06, v: .5 }).struck(.27, 300, .5, .08, WOOD).bell(.3, 81, .3, .5); });
def("quest", 1.2, -23, s => { s.bell(0, 74, .36, .35).bell(.12, 76, .36, .35).bell(.24, 81, .42, .8).tone({ t: .24, f0: hz(62), len: .3, a: .06, rel: .4, v: .16 }); s.air(); });
def("quest-done", 1.7, -21, s => { run(s, [74, 76, 81], .11, .36, .5); s.bell(.42, 86, .42, 1).bell(.42, 90, .26, 1); for (const m of [50, 62, 66]) s.tone({ t: .42, f0: hz(m), len: .4, a: .02, rel: .5, v: .17, w: "reed" }); s.air(); });
def("xp", .12, -31, s => s.bell(0, 86, .4, .07));
def("level-up", 1.4, -21, s => { run(s, [74, 78, 81, 86], .08, .38, .7); [62, 66, 69].forEach(m => s.tone({ t: .32, f0: hz(m), len: .3, a: .015, rel: .4, v: .2, w: "reed" })); s.bell(.32, 93, .22, .8); s.air(); });
def("new-skill", 1.2, -22, s => { s.noise({ len: .3, f0: 1000, f1: 5200, q: 2.4, a: .15, d: .2, v: .4 }); run(s, [81, 79, 81, 88], .09, .36, .6, .08); s.air(); });
def("grow", 2.3, -20, s => { run(s, [62, 66, 69, 73, 74, 78, 81, 85, 86, 90, 93, 98], .085, .28, .8); s.noise({ len: 1, f0: 400, f1: 6000, q: 1.6, a: .8, d: 0, v: .22, rel: .2 }); for (const m of [50, 57, 66, 69]) s.tone({ t: 1.02, f0: hz(m), len: .5, a: .03, rel: .6, v: .2, w: "soft" }); s.bell(1.02, 86, .4, 1).bell(1.02, 93, .25, 1); s.air(); });
def("win", 1.8, -20, s => { for (const [t, m, l] of [[0, 69, .1], [.13, 71, .1], [.26, 76, .28], [.62, 73, .1], [.75, 74, .5]]) s.tone({ t, f0: hz(m), len: l, a: .01, rel: .12, v: .3, w: "pulse" }).bell(t, m + 12, .3, .6); for (const m of [62, 66, 69]) s.tone({ t: .75, f0: hz(m), len: .4, a: .02, rel: .4, v: .16, w: "reed" }); s.thump(0, .5, 130, .12).thump(.26, .5, 130, .12).thump(.75, .7, 120, .2); s.air(); });
def("lose", 1.4, -23, s => { for (const [t, m] of [[0, 62], [.3, 59], [.6, 55]]) s.tone({ t, f0: hz(m), f1: hz(m - .5), len: .24, a: .03, rel: .25, v: .35, w: "reed" }).bell(t, m + 12, .18, .5); s.air(); });

// ---- Talk: a small mouth sound. Each person has a pitch, a voice, and how much it wanders: [midi, wave, length, wander]
const FOLK = {
  tallow: [79, "glass", .055, 4], etta: [73, "pulse", .036, 5], hodge: [50, "reed", .06, 3], maud: [61, "reed", .05, 2], silas: [47, "hollow", .075, 2], olwen: [66, "soft", .055, 3], pace: [55, "saw", .045, 1], orla: [69, "sine", .08, 2],
  fitch: [57, "hollow", .045, 5], dot: [80, "pulse", .038, 5], corin: [59, "soft", .05, 3], marsh: [52, "soft", .062, 3], posy: [76, "soft", .042, 5], pip: [83, "tri", .036, 6], tam: [71, "tri", .045, 4], wenna: [64, "tri", .055, 3], cat: [81, "reed", .11, 7], dog: [54, "saw", .06, 4], keeper: [68, "tri", .045, 3], "": [72, "sine", .03, 1],
};
export const PEOPLE = Object.keys(FOLK).filter(Boolean);
function talk(who) { const h = hash(who), [m, w, len, wander] = FOLK[who] || [50 + h % 32, ["soft", "reed", "tri", "hollow"][h >> 6 & 3], .042 + (h >> 9 & 7) * .004, 2 + (h >> 12 & 3)]; return { len: len + .05, level: -29, kinds: 5, make: (s, k) => { const n = m + [0, .5, -.35, .8, -.6][k] * wander; s.tone({ f0: hz(n), f1: hz(n + [1, -1.5, .5, -2, 1.2][k]), len, a: .006, rel: .03, v: .5, w }).noise({ len: .012, f0: Math.min(5000, hz(n) * 5), q: 1.5, d: .005, v: .12 }); } }; }

export const EFFECTS = F;
export const ELEMENT_NAMES = Object.keys(ELEMENTS);
/** Finds a sound by its plain name: one of the list above, "talk-somebody", or "kith-12". Null when there is none. */
export function effect(name) { return F[name] || (name.startsWith("talk-") ? talk(name.slice(5)) : name.startsWith("kith-") ? kithSound(+name.slice(5)) : null); }
/** Paints version k of a sound and sets its level. Returns samples. */
export function paint(name, k, sr) {
  const f = effect(name); if (!f) return null; const s = new Sheet(f.len, sr, hash(name) + k * 101); f.make(s, k); const o = tail(s.o, Math.round(sr * .012));
  let mean = 0; for (const v of o) mean += v; mean /= o.length; let g = db(f.level - loudest(o, sr, Math.min(.1, f.len))); const p = peak(o); if (p * g > .8) g = .8 / p; for (let i = 0; i < o.length; i++) o[i] *= g; return o;
}
