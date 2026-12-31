// The rules in JavaScript against the C# they came from, number by number, and then on their own.
//   node game/tests/rules.mjs              everything (about a minute)
//   node game/tests/rules.mjs battle 17    every event of one battle, to compare with: dotnet run -c Release --project game/tools/proof -m:1 -- battle 17
// game/tests/proof/rules.json.gz is written by game/tools/proof. Each battle has a fingerprint for every turn: of every event, view, forecast and choice in it, as text.
import { readFileSync } from 'node:fs'; import { gunzipSync } from 'node:zlib';
import { STATS, allSpecies, elders, getMove, getSpecies, items, lanterns, moves } from '../src/rules/data.js';
import { Battle } from '../src/rules/battle.js'; import { Rng, hash, hash32 } from '../src/rules/rng.js'; import * as K from '../src/rules/kith.js'; import * as L from '../src/rules/lanterns.js'; import * as S from '../src/rules/spawn.js'; import * as P from '../src/rules/shop.js'; import * as V from '../src/rules/save.js';

const f32 = new Float32Array(1), i32 = new Int32Array(f32.buffer), bits = x => (f32[0] = x, i32[0]), from = b => (i32[0] = b, f32[0]);
function print(s) { let a = 0x811C9DC5, b = 0x1234567; for (let i = 0; i < s.length; i++) { const c = s.charCodeAt(i); a = Math.imul(a ^ c, 0x01000193); b = Math.imul(b ^ c, 0x5BD1E995); b ^= b >>> 13; } const h = x => (x >>> 0).toString(16).padStart(8, '0'); return h(a) + h(b); }
const one = b => b ? 1 : 0, Bool = b => b ? 'True' : 'False';
const kithText = k => `${k.species},${k.level},${k.xp},${k.hp},${k.temperament},${one(k.prismatic)},${one(k.elder)},[${k.talents.join(' ')}],[${k.training.join(' ')}],[${k.moves.join(' ')}],[${K.getStats(k).join(' ')}],${k.nickname},${k.lantern}`;
const viewText = v => !v ? '-' : `${v.slot},${v.species},${v.name},${v.level},${one(v.prismatic)},${one(v.elder)},${v.hp}/${v.maxHp},${v.stamina}/${v.maxStamina},[${v.holds.join(' ')}],${one(v.spent)},[${v.steps.join(' ')}],[${v.conditions.map(c => c.status + c.turns).join(' ')}],${v.teamIndex},${v.teamAlive}/${v.teamSize}`;
const eventText = e => `${e.kind}|${e.side}${e.slot}|${e.text}|${e.moveKey}|${e.value}|${e.targetSide},${e.targetSlot}|${bits(e.multiplier)}|${one(e.critical)}|${e.status}|${e.stat}|${e.result}|${viewText(e.view)}`;
const actText = a => !a ? '-' : `${a.type}${a.type === 'Move' || a.type === 'Swap' ? a.index : 0}>${a.type === 'Move' ? a.target : 2}`;
const TYPES = ['Move', 'Rest', 'Swap', 'Lantern', 'Item', 'Flee'];

const o = JSON.parse(gunzipSync(readFileSync(new URL('./proof/rules.json.gz', import.meta.url)))); const only = process.argv[2] === 'battle' ? +process.argv[3] : -1; let failed = 0;
function check(name, n, wrong, more = '') { if (wrong.length) failed++; console.log(`${wrong.length ? 'DIFFERENT' : 'same     '} ${name}: ${n}${wrong.length ? `, ${wrong.length} not the same, first ${wrong.slice(0, 6).join(', ')}` : ''}${more}`); }
const unlike = (l, make) => l.flatMap((x, i) => make(x, i) ? [] : [i]);

