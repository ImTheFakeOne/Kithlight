// The stage: a battle told right where it happens. The rules decide what happened (src/rules/battle.js); this shows it, brisk and clear.
// Everything runs from step(dt), so a test can play it without a picture or a clock. draw(ctx) paints what isn't a sprite.
import { Battle } from '../rules/battle.js'; import { elders, getMove, getSpecies, rules } from '../rules/data.js'; import { displayName, xpForLevel } from '../rules/kith.js'; import { getLantern } from '../rules/lanterns.js'; import { settle, take } from '../rules/shop.js';
import { C, Pix, artReady, TONES, widthOf, wrap } from './pix.js'; import { BURST, Effects, FLIES, levelOf } from './fx.js'; import { findGround } from './place.js'; import { Menu } from './menu.js';
const ease = { out: t => 1 - (1 - t) ** 3, in: t => t * t, both: t => t * t * (3 - 2 * t), line: t => t }, HP = [['#2f6145', '#6ea84e', '#a2c95a'], ['#8a5a2c', '#ffbd4a', '#ffe88c'], ['#6b2738', '#d9482f', '#ee8f58']], STA = ['#1f2f5c', '#3580b0', '#8fdcdc'], XP = ['#3a2760', '#8f6cc4', '#c5a5e3'];
const SHORT = { Might: 'Might', Ward: 'Ward', Spirit: 'Spirit', Swift: 'Swift', Poise: 'Poise', Vigor: 'Vigor', Stamina: 'Stamina' }, GOOD = ['#2f6145', '#6ea84e', '#a2c95a', '#fff7d6'], POOR = ['#3a2760', '#5f4396', '#8f6cc4', '#c5a5e3'], WARM = ['#c98f36', '#ffbd4a', '#ffe88c', '#fff7d6'];
const FX = { Scorched: 'Fire', Blighted: 'Venom', Chilled: 'Ice', Frozen: 'Ice', Fading: 'Shadow', Dazed: 'Mind', Rooted: 'Plant', Weary: 'Earth', Alone: 'Shadow', Unmoored: 'Mind' };

const FOLLOWS = new Set(['Damage', 'Heal', 'StaminaChange', 'Status', 'StatusEnd', 'StatChange', 'Blocked', 'Overexert', 'Trait', 'Faint', 'Text']);
/** One kith out on the field, as it is shown. */
class Fighter {
  constructor(stage, side, slot, view, home) {
    this.stage = stage; this.side = side; this.slot = slot; this.home = { ...home }; this.ox = this.oz = this.lift = 0; this.view = view; this.hp = view.hp; this.sta = view.stamina; this.to = { hp: view.hp, sta: view.stamina }; this.plate = 0; this.conds = view.conditions; this.chip = null;
    this.sp = getSpecies(view.species); this.tall = 22 + this.sp.height * 17 + (this.sp.flies ? 4 : 0); this.sprite = stage.add({ sheet: 'kith/' + view.species, x: home.x, z: home.z, face: side ? 'sw' : 'e', anim: 'idle', glow: view.elder ? .35 : 0 }); this.where = () => this.spot(); this.sx = home.x; this.sz = home.z; this.sl = 0; this.was = null; this.body = { l: this.tall * .55, r: this.tall * .55, top: this.tall, low: 5 }; this.seat = null; this.sized = false;
  }
  get x() { return this.home.x + this.ox; } get z() { return this.home.z + this.oz; }
  homeSpot() { const e = this.stage.engine, q = e.project(this.home.x, e.heightAt(this.home.x, this.home.z), this.home.z, {}); return q; }
  /** Its feet on the small picture, and half its height. */
  spot() { const e = this.stage.engine, q = e.project(this.sx, e.heightAt(this.sx, this.sz) + this.sl, this.sz, {}); return { x: q.x, y: q.y, mid: this.tall / 2 }; }
  /** How much of the frame is really drawn, looked up once its picture is here. */
  measure() {
    if (this.sized) return; const s = this.sprite.sheet, im = s?.tex?.image, d = s?.d; if (!s?.ready || !im || !d || typeof document === 'undefined') return; this.sized = true; const face = { s: [0, 0], se: [1, 0], e: [2, 0], ne: [3, 0], n: [4, 0], sw: [1, 1], w: [2, 1], nw: [3, 1] }[this.sprite.face] ?? [0, 0], a = d.anims.idle;
    try { const c = document.createElement('canvas'); c.width = d.w; c.height = d.h; const g = c.getContext('2d', { willReadFrequently: true }); for (let f = 0; f < a.frames; f++) g.drawImage(im, f * d.w, (a.row + face[0]) * d.h, d.w, d.h, 0, 0, d.w, d.h); const p = g.getImageData(0, 0, d.w, d.h).data; let x0 = d.w, x1 = 0, y0 = d.h, y1 = 0; for (let y = 0; y < d.h; y++) for (let x = 0; x < d.w; x++) if (p[(y * d.w + x) * 4 + 3] > 127) { x0 = Math.min(x0, x); x1 = Math.max(x1, x); y0 = Math.min(y0, y); y1 = Math.max(y1, y); }
      if (x1 > x0) { const l = d.foot[0] - x0, r = x1 + 1 - d.foot[0]; this.body = { l: face[1] ? r : l, r: face[1] ? l : r, top: d.foot[1] - y0, low: Math.max(2, y1 - d.foot[1]) }; this.tall = Math.max(16, this.body.top); this.stage.seated = ''; } } catch { /* the guess will do */ }
  }
  before() { this.was = [this.x, this.z, this.lift, this.hp, this.sta]; }
  /** Puts it on the picture, a of the way from the last step to this one. */
  place(a = 1) {
    this.measure(); const w = this.was, m = (k, to) => w && a < 1 ? w[k] + (to - w[k]) * a : to, s = this.sprite; this.sx = s.x = m(0, this.x); this.sz = s.z = m(1, this.z); this.sl = m(2, this.lift); this.shp = m(3, this.hp); this.ssta = m(4, this.sta); s.y = this.sl > .004 ? this.stage.engine.heightAt(s.x, s.z) + this.sl : undefined;
  }
  see(v) { if (!v || v.teamIndex !== this.view.teamIndex) return; this.view = v; this.conds = v.conditions; this.aim('hp', v.hp); this.aim('sta', v.stamina); }
  aim(k, to) { if (this.to[k] === to) return; this.to[k] = to; const from = this[k], my = this[k + 'Run'] = {}; this.stage.tween(.3, t => { if (this[k + 'Run'] === my) this[k] = t >= 1 ? to : from + (to - from) * t; }, 'out'); }
}

