// The game: one place that knows what is going on. It moves in fixed steps, and is drawn between them. Nothing in here needs a screen.
//   mode "title"  before a save is open
//   mode "walk"   you have the buttons, unless a routine or a window has them
import { MAPS, START } from "../world/index.js"; import { SIGNS, OBJECTS } from "../world/story.js"; import { footprint } from "../world/kinds.js";
import { heal } from "../rules/kith.js"; import { isNight, timeOf } from "../rules/spawn.js"; import { rest, give } from "../rules/shop.js"; import { see } from "../rules/save.js";
import { Ground } from "./ground.js"; import { WAY } from "./actor.js"; import { Player, Follower } from "./player.js"; import { People } from "./people.js"; import { Wild } from "./wild.js"; import { Quests, itemName } from "./quests.js"; import { Routine, over } from "./routine.js"; import { Window } from "./window.js"; import { speak, askFor } from "./talk.js"; import { Saves, fresh } from "./save.js"; import { nameOf } from "./input.js"; import * as menus from "./menus.js";
export const STEP = 1 / 60, DAY = 24 * 60; // a day lasts this many seconds
const DEFAULTS = { music: 6, effects: 8, text: 1, alwaysRun: false, shake: true, fastBattles: false };
export class Game {
  constructor({ engine, input, audio, store, fight, random = Math.random, maps = MAPS, ui = null }) {
    Object.assign(this, { engine, input, audio, random, maps, ui, dt: STEP }); this.fighter = fight; this.saves = new Saves(store); this.settings = { ...DEFAULTS, ...this.saves.settings() }; this.actors = []; this.windows = []; this.notes = []; this.mode = "title"; this.routine = null; this.dark = 1; this.speed = 0; this.save = fresh(); this.flags = new Set(); this.quests = new Quests(this); this.people = new People(this); this.wild = new Wild(this); this.age = 0; this.last = 0; this.slot = 0; this.volume();
  }
  // --- small words the rest uses ---
  has(f) { return this.flags.has(f); }
  set(f) { if (!this.flags.has(f)) { this.flags.add(f); this.save.flags.push(f); } }
  get hour() { return this.save.hour; } get night() { return isNight(this.save.hour); } get time() { return timeOf(this.save.hour); }
  get busy() { return !!this.routine; } get paused() { return this.windows.some(w => w.pause); }
  key(n) { return nameOf(this.input, n); }
  /** Whether anybody can battle. */
  able() { return this.save.team.some(k => k.hp > 0); }
  sees(x, z) { const s = this.engine.size, p = this.player; return Math.abs(x - p.x) < s.w / 48 + 1.5 && Math.abs(z - p.z) < s.h / 48 + 2.5; }
  open(o) { const w = new Window(this, o); this.windows.push(w); return w; }
  /** A line at the top of the screen for a few seconds: { kind, title, text }. */
  note(n) { this.notes.push({ ...n, age: 0 }); if (this.notes.length > 4) this.notes.shift(); }
  volume() { this.audio.volume({ music: this.settings.music / 10, effects: this.settings.effects / 10, ambience: this.settings.effects / 10 }); }
  /** Something is happening that takes the buttons away until it's over. */
  run(gen, then) { this.routine = new Routine(gen, then); return this.routine; }
  // --- starting ---
  begin(save, slot) { this.save = save; this.slot = slot; this.flags = new Set(save.flags); this.last = save.seconds; this.mode = "walk"; this.lastPlace = null; this.dress?.(save.look); }
  *play(save, slot) { this.begin(save, slot); const ok = this.maps[save.map]; yield* this.enter(ok ? save.map : START.map, ok ? [save.x, save.z] : START.at, save.face, true); yield* this.lighten(.6); }
  // --- maps ---
  *enter(id, at, face = "s", first = false) {
    const m = this.maps[id]; let done = false, bad = null; this.wild.clear(); this.people.clear(); for (const a of this.actors) a.remove(); this.actors = []; this.player?.remove(); this.follower?.remove(); this.player = this.follower = this.facing = this.watching = null;
    this.map = m; this.engine.setMap(m).then(() => { done = true; }, e => { bad = e; done = true; }); yield () => done; if (bad) throw bad;
    this.ground = new Ground(m, this.flags); this.engine.setGround?.(this.ground); let [x, z] = at; if (!this.ground.free(x, z)) { const n = this.ground.nearest(x, z); x = n.x; z = n.z; } this.ground.settle(x, z);
    this.player = new Player(this, { x, z, face, sheet: this.dressed }); this.save.map = id; this.engine.setTime(this.hour); this.engine.follow(x, z); this.gates(); this.lead(); this.people.load(); this.wild.load(); this.wild.calm(); this.name = this.lastPlace !== m.name ? { text: m.name, age: 0 } : null; this.lastPlace = m.name; this.leaving = true; this.tune(first ? 1.5 : 1); this.keep(true);
  }
  gates() { for (const g of this.map.gates ?? []) this.engine.openGate(g.id, this.has(g.opens)); }
  /** Flags have changed: gates, people, what the ground is like. */
  changed() { if (!this.player) return; this.ground.set(this.flags); this.ground.settle(this.player.x, this.player.z); this.gates(); this.people.refresh(); this.keep(true); }
  /** The first of your kith walks behind you. */
  lead(x, z) {
    const k = this.save.team[0], p = this.player; if (this.follower && this.follower.kith === k && this.follower.sheet === `kith/${k?.species}`) return; this.follower?.remove(); this.follower = null; if (!k || !p) return;
    const [dx, dz] = WAY[p.face], at = x === undefined ? this.ground.nearest(p.x - dx * 1.2, p.z - dz * 1.2, (a, b) => this.ground.reach(a, b)) : { x, z }; this.follower = new Follower(this, k, at); if (x !== undefined) this.follower.alpha = 1;
  }
  *darken(s = .28) { const from = this.dark; yield* over(s, t => { this.dark = from + (1 - from) * t; }); }
  *lighten(s = .35) { yield* over(s, t => { this.dark = 1 - t; }); this.dark = 0; }
  *travel(e) { this.audio.play(e.door || this.map.inside ? "Door" : "Step"); yield* this.darken(); yield* this.enter(e.to, e.at, e.face); yield* this.lighten(); }
  tune(seconds = 1.5) { const m = this.map?.music; this.audio.music(this.mode === "title" ? "title" : ["town", "road", "inside"].includes(m) ? m : "road", seconds, { night: this.night }); }
  // --- the camera ---
  focus(id) { this.eye = id ? this.people.find(id) : null; }
  pan(x, z, seconds = 1.1) { if (x === null) this.engine.lookBack(.7); else this.engine.lookAt(x, z, seconds); }
  // --- hours ---
  *passTo(hour) { yield* this.darken(.5); if (hour < this.save.hour) this.save.day++; this.save.hour = hour; this.engine.setTime(hour); this.people.refresh(true); this.wild.load(); this.tune(2); const w = this.open({ view: "hour", hour, text: hour >= 18 || hour < 5 ? "Night comes in" : hour < 10 ? "Morning" : "Evening comes in" }); yield 1.2; w.close(); yield* this.lighten(.6); }
  *card(title, text) { this.audio.music(null, 2); yield* this.darken(.8); const w = this.open({ view: "card", title, text }); this.audio.play("QuestDone"); yield .8; yield () => this.input.pressed("ok", "back") || this.input.taps.length || w.age > 9; this.input.eat(); w.close(); yield* this.lighten(.8); this.tune(2); }
  // --- battles ---
  /** Give it foes and it gives back what happened, whatever kind of battle. */
  *fight(o) {
    const p = this.player, zone = o.zone ?? this.wild.zoneAt(p.x, p.z)?.id, actors = [...(o.actors ?? [])], staying = [o.who, o.stand].filter(Boolean); for (const k of o.foes) see(this.save, k.species); this.name = null; this.watching = null; this.audio.play("Meet"); if (o.stand) actors.push(o.stand); for (const a of [...actors, ...staying]) a.scripted = true;
    let r; try { r = yield* this.fighter(this, { ...o, zone, actors, spot: o.spot ?? { x: p.x, z: p.z } }); }
    finally { this.battle = null; for (const a of staying) { a.scripted = false; a.sprite.hidden = false; } p.sprite.hidden = false; if (this.follower) this.follower.sprite.hidden = false; for (const a of actors) if (a !== o.stand) a.remove(); this.wild.all = this.wild.all.filter(a => !a.gone); this.wild.calm(); }
    r = { caught: [], ...r, zone }; this.lead(); this.tune(1.5); this.keep(true); return r;
  }
  *wildFight(o) { const r = yield* this.fight({ ...o, wild: true }); if (r.lost) return yield* this.lostTo(); yield* this.quests.after(r); }
  /** Everybody is worn out: back to where you last rested, and no harm done. */
  *lostTo() {
    const r = this.save.rest, id = this.maps[r.map] ? r.map : "resthouse"; yield* this.darken(.6); const n = rest(this.save, false); for (const k of this.save.team) heal(k); yield* this.enter(id, id === r.map ? [r.x, r.z] : [9.5, 5.5], "s"); this.audio.play("Rest"); yield* this.lighten(.6);
    yield* speak(this, ["You carried everybody back, and nobody minded. They're as good as new.", ...(n ? ["Somebody has left three paper lanterns for you."] : [])]);
  }
  // --- resting and shops ---
  *restAt(spot) {
    const bed = this.map.inside, dawn = this.night, i = yield* askFor(this, bed ? "Your bed. The good blanket is on it." : "The fire is warm, and there's room.", ["Catch your breath", dawn ? "Rest until morning" : "Rest until evening", "Not now"]); if (i < 0 || i === 2) return;
    const p = this.player, n = rest(this.save, !!bed); this.set(`seen:${spot.id}`); this.save.rest = { map: this.map.id, x: p.x, z: p.z }; p.anim = "sit"; this.audio.play("Rest"); this.engine.burst("motes", p.x, p.y + .5, p.z, { count: 14 }); if (i === 1) yield* this.passTo(dawn ? 7 : 19); else yield .9; p.anim = "idle"; this.changed();
    yield* speak(this, ["Everybody is as good as new.", ...(n ? ["Somebody has left three paper lanterns for you."] : [])]);
  }
  *shop(d) { yield* menus.shop(this, d); this.keep(true); }
  *menu(page) { yield* menus.menu(this, page); if (this.mode !== "walk") return; this.lead(); this.keep(true); }
  // --- what is in front of you ---
  things() {
    const m = this.map, p = this.player, l = [], add = (x, z, r, run, o = {}) => { if (Math.hypot(x - p.x, z - p.z) <= r) l.push({ x, z, r, run, ...o }); }, box = q => { const b = footprint({ ...q, solid: true }); return [Math.max(b.x0, Math.min(b.x1, p.x)), Math.max(b.z0, Math.min(b.z1, p.z))]; };
    for (const a of this.people.all) if (a.toAlpha > 0) { if (a.stand) add(a.x, a.z, 1.3, () => this.quests.meet(a), { a }); else add(a.x, a.z, a.def.over ? 2.7 : 1.4, () => this.quests.talk(a), { a }); }
    for (const q of this.quests.lamps()) add(q.x, q.z, q.r, q.run, { first: true }); for (const f of m.finds ?? []) if (this.lies(f)) add(f.x, f.z, .95, () => this.find(f), { hidden: f.hidden }); for (const q of m.rests ?? []) add(q.x, q.z, q.r + .3, () => this.restAt(q));
    const say = (q, s) => { if (!s) return; const [x, z] = box(q); add(x, z, .8, () => speak(this, [s]), { small: true }); }; for (const q of m.props) if (q.text || q.id) say(q, q.text ? SIGNS[q.text] : OBJECTS[q.id]); for (const g of m.gates ?? []) if (!this.has(g.opens)) say(g, SIGNS[g.text]); return l;
  }
  lies(f) { return !this.has(`find:${f.id}`) && (!f.when || this.has(f.when)); }
  facingThing() {
    const p = this.player, [dx, dz] = WAY[p.face]; let best = null, bs = 1e9;
    for (const t of this.things()) { const x = t.x - p.x, z = t.z - p.z, d = Math.hypot(x, z), dot = d < .35 ? 1 : (x * dx + z * dz) / d; if (dot < (d < .8 ? -.2 : .35)) continue; const s = d - dot * .6 + (t.small ? .5 : 0) - (t.first ? 2 : 0); if (s < bs) { bs = s; best = t; } } return best;
  }
  *find(f) { this.set(`find:${f.id}`); this.audio.play(f.item === "glimmer" ? "Coin" : "Item"); this.engine.burst("motes", f.x, this.ground.y(f.x, f.z) + .3, f.z, { count: 8 }); give(this.save, f.item, f.count); this.keep(); yield* speak(this, [f.item === "glimmer" ? `You find ${f.count} glimmer.` : f.count > 1 ? `You find ${f.count} ${itemName(f.item, f.count)}.` : `You find a ${itemName(f.item)}.`]); }
  exitHere() {
    const p = this.player, X = Math.floor(p.x), Z = Math.floor(p.z), e = (this.map.exits ?? []).find(e => X >= e.x && Z >= e.z && X < e.x + e.w && Z < e.z + e.h); if (!e) { this.leaving = false; return null; }
    if (e.closed) return null; if (e.door) return this.input.z < -.5 && p.hit ? e : null; return this.leaving ? null : e;
  }
  // --- one step of 1/60 ---
  tick() {
    const dt = STEP, i = this.input; this.age += dt; i.tick(dt); this.speed = 0; for (const n of this.notes) n.age += dt; this.notes = this.notes.filter(n => n.age < 5); if (this.name && !this.windows.length && (this.name.age += dt) > 3) this.name = null;
    if (this.player) { this.player.before(); this.follower?.before(); this.people.before(); this.wild.before(); for (const a of this.actors) a.before(); }
    const top = this.windows.at(-1); for (const w of this.windows) if (w !== top) w.age += dt; top?.update(dt); i.wantStick = this.mode === "walk" && !top && !this.busy && !this.battle ? this.engine.size.w * .45 : 0;
    const r = this.routine; if (r) { if (r.step(dt) && this.routine === r) { this.routine = null; this.keep(); } } else if (this.mode === "walk" && this.player) this.control(dt);
    if (this.mode !== "walk" || !this.player || this.battle || this.paused) return;
    this.save.seconds += dt; if (!this.busy) this.clock(dt); this.follower?.update(dt); this.people.update(dt); this.wild.update(dt); if (this.save.seconds - this.last > 25) this.keep();
  }
  clock(dt) { const was = this.night; this.save.hour += dt * 24 / DAY; if (this.save.hour >= 24) { this.save.hour -= 24; this.save.day++; } if (this.night !== was) this.tune(6); this.engine.setTime(this.save.hour); }
  control(dt) {
    const i = this.input, p = this.player, went = p.walk(dt, i, this.people.all); this.speed = went / dt; if (this.routine) return; this.save.x = p.x; this.save.z = p.z; this.save.face = p.face;
    const e = this.exitHere(); if (e) return this.run(this.travel(e)); const q = this.quests.watch(dt); if (q) return this.run(q); const t = this.facing = this.facingThing();
    if (t && (i.pressed("ok") || i.taps.length)) { i.eat(); p.look(t.x, t.z); p.anim = "idle"; return this.run(t.run()); } if (i.pressed("menu", "back")) { i.eat(); this.audio.play("Open"); return this.run(this.menu()); } for (const k of ["map", "team", "bag"]) if (i.pressed(k)) { i.eat(); return this.run(this.menu(k)); }
    if (!this.able()) return; const a = this.wild.touched(); if (a) { const near = this.wild.all.find(b => b !== a && b.zone === a.zone && b.state !== "sleep" && Math.hypot(b.x - a.x, b.z - a.z) < 2.6), two = near && a.zone.levels[0] >= 8 ? [a, near] : [a]; return this.run(this.wildFight({ foes: two.map(b => b.kith), actors: two })); }
    const m = this.wild.walked(went); if (m) this.run(this.outOf(m));
  }
  /** Somebody comes out of the thicket. */
  *outOf(m) { const p = this.player, [dx, dz] = WAY[p.face]; p.anim = "idle"; for (let n = 0; n < 3; n++) { this.audio.play("Rustle"); this.engine.stir(m.thicket.id, p.x + dx * (2 - n * .4), p.z + dz * (2 - n * .4), .7 + n * .25); this.engine.burst("leaves", p.x + dx * 1.6, p.y + .4, p.z + dz * 1.6, { count: 3 + n * 2 }); yield .24; } yield* this.wildFight({ foes: m.kith, thicket: m.thicket, notable: m.notable }); }
  // --- keeping ---
  keep(now = false) { const p = this.player; if (this.mode !== "walk" || !p || this.battle || !now && this.routine) return; this.last = this.save.seconds; this.save.x = p.x; this.save.z = p.z; this.save.face = p.face; this.kept = this.saves.write(this.slot, this.save); }
  // --- drawing, between the last step and the next ---
  draw(a, dt) {
    const p = this.player, s = p?.sprite; if (p && !this.battle) { p.show(a); this.follower?.show(a); this.people.show(a); this.wild.show(a); for (const x of this.actors) x.show(a); const e = this.eye?.sprite, k = e ? .35 : 0; this.engine.follow(s.x + (k && (e.x - s.x) * k), s.z + (k && (e.z - s.z) * k)); const w = [{ x: s.x, z: s.z, r: .5 }]; if (this.follower) w.push({ x: this.follower.sprite.x, z: this.follower.sprite.z, r: .4 }); for (const b of this.wild.all) if (w.length < 14) w.push({ x: b.sprite.x, z: b.sprite.z, r: .35 }); this.engine.walkers(w); }
    if (p) this.engine.render(dt); this.ui?.draw(this, dt);
  }
}
