// What opponents choose: wild kith by whim, rivals and Elders by looking one turn ahead. Use `battle.choose(side)`; nothing else here is for screens.
// Every `f` cuts a number to the precision C# works in, so that close calls fall the same way in both.
import { STATS, f } from './data.js';
import { MAX_STEP, harmful, picks, quick, step, strainPerPoint } from './battle.js';

/** @typedef {import('./battle.js').Battle} Battle */ /** @typedef {import('./battle.js').Fighter} Fighter */ /** @typedef {import('./battle.js').Action} Action */
/** @typedef {{a:Action, m:import('./data.js').Move|null, x:Fighter, score:number, when:number, dazes:number, hurt:number[]}} Choice */

/** How often, in percent, one of two wild kith holds back when you have only one left to stand against them. */
export const LONER_MERCY = 85;
/** What an opponent cares about, in points where a kith in full health is worth 110. The numbers were found by letting opponents play each other. */
const COST = 9, OVEREXERT = 14, REST = 30, REST_BASE = -4, SWAP = 20, SWAP_BASE = -17, LIFT = 7, GUARD = 4.5, QUICKEN = 9, DRAIN = .5, MEND = f(.9), THREAT = .5, DAZE = 30, FREEZE = 34, CHILL = 10, STANDING = 32, CURVE = f(.8), DOOMED = f(.45), BLIGHT = 9;
/** How far a side's judgement can wander, in the same points. */
const SLIP_EXPERT = 5, SLIP_RIVAL = 90;
const SWIFT = 4, clamp = (x, lo, hi) => Math.min(hi, Math.max(lo, x)), sum = l => { let n = 0; for (const x of l) n += x; return n; };

