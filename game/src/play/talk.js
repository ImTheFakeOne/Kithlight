// Talking: pages with a face, a name and letters that come one by one, and answers to choose from. The window's look is in src/ui/talk.js.
import { MAPS } from "../world/index.js"; import { displayName } from "../rules/kith.js";
export const NAMES = Object.fromEntries(Object.values(MAPS).flatMap(m => m.people ?? []).map(p => [p.id, p.name]));
const SPEED = [38, 70, 1e9];
export function fill(game, text, vars = {}) { const lead = game.save.team[0]; return text.replaceAll("{name}", game.save.keeper || "Keeper").replaceAll("{lead}", lead ? displayName(lead) : "Your shadow").replaceAll("{kith}", vars.kith ?? (lead ? displayName(lead) : "It")).replaceAll("{ok}", game.key("ok")); }
/** One page. Gives the choice that was taken, or null. */
function* page(game, w, p, vars) {
  const who = p.who ? game.people.find(p.who) : null; w.who = p.who || ""; w.name = p.name ?? (p.who ? NAMES[p.who] ?? "" : ""); w.portrait = p.portrait ?? (p.who ? `portrait/${p.who}` : null); w.mood = p.mood; w.text = fill(game, p.text, vars); w.shown = 0; w.options = null; w.ready = false; w.at = who;
  if (who) { who.speaking = true; if (!who.def?.over && who.rest !== "sleep") who.look(game.player.x, game.player.z); game.player.look(who.x, who.z); }
  let beat = 0; const n = w.text.length;
  while (w.shown < n) {
    yield; const speed = SPEED[game.settings.text ?? 1] ?? 70, at = Math.floor(w.shown), slow = /[.!?…]/.test(w.text[at - 1] ?? "") && w.text[at] === " " ? .25 : 1; w.shown = Math.min(n, w.shown + speed * slow * game.dt * (game.input.holding("fast") ? 4 : 1));
    if (Math.floor(w.shown) > at && ++beat % 3 === 0) game.audio.voice(p.who); if (game.input.pressed("ok", "back") || game.input.taps.length) { w.shown = n; game.input.eat(); }
  }
  w.shown = n; if (who) who.speaking = false;
  if (p.choices) { w.items = w.options = p.choices.map(c => ({ text: fill(game, c.text, vars) })); w.index = 0; const r = yield* w.pick({ back: false }); w.options = null; w.items = []; return p.choices[r.index]; }
  w.ready = true; w.age = 0; yield () => game.input.pressed("ok", "back") || game.input.taps.length || (game.input.holding("fast") && w.age > .12); game.input.eat(); w.ready = false; return null;
}
/** Plays pages through. Gives the answers taken, in order. */
export function* speak(game, pages, vars) {
  pages = pages.map(p => typeof p === "string" ? { who: "", text: p } : p); if (!pages.length) return []; yield* game.people.bring(pages.map(p => p.who)); const w = game.open({ view: "talk" }), took = []; game.focus(pages.map(p => p.who).find(Boolean));
  try { for (const p of pages) { let q = p; while (q) { const c = yield* page(game, w, q, vars); if (c) { took.push(c); q = c.reply; } else q = null; } } } finally { w.close(); game.focus(null); }
  yield* game.people.leave(); return took;
}
/** A question in the talk window, with plain answers. Gives the place of the one taken, or -1. */
export function* askFor(game, text, answers, { who = "", back = true } = {}) { const list = answers.map(t => ({ text: t })), w = game.open({ view: "talk", who, name: who ? NAMES[who] ?? "" : "", portrait: who ? `portrait/${who}` : null, text: fill(game, text), shown: 1e9, options: list, items: list }); w.at = who ? game.people.find(who) : null; const r = yield* w.pick({ back }); w.close(); return r ? r.index : -1; }