export class Stage {
  /** o: { engine, input, audio, save, settings, map, hour, night, kind:"wild"|"rival"|"elder", foes, trainer:{name, sheet, x, z, lose}, elder:index, prize, at, from:{x,z}, flags, walk, seed, keeper:sheet, hide:[sprites], place, pilot } */
  constructor(o) {
    Object.assign(this, { settings: {}, pilot: null, kind: 'wild', hide: [], others: [], place: '', keeper: 'folk/keeper', hour: 12 }, o); this.audio = new Proxy(o.audio ?? {}, { get: (a, k) => typeof a[k] === 'function' ? (...x) => { try { return a[k](...x); } catch { return undefined; } } : () => undefined });
    this.night = o.night ?? (this.hour < 6 || this.hour >= 20); this.time = this.now = 0; this.irisR = 1; this.a = 1; this.tweens = []; this.fx = new Effects(); this.sprites = []; this.sides = [[null, null], [null, null]]; this.lines = []; this.iris = { r: 1, x: .5, y: .5 }; this.freeze = 0; this.fast = false; this.lock = false; this.done = false; this.usedItems = []; this.lamp = null; this.showPlates = 0; this.calm = 0; this.lights = []; this.acting = null; this.xp = null;
    const { save, foes, kind } = this; this.elder = kind === 'elder' ? o.elder ?? elders.find(e => e.species === foes[0].species)?.index ?? 0 : -1;
    this.battle = new Battle(save.team, foes, { wild: kind === 'wild', seed: o.seed, night: this.night, known: save.befriended, losses: this.elder >= 0 ? save.elderLosses?.[this.elder] ?? 0 : 0 }); this.menu = new Menu(this); this.gen = this.main(); this.wait = 0; this.until = null; this.zoomed = 0;
  }
  // --- Small tools ---
  add(o) { const s = this.engine.addSprite(o); this.sprites.push(s); return s; }
  drop(s) { const i = this.sprites.indexOf(s); if (i >= 0) this.sprites.splice(i, 1); s.remove(); }
  tween(dur, f, how = 'both', then) { const t = { t: 0, dur, f, how: ease[how], then }; this.tweens.push(t); f(0); return t; }
  *move(dur, f, how) { this.tween(dur, f, how); yield dur; }
  /** Several routines side by side, until all are done. */
  *all(gens) {
    const l = gens.map(g => ({ g, at: this.time, until: null, give: undefined, over: false })); for (;;) {
      let soon = Infinity; for (const q of l) while (!q.over) { if (q.until) { const v = q.until(); if (!v) { soon = Math.min(soon, this.time + 1 / 60); break; } q.until = null; q.give = v; } if (q.at > this.time + 1e-7) { soon = Math.min(soon, q.at); break; } const n = q.g.next(q.give); q.give = undefined; if (n.done) q.over = true; else if (typeof n.value === 'function') q.until = n.value; else q.at = (n.value ? q.at : this.time) + (n.value ?? 1 / 60); }
      if (l.every(q => q.over)) return; yield Math.max(1e-4, soon - this.time);
    }
  }
  /** Words over somebody, each on a row of its own while it lasts, so nothing covers anything. Theirs stack downwards, away from the plate over the head. */
  pop(f, s, colour, o = {}) { const rows = f.rows ??= [], now = this.time, dur = o.dur ?? .85; let k = 0; while (rows[k] > now) k++; rows[k] = now + dur; this.fx.word(f.where, s, colour, { ...o, dur, up: (f.side ? -11 : 11) * k }); }
/** A line for the caption. When a lot happens at once lines come one after another, a moment apart, so each can be read; the last ones stay on for a little while the menu opens. */
  say(s, now = false) { if (!s) return; const l = this.lines, last = l.at(-1), due = now || !last ? this.time : Math.min(Math.max(this.time, last.due + .3), this.time + .9); l.push({ s, due, t: this.time - due }); if (l.length > 8) l.shift(); }
  /** What of it is on the picture. */
  said(most = 3) { const l = this.lines.filter(q => q.t >= 0); return l.filter((q, k) => k >= l.length - most && q.t < 6 && (k >= l.length - 2 || q.t < 1.3)); }
  /** Says something and gives time to read it. A press goes on at once. */
  *tell(s, least = 0) { this.say(s, true); this.input?.eat?.(); let t = Math.max(least, .55 + s.length * .022); yield () => (t -= this.dt) <= 0 || this.input?.pressed?.('ok', 'back') || this.input?.taps?.length > 0; }
  fighter(side, slot) { return this.sides[side][slot]; }
  get out() { return [...this.sides[0], ...this.sides[1]].filter(Boolean); }
  bump(L, big = 1) { if (this.settings.shake !== false) this.engine.shake?.([.05, .09, .16][L - 1] * big, [.14, .2, .32][L - 1]); }
  burst(kind, f, o, up = .6) { const x = f.x ?? f.home?.x, z = f.z ?? f.home?.z; this.engine.burst?.(kind, x, this.engine.heightAt(x, z) + up, z, o); }
  shine(f, colour, power = 1, dur = .4, radius = 5) { const l = this.engine.addLight?.({ x: f.x, y: this.engine.heightAt(f.x, f.z) + .8, z: f.z, colour, radius, power }); if (!l) return; this.lights.push(l); this.tween(dur, t => { l.power = power * (1 - t); if (t >= 1) { l.remove(); this.lights = this.lights.filter(x => x !== l); } }, 'line'); }
  pan(side) { return side ? .5 : -.5; }

  // --- The clock ---
  step(real) {
    if (this.done) return; const i = this.input, playing = this.menu.quiet; this.calm = playing ? this.calm + real : 0;
    this.fast = !!(this.lock || this.settings.fastBattles || (playing && (i?.holding?.('fast') || i?.holding?.('run') || (this.calm > .4 && i?.holding?.('ok')))));
    if (playing && i?.taps?.length && this.menu.onHurry(i.taps[0])) { this.lock = !this.lock; i.eat?.(); }
    let dt = real * (this.fast ? 2 : 1), guard = 0; for (const f of this.out) f.before(); this.fx.before(); this.wasAt = { time: this.time, r: this.iris.r, lamp: this.lamp && { of: this.lamp, x: this.lamp.x, z: this.lamp.z, lift: this.lamp.lift, tilt: this.lamp.tilt }, xp: this.xp?.map(x => x.xp) }; this.menu.step(real);
    while (dt > 1e-9 && !this.done && guard++ < 4000) {
      // A held breath on a hit: everything stops, for a few hundredths of a second.
      if (this.freeze > 0) { const n = Math.min(this.freeze, dt); this.freeze -= n; dt -= n; for (const s of this.sprites) s.speed = this.freeze > 0 ? 0 : 1; if (dt <= 1e-9) break; }
      const n = Math.min(dt, 1 / 30, this.wait > 1e-9 ? this.wait : 1); dt -= n; this.dt = n; this.time += n; this.fx.step(n); for (const l of this.lines) l.t += n;
      for (let k = 0; k < this.tweens.length; k++) { const w = this.tweens[k]; w.t += n; const k0 = w.t / w.dur, q = k0 > 1 - 1e-6 ? 1 : k0; /* a rounding hair must not let it end after whoever waits for it */ w.f(q >= 1 ? 1 : w.how(q)); if (q >= 1) { this.tweens.splice(k--, 1); w.then?.(); } }
      this.wait -= n; if (this.wait > 1e-9) continue; this.wait = 0; let r, give;
      for (let j = 0; j < 400; j++) { if (this.until) { give = this.until(); if (!give) break; this.until = null; } r = this.gen.next(give); give = undefined; if (r.done) { this.outcome = r.value; this.close(); break; } if (typeof r.value === 'number') { if (r.value > 0) { this.wait = r.value; break; } } else if (typeof r.value === 'function') this.until = r.value; else break; }
    }
    for (const s of this.sprites) if (this.freeze <= 0) s.speed = this.fast ? 2 : 1; if (!this.done) this.between(1);
  }
  /** Call it before each picture is drawn, with how far the clock is from the last step to this one (0..1), so that nothing judders on a fast screen. It only moves what is shown: the battle itself never notices. */
  between(a = 1) {
    if (this.done) return; this.a = a; const w = this.wasAt, m = (from, to) => a < 1 && w ? from + (to - from) * a : to; this.now = m(w?.time ?? 0, this.time); this.irisR = m(w?.r ?? 1, this.iris.r); for (const f of this.out) f.place(a); this.fx.show(a); this.menu.show(a);
    const l = this.lamp, o = w?.lamp?.of === l ? w.lamp : null; if (l) l.s = o ? { x: m(o.x, l.x), z: m(o.z, l.z), lift: m(o.lift, l.lift), tilt: m(o.tilt, l.tilt) } : { x: l.x, z: l.z, lift: l.lift, tilt: l.tilt }; this.sxp = this.xp?.map((x, i) => w?.xp ? m(w.xp[i] ?? x.xp, x.xp) : x.xp);
    this.engine.clearView?.([...this.sides[0], ...this.sides[1], this.me, this.them].map(f => f && { x: f.sx ?? f.x, z: f.sz ?? f.z, r: 1.1 })); this.engine.walkers?.([...this.out, ...[this.me, this.them].filter(Boolean)].map(f => ({ x: f.sx ?? f.x, z: f.sz ?? f.z, r: .4 })));
  }
  /** Takes everything down. Safe to call at any time, more than once. */
  close() { if (this.shut) return; this.shut = this.done = true; for (const s of [...this.sprites]) this.drop(s); for (const l of this.lights) l.remove?.(); this.lights = []; this.fx.clear(); this.tweens.length = 0; this.sides = [[null, null], [null, null]]; this.me = this.them = null; const e = this.engine; if (this.zoomed) e.zoom?.(0); this.zoomed = 0; e.lookBack?.(0); e.fade?.(0); e.flash?.(0); e.walkers?.([]); e.clearView?.([]); for (const s of this.hide) s.hidden = false; for (const f of this.moved ?? []) f(); this.moved = []; this.menu.close(); }

