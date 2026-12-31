// Two against two, or one against one. Everyone chooses at once, then `resolve` plays the turn out as a list of events. The rules are written down in docs/BATTLE.md.
// Nothing in a fight is left to luck. Only lanterns, running away and what wild kith feel like doing are.
// A port of the C# BattleEngine: the same seed and choices give the same events (tests/rules.mjs). `f` cuts a number to the precision C# works in, so leave it where it is.
import { MAX_TEAM, STATS, f, getMove, getSpecies, multiplier } from './data.js';
import { cloneKith, defaultMoves, displayName, getStats, heal } from './kith.js';
import { bright, chance, getLantern, holds, isLantern, pull } from './lanterns.js';
import { Rng, newSeed } from './rng.js';
import { chooseFor } from './foes.js';

/** @typedef {import('./data.js').Status} Status */ /** @typedef {import('./data.js').Stat} Stat */ /** @typedef {import('./data.js').Move} Move */ /** @typedef {import('./kith.js').Kith} Kith */
/** What one kith does this turn.
 *  @typedef {Object} Action
 *  @property {"Move"|"Rest"|"Swap"|"Lantern"|"Item"|"Flee"} type
 *  @property {number} [index] the move's place in the kith's list, or the team place to swap in (for a starbell: who to wake)
 *  @property {string} [item] the item's or lantern's key
 *  @property {number} [target] a spot seen from the actor's own side: 0 and 1 are its own two spots, 2 and 3 the two across from it. 2 if left out */
/** What the screen needs to know about one fighter.
 *  @typedef {Object} FighterView
 *  @property {number} slot @property {number} species @property {string} name @property {number} level @property {boolean} prismatic @property {boolean} elder
 *  @property {number} hp @property {number} maxHp @property {number} stamina @property {number} maxStamina
 *  @property {number[]} holds turns until each known move is ready, 0 for now
 *  @property {boolean} spent it overexerted itself, and has to rest this turn
 *  @property {number[]} steps -8..8, a quarter each, in the order of STATS. They stay through swaps
 *  @property {{status:Status, turns:number}[]} conditions two at most
 *  @property {number} teamIndex @property {number} teamAlive @property {number} teamSize */
/** Overexert: `value` Vigor lost by pushing past its stamina. Rest: `value` stamina gained. Throw: a lantern goes out to the fighter on side and slot, moveKey is its key and critical means it burns extra bright.
 *  Flicker: one sway of the lantern, value counts from 1. BreakFree: it got away. Bonded: it stays. TeamUp: the move about to land is boosted by the partner. Blocked: the move did nothing, or it couldn't act. NeedSwap: somebody has to step in on this spot.
 *  @typedef {"Text"|"Use"|"Damage"|"Heal"|"Trait"|"Status"|"StatChange"|"Blocked"|"Rest"|"Faint"|"Switch"|"Throw"|"Bonded"|"NeedSwap"|"End"|"Flicker"|"BreakFree"|"Overexert"|"TeamUp"|"StaminaChange"|"StatusEnd"|"TurnEnd"} EventKind */
/** One thing that happened, in play order. Side 0 is the player's.
 *  @typedef {Object} BattleEvent
 *  @property {EventKind} kind
 *  @property {number} side @property {number} slot who it happened to; for Use, who did it
 *  @property {string} text for the message box, or ""
 *  @property {string} moveKey a move, trait, lantern or item, whichever this is about
 *  @property {number} value damage, healing, steps, turns, stamina
 *  @property {number} targetSide @property {number} targetSlot for Use: the main target, or -1 when there is none
 *  @property {number} multiplier how well the element did, on Damage: 0.25 to 4
 *  @property {boolean} critical an extra bright lantern
 *  @property {Status} status @property {Stat} stat
 *  @property {number} result for End: 0 or 1 the winning side, 2 fled or draw, 3 every wild kith is gone and at least one of them came along
 *  @property {FighterView|null} view that fighter AFTER this event
 *  @property {{hp:number, stamina:number}|null} before what the last event showed of that fighter, so bars can move from there to the view */

export const SPOTS = 2, MAX_STEP = 8, MAX_CONDITIONS = 2, DUEL_TURNS = 25, MAX_TURNS = 150, FROZEN_TURNS = 2, LONG_BATTLE = 30;
const VIGOR = 0, MIGHT = 1, WARD = 2, SPIRIT = 3, SWIFT = 4, STAMINA = 5, POISE = 6;
const SCORCHED_POWER = f(.7), FLOOR = 7;
const clamp = (x, lo, hi) => Math.min(hi, Math.max(lo, x)), div = (a, b) => Math.trunc(a / b), total = l => { let n = 0; for (const x of l) n += x; return n; };
/** C# rounds halves to the even side. */
const round = x => { const r = Math.round(x); return r - x === .5 && r % 2 !== 0 ? r - 1 : r; };
/** Turns bad ones away from good ones. @param {Status} s */
export const harmful = s => !(s === 'None' || s === 'Mending' || s === 'Veiled' || s === 'Sheltered' || s === 'Eager');
/** What n steps do to a stat: each one up adds a quarter, and steps down divide the same way, so four down is a half. */
export const step = n => n >= 0 ? 1 + .25 * n : f(1 / (1 - .25 * n));
const QUICK = { Low: .5, High: 1.5, VeryHigh: 1.75 };
export const quick = pace => QUICK[pace] ?? 1;
/** Vigor lost for every point of stamina a move needs beyond what is left. */
export const strainPerPoint = level => 1 + div(level + 24, 25);
/** What an Elder keeps of her strength after so many losses to her: 7% less each time, never less than 65%. */
export const mercy = losses => f(1 - f(f(.07) * clamp(losses, 0, 5)));
/** Late in a battle everyone tires, and hits land a tenth harder each turn. */
export const weariness = turn => f(1 + f(f(.1) * Math.max(0, turn - LONG_BATTLE)));
/** Wild kith hold back a little, most of all near the start. */
export const wildPower = level => Math.min(1, f(f(.55) + f(level * f(.01))));
/** Whether you have to pick who this move goes to. @param {Move} m */
export const picks = m => m.aim === 'Foe' || m.aim === 'Any';

