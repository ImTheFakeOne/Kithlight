// Glimmer: what things cost, what battles pay and what losing costs. And `settle`, which does everything that follows a battle.
import { elders, getMove, getSpecies, items, lanterns, rules } from './data.js';
import { addXp, displayName, getStats, heal, maxHp, train, xpReward } from './kith.js';
import { getLantern } from './lanterns.js';
import { MAX_GLIMMER, addKith, befriend, levelCap, sigilCount } from './save.js';

/** @typedef {import('./save.js').Save} Save */ /** @typedef {import('./kith.js').Kith} Kith */

/** How many of an item or lantern they carry. @param {Save} d @param {string} key */
export const count = (d, key) => d.items[key] ?? 0;
/** Puts something in the satchel; "glimmer" goes in the purse. False if there is no room. @param {Save} d @param {string} key @param {number} n */
export function give(d, key, n) { if (key === 'glimmer') { d.glimmer = Math.min(MAX_GLIMMER, d.glimmer + n); return true; } const have = count(d, key); if (have >= rules.maxStack) return false; d.items[key] = Math.min(rules.maxStack, have + n); return true; }
/** Uses one up. False if there is none. @param {Save} d @param {string} key */
export function take(d, key) { if (count(d, key) <= 0) return false; d.items[key]--; return true; }
/** Whether shops will sell this lantern yet. @param {Save} d @param {import('./data.js').Lantern} l */
export const sells = (d, l) => l.price > 0 && sigilCount(d) >= l.sigils;
/** What a shop has for this Keeper now. @param {Save} d @returns {(import('./data.js').Item|import('./data.js').Lantern)[]} */
export const forSale = d => [...items, ...lanterns.filter(l => sells(d, l))];
/** @param {Save} d @param {string} key an item or a lantern @param {number} [n] @returns {boolean} false if it can't be, and then nothing has changed */
export function buy(d, key, n = 1) {
  const i = items.find(x => x.key === key), light = lanterns.find(x => x.key === key), l = i ?? light; if (!l || light && !sells(d, light)) return false;
  n = Math.min(n, rules.maxStack - count(d, key)); if (n <= 0 || d.glimmer < l.price * n || !give(d, key, n * (i?.amount ?? 1))) return false; d.glimmer -= l.price * n; return true;
}
/** Heals the team. A Keeper with no lantern who can't buy one here is given three, so nobody is ever stuck. @param {Save} d @param {boolean} [shop] whether lanterns are sold here @returns {number} how many were given */
export function rest(d, shop = true) { for (const k of d.team) heal(k); if (shop && d.glimmer >= lanterns[0].price || lanterns.some(l => l.key !== 'everlight' && count(d, l.key) > 0)) return 0; give(d, 'paper', 3); return 3; }

/** For winning against wild kith, whether they were beaten or came along. @param {Kith[]} foes */
export const wildPrize = foes => foes.reduce((n, k) => n + 10 + Math.trunc(k.level / 4), 0);
/** For beating a rival: mostly their strongest kith, and a little for each one. @param {Kith[]} team */
export const rivalPrize = team => team.length === 0 ? 0 : 40 + 3 * Math.max(...team.map(k => k.level)) + 5 * team.length;
/** What they drop on the way when the team is worn out. More as they go, never the last hundred. @param {Save} d */
export const lossCost = d => d.team.length === 0 ? 0 : Math.min(Math.trunc(Math.max(...d.team.map(k => k.level)) * (2 + sigilCount(d)) / 4), Math.max(0, d.glimmer - 100));
const GIFTS = ['paper', 'glass', 'patient', 'silver', 'cradle', 'moonlit', 'kindred', 'dawn', 'everlight'];
/** What an Elder gives along with the sigil. Call it after the sigil is added. @param {Save} d @param {number} elderLevel */
export const sigilPrize = (d, elderLevel) => { const n = sigilCount(d); return { glimmer: 100 + 8 * elderLevel, lantern: GIFTS[n], count: n >= 8 ? 1 : 5 }; };

/** Something that follows a battle, in the order to show it. `text` is fit for the message box.
 *  Xp: the kith at place `team` went `from` one level and xp `to` another, `value` gained. LevelUp: `value` is the new level, `stats` lists of seven before and after. Grown: `species` before and after. Learned: `move`.
 *  MovesFull: there is a new `move` and no room, so ask which one to forget, or none. Joined: `kith` came along, `value` 1 on the team or 0 in the den. Glimmer: `value` found, given or, below 0, lost. Sigil: `elder`. Gift: `value` of `item`.
 *  @typedef {{kind:"Xp"|"LevelUp"|"Grown"|"Learned"|"MovesFull"|"Joined"|"Glimmer"|"Sigil"|"Gift", text:string, team?:number, kith?:Kith, value?:number, from?:{level:number,xp:number}, to?:{level:number,xp:number}, stats?:{from:number[],to:number[]}, species?:{from:number,to:number}, move?:string, elder?:import('./data.js').Elder, item?:string}} After */