  // --- The whole battle ---
  *main() {
    const b = this.battle; yield* this.enter(); yield* this.show(b.start());
    while (!b.over) {
      let mine; if (b.needsSwap(0) || b.needsSwap(1)) mine = b.needsSwap(0) ? this.pilot ? this.pilot(this) : yield* this.menu.stepIn() : [null, null]; else { yield* this.steady(); mine = this.pilot ? this.pilot(this) : yield* this.menu.turn(); this.onturn?.(); }
      yield* this.show(b.resolve(mine, b.choose(1)));
    }
    const r = yield* this.finish(); yield* this.leave(); return r;
  }
  /** Until every bar has settled where the rules say it is. */
  *steady() { yield () => this.out.every(f => f.hp === f.to.hp && f.sta === f.to.sta); this.check?.(this); }
  *shut_(dur, x = .5, y = .5) { this.iris.x = x; this.iris.y = y; yield* this.move(dur, t => { this.iris.r = 1 - t; }, 'both'); }
  *enter() {
    const e = this.engine, b = this.battle, at = this.at, size = e.size, s = size.scale ?? 1, big = { w: Math.floor(size.w * s / (s + 1)), h: Math.floor(size.h * s / (s + 1)) }, zoom = big.w >= 400 && big.h >= 236 || (big.w >= 290 && big.h >= 420) ? 1 : 0, now = zoom ? big : { w: size.w, h: size.h };
    this.audio.music(this.kind === 'wild' ? 'battle' : this.kind); const own = b.standing(0, 1) ? 2 : 1, foes = b.standing(1, 1) ? 2 : 1;
    this.ground = findGround(this.map, at, own, foes, { flags: this.flags, walk: this.walk, size: now, low: this.menu.height(now.w, now.h), crowd: this.others.filter(o => !o.wild) }); const g = this.ground;
    const p = e.project(at.x, e.heightAt(at.x, at.z) + .7, at.z, {}); // Everybody who may come out is fetched while the light closes in, so nobody arrives late.
    const early = [...new Set([...b.teams[0], ...b.teams[1]].map(x => 'kith/' + x.k.species))].map(sheet => { const s = this.add({ sheet, x: at.x, z: at.z }); s.hidden = true; return s; }); yield .1; yield* this.shut_(.26, p.x / size.w, p.y / size.h); let left = 2; yield () => (left -= this.dt) < 0 || artReady && early.every(s => s.sheet?.ready !== undefined ? s.sheet.ready : typeof s.sheet === 'string' || s.sheet?.d === undefined); for (const s of early) this.drop(s);
    for (const q of this.hide) q.hidden = true; this.makeRoom(); if (zoom) { e.zoom?.(1); this.zoomed = 1; } this.aimCamera(now);
    this.me = { ...g.keeper, sprite: this.add({ sheet: this.keeper, x: g.keeper.x, z: g.keeper.z, face: 'e', anim: 'idle', main: true }) }; if (this.trainer) this.them = { ...g.rival, sprite: this.add({ sheet: this.trainer.sheet ?? 'folk/etta', x: g.rival.x, z: g.rival.z, face: 'sw', anim: 'idle' }) };
    this.iris.x = .5; this.iris.y = .42; yield .05; this.tween(.34, t => { this.iris.r = t; }, 'both'); yield .12; this.tween(.3, t => { this.showPlates = t; });
  }
  /** Wild kith wandering near by slip off for now. People step out of the way too if they stand among the fighters; the rest turn and watch. */
  makeRoom() { const g = this.ground, spots = [...g.own, ...g.foe, g.keeper, g.rival]; this.moved = []; for (const o of this.others) { const s = o.sprite; if (!s || s.hidden) continue; const near = Math.min(...spots.map(p => Math.hypot(p.x - o.x, p.z - o.z))); if (near < 1.9 || o.wild && near < 7) { s.hidden = true; this.moved.push(() => { s.hidden = false; }); } else if (!o.wild && near < 8) { const was = s.face, anim = s.anim, a = Math.atan2(g.z - o.z, g.x - o.x); s.face = ['e', 'se', 's', 'sw', 'w', 'nw', 'n', 'ne'][(Math.round(a / (Math.PI / 4)) + 8) % 8]; if (anim === 'walk' || anim === 'run') s.anim = 'idle'; this.moved.push(() => { s.face = was; s.anim = anim; }); } } }
  /** Puts the fight in the middle of what the menu leaves free. */
  aimCamera(now = this.engine.size) { const e = this.engine, g = this.ground, low = this.menu.height(now.w, now.h), want = g.z - g.y - .3 + low / 48; let z = want + .7 + g.y; for (let i = 0; i < 4; i++) z = want + .7 + e.heightAt(g.x, z); this.engine.lookAt?.(g.x, z, 0); }
  *leave() { yield .1; yield* this.shut_(.24); this.close2(); yield .05; this.iris.x = .5; this.iris.y = .5; yield* this.move(.26, t => { this.iris.r = t; }, 'both'); }
  close2() { const keep = this.iris; this.fx.clear(); for (const s of [...this.sprites]) this.drop(s); this.sides = [[null, null], [null, null]]; this.me = this.them = null; this.showPlates = 0; this.lines = []; if (this.zoomed) this.engine.zoom?.(0); this.zoomed = 0; this.engine.lookBack?.(0); for (const s of this.hide) s.hidden = false; for (const f of this.moved ?? []) f(); this.moved = []; this.engine.walkers?.([]); this.engine.clearView?.([]); this.tweens.length = 0; keep.r = 0; }

