// Who is met in the wild. A map gives `spawns`, lines of { species, weight, min, max, time, rare, zone }; the odds for pairs, prismatic colours and the mythic are those of Kithlight 0.6.
import { f, getSpecies } from './data.js';
import { createKith } from './kith.js';
import { Rng, hash32, newSeed } from './rng.js';

/** @typedef {"morning"|"day"|"dusk"|"night"} Time */
/** One line of a map's `spawns`. Weights are whole numbers, best adding up to 100 for each zone and hour. Levels include both ends; without them the zone's are used, or the map's.
 *  time: only met then. "day" means any time that isn't night; "morning", "dusk" and "night" mean just that; a list means any of them. Left out: always.
 *  rare: a rare find, which counts as special and never stands in the open.
 *  @typedef {{species:number, weight:number, min?:number, max?:number, time?:Time|Time[], rare?:boolean, zone?:string}} Spawn */
/** @typedef {{levels?:number[], spawns:Spawn[], zones?:{id:string, levels?:number[]}[]}} Land what is needed of a map */
/** @typedef {{kith:import('./kith.js').Kith[], notable:boolean, seed:number|bigint}} Meeting One or two kith. notable: a rare find, the mythic or a prismatic one, worth a sparkle. */
/** @typedef {{night?:boolean, time?:Time, seed?:number|bigint, rng?:Rng, pairs?:number, mythic?:boolean}} When night or time, as you like. seed or rng to get the same again. pairs: how many in a hundred are two, if not the usual. mythic: false keeps the mythic away. */

/** One wild kith in so many is prismatic. */
export const PRISMATIC_ODDS = 2048;
/** Vesperine is in no list. It walks at night, where kith reach this level, once in so many meetings. */
export const MYTHIC = 24, MYTHIC_FROM = 40, MYTHIC_ODDS = 700;
/** No wild kith or rival's kith is a grown form below this level, even where yours could be. */
export const GROWN_FROM = 20;

/** Night is from 18 to 6. @param {number} hour */
export const isNight = hour => { hour = ((hour % 24) + 24) % 24; return hour < 6 || hour >= 18; };
/** @param {number} hour @returns {Time} */
export const timeOf = hour => { hour = ((hour % 24) + 24) % 24; return isNight(hour) ? 'night' : hour < 9 ? 'morning' : hour < 16 ? 'day' : 'dusk'; };
const fits = (when, now) => when === undefined || when === null || (Array.isArray(when) ? when.some(w => fits(w, now)) : when === now || when === 'day' && now !== 'night');
/** Who may be met at this time. @param {Spawn[]} spawns @param {Time} time @returns {Spawn[]} */
export const about = (spawns, time) => spawns.filter(s => s.weight > 0 && fits(s.time, time));
/** How many meetings in a hundred are with two at once: none in lands that start below level 8, then slowly more, up to a third. @param {number} level the lowest there */
export const pairPercent = level => level < 8 ? 0 : Math.min(33, 10 + Math.trunc((level - 8) / 2));
/** The form a wild kith has at this level: grown up two levels later than yours would be. @param {number} species @param {number} level */
export function grownForm(species, level) { for (let s = getSpecies(species); s.evolvesTo !== 0 && level >= Math.max(s.evolveLevel + 2, GROWN_FROM); s = getSpecies(species)) species = s.evolvesTo; return species; }
/** The lines of one zone with their levels filled in, and the zone's own levels. Without a zone, every line. @param {Land} map @param {string} [zone] */
export function zoneOf(map, zone) {
  const [low, high] = map.zones?.find(z => z.id === zone)?.levels ?? map.levels ?? [1, 1];
  return { min: low, max: high, spawns: map.spawns.filter(s => zone === undefined || s.zone === undefined || s.zone === zone).map(s => ({ ...s, min: s.min ?? low, max: s.max ?? high })) };
}

function roll(r, list) {
  const all = list.reduce((n, s) => n + s.weight, 0); let n = Number.isInteger(all) ? r.int(all) : r.float() * all; for (const s of list) if ((n -= s.weight) < 0) return s; return list[0];
}
const cut = seed => Number(BigInt.asIntN(32, BigInt(seed)));
/** The draw itself, from a list with levels. min and max are the levels of the land. Screens use `meet`.
 *  @param {Spawn[]} spawns @param {{min:number, max:number, time?:Time, seed?:number|bigint, pairs?:number, mythic?:boolean}} o @returns {Meeting|null} null when nobody is about at this time */