/** Only for foes.js: one kith in this battle, with all that ends when the battle does. */
export class Fighter {
  constructor(k, index, side) {
    if (k.moves.length === 0) k.moves = defaultMoves(k.species, k.level);
    /** @type {Kith} */ this.k = k; this.index = index; this.side = side; this.stats = getStats(k); this.sp = getSpecies(k.species); this.moves = k.moves.map(getMove); this.trait = this.sp.trait;
    this.max = this.stats[VIGOR]; this.hp = clamp(k.hp, 0, this.max); this.maxSta = this.sta = this.stats[STAMINA]; this.steps = [0, 0, 0, 0, 0, 0, 0];
    /** @type {{status:Status, turns:number}[]} */ this.conds = []; /** @type {Record<string, number>} */ this.hold = {};
    this.strained = -1; this.rested = -1; this.entered = -1; this.streak = 0; this.used = this.mustRest = this.hit = this.gone = false; this.shown = { hp: this.hp, stamina: this.sta };
  }
  get alive() { return this.hp > 0 && !this.gone; }
  is(element) { return this.sp.primary === element || this.sp.secondary === element; }
  has(status) { for (const c of this.conds) if (c.status === status) return true; return false; }
  get speed() { return f(this.stats[SWIFT] * step(this.steps[SWIFT])); }
}

export class Battle {
  /** @param {Kith[]} a the player's team @param {Kith[]} b the others
   *  @param {Object} [o] @param {boolean} [o.wild] they can be befriended and run away from @param {number} [o.seed] @param {boolean} [o.night] @param {Iterable<number>} [o.known] species befriended so far
   *  @param {number} [o.losses] how often this Keeper has lost to this Elder @param {boolean} [o.duel] against another player: no items, and a decision after 25 turns @param {boolean} [o.flat] everyone at level 50, on copies @param {boolean} [o.expert] opponents never slip up */
  constructor(a, b, { wild = false, seed = newSeed(), night = false, known = [], losses = 0, duel = false, flat = false, expert = false } = {}) {
    this.wild = wild; this.rng = new Rng(seed); this.night = night; this.known = new Set(known); this.losses = losses; this.duel = duel; this.expert = expert;
    /** @type {Fighter[][]} */ this.teams = [a, b].map((l, s) => l.slice(0, MAX_TEAM).map((k, i) => { if (flat) { k = cloneKith(k); k.level = 50; heal(k); } return new Fighter(k, i, s); }));
    this.field = [[-1, -1], [-1, -1]]; /** @type {BattleEvent[]} */ this.ev = []; this.arrow = 0; this.tries = 0; this.acting = false;
    this.over = false; /** -1 while it goes on, then as in the End event */ this.result = -1; this.turn = 0;
    /** The team place your other kith was told to make way for, or -1. Set it while the player chooses for spot 1, so that team-ups count on whoever is coming. */ this.nextIn = -1;
    /** Wild kith that stepped into a lantern. @type {Kith[]} */ this.caught = [];
    /** Team places of side 0 that took part, for xp. @type {Set<number>} */ this.fought = new Set();
    for (let s = 0; s < 2; s++) for (let i = 0; i < 2; i++) this.field[s][i] = this.#nextUp(s);
    if (this.teams.some(t => !t.some(x => x.alive))) { this.over = true; this.result = 2; }
  }
  #nextUp(s) { for (const x of this.teams[s]) if (x.alive && !this.field[s].includes(x.index)) return x.index; return -1; }

