// Kithlight's music, written out. All of it grows from one signal: two short, one long ("are you there?").
// Melodies: "d5:1 e5:1 a5:4" is note:length in eighths, "-" a rest, "|" a bar line. Chords: one bar each, two in a bar share it.
// The signal's three notes (the fifth, the sixth, and the second above) never settle. Only the title, a new friend and the lamp give it an answer.

// ---- Bidewell: a tune in three, by someone who meant to leave in the morning. Verse, verse, the wistful part, bells across the square, verse.
const T = {
  a1: "d5:1 e5:1 a5:4 | g5:2 e5:2 d5:2 | c5:1 d5:1 g5:4 | f#5:3 e5:1 d5:2 | d5:1 e5:1 b5:4 | a5:2 f#5:2 d5:2 | e5:1 f#5:1 g5:3 e5:1 | d5:4 -:2",
  a2: "d5:1 e5:1 a5:4 | g5:1 a5:1 g5:1 e5:1 d5:2 | c5:1 d5:1 g5:3 a5:1 | f#5:4 d5:2 | e5:1 f#5:1 b5:4 | a5:2 g5:2 e5:2 | c5:1 e5:1 g5:1 f#5:2 a5:1 | g5:6",
  b: "b4:1 b4:1 e5:3 f#5:1 | d5:3 b4:1 a4:2 | g4:1 a4:1 e5:4 | d5:4 b4:2 | a4:1 b4:1 c5:3 e5:1 | b4:3 g4:1 e4:2 | a4:1 c5:1 f5:4 | e5:3 d5:3",
  c: "g5:1 a5:1 d6:4 | -:2 b5:2 g5:2 | e5:1 g5:1 c6:4 | -:2 b5:2 d5:2 | g5:1 a5:1 e6:4 | d#6:3 d6:1 c6:2 | b5:1 d6:1 b5:2 g5:2 | a5:4 -:2",
  a3: "d5:1 e5:1 a5:3 b5:1 | g5:2 e5:2 d5:2 | c5:1 d5:1 g5:4 | f#5:1 g5:1 f#5:1 e5:1 d5:2 | d5:1 e5:1 b5:4 | d6:2 a5:2 f#5:2 | e5:1 f#5:1 g5:1 a5:1 b5:2 | a5:3 f#5:3",
  A1: "G | Em7 | Cmaj7 | D | G/B | Bm7 | C | Dsus", A2: "G | Em7 | Cmaj7 | D | Em | A7 | Am7 D7 | G", B: "Em | Bm7 | C | G/B | Am7 | Em | F | Dsus D", C: "C | G/B | Am7 | G | C | Cm6 | G/D | D7", A3: "G | Em7 | Cmaj7 | D | G/B | Bm7 | C | Dsus D",
};
const town = { kin: "town", key: "g", scale: "major", beats: 3, loopFrom: 4 };
const TOWN = { ...town, name: "town", bpm: 96, echo: [.47, .3], sections: [
  { chords: "G | Cadd9 | G | Cadd9", harp: "0.2131", bass: "R.....", lead: ["bell", "-:6 | -:6 | d5:1 e5:1 a5:4 | -:6", .5] },
  { chords: T.A1, lead: ["pluck/bell", T.a1, .9], harp: "0.2.1.", bass: "R...5.", drums: { shake: "..2.2.", block: "" } },
  { chords: T.A2, lead: ["pluck", T.a2, .95], under: ["reed", .3], harp: "0.2131", bass: "R...5.", drums: { shake: "..2.2.", kick: "4....." } },
  { chords: T.B, lead: ["reed", T.b, .8], harp: "012321", harpUp: 1, pad: .32, bass: "R..5..", drums: { shake: "..1.1." } },
  { chords: T.C, lead: ["bell/pluck", T.c, .75], harp: "0..2..", pad: .4, bass: "R.....", drums: { block: "....2." } },
  { chords: T.A3, lead: ["pluck", T.a3, 1], twin: ["bell", 12, .22], under: ["reed", .45], harp: "0.2131", bass: "R..35.", drums: { shake: "1.2.2.", kick: "4.....", brush: "....2." } },
  { chords: "G | Cadd9 | G | D7sus", lead: ["reed/bell", "d5:1 e5:1 a5:4 | -:6 | d5:1 e5:1 g5:4 | -:6", .55], harp: "0.2131", bass: "R....." },
] };
const TOWN_NIGHT = { ...town, name: "town-night", bpm: 66, echo: [.68, .42], sections: [
  { chords: "G | Cadd9 | G | Cadd9", harp: "0..2..", lead: ["bell", "-:6 | -:6 | d5:1 e5:1 a5:4 | -:6", .45] },
  { chords: T.A1, lead: ["bell/pluck", T.a1, .62], harp: "0..2..", bass: "R....." },
  { chords: T.A2, lead: ["pluck/bell", T.a2, .7], pad: .34, harp: "0...2.", bass: "R....." },
  { chords: T.B, lead: ["reed", T.b, .6], pad: .34, harp: "0..2..", bass: "R....." },
  { chords: T.C, lead: ["bell", T.c, .55], pad: .42, bass: "R....." },
  { chords: T.A3, lead: ["pluck", T.a3, .75], under: ["reed", .26], pad: .25, harp: "0..2..", bass: "R....." },
  { chords: "G | Cadd9 | G | D7sus", lead: ["bell", "d5:1 e5:1 a5:4 | -:6 | d5:1 e5:1 g5:4 | -:6", .42], harp: "0..2.." },
] };
// Indoors the same tune, near and small, as if somebody hums it over the washing-up
const INSIDE = { ...town, name: "inside", bpm: 82, echo: [.3, .14], sections: [
  { chords: "G | Cadd9 | G | Cadd9", harp: "0.2.1.", lead: ["pluck", "-:6 | -:6 | d5:1 e5:1 a5:4 | -:6", .5] },
  { chords: T.A1, lead: ["reed/pluck", T.a1, .6, -12], harp: "0.2.1.", harpUp: 1, bass: "R....." },
  { chords: T.A2, lead: ["pluck/reed", T.a2, .75], harp: "0.2.1.", bass: "R...5." },
  { chords: T.B, lead: ["reed", T.b, .62], harp: "0.2.1.", harpUp: 1, bass: "R....." },
  { chords: T.C, lead: ["bell", T.c, .5, -12], harp: "0..2..", harpUp: 1, bass: "R....." },
  { chords: T.A3, lead: ["pluck", T.a3, .78], under: ["reed", .3], harp: "0.2.1.", bass: "R...5." },
  { chords: "G | Cadd9 | G | D7sus", harp: "0.2.1.", bass: "R....." },
] };