export function draw(spawns, { min, max, time = 'day', seed = newSeed(), pairs = pairPercent(min), mythic = true }) {
  const list = about(spawns, time); if (list.length === 0) return null;
  // The order of these draws is what makes a seed give the same meeting as before.
  const r = new Rng(seed), prismatic = r.int(PRISMATIC_ODDS) === 0, myth = mythic && time === 'night' && max >= MYTHIC_FROM && r.int(MYTHIC_ODDS) === 0;
  const a = myth ? { species: MYTHIC, min: Math.max(MYTHIC_FROM, min), max } : roll(r, list), two = r.percent(pairs), alike = !myth && r.percent(50), prismatic2 = two && r.int(PRISMATIC_ODDS) === 0, b = alike ? a : roll(r, list);
  const kith = [createKith(a.species, r.range(a.min, a.max), cut(seed), prismatic)];
  if (two) {
    const s2 = hash32(seed, 2), first = kith[0].level;
    kith.push(alike ? createKith(a.species, Math.max(Math.min(first, min), first - r.range(0, 2), getSpecies(a.species).wildFrom), s2, prismatic2) : createKith(b.species, r.range(b.min, b.max), s2, prismatic2));
  }
  return { kith, seed, notable: myth || prismatic || prismatic2 || !!a.rare || two && !!b.rare };
}
/** @param {When} when @returns {{time:Time, seed:number|bigint}} */
const whenOf = ({ night, time, rng, seed }) => ({ time: time ?? (night ? 'night' : 'day'), seed: seed ?? (rng ? rng.int(0x7fffffff) : newSeed()) });
/** Who jumps out of a thicket: one kith, or two where the land is strong enough for pairs. @param {Land} map @param {string} [zone] its id @param {When} [when] @returns {Meeting|null} null when nobody lives there at this time */
export function meet(map, zone, when = {}) { const { spawns, min, max } = zoneOf(map, zone); return draw(spawns, { min, max, ...whenOf(when), pairs: when.pairs ?? pairPercent(min), mythic: when.mythic }); }
/** One to stand in the open. Always an ordinary one: rare finds and prismatic kith hide in thickets, or looking about would bring more luck than walking. @param {Land} map @param {string} [zone] @param {When} [when] @returns {import('./kith.js').Kith|null} */
export function roamer(map, zone, when = {}) {
  const { time, seed } = whenOf(when), list = about(zoneOf(map, zone).spawns, time).filter(s => !s.rare); if (list.length === 0) return null; const r = new Rng(seed), s = roll(r, list); return createKith(s.species, r.range(s.min, s.max), cut(seed));
}

/** Counts steps taken inside thickets until somebody jumps out. Only the way walked counts, never time. The next meeting is drawn after each one, so that it comes sooner or later but never at once: one in every 25 to 40 units walked inside. */
export class Footsteps {
  /** Units nobody comes on: after stepping in, and after a battle. */ static FRESH = 4; static BREATHER = 12; static #SPREAD = 15;
  #free = Footsteps.FRESH; #walked = 0; #due = -1; #was = false; #chance;
  /** @param {() => number} [chance] 0 up to 1 */
  constructor(chance = Math.random) { this.#chance = chance; }
  /** How likely somebody is by now, 0 to 1. For grass that stirs, never for numbers on screen. */
  get tension() { return this.#due < 0 ? 0 : 1 - Math.exp(-this.#walked * this.#walked / (2 * Footsteps.#SPREAD ** 2)); }
  /** Call it for every bit walked. @param {number} units @param {boolean} inside a thicket @returns {boolean} true when this step wakes somebody */
  step(units, inside) {
    if (!inside) { this.#was = false; return false; } if (!this.#was) { this.#was = true; this.#free = Math.max(this.#free, Footsteps.FRESH); } if (!(units > 0)) return false; units = f(units);
    const counts = Math.max(0, f(units - this.#free)); this.#free = Math.max(0, f(this.#free - units)); if (counts <= 0) return false;
    if (this.#due < 0) this.#due = f(Footsteps.#SPREAD * f(Math.sqrt(f(-2 * f(Math.log(Math.max(f(1e-6), f(1 - f(this.#chance()))))))))); this.#walked = f(this.#walked + counts); if (this.#walked < this.#due) return false; this.rest(); return true;
  }
  /** After any battle, or running from one: peace for a while. */
  rest() { this.#free = Footsteps.BREATHER; this.#walked = 0; this.#due = -1; }
}
