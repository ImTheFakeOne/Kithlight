// Battles, for the rest of the game. Two ways in, one stage: `fight` for a game that runs in steps, `startBattle` for a promise.
import { Stage } from './stage.js'; import { loadArt } from './pix.js';
export { Stage, loadArt };
/** Plays a battle inside the game's own routines: `const r = yield* fight(game, {...})`. While it runs, game.battle is the stage: call game.battle.draw(ctx) once a picture, after the world and before windows.
 *  o: { foes, wild, rival:name, prize, elder:index, who:actor, spot:{x,z}, actors:[], lose:text }. Lanterns and items used, xp, glimmer and new kith are already in game.save when it ends.
 *  Gives { result, won, lost, ran, caught:[kith], threw, xp, glimmer, usedItems, after }. */
export function* fight(game, o) {
  loadArt(game.base ?? '');
  const p = game.player, at = o.spot ?? { x: p.x, z: p.z }, who = o.who, elder = o.elder, kind = elder !== undefined || o.foes.some(k => k.elder) ? 'elder' : o.rival !== undefined ? 'rival' : 'wild';
  const stage = game.battle = new Stage({ engine: game.engine, input: game.input, audio: game.audio, save: game.save, settings: game.settings ?? {}, map: game.map, hour: game.hour, night: game.night, flags: game.flags ?? game.save.flags, walk: game.ground?.walk, kind, foes: o.foes, elder, prize: o.prize, at, place: game.map.name, keeper: p.sheet ?? 'folk/keeper', trainer: kind === 'rival' ? { name: o.rival, sheet: who?.sheet, x: who?.x, z: who?.z, lose: o.lose } : null, hide: [p, game.follower, who, ...(o.actors ?? [])].map(a => a?.sprite).filter(Boolean), others: [...(game.people?.all ?? []).map(a => ({ sprite: a.sprite, x: a.x, z: a.z })), ...(game.wild?.all ?? []).map(a => ({ sprite: a.sprite, x: a.x, z: a.z, wild: true }))].filter(a => a.sprite && a.sprite !== who?.sprite && !(o.actors ?? []).some(b => b.sprite === a.sprite)), pilot: o.pilot, seed: o.seed });
  try { while (!stage.done) { stage.step(game.dt || 1 / 60); if (!stage.done) yield; } return { ...stage.outcome, zone: o.zone }; } finally { stage.close(); if (game.battle === stage) game.battle = null; game.input?.eat?.(); }
}
/** The same as a promise that also has step(dt), draw(ctx) and close(). { engine, input, audio, ui, save, kind, foes, trainer, at, map, hour } -> { result, caught, xp, glimmer, usedItems }. */
export function startBattle(o) { const stage = new Stage(o); let done, no; const r = new Promise((a, b) => { done = a; no = b; }); return Object.assign(r, { stage, step(dt) { if (stage.done) return; try { stage.step(dt); } catch (e) { stage.close(); no(e); return; } if (stage.done) done({ ...stage.outcome, caught: stage.outcome?.caughtOne }); }, draw(ctx, w, h) { stage.draw(ctx, w, h); }, close() { stage.close(); done({ result: 'ran', xp: 0, glimmer: 0, usedItems: [] }); } }); }