// ---- The Dawdle: an hour's walk that nobody has done in one. The tune sets off, and every other bar it stops to look at something. In the middle it sits down by the fire.
const R = {
  a1: "a4:1 d5:1 f#5:3 e5:1 d5:2 | b4:1 d5:1 a4:4 -:2 | b4:1 d5:1 g5:3 f#5:1 e5:2 | a4:1 b4:1 e5:4 -:2 | d5:1 e5:1 f#5:3 a5:1 f#5:2 | e5:1 c#5:1 a4:4 -:2 | b4:1 c#5:1 d5:2 e5:2 f#5:2 | e5:6 -:2",
  a2: "a4:1 d5:1 f#5:3 g5:1 a5:2 | f#5:1 d5:1 b4:4 -:2 | b4:1 d5:1 g5:3 f#5:1 e5:2 | a4:1 b4:1 e5:4 -:2 | d5:1 e5:1 f#5:3 b5:1 a5:2 | g5:1 e5:1 c5:4 g4:2 | b4:1 d5:1 g5:2 f#5:1 e5:1 c#5:2 | d5:6 -:2",
  b: "b4:2 d5:1 g5:3 f#5:2 | e5:1 e5:1 a5:4 g5:2 | f#5:3 e5:1 c#5:4 | d5:1 c#5:1 d5:2 b4:4 | g4:1 b4:1 e5:4 g5:2 | f#5:1 e5:1 c#5:4 -:2 | e5:1 g5:1 c6:4 b5:2 | a5:4 g5:2 e5:2",
  s: "a5:1 b5:1 e6:6 | -:4 d6:2 b5:2 | a5:1 b5:1 f#6:6 | -:4 e6:2 d6:2 | b5:1 d6:1 a5:6 | -:4 b5:2 a5:2 | g5:1 b5:1 e6:6 | d6:4 b5:4",
  A1: "D | Bm7 | G | A7sus | Bm | F#m | G | A", A2: "D | Bm7 | G | A7sus | Bm | C | G A | D", B: "G | A/G | F#m7 | Bm7 | Em7 | A7 | Cadd9 | A7sus", S: "Dadd9 | G/D | Dadd9 | G/D | Bm7 | Gmaj7 | Em7 | A7sus",
};
const walk = { kin: "road", key: "d", scale: "major", beats: 4, loopFrom: 4 };
const ROAD = { ...walk, name: "road", bpm: 104, swing: .16, echo: [.43, .28], sections: [
  { chords: "D | G/D | D | A7sus", harp: "0.2.1.3.", bass: "R...5...", drums: { block: "..2...2.", kick: "4......." }, lead: ["reed", "-:8 | -:8 | a4:1 b4:1 e5:6 | -:8", .5] },
  { chords: R.A1, lead: ["pluck/reed", R.a1, .95], harp: "0.2.1.3.", bass: "R...5.3.", drums: { block: "..2...2.", kick: "4...3...", shake: ".1.2.1.2" } },
  { chords: R.A2, lead: ["reed/pluck", R.a2, .8], under: ["pluck", .35], harp: "0.2.1.3.", bass: "R...5.3.", drums: { brush: "..2...3.", kick: "4...3...", shake: ".1.2.1.2" } },
  { chords: R.B, lead: ["reed", R.b, .82], harp: "01232123", pad: .26, bass: "R..R5...", drums: { shake: "2.1.2.1.", kick: "3......." } },
  { chords: R.S, lead: ["bell", R.s, .68], harp: "0...2...", pad: .42, bass: "R......." },
  { chords: R.A1, lead: ["pluck/bell", R.a1, 1], twin: ["reed", 0, .3], harp: "0.2.1.3.", bass: "R...5.3.", drums: { block: "..2...2.", kick: "4...3...", shake: ".1.2.1.2", brush: "......2." } },
  { chords: "D | G/D | D | A7sus", harp: "0.2.1.3.", bass: "R...5...", drums: { block: "..2...2.", kick: "4......." }, lead: ["reed/bell", "a5:1 f#5:1 d5:6 | -:8 | a4:1 b4:1 e5:6 | -:8", .5] },
] };
const ROAD_NIGHT = { ...walk, name: "road-night", bpm: 80, echo: [.56, .42], sections: [
  { chords: "D | G/D | D | A7sus", harp: "0...2...", bass: "R.......", lead: ["reed", "-:8 | -:8 | a4:1 b4:1 e5:6 | -:8", .42] },
  { chords: R.A1, lead: ["pluck/bell", R.a1, .72], harp: "0...2.1.", bass: "R......." },
  { chords: R.A2, lead: ["reed", R.a2, .55], pad: .28, harp: "0...2...", bass: "R...5..." },
  { chords: R.B, lead: ["pluck/reed", R.b, .6], harp: "0.2.1.2.", pad: .3, bass: "R......." },
  { chords: R.S, lead: ["bell", R.s, .55], harp: "0...2...", pad: .42, bass: "R......." },
  { chords: R.A1, lead: ["pluck", R.a1, .75], twin: ["bell", 12, .14], harp: "0...2.1.", bass: "R...5..." },
  { chords: "D | G/D | D | A7sus", harp: "0...2...", bass: "R......." },
] };

