// One creature: how it is made, its stats, how it learns and grows, and how a stored one is checked.
import { MAX_LEVEL, STATS, allSpecies, elders, f, formBefore, getMove, getSpecies, moves, speciesExists, temperaments } from './data.js';
import { isLantern } from './lanterns.js';
import { Rng, hash, hash32, newSeed } from './rng.js';

/** @typedef {import('./data.js').Stat} Stat */
/** One creature somebody owns, or a wild one. Plain data: JSON.stringify saves it, and `sanitize` checks it when it comes back.
 *  @typedef {Object} Kith
 *  @property {string} id a UUID
 *  @property {number} species
 *  @property {string} nickname "" for none
 *  @property {number} level
 *  @property {number} xp all of it, since level 1
 *  @property {number} hp
 *  @property {number[]} talents 0..31, born with, in the order of STATS
 *  @property {number[]} training 0..252 each, 510 in all, earned from battles
 *  @property {number} temperament 0..19
 *  @property {boolean} prismatic rare alternate colours
 *  @property {boolean} elder only for the eight, never owned
 *  @property {string[]} moves up to four move keys
 *  @property {string} bondedAt
 *  @property {string} bondedBy
 *  @property {string} lantern the key of the lantern it stepped into */
/** @typedef {{levelsGained:number, learnedMoves:string[], pendingMoves:string[], evolvedFrom:number, evolvedTo:number}} GrowthResult
 *  pendingMoves are those there was no room for: ask which one to forget. evolvedFrom and evolvedTo are 0 for no change. */

const VIGOR = 0, STAMINA = 5, MAX_TRAINING = 252, MAX_TRAINED = 510, MOVES = 4;
const clamp = (x, lo, hi) => Math.min(hi, Math.max(lo, x));
const sum = l => l.reduce((a, b) => a + b, 0);

function uuid() {
  if (globalThis.crypto?.randomUUID) return crypto.randomUUID(); // not there on a page without https
  return 'xxxxxxxx-xxxx-4xxx-8xxx-xxxxxxxxxxxx'.replace(/x/g, () => Math.floor(Math.random() * 16).toString(16));
}
/** Makes a kith. The same species, level and seed always give the same one. @param {number} species @param {number} level @param {number} [seed] @param {boolean} [prismatic] @returns {Kith} */
export function createKith(species, level, seed = newSeed(), prismatic = false) {
  const r = new Rng(hash(seed, species, level)); level = clamp(level, 1, MAX_LEVEL);
  /** @type {Kith} */ const k = { id: uuid(), species: clamp(species, 1, allSpecies.length), nickname: '', level, xp: xpForLevel(species, level), hp: 0, talents: [], training: [0, 0, 0, 0, 0, 0, 0], temperament: r.int(20), prismatic, elder: false, moves: [], bondedAt: '', bondedBy: '', lantern: '' };
  for (let i = 0; i < 7; i++) k.talents.push(r.int(32));
  k.moves = defaultMoves(k.species, level); k.hp = maxHp(k); return k;
}
/** The Elder with this index (0 to 7), ready to battle. */
export function createElder(index) { const e = elders[index], k = createKith(e.species, e.level, e.seed); k.elder = true; k.nickname = e.name; k.hp = maxHp(k); return k; }

/** A sensible four for a kith that grew up in the wild: its best own-element attack, its best other attack, its support move, and the newest thing it picked up. @param {number} species @param {number} level @returns {string[]} */
export function defaultMoves(species, level) {
  const sp = getSpecies(species), all = sp.learnset.filter(m => m[0] <= level).map(m => getMove(m[1])); if (all.length <= MOVES) return all.map(m => m.key);
  const own = m => m.element === sp.primary || m.element === sp.secondary, pick = [];
  const worth = m => f(f(f(m.power * (own(m) ? 1.5 : 1)) * (m.aim === 'BothFoes' ? 1.5 : 1)) / (1 + .25 * m.hold));
  const take = from => { const m = from.find(x => !pick.includes(x)); if (m && pick.length < MOVES) pick.push(m); };
  // Always something it can use straight away and often, then its best (some families are fondest of their signature), then help, then something of another element for what the rest can't reach.
  const attacks = all.filter(m => m.kind !== 'Support').map(m => ({ m, w: worth(m) })).sort((a, b) => b.w - a.w).map(x => x.m);
  take(attacks.filter(m => own(m) && m.hold === 0)); if (sp.no % 2 === 1) take(attacks.filter(m => own(m) && m.key[0] === 'x')); if (pick.length < 2) take(attacks.filter(own));
  take(all.filter(m => m.kind === 'Support' && m.element === sp.primary)); take(attacks.filter(m => m.element !== 'None' && pick.every(p => p.kind === 'Support' || p.element !== m.element))); take(attacks); take([...all].reverse());
  return pick.map(m => m.key);
}