  // --- Telling a list of events ---
  *show(events) {
    for (let i = 0; i < events.length; i++) {
      const e = events[i];
      if (e.kind === 'Use') i = yield* this.attack(events, i); else if (e.kind === 'Switch') { const more = [e]; while (events[i + 1]?.kind === 'Switch') more.push(events[++i]); yield* this.steps(more); }
      else if (e.kind === 'Throw') i = yield* this.throwLantern(events, i); else if (e.kind === 'Rest') { yield* this.one(e, null); this.fighter(e.side, e.slot)?.see(e.view); }
      else if (e.kind === 'TurnEnd') this.fighter(e.side, e.slot)?.see(e.view); else if (e.kind === 'End' || e.kind === 'NeedSwap' || e.kind === 'TeamUp') this.say(e.text); else { i = yield* this.follow(events, i, this.acting); this.acting = null; }
    }
    yield* this.steady();
  }
  /** All that follows from one act, or happens at the end of a turn: each fighter's own story in order, everybody's side by side. */
  *follow(events, i, late = null) {
    const chains = new Map(); let n = i; for (; n < events.length && FOLLOWS.has(events[n].kind); n++) { const e = events[n], k = e.side * 2 + e.slot; if (!chains.has(k)) chains.set(k, []); chains.get(k).push(e); }
    const self = this, order = [...chains.values()]; yield* this.all(order.map((l, k) => (function* () { const f = self.fighter(l[0].side, l[0].slot); if (f && f === late && order.length > 1) yield .14; else if (k) yield Math.min(.24, k * .08); for (let j = 0; j < l.length; j++) { yield* self.one(l[j], l[j + 1]); self.fighter(l[j].side, l[j].slot)?.see(l[j].view); } })())); return n - 1;
  }
  /** One thing that happened to one fighter. next: what comes to the same one after it, which need not wait for the words to fade. */
  *one(e, next) {
      const f = this.fighter(e.side, e.slot), more = !!next; switch (e.kind) {
        case 'Damage': yield* this.hurt(e, f, next); break;
        case 'Heal': this.say(e.text); if (e.moveKey === 'salve') this.spent('salve'); f?.see(e.view); if (f) { this.fx.glow(f.where, GOOD); if (e.value > 0) this.pop(f, '+' + e.value, '#a2c95a', { big: true }); this.audio.play('heal', { pan: this.pan(e.side) }); } yield more ? .14 : .2; break;
        case 'StaminaChange': this.say(e.text); if (e.moveKey === 'tonic') this.spent('tonic'); f?.see(e.view); if (f) { this.fx.lift(f.where, e.value > 0, TONES.Water, 1); this.pop(f, `${e.value > 0 ? '+' : ''}${e.value} stamina`, '#8fdcdc'); } this.audio.play('stamina', { pan: this.pan(e.side) }); yield more ? .12 : .18; break;
        case 'Status': this.say(e.text); f?.see(e.view); if (f) { f.chip = { status: e.status, t: this.time }; const good = !rules.conditions[e.status]?.harmful; if (good) this.fx.glow(f.where, WARM); else this.fx.land(FX[e.status] ?? 'None', 1, f.where, 1); this.pop(f, e.status, good ? '#ffe88c' : '#fbc6c4', { dur: .9 }); } this.audio.play(e.status, { pan: this.pan(e.side) }); yield more ? .15 : .22; break;
        case 'StatusEnd': this.say(e.text); f?.see(e.view); if (e.text) { if (f) this.fx.glow(f.where, TONES.None, .4); if (e.moveKey || !e.status || e.status === 'None') this.audio.play('cleanse', { pan: this.pan(e.side) }); yield more ? .1 : .16; } break;
        case 'StatChange': yield* this.shift(e, f, next); break;
        case 'Blocked': yield* this.blocked(e, f); break;
        case 'Rest': this.say(e.text); f?.see(e.view); if (f) { this.fx.zeds(f.where); f.sprite.play('sleep', 'idle'); this.pop(f, `+${e.value} stamina`, '#8fdcdc'); } yield .28; if (f) f.sprite.once = null; break;
        case 'Overexert': this.say(e.text); f?.see(e.view); if (f) { this.fx.land('Earth', 1, f.where, 1); this.pop(f, '-' + e.value, '#ee8f58', { big: true }); f.sprite.play('hurt'); this.bump(1); } this.audio.play('hit', { pan: this.pan(e.side) }); yield more ? .24 : .36; break;
        case 'Trait': this.say(e.text); f?.see(e.view); if (f) this.fx.ringOut(f.where, WARM, 18, .4); yield more ? .14 : .2; break;
        case 'Faint': yield* this.faint(e, f); break;
        case 'Text': default: if (e.moveKey === 'starbell') { this.spent('starbell'); this.audio.play('heal'); } this.say(e.text); if (e.text) yield more ? .2 : .4;
      }
  }
  spent(key) { if (take(this.save, key)) this.usedItems.push(key); }

  /** Everybody in the list steps in, and whoever stood there steps back. */
  *steps(list) {
    let last = 0; for (const [n, e] of list.entries()) {
      this.say(e.text); const old = this.fighter(e.side, e.slot), keeper = e.side ? this.them : this.me; if (old) { this.sides[e.side][e.slot] = null; const s = old.sprite; this.tween(.2, t => { s.alpha = 1 - t; s.z = old.z + (e.side ? -.5 : .5) * t; }, 'in', () => this.drop(s)); this.audio.play('Swap', { pan: this.pan(e.side) }); yield .16; }
      const g = this.ground[e.side ? 'foe' : 'own'], home = g[e.slot] ?? { x: g[0].x + (e.side ? 2.4 : -2), z: g[0].z + 1.3 }, f = new Fighter(this, e.side, e.slot, e.view, home); this.sides[e.side][e.slot] = f; this.tween(.3, t => { f.plate = t; }); const no = e.view.species, wild = e.side === 1 && !this.them, L = f.tall / 26;
      if (wild) { const elder = e.view.elder; f.sprite.alpha = elder ? 0 : 1; this.tween(.34, t => { f.lift = Math.sin(t * Math.PI) * .45; if (elder) f.sprite.alpha = t; }, 'line', () => { this.burst('dust', f, { count: 5 }, .05); if (elder) this.bump(3); }); if (elder) { this.fx.ringOut(f.where, WARM, 46, .7); this.shine(f, '#ffe88c', 1, 1.2, 7); } if (e.view.prismatic) this.fx.glow(f.where, TONES.Light, .9); last = elder ? .7 : .36; }
      else {
        const dx = (keeper?.x ?? home.x) - home.x, dz = (keeper?.z ?? home.z) - home.z, tone = e.side ? TONES.Mind : WARM; if (keeper) { keeper.sprite.play(e.side ? 'talk' : 'hold'); keeper.sprite.anim = 'idle'; }
        f.sprite.alpha = 0; this.tween(.3, t => { f.ox = dx * (1 - t); f.oz = dz * (1 - t); f.lift = Math.sin(t * Math.PI) * 1.15; f.sprite.alpha = Math.min(1, t * 2.2); }, 'line', () => { f.ox = f.oz = f.lift = 0; this.burst('dust', f, { count: 7 }, .05); this.fx.ringOut(f.where, tone, 14 + L * 5, .34); }); this.shine(f, e.side ? '#ee8ba8' : '#ffbd4a', .8, .5, 3.5); last = .36;
      }
      this.audio.kith(no, { pan: this.pan(e.side) }); if (n < list.length - 1) yield list[n + 1].side === e.side ? .14 : .4;
    }
    yield last + .1;
  }