// ---- The title: the signal asked, a long tune for the road, and at the very end the answer
const TITLE = { name: "title", kin: "title", key: "d", scale: "major", beats: 3, bpm: 74, loopFrom: 4, echo: [.6, .4], sections: [
  { chords: "Dadd9 | Dadd9 | Gmaj7 | A7sus", pad: .4, lead: ["bell", "a5:1 b5:1 e6:4 | -:6 | a5:1 b5:1 e6:4 | -:6", .6], bass: "R....." },
  { chords: "D | Bm7 | G | A7sus | D/F# | G | Em7 | A", lead: ["pluck", "a4:1 b4:1 e5:4 | d5:3 b4:1 a4:2 | b4:1 d5:1 g5:4 | e5:3 d5:1 e5:2 | a4:1 b4:1 f#5:4 | e5:2 d5:2 b4:2 | g4:1 b4:1 e5:4 | c#5:2 a4:4", .95], harp: "0.2.1.", bass: "R....." },
  { chords: "D | Bm7 | G | A7sus | D/F# | Bm | G Gm | D", lead: ["reed/pluck", "a4:1 b4:1 e5:4 | f#5:1 e5:1 d5:2 b4:2 | b4:1 d5:1 g5:4 | a5:3 g5:1 e5:2 | a4:1 b4:1 f#5:4 | a5:2 f#5:2 d5:2 | b4:3 a#4:3 | a4:6", .78], under: ["pluck", .3], harp: "0.2131", pad: .22, bass: "R...5." },
  { chords: "Bm | F#m | G | D/F# | Em | Bm | C | A7sus A", lead: ["reed", "f#5:1 f#5:1 b5:4 | a5:3 f#5:1 c#5:2 | d5:1 e5:1 b4:4 | a4:6 | g4:1 b4:1 e5:3 f#5:1 | d5:4 b4:2 | c5:1 e5:1 g5:4 | e5:6", .85], harp: "012321", pad: .3, bass: "R..5..", drums: { shake: "..1.1." } },
  { chords: "D | Bm7 | G | A7sus | D/F# | Bm | Em7 A | D", lead: ["pluck", "a4:1 b4:1 e5:4 | f#5:1 e5:1 d5:2 b4:2 | b4:1 d5:1 g5:4 | a5:3 g5:1 e5:2 | a4:1 b4:1 f#5:4 | a5:2 f#5:2 d5:2 | e5:1 g5:1 b5:1 a5:1 c#5:1 e5:1 | d5:6", 1], twin: ["bell", 12, .3], under: ["reed", .4], harp: "0.2131", pad: .22, bass: "R..35.", drums: { shake: "..2.2.", kick: "3....." } },
] };