// --- Stats ---
/** Elders have more of everything than others of their kind. */
function elderBoost(species, i) {
  if (i === STAMINA) return 1.8; const b = elders.find(e => e.species === species)?.boost;
  return i === VIGOR ? b?.vigor ?? 2 : i === 1 || i === 3 ? b?.strike ?? 1.3 : b?.others ?? 1.3;
}
/** @param {Kith} k @param {Stat|number} stat its name, or its place in STATS @returns {number} */
export function getStat(k, stat) {
  const i = typeof stat === 'number' ? stat : STATS.indexOf(stat), base = getSpecies(k.species).base[i], talent = k.talents[i] ?? 0, training = k.training[i] ?? 0;
  const b = 2 * base + talent + Math.trunc(training / 4), t = temperaments[clamp(k.temperament, 0, 19)], mod = STATS[i] === t.up ? f(1.1) : STATS[i] === t.down ? f(.9) : 1;
  let v; if (i === VIGOR) v = Math.trunc(b * k.level / 100) + k.level + 16; else if (i !== STAMINA) v = Math.trunc(b * k.level / 100) + 5;
  // Stamina hardly grows by itself: talent and above all training make the difference.
  else v = Math.trunc(f(f(f(base / 4 + f(6 * f(Math.pow(k.level, f(.35))))) + f(talent * k.level * base / 12400)) + f(training * k.level * base / 15120)));
  return Math.max(1, Math.trunc(f(f(v * mod) * (k.elder ? f(elderBoost(k.species, i)) : 1))));
}
/** All seven, in the order of STATS. @param {Kith} k @returns {number[]} */
export const getStats = k => STATS.map((_, i) => getStat(k, i));
/** @param {Kith} k */
export const maxHp = k => getStat(k, VIGOR);
/** For the screen: "Rowdy (+Might -Swift)". @param {number} t */
export const temperamentText = t => { const x = temperaments[clamp(t, 0, 19)]; return `${x.name} (+${x.up} -${x.down})`; };
/** Its nickname, or what its kind is called. @param {Kith} k */
export const displayName = k => k.nickname && k.nickname.replace(SPACE, '') ? k.nickname : getSpecies(k.species).name;
const SPACE = /[\t-\r \x85\xA0\u1680\u2000-\u200A\u2028\u2029\u202F\u205F\u3000]+/g;
/** @param {Kith} k @returns {Kith} */
export const cloneKith = k => ({ ...k, talents: [...k.talents], training: [...k.training], moves: [...k.moves] });
/** Full Vigor again. Everything else that happens in a battle ends with it. @param {Kith} k */
export function heal(k) { k.hp = maxHp(k); }

// --- Growing ---
/** All the xp a species needs to reach a level. @param {number} species @param {number} level */
export function xpForLevel(species, level) {
  if (level <= 1) return 0; const n = level, c = n * n * n;
  switch (getSpecies(species).growth) { case 'Fast': return Math.trunc(.8 * c); case 'Steady': return c; case 'Late': return Math.trunc(Math.max(n * n, 1.2 * c - 15 * n * n + 100 * n - 140)); default: return Math.trunc(1.25 * c); }
}
/** How far along a kith is to its next level, 0 to 1. For xp bars. @param {{species:number, level:number, xp:number}} k */
export function xpShare(k) { const a = xpForLevel(k.species, k.level), b = xpForLevel(k.species, k.level + 1); return k.level < MAX_LEVEL ? clamp((k.xp - a) / (b - a), 0, 1) : 1; }
/** What one of yours learns from a foe. Those below its level learn more and those above it less; those who stayed out get half.
 *  @param {Kith} foe @param {number} level of the one who learns @param {boolean} fought */