  *attack(events, i) {
    const e = events[i], m = getMove(e.moveKey), f = this.fighter(e.side, e.slot), foeSide = 1 - e.side, L = levelOf(m), el = m.element, T = TONES[el] ?? TONES.None, support = m.kind === 'Support', d = e.side ? -1 : 1; if (!f) return i;
    this.say(e.text); f.see(e.view); this.acting = f; if (events[i + 1]?.kind === 'TeamUp') { const t = events[++i], p = this.fighter(t.side, t.slot); this.say(t.text); if (p) { this.fx.join(p.where, f.where, T); p.sprite.play('attack'); this.pop(p, 'Together!', '#ffe88c'); } this.audio.play('boost', { pan: this.pan(e.side) }); yield .16; }
    // Who this lands on: read ahead to the next thing somebody does.
    const hit = []; for (let j = i + 1; j < events.length && !['Use', 'Rest', 'Throw', 'Switch', 'TurnEnd', 'End', 'NeedSwap'].includes(events[j].kind); j++) { const q = events[j], t = this.fighter(q.side, q.slot); if (t && t !== f && (q.kind === 'Damage' && q.moveKey === m.key || q.kind === 'Blocked' && q.status === 'Veiled' || q.kind === 'Trait' && q.moveKey === 'emberheart') && !hit.includes(t)) hit.push(t); }
    if (support) {
      f.sprite.play('attack'); this.fx.gather(el, f.where, .24); this.audio.play('cast', { pan: this.pan(e.side) }); yield .2; const t = e.targetSide >= 0 && e.targetSide !== e.side ? this.sides[foeSide].filter((q, k) => q && (m.aim === 'BothFoes' || k === e.targetSlot)) : [f]; for (const q of t) { if (q !== f) this.fx.land(el, 1, q.where, d); else this.fx.ringOut(f.where, T, 20, .4); } yield .14;
    } else if (!hit.length) { f.sprite.play('attack'); yield .26; }
    else if (m.kind === 'Physical') {
      const mx = hit.reduce((n, q) => n + q.home.x, 0) / hit.length, mz = hit.reduce((n, q) => n + q.home.z, 0) / hit.length, near = .62 + (f.tall + hit[0].tall) * .0075, tx = mx - d * near - f.home.x, tz = mz + d * near * .45 - f.home.z;
      yield* this.move(.09, t => { f.ox = -d * .28 * t; f.oz = d * .12 * t; }, 'out'); f.sprite.play('attack'); this.audio.move(m); this.burst('dust', f, { count: 4 }, .05); yield* this.move(.14, t => { f.ox = -d * .28 + (tx + d * .28) * t; f.oz = d * .12 + (tz - d * .12) * t; f.lift = Math.sin(t * Math.PI) * (L > 1 ? .7 : .3); }, 'in'); f.lift = 0;
      this.strike(m, L, hit, d); this.tween(.12, t => { f.ox = tx - d * .15 * t; }, 'out', () => this.tween(.22, t => { f.ox = (tx - d * .15) * (1 - t); f.oz = tz * (1 - t); f.lift = Math.sin(t * Math.PI) * .35; }, 'both', () => { f.ox = f.oz = f.lift = 0; }));
    } else {
      f.sprite.play('attack'); this.fx.gather(el, f.where, .2); this.shine(f, T[2], .7, .3, 3); this.audio.move(m); yield .16; if (FLIES[el] && !(el === 'Water' && L === 3) && !(el === 'Fire' && L === 3 && hit.length > 1)) { for (const q of hit) this.fx.fly(el, L, f.where, q.where, .18); yield .19; } else yield .06; this.strike(m, L, hit, d);
    }
    this.acting = f; return i;
  }
  /** The moment it lands: the element's own look, sparks in the world, light, a shake. */
  strike(m, L, hit, d) { const T = TONES[m.element] ?? TONES.None, [k, n] = BURST[m.element] ?? BURST.None; for (const q of hit) { this.fx.land(m.element, L, q.where, d); this.burst(k, q, { count: Math.round(n * (.6 + L * .35)), colours: m.element === 'None' ? undefined : [T[1], T[2], T[3]] }); this.shine(q, T[2], .5 + L * .25, .35 + L * .1, 3 + L); } if (L === 3 || m.element === 'Storm') { this.engine.flash?.(m.element === 'Shadow' ? .1 : .16 + L * .03, T[3]); this.tween(.12, t => { if (t >= 1) this.engine.flash?.(0); }); } this.struck = { key: m.key, L }; }
  *hurt(e, f, next) {
    this.say(e.text); if (!f) return; const move = e.moveKey && this.struck?.key === e.moveKey ? this.struck : null, n = e.multiplier, strong = n > 1.1, weak = n < .9; f.see(e.view); f.sprite.flash = 1; this.tween(.1, t => { f.sprite.flash = t >= 1 ? 0 : 1; }); f.sprite.play('hurt'); const back = f.side ? 1 : -1, far = move ? .1 + move.L * .08 : .06; this.tween(.22, t => { const k = Math.sin(t * Math.PI) * far; f.ox = back * k; f.oz = -back * k * .45; }, 'out', () => { f.ox = f.oz = 0; });
    this.pop(f, String(e.value), strong ? '#ffbd4a' : weak ? '#b9b09f' : '#fff7d6', { big: true, dur: .85, edge: strong ? '#6b2738' : C.ink });
    if (move) { if (strong || weak) this.pop(f, strong ? n > 3 ? 'Right at the weak spot!' : 'Weak spot!' : n < .3 ? 'Hardly a thing' : 'Barely', strong ? '#ffe88c' : '#dcd3b8', { dur: .85, edge: strong ? '#6b2738' : C.ink }); this.audio.play(strong ? 'hit-strong' : weak ? 'hit-weak' : 'hit', { pan: this.pan(e.side) }); this.bump(move.L, strong ? 1.5 : 1); this.freeze = .03 + move.L * .015 + (strong ? .03 : 0); if (strong) this.burst('sparks', f, { count: 8 }); }
    else { if (e.status !== 'None') this.fx.land(FX[e.status] ?? 'None', 1, f.where, 1); this.audio.play(e.status !== 'None' ? e.status : 'hit-weak', { pan: this.pan(e.side), volume: .7 }); }
    yield next?.kind === 'Faint' ? .2 : next ? .14 : move ? .2 : .18;
  }
  *shift(e, f, next) { this.say(e.text); f?.see(e.view); const up = e.value > 0; if (f && e.value) { this.fx.lift(f.where, up, up ? GOOD : POOR, Math.abs(e.value) * 2); this.pop(f, `${SHORT[e.stat]} ${up ? '+' : ''}${e.value}`, up ? '#d6e27e' : '#fbc6c4', { dur: .9 }); this.audio.play(up ? 'boost' : 'drop', { pan: this.pan(e.side) }); } yield next ? .1 : .19; }
  *blocked(e, f) {
    this.say(e.text); if (!f) { yield .3; return; } f.see(e.view); if (e.status === 'Veiled') { this.pop(f, 'Missed', '#fff7d6'); this.audio.play('guard', { pan: this.pan(e.side) }); yield* this.move(.3, t => { f.ox = Math.sin(t * Math.PI) * .5 * (f.side ? 1 : -1); f.sprite.alpha = 1 - Math.sin(t * Math.PI) * .7; }, 'line'); f.ox = 0; f.sprite.alpha = 1; return; }
    const cold = f.conds.some(c => c.status === 'Frozen'); this.fx.land(cold ? 'Ice' : 'Mind', 1, f.where, 1); yield* this.move(.28, t => { f.ox = Math.sin(t * 30) * .05; }, 'line'); f.ox = 0;
  }
  *faint(e, f) { this.say(e.text); if (!f) return; f.see(e.view); this.audio.kith(f.view.species, { pitch: .75, pan: this.pan(e.side) }); f.sprite.play('faint', 'hold'); yield .26; this.audio.play('faint', { pan: this.pan(e.side) }); this.burst('motes', f, { count: 14 }); yield* this.move(.24, t => { f.sprite.alpha = 1 - t; f.plate = 1 - t; }, 'in'); if (this.sides[e.side][e.slot] === f) this.sides[e.side][e.slot] = null; this.drop(f.sprite); }