/** Replays one battle and gives its fingerprints. */
function play(t, i, say = () => {}) {
  const make = k => ({ id: '', species: k[0], level: k[1], xp: k[2], hp: k[3], temperament: k[4], prismatic: !!k[5], elder: !!k[6], nickname: k[7], talents: [...k[8]], training: [...k[9]], moves: k[10].split(' '), bondedAt: '', bondedBy: '', lantern: '' });
  const a = t.a.map(make), foes = t.b.map(make), g = new Battle(a, foes, { wild: t.kind === 0 || t.kind === 2, seed: t.seed, flat: t.kind === 4, duel: t.kind >= 3, losses: t.losses, night: !!t.night, known: t.known, expert: !!t.expert });
  let cur = '', out = ''; const line = s => { cur += s + '\n'; say(s); }, tell = l => { for (const e of l) line(eventText(e)); }, close = () => { out += print(cur); cur = ''; }; let at = 0; tell(g.start()); close();
  for (let guard = 0; !g.over && guard < 700; guard++) {
    let b = ''; for (let s = 0; s < 2; s++) for (let q = 0; q < 2; q++) { if (s === 0 && q === 1) g.nextIn = guard % 4 - 1; b += `${Bool(g.needsSwap(s, q))} ${Bool(g.standing(s, q))} ${g.activeIndex(s, q)} `; if (!g.standing(s, q)) continue; for (let m = 0; m < 4; m++) { b += `${g.cost(s, q, m)} ${g.strain(s, q, m)} ${Bool(g.teamsUp(s, q, m))} `; for (let x = 0; x < 4; x++) b += `${g.forecast(s, q, m, x)} ${bits(g.suits(s, q, m, x))} `; } }
    line(b); g.nextIn = -1; const x = g.choose(0), y = g.choose(1); line(`${actText(x[0])} ${actText(x[1])} ${actText(y[0])} ${actText(y[1])}`);
    while (at < t.acts.length && t.acts[at][0] === guard) { const [, s, q, n] = t.acts[at++], act = n && { type: TYPES[n[0]], index: n[1], item: n[2], target: n[3] }; line(g.whyNot(s, q, act)); (s === 0 ? x : y)[q] = act; }
    tell(g.resolve(x, y)); close();
  }
  line(`${g.result} ${g.turn} ${g.caught.length}`); if (t.kind !== 4) P.shareXp(a, foes.filter(k => k.hp <= 0 || g.caught.includes(k)), g.fought, 60); for (const k of [...a, ...foes]) line(kithText(k)); close(); return out;
}
if (only >= 0) { play(o.battles[only], only, console.log); process.exit(0); }