export function xpReward(foe, level, fought) {
  const x = (2 * foe.level + 10) / (foe.level + level + 10); // to the power of 2.5, in a way every browser agrees on
  return Math.max(1, Math.trunc(getSpecies(foe.species).xpYield * foe.level / 5 * (fought ? 1 : .5) * (x * x * Math.sqrt(x)) * (1 + clamp(.06 * (foe.level - level - 2), 0, .6)) * (foe.elder ? 2 : 1)) + 1);
}
/** Everyone who fought is trained a little by the foe, in whatever that foe is best at. @param {Kith} k @param {Kith} foe */
export function train(k, foe) {
  const sp = getSpecies(foe.species); let best = 0; for (let i = 1; i < 7; i++) if (sp.base[i] > sp.base[best]) best = i;
  const room = Math.min(MAX_TRAINING - k.training[best], MAX_TRAINED - sum(k.training)), was = maxHp(k); if (room <= 0) return;
  k.training[best] += Math.min(room, sp.stage + (sp.evolvesTo === 0 && sp.stage === 1 ? 1 : 0)); if (k.hp > 0) k.hp += maxHp(k) - was;
}
function learn(k, res) {
  for (const [level, key] of getSpecies(k.species).learnset) {
    if (level !== k.level || k.moves.includes(key) || res.pendingMoves.includes(key)) continue;
    if (k.moves.length < MOVES) { k.moves.push(key); res.learnedMoves.push(key); } else res.pendingMoves.push(key);
  }
}
/** Gives xp, and with it levels, moves and a new form. It stops at levelCap (see `levelCap` in save.js). @param {Kith} k @param {number} xp @param {number} levelCap @returns {GrowthResult} */
export function addXp(k, xp, levelCap) {
  /** @type {GrowthResult} */ const res = { levelsGained: 0, learnedMoves: [], pendingMoves: [], evolvedFrom: 0, evolvedTo: 0 }; levelCap = Math.min(levelCap, MAX_LEVEL);
  if (k.level >= levelCap || xp <= 0) return res; k.xp = Math.min(k.xp + xp, xpForLevel(k.species, levelCap));
  while (k.level < levelCap && k.xp >= xpForLevel(k.species, k.level + 1)) {
    let before = maxHp(k); k.level++; res.levelsGained++; if (k.hp > 0) k.hp += maxHp(k) - before; learn(k, res); const s = getSpecies(k.species);
    if (s.evolvesTo !== 0 && k.level >= s.evolveLevel) {
      before = maxHp(k); if (res.evolvedFrom === 0) res.evolvedFrom = k.species;
      k.species = res.evolvedTo = s.evolvesTo; if (k.hp > 0) k.hp += Math.max(0, maxHp(k) - before); learn(k, res);
    }
  }
  return res;
}
/** Everything this species, or an earlier form of it, could have learned by now. For the page where moves are swapped. @param {Kith} k @returns {string[]} */
export function knowableMoves(k) {
  const keys = new Set(); for (let s = getSpecies(k.species), guard = 0; s && guard < 4; s = formBefore(s.no), guard++) for (const [level, key] of s.learnset) if (level <= k.level) keys.add(key); return [...keys];
}

// --- Checking ---
/** A name fit to show: no control characters, no half characters, no '#'. @param {unknown} s @param {number} [max] */
export function cleanName(s, max = 16) {
  if (typeof s !== 'string') return ''; let out = '', n = 0; for (let i = 0; i < Math.min(200, s.length) && n < max; i++) { const c = s.charCodeAt(i); if (c < 32 || c >= 127 && c < 160 || c >= 0xD800 && c < 0xE000 || c === 35) continue; out += s[i]; n++; }
  return out.replace(/^[ \xA0\u1680\u2000-\u200A\u2028\u2029\u202F\u205F\u3000]+|[ \xA0\u1680\u2000-\u200A\u2028\u2029\u202F\u205F\u3000]+$/g, '');
}
const int = (x, or = 0) => Number.isFinite(x) ? Math.trunc(x) : or;
const ID = /^[0-9a-f]{8}-([0-9a-f]{4}-){3}[0-9a-f]{12}$/i;
/** What C#'s Guid.GetHashCode gives. Only for kith from before 0.4, whose two newer talents come from it. */
function idHash(id) {
  const h = id.replace(/-/g, ''), byte = i => parseInt(h.substr(i * 2, 2), 16), a = parseInt(h.slice(0, 8), 16) | 0, b = parseInt(h.slice(8, 12), 16), c = parseInt(h.slice(12, 16), 16);
  const four = i => byte(i) | byte(i + 1) << 8 | byte(i + 2) << 16 | byte(i + 3) << 24; return a ^ (b | c << 16) ^ four(8) ^ four(12);
}
/** Repairs a kith from a save, or from anywhere else that can't be trusted, in place. False means it can't be used at all.
 *  `own` is for the player's own save, and never for anything that came from somebody else: it keeps every move the game knows, even one learned at a lower level than it is taught at now.
 *  @param {any} k @param {{maxLevel?:number, own?:boolean}} [options] @returns {boolean} */