  /** The throw: a high arc, the lid opens, the light draws it in, it shivers, and then it stays lit or goes out. */
  *throwLantern(events, i) {
    const e = events[i], f = this.fighter(e.side, e.slot), key = e.moveKey, colour = getLantern(key).colour, tones = [C.amber, colour, '#ffe88c', '#fff7d6'], eng = this.engine; this.spent(key); this.say(e.text); if (!f) return i; const me = this.me ?? { x: f.x - 6, z: f.z + 3 };
    me.sprite?.play('throw'); if (me.sprite) me.sprite.anim = 'idle'; yield .16; this.tween(.3, t => { f.plate = 1 - t; }); this.audio.play('lantern-throw'); const l = this.lamp = { key, colour, x: me.x + .3, z: me.z, lift: 1, open: 0, glow: .6, tilt: 0, bright: e.critical }, x0 = l.x, z0 = l.z, x1 = f.home.x - .05, z1 = f.home.z + .35;
    const at = () => { const v = l.s ?? l, q = eng.project(v.x, eng.heightAt(v.x, v.z) + v.lift, v.z, {}); return { x: q.x, y: q.y, mid: 6 }; }; l.at = at; let trail = 0;
    yield* this.move(.42, t => { l.x = x0 + (x1 - x0) * t; l.z = z0 + (z1 - z0) * t; l.lift = 1 + .7 * t + Math.sin(t * Math.PI) * 1.9; l.tilt = Math.sin(t * 16) * 4; if (t > trail) { trail += .16; const q = at(); this.fx.add(.3, (p, k) => p.dot(q.x + Math.sin(k * 9) * 2, q.y - 5 + k * 6, k < .5 ? '#fff7d6' : colour, k < .4 ? 2 : 1)); } }, 'line');
    l.tilt = 0; this.audio.play(e.critical ? 'lantern-bright' : 'lantern-open'); this.audio.duck(.6, 1); this.tween(.12, t => { l.open = t; }); l.glow = 1; this.shine({ x: l.x, z: l.z }, colour, 1.2, 1.1, e.critical ? 8 : 5.5); eng.fade?.(.22, '#1d1626'); if (e.critical) { this.fx.ringOut(at, tones, 54, .6); eng.flash?.(.25, '#fff7d6'); this.tween(.15, t => { if (t >= 1) eng.flash?.(0); }); }
    this.fx.pullIn(f.where, at, colour, .5); f.sprite.tint = [1.35, 1.2, .8]; this.tween(.2, t => { f.sprite.glow = t; }); const s = f.sprite; yield* this.move(.42, t => { s.alpha = 1 - t; f.plate = 0; f.lift = t * .8; }, 'in'); f.lift = 0; s.hidden = true; this.tween(.08, t => { l.open = 1 - t; }); this.fx.ringOut(at, tones, 16, .3); yield .1;
    const h0 = l.lift; yield* this.move(.18, t => { l.lift = h0 * (1 - t); }, 'in'); this.burst('dust', l, { count: 5 }, .05); this.audio.play('Soft'); yield* this.move(.12, t => { l.lift = Math.sin(t * Math.PI) * .18; }, 'line'); l.lift = 0; yield .12;
    for (;;) {
      const q = events[++i]; if (!q) break; if (q.text) this.say(q.text);
      if (q.kind === 'Flicker') { this.audio.play('shiver-' + Math.min(3, q.value)); this.shine(l, colour, .7, .4, 3.4); yield* this.move(.36, t => { l.tilt = Math.sin(t * Math.PI * 3) * 3.2 * (1 - t * .4); l.glow = .35 + .65 * Math.abs(Math.cos(t * Math.PI * 1.5)); }, 'line'); l.tilt = 0; l.glow = .8; yield .13; continue; }
      if (q.kind === 'Bonded') { l.glow = 1; l.lit = true; eng.fade?.(0); this.audio.play('lantern-lit'); this.fx.ringOut(at, tones, 34, .6); this.fx.glow(at, tones, .8); this.burst('motes', l, { count: 24, colours: ['#fff7d6', '#ffe88c', colour] }); this.shine(l, colour, 1.3, 1, 6.5); this.sides[f.side][f.slot] = null; this.drop(s); yield .75; const it = this.lamp; this.tween(.25, t => { it.gone = t; }, 'in', () => { if (this.lamp === it) this.lamp = null; }); yield .1; break; }
      if (q.kind === 'BreakFree') { eng.fade?.(0); this.audio.play('lantern-out'); this.tween(.06, t => { l.open = t; }); this.fx.ringOut(at, tones, 24, .3); this.fx.land('None', 2, at, 1); this.burst('sparks', l, { count: 12 }); this.bump(1); s.hidden = false; s.tint = null; s.glow = f.view.elder ? .35 : 0; f.see(q.view); yield* this.move(.26, t => { s.alpha = Math.min(1, t * 2); f.plate = t; f.lift = Math.sin(t * Math.PI) * .7; }, 'line'); f.lift = 0; s.alpha = 1; this.lamp = null; this.burst('smoke', { x: x1, z: z1 }, { count: 4 }); this.audio.kith(f.view.species, { pan: .5 }); yield .16; break; }
      i--; break;
    }
    eng.fade?.(0); return i;
  }