// ---- Wild kith: quick on its feet, more excited than cross. Everybody drums the signal.
const W = {
  a1: "e5:1 e5:1 b5:3 a5:1 f#5:2 | g5:1 f#5:1 e5:4 -:2 | e5:1 e5:1 c#6:3 b5:1 a5:2 | b5:1 a5:1 e5:4 -:2 | g5:1 g5:1 e6:3 d6:1 b5:2 | a5:1 b5:1 f#5:4 a5:2 | g5:2 f#5:1 g5:1 b5:2 e5:2 | f#5:1 f#5:1 b5:4 -:2",
  a2: "e5:1 e5:1 b5:3 a5:1 f#5:2 | g5:1 a5:1 b5:4 -:2 | e5:1 e5:1 c#6:3 b5:1 a5:2 | g5:1 a5:1 e5:4 -:2 | c6:1 b5:1 a5:2 e5:2 a5:2 | f#5:1 g5:1 a5:2 d6:4 | b5:1 b5:1 d6:3 b5:1 g5:2 | a5:2 f#5:2 d#5:4",
  b: "g5:4 b5:2 d6:2 | a5:6 f#5:2 | e5:2 g5:2 c6:4 | b5:6 -:2 | c6:3 b5:1 a5:2 e5:2 | g5:6 b5:2 | a5:3 g5:1 f#5:2 e5:2 | d#5:2 f#5:2 b5:4",
  c: "e5:1 g5:1 b5:2 -:4 | d5:1 f#5:1 a5:2 -:4 | c5:1 e5:1 g5:2 -:4 | d5:1 f#5:1 a5:1 b5:1 a5:2 f#5:2 | e5:1 g5:1 b5:2 e6:4 | d6:1 d6:1 a5:4 f#5:2 | c6:1 c6:1 g5:4 e5:2 | f#5:2 a5:2 b5:4",
  A1: "Em | Em | A | A | C | D | Em | B", A2: "Em | Em | A | C | Am | D | G | B7", B: "G | D/F# | C | G/B | Am | Em | F#m7b5 | B7", C: "Em | D | C | D | Em | D | C | B7",
};
const beat1 = { kick: "44..2...", snap: "....4...", tick: "2.2.2.22" }, beat2 = { kick: "44..2.2.", snap: "....4..2", tick: "22222222" };
const BATTLE = { name: "battle", kin: "battle", key: "e", scale: "dorian", beats: 4, bpm: 150, loopFrom: 4, echo: [.3, .2], urgent: true, sections: [
  { chords: "Em | Em | C | B7", lead: ["horn", "e5:1 e5:1 b5:6 | -:8 | e5:1 e5:1 c6:6 | b5:2 a5:2 f#5:2 d#5:2", .8], harp: "03231323", bass: "RR8.RR5.", drums: { ...beat1, crash: "3......." }, once: ["crash"] },
  { chords: W.A1, lead: ["horn/reed", W.a1, .8], harp: "0.2.3.2.", bass: "RR8.RR5.", drums: beat1 },
  { chords: W.A2, lead: ["horn", W.a2, .85], under: ["pluck", .4], harp: "03231323", bass: "RR8.RR5.", drums: beat2 },
  { chords: W.B, lead: ["reed", W.b, .9], harp: "01230123", pad: .3, bass: "R..R..5.", drums: { kick: "4..3....", brush: "....3...", tick: "2.1.2.1." } },
  { chords: W.C, lead: ["pluck/bell", W.c, 1], bass: "RR5.....", harp: "....2.3.", drums: { kick: "44......", block: "....2.2.", tom: "", tick: "2.2.2.2." } },
  { chords: W.A1, lead: ["horn", W.a1, .85], twin: ["bell", 12, .2], harp: "03231323", bass: "RR8.RR5.", drums: { ...beat2, crash: "" } },
  { chords: W.A2, lead: ["horn/reed", W.a2, .85], under: ["reed", .4], harp: "03231323", bass: "RR8.RR58", drums: beat2 },
] };