export function sanitize(k, { maxLevel = MAX_LEVEL, own = false } = {}) {
  if (k === null || typeof k !== 'object' || !speciesExists(k.species)) return false;
  if (typeof k.id !== 'string' || !ID.test(k.id)) k.id = uuid();
  k.elder = false; k.prismatic = k.prismatic === true; k.level = clamp(int(k.level, 1), 1, maxLevel); k.temperament = clamp(int(k.temperament), 0, 19);
  k.nickname = cleanName(k.nickname); k.bondedAt = cleanName(k.bondedAt, 40); k.bondedBy = cleanName(k.bondedBy, 40);
  // Talents went from five of 0-15 to seven of 0-31 in 0.4. The two new ones come from its id, so they are the same everywhere.
  const had = Array.isArray(k.talents) ? k.talents : [], old = had.length < 7, r = new Rng(hash(idHash(k.id), 41));
  k.talents = STATS.map((_, i) => { if (i >= had.length) return r.int(32); const t = int(had[i]); return clamp(t * (old ? 2 : 1) + (old && t >= 15 ? 1 : 0), 0, 31); });
  const tr = Array.isArray(k.training) ? k.training : []; let all = 0; k.training = STATS.map((_, i) => { const t = clamp(int(tr[i]), 0, Math.min(MAX_TRAINING, MAX_TRAINED - all)); all += t; return t; });
  if (typeof k.lantern !== 'string' || !isLantern(k.lantern)) k.lantern = '';
  // Moves from before 0.2 that were split into physical and mystic versions.
  const sp = getSpecies(k.species); let list = (Array.isArray(k.moves) ? k.moves : []).map(m => typeof m === 'string' && m.length === 3 && m[2] === '2' && !moves.has(m) ? m + (sp.base[1] >= sp.base[3] ? 'p' : 'm') : m);
  // If a kith's leaning changes between versions, its moves change with it, physical for mystic.
  const many = Math.min(MOVES, list.length), can = own ? moves : new Set(knowableMoves(k)), turned = m => m.length === 4 && !can.has(m) && (m[3] === 'p' || m[3] === 'm') ? m.slice(0, 3) + (m[3] === 'p' ? 'm' : 'p') : m;
  list = [...new Set(list.filter(m => typeof m === 'string').map(m => m === 'scuffle' ? 'bump' : turned(m)).filter(m => can.has(m)))].slice(0, MOVES);
  if (list.length === 0) list = defaultMoves(k.species, k.level); else if (own && list.length < many) { const more = defaultMoves(k.species, k.level).filter(m => !list.includes(m)); list.push(...more.slice(0, many - list.length)); }
  k.moves = list; const least = xpForLevel(k.species, k.level); k.xp = clamp(int(k.xp), least, k.level >= MAX_LEVEL ? least : xpForLevel(k.species, k.level + 1) - 1);
  k.hp = clamp(int(k.hp), 0, maxHp(k)); return true;
}
/** A copy as other players' games would see it, after the strict check. @param {Kith} k @returns {Kith} */
export function fair(k) { k = cloneKith(k); sanitize(k); return k; }

/** A list of kith from a list of kinds and levels, such as a rival's team. The same seed gives the same team. @param {{species:number, level:number, nickname?:string}[]} list @param {number} [seed] @returns {Kith[]} */
export const createTeam = (list, seed = newSeed()) => list.map((x, i) => { const k = createKith(x.species, x.level, hash32(seed, i)); if (x.nickname) k.nickname = cleanName(x.nickname); return k; });