  // --- What follows ---
  *finish() {
    const b = this.battle, r = b.result, foes = b.teams[1].map(x => x.k), t = this.trainer, won = r === 0 || r === 3; yield .2; this.menu.quiet = true;
    if (won) { this.audio.music(r === 3 && b.caught.length ? 'friend' : 'won'); for (const f of this.sides[0].filter(Boolean)) this.tween(.42, k => { f.lift = Math.abs(Math.sin(k * Math.PI * 2)) * .5; }, 'line', () => { f.lift = 0; }); if (this.kind !== 'wild') yield* this.tell(this.elder >= 0 ? elders[this.elder].yields : t?.lose ?? `${t?.name ?? 'Your rival'} is out of kith. You win!`, 1); else if (r === 0) yield* this.tell('You win!'); }
    else if (r === 1) { this.audio.music('lost'); yield* this.tell(this.kind === 'wild' ? 'Everyone is worn out. You find your way back.' : 'Everyone is worn out. You did well to get this far.', 1); } else { this.audio.play('Run'); if (this.me) { this.me.sprite.anim = 'walk'; this.me.sprite.face = 'w'; } yield .45; }
    const glimmer = this.save.glimmer, after = settle(this.save, b, { rival: this.kind === 'rival' ? t?.name ?? 'Your rival' : undefined, prize: this.prize, elder: this.elder >= 0 ? this.elder : undefined, place: this.place }); yield* this.growth(after);
    return { result: b.caught.length && r !== 1 ? 'caught' : ['won', 'lost', 'ran', 'caught'][r], won, lost: r === 1, ran: r === 2, caught: [...b.caught], caughtOne: b.caught[0], xp: after.reduce((n, x) => n + (x.kind === 'Xp' ? x.value : 0), 0), glimmer: this.save.glimmer - glimmer, usedItems: [...this.usedItems], threw: this.usedItems.some(k => k !== 'salve' && k !== 'tonic' && k !== 'starbell'), foes, after };
  }
  *growth(after) {
    const rows = after.filter(x => x.kind === 'Xp').map(x => ({ team: x.team, kith: x.kith, from: x.from, to: x.to, gain: x.value, xp: x.from.xp, level: x.from.level, species: after.find(y => y.kind === 'Grown' && y.kith === x.kith)?.species.from ?? x.kith.species, flash: 0 }));
    // A new form is fetched while the bars fill, and plates keep up with whoever grows.
    for (const x of after) if (x.kind === 'Grown') this.add({ sheet: 'kith/' + x.species.to, x: this.ground.x, z: this.ground.z }).hidden = true;
    const renew = x => { const f = this.sides[0].find(q => q && q.view.teamIndex === x.team); if (!f) return; const k = x.kith, max = x.stats ? x.stats.to[0] : f.view.maxHp; f.view = { ...f.view, name: displayName(k), level: k.level, maxHp: Math.max(max, k.hp), hp: k.hp }; f.aim('hp', k.hp); };
    if (rows.length) { this.xp = rows; this.lines = []; yield .22; const ups = rows.reduce((n, x) => Math.max(n, x.to.level - x.from.level), 0); let beep = 0, before = rows.map(x => x.level); const dur = .75 + Math.min(3, ups) * .25; this.tween(dur, t => { rows.forEach((x, i) => { x.xp = x.from.xp + (x.to.xp - x.from.xp) * t; while (x.level < x.to.level && x.xp >= xpForLevel(x.species, x.level + 1)) x.level++; if (t >= 1) x.level = x.to.level; if (x.level > before[i]) { before[i] = x.level; x.flash = this.time; this.audio.play('level-up'); } }); if (this.time - beep > .06) { beep = this.time; this.audio.play('xp', { pitch: 1 + t }); } }, 'both'); yield dur + .25; }
    for (const x of after) {
      const row = rows.find(r => r.kith === x.kith); if (x.kind === 'Xp') continue;
      if (x.kind === 'LevelUp') { renew(x); if (row) { row.stats = x.stats; row.shown = this.time; } this.audio.play('level-up'); yield* this.tell(x.text, this.battle.fought.has(x.team) ? .9 : .35); if (row) row.stats = null; }
      else if (x.kind === 'Learned') { this.audio.play('new-skill'); yield* this.tell(x.text, .8); }
      else if (x.kind === 'MovesFull') { this.audio.play('new-skill'); const keep = this.xp; this.xp = null; const n = this.pilot ? this.pilot(this, x) : yield* this.menu.forget(x.kith, x.move); this.xp = keep; if (Number.isInteger(n) && n >= 0 && n < 4) { const old = getMove(x.kith.moves[n]).name; x.kith.moves[n] = x.move; yield* this.tell(`${displayName(x.kith)} forgets ${old}, and learns ${getMove(x.move).name}.`, .7); } }
      else if (x.kind === 'Grown') { this.xp = null; yield* this.grow(x, renew); this.xp = rows; if (row) row.species = x.species.to; }
      else { if (x.kind === 'Sigil') { this.audio.play('new-skill'); if (this.me) this.fx.ringOut(() => this.spotOf(this.me), WARM, 40, .8); } yield* this.tell(x.text, .6); }
    }
    this.xp = null; if (rows.length) yield .15;
  }
  spotOf(o, tall = 38) { const q = this.engine.project(o.x, this.engine.heightAt(o.x, o.z), o.z, {}); return { x: q.x, y: q.y, mid: tall / 2 }; }
  *grow(x, renew) {
    let f = this.sides[0].find(q => q && this.battle.activeIndex(0, q.slot) === x.team); if (!f) { const slot = this.sides[0][0] ? this.ground.own[1] && !this.sides[0][1] ? 1 : -1 : 0; if (slot < 0) { this.audio.play('grow'); yield* this.tell(x.text, .9); return; } const v = { ...this.battle.view(0, 0) ?? {}, species: x.species.from, hp: 1, stamina: 1, conditions: [], teamIndex: -9 }; f = this.sides[0][slot] = new Fighter(this, 0, slot, v, this.ground.own[slot]); f.sprite.alpha = 0; yield* this.move(.2, t => { f.sprite.alpha = t; }); }
    this.audio.play('grow'); this.audio.duck(.5, 1.6); this.shine(f, '#fff7d6', 1.3, 1.8, 7); for (let k = 0; k < 7; k++) { f.sprite.flash = 1; this.fx.glow(f.where, WARM, .4); yield .16 - k * .015; f.sprite.flash = k < 6 ? 0 : 1; yield .1 - k * .012; }
    f.sprite.setSheet?.('kith/' + x.species.to); f.sized = false; renew(x); f.sp = getSpecies(x.species.to); f.tall = 22 + f.sp.height * 17; this.fx.ringOut(f.where, WARM, 52, .7); this.burst('motes', f, { count: 30 }); this.engine.flash?.(.3, '#fff7d6'); this.bump(2); yield .12; this.engine.flash?.(0); yield* this.move(.25, t => { f.sprite.flash = 1 - t; }); this.audio.kith(x.species.to); f.sprite.play('attack'); yield* this.tell(x.text, 1.1);
  }