// ---- Etta: counts to three, and has already left. Every phrase lets go of its last note early.
const E = {
  a: "g4:1 c5:1 e5:3 g5:1 a5:1 -:1 | a5:1 f5:1 c5:3 -:3 | g4:1 c5:1 e5:3 g5:1 c6:1 -:1 | b5:1 g5:1 d5:3 -:3 | a4:1 c5:1 e5:3 a5:1 c6:1 -:1 | a5:1 f5:1 d5:3 f5:1 a5:1 -:1 | c6:1 a5:1 f5:2 b5:1 g5:1 d5:2 | c5:3 -:1 g5:1 -:1 c6:1 -:1", A: "C | F | C/E | G | Am | Dm7 | F G | C",
  b: "e5:4 c5:2 a4:2 | g4:1 b4:1 e5:4 -:2 | a4:1 c5:1 f5:4 e5:2 | c5:1 d5:1 g5:4 -:2 | f5:3 e5:1 d5:2 a4:2 | c5:1 b4:1 a4:4 -:2 | f#5:3 e5:1 d5:2 c5:2 | b4:1 d5:1 g5:4 -:2", B: "Am | Em | F | C | Dm | Am | D7 | G",
  c: "a5:1 g5:1 f5:2 c5:1 f5:1 a5:2 | b5:1 a5:1 g5:2 d5:1 g5:1 b5:2 | b5:1 g5:1 e5:4 -:2 | c6:1 b5:1 a5:4 -:2 | a5:1 g5:1 f5:2 c5:1 f5:1 a5:2 | b5:1 d6:1 g5:4 -:2 | g5:1 c6:1 e6:3 d6:1 c6:1 -:1 | b5:1 g5:1 d5:3 -:3", C: "F | G | Em | Am | F | G | C | G",
};
const ETTA = { name: "etta", kin: "etta", key: "c", scale: "major", beats: 4, bpm: 138, loopFrom: 4, echo: [.33, .18], sections: [
  { chords: "C | F | C | G", bass: "R.5.R.5.", drums: { block: "33..3...", tick: "..2...2." }, lead: ["pluck", "g4:1 c5:1 e5:3 -:3 | -:8 | g4:1 c5:1 e5:3 -:3 | -:8", .8] },
  { chords: E.A, lead: ["pluck/horn", E.a, .95], harp: "..2...2.", bass: "R.5.R.5.", drums: { block: "22..2...", tick: "..2...2.", kick: "3...3..." } },
  { chords: E.B, lead: ["reed", E.b, .8], harp: "0.2.3.2.", pad: .24, bass: "R...5...", drums: { shake: "..2...2." } },
  { chords: E.C, lead: ["pluck/bell", E.c, .9], harp: "0.2.3.2.", bass: "R.5.R.5.", drums: { brush: "..3...3.", kick: "3...3..." } },
  { chords: E.A, lead: ["pluck", E.a, 1], twin: ["bell", 12, .24], under: ["reed", .3], harp: "..2...2.", bass: "R.5.R.35", drums: { block: "22..2...", brush: "..3...3.", kick: "3...3...", tick: ".1.1.1.1" } },
] };
// ---- Etta with something to prove: her tune in a hurry and a worse mood, and in the middle, by accident, a good one
const V = {
  a1: "e4:1 a4:1 c5:3 e5:1 f5:1 -:1 | f5:1 c5:1 a4:3 -:1 a4:1 c5:1 | e5:1 g5:1 c6:3 b5:1 g5:1 -:1 | d5:1 b4:1 g4:4 -:2 | e4:1 a4:1 c5:3 e5:1 a5:1 -:1 | f5:1 d5:1 a4:3 d5:1 f5:2 | a5:1 g5:1 f5:2 c5:2 a4:2 | b4:1 b4:1 e5:4 g#5:2",
  a2: "e4:1 a4:1 c5:3 e5:1 a5:1 -:1 | g5:1 f5:1 c5:3 -:1 a4:1 c5:1 | e5:1 g5:1 c6:3 b5:1 g5:1 -:1 | d5:1 g5:1 b5:4 -:2 | a5:1 g5:1 f5:4 c5:2 | b5:1 a5:1 g5:4 d5:2 | e5:1 g5:1 b5:4 g5:2 | a5:6 -:2",
  c: "a5:4 c6:2 a5:2 | g#5:4 f5:2 c5:2 | g5:6 e5:2 | c#5:2 e5:2 a5:4 | f5:1 f5:1 a5:3 g5:1 f5:2 | d5:1 d5:1 b5:4 g5:2 | a5:4 b5:4 | g#5:6 -:2",
  A1: "Am | F | C | G | Am | Dm | F | E7", A2: "Am | F | C | G | F | G | Em | Am", C: "F | Fm | C | A7 | Dm | G | Esus | E",
};
const hurry = { kick: "44..4.2.", snap: "..4...4.", tick: "22222222" };
const RIVAL = { name: "rival", kin: "battle", key: "a", scale: "minor", beats: 4, bpm: 160, loopFrom: 4, echo: [.28, .18], urgent: true, sections: [
  { chords: "Am | F | G | E7", lead: ["horn", "a4:1 c5:1 e5:6 | -:8 | b4:1 d5:1 g5:6 | g#5:2 e5:2 d5:2 b4:2", .8], harp: "0.23.231", bass: "R.8R.8R.", drums: { ...hurry, crash: "3......." }, once: ["crash"] },
  { chords: V.A1, lead: ["horn", V.a1, .82], harp: "..2...2.", bass: "R.8R.8R.", drums: hurry },
  { chords: V.A2, lead: ["horn/reed", V.a2, .85], twin: ["pluck", 0, .5], harp: "0.23.231", bass: "R.8R.8R.", drums: { ...hurry, kick: "44..4.22" } },
  { chords: E.A, lead: ["pluck", E.a, 1.05], twin: ["horn", 0, .35], under: ["reed", .3], harp: "0.2.3.2.", bass: "R.5.R.5.", drums: { kick: "4...4...", brush: "..4...4.", block: "22..2...", tick: ".1.1.1.1" } },
  { chords: V.C, lead: ["reed", V.c, .95], harp: "01230123", pad: .3, bass: "R..R..5.", drums: { kick: "4..3....", snap: "....3...", tick: "2.1.2.1." } },
  { chords: V.A1, lead: ["horn/reed", V.a1, .85], under: ["pluck", .4], harp: "0.23.231", bass: "R.8R.8R.", drums: hurry },
  { chords: V.A2, lead: ["horn", V.a2, .88], twin: ["bell", 12, .2], harp: "0.23.231", bass: "R.8R.8R8", drums: { ...hurry, kick: "44..4.22" } },
] };
// ---- An Elder: the signal at a walking pace, by something much older than the road
const L = {
  a1: "d5:2 d5:2 a5:4 | g5:2 f5:2 d5:4 | c5:2 c5:2 a5:4 | g5:6 e5:2 | a#4:2 d5:2 g5:4 | f5:3 e5:1 d5:4 | e5:2 g5:2 a#5:4 | a5:4 c#5:4", A1: "Dm | Bb | F | C | Gm | Dm/F | Em7b5 | A",
  a2: "d5:2 d5:2 a5:4 | a#5:2 a5:2 f5:4 | c5:2 c5:2 a5:4 | g5:4 c6:4 | a#5:3 a5:1 g5:4 | f5:2 g5:2 d5:4 | e5:4 g5:2 e5:2 | d5:8", A2: "Dm | Bb | F | C | Gm | Bb | A7sus | Dm",
  b: "f5:1 f5:1 d6:4 c6:2 | e5:1 e5:1 c6:4 a#5:2 | a5:4 e5:2 c5:2 | d5:6 -:2 | f5:1 f5:1 d6:4 c6:2 | e5:1 g5:1 c6:6 | a5:2 c6:2 f5:4 | e5:4 c#5:4", B: "Bb | C | Am | Dm | Bb | C | F | A",
};
const slowdrum = { low: "44..4...", tom: "......32", tick: "2.2.2.2." };
const ELDER = { name: "elder", kin: "battle", key: "d", scale: "minor", beats: 4, bpm: 124, loopFrom: 4, echo: [.48, .32], urgent: true, sections: [
  { chords: "Dm | Bb | Gm | A", lead: ["horn", "d5:2 d5:2 a5:4 | -:8 | d5:2 d5:2 a#5:4 | a5:4 e5:4", .75], pad: .4, bass: "RR..R...", drums: { ...slowdrum, crash: "3......." }, once: ["crash"] },
  { chords: L.A1, lead: ["horn", L.a1, .85], pad: .36, harp: "0.2.3.2.", bass: "RR..R.5.", drums: slowdrum },
  { chords: L.A2, lead: ["horn/reed", L.a2, .85], twin: ["bell", 12, .22], pad: .36, harp: "01230123", bass: "RR..R.5.", drums: { ...slowdrum, brush: "....3..." } },
  { chords: L.B, lead: ["reed", L.b, .9], pad: .3, harp: "03231323", bass: "RR8.RR5.", drums: { low: "44..4.2.", snap: "....3...", tick: "22222222" } },
  { chords: L.A1, lead: ["reed/horn", L.a1, .85], under: ["pluck", .5], pad: .36, harp: "0.2.3.2.", bass: "RR..R.5.", drums: slowdrum },
  { chords: L.A2, lead: ["horn", L.a2, .9], twin: ["bell", 12, .25], pad: .36, harp: "01230123", bass: "RR..R.58", drums: { ...slowdrum, brush: "....3..." } },
] };