  // --- Looking in ---
  /** @returns {Fighter|null} the one able to act there. Only for foes.js; screens use view(). */
  at(s, i) { const n = this.field[s][i]; return n >= 0 && this.teams[s][n].alive ? this.teams[s][n] : null; }
  /** Which team place stands on a spot, or -1. */ activeIndex(side, slot) { return this.field[side][slot]; }
  /** @returns {Kith|null} */ active(side, slot) { const n = this.field[side][slot]; return n >= 0 ? this.teams[side][n].k : null; }
  standing(side, slot) { return this.at(side, slot) !== null; }
  teamSize(side) { return this.teams[side].length; }
  /** One of a team, benched or not, as it is now. @returns {{kith:Kith, hp:number, maxHp:number, stamina:number, maxStamina:number, out:boolean, alive:boolean}} */
  member(side, i) { const x = this.teams[side][i]; return { kith: x.k, hp: x.gone ? 0 : x.hp, maxHp: x.max, stamina: x.sta, maxStamina: x.maxSta, out: this.field[side].includes(i), alive: x.alive }; }
  bench(s) { let n = 0; for (const x of this.teams[s]) if (x.alive && !this.field[s].includes(x.index)) n++; return n; }
  /** Whether a spot is empty that somebody on the bench could fill. Leave out the slot to ask for either. */
  needsSwap(side, slot) { if (slot === undefined) return this.needsSwap(side, 0) || this.needsSwap(side, 1); return !this.over && !this.at(side, slot) && this.bench(side) > (slot === 1 && !this.at(side, 0) ? 1 : 0); }
  /** @returns {FighterView|null} */
  view(s, slot) {
    const n = this.field[s][slot]; if (!(n >= 0)) return null; const x = this.teams[s][n];
    return { slot, species: x.k.species, name: displayName(x.k), level: x.k.level, prismatic: x.k.prismatic, elder: x.k.elder, hp: x.hp, maxHp: x.max, stamina: x.sta, maxStamina: x.maxSta, holds: x.k.moves.map(m => x.hold[m] ?? 0), spent: x.mustRest, steps: [...x.steps], conditions: x.conds.map(c => ({ status: c.status, turns: c.turns })), teamIndex: n, teamAlive: this.teams[s].filter(y => y.alive).length, teamSize: this.teams[s].length };
  }
  #name(x) { return x.side === 1 && this.wild && !x.k.elder ? 'The wild ' + displayName(x.k) : displayName(x.k); }
  slotOf(x) { return this.field[x.side][0] === x.index ? 0 : this.field[x.side][1] === x.index ? 1 : -1; }
  #emit(kind, side, slot, text = '', value = 0, o) {
    slot = Math.max(0, slot); const n = this.field[side][slot], x = n >= 0 ? this.teams[side][n] : null, view = this.view(side, slot);
    this.ev.push({ kind, side, slot, text, value, moveKey: '', targetSide: -1, targetSlot: -1, multiplier: 1, critical: false, status: 'None', stat: 'Vigor', result: 0, ...o, view, before: x && x.shown }); if (x) x.shown = { hp: x.hp, stamina: x.sta };
  }
  #tell(kind, x, text, value, o) { this.#emit(kind, x.side, this.slotOf(x), text, value, o); }
  #trait(x, text) { this.#tell('Trait', x, text, 0, { moveKey: x.trait }); }

  // --- Numbers ---
  #known(side, slot, move) { const x = this.at(side, slot); return x && move >= 0 && move < x.moves.length ? x : null; }
  /** Stamina a move costs right now. `move` is its place in the kith's list, here and below. */
  cost(side, slot, move) { const x = this.#known(side, slot, move); return x ? this.costOf(x, x.moves[move]) : 0; }
  costOf(x, m) { return Math.max(1, Math.ceil(m.stamina * (x.has('Weary') ? 1.5 : x.has('Eager') ? .5 : 1))); }
  /** Vigor it would lose by overexerting itself, 0 if it can afford the move. */
  strain(side, slot, move) { const x = this.at(side, slot); return x ? Math.max(0, this.cost(side, slot, move) - x.sta) * strainPerPoint(x.k.level) : 0; }
  partner(x) { const i = this.slotOf(x); return i >= 0 ? this.at(x.side, 1 - i) : null; }
  #beside(x, m) { return !this.acting && x.side === 0 && this.slotOf(x) === 1 && m.pace !== 'First' && this.nextIn >= 0 && this.nextIn < this.teams[0].length ? this.teams[0][this.nextIn] : this.partner(x); }
  /** The bonus a move gets from the kith beside its user, if any. */
  joined(x, m) { const t = m.teamUp; if (!t || x.has('Alone')) return null; const p = this.#beside(x, m); return p && !p.has('Alone') && p.is(t.with) ? t : null; }
  teamsUp(side, slot, move) { const x = this.#known(side, slot, move); return !!x && this.joined(x, x.moves[move]) !== null; }
  suit(x, d, m) { if (d.trait === 'emberheart' && m.element === 'Fire') return 0; if (d.has('Unmoored')) return 1; const n = multiplier(m.element, d.sp); return x.trait === 'threshold' ? Math.max(1, n) : n; }
  /** The damage a move would do to a spot (0 to 3), exactly. */
  forecast(side, slot, move, target) { const x = this.#known(side, slot, move), d = x && this.spot(side, target); return d ? this.hit(x, d, x.moves[move]) : 0; }
  /** How well a move's element does there: 0 to 4, 1 is even. */
  suits(side, slot, move, target) { const x = this.#known(side, slot, move), d = x && this.spot(side, target); return d ? this.suit(x, d, x.moves[move]) : 1; }
  hit(x, d, m) {
    const power = m.power + (this.joined(x, m)?.power ?? 0), suit = this.suit(x, d, m); if (power <= 0 || suit <= 0) return 0; const phys = m.kind === 'Physical', a = phys ? MIGHT : SPIRIT, w = phys ? WARD : POISE;
    const atk = f(f(x.stats[a] * step(x.steps[a])) * (x.has('Scorched') ? SCORCHED_POWER : 1)), def = f(d.stats[w] * step(d.steps[w])), own = m.element !== 'None' && x.is(m.element);
    let n = suit * (own ? 1.5 : 1); if (own && x.trait === 'deeproots' && x.hp * 3 <= x.max) n = f(n * 1.5); if (x.trait === 'momentum') n = f(n * f(1 + f(f(.1) * Math.min(3, x.streak))));
    if (d.trait === 'thickdown' && suit > f(1.1)) n = f(n * .75); if (d.trait === 'plated' && phys) n = f(n * f(.8)); if (d.trait === 'springy' && (m.aim === 'BothFoes' || m.aim === 'AllOthers' || m.aim === 'Everyone')) n = f(n * f(.6)); if (d.trait === 'foresight' && !d.hit) n = f(n * .5);
    n = f(n * weariness(this.acting ? this.turn : this.turn + 1)); if (this.wild && x.side === 1 && !x.k.elder) n = f(n * wildPower(x.k.level)); if (x.k.elder) n = f(n * mercy(this.losses));
    const done = Math.max(1, round(f(f(FLOOR + f(f(f(f(x.k.level / 200) * power) * atk) / def)) * n))); return d.trait === 'immovable' && d.hp === d.max && done >= d.hp && d.max > 1 ? d.hp - 1 : done;
  }

  // --- Choosing ---
  spot(side, target) { return target === 0 || target === 1 ? this.at(side, target) : target === 2 || target === 3 ? this.at(1 - side, target - 2) : null; }
  /** The spots a move may be sent to, seen from its user's side. @param {Move} m @returns {number[]} */
  targets(side, slot, m) {
    let l; switch (m.aim) { case 'Self': l = [slot]; break; case 'Ally': l = [1 - slot]; break; case 'OwnSide': l = [slot, 1 - slot]; break; case 'Foe': case 'BothFoes': l = [2, 3]; break; case 'Any': case 'AllOthers': l = [2, 3, 1 - slot]; break; default: l = [0, 1, 2, 3]; }
    return l.filter(t => this.spot(side, t) !== null);
  }
  /** Why an action can't be done, fit to show, or "" if it can. @param {number} s @param {number} slot @param {Action|null|undefined} a @returns {string} */
  whyNot(s, slot, a) {
    if (this.over) return 'The battle is over.'; if (!a || !(s === 0 || s === 1) || !(slot === 0 || slot === 1)) return 'Choose something to do.'; const x = this.at(s, slot), { type, index = 0, item = '', target = 2 } = a, team = this.teams[s];
    if (!x) { if (type !== 'Swap' || !this.needsSwap(s, slot)) return 'Choose who steps in next.'; } else if (this.needsSwap(0) || this.needsSwap(1)) return 'Someone has to step in first.';
    switch (type) {
      case 'Rest': return '';
      case 'Move': {
        if (x.mustRest) return 'It pushed too hard, and has to rest this turn.'; const m = x.moves[index]; if (!m) return 'No move there.'; const h = x.hold[m.key] ?? 0; if (h > 0) return h === 1 ? 'Ready next turn.' : `Ready in ${h} turns.`;
        if (this.targets(s, slot, m).length === 0) return "There's nobody to use it on."; return picks(m) && !(target >= 0 && target < 4) ? 'Choose who it goes to.' : '';
      }
      case 'Swap': if (x?.has('Rooted')) return "It's Rooted, and can't leave."; if (!team[index]) return 'Nobody there.'; if (this.field[s].includes(index) && team[index].alive) return 'Already out here.'; return team[index].alive ? '' : 'Too tired to battle.';
      case 'Lantern': if (!this.wild || s !== 0) return 'That kith already has a Keeper.'; if (!isLantern(item)) return 'No such lantern.'; if (!this.foe(s, target)) return "There's nobody there."; return this.#elder() ? 'An Elder belongs to its land.' : '';
      case 'Item': {
        if (this.duel) return 'No items in a duel.'; const to = this.at(s, target === 0 || target === 1 ? target : slot);
        if (item === 'salve') return !to || to.hp >= to.max ? 'Vigor is already full.' : ''; if (item === 'tonic') return !to || !to.conds.some(c => harmful(c.status)) && to.sta >= to.maxSta ? "It doesn't need that." : ''; if (item === 'starbell') return team.every(y => y.alive) ? 'Nobody needs waking.' : ''; return 'No such item.';
      }
      case 'Flee': return !this.wild || s !== 0 || this.#elder() ? "You can't walk away from this one." : '';
      default: return "Can't do that.";
    }
  }
  isLegal(s, slot, a) { return this.whyNot(s, slot, a) === ''; }
  #elder() { return this.teams[1].some(x => x.k.elder); }
  /** The foe aimed at, or the other one if that spot is empty. */
  foe(s, target) { const i = target === 2 || target === 3 ? target - 2 : 0; return this.at(1 - s, i) ?? this.at(1 - s, 1 - i); }
  /** What the opponent would do: one action for each spot, null where none is needed. Works for side 0 too, for a player who lets the team decide. @param {number} side @returns {(Action|null)[]} */
  choose(side) { return chooseFor(this, side); }

  // --- Playing a turn ---
  /** Everyone steps in. Call it once, before the first turn. @returns {BattleEvent[]} */
  start() {
    this.ev = []; if (this.over) { this.#emit('End', 0, 0, 'Nobody here is able to battle.', 0, { result: 2 }); return this.ev; }
    const names = s => [0, 1].map(i => this.at(s, i)).filter(Boolean).map(x => displayName(x.k)).join(' and '), foes = names(1), two = this.at(1, 1) !== null, elder = this.#elder();
    for (const s of [1, 0]) for (let i = 0; i < 2; i++) { const x = this.at(s, i); if (x) this.#enter(x, i, i > 0 ? '' : s === 0 ? `Go on, ${names(0)}!` : elder ? `${displayName(this.at(1, 0).k)} rises.` : this.wild ? `${two ? 'Wild' : 'A wild'} ${foes} ${two ? 'look' : 'looks'} up!` : `${foes} ${two ? 'step' : 'steps'} forward!`); }
    for (const x of this.#order()) this.#arrive(x); return this.ev;
  }
  #out() { const l = []; for (let s = 0; s < 2; s++) for (let i = 0; i < 2; i++) { const x = this.at(s, i); if (x) l.push(x); } return l; }
  #order() { return this.#out().map(x => ({ x, v: x.speed })).sort((p, q) => q.v - p.v || (p.x.side === this.arrow ? 0 : 1) - (q.x.side === this.arrow ? 0 : 1) || this.slotOf(p.x) - this.slotOf(q.x)).map(p => p.x); }
  #enter(x, slot, text) { this.field[x.side][slot] = x.index; x.hold = {}; for (const m of x.moves) if (m.hold > 0) x.hold[m.key] = m.hold; x.entered = this.turn; x.streak = 0; x.hit = x.mustRest = false; this.#tell('Switch', x, text); }
  #arrive(x) {
    if (!x.alive) return;
    if (x.trait === 'chillair') { let any = false; for (let i = 0; i < 2; i++) { const d = this.at(1 - x.side, i); if (d && d.steps[SWIFT] > -MAX_STEP) { if (!any) this.#trait(x, `${this.#name(x)} fills the air with cold.`); any = true; this.#shift(d, SWIFT, -2); } } }
    if (x.trait === 'shimmer' && !x.used) { x.used = true; this.#trait(x, `${this.#name(x)} is hard to look at.`); this.#afflict(x, 'Veiled', 2); }
  }
  /** Plays one turn. Each side gives one action for each of its two spots; an empty spot needs none, and an action that isn't allowed becomes a rest.
   *  When somebody has to step in (needsSwap), give Swap actions for those spots instead: no turn passes. @param {(Action|null)[]|null} a the player's @param {(Action|null)[]|null} b the others' @returns {BattleEvent[]} */
  resolve(a, b) {
    this.ev = []; if (this.over) return this.ev; const act = [a ?? [], b ?? []];
    if (this.needsSwap(0) || this.needsSwap(1)) {
      const came = []; for (let s = 0; s < 2; s++) for (let i = 0; i < 2; i++) if (!this.at(s, i) && this.bench(s) > 0) {
        const c = act[s][i], to = c?.type === 'Swap' && this.isLegal(s, i, c) ? c.index ?? 0 : this.#nextUp(s); if (to < 0) continue; const x = this.teams[s][to]; this.#enter(x, i, s === 0 ? `Your turn, ${displayName(x.k)}!` : `${displayName(x.k)} steps in.`); came.push(x);
      }
      for (const { x } of came.map(x => ({ x, v: x.speed })).sort((p, q) => q.v - p.v)) this.#arrive(x); return this.#finish();
    }
    this.turn++; this.acting = true; this.nextIn = -1; /** @type {{x:Fighter, type:string, index:number, item:string, target:number, m:Move|null, phase:number}[]} */ const plan = [];
    for (let s = 0; s < 2; s++) {
      let going = -1; for (let i = 0; i < 2; i++) {
        const x = this.at(s, i); if (!x) continue; if (s === 0) this.fought.add(x.index); const c = act[s][i]; let o = { type: 'Rest', index: 0, item: '', target: 2 };
        if (this.isLegal(s, i, c) && !(c.type === 'Swap' && (c.index ?? 0) === going)) o = { type: c.type, index: c.index ?? 0, item: c.item ?? '', target: c.target ?? 2 };
        if (o.type === 'Swap') going = o.index; if (o.type === 'Lantern') o.target = 2 + this.slotOf(this.foe(s, o.target));
        const m = o.type === 'Move' ? x.moves[o.index] : null; plan.push({ x, ...o, m, phase: o.type === 'Swap' ? 1 : o.type === 'Item' ? 2 : o.type === 'Lantern' ? 3 : !m ? 4 : m.pace === 'First' ? 0 : m.pace === 'Last' ? 6 : 5 });
      }
    }
    if (plan.some(p => p.type === 'Flee') && this.#flee()) return this.#finish(); for (const p of plan) if (p.type !== 'Move') p.x.streak = 0;
    if (this.turn === LONG_BATTLE + 1) this.#tell('Text', plan[0].x, 'Everyone is getting tired. Hits land harder now.');
    const fast = t => f(f(t.x.speed * (t.m ? quick(t.m.pace) : 1)) * (t.x.trait === 'slipstream' && t.m && t.x.entered >= this.turn - 1 ? 1.5 : 1));
    let todo = plan; while (todo.length > 0 && !this.over) {
      // Looked at again before every action, since Swift can change during a turn.
      const phase = Math.min(...todo.map(t => t.phase)), now = todo.filter(t => t.phase === phase).map(t => ({ t, v: fast(t) })).sort((p, q) => q.v - p.v); let next = now[0].t;
      if (phase !== 4 && now.length > 1 && now[0].v === now[1].v) {
        let tied = now.filter(p => p.v === now[0].v).map(p => p.t); if (tied.some(t => t.x.side === 0) && tied.some(t => t.x.side === 1)) { tied = tied.filter(t => t.x.side === this.arrow); this.arrow = 1 - this.arrow; }
        next = tied.sort((p, q) => this.slotOf(p.x) - this.slotOf(q.x))[0];
      }
      todo = todo.filter(t => t !== next); if (next.x.alive && this.slotOf(next.x) >= 0) this.#act(next); this.#judge();
    }
    if (!this.over) this.#endTurn(); return this.#finish();
  }
  #act({ x, type, index, item, target, m }) {
    const s = x.side, slot = this.slotOf(x), team = this.teams[s];
    if (type === 'Rest' || type === 'Flee') { this.#rest(x); return; }
    if (type === 'Swap') { const to = team[index]; if (!to.alive || this.field[s].includes(index) || x.has('Rooted')) { this.#rest(x); return; } x.mustRest = false; this.#enter(to, slot, s === 0 ? `Come back, ${displayName(x.k)}. Your turn, ${displayName(to.k)}!` : `${displayName(x.k)} steps back, and ${displayName(to.k)} steps in.`); this.#arrive(to); return; }
    if (type === 'Item') {
      const to = this.at(s, target === 0 || target === 1 ? target : slot) ?? x; if (item === 'salve') { this.#heal(to, div(to.max, 2), `The salve soothes ${this.#name(to)}.`, item); return; }
      if (item === 'tonic') { this.#drop(to, harmful); const g = Math.min(to.maxSta - to.sta, div(to.maxSta, 2)); to.sta += g; this.#tell('StaminaChange', to, `${this.#name(to)} feels bright and clear.`, g, { moveKey: item }); return; }
      const t = team[index] && !team[index].alive ? team[index] : team.find(y => !y.alive && !y.gone); if (!t) return; t.hp = Math.max(1, div(t.max, 2)); t.sta = div(t.maxSta, 2); t.conds = []; t.steps.fill(0); t.mustRest = false;
      const was = this.slotOf(t); if (was >= 0) this.field[s][was] = -1; /* It steps in again properly once the turn is over. */ this.#emit('Text', s, slot, `The starbell rings, and ${displayName(t.k)} wakes up.`, 0, { moveKey: item }); return;
    }
    if (type === 'Lantern') { this.#throw(s, item, target); return; }
    if (x.has('Dazed') || x.has('Frozen')) { x.streak = 0; this.#tell('Blocked', x, `${this.#name(x)} is ${x.has('Frozen') ? 'frozen solid' : 'in a daze'}.`); return; } this.#use(x, m, target);
  }
  /** Takes conditions away, and says how many. However a daze ends, it can't come back before the end of the next turn. */
  #drop(x, which) { if (x.has('Dazed') && which('Dazed')) x.rested = this.turn + 1; const n = x.conds.length; x.conds = x.conds.filter(c => !which(c.status)); return n - x.conds.length; }
  /** Losing any Vigor at all wakes the Dazed. */
  #wake(x) { if (x.alive && x.has('Dazed')) { this.#drop(x, s => s === 'Dazed'); this.#tell('StatusEnd', x, `${this.#name(x)} wakes up!`, 0, { status: 'Dazed' }); } }
  #rest(x) {
    const g = Math.min(x.maxSta - x.sta, Math.ceil(f(x.maxSta * f(.15)))), tired = x.mustRest, who = this.#name(x); x.sta += g; x.streak = 0; x.mustRest = false; this.#tell('Rest', x, tired ? `${who} has to catch its breath.` : `${who} takes a rest.`, g);
    if (x.trait === 'snailpace' && x.hp < x.max) { this.#trait(x, `${who} is in no hurry.`); this.#heal(x, div(x.max, 12), ''); }
  }
  #use(x, m, target) {
    const s = x.side, slot = this.slotOf(x), cost = this.costOf(x, m), strain = Math.max(0, cost - x.sta) * strainPerPoint(x.k.level), join = this.joined(x, m), who = this.#name(x); let hit;
    // Aimed at someone who has gone: it goes to the one still standing beside them.
    if (picks(m)) { const d = (target === 0 || target === 1) && m.aim === 'Any' && target !== slot ? this.at(s, target) : this.foe(s, target); hit = d ? [d] : []; } else hit = this.targets(s, slot, m).map(t => this.spot(s, t));
    x.sta = Math.max(0, x.sta - cost); if (m.hold > 0) x.hold[m.key] = m.hold + 1; if (m.kind === 'Support') x.streak = 0; const first = hit[0]; this.#tell('Use', x, `${who} uses ${m.name}!`, 0, { moveKey: m.key, targetSide: first ? first.side : -1, targetSlot: first ? this.slotOf(first) : -1 });
    if (hit.length === 0) this.#tell('Text', x, "There's nobody there."); else {
      if (join) { const p = this.#name(this.partner(x)); this.#emit('TeamUp', s, 1 - slot, join.text === '' ? `${p} joins in!` : `${p} joins in! ${join.text}`, 0, { moveKey: m.key }); }
      let dealt = 0; const power = m.power + (join?.power ?? 0) > 0, effects = join ? [...m.effects, ...join.extra] : m.effects, struck = [];
      for (const d of hit) { if (power) { const n = this.#strike(x, d, m); if (n < 0) continue; dealt += n; } struck.push(d); if (d.alive) for (const e of effects) if (e.on === 'Target') this.#apply(d, e, 0); if (this.over) return; }
      if (power && struck.length > 0) x.streak++;
      for (const e of effects) if (e.on !== 'Target' && x.alive && (struck.length > 0 || !power)) { if (e.on !== 'Ally') this.#apply(x, e, dealt); if (e.on !== 'User') { const p = this.partner(x); if (p) this.#apply(p, e, dealt); } }
      for (const d of struck) if (power && d.alive && x.alive && d.side !== s && m.kind === 'Physical') this.#sting(x, d);
    }
    if (strain > 0 && x.alive) { x.hp = Math.max(0, x.hp - strain); x.mustRest = true; x.strained = this.turn; this.#tell('Overexert', x, `${who} overexerts itself!`, strain); this.#faint(x); }
  }
  /** What a physical blow costs the one who landed it. */
  #sting(x, d) {
    const who = this.#name(d); if (d.trait === 'hotshell' && !d.used && this.canAfflict(x, 'Scorched')) { this.#trait(d, `${who}'s Hot Shell burns back!`); d.used = true; this.#afflict(x, 'Scorched', 2); } else if (d.trait === 'sporecoat' && !d.used && this.canAfflict(x, 'Blighted')) { this.#trait(d, `${who}'s Spore Coat bursts!`); d.used = true; this.#afflict(x, 'Blighted', 2); }
    else if (d.trait === 'prickly') { const n = Math.max(1, div(x.max, 12)); x.hp = Math.max(0, x.hp - n); this.#trait(d, `${this.#name(x)} is pricked!`); this.#tell('Damage', x, '', n); this.#wake(x); this.#faint(x); }
  }
  /** The damage done, or -1 if it never reached them. */
  #strike(x, d, m) {
    const who = this.#name(d); if (d.has('Veiled')) { d.conds = d.conds.filter(c => c.status !== 'Veiled'); this.#tell('Blocked', d, `${who} wasn't where it seemed.`, 0, { status: 'Veiled' }); return -1; }
    if (d.trait === 'emberheart' && m.element === 'Fire') { this.#trait(d, `${who}'s Fire Heart drinks in the flames.`); this.#shift(d, MIGHT, 2); this.#shift(d, SPIRIT, 2); return -1; }
    const suit = this.suit(x, d, m), n = this.hit(x, d, m), was = d.hp, held = d.trait === 'immovable' && was === d.max && n === was - 1, eased = d.trait === 'foresight' && !d.hit; d.hit = true; d.hp = Math.max(0, was - n);
    this.#tell('Damage', d, suit > 3 ? 'It strikes right at the weak spot!' : suit > 1.1 ? 'It strikes a weak spot!' : suit < .3 ? 'It hardly does a thing.' : suit < .9 ? 'It barely gets through.' : '', n, { moveKey: m.key, multiplier: suit });
    this.#wake(d); if (held && d.hp === 1) this.#trait(d, `${who} is Immovable. It holds on!`); if (eased) this.#trait(d, `${who} saw that coming.`); this.#faint(d);
    if (!d.alive && x.alive && x.trait === 'showoff' && d.side !== x.side && !this.over && this.teams[d.side].some(y => y.alive)) { this.#trait(x, `${this.#name(x)} is Showing off.`); this.#shift(x, MIGHT, 2); this.#shift(x, SPIRIT, 2); } return was - d.hp;
  }
  #apply(d, e, dealt) {
    if (!d.alive) return; const who = this.#name(d);
    switch (e.kind) {
      case 'Afflict': this.#afflict(d, e.status, e.value); break; case 'Shift': this.#shift(d, STATS.indexOf(e.stat), e.value); break;
      case 'Heal': if (d.hp >= d.max) this.#tell('Text', d, `${who} is already at full Vigor.`); else this.#heal(d, div(d.max * e.value, d.k.elder ? 200 : 100), `${who} recovers.`); break;
      case 'Drain': if (d.hp < d.max && dealt > 0) this.#heal(d, Math.max(1, div(dealt * e.value, 100)), `${who} drinks in some Vigor.`); break;
      case 'Recoil': if (dealt > 0) { const n = Math.max(1, div(dealt * e.value, 100)); d.hp = Math.max(0, d.hp - n); this.#tell('Damage', d, `${who} is hurt by the effort.`, n); this.#faint(d); } break;
      case 'Stamina': { const n = div(d.maxSta * e.value, 100), was = d.sta; d.sta = clamp(d.sta + n, 0, d.maxSta); if (d.sta !== was) this.#tell('StaminaChange', d, `${who} ${n > 0 ? 'gets some stamina back' : 'loses some stamina'}.`, d.sta - was); break; }
      case 'Cleanse': if (this.#drop(d, harmful) > 0) this.#tell('StatusEnd', d, `${who} feels clear again.`); break;
      case 'Ready': { let any = false; for (const k in d.hold) if (d.hold[k] > 0) { d.hold[k] = Math.max(0, d.hold[k] - e.value); any = true; } if (any) this.#tell('Text', d, `${who}'s moves are ready sooner.`); break; }
    }
  }
  /** Whether a condition would take hold of a fighter. */
  canAfflict(d, st) {
    if (!d.alive || d.has(st) && st !== 'Chilled' || st === 'Chilled' && d.has('Frozen') || st === 'None' || st === 'Slowed') return false;
    if (d.has('Sheltered') || harmful(st) && d.trait === 'steadylight' || st === 'Dazed' && (this.acting ? this.turn : this.turn + 1) <= d.rested) return false;
    return !(d.k.elder && st === 'Fading' || st === 'Scorched' && d.is('Fire') || (st === 'Chilled' || st === 'Frozen') && d.is('Ice') || st === 'Blighted' && d.is('Venom') || st === 'Dazed' && d.is('Mind'));
  }
  #afflict(d, st, turns) {
    const who = this.#name(d), clear = (...l) => { const n = d.conds.length; d.conds = d.conds.filter(c => !l.includes(c.status)); return n > d.conds.length; };
    if (!this.canAfflict(d, st)) { if (harmful(st) && d.trait === 'steadylight') this.#trait(d, `${who}'s Steady Light won't dim.`); return; }
    if (st === 'Chilled' && clear('Chilled')) st = 'Frozen'; if (st === 'Frozen') turns = FROZEN_TURNS;
    if (st === 'Scorched') clear('Chilled', 'Frozen'); if (st === 'Chilled' || st === 'Frozen') clear('Scorched'); if (st === 'Weary' && clear('Eager') || st === 'Eager' && clear('Weary')) { this.#tell('StatusEnd', d, `${who} feels like itself again.`, 0, { status: st === 'Weary' ? 'Eager' : 'Weary' }); return; }
    while (d.conds.length >= MAX_CONDITIONS) { const old = d.conds[0].status; this.#drop(d, c => c === old); } d.conds.push({ status: st, turns });
    const said = { Mending: 'begins to mend.', Veiled: 'slips behind a veil.', Sheltered: 'is sheltered from harm.', Eager: 'is eager to go!', Fading: `is fading. ${turns} turns left!`, Frozen: 'is frozen solid!' }; this.#tell('Status', d, `${who} ${said[st] ?? `is ${st.toLowerCase()}!`}`, turns, { status: st });
  }
  #shift(d, i, by) {
    const was = d.steps[i], n = clamp(was + by, -MAX_STEP, MAX_STEP), got = n - was, stat = STATS[i], who = this.#name(d); d.steps[i] = n;
    this.#tell('StatChange', d, got === 0 ? `${who}'s ${stat} won't go any ${by > 0 ? 'higher' : 'lower'}.` : `${who}'s ${stat} ${by > 0 ? by > 2 ? 'rises sharply' : by > 1 ? 'rises' : 'rises a little' : by < -2 ? 'falls sharply' : by < -1 ? 'falls' : 'falls a little'}.`, got, { stat });
  }
  #heal(d, n, text, item = '') { const was = d.hp; d.hp = Math.min(d.max, was + Math.max(1, n)); this.#tell('Heal', d, text, d.hp - was, { moveKey: item }); }
  #faint(d) { if (d.hp > 0 || d.gone || this.slotOf(d) < 0) return; d.conds = []; d.mustRest = false; this.#tell('Faint', d, `${this.#name(d)} is worn out.`); this.#judge(); }
  #flee() {
    this.tries++; const out = this.#out(), mine = Math.min(...out.filter(x => x.side === 0).map(x => x.speed)), theirs = Math.max(...out.filter(x => x.side === 1).map(x => x.speed));
    if (mine >= theirs || this.rng.percent(50 + 25 * this.tries)) { this.#end(2, 'You slip away.'); return true; } this.#emit('Text', 0, 0, "You can't get clear yet!"); return false;
  }

  // --- Lanterns ---
  #pull(w, key) { return pull(w.hp, w.max, key, { turn: this.turn, night: this.night, known: this.known.has(w.k.species), species: w.sp, level: w.k.level }, w.conds.map(c => c.status)); }
  /** The chance, 0 to 1, that this lantern, thrown next turn, would win over the wild kith at a spot (2 or 3). */
  chance(key, target = 2) { const w = this.foe(0, target); if (!w) return 0; this.turn++; const p = chance(this.#pull(w, key), this.known.size); this.turn--; return p; }
  #throw(s, key, target) {
    const w = this.at(1 - s, target - 2); if (!w) { this.#emit('Text', 0, this.slotOf(this.teams[0].find(x => x.alive && this.slotOf(x) >= 0)), "There's nobody left there. You keep the lantern."); return; }
    const p = this.#pull(w, key), hold = holds(p), shining = p < 255 && this.rng.float() < bright(p, this.known.size), slot = this.slotOf(w), who = this.#name(w), light = getLantern(key).name, o = { moveKey: key };
    this.#emit('Throw', 1, slot, shining ? `You toss a ${light}. It burns extra bright!` : `You toss ${light[0] === 'E' ? 'an' : 'a'} ${light}.`, 0, { moveKey: key, critical: shining });
    const need = shining ? 1 : 4; let held = 0; while (held < need && (p >= 255 || this.rng.float() < hold)) held++; const shows = Math.min(3, shining ? 1 : held);
    for (let i = 1; i <= shows; i++) this.#emit('Flicker', 1, slot, i === 1 ? 'The light flickers...' : '...and flickers...', i, o);
    if (held < need) { this.#emit('BreakFree', 1, slot, shows === 0 ? `${who} won't have it!` : shows === 1 ? `${who} steps back out!` : shows === 2 ? `${who} almost stayed!` : 'So close! The light goes out.', shows, o); return; }
    w.k.lantern = key; w.k.hp = w.hp; this.caught.push(w.k); w.gone = true; this.#emit('Bonded', 1, slot, `${displayName(w.k)} wants to travel with you!`, 0, o);
  }

  // --- The end of a turn ---
  #endTurn() {
    for (const x of this.#order()) {
      if (this.over) return; if (!x.alive) continue; const who = this.#name(x);
      for (const c of [...x.conds]) {
        if (!x.alive) break; if (!x.conds.includes(c)) continue; const n = c.status === 'Scorched' ? Math.max(1, div(x.max, 16)) : c.status === 'Blighted' ? Math.max(1, div(x.max, 8)) : 0;
        if (n > 0) { x.hp = Math.max(0, x.hp - n); this.#tell('Damage', x, `${who} is hurt by the ${c.status === 'Scorched' ? 'scorch' : 'blight'}.`, n, { status: c.status }); this.#wake(x); this.#faint(x); }
        if (c.status === 'Mending' && x.alive && x.hp < x.max) this.#heal(x, div(x.max, x.k.elder ? 20 : 10), `${who} mends a little.`); if (!x.alive) break;
        if (--c.turns <= 0) { this.#drop(x, q => q === c.status); if (c.status === 'Fading') { const left = x.hp; x.hp = 0; this.#tell('Damage', x, `${who} fades away.`, left, { status: 'Fading' }); this.#faint(x); } else this.#tell('StatusEnd', x, c.status === 'Chilled' || c.status === 'Veiled' ? '' : `${who} is no longer ${c.status.toLowerCase()}.`, 0, { status: c.status }); }
      }
      if (!x.alive) continue; if (x.trait === 'lampeater' && x.hp < x.max && this.#out().some(d => d.side !== x.side && d.conds.some(c => harmful(c.status)))) { this.#trait(x, `${who} feeds on the glow.`); this.#heal(x, div(x.max, 14), ''); }
    }
    if (this.over) return;
    for (const t of this.teams) for (const x of t) if (x.alive) { if (x.mustRest && x.strained < this.turn) x.mustRest = false; /* It spent the turn on something else, so it has caught its breath. */ x.sta = Math.min(x.maxSta, x.sta + Math.ceil(f(x.maxSta * f(.05))) + 1); if (this.slotOf(x) >= 0) for (const k in x.hold) if (x.hold[k] > 0) x.hold[k]--; }
    for (let s = 0; s < 2; s++) for (let i = 0; i < 2; i++) if (this.at(s, i)) this.#emit('TurnEnd', s, i);
    if (this.duel && this.turn >= DUEL_TURNS) {
      const score = s => f(this.teams[s].filter(x => x.alive).length * 1000 + f(total(this.teams[s].map(x => f(f(100 * x.hp) / x.max))))), breath = s => f(total(this.teams[s].map(x => f(x.sta / x.maxSta)))); let a = score(0), b = score(1);
      if (Math.abs(f(a - b)) <= f(.01)) { a = f(breath(0) * 10); b = f(breath(1) * 10); } this.#end(a > f(b + f(.01)) ? 0 : b > f(a + f(.01)) ? 1 : this.arrow, 'Time! The stronger team is still standing.');
    } else if (this.turn >= MAX_TURNS) this.#end(2, 'Both sides call it a draw.');
  }
  /** Whoever is still standing when the other side runs out has won, so the order things happen in matters. */
  #judge() { if (this.over) return; if (!this.teams[1].some(x => x.alive)) this.#end(this.caught.length > 0 ? 3 : 0, ''); else if (!this.teams[0].some(x => x.alive)) this.#end(1, ''); }
  #end(result, text) { if (this.over) return; this.over = true; this.result = result; this.#emit('End', result === 1 ? 1 : 0, 0, text, 0, { result }); }
  #finish() {
    this.acting = false; if (!this.over) for (let s = 0; s < 2; s++) for (let i = 0; i < 2; i++) if (this.needsSwap(s, i)) this.#emit('NeedSwap', s, i); for (const t of this.teams) for (const x of t) x.k.hp = x.hp; return this.ev;
  }
}