  // --- Painting ---
  draw(ctx, W = this.engine.size.w, H = this.engine.size.h) {
    if (this.shut) return; const p = new Pix(ctx, W, H), t = this.now; this.p = p;
    if (this.lamp) { const l = this.lamp, q = l.at(); if (!(l.gone > 0 && Math.floor(l.gone * 9) % 2)) { p.box(q.x - 5, q.y + 1 + l.s.lift * 24, 10, 2, 'rgba(29,22,38,.45)'); if (l.open > .3 && l.s.lift > .3) { const H = Math.round((l.s.lift * 24 + 6) * l.open); for (let j = 0; j < H; j++) { const w = 4 + j * .42, y = Math.round(q.y - 3 + j), thin = j / H; for (let i = -Math.round(w); i < w; i++) { const X = Math.round(q.x) + i, edge = Math.abs(i) / w; if ((X + y) & 1 && (thin > .25 || edge > .6) || edge > .75 && (X & 1)) continue; p.box(X, y, 1, 1, edge < .45 ? C.light : '#ffe88c'); } } } p.lantern(q.x, q.y, l.colour, { ...l, tilt: l.s.tilt }); } }
    const marks = this.menu.marks(); this.seat(W, H); this.menu.drawRings(p, marks); for (const f of this.out) if (f.plate > .5 && this.showPlates > .5 && !this.xp) this.plate(p, f, marks); this.fx.draw(p, false); this.fx.draw(p, true); if (marks) this.menu.drawMarks(p, marks);
    if (this.xp) this.drawXp(p); if (this.menu.quiet) this.caption(p); else this.late(p); this.menu.draw(p); if (this.irisR < 1) this.drawIris(p);
  }
  /** Finds a place for everybody's plate: over the head for them, under the feet for yours, and never over another fighter. Only looked for again when somebody comes or goes. */
  seat(W, H) {
    const all = this.out, key = W + 'x' + H + all.map(f => `${f.side}${f.slot}${f.view.name}${f.view.level}${f.conds.map(c => c.status)}${f.view.spent}${Math.round(f.homeSpot().x)}`).join() + this.menu.quiet; if (key === this.seated) return; this.seated = key; const low = this.menu.quiet ? H - 51 : this.menu.top > 0 ? this.menu.top - 2 : H - 3, high = this.menu.quiet || this.menu.top > 0 ? 3 : this.menu.height(W, H) + 2, placed = [];
    const bodies = [...all.map(f => { const q = f.homeSpot(), b = f.body; return { f, x: q.x - b.l, y: q.y - b.top, w: b.l + b.r, h: b.top + b.low }; }), ...[this.me, this.them].filter(Boolean).map(o => { const q = this.spotOf(o); return { f: null, x: q.x - 9, y: q.y - 38, w: 18, h: 42 }; })], over = (a, b) => Math.max(0, Math.min(a.x + a.w, b.x + b.w) - Math.max(a.x, b.x)) * Math.max(0, Math.min(a.y + a.h, b.y + b.h) - Math.max(a.y, b.y));
    for (const f of all) {
      const v = f.view, q = f.homeSpot(), w = Math.max(56, widthOf(v.name) + widthOf('Lv ' + v.level) + 13, f.conds.reduce((n, c) => n + widthOf(c.status) + 7, 0)), h = 19 + (f.conds.length ? 10 : 0) + (v.spent ? 9 : 0), up = q.y - f.body.top - h - 2, down = q.y + f.body.low + 4; let best = null, least = 1e9;
      for (const [y, c] of f.side ? [[up, 0], [down, 60]] : [[down, 0], [up, 60]]) for (const dx of [0, -8, 8, -16, 16, -26, 26, -38, 38, -50, 50]) for (const dy of [0, 5, 10, 16]) { const r = { x: Math.round(q.x - w / 2 + dx), y: Math.round(y + (y === down ? dy : -dy)), w, h }, X = Math.max(3, Math.min(W - w - 3, r.x)), Y = Math.max(high, Math.min(low - h, r.y)); let n = c + Math.abs(dx) * 1.1 + dy * 2 + Math.abs(X - r.x) * 2 + Math.abs(Y - r.y) * 5; r.x = X; r.y = Y; for (const b of bodies) n += over(r, b) * (b.f === f ? .5 : 1); for (const b of placed) n += over(r, b) * 3; if (n < least) { least = n; best = r; } } f.seat = best; placed.push({ ...best, x: best.x - 2, y: best.y - 2, w: best.w + 4, h: best.h + 4 });
    }
  }
  /** Name, level, Vigor, stamina and conditions. */
  plate(p, f, marks) {
    const v = f.view, { x, y, w } = f.seat, share = f.shp / v.maxHp, tone = share > .5 ? HP[0] : share > .2 ? HP[1] : HP[2], mine = f.side === 0, m = marks?.find(k => k.f === f), hint = m?.hurt ? Math.min(1, m.hurt / v.maxHp) : 0;
    if (!p.cloth('dark', x, y, w, 19)) p.box(x, y, w, 19, 'rgba(29,22,38,.8)'); p.text(v.name, x + 4, y + 3, mine ? '#ffe88c' : C.light); p.text('Lv ' + v.level, x + w - 4, y + 3, '#dcd3b8', { align: 1 }); p.bar(x + 4, y + 11, w - 8, 3, share, tone, { hint, blink: Math.floor(this.now * 5) % 2 === 0 }); p.bar(x + 4, y + 16, w - 8, 1, f.ssta / v.maxStamina, STA);
    const wide = f.conds.reduce((n, c) => n + widthOf(c.status) + 7, 0); let X = Math.round(x + (w - wide) / 2); for (const c of f.conds) { const n = widthOf(c.status) + 4; p.box(X, y + 18, n + 2, 10, C.ink); p.box(X + 1, y + 19, n, 8, rules.conditions[c.status]?.colour ?? '#dcd3b8'); p.text(c.status, X + 3, y + 20, C.ink); X += n + 3; } if (v.spent) p.text('Out of breath', x + w / 2, y + 21 + (f.conds.length ? 10 : 0), '#ee8f58', { align: .5, edge: C.ink });
  }
  /** The end of the last turn, small and out of the way at the right, while the menu is already open. */
  late(p) { const l = this.lines.filter(q => q.t >= 0 && q.t < 1.6 && !q.old).slice(-3); let y = (this.menu.top > 0 ? this.menu.y0 : p.h) - 5; for (const q of [...l].reverse()) { const w = widthOf(q.s) + 10, x = p.w - w - 3; y -= 12; if (!p.cloth('dark', x, y, w, 12)) p.box(x, y, w, 12, C.ink); p.text(q.s, x + 5, y + 3, C.cream); } }
  caption(p) {
    const l = this.said(), w = Math.min(p.w - 12, 330), x = (p.w - w) >> 1; let y = p.h - 35;
    if (l.length) { const rows = []; l.forEach((q, i) => { for (const s of wrap(q.s, w - 20, 'big', 2)) rows.push([s, i === l.length - 1 || q.t < .5]); }); const show = rows.slice(-3), h = show.length === 3 ? 44 : 31; y = p.h - h - 4; p.panel(x, y, w, h); show.forEach(([s, now], i) => p.text(s, x + 10, y + (show.length === 1 ? 11 : 5) + i * 13, now ? C.light : '#b9b09f', { size: 'big' })); }
    this.menu.drawHurry(p, x + w - 14, y - 10);
  }
  drawXp(p) {
    const n = this.xp.length, cols = Math.min(n, Math.max(1, Math.floor((p.w - 8) / 76))), w = 74, h = 44, x0 = (p.w - cols * (w + 2)) >> 1, y0 = p.h - 40 - Math.ceil(n / cols) * (h + 4);
    this.xp.forEach((r, i) => {
      const x = x0 + (i % cols) * (w + 2), y = y0 + Math.floor(i / cols) * (h + 4), up = r.flash && this.now - r.flash < .5, a = xpForLevel(r.species, r.level), b = xpForLevel(r.species, r.level + 1); p.tag(x, y, w, h, { lit: up, hang: 5 }); this.menu.icon(p, r.species, x + 3, y + 3); p.text(displayName(r.kith).slice(0, 9), x + 29, y + 6, C.ink); p.text('Lv ' + r.level, x + 29, y + 17, up ? C.red : C.bark, { size: 'big' }); p.bar(x + 6, y + 31, w - 12, 3, Math.min(1, (this.sxp[i] - a) / Math.max(1, b - a)), XP, { back: '#6e4739' }); p.text('+' + r.gain, x + w - 6, y + 37 - 1, C.bark, { align: 1 });
      if (r.stats) { const H = 72, Y = y - H - 4, X = Math.max(3, Math.min(p.w - 99, x - 10)); p.panel(X, Y, 96, H); Object.keys(SHORT).length; ['Vigor', 'Might', 'Ward', 'Spirit', 'Swift', 'Stamina', 'Poise'].forEach((s, j) => { const was = r.stats.from[j], is = r.stats.to[j]; p.text(s, X + 6, Y + 6 + j * 9, '#dcd3b8'); p.text(String(is), X + 64, Y + 6 + j * 9, C.light, { align: 1 }); if (is > was) p.text('+' + (is - was), X + 90, Y + 6 + j * 9, '#a2c95a', { align: 1 }); }); }
    });
  }
  /** The dark closes in round a pool of lantern light, with a ragged edge. */
  drawIris(p) { const { x, y } = this.iris, r = this.irisR, cx = x * p.w, cy = y * p.h, full = Math.hypot(Math.max(cx, p.w - cx), Math.max(cy, p.h - cy)) + 6, R = r * full; p.g.fillStyle = C.ink; for (let j = 0; j < p.h; j++) { for (const [q, c] of [[R + 5, null], [R, 1]]) { const s = q * q - (j - cy) ** 2, half = s > 0 ? Math.round(Math.sqrt(s)) : 0, l = Math.round(cx - half), k = Math.round(cx + half); if (!half) { if (!c) p.g.fillRect(0, j, p.w, 1); else for (let i = (j & 1); i < p.w; i += 2) { const ss = (R + 5) ** 2 - (j - cy) ** 2; if (ss > 0 && Math.abs(i - cx) < Math.sqrt(ss)) p.g.fillRect(i, j, 1, 1); } continue; } if (!c) { if (l > 0) p.g.fillRect(0, j, l, 1); if (k < p.w) p.g.fillRect(k, j, p.w - k, 1); } else { const o = Math.round(Math.sqrt(Math.max(0, (R + 5) ** 2 - (j - cy) ** 2))); for (let i = Math.round(cx - o); i < l; i++) if ((i + j) & 1) p.g.fillRect(i, j, 1, 1); for (let i = k; i < cx + o; i++) if ((i + j) & 1) p.g.fillRect(i, j, 1, 1); } } } if (R > 2 && R < full * .9) p.ring(cx, cy, R, '#ffbd4a', 1); }
}