// ---- Won: four bars of pleased with ourselves, then a stroll while the numbers are counted
const N = {
  a: "f#5:1 a5:1 d5:3 e5:1 f#5:2 | g5:1 b5:1 d5:4 -:2 | f#5:1 a5:1 d6:3 c#6:1 a5:2 | b5:1 a5:1 e5:4 -:2 | d5:1 f#5:1 b5:3 a5:1 f#5:2 | g5:1 f#5:1 d5:4 b4:2 | e5:1 g5:1 b5:2 a5:1 g5:1 e5:2 | d5:6 -:2", A: "D | G | D/F# | A | Bm | G | Em7 A | D",
  b: "d5:2 g5:2 b5:4 | a5:1 f#5:1 d5:4 -:2 | b4:2 e5:2 g5:4 | f#5:1 e5:1 d5:4 -:2 | g5:1 a5:1 b5:4 d6:2 | a5:1 b5:1 f#5:4 -:2 | g5:3 e5:1 c5:2 e5:2 | a4:1 b4:1 e5:4 -:2", B: "G | D | Em | Bm | G | D/F# | C | A",
};
const WON = { name: "won", kin: "won", key: "d", scale: "major", beats: 4, bpm: 122, swing: .1, loopFrom: 4, echo: [.36, .24], urgent: true, sections: [
  { chords: "D | G | A | D", lead: ["horn", "a4:1 b4:1 e5:3 f#5:1 a5:2 | b5:1 b5:1 g5:4 d5:2 | c#5:1 e5:1 a5:3 g5:1 e5:2 | f#5:6 -:2", .85], twin: ["bell", 12, .35], harp: "01231323", bass: "RR8.R.5.", drums: { kick: "44..4...", snap: "....3.22", crash: "3......." }, once: ["crash"] },
  { chords: N.A, lead: ["pluck/reed", N.a, .9], harp: "..2...2.", bass: "R...5.3.", drums: { block: "..2...2.", kick: "3...2...", shake: ".1.1.1.1" } },
  { chords: N.B, lead: ["reed/pluck", N.b, .8], harp: "0.2.1.3.", bass: "R...5...", pad: .2, drums: { shake: "..2...2.", kick: "3......." } },
  { chords: N.A, lead: ["pluck", N.a, .95], twin: ["bell", 12, .2], under: ["reed", .3], harp: "0.2.1.3.", bass: "R...5.3.", drums: { brush: "..2...2.", kick: "3...2...", shake: ".1.1.1.1" } },
  { chords: N.B, lead: ["bell/reed", N.b, .7], harp: "0.2.1.3.", bass: "R...5...", pad: .24, drums: { block: "......2.", kick: "3......." } },
] };

// ---- Short ones, played once. Then whatever was playing comes back.
const FRIEND = { name: "friend", kin: "friend", key: "d", scale: "major", beats: 4, bpm: 104, once: true, urgent: true, echo: [.43, .36], sections: [{ chords: "D | G | A7sus | D | Dadd9", lead: ["bell", "a5:1 b5:1 e6:4 d6:2 | b5:1 d6:1 g5:4 b5:2 | a5:1 b5:1 e6:4 -:2 | f#6:8 | -:8", .75], twin: ["reed", -12, .5], harp: "01231323", harpTill: 4, pad: .4, bass: "R...5...", bassTill: 4, drums: { shake: "..2...2." }, drumsTill: 3 }] };
const REST = { name: "rest", kin: "rest", key: "g", scale: "major", beats: 3, bpm: 72, once: true, echo: [.62, .4], sections: [{ chords: "G | Em7 | Am7 D7 | G | Gadd9", lead: ["bell", "d5:1 e5:1 a5:4 | g5:2 e5:2 d5:2 | c5:1 e5:1 g4:1 a4:3 | b4:6 | -:6", .7], under: ["pluck", .4], harp: "0..2..", harpTill: 4, pad: .4, bass: "R.....", bassTill: 4 }] };
const LOST = { name: "lost", kin: "lost", key: "e", scale: "minor", beats: 3, bpm: 72, once: true, urgent: true, echo: [.62, .4], sections: [{ chords: "Em7 | C | Am7 | Dsus | G", lead: ["reed", "d5:1 b4:1 e5:4 | d5:1 b4:1 g4:4 | a4:1 b4:1 c5:3 b4:1 | a4:6 | b4:6", .7], harp: "0..2..", pad: .35, bass: "R....." }] };
// The lamp blinks, and waits. Far off in the wood something blinks back, a little lower. Then both at once, and for the first time the third note comes home.
const LAMP = { name: "lamp", kin: "lamp", key: "d", scale: "major", beats: 4, bpm: 66, once: true, free: true, echo: [.68, .5], sections: [
  { chords: "- | - | Gmaj7 | Gmaj7 | Em7 | Dadd9 | Dadd9", lead: ["bell", "a5:1 b5:1 e6:6 | -:8 | -:8 | -:8 | a5:1 b5:1 e6:4 d6:2 | f#6:8 | -:8", .7], second: ["far", "-:8 | -:8 | a4:1 b4:1 e5:6 | -:8 | a4:1 b4:1 e5:4 d5:2 | f#5:8 | -:8", .8], pad: .5, bass: "R.......", bassFrom: 2 },
] };

