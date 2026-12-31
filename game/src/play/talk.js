// Talking: page after page, with whoever speaks turning to you, and answers to choose from. The talk box itself is a page of the interface.
import { MAPS } from "../world/index.js"; import { displayName } from "../rules/kith.js";
export const NAMES = Object.fromEntries(Object.values(MAPS).flatMap(m => m.people ?? []).map(p => [p.id, p.name]));
export function fill(game, text, vars = {}) { const lead = game.save.team[0]; return text.replaceAll("{name}", game.save.keeper || "Keeper").replaceAll("{lead}", lead ? displayName(lead) : "Your shadow").replaceAll("{kith}", vars.kith ?? (lead ? displayName(lead) : "It")); }
/** One page. Gives the choice that was taken, or null. */
function* page(game, p, vars) {
  const who = p.who ? game.people.find(p.who) : null, text = fill(game, p.text, vars); if (who) { who.speaking = true; who.talked = Math.min(6, text.length / 45); if (!who.def?.over && who.rest !== "sleep") who.look(game.player.x, game.player.z); game.player.look(who.x, who.z); }
  const face = p.portrait ?? (p.who ? `portrait/${p.who}` : null); yield* game.ready(who?.sheet ? [who.sheet] : [], face ? [face] : [], 2);
  const a = yield* game.ask("talk", { who: p.who || "", name: p.name ?? (p.who ? NAMES[p.who] ?? "" : ""), portrait: face, mood: p.mood ?? "plain", text, choices: p.choices ? p.choices.map(c => ({ text: fill(game, c.text, vars) })) : null, speed: game.settings.text, at: who ? game.spot(who) : null });
  if (who) who.speaking = false; return p.choices ? p.choices[a.index ?? 0] ?? p.choices[0] : null;
}
/** Plays pages through. Gives the answers taken, in order. */
export function* speak(game, pages, vars) {
  pages = pages.map(p => typeof p === "string" ? { who: "", text: p } : p); if (!pages.length) return []; yield* game.people.bring(pages.map(p => p.who)); const took = []; game.ui?.want?.(pages.filter(p => p.who || p.portrait).map(p => p.portrait ?? `portrait/${p.who}`)); game.focus(pages.map(p => p.who).find(Boolean));
  try { for (const p of pages) { let q = p; while (q) { const c = yield* page(game, q, vars); if (c) { took.push(c); q = c.reply; } else q = null; } } } finally { game.hide("talk"); game.focus(null); }
  yield* game.people.leave(); return took;
}
/** A question in the talk box, with plain answers. Gives the place of the one taken. */
export function* askFor(game, text, answers, { who = "" } = {}) { const c = yield* page(game, { who, text, choices: answers.map((t, i) => ({ text: t, i })) }); game.hide("talk"); return c.i; }
