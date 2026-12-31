// What a Keeper has, as plain data: JSON.stringify it to store it, and `openSave` it when it comes back.
import { MAX_TEAM, elders, rules, speciesExists } from './data.js';
import { cleanName, heal, sanitize } from './kith.js';

/** @typedef {import('./kith.js').Kith} Kith */
/** Anything else put in a save is carried along untouched.
 *  @typedef {Object} Save
 *  @property {number} version
 *  @property {string} keeper the player's name
 *  @property {Kith[]} team six at most, the first two lead
 *  @property {Kith[]} den everyone else
 *  @property {number} glimmer
 *  @property {Record<string, number>} items items and lanterns by key
 *  @property {number} sigils one bit for each Elder, by index. See hasSigil and sigilCount
 *  @property {number[]} chapters of the story, those finished
 *  @property {number[]} seen species, by number @property {number[]} befriended @property {number[]} prismaticSeen
 *  @property {Record<string, number>} elderLosses how often each Elder, by index, has beaten this Keeper
 *  @property {number} battlesWon @property {number} rivalsBeaten
 *  @property {any[]} strays kith this version doesn't understand, kept as they were */

export const VERSION = 1, MAX_GLIMMER = 9_999_999;
/** @returns {Save} */
export const newSave = (keeper = '') => ({ version: VERSION, keeper, team: [], den: [], glimmer: 200, items: { salve: 3, paper: 10 }, sigils: 0, chapters: [], seen: [], befriended: [], prismaticSeen: [], elderLosses: {}, battlesWon: 0, rivalsBeaten: 0, strays: [] });
const once = (l, x) => { if (l.includes(x)) return false; l.push(x); return true; };
/** Notes a species in the field book. @param {Save} d @param {number} species @returns {boolean} true the first time */
export const see = (d, species) => once(d.seen, species);
/** The same for a species that is yours. @param {Save} d @param {number} species */
export const befriend = (d, species) => { see(d, species); return once(d.befriended, species); };
/** Takes in a kith. True if there was room on the team; otherwise it goes to the den, rested. @param {Save} d @param {Kith} k */
export function addKith(d, k) { befriend(d, k.species); if (k.prismatic) once(d.prismaticSeen, k.species); if (d.team.length < MAX_TEAM) { d.team.push(k); return true; } heal(k); d.den.push(k); return false; }
export const hasSigil = (d, index) => (d.sigils & 1 << index) !== 0;
/** @param {Save} d */
export const sigilCount = d => { let n = 0; for (let i = 0; i < 8; i++) if (hasSigil(d, i)) n++; return n; };
/** How far kith can grow: up to 10 in the prologue, then further with each chapter finished. @param {Save} d */
export const levelCap = d => { const n = d.chapters.length; return n < rules.levelCaps.length ? rules.levelCaps[n] : rules.openCap; };

const whole = (x, lo, hi) => Number.isFinite(x) ? Math.min(hi, Math.max(lo, Math.trunc(x))) : lo, isObject = x => x !== null && typeof x === 'object' && !Array.isArray(x);
const list = x => Array.isArray(x) ? x : [], species = x => [...new Set(list(x).filter(speciesExists))];
/** Checks and repairs what was read back, so that nothing in it can break the game. One kith that makes no sense never costs anybody the rest.
 *  @param {unknown} raw what JSON.parse gave @returns {Save|null} null if this isn't a save at all: keep the old text somewhere before starting anew */
export function openSave(raw) {
  if (!isObject(raw) || !Array.isArray(raw.team)) return null;
  /** @type {Save} */ const d = { ...newSave(), ...raw }; d.version = Math.max(VERSION, whole(raw.version, 0, 1e6)); d.keeper = cleanName(d.keeper);
  const strays = [], fine = k => { if (sanitize(k, { own: true })) return true; if (isObject(k)) strays.push(k); return false; }; d.team = raw.team.filter(fine); d.den = [...list(raw.den), ...list(raw.strays)].filter(fine); d.strays = strays;
  while (d.team.length > MAX_TEAM) d.den.push(d.team.pop()); if (d.team.length === 0 && d.den.length > 0) d.team.push(d.den.shift());
  const ids = new Set(); for (const k of [...d.team, ...d.den]) { while (ids.has(k.id)) { k.id = ''; sanitize(k, { own: true }); } ids.add(k.id); }
  d.items = {}; if (isObject(raw.items)) for (const key of Object.keys(raw.items)) d.items[key] = whole(raw.items[key], 0, rules.maxStack);
  d.glimmer = whole(d.glimmer, 0, MAX_GLIMMER); d.sigils = whole(d.sigils, 0, 255); d.chapters = [...new Set(list(d.chapters).filter(Number.isInteger))]; d.seen = species(d.seen); d.befriended = species(d.befriended); d.prismaticSeen = species(d.prismaticSeen);
  d.elderLosses = {}; if (isObject(raw.elderLosses)) for (const e of elders) if (raw.elderLosses[e.index]) d.elderLosses[e.index] = whole(raw.elderLosses[e.index], 0, 99);
  d.battlesWon = whole(d.battlesWon, 0, 1e9); d.rivalsBeaten = whole(d.rivalsBeaten, 0, 1e9); return d;
}