export const PIECES = Object.fromEntries([TITLE, TOWN, TOWN_NIGHT, ROAD, ROAD_NIGHT, INSIDE, BATTLE, RIVAL, ELDER, ETTA, WON, FRIEND, REST, LAMP, LOST].map(p => [p.name, p]));

// ======== Reading it ========
const LETTER = { c: 0, d: 2, e: 4, f: 5, g: 7, a: 9, b: 11 }, KINDS = { "": [0, 4, 7], m: [0, 3, 7], 7: [0, 4, 7, 10], maj7: [0, 4, 7, 11], m7: [0, 3, 7, 10], sus: [0, 5, 7], "7sus": [0, 5, 7, 10], add9: [0, 4, 7, 14], 6: [0, 4, 7, 9], m6: [0, 3, 7, 9], m7b5: [0, 3, 6, 10] };
export const SCALES = { major: [0, 2, 4, 5, 7, 9, 11], minor: [0, 2, 3, 5, 7, 8, 10], dorian: [0, 2, 3, 5, 7, 9, 10] };
export function pitch(s) { const m = /^([a-g])([#b]?)(-?\d)$/.exec(s); if (!m) throw new Error("not a note: " + s); return LETTER[m[1]] + (m[2] === "#" ? 1 : m[2] ? -1 : 0) + 12 * (+m[3] + 1); }
export function chord(s) { if (s === "-") return null; const m = /^([A-G])([#b]?)([^/]*)(?:\/([A-G])([#b]?))?$/.exec(s), k = m && KINDS[m[3]]; if (!k) throw new Error("not a chord: " + s); const pc = (l, x) => (LETTER[l.toLowerCase()] + (x === "#" ? 1 : x ? 11 : 0)) % 12, root = pc(m[1], m[2]); return { name: s, root, tones: k.map(i => (root + i) % 12), bass: m[4] ? pc(m[4], m[5]) : root }; }
export function tune(s, perBar) { const out = []; let t = 0; s.split("|").forEach((bar, i) => { let n = 0; for (const x of bar.trim().split(/\s+/)) { const [p, l] = x.split(":"); if (p !== "-") out.push({ t: t + n, len: +l, midi: pitch(p) }); n += +l; } if (n !== perBar) throw new Error(`bar ${i + 1} holds ${n} of ${perBar}: ${bar}`); t += perBar; }); return out; }
const near = (pc, low) => low + ((pc - low) % 12 + 12) % 12;
/** Four notes to play a pattern on, from `low` up, moving as little as possible from the chord before. */
function spread(c, before, low) {
  let best = null, cost = 1e9; for (let i = 0; i < c.tones.length; i++) { const v = []; let p = low - 1; for (let k = 0; k < 4; k++) { p = near(c.tones[(i + k) % c.tones.length], p + 1); v.push(p); } const s = before ? v.reduce((a, x, k) => a + Math.abs(x - before[k]), 0) : (v[0] - low) * 2; if (s + (v[0] - low) * .4 < cost) { cost = s + (v[0] - low) * .4; best = v; } } return best;
}
const cache = new Map();
/**
 * Turns a piece into notes in seconds. A piece has two passes, so the second time round the tune has another voice.
 * { name, bar, seconds, loopFrom, loopLen, passes: [[{ t, voice, midi, len, vel, pan, wet, part }]], starts: [section starts in seconds] }
 */
export function compile(name) {
  if (cache.has(name)) return cache.get(name); const p = PIECES[name]; if (!p) return null; const unit = 30 / p.bpm, per = p.beats * 2, bar = per * unit, passes = [], starts = [];
  for (let pass = 0; pass < 2; pass++) {
    const ev = [], n0 = Math.imul(pass + 3, 7919); let b0 = 0, voicing = null, pads = null, count = n0; const wob = () => { count = (count * 1103515245 + 12345) & 0x7fffffff; return (count >> 12) % 1000 / 1000 - .5; };
    const when = u => { const w = Math.floor(u), odd = w & 1; return (u + (odd ? (p.swing || 0) : 0)) * unit; }, put = (u, len, voice, midi, vel, pan, wet, part) => { const t = when(u), end = when(u + len); ev.push({ t: Math.max(0, t + (part === "lead" || part === "drums" ? 0 : (wob() * .008 + .004))), len: end - t, voice, midi, vel: vel * (1 + wob() * .1), pan, wet, part }); };
    for (const s of p.sections) {
      const bars = s.chords.split("|").map(x => x.trim().split(/\s+/).map(chord)), u0 = b0 * per; if (!pass) starts.push(u0 * unit); const pick = v => { const o = v.split("/"); return o[pass % o.length]; };
      const at = u => { const b = Math.floor(u / per), c = bars[b]; return c[Math.min(c.length - 1, Math.floor((u - b * per) / (per / c.length)))]; };
      const melody = (l, part, pan, wet) => { const voice = pick(l[0]), shift = l[3] || 0, notes = tune(l[1], per); if (notes.length && notes.at(-1).t >= bars.length * per) throw new Error(name + ": more tune than chords"); for (const n of notes) { const strong = n.t % per === 0 ? 1.08 : n.t % 2 ? .92 : 1; put(u0 + n.t, voice === "horn" && n.len < 2 ? n.len * .8 : n.len * .97, voice, n.midi + shift, l[2] * strong, pan, wet, part); } return notes; };
      if (s.lead) {
        const notes = melody(s.lead, "lead", 0, .3), shift = s.lead[3] || 0; if (s.twin) for (const n of notes) put(u0 + n.t, n.len * .97, s.twin[0], n.midi + shift + s.twin[1], s.twin[2], .3, .25, "twin");
        if (s.under) for (const n of notes) if (n.len >= 2) { const c = at(n.t); if (!c) continue; for (let d = 3; d <= 9; d++) if (c.tones.includes((n.midi - d) % 12)) { put(u0 + n.t, n.len * .95, s.under[0], n.midi + shift - d, s.under[1] * 1.2, -.3, .25, "under"); break; } }
      }
      if (s.second) melody(s.second, "second", .5, .8);
      bars.forEach((cs, b) => cs.forEach((c, k) => {
        if (!c) { voicing = pads = null; return; } const w = per / cs.length, u = u0 + b * per + k * w; voicing = spread(c, voicing, s.harpUp ? 60 : 55); const root = near(c.bass, 38), fifth = near((c.root + 7) % 12 === c.bass ? c.root : (c.tones.includes((c.root + 7) % 12) ? c.root + 7 : c.root + 6) % 12, 38), third = near(c.tones[1], 38);
        if (s.pad) { pads = spread(c, pads, 55); for (let i = 0; i < 3; i++) put(u, w * .96, "pad", pads[i], s.pad * .27, [-.3, 0, .3][i], i === 1 ? .3 : .25, "pad"); }
        const till = (x, f = 0) => b >= f && b < (x ?? 1e9);
        for (let e = 0; e < w; e++) {
          const i = k * w + e, h = s.harp && till(s.harpTill) && s.harp[i]; if (h && h !== ".") put(u + e, 1.4, "harp", voicing[+h], .44 * (i === 0 ? 1.15 : 1), i & 2 ? .3 : -.3, .25, "harp");
          const g = s.bass && till(s.bassTill, s.bassFrom) && (e === 0 ? "R" : s.bass[i]); if (g && g !== ".") { let l = 1; while (e + l < w && (s.bass[i + l] ?? ".") === ".") l++; put(u + e, l * .92, "bass", { R: root, 8: root + 12, 5: fifth, 3: third }[g], .5 * (i === 0 ? 1.1 : .92), 0, 0, "bass"); }
        }
      }));
      if (s.drums) for (const [d, pat] of Object.entries(s.drums)) if (pat) for (let b = 0; b < Math.min(bars.length, s.drumsTill ?? 1e9); b++) { if (s.once?.includes(d) && b) break; const fill = b % 8 === 7 && p.urgent && d === "snap"; for (let i = 0; i < per; i++) { const v = +(fill && i >= per - 2 ? 3 : pat[i]) || 0; if (v) put(u0 + b * per + i, .5, d, 0, v / 4 * DRUM[d], PLACE[d] || 0, 0, "drums"); } }
      b0 += bars.length;
    }
    passes.push(ev.sort((a, b) => a.t - b.t));
    var seconds = b0 * bar;
  }
  const level = LEVEL[name] ?? 1; for (const l of passes) for (const e of l) e.vel *= level; const out = { name, kin: p.kin, bpm: p.bpm, beats: p.beats, beat: 60 / p.bpm, bar, seconds, once: !!p.once, urgent: !!p.urgent, loopFrom: (p.loopFrom || 0) * bar, loopLen: seconds - (p.loopFrom || 0) * bar, starts, passes, echo: p.echo, key: LETTER[p.key], scale: p.scale }; cache.set(name, out); return out;
}
const DRUM = { kick: .5, thud: .5, low: .6, tom: .4, brush: .2, snap: .32, tick: .09, shake: .13, open: .1, block: .16, clap: .2, crash: .16 }, PLACE = { tick: .3, shake: -.3, block: .3, tom: -.3, crash: .3 };
/** Evens the pieces out: measured by game/tests/listen.mjs. */
export const LEVEL = { title: 0.6, town: 0.625, "town-night": 0.724, road: 0.653, "road-night": 0.745, inside: 0.666, battle: 0.529, rival: 0.511, elder: 0.479, etta: 0.598, won: 0.639, friend: 0.704, rest: 0.64, lamp: 0.642, lost: 0.563}; // set by: node tests/music-check.mjs --level
/** The notes of a piece from its beginning, pass after pass, for ever (or once). */
export function* notes(c) { for (let k = 0; ; k++) { const base = k * c.loopLen; for (const e of c.passes[k & 1]) if (!k || e.t >= c.loopFrom - 1e-6) yield { ...e, t: e.t + base }; if (c.once) return; } }
