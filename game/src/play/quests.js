// Runs world/story.js. Where you are in it is nothing but flags: "on:<quest>" begun, "<quest>.<step>" done, "<quest>" over.
import { QUESTS, LINES, KEEPERS, KEEPSAKES } from "../world/story.js"; import { MAPS } from "../world/index.js"; import { speak, askFor, NAMES } from "./talk.js"; import { over } from "./routine.js";
import { allSpecies, items, lanterns } from "../rules/data.js"; import { addXp, createKith, createTeam, displayName, xpForLevel } from "../rules/kith.js"; import { addKith, levelCap } from "../rules/save.js"; import { give } from "../rules/shop.js";
const byName = Object.fromEntries(allSpecies.map(s => [s.name.toLowerCase(), s.no])), TIRED = "Your kith are worn out. Have a rest first.";
export const itemName = (key, n = 1) => { const i = [...items, ...lanterns].find(x => x.key === key); return i ? i.name + (n > 1 ? "s" : "") : KEEPSAKES[key]?.[0] ?? key; };
// How strong the road expects you to be after each part of the story. Whoever is behind learns up to two levels then, so that nobody has to go round in circles.
const ROAD = { "first-light": 5, "good-morning-post": 6, "two-short": 7, "one-nil": 8 };
const UP_NEXT = { foot: "Take the north road, the Dawdle", sit: "Go on up to the Sit", bridge: "Go on north, to the top bridge", brambles: "Follow the road to its end" };
export class Quests {
  constructor(game) { this.game = game; this.still = 0; }
  // --- where you are ---
  begun(q) { return this.game.has(`on:${q.id}`); } over(q) { return this.game.has(q.id); }
  ready(q) { return !this.begun(q) && !this.over(q) && (q.after ?? []).every(f => this.game.has(f)) && (!q.start.with || this.game.has(q.start.with)); }
  step(q) { return this.begun(q) && !this.over(q) ? q.steps.find(s => !this.game.has(`${q.id}.${s.id}`)) ?? null : null; }
  /** Every quest under way with its step, the story first. */
  now() { return QUESTS.map(q => ({ q, s: this.step(q) })).filter(x => x.s).sort((a, b) => !!a.q.side - !!b.q.side); }
  /** For the journal, newest first. */
  list() { return QUESTS.filter(q => this.begun(q) || this.over(q)).map(q => ({ q, over: this.over(q), s: this.step(q), text: this.step(q)?.tracker ?? "" })).reverse(); }
  count(q, s) { return this.game.save.counts[`${q.id}.${s.id}`] ?? 0; }
  /** The line on screen, and where it points: { quest, text, map, x, z }. The next part of the story if none is under way. */
  tracker() {
    const mine = this.now().find(x => x.q.id === this.game.save.track), a = mine ?? this.now().find(x => !x.q.side), n = !a && QUESTS.find(q => !q.side && this.ready(q)), b = a ?? (n ? null : this.now()[0]);
    if (b) { const { q, s } = b; return { quest: q.name, text: s.tracker + (s.count > 1 ? ` (${this.count(q, s)}/${s.count})` : ""), ...this.place(q, s) }; } if (!n || n.start.auto || n.start.with) return null;
    const t = n.start.talk, at = n.start.reach ? MAPS[n.map].marks[n.start.reach] : t ? this.person(t, n.map) : null; return { quest: n.name, text: UP_NEXT[n.start.reach] ?? (t ? `Find ${NAMES[t]}${n.map === "dawdle" ? ", up the Dawdle" : ""}` : n.name), map: n.map, x: at?.[0], z: at?.[1] };
  }
  person(id, map) { const g = this.game, live = map === g.map.id ? g.people.find(id) : null; if (live) return [live.x, live.z]; const d = MAPS[map]?.people.find(p => p.id === id && (!p.when || g.has(p.when)) && (!p.until || !g.has(p.until))); return d ? [d.x, d.z] : null; }
  place(q, s) {
    const map = s.map ?? q.map, m = MAPS[map], stand = id => { const d = m.stands.find(d => d.id === id); return d && [d.x, d.z]; }, prop = id => { const p = m.props.find(p => p.id === id); return p && [p.x, p.z]; }; let at = null;
    if (s.target === "starter") { const l = s.of.filter(id => !this.game.has(`looked:${id}`)); at = l.length ? stand(l[0]) : null; } else if (s.stand) at = stand(s.target); else if (s.thicket) { const t = m.thickets.find(t => t.id === s.target), c = t?.cells[Math.floor(t.cells.length / 2)]; at = c && [c[0] + .5, c[1] + .5]; }
    else if (s.at) at = m.marks[s.at]; else if (["talk", "bring", "beat"].includes(s.kind)) at = this.person(s.target, map); else if (s.target) at = prop(s.target) ?? m.marks[s.target]; if (!at && s.zone) { const z = m.zones.find(z => z.id === s.zone); at = z && [z.x + z.w / 2, z.z + z.h / 2]; } return { map, x: at?.[0], z: at?.[1] };
  }
  /** One line for each of the three still to be found. */
  hints() { const a = this.now().find(({ s }) => s.hints); return a ? a.s.hints.filter((_, i) => !this.game.has(`looked:${a.s.of[i]}`)) : null; }
  // --- begin, go on, end ---
  *begin(q) { const g = this.game; g.set(`on:${q.id}`); g.audio.play("Open"); if (q.offer?.length) yield* speak(g, q.offer); g.note({ kind: "quest", title: q.name, text: q.side ? "On the side" : "" }); g.changed(); yield* this.enter(q); }
  *enter(q) { const s = this.step(q), g = this.game; if (!s) return; if (s.hour !== undefined && Math.floor(g.hour) !== s.hour) yield* g.passTo(s.hour); if (s.kind === "befriend" && s.has && [...g.save.team, ...g.save.den].some(k => k.species === s.species)) yield* this.done(q, s); }
  *done(q, s, vars) {
    const g = this.game; if (s.take) g.save.keepsakes = g.save.keepsakes.filter(k => k !== s.take); if (s.say?.length) yield* speak(g, s.say, vars); if (s.give) { g.save.keepsakes.push(s.give); g.audio.play("Pickup"); yield* speak(g, [`You have the ${itemName(s.give)}.`]); }
    if (s.card) yield* g.card(s.card.title, s.card.text); g.set(`${q.id}.${s.id}`); g.changed(); if (q.steps.every(x => g.has(`${q.id}.${x.id}`))) yield* this.end(q); else { g.audio.play("Pickup"); yield* this.enter(q); }
  }
  *end(q) { const g = this.game, r = q.rewards ?? {}, l = []; g.set(q.id); if (r.glimmer) { give(g.save, "glimmer", r.glimmer); l.push(`${r.glimmer} glimmer`); } for (const [k, n] of Object.entries(r.items ?? {})) { give(g.save, k, n); l.push(n > 1 ? `${n} ${itemName(k, n)}` : `a ${itemName(k)}`); } yield* this.taught(q); g.changed(); g.audio.play("QuestDone"); g.note({ kind: "done", title: q.name, text: l.length ? `You get ${l.join(", ").replace(/, ([^,]*)$/, " and $1")}.` : "" }); yield .4; }
  /** What the whole team learned on the way. */
  *taught(q) {
    const g = this.game, to = ROAD[q.id], out = []; if (!to) return; for (const k of g.save.team) { const lv = k.level; if (lv >= to) continue; const r = addXp(k, xpForLevel(k.species, Math.min(to, lv + 2)) - k.xp, levelCap(g.save)); if (r.levelsGained) out.push(`${displayName(k)} is level ${k.level}`); }
    if (out.length) { g.audio.play("LevelUp"); g.engine.burst("motes", g.player.x, g.player.y + .6, g.player.z, { count: 16 }); yield* speak(g, [`Everybody learned something on the way. ${out.join(", ").replace(/, ([^,]*)$/, " and $1")} now.`]); }
  }
  // --- what happens in the world ---
  /** Looked at every step while you walk. Gives something to run, or null. */
  watch(dt) {
    const g = this.game, p = g.player, near = (at, r) => at && Math.hypot(at[0] - p.x, at[1] - p.z) < r;
    for (const q of QUESTS) if (this.ready(q)) { if (q.start.auto || q.start.with) return this.begin(q); if (q.start.reach && g.map.id === q.map && near(g.map.marks[q.start.reach], q.start.reach === "foot" ? 5 : 2.6)) return this.begin(q); }
    let w = null; for (const { q, s } of this.now()) { if ((s.map ?? q.map) !== g.map.id) continue; if (s.kind === "reach") { if (s.thicket ? g.wild.thicketAt(p.x, p.z)?.id === s.target : near(g.map.marks[s.target], 2.4)) return this.done(q, s); } else if (s.kind === "watch" && !w) { const at = this.watched(s); if (at) w = { q, s, at }; } }
    if (!w || g.speed > .1) { this.still = 0; g.watching = null; return null; } this.still += dt; g.watching = { x: w.at.x, z: w.at.z, part: Math.min(1, this.still / 3) }; if (this.still < 3) return null; this.still = 0; g.watching = null; p.look(w.at.x, w.at.z); return this.done(w.q, w.s);
  }
  watched(s) {
    const g = this.game, p = g.player, far = a => Math.hypot(a.x - p.x, a.z - p.z); if (s.stand) { const a = g.people.all.find(a => a.stand && a.id === s.target); return a && far(a) < 3.2 ? a : null; } if (s.target) { const m = g.map.marks[s.target], a = m && { x: m[0], z: m[1] }; return a && far(a) < 3 ? a : null; }
    let best = null, bd = 6.2; for (const a of g.wild.all) if (a.state !== "flee" && far(a) < bd) { bd = far(a); best = a; } return best;
  }
  /** You speak to somebody. */
  *talk(who) {
    const g = this.game, id = who.id, d = who.def; for (const { q, s } of this.now()) { if (s.target !== id || (s.map ?? q.map) !== g.map.id) continue; if (s.kind === "talk" || s.kind === "bring" && (s.item ? g.save.keepsakes.includes(s.item) : g.save.team.some(k => k.species === s.species))) return yield* this.done(q, s); if (s.kind === "beat") return yield* this.duel(who, q, s); }
    for (const q of QUESTS) if (q.start.talk === id && q.map === g.map.id && this.ready(q)) return yield* this.begin(q);
    if (d.keeper && KEEPERS[id]) return yield* this.keeper(who); yield* this.chat(id); if (d.shop) yield* g.shop(d);
  }
  *chat(id) { const g = this.game, l = [...(LINES[id] ?? [])].reverse().find(x => !x.when || g.has(x.when)); if (!l) return; const key = `${id}:${l.when ?? ""}`, n = g.save.lines[key] ?? 0; g.save.lines[key] = (n + 1) % l.say.length; yield* speak(g, [{ who: id === "cat" ? "" : id, text: l.say[n % l.say.length] }]); }
  *keeper(who) {
    const g = this.game, k = KEEPERS[who.id], flag = who.def.keeper.flag, again = g.has(flag); if (!again) yield* speak(g, k.before); else yield* this.chat(who.id); if (!g.able()) return yield* speak(g, [TIRED]); if ((yield* askFor(g, again ? "Battle again?" : "Battle?", ["Yes!", "Not now."], { who: who.id })) !== 0) return;
    const r = yield* this.battle(who); if (r.won) { g.set(flag); if (!again) yield* speak(g, k.win); } else if (r.lost) { yield* speak(g, k.lose); yield* g.lostTo(); }
  }
  *duel(who, q, s) { const g = this.game; if (!g.able()) return yield* speak(g, [{ who: who.id, text: "Yours look worn out. Go and have a sit!" }]); if ((yield* askFor(g, "Ready?", ["Ready!", "Not yet."], { who: who.id })) !== 0) return; const r = yield* this.battle(who); if (r.won) { g.set(who.def.keeper.flag); yield* this.done(q, s); } else if (r.lost) { yield* speak(g, s.lost ?? []); yield* g.lostTo(); } }
/** Whoever has beaten you twice comes a level lower from then on, two at most. They'd never say. */
  *battle(who) { const g = this.game, k = who.def.keeper, key = `lost:${who.id}`, ease = Math.max(0, Math.min(2, (g.save.counts[key] ?? 0) - 1)); const r = yield* g.fight({ foes: createTeam(k.team.map(([species, level]) => ({ species, level: Math.max(2, level - ease) }))), wild: false, who, prize: g.has(k.flag) ? Math.ceil(k.prize / 3) : k.prize, rival: NAMES[who.id] }); if (r.lost) g.save.counts[key] = (g.save.counts[key] ?? 0) + 1; return r; }
  /** You walk up to a kith that belongs to the story. */
  *meet(a) {
    const g = this.game; for (const { q, s } of this.now()) {
      if (s.target === "starter" && s.of.includes(a.id)) { g.set(`looked:${a.id}`); const took = yield* speak(g, s.meet[a.id].pages); if (took.some(c => c.join)) yield* this.join(q, s, a); return; }
      if (s.stand && s.target === a.id && s.kind === "win") { if (s.before && !g.has(`seen:${a.id}`)) yield* speak(g, s.before); g.set(`seen:${a.id}`); if (!g.able()) return yield* speak(g, [TIRED]); const r = yield* g.fight({ foes: [createKith(a.def.species, a.def.level ?? 3)], wild: true, stand: a }); if (r.won || r.caught.length) { a.toAlpha = 0; a.solid = false; yield* this.done(q, s); } else if (r.lost) yield* g.lostTo(); return; }
    }
    yield* speak(g, [a.rest === "sleep" ? "Fast asleep. It would be a shame to." : `${a.name} is glad to see you. It has things to do here, though.`]);
  }
  *join(q, s, a) {
    const g = this.game, k = createKith(byName[a.id], s.level), gift = s.meet[a.id].gift; k.bondedAt = g.map.name; k.bondedBy = g.save.keeper; k.lantern = "paper"; a.scripted = true; g.audio.play("Bond"); g.engine.burst("bond", a.x, a.y + .5, a.z, { count: 24 }); yield* over(.8, t => { a.lift = Math.sin(t * Math.PI * 3) ** 2 * .5; });
    addKith(g.save, k); g.set(`chose:${a.id}`); if (gift) g.save.keepsakes.push(gift); g.lead(a.x, a.z); a.remove(); g.people.all = g.people.all.filter(o => o !== a); g.changed(); yield .4; yield* speak(g, [`${displayName(k)} is with you now.${gift ? ` And you have your ${gift} back.` : ""}`]); yield* this.done(q, s, { kith: displayName(k) });
  }
  /** After any wild battle: { won, lost, caught, threw, zone }. */
  *after(r) {
    const g = this.game; for (const { q, s } of this.now()) {
      if (s.stand || s.target === "starter" || !["win", "befriend"].includes(s.kind) || !s.species && ((s.map ?? q.map) !== g.map.id || s.zone && r.zone !== s.zone)) continue; const key = `${q.id}.${s.id}`, n = s.kind === "win" ? +(r.won || !!(s.orBefriend && r.caught.length)) : r.caught.filter(k => !s.species || k.species === s.species).length;
      if (n) { g.save.counts[key] = (g.save.counts[key] ?? 0) + n; if (g.save.counts[key] < (s.count ?? 1)) continue; yield* this.done(q, s, r.caught[0] && { kith: displayName(r.caught[0]) }); if (s.kind === "win" && r.caught.length) yield* this.after({ ...r, won: false }); return; } if (s.kind === "befriend" && r.threw && !r.lost && s.lost) yield* speak(g, s.lost);
    }
  }
  /** Lamps you can hold your lantern up to now: [{ x, z, r, run }]. */
  lamps() { const g = this.game, l = []; for (const { q, s } of this.now()) if (s.kind === "light" && (s.map ?? q.map) === g.map.id) { const p = g.map.props.find(p => p.id === s.target), at = s.at ? g.map.marks[s.at] : p && [p.x, p.z]; if (at) l.push({ x: at[0], z: at[1], r: s.at ? 2.4 : 1.8, run: () => this.light(q, s, p) }); } return l; }
  *light(q, s, lamp) {
    const g = this.game, p = g.player; if (s.at) p.face = "n"; else p.look(lamp.x, lamp.z); p.anim = "hold"; const blink = function* (x, y, z, vol) { for (const n of s.blink) { g.glow = { x, y, z }; g.audio.play(n > 1 ? "LampLong" : "Lamp", vol); g.engine.burst("light", x, y, z, { count: 5 * n }); yield n * .17; g.glow = null; yield .2; } };
    yield .5; g.audio.play("Kindle"); yield* blink(p.x, p.y + 1.4, p.z, .7); p.anim = "idle"; yield s.pause ?? .8; if (s.at) { g.pan(lamp.x, lamp.z + 3); yield 1.4; } yield* blink(lamp.x, g.ground.y(lamp.x, lamp.z) + 2.4, lamp.z, 1); yield .6; g.pan(null); yield* this.done(q, s);
  }
}