/** Shares out xp for everyone beaten or befriended. Those who fought learn all of it and are trained by it, the others half; one worn out on the bench learns nothing.
 *  @param {Kith[]} team @param {Kith[]} done the foes beaten or befriended @param {Set<number>} fought places in the team @param {number} cap from levelCap @returns {After[]} */
export function shareXp(team, done, fought, cap) {
  /** @type {After[]} */ const out = []; if (done.length === 0) return out;
  team.forEach((k, i) => {
    const took = fought.has(i), down = k.hp <= 0; if (done.includes(k) || down && !took) return; if (took) for (const x of done) train(k, x); if (k.level >= cap) return;
    const name = displayName(k), from = { level: k.level, xp: k.xp }, stats = getStats(k), g = addXp(k, done.reduce((n, x) => n + xpReward(x, k.level, took), 0), cap), gained = k.xp - from.xp, who = { team: i, kith: k }; if (down) k.hp = 0;
    if (gained > 0) out.push({ kind: 'Xp', ...who, value: gained, from, to: { level: k.level, xp: k.xp }, text: `${name} gains ${gained.toLocaleString('en-GB')} xp.` }); if (g.levelsGained === 0) return;
    out.push({ kind: 'LevelUp', ...who, value: k.level, stats: { from: stats, to: getStats(k) }, text: `${name} is now level ${k.level}!` }); if (g.evolvedTo) out.push({ kind: 'Grown', ...who, species: { from: g.evolvedFrom, to: g.evolvedTo }, text: `${name} has grown into ${getSpecies(g.evolvedTo).name}!` });
    for (const m of g.learnedMoves) out.push({ kind: 'Learned', ...who, move: m, text: `${name} learned ${getMove(m).name}.` }); for (const m of g.pendingMoves) out.push({ kind: 'MovesFull', ...who, move: m, text: `${name} wants to learn ${getMove(m).name}, but knows four moves already.` });
  });
  return out;
}
/** Everything that follows a battle: xp however it ended, whoever came along, glimmer, the sigil, or what losing costs. Call it once, when battle.over. Changes the save, and says what happened.
 *  @param {Save} d whose team fought @param {import('./battle.js').Battle} b
 *  @param {{rival?:string, prize?:number, elder?:number, place?:string}} [o] a rival Keeper's name, and what they give if not the usual; or the Elder's index; and where it happened @returns {After[]} */
export function settle(d, b, { rival, prize, elder, place = '' } = {}) {
  const foes = b.teams[1].map(x => x.k), done = foes.filter(k => k.hp <= 0 || b.caught.includes(k)), out = shareXp(d.team, done, b.fought, levelCap(d));
  const money = (n, text) => { if (n === 0) return; d.glimmer = Math.max(0, Math.min(MAX_GLIMMER, d.glimmer + n)); out.push({ kind: 'Glimmer', value: n, text }); };
  for (const x of out) if (x.kind === 'Grown') befriend(d, x.species.to); if (b.result === 0) d.battlesWon++;
  for (const k of b.caught) { k.bondedAt = place; k.bondedBy = d.keeper; const name = displayName(k), on = addKith(d, k); out.push({ kind: 'Joined', kith: k, value: on ? 1 : 0, text: on ? `${name} joins your team!` : `${name} is waiting in your den.` }); }
  if (b.wild && elder === undefined && (b.result === 0 || b.result === 3)) { const n = wildPrize(done); money(n, `You find ${n} glimmer.`); }
  if (rival !== undefined && b.result === 0) { d.rivalsBeaten++; const n = prize ?? rivalPrize(foes); money(n, `${rival} gives you ${n} glimmer.`); }
  if (elder !== undefined && b.result === 0) {
    const e = elders[elder]; d.sigils |= 1 << elder; const p = sigilPrize(d, e.level), light = getLantern(p.lantern).name; out.push({ kind: 'Sigil', elder: e, text: `${e.name} gives you the ${e.sigil}!` }); money(p.glimmer, `${e.name} gives you ${p.glimmer} glimmer.`);
    give(d, p.lantern, p.count); out.push({ kind: 'Gift', item: p.lantern, value: p.count, text: p.count > 1 ? `And ${p.count} ${light}s.` : `And the ${light}.` });
  }
  if (b.result === 1) { if (elder !== undefined) d.elderLosses[elder] = Math.min(99, (d.elderLosses[elder] ?? 0) + 1); const n = lossCost(d); money(-n, `You dropped ${n} glimmer.`); for (const k of d.team) k.hp = Math.max(k.hp, Math.trunc(maxHp(k) / 5)); }
  return out;
}