// --- Against the C# ---
check('random numbers, seeds', o.seeds.length, unlike(o.seeds, (s, n) => { s = BigInt(s); const r = new Rng(s), l = [hash(s), hash(s, 3, -5), hash32(1, s)]; for (let i = 0; i < 200; i++) l.push(i % 5 === 0 ? r.next() : i % 5 === 1 ? r.int(i + 1) : i % 5 === 2 ? r.range(-i, i) : i % 5 === 3 ? bits(r.float()) : Bool(r.percent(i % 101))); return print(l.join(' ')) === o.numbers[n]; }));
check('kith made, 51 species x 100 levels x 3, with all their stats', o.kith.length * 300, unlike(o.kith, (want, n) => { const s = n + 1; let b = ''; for (let lv = 1; lv <= 100; lv++) { b += K.xpForLevel(s, lv) + ' '; for (let i = 0; i < 3; i++) { const k = K.createKith(s, lv, s * 7919 + lv * 31 + i * 1000003, i === 1); if (i === 2) { k.elder = true; k.hp = K.maxHp(k); } b += kithText(k) + ';'; } } return print(b) === want; }));
check('xp for every foe, level and learner', o.xp.length * 40000, unlike(o.xp, (want, n) => { const l = []; for (let lv = 1; lv <= 100; lv++) for (let y = 1; y <= 100; y++) for (let q = 0; q < 4; q++) l.push(K.xpReward({ species: n + 1, level: lv, elder: q > 1 }, y, q % 2 === 1)); return print(l.join(' ') + ' ') === want; }));
check('kith grown, 20 times each: training, levels, moves, new forms', o.grown.length, unlike(o.grown, (want, i) => {
  const all = allSpecies.length, r = new Rng(hash(i, 501)), k = K.createKith(r.range(1, all), r.range(1, 60), i); if (i % 9 === 0) k.hp = 0; if (i % 4 === 0) k.moves.pop(); let b = kithText(k); const cap = r.range(10, 100);
  for (let n = 0; n < 20; n++) { const foe = K.createKith(r.range(1, all), Math.min(100, Math.max(1, k.level + r.range(-6, 12))), i + n * 77); foe.elder = r.int(12) === 0; if (r.int(3) > 0) K.train(k, foe); const g = K.addXp(k, K.xpReward(foe, k.level, r.int(2) === 0) * r.range(1, 9), cap); b += `|${g.levelsGained},${g.learnedMoves.join(' ')},${g.pendingMoves.join(' ')},${g.evolvedFrom},${g.evolvedTo}|${kithText(k)}`; for (const m of g.pendingMoves) if (r.int(2) === 0) k.moves[r.int(k.moves.length)] = m; k.moves = [...new Set(k.moves)]; }
  return print(b + '|' + K.knowableMoves(k).sort().join(' ')) === want;
}));
check('broken kith put right', o.broken.length, unlike(o.broken, ([k, own, max, want]) => K.sanitize(k, { own: !!own, maxLevel: max }) ? print(kithText(k)) === want : want === ''));
{ // MathF.Pow and Math.pow round the last bit of a few numbers differently. That is the only thing allowed to differ, and only by that bit.
  let near = 0; const wrong = unlike(o.pulls, ([hp, max, key, turn, night, known, sp, level, st, many, ...want]) => { const p = L.pull(hp, max, key, { turn, night: !!night, known: !!known, species: getSpecies(sp), level }, st), got = [p, L.bright(p, many), L.holds(p), L.chance(p, many)].map(bits); if (got[0] !== want[0] || got[1] !== want[1]) return false; const d = Math.max(Math.abs(got[2] - want[2]), Math.abs(got[3] - want[3])); if (d > 0) near++; return d <= 4; }); check('lanterns thrown, pull and chances', o.pulls.length, wrong, near ? ` (${near} chances differ in the last bits of a float: Math.pow)` : '');
}
{ let n = 0, special = 0; const wrong = unlike(o.lands, z => { let b = ''; for (let i = 0; i < 1500; i++) { n++; const m = S.draw(z.spawns, { min: z.min, max: z.max, time: z.night ? 'night' : 'day', seed: hash(z.land, i, z.night ? 1 : 0), pairs: z.pairs }); b += (m.notable ? 1 : 0) + m.kith.map(kithText).join('') + ';'; if (m.kith[0].species === 24 || m.kith[0].prismatic) special++; } return print(b) === z.got && S.pairPercent(z.lowest) === z.pairs; }); check('meetings, in every land by day and night', n, wrong, ` (${special} prismatic or mythic)`); }
check('walks through thickets', o.walks.length, unlike(o.walks, (want, i) => { const r = new Rng(hash(i, 504)), w = new S.Footsteps(() => r.float()), q = new Rng(hash(i, 505)), l = []; for (let n = 0; n < 3000; n++) if (w.step(q.float() * (n % 50 === 0 ? 6 : Math.fround(.4)), n % 300 > 20)) { l.push(n); if (q.int(4) === 0) w.rest(); } return l.join(' ') === want; }));
check('visits to the shop', o.shop.length, unlike(o.shop, (want, i) => {
  const r = new Rng(hash(i, 506)), d = V.newSave(); d.glimmer = r.int(2) === 0 ? r.int(300) : r.int(9000); d.sigils = r.int(256); if (r.int(6) === 0) d.items = {}; if (r.int(9) === 0) d.items.paper = 998; const many = r.range(1, 6); for (let n = 0; n < many; n++) d.team.push(K.createKith(r.range(1, allSpecies.length), r.range(1, 60), i + n)); const g = P.sigilPrize(d, r.range(1, 60)), l = [`${P.lossCost(d)} ${P.wildPrize(d.team)} ${P.rivalPrize(d.team)} (${g.glimmer}, ${g.lantern}, ${g.count}) ${V.sigilCount(d)}`];
  l.push(Bool(P.buy(d, items[r.int(3)].key))); const lan = lanterns[r.int(9)]; l.push(Bool(P.buy(d, lan.key, r.range(1, 12)))); l.push(P.rest(d, r.int(2) === 0)); l.push(`${d.glimmer} ${Object.entries(d.items).filter(x => x[1] > 0).sort((a, b) => a[0] < b[0] ? -1 : 1).map(x => x[0] + x[1]).join(' ')}`); return print(l.join('|')) === want;
}));
const t0 = performance.now(), wrong = unlike(o.battles, (t, i) => play(t, i) === t.prints), T = o.totals; check('battles, every event of every turn', o.battles.length, wrong, ` (${T.turns} turns, ${T.events} events, ${T.species} species, ${T.moves} of ${moves.size} moves, ${T.single} one against one, ${T.caught} befriended, ${T.levels} levels gained, ${T.evolved} new forms; ${((performance.now() - t0) / 1000).toFixed(1)} s)`);

