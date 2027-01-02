// node tests/smooth.mjs : draws battles at 165 pictures a second while the rules step 60 times, as the game does it. Everything that moves must move a little in every picture, and evenly; and the battle must come out the same however often it is drawn.
import { Stage } from '../src/battle/index.js'; import { MAPS } from '../src/world/index.js'; import { walkable } from '../src/world/walk.js'; import { makeFoes, makeSave } from './stage-kit.js';
const STEP = 1 / 60, map = MAPS.dawdle, walk = walkable(map, 'all'); let bad = 0; const ok = (c, s) => { console.log((c ? 'ok     ' : 'WRONG  ') + s); if (!c) bad++; };
const engine = () => ({ size: { w: 480, h: 270, scale: 4 }, zoom() {}, lookAt() {}, lookBack() {}, heightAt: () => 0, project: (x, y, z, o = {}) => { o.x = x * 24; o.y = (z - y) * 24; return o; }, burst() {}, shake() {}, flash() {}, fade() {}, walkers() {}, addSprite: o => ({ ...o, alpha: 1, play() {}, setSheet() {}, remove() { this.gone = true; } }) });
/** One battle at so many pictures a second. each(stage) is called where a picture would be drawn. smooth: false shows it as it was before, step by step. */
function play(seed, hz, each, { smooth = true, kind = 'wild', lantern = false } = {}) {
  const save = makeSave({ level: 14, seed }), foes = makeFoes(kind, { seed, level: 12 }); let left = 0; const log = [], s = new Stage({ engine: engine(), input: null, audio: {}, save, kind, foes, trainer: kind === 'rival' ? { name: 'Etta' } : null, at: { x: 25, z: 70 }, map, walk, hour: 12, seed, pilot: (q, x) => { if (x) return -1; const a = q.battle.choose(0); if (lantern && !q.battle.needsSwap(0) && save.items.paper) a[q.battle.standing(0, 0) ? 0 : 1] = { type: 'Lantern', item: 'paper', target: 2 }; return a; } }), show = s.show.bind(s); s.show = function* (ev) { for (const e of ev) log.push(e.kind + e.side + e.slot + e.value + (e.view?.hp ?? '')); yield* show(ev); };
  for (let i = 0; i < 4e5 && !s.done; i++) { left += 1 / hz; while (left >= STEP - 1e-9) { s.step(STEP); left -= STEP; } if (s.done) break; s.between(smooth ? Math.max(0, left / STEP) : 1); each?.(s); }
  return JSON.stringify([s.outcome.result, s.outcome.xp, s.outcome.glimmer, s.outcome.usedItems, log, save.team.map(k => [k.species, k.level, k.xp, k.hp])]);
}
/** Follows one number while it is under way. Gives how many pictures it stood still in, and how uneven its steps are. */
function follow(read, smooth, o) {
  let last = null, run = [], still = 0, moves = 0, rough = 0, runs = 0; const close = () => { if (run.length > 12) { const d = run.slice(3, -3); runs++; for (let i = 0; i < d.length; i++) { moves++; if (Math.abs(d[i]) < 1e-7) still++; } for (let i = 1; i < d.length; i++) rough = Math.max(rough, Math.abs(d[i] - d[i - 1]) / Math.max(...d.map(Math.abs))); } run = []; };
  for (let seed = 1; seed <= 6; seed++) { play(seed, 165, s => { const v = read(s); if (v === null) { close(); last = null; return; } if (last !== null) run.push(v - last); last = v; }, { smooth, ...o }); close(); last = null; } return { still, moves, rough, runs };
}
const say = q => `${q.still} of ${q.moves} pictures without movement, steps differ by ${(q.rough * 100).toFixed(1)}% at most (${q.runs} moves)`;
// A lantern flies at one speed from side to side: every step should be the same.
const lamp = s => s.lamp && s.lamp.open === 0 && !s.lamp.lit && s.lamp.x > (s.me?.x ?? 0) + .4 && s.lamp.x < s.fighter(1, 0)?.home.x - .3 ? s.lamp.s.x : null;
let a = follow(lamp, false, { lantern: true }), b = follow(lamp, true, { lantern: true }); console.log('       lantern before: ' + say(a)); ok(b.runs > 3 && b.still === 0 && b.rough < .02, 'lantern: ' + say(b));
// Fighters run up and leap back, faster and slower on purpose, so steps may change, but never stop and go.
const dash = s => { const f = s.acting; return f && s.freeze <= 0 && Math.abs(f.ox) > .3 && Math.abs(f.ox) < Math.abs(f.reach ?? 9) ? f.sprite.x : null; };
a = follow(dash, false, { kind: 'rival' }); b = follow(dash, true, { kind: 'rival' }); console.log('       fighters before: ' + say(a)); ok(b.runs > 3 && b.still === 0 && b.rough < .35, 'fighters: ' + say(b));
const fx = s => { const f = s.fx.all[0]; return f && !f.over ? (s.seenFx !== f && (s.seenFx = f), f.s) : null; }, keep = s => { const f = s.keepFx && s.fx.all.includes(s.keepFx) ? s.keepFx : (s.keepFx = s.fx.all.find(q => q.t === 0) ?? null); return f && s.freeze <= 0 && f.t > 0 && f.t < f.dur - .05 ? f.s : null; }; void fx;
a = follow(keep, false); b = follow(keep, true); console.log('       effects before: ' + say(a)); ok(b.runs > 3 && b.still === 0 && b.rough < .1, 'effects: ' + say(b));
let same = 0, n = 0; for (let seed = 1; seed <= 30; seed++) { const kind = ['wild', 'rival', 'elder'][seed % 3], o = { kind, lantern: kind === 'wild' && seed % 2 === 0 }, one = play(seed, 60, null, o); for (const hz of [48, 120, 144, 165, 240]) { n++; if (play(seed, hz, null, o) === one) same++; } }
ok(same === n, `${same} of ${n} battles come out the same, event for event, at 48, 120, 144, 165 and 240 pictures a second as at 60`); process.exit(bad ? 1 : 0);
