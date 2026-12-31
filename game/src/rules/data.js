// Everything in game/data, loaded once. Importing any rules module waits for it, so nobody has to.
// The files are written by game/tools/export from the C# rules. Never edit them by hand.

/** @typedef {"None"|"Fire"|"Water"|"Plant"|"Wind"|"Earth"|"Ice"|"Shadow"|"Light"|"Storm"|"Metal"|"Venom"|"Mind"} Element */
/** @typedef {"Vigor"|"Might"|"Ward"|"Spirit"|"Swift"|"Stamina"|"Poise"} Stat Vigor is health. Might and Ward are physical, Spirit and Poise mystic. */
/** @typedef {"None"|"Scorched"|"Blighted"|"Slowed"|"Chilled"|"Dazed"|"Frozen"|"Weary"|"Rooted"|"Fading"|"Alone"|"Mending"|"Veiled"|"Sheltered"|"Eager"|"Unmoored"} Status */
/** @typedef {"Physical"|"Mystic"|"Support"} MoveKind */
/** @typedef {"Last"|"Low"|"Normal"|"High"|"VeryHigh"|"First"} Pace When in the turn a move lands. */
/** @typedef {"Foe"|"Any"|"Self"|"Ally"|"BothFoes"|"AllOthers"|"OwnSide"|"Everyone"} Aim */
/** @typedef {"Common"|"Uncommon"|"Rare"|"Mythic"} Rarity */
/** @typedef {{kind:"Afflict"|"Shift"|"Heal"|"Drain"|"Recoil"|"Stamina"|"Cleanse"|"Ready", on:"Target"|"User"|"Ally"|"OwnSide", value:number, status?:Status, stat?:Stat}} Effect
 *  Afflict gives a status for `value` turns. Shift moves `stat` by `value` steps. Heal and Stamina give `value` percent of the most. Drain gives back, and Recoil costs, `value` percent of the damage. Ready takes `value` turns off every hold. */
/** @typedef {{with:Element, power:number, extra:Effect[], text:string}} TeamUp What a move gains when the partner has this element. */
/** @typedef {{key:string, name:string, element:Element, kind:MoveKind, power:number, stamina:number, hold:number, pace:Pace, aim:Aim, description:string, effects:Effect[], teamUp:TeamUp|null}} Move */
/** @typedef {{no:number, name:string, primary:Element, secondary:Element, stage:number, evolvesTo:number, evolveLevel:number, stats:Record<Stat,number>, base:number[], rarity:Rarity, wildFrom:number, catchRate:number, xpYield:number, growth:"Fast"|"Steady"|"Late"|"Slow", height:number, trait:string, home:string, company:"Loner"|"Pair"|"Family"|"Flock", manner:"Calm"|"Curious"|"Shy"|"Bold", flies:boolean, rhythm:-1|0|1, description:string, learnset:[number,string][]}} Species
 *  evolvesTo is 0 for none. height is in world units. `base` is `stats` as a list. rhythm: 1 is up at night, -1 by day. */
/** @typedef {{key:string, name:string, price:number, sigils:number, colour:string, description:string}} Lantern Price 0 is never for sale. */
/** @typedef {{key:string, name:string, price:number, amount:number, description:string}} Item */
/** @typedef {{index:number, name:string, sigil:string, place:string, species:number, level:number, seed:number, boost:{vigor:number, strike:number, others:number}, greeting:string, yields:string, comfort:string}} Elder */

/** @type {Stat[]} The order of every list of seven: talents, training, stats, steps. */
export const STATS = ['Vigor', 'Might', 'Ward', 'Spirit', 'Swift', 'Stamina', 'Poise'];
/** Cuts a number to the precision C# works in. */
export const f = Math.fround;

const FILES = ['species', 'moves', 'elements', 'traits', 'lanterns', 'items', 'temperaments', 'elders', 'rules'];
async function read(name) {
  const url = new URL(`../../data/${name}.json`, import.meta.url);
  if (url.protocol === 'file:') { const { readFile } = await import('node:fs/promises'); return JSON.parse(await readFile(url, 'utf8')); }
  const r = await fetch(url); if (!r.ok) throw new Error(`Couldn't load data/${name}.json (${r.status})`); return r.json();
}
// A page that must be one file can put all of them in globalThis.KITHLIGHT_DATA = { species, moves, ... } first.
const raw = globalThis.KITHLIGHT_DATA ?? Object.fromEntries(await Promise.all(FILES.map(async n => [n, await read(n)])));

/** @type {Species[]} In order of number: number 1 is at 0. Use getSpecies. */
export const allSpecies = raw.species; for (const s of allSpecies) s.base = STATS.map(t => s.stats[t]);
/** @type {Map<string, Move>} */
export const moves = new Map(raw.moves.map(m => [m.key, m]));
/** @type {{name:Element, colour:string, dark:string, strong:Element[]}[]} */
export const elements = raw.elements.elements;
/** @type {Record<Element, Record<Element, number>>} matchup[attack][defence] */
export const matchup = raw.elements.matchup;
/** @type {Record<string, {name:string, text:string}>} */
export const traits = raw.traits;
/** @type {Lantern[]} */
export const lanterns = raw.lanterns;
/** @type {Item[]} */
export const items = raw.items;
/** @type {{name:string, up:Stat, down:Stat}[]} */
export const temperaments = raw.temperaments;
/** @type {Elder[]} */
export const elders = raw.elders;
/** @type {{levelCaps:number[], openCap:number, maxLevel:number, maxTeam:number, maxStack:number, homes:Record<string,string>, stats:Record<Stat,string>, conditions:Record<Status,{text:string,colour:string,harmful:boolean}>}} */
export const rules = raw.rules;
export const MAX_LEVEL = rules.maxLevel, MAX_TEAM = rules.maxTeam;

/** A species by its number; anything out of range gives the nearest there is. @param {number} no @returns {Species} */
export const getSpecies = no => allSpecies[Math.min(Math.max(no, 1), allSpecies.length) - 1];
/** @param {number} no */
export const speciesExists = no => Number.isInteger(no) && no >= 1 && no <= allSpecies.length;
const before = new Map(allSpecies.filter(s => s.evolvesTo).map(s => [s.evolvesTo, s]));
/** What this species was before it grew, or undefined. @param {number} no @returns {Species|undefined} */
export const formBefore = no => before.get(no);
/** @param {string} key @returns {Move} "bump" if there is no such move */
export const getMove = key => moves.get(key) ?? moves.get('bump');
/** How well an element does against a species: 0.25 to 4. @param {Element} attack @param {Species} s */
export const multiplier = (attack, s) => matchup[attack][s.primary] * matchup[attack][s.secondary];