// --- On their own: 20,000 battles with every kind of choice. They end, and no number leaves its bounds. ---
{
  const bad = new Map(), no = (w, i) => bad.set(w, bad.get(w) ?? i), ends = [0, 0, 0, 0], N = 20000; let turns = 0, longest = 0, afters = 0; const t1 = performance.now(), whole = Number.isInteger;
  for (let i = 0; i < N; i++) {
    const r = new Rng(hash(i, 9001)), lv = r.range(2, 60), kind = r.int(4), mk = n => Array.from({ length: n }, () => K.createKith(r.range(1, 51), Math.max(2, Math.min(60, lv + r.range(-3, 3))), r.int(1 << 30), r.int(20) === 0)), d = V.newSave('Test'); d.team = mk(r.range(1, 6)); for (let n = r.int(10); n > 0; n--) if (n < 9) d.chapters.push(n); d.glimmer = r.int(2000); d.sigils = r.int(256);
    const elder = kind === 3 ? r.int(8) : undefined, foes = kind === 3 ? [K.createElder(elder)] : mk(kind === 0 ? r.range(1, 2) : r.range(1, 6)), b = new Battle(d.team, foes, { wild: kind === 0 || kind === 3, seed: r.int(1 << 30), duel: kind === 2, night: i % 2 === 0, known: d.befriended }), shown = new Map(); let guard = 0;
    const see = l => { for (const e of l) { const v = e.view; if (typeof e.text !== 'string' || /undefined|NaN|null/.test(e.text) || !whole(e.value) || !(e.multiplier >= 0 && e.multiplier <= 4)) no('a broken event', i); if (!v) continue; if (!(whole(v.hp) && v.hp >= 0 && v.hp <= v.maxHp)) no('hp out of bounds', i); if (!(whole(v.stamina) && v.stamina >= 0 && v.stamina <= v.maxStamina)) no('stamina out of bounds', i); if (v.steps.some(s => !(Math.abs(s) <= 8)) || v.conditions.length > 2 || v.conditions.some(c => c.turns < 0) || v.holds.some(h => h < 0)) no('steps, conditions or holds out of bounds', i); const key = e.side * 10 + v.teamIndex, was = shown.get(key); if (was && e.kind !== 'Switch' && (was.hp !== e.before.hp || was.stamina !== e.before.stamina)) no('before is not what was shown last', i); shown.set(key, v); } };
    see(b.start()); while (!b.over && guard++ < 400) {
      const x = b.choose(0), y = b.choose(1); if (i % 2) for (let q = 0; q < 2; q++) if (r.int(4) === 0) x[q] = [{ type: 'Move', index: r.int(4), target: r.int(4) }, { type: 'Swap', index: r.int(6) }, { type: 'Lantern', item: lanterns[r.int(8)].key, target: 2 + r.int(2) }, { type: 'Item', item: items[r.int(3)].key, target: r.int(2) }, { type: 'Flee' }, null, { type: 'Move' }][r.int(7)];
      see(b.resolve(x, y));
    }
    if (!b.over) no('a battle that never ends', i); ends[b.result]++; turns += b.turn; longest = Math.max(longest, b.turn); if (kind === 2) continue;
    const cap = Math.max(V.levelCap(d), ...d.team.map(k => k.level), ...b.caught.map(k => k.level)); for (const a of P.settle(d, b, { rival: kind === 1 ? 'Etta' : undefined, elder })) { afters++; if (/undefined|NaN/.test(a.text)) no('a broken text after a battle', i); } if (d.glimmer < 0) no('glimmer below zero', i);
    for (const k of [...d.team, ...d.den]) { const copy = JSON.parse(JSON.stringify(k)); if (k.hp < 0 || k.hp > K.maxHp(k) || k.level > cap || k.training.some(t => t > 252) || k.moves.length > 4) no('a kith out of bounds', i); if (!K.sanitize(copy, { own: true }) || JSON.stringify(copy) !== JSON.stringify(k)) no('a saved kith comes back changed', i); }
  }
  if (bad.size) failed++; console.log(`${bad.size ? 'WRONG    ' : 'sound    '} ${N} battles in JavaScript alone: ${turns} turns, the longest ${longest}, ended won ${ends[0]}, lost ${ends[1]}, fled or drawn ${ends[2]}, befriended ${ends[3]}, ${afters} things after them; ${((performance.now() - t1) / 1000).toFixed(1)} s${[...bad].map(([w, i]) => `\n    ${w}, first in battle ${i}`).join('')}`);
}
process.exit(failed ? 1 : 0);