/** @param {Battle} b @param {number} s @returns {(Action|null)[]} */
export function chooseFor(b, s) {
  /** @type {(Action|null)[]} */ const r = [null, null]; if (b.over) return r;
  if (b.needsSwap(0) || b.needsSwap(1)) { const used = []; for (let i = 0; i < 2; i++) if (b.needsSwap(s, i)) { const to = bestIn(b, s, used); if (to >= 0) { used.push(to); r[i] = { type: 'Swap', index: to }; } } return r; }
  const elder = b.teams[s].some(x => x.k.elder), whims = b.wild && s === 1 && !elder, slip = b.expert || b.duel || s === 0 ? SLIP_EXPERT : SLIP_RIVAL;
  const opts = [0, 1].map(i => { const x = b.at(s, i); return x ? options(b, s, i, x, !whims) : []; });
  if (whims) {
    // Two against one isn't much of a game, so mostly one of them just watches.
    const shy = b.at(s, 0) && b.at(s, 1) && b.teams[1 - s].filter(x => x.alive).length === 1 && b.rng.percent(LONER_MERCY) ? b.rng.int(2) : -1;
    for (let i = 0; i < 2; i++) if (i === shy) r[i] = { type: 'Rest' }; else if (opts[i].length > 0) { const w = opts[i].map(o => whim(b, o)); let roll = f(b.rng.float() * f(sum(w))), k = 0; while (k < w.length - 1 && (roll = f(roll - w[k])) > 0) k++; r[i] = opts[i][k].a; } return r;
  }
  // How much each foe can do to us next, and which of ours are about to go.
  const threat = [0, 0], danger = [0, 0];
  for (let i = 0; i < 2; i++) { const d = b.at(1 - s, i); if (d && !d.mustRest && !d.has('Frozen') && !d.has('Dazed')) for (let j = 0; j < 2; j++) { const me = b.at(s, j); if (me) { const n = best(b, d, me); danger[j] = f(danger[j] + n); threat[i] = Math.max(threat[i], loss(me, n)); } } }
  for (let i = 0; i < 2; i++) for (const o of opts[i]) judge(b, s, o, danger[i] >= o.x.hp);
  const last = b.bench(1 - s) === 0, all4 = [0, 1, 2, 3].map(i => b.at(i >> 1, i & 1)); let top = -Infinity;
  for (const x of opts[0].length ? opts[0] : [null]) for (const y of opts[1].length ? opts[1] : [null]) {
    if (x?.a.type === 'Swap' && y?.a.type === 'Swap' && x.a.index === y.a.index) continue;
    let sc = f(f((x?.score ?? 0) + (y?.score ?? 0)) + f(b.rng.float() * slip)), all = last;
    for (let i = 0; i < 4; i++) {
      const d = all4[i]; if (!d) continue; const n0 = x?.hurt[i] ?? 0, n1 = y?.hurt[i] ?? 0, n = n0 + n1; if (n > 0 && n < d.hp && (x?.dazes === i || y?.dazes === i)) sc = f(sc - DAZE);
      const ours = i >> 1 === s; if (!ours && n < d.hp) all = false; if (n === 0) continue; if (ours) { sc = f(sc - f(f(1.3) * loss(d, n))); continue; } sc = f(sc + loss(d, n));
      // Stopping a foe before it moves is worth what it would have done.
      const w0 = x?.when ?? 0, w1 = y?.when ?? 0, when = n0 >= d.hp && n1 >= d.hp ? Math.max(w0, w1) : n0 >= d.hp ? w0 : n1 >= d.hp ? w1 : Math.min(w0, w1); if (n >= d.hp && when > d.speed) sc = f(sc + f(THREAT * threat[i & 1]));
    }
    if (all) sc = f(sc + 300); if (sc > top) { top = sc; r[0] = x?.a ?? null; r[1] = y?.a ?? null; }
  }
  return r;
}
/** @returns {Choice} */
const choice = (x, a, m = null) => ({ a, m, x, score: 0, when: 0, dazes: -1, hurt: [0, 0, 0, 0] });
function options(b, s, slot, x, smart) {
  const l = [choice(x, { type: 'Rest' })];
  if (!x.mustRest && !x.has('Frozen') && !x.has('Dazed')) for (let i = 0; i < x.moves.length; i++) {
    const m = x.moves[i]; if ((x.hold[m.key] ?? 0) > 0) continue; const t = b.targets(s, slot, m); if (t.length === 0) continue;
    if (!picks(m)) l.push(choice(x, { type: 'Move', index: i, target: t[0] }, m)); else for (const to of t) if (to >= 2) l.push(choice(x, { type: 'Move', index: i, target: to }, m));
  }
  // A poor matchup is worth leaving, but not over and over.
  if (smart && b.bench(s) > 0 && !x.has('Rooted') && b.turn - x.entered >= 2) { const to = bestIn(b, s, []); if (to >= 0) l.push(choice(x, { type: 'Swap', index: to })); }
  return l;
}
/** Wild kith mostly do what comes naturally, but they aren't daft: they don't try what can't work, and they rest before they drop. */
function whim(b, o) {
  const x = o.x, m = o.m; if (!m) return x.sta < x.maxSta * .25 ? 3 : x.sta < x.maxSta * .5 ? .5 : f(.05); const strain = Math.max(0, b.costOf(x, m) - x.sta) * strainPerPoint(x.k.level); if (strain * 3 >= x.hp) return 0; let w;
  if (m.kind === 'Support') { const at = picks(m) ? [b.foe(x.side, o.a.target)] : b.targets(x.side, b.slotOf(x), m).map(t => b.spot(x.side, t)), good = f(sum(m.effects.map(e => e.on === 'Target' ? f(sum(at.map(d => value(b, d, e, d.side === x.side, 0)))) : value(b, x, e, true, 0)))); w = good > 4 ? f(.8) : f(.05); }
  else { const suit = picks(m) ? b.suit(x, b.foe(x.side, o.a.target), m) : 1; w = suit <= 0 ? f(.05) : suit > 1.1 ? 2 : suit < .9 ? f(.8) : f(1.4); }
  return strain > 0 ? f(w * f(.1)) : w;
}
/** What a kith is worth to its side with this much Vigor left: a good deal just for standing, and the last of its Vigor most of all. */
const life = (hp, max) => hp <= 0 ? 0 : f(STANDING + f((110 - STANDING) * f(Math.pow(f(hp / max), CURVE))));
const loss = (d, n) => f(life(d.hp, d.max) - life(d.hp - n, d.max));
/** The longer it goes on, the less anyone feels like putting it off. */
const patience = b => clamp(f(f(1.4) - f(b.turn / 30)), 0, 1);
function judge(b, s, o, doomed) {
  const x = o.x, left = f(x.sta / x.maxSta);
  if (o.a.type === 'Rest') { o.score = x.mustRest ? 0 : f(f(f(f(REST * f(1 - left)) * f(1 - left)) + REST_BASE) + (x.trait === 'snailpace' ? f(f(f(.8) * f(life(Math.min(x.max, f(x.hp + f(x.max / 12))), x.max) - life(x.hp, x.max))) * patience(b)) : 0)); if (doomed) o.score = f(o.score * f(.3)); return; }
  if (o.a.type === 'Swap') { o.score = f(f(f(f(SWAP * f(Math.log(f(match(b, s, b.teams[s][o.a.index]) / Math.max(f(.01), match(b, s, x)))))) + SWAP_BASE) + (doomed ? 6 : 0)) + (x.conds.some(c => c.status === 'Fading' && c.turns < 2) ? 60 : 0)); return; }
  const m = o.m; o.when = m.pace === 'First' ? 1e9 : m.pace === 'Last' ? 0 : f(x.speed * quick(m.pace)); const cost = b.costOf(x, m); let sc = f(f(f(-COST * Math.min(cost, x.sta)) / x.maxSta) * f(f(1.7) - left));
  if (cost > x.sta) sc = f(sc - f(OVEREXERT + f(f(1.3) * loss(x, (cost - x.sta) * strainPerPoint(x.k.level)))));
  const join = b.joined(x, m), help = doomed && o.when < 1e8 ? DOOMED : 1, effects = join ? [...m.effects, ...join.extra] : m.effects;
  const against = d => {
    const n = d.has('Veiled') ? 0 : b.hit(x, d, m), i = d.side * 2 + b.slotOf(d); if (n > 0) o.hurt[i] = n; for (const e of effects) if (e.on === 'Target' && (m.power === 0 || n > 0)) sc = f(sc + f(help * value(b, d, e, d.side === s, n)));
    if (n > 0 && m.kind === 'Physical' && (d.trait === 'prickly' || d.trait === 'hotshell' || d.trait === 'sporecoat')) sc = f(sc - 5); if (n === 0 && m.power > 0) sc = f(sc + (d.has('Veiled') ? 9 : -12));
    if (n > 0 && d.has('Dazed') && n < d.hp && d.side !== s) sc = f(sc - f(f(.7) * DAZE)); for (const e of effects) if (e.kind === 'Afflict' && e.status === 'Dazed' && e.on === 'Target') o.dazes = i;
  };
  if (picks(m)) against(b.foe(s, o.a.target)); else for (const t of b.targets(s, b.slotOf(x), m)) against(b.spot(s, t));
  for (const e of effects) {
    if (e.kind === 'Drain' && e.on === 'User') { sc = f(sc + f(DRAIN * f(life(Math.min(x.max, f(x.hp + f(sum(o.hurt) * e.value / 100))), x.max) - life(x.hp, x.max)))); continue; }
    if (e.on === 'User' || e.on === 'OwnSide') sc = f(sc + f(help * value(b, x, e, true, 0))); if (e.on === 'Ally' || e.on === 'OwnSide') { const p = b.partner(x); if (p) sc = f(sc + f(help * value(b, p, e, true, 0))); }
  }
  o.score = sc;
}
/** What an effect on somebody is worth to whoever causes it. `also` is damage that lands with it. */
function value(b, d, e, friend, also) {
  const left = f(Math.max(0, d.hp - also) / d.max); if (left <= 0) return 0; const breath = f(d.sta / d.maxSta);
  switch (e.kind) {
    case 'Heal': return friend ? f(f(MEND * patience(b)) * f(life(Math.min(d.max, f(d.hp + f(d.max * e.value / 100))), d.max) - life(d.hp, d.max))) : 0;
    case 'Cleanse': return friend && d.conds.some(c => harmful(c.status)) ? 15 : 0;
    case 'Stamina': return friend ? f(Math.min(f(1 - breath), f(e.value / 100)) * 60) : f(f(-e.value * f(.4)) * f(2 - breath));
    case 'Recoil': return -12;
    case 'Ready': return Object.values(d.hold).some(h => h > 0) ? 7 : 0;
    case 'Shift': { const i = STATS.indexOf(e.stat); return f(f(f(f((friend ? 1 : -1) * patience(b) * useful(b, d, i, e.value)) * e.value) * (Math.abs(d.steps[i] + e.value) > 4 ? f(.3) : 1)) * left); }
    case 'Afflict': return !b.canAfflict(d, e.status) ? 0 : f((harmful(e.status) !== friend ? 1 : -1) * f(f(.35) + f(f(.65) * left)) * worth(b, d, e, left, breath));
    default: return 0;
  }
}
function worth(b, d, e, left, breath) {
  switch (e.status) {
    case 'Blighted': return BLIGHT * e.value;
    case 'Scorched': return 8 * e.value;
    case 'Dazed': return d.has('Blighted') || d.has('Scorched') ? 0 : DAZE;
    case 'Chilled': return d.has('Chilled') ? FREEZE : CHILL;
    case 'Frozen': return FREEZE;
    case 'Weary': return 11;
    case 'Fading': return b.bench(d.side) > 0 ? 14 : 34;
    case 'Mending': return f(f(f(f(1 - left) * 34) * patience(b)) + 2);
    case 'Eager': return f(6 + f(10 * f(1 - breath)));
    case 'Veiled': return 20;
    case 'Rooted': return b.bench(d.side) > 0 ? 7 : 0;
    case 'Alone': return b.partner(d) ? 6 : 0;
    case 'Unmoored': return 4;
    default: return 6;
  }
}
/** A lift to a stat nobody uses is worth little. */
function useful(b, d, i, by) {
  const now = d.steps[i]; if (clamp(now + by, -MAX_STEP, MAX_STEP) === now) return 0;
  if (i === SWIFT) { const was = d.speed, then = f(f(was / step(now)) * step(now + by)); let turns = f(.15); for (let j = 0; j < 2; j++) { const x = b.at(1 - d.side, j); if (x && was < x.speed !== then < x.speed) turns = f(turns + 1); } return f(f(turns / Math.abs(by)) * QUICKEN); }
  const kind = i === 1 || i === 2 ? 'Physical' : 'Mystic', hits = x => x.moves.some(m => m.kind === kind && m.power > 0); if (i === 1 || i === 3) return hits(d) ? LIFT : 0;
  let n = 0; for (let j = 0; j < 2; j++) { const x = b.at(1 - d.side, j); if (x && hits(x)) n++; } return n * GUARD;
}
/** The most one could do to another with a single move. */
function best(b, x, d) { let n = 0; for (const m of x.moves) if (m.power > 0) n = Math.max(n, f(b.hit(x, d, m) * (b.slotOf(x) >= 0 && (x.hold[m.key] ?? 0) > 0 ? f(.8) : 1))); return n; }
/** How well one of ours stands up to the foes out there now: above 1 is good. */
function match(b, s, me) {
  let x = 0, n = 0; for (let i = 0; i < 2; i++) { const d = b.at(1 - s, i); if (d) { x = f(x + f(f(f(Math.min(best(b, me, d), d.hp) / d.max) + f(.15)) / f(f(Math.min(best(b, d, me), f(me.hp * 1.5)) / Math.max(1, me.hp)) + f(.15)))); n++; } } return n === 0 ? 1 : f(x / n);
}
function bestIn(b, s, not) { let who = -1, top = -1; for (const x of b.teams[s]) if (x.alive && !b.field[s].includes(x.index) && !not.includes(x.index)) { const v = match(b, s, x); if (v > top) { top = v; who = x.index; } } return who; }
