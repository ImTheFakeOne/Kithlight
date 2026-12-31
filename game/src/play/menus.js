// What the pages of the interface do: the satchel, the shop, the den and the title. Each shows a page, waits for { do: ... } and does it.
import { getMove, getSpecies } from "../rules/data.js"; import { cleanName, displayName, heal, knowableMoves, maxHp } from "../rules/kith.js"; import { buy, count, forSale, take } from "../rules/shop.js"; import { levelCap } from "../rules/save.js"; import { fresh, pack, unpack } from "./save.js";
const inside = (l, i) => Number.isInteger(i) && i >= 0 && i < l.length, up = s => s.team.some(k => k.hp > 0);
/** Everything that can be done with what you carry, from any page. Gives a word to show when it couldn't be, "" when it was, undefined for something else. */
export function doIt(game, a) {
  const s = game.save, t = s.team, ok = sound => { game.audio.play(sound); return ""; };
  switch (a.do) {
    case "swap": if (!inside(t, a.a) || !inside(t, a.b)) return "Nobody there."; [t[a.a], t[a.b]] = [t[a.b], t[a.a]]; return ok("Click");
    case "lead": if (!inside(t, a.index)) return "Nobody there."; t.unshift(...t.splice(a.index, 1)); return ok("Click");
    case "use": { const k = t[a.team]; if (!k || !count(s, a.item)) return "There's none left."; if (a.item === "salve") { if (k.hp <= 0) return "Too worn out. It needs a starbell, or a rest."; if (k.hp >= maxHp(k)) return "It feels fine already."; take(s, "salve"); k.hp = Math.min(maxHp(k), k.hp + Math.trunc(maxHp(k) / 2)); return ok("Salve"); } if (a.item === "starbell") { if (k.hp > 0) return "It's awake already."; take(s, "starbell"); k.hp = Math.max(1, Math.trunc(maxHp(k) / 2)); return ok("Salve"); } return a.item === "tonic" ? "It's for the middle of a battle." : "Hold it out when you meet a wild kith."; }
    case "moves": { const k = t[a.team], can = k && new Set(knowableMoves(k)), l = [...new Set(a.moves ?? [])].filter(m => can?.has(m) || k?.moves.includes(m)).slice(0, 4); if (!l.length) return "It has to know something."; k.moves = l; return ok("NewSkill"); }
    case "name": { const k = (a.where === "den" ? s.den : t)[a.index]; if (!k) return "Nobody there."; const n = cleanName(a.name); k.nickname = n === getSpecies(k.species).name ? "" : n; return ok("Click"); }
    case "move": case "den": { const from = a.from === "den" ? s.den : t, to = a.to === "den" ? s.den : t, k = from[a.index]; if (!k) return "Nobody there."; if (from === to) { from.splice(a.index, 1); to.splice(Math.min(to.length, a.at ?? to.length), 0, k); return ok("Click"); } const o = to[a.at];
      if (to === t) { if (t.length < 6 && !o) { from.splice(a.index, 1); t.push(k); } else if (o) { t[a.at] = k; heal(o); s.den[a.index] = o; } else return "Six is as many as fit round one light."; } else { t.splice(a.index, 1, ...(o ? [o] : [])); if (!up(s)) { t.splice(a.index, o ? 1 : 0, k); return "Somebody who can still battle has to stay with you."; } heal(k); if (o) s.den[a.at] = k; else s.den.push(k); } return ok("Click"); }
    case "set": if (!(a.key in game.settings)) return undefined; game.settings[a.key] = a.value; game.volume(); game.saves.keep(game.settings); return "";
    case "track": s.track = s.track === a.quest ? null : a.quest; return "";
  } return undefined;
}
const pageData = (game, tab) => ({ tab, save: game.save, saves: game.saves.list(), slot: game.slot, kept: game.saves.kept, quests: game.quests.list(), tracker: game.quests.tracker(), hints: game.quests.hints(), map: game.map, player: game.player && { x: game.player.x, z: game.player.z }, cap: levelCap(game.save), settings: game.settings, place: game.map?.name });
/** Saves: the same on the title and in the satchel. Gives a save to go on with, or a word to show. */
function* saving(game, a) {
  const S = game.saves, l = S.list(); switch (a.do) {
    case "save": game.keep(true); if (a.slot !== undefined && a.slot !== game.slot && game.mode === "walk") { S.clear(a.slot); game.slot = a.slot; game.keep(true); } game.audio.play("Save"); return { say: S.kept ? "Saved." : "This browser won't keep it. Copy your journey as text." };
    case "export": { const d = a.slot === game.slot && game.mode === "walk" ? game.save : l[a.slot]; return d ? { text: pack(d) } : { say: "Nobody is there." }; }
    case "import": { const d = unpack(a.text); if (!d) return { say: "That isn't a whole journey. Copy it again, from KITH1 to the end." }; S.clear(a.slot); S.write(a.slot, d); return a.slot === game.slot && game.mode === "walk" ? { play: d, slot: a.slot } : { say: "It's there." }; }
    case "clear": if (a.slot === game.slot && game.mode === "walk") return { say: "That's the journey you're on." }; S.clear(a.slot); return { say: "Gone." };
    case "load": game.keep(true); return l[a.slot] ? { play: S.read(a.slot), slot: a.slot } : { say: "Nobody is there." };
  } return null;
}
export function* menu(game, tab = "team") {
  let extra = {}; for (;;) {
    const a = yield* game.ask("menu", { ...pageData(game, tab), ...extra }); extra = {}; if (a.do === "close" || a.do === "back") break; const r = doIt(game, a); if (r !== undefined) { if (r) game.audio.play("Deny"); extra = { say: r }; continue; }
    if (a.do === "title") { game.keep(true); yield* game.darken(.4); game.hide("menu"); game.quit(); return yield* title(game); } const w = yield* saving(game, a); if (w?.play) { yield* game.darken(.4); game.hide("menu"); return yield* game.play(w.play, w.slot); } if (w) extra = w;
  } game.hide("menu");
}
export function* den(game) { let say = ""; for (;;) { const a = yield* game.ask("den", { save: game.save, say }); if (a.do === "close" || a.do === "back") break; say = doIt(game, a) ?? ""; if (say) game.audio.play("Deny"); } game.hide("den"); }
export function* shop(game, d) {
  let say = ""; for (;;) { const a = yield* game.ask("shop", { save: game.save, name: d.name, who: d.id, stock: forSale(game.save).filter(i => !d.shop || d.shop.includes(i.key)), say }); if (a.do !== "buy") break; if (buy(game.save, a.key, a.n ?? 1)) { game.audio.play("Coin"); say = "There you are."; } else { game.audio.play("Deny"); say = "That's more glimmer than you have."; } } game.hide("shop");
}
/** A new skill and no room for it. Gives the place to forget, or -1. */
export function* learn(game, kith, move) { const a = yield* game.ask("learn", { kith, move: getMove(move), name: displayName(kith) }); game.hide("learn"); return a.do === "forget" ? a.index : -1; }
export function* title(game) {
  let extra = {}; game.mode = "title"; game.tune(1); if (!game.player) yield* game.backdrop(); game.dark = 0;
  for (;;) {
    const saves = game.saves.list(), last = saves.reduce((b, d, i) => d && (b < 0 || d.saved > saves[b].saved) ? i : b, -1), a = yield* game.ask("title", { saves, last, kept: game.saves.kept, settings: game.settings, ...extra }); extra = {};
    if (a.do === "new") { const slot = a.slot ?? Math.max(0, saves.findIndex(d => !d)), who = yield* maker(game); if (!who) continue; game.saves.clear(slot); yield* game.darken(.5); game.hide("title"); game.hide("maker"); return yield* game.play(fresh(cleanName(who.name) || "Keeper", who.look), slot); }
    if (doIt(game, a) !== undefined) continue; const w = yield* saving(game, a); if (w?.play) { yield* game.darken(.5); game.hide("title"); return yield* game.play(w.play, w.slot); } if (w) extra = w;
  }
}
function* maker(game) {
  const p = game.keeperColours ?? { skin: ["fair"], hair: ["chestnut"], coat: ["lake"] }, any = l => l[Math.floor(game.random() * l.length)], look = { body: any([0, 1]), hair: any(["tousled", "bob", "tail", "braid", "curls", "crop"]), skin: any(p.skin), hue: any(p.hair), coat: any(p.coat) }; let name = "";
  for (;;) { const a = yield* game.ask("maker", { look, name }); if (a.look) Object.assign(look, a.look); if (a.name !== undefined) name = a.name; if (a.do === "back" || a.do === "close") { game.hide("maker"); return null; } if (a.do === "done") return { name, look }; }
}
