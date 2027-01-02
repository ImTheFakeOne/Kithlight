// Choosing what to do: paper tags on a cord along the bottom of the picture. Targets are chosen in the world itself.
// Works with keys, a gamepad, a mouse and a finger alike: every choice is a box on the picture, and the arrows go to the nearest box that way.
import { getMove, getSpecies, lanterns, items as wares, rules } from '../rules/data.js'; import { displayName } from '../rules/kith.js'; import { count } from '../rules/shop.js'; import { picks } from '../rules/battle.js';
import { C, TONES, widthOf, wrap } from './pix.js';
const BACK = Symbol('back');
export const strength = m => m.power <= 0 ? 0 : m.power < 46 ? 1 : m.power < 65 ? 2 : m.power < 85 ? 3 : m.power < 110 ? 4 : 5;
/** How well it works, in plain words, with a colour that reads on paper and one that reads on the dark. */
export function verdict(n) { return n > 3 ? ['Very strong here', '#2f6145', '#d6e27e', 2] : n > 1.1 ? ['Strong here', '#2f6145', '#a2c95a', 1] : n <= 0 ? ['No effect', '#6c6673', '#928b8c', -3] : n < .3 ? ['Very weak here', '#9c3a3c', '#ee8f58', -2] : n < .9 ? ['Weak here', '#9c3a3c', '#ee8f58', -1] : ['Plain hit', '#6e4739', '#f1d9a2', 0]; }
export function likely(p) { return p >= .995 ? ['Certain', 5] : p >= .75 ? ['Very likely', 4] : p >= .5 ? ['Likely', 3] : p >= .25 ? ['Maybe', 2] : p >= .1 ? ['Unlikely', 1] : ['Hardly', 0]; }
const AIM = { Foe: '', Any: 'Anyone', Self: 'Itself', Ally: 'Partner', BothFoes: 'Both foes', AllOthers: 'Everyone else', OwnSide: 'Your side', Everyone: 'Everyone' }, inside = (r, q) => r && q.x >= r.x && q.y >= r.y && q.x < r.x + r.w && q.y < r.y + r.h;

export class Menu {
  constructor(stage) { this.stage = stage; this.quiet = true; this.items = []; this.index = 0; this.view = ''; this.title = ''; this.for = null; this.aim = null; this.nudge = 0; this.canBack = false; this.last = new Map(); this.rise = this.riseWas = this.seen = 0; this.hurry = null; this.sure = -1; }
  close() { this.quiet = true; this.items = []; this.aim = null; }
  get b() { return this.stage.battle; }
  /** How much of the bottom it takes on a picture this big. */
  height(w = this.stage.engine.size.w, h = this.stage.engine.size.h) { void h; return w >= 400 ? 64 : 134; }
  /** Between two steps, for the picture only. */
  show(a) { this.seen = this.riseWas + (this.rise - this.riseWas) * a; if (!this.quiet) this.layout(); }
  step(dt) { this.riseWas = this.rise; this.nudge = Math.max(0, this.nudge - dt); this.rise = this.quiet ? 0 : Math.min(1, this.rise + dt * 9); }

  // --- Reading what is pressed ---
  poll() {
    const i = this.stage.input; if (!i) return null; let r = null;
    if (i.hover?.fresh) { i.hover.fresh = false; if (this.aim) { const k = this.under(i.hover); if (k >= 0) this.setAim(k); } else { const k = this.items.findIndex(x => inside(x.rect, i.hover)); if (k >= 0 && k !== this.index) this.go(k); } }
    for (const q of i.taps ?? []) { if (this.canBack && inside(this.backRect, q)) r = { back: true }; else if (this.aim) { const k = this.under(q); if (k >= 0) { this.setAim(k); r = { ok: true }; } } else { const k = this.items.findIndex(x => inside(x.rect, q)); if (k >= 0) { this.go(k); r = { ok: true }; } else if (this.pages && q.y > this.top) { if (q.x < 12) this.go(Math.max(0, this.index - 1)); else if (q.x > this.stage.engine.size.w - 12) this.go(Math.min(this.items.length - 1, this.index + 1)); } } break; }
    if (!r) { if (i.pressed('ok')) r = { ok: true }; else if (i.pressed('back')) r = { back: true }; else for (const d of ['left', 'right', 'up', 'down']) if (i.repeat ? i.repeat(d) : i.pressed(d)) { this.nav(d); r = { moved: true }; break; } }
    if (r || i.taps?.length) i.eat(); return r;
  }
  go(k) { if (k === this.index) return; this.index = k; this.sure = -1; this.stage.audio.play('Move'); }
  setAim(k) { if (this.aim.at === k) return; this.aim.at = k; this.stage.audio.play('Move'); }
  /** Which target is under a point: anywhere on the kith or its plate. */
  under(q) { let best = -1, d = 1e9; this.aim.spots.forEach((s, k) => { const f = this.at(s); if (!f) return; const c = f.spot(), dx = Math.abs(q.x - c.x); if (dx < 34 && q.y > c.y - f.body.top - 26 && q.y < c.y + 34 && dx < d) { d = dx; best = k; } }); return best; }
  at(spot) { return spot < 2 ? this.stage.fighter(0, spot) : this.stage.fighter(1, spot - 2); }
  nav(d) {
    if (this.aim) { const l = this.aim.spots, n = l.length, by = l.map((s, k) => [this.at(s)?.spot().x ?? 0, k]).sort((a, b) => a[0] - b[0]).map(x => x[1]), at = by.indexOf(this.aim.at); this.setAim(by[(at + (d === 'right' || d === 'down' ? 1 : n - 1)) % n]); return; }
    if (this.view === 'cards' && this.pages > 1 && (d === 'left' || d === 'right')) { this.go((this.index + (d === 'right' ? 1 : this.items.length - 1)) % this.items.length); return; }
    const a = this.items[this.index]?.rect; if (!a) return; const ax = a.x + a.w / 2, ay = a.y + a.h / 2, side = d === 'left' || d === 'right', s = d === 'right' || d === 'down' ? 1 : -1; let best = -1, far = 1e9;
    for (const wrap_ of [false, true]) { if (best >= 0) break; this.items.forEach((x, k) => { if (!x.rect || k === this.index) return; const q = x.rect, dx = q.x + q.w / 2 - ax, dy = q.y + q.h / 2 - ay, along = (side ? dx : dy) * s, across = Math.abs(side ? dy : dx), over = side ? q.y < a.y + a.h && a.y < q.y + q.h : q.x < a.x + a.w && a.x < q.x + q.w; let c; if (!wrap_) { if (along < 3 || (!over && !side && across > 60)) return; c = along + across * (over ? .3 : 3); } else { if (!over || along >= 0) return; c = along; } if (c < far) { far = c; best = k; } }); }
    if (best >= 0) this.go(best);
  }

  // --- The questions, one after another ---
  *list(view, items, { title = '', back = false, index = 0 } = {}) {
    this.view = view; this.items = items; this.title = title; this.canBack = back; this.index = Math.max(0, Math.min(items.length - 1, index)); this.aim = null; this.sure = -1; if (this.quiet) { this.quiet = false; this.rise = this.riseWas = this.seen = 0; this.stage.input?.eat?.(); } this.layout();
    for (;;) { const r = yield () => this.poll(); if (r.back && back) { this.stage.audio.play('Back'); return BACK; } if (!r.ok) continue; const it = this.items[this.index]; if (!it) continue; if (it.off) { this.nudge = .25; this.stage.audio.play('No'); continue; } if (it.ask && this.sure !== this.index) { this.sure = this.index; this.stage.audio.play('Ok'); continue; } this.stage.audio.play('Ok'); return it; }
  }
  /** Who it goes to, among spots seen from your side. */
  *target(spots, info, first = 0) { this.aim = { spots, at: Math.max(0, first), info }; const back = this.canBack; this.canBack = true; let r; do r = yield () => this.poll(); while (!r.ok && !r.back); const t = spots[this.aim.at]; this.aim = null; this.canBack = back; this.stage.audio.play(r.back ? 'Back' : 'Ok'); return r.back ? BACK : t; }

  *turn() {
    const b = this.b, slots = [0, 1].filter(s => b.standing(0, s)), acts = [null, null]; let k = 0;
    while (k < slots.length) { const s = slots[k], before = k ? acts[slots[0]] : null; b.nextIn = before?.type === 'Swap' ? before.index : -1; this.for = this.stage.fighter(0, s); const r = yield* this.one(s, k > 0, before); if (r === BACK) { k--; acts[slots[k]] = null; continue; } acts[s] = r; if (r.type === 'Flee') break; k++; }
    this.for = null; this.quiet = true; this.stage.lines = []; return acts;
  }
  *one(slot, canBack, before) {
    const b = this.b, v = b.view(0, slot), spare = key => count(this.stage.save, key) - (before?.item === key ? 1 : 0), k0 = b.active(0, slot); for (;;) {
      const skills = k0.moves.map((key, i) => { const m = getMove(key), act = { type: 'Move', index: i, target: b.targets(0, slot, m)[0] ?? 2 }; return { type: 'skill', m, i, slot, off: b.whyNot(0, slot, act), cost: b.cost(0, slot, i), strain: b.strain(0, slot, i), team: b.teamsUp(0, slot, i), hold: v.holds[i] }; });
      const light = lanterns.filter(l => spare(l.key) > 0), bag = wares.filter(w => spare(w.key) > 0), wild = b.wild, can = (a, no) => b.whyNot(0, slot, a) || no || '', bench = b.bench(0) - (before?.type === 'Swap' ? 1 : 0);
      const cmds = [{ type: 'cmd', key: 'rest', name: 'Rest', tip: 'Get back a little extra stamina.', off: '' }];
      if (wild) cmds.push({ type: 'cmd', key: 'lantern', name: 'Lantern', n: light.reduce((n, l) => n + spare(l.key), 0), tip: 'Throw a lantern, and ask it to come along.', off: light.length ? '' : 'You have no lanterns left.' });
      cmds.push({ type: 'cmd', key: 'team', name: 'Team', tip: 'Let somebody else step in.', off: b.teamSize(0) < 2 ? 'Nobody else is with you.' : bench <= 0 ? 'Nobody else is fit to step in.' : can({ type: 'Swap', index: b.teams[0].findIndex((x, i) => x.alive && !b.member(0, i).out) }) }, { type: 'cmd', key: 'bag', name: 'Satchel', tip: 'Use something you carry.', off: bag.length ? '' : 'Nothing in it helps right now.' });
      if (wild) cmds.push({ type: 'cmd', key: 'run', name: 'Run', tip: 'Slip away.', off: can({ type: 'Flee' }) });
      const all = [...skills, ...cmds], was = this.last.get(v.teamIndex) ?? 0, first = v.spent ? skills.length : all[was] && !all[was].off ? was : Math.max(0, all.findIndex(x => !x.off)); const it = yield* this.list('skills', all, { title: v.spent ? `${v.name} pushed too hard, and has to rest.` : '', back: canBack, index: first }); if (it === BACK) return BACK;
      if (it.type === 'skill') { this.last.set(v.teamIndex, it.i); const spots = b.targets(0, slot, it.m), act = { type: 'Move', index: it.i, target: spots[0] ?? 2 }; if (picks(it.m) && spots.length > 1) { const t = yield* this.target(spots, { skill: it }, this.best(slot, it.i, spots)); if (t === BACK) continue; act.target = t; } return act; }
      if (it.key === 'rest') return { type: 'Rest' }; if (it.key === 'run') return { type: 'Flee' };
      if (it.key === 'team') { const i = yield* this.mate(slot, true, before?.type === 'Swap' ? before.index : -1); if (i !== BACK) return { type: 'Swap', index: i }; continue; }
      if (it.key === 'lantern') { const l = yield* this.lantern(light, spare); if (l !== BACK) return l; continue; }
      if (it.key === 'bag') { const a = yield* this.bag(slot, bag, spare); if (a !== BACK) return a; }
    }
  }
  /** The spot where it does most. */
  best(slot, move, spots) { let k = 0, n = -1; spots.forEach((s, i) => { if (s < 2) return; const f = this.b.forecast(0, slot, move, s), hp = this.b.view(1, s - 2).hp, w = f >= hp ? 1e6 - hp : f / hp; if (w > n) { n = w; k = i; } }); return k; }
  *lantern(light, spare) {
    const b = this.b, foes = [2, 3].filter(t => b.standing(1, t - 2)); for (;;) {
      const it = yield* this.list('cards', light.map(l => ({ type: 'lantern', l, n: spare(l.key), tip: l.description, off: b.whyNot(0, b.standing(0, 0) ? 0 : 1, { type: 'Lantern', item: l.key, target: foes[0] }), chance: foes.map(t => b.chance(l.key, t)) })), { back: true }); if (it === BACK) return BACK; let t = foes[0]; if (foes.length > 1) { t = yield* this.target(foes, { lantern: it }, it.chance[1] > it.chance[0] ? 1 : 0); if (t === BACK) continue; } return { type: 'Lantern', item: it.l.key, target: t };
    }
  }
  *bag(slot, bag, spare) {
    const b = this.b, own = [slot, 1 - slot].filter(t => b.standing(0, t)); for (;;) {
      const it = yield* this.list('cards', bag.map(w => { const fine = own.filter(t => !b.whyNot(0, slot, { type: 'Item', item: w.key, target: t })); return { type: 'ware', w, n: spare(w.key), tip: w.description, fine, off: fine.length ? '' : b.whyNot(0, slot, { type: 'Item', item: w.key, target: slot }) }; }), { back: true }); if (it === BACK) return BACK;
      if (it.w.key === 'starbell') { const i = yield* this.mate(slot, true, -1, true); if (i === BACK) continue; return { type: 'Item', item: 'starbell', index: i, target: slot }; } let t = it.fine[0]; if (it.fine.length > 1) { t = yield* this.target(it.fine, { ware: it }, 0); if (t === BACK) continue; } return { type: 'Item', item: it.w.key, target: t };
    }
  }
  /** One of the team, by its place. waking: only the worn out. */
  *mate(slot, back, taken = -1, waking = false) {
    const b = this.b, list = Array.from({ length: b.teamSize(0) }, (_, i) => { const m = b.member(0, i), off = waking ? m.alive ? "It's wide awake." : '' : i === taken ? 'It is already stepping in.' : b.whyNot(0, slot, { type: 'Swap', index: i }); return { type: 'mate', i, m, off, tip: `${displayName(m.kith)}: ${getSpecies(m.kith.species).description}` }; });
    const it = yield* this.list('cards', list, { back, index: Math.max(0, list.findIndex(x => !x.off)), title: waking ? 'Who should wake up?' : back ? '' : 'Who steps in next?' }); return it === BACK ? BACK : it.i;
  }
  /** After somebody wore out: who takes the empty spots. */
  *stepIn() { const b = this.b, need = [0, 1].filter(s => b.needsSwap(0, s)), acts = [null, null]; let k = 0; while (k < need.length) { const i = yield* this.mate(need[k], k > 0, k ? acts[need[0]].index : -1); if (i === BACK) { k--; continue; } acts[need[k++]] = { type: 'Swap', index: i }; } this.quiet = true; this.stage.lines = []; return acts; }
  /** Five skills and room for four. Gives the place of the one to forget, or -1 to leave things as they are. */
  *forget(kith, key) {
    const now = kith.moves.map((m, i) => ({ type: 'skill', m: getMove(m), i, forget: true, ask: `Forget ${getMove(m).name}? Press again.`, off: '', cost: getMove(m).stamina, strain: 0 })), fresh = getMove(key); const it = yield* this.list('five', [...now, { type: 'skill', m: fresh, i: -1, forget: true, fresh: true, ask: `Leave ${fresh.name} unlearned? Press again.`, off: '', cost: fresh.stamina, strain: 0 }], { title: `${displayName(kith)} could learn ${fresh.name}. Which one should it forget?`, back: false, index: 4 }); this.quiet = true; return it.i;
  }

  // --- Where everything sits ---
  layout() {
    const { w: W, h: H } = this.stage.engine.size, wide = W >= 400, touch = this.stage.input?.device === 'touch', h = this.height(W, H), up = Math.round((1 - this.seen) ** 2 * 26); this.top = this.stage.ground && this.low(H - h) ? -1 : H - h; const y0 = (this.top < 0 ? 2 : this.top) + (this.top < 0 ? -up : up); this.y0 = y0; this.backRect = { x: W - 47, y: y0 - (touch ? 12 : 1), w: 45, h: touch ? 25 : 14 }; const top = y0 + 16, B = 45; this.pages = 0;
    if (this.view === 'skills') {
      const sk = this.items.filter(x => x.type === 'skill'), cm = this.items.filter(x => x.type === 'cmd');
      if (wide) { const roomy = W > 560 || touch && W > 470, cw = roomy ? 156 : W < 450 ? 92 : 100, sw = Math.floor((W - 8 - cw - 12) / 4); sk.forEach((x, i) => { x.rect = { x: 4 + i * (sw + 3), y: top, w: sw, h: B }; }); const cols = roomy ? 3 : 2, bw = Math.floor((cw - (cols - 1) * 2) / cols), rows = Math.ceil(cm.length / cols), bh = Math.floor((B - (rows - 1) * 2) / rows); cm.forEach((x, i) => { x.rect = { x: W - 4 - cw + (i % cols) * (bw + 2), y: top + Math.floor(i / cols) * (bh + 2), w: bw, h: bh }; }); }
      else { const sw = Math.floor((W - 11) / 2); sk.forEach((x, i) => { x.rect = { x: 4 + (i % 2) * (sw + 3), y: top + (i >> 1) * (B - 1), w: sw, h: B - 3 }; }); const bw = Math.floor((W - 8 - (cm.length - 1) * 2) / cm.length); cm.forEach((x, i) => { x.rect = { x: 4 + i * (bw + 2), y: top + 2 * (B - 1), w: bw, h: 26 }; }); }
    } else if (this.view === 'five') { const cols = wide ? 5 : 2, sw = Math.floor((W - 8 - (cols - 1) * 3) / cols); this.items.forEach((x, i) => { x.rect = { x: 4 + (i % cols) * (sw + 3), y: top + Math.floor(i / cols) * (B - 8 + (wide ? 8 : 0)), w: sw, h: wide ? B : B - 9 }; }); }
    else { const cw = 78, cols = Math.max(1, Math.floor((W - 20) / (cw + 2))), rows = wide ? 1 : 2, per = cols * rows, page = Math.floor(this.index / per); this.pages = Math.ceil(this.items.length / per); this.page = page; const shown = Math.min(per, this.items.length - page * per), x0 = Math.round((W - Math.min(cols, shown) * (cw + 2)) / 2); this.items.forEach((x, i) => { const k = i - page * per; x.rect = k < 0 || k >= per ? null : { x: x0 + (k % cols) * (cw + 2), y: top + Math.floor(k / cols) * (B + 2), w: cw, h: B }; }); }
  }
  /** Whether somebody stands so low that the menu has to move to the top. */
  low(y) { let n = 0; for (const f of this.stage.out) n = Math.max(n, f.spot().y); return n + 8 > y + 14; }

  // --- What is marked in the world ---
  marks() {
    if (this.quiet) return null; const b = this.b, it = this.items[this.index], out = [], slot = this.for?.slot ?? 0, wink = this.stage.now; void wink;
    if (this.aim) { this.aim.spots.forEach((s, k) => { const f = this.at(s); if (!f) return; const on = k === this.aim.at, sk = this.aim.info.skill, l = this.aim.info.lantern; out.push(sk ? { f, on, ...this.effect(slot, sk, s) } : l ? { f, on, word: likely(l.chance[k])[0], tone: '#ffe88c' } : { f, on, word: '', tone: '#a2c95a' }); }); return out; }
    if (it?.type === 'skill' && this.view === 'skills' && !it.off) { const spots = b.targets(0, slot, it.m), all = !picks(it.m); for (const s of spots) { const f = this.at(s), q = this.effect(slot, it, s); if (f) out.push({ f, on: false, all, ...q, word: q.arrow === 0 ? '' : q.word }); } }
    else if (it?.type === 'lantern') [2, 3].filter(t => b.standing(1, t - 2)).forEach((t, k) => { const f = this.at(t); if (f) out.push({ f, on: false, word: likely(it.chance[k])[0], tone: '#ffe88c' }); }); return out;
  }
  effect(slot, sk, s) { const b = this.b; if (sk.m.power <= 0 && !sk.team) return { word: s < 2 ? '' : 'Hinders', tone: s < 2 ? '#a2c95a' : '#c5a5e3' }; const [word, , tone, arrow] = verdict(b.suits(0, slot, sk.i, s)); return { word, tone, arrow, hurt: b.forecast(0, slot, sk.i, s) }; }
  /** On the ground, under everything else: whose turn it is, and who is aimed at. */
  drawRings(p, marks) { const t = this.stage.now, ring = (f, tones, beat) => { const q = f.spot(), b = f.body; p.halo(q.x, q.y, Math.max(13, Math.min(30, (b.l + b.r) * .5 + 3)) + (beat ? Math.round(Math.sin(t * 6)) : 0), tones, t * .5, b); }; if (this.for && !this.quiet && this.stage.fighter(0, this.for.slot) === this.for) ring(this.for, ['', '', '#ffbd4a', '#fff7d6'], false); for (const m of marks ?? []) if (m.on || m.all) ring(m.f, m.f.side ? ['', '', '#d9482f', '#ffbd4a'] : ['', '', '#6ea84e', '#d6e27e'], m.on); }
  drawMarks(p, marks) {
    for (const m of marks) {
      const q = m.f.spot(), r = m.f.seat, t = this.stage.now, high = r && r.y < q.y - 10, x0 = high ? r.x + r.w / 2 : q.x, top = high ? r.y - 3 : q.y - m.f.body.top - 4; let y = top;
      // The arrow, and the words on it. With no room above, the words go beside it.
      if (m.on) { const j = Math.round(Math.abs(Math.sin(t * 5)) * 2), Y = Math.max(8, top) - j; for (let k = 0; k < 7; k++) p.box(x0 - 7 + k, Y - 6 + k, 15 - k * 2, 1, C.ink); for (let k = 0; k < 5; k++) p.box(x0 - 5 + k, Y - 5 + k, 11 - k * 2, 1, k < 1 ? C.light : C.gold); y = Y - 7; }
      if (m.word) { const w = widthOf(m.word) + 8; let Y = y - 12, x = x0 - w / 2; if (Y < 2) { Y = m.on ? 2 : Math.max(2, Y); if (m.on || high) x = x0 + (r ? r.w / 2 : 10) + 3; if (x + w > p.w - 2) x = x0 - (r ? r.w / 2 : 10) - w - 3; if (high && !m.on) Y = r.y + 4; } x = Math.round(Math.max(2, Math.min(p.w - w - 2, x))); if (!p.cloth('dark', x, Y, w, 12)) p.box(x, Y, w, 12, C.ink); p.text(m.word, x + 4, Y + 3, this.aim && !m.on ? '#928b8c' : m.tone); }
    }
  }

  // --- Painting ---
  draw(p) {
    if (this.quiet || !this.items.length) return; const W = p.w, y = this.y0, it = this.items[this.index], s = this.stage, sk = this.aim?.info.skill; if (this.top >= 0) p.box(0, y + 14, W, p.h - y, 'rgba(29,22,38,.72)'); else p.box(0, 0, W, y + this.height(W) - 2, 'rgba(29,22,38,.72)'); p.box(0, y - 1, W, 1, C.ink); p.box(0, y, W, 13, C.plum); p.box(0, y + 12, W, 1, C.bark); p.box(0, y + 13, W, 1, C.tan); p.box(0, y + 14, W, 1, C.ink);
    let tip = '', tone = C.light; if (this.aim) tip = this.aim.info.lantern ? 'Which one is it for?' : this.aim.info.ware ? 'Who needs it?' : `${sk?.m.name}: who should it go to?`; else if (it) { if (it.off) { tip = it.off; tone = '#ee8f58'; } else if (this.sure === this.index && it.ask) { tip = it.ask; tone = '#ffe88c'; } else if (this.title && (this.view === 'five' || !it.tip || it.type === 'mate' && this.title)) tip = this.title; else if (it.type === 'skill') tip = this.about(it); else tip = it.tip ?? ''; }
    let x = 6; if (this.for && !this.aim && this.view === 'skills') x += p.text(this.for.view.name, x, y + 3, C.gold) + 7; const room = W - x - (this.canBack ? 52 : 6); let show = tip; if (widthOf(show) > room) { const l = wrap(show, room - 6); show = l[0] + (l.length > 1 ? '...' : ''); } p.text(show, x, y + 3, tone);
    if (this.canBack) { const r = this.backRect; p.box(r.x, y, r.w, 12, C.dusk); p.text('Back', r.x + r.w / 2, y + 3, C.light, { align: .5 }); }
    [...this.items.keys()].sort((a, b) => (a === this.index) - (b === this.index)).forEach(k => { const q = this.items[k]; if (!q.rect) return; const lit = k === this.index, chosen = this.aim ? lit : false, shake = lit && this.nudge > 0 ? Math.round(Math.sin(this.nudge * 60) * 2) : 0, r = q.rect, lift = lit ? 2 : 0; if (q.type === 'cmd') this.cmd(p, q, r, lit && !this.aim, shake); else { p.tag(r.x + shake, r.y - lift, r.w, r.h, { lit: lit && !(this.aim && !chosen), off: !!q.off || (this.aim && !lit), tone: q.type === 'skill' ? TONES[q.m.element] : null, hang: 4 + (lift ? 0 : 0) }); this['paint_' + q.type](p, q, r.x + shake, r.y - lift, r.w, r.h, lit); } });
    if (this.pages > 1) for (let k = 0; k < this.pages; k++) p.box(W / 2 - this.pages * 3 + k * 6, y + 62, 4, 1, k === this.page ? C.gold : C.dusk); void s;
  }
  about(q) { const m = q.m; if (q.strain > 0) return `Too tired for this: it would cost ${q.strain} Vigor, and a turn to rest.`; const more = [AIM[m.aim], m.pace === 'First' ? 'Always first' : m.pace === 'Last' ? 'Always last' : m.pace === 'VeryHigh' ? 'Very quick' : m.pace === 'High' ? 'Quick' : m.pace === 'Low' ? 'Slow' : '', m.hold ? `Then waits ${m.hold} turn${m.hold > 1 ? 's' : ''}` : '', m.teamUp ? q.team ? 'Your partner joins in!' : `Better beside a ${m.teamUp.with} kith` : ''].filter(Boolean).join('. '); return more ? `${m.description} ${more}.`.replace(/!\./, '!') : m.description; }
  paint_skill(p, q, x, y, w, h, lit) {
    const m = q.m, off = !!q.off, ink = off ? '#4b4657' : C.ink, soft = off ? '#6c6673' : C.bark, big = widthOf(m.name, 'big') <= w - 13; const names = big ? [m.name] : wrap(m.name, w - 12, 'small', 2); if (big) p.text(m.name, x + 8, y + 5, ink, { size: 'big' }); else names.forEach((s, i) => p.text(s, x + 8, y + (names.length > 1 ? 4 : 6) + i * 8, ink));
    const y2 = y + h - 25; p.bead(x + 8, y2 - 1, m.element, off); const n = strength(m); if (n) for (let i = 0; i < 5; i++) { const X = x + 21 + i * 6; p.box(X, y2 + 1, 4, 6, i < n ? ink : off ? '#928b8c' : C.tan); if (i < n) p.box(X + 1, y2 + 2, 2, 4, off ? '#6c6673' : C.amber); } else p.text(m.aim === 'Foe' || m.aim === 'BothFoes' ? 'Hinders' : 'Helps', x + 21, y2 + 1, soft);
    // What it costs, at the right: a drop, and red when it is more than there is.
    const cost = String(q.cost), cx = x + w - 6; p.text(cost, cx, y2 + 1, q.strain > 0 ? C.red : off ? '#4b4657' : '#29528a', { align: 1 }); const dx = cx - widthOf(cost) - 7; p.box(dx + 1, y2, 2, 1, q.strain ? C.red : '#3580b0'); p.box(dx, y2 + 2, 4, 4, q.strain ? C.red : '#3580b0'); p.box(dx + 1, y2 + 1, 2, 6, q.strain ? C.red : '#3580b0'); if (!off) p.dot(dx + 1, y2 + 3, '#8fdcdc');
    const y3 = y + h - 13; if (q.hold > 0) { p.text(q.hold === 1 ? 'Ready next turn' : `Ready in ${q.hold} turns`, x + 8, y3, '#4b4657'); return; } if (q.fresh) { p.text('New', x + 8, y3, C.red); return; } if (q.forget) { p.text(m.kind === 'Support' ? 'Support' : m.kind, x + 8, y3, soft); return; }
    if (m.power <= 0) { p.text(AIM[m.aim] || 'One foe', x + 8, y3, soft); return; } const b = this.b, slot = q.slot, spots = b.targets(0, slot, m).filter(t => t > 1); if (!spots.length) return; const at = this.aim && lit ? this.aim.spots[this.aim.at] : spots.reduce((a, t) => b.suits(0, slot, q.i, t) > b.suits(0, slot, q.i, a) ? t : a, spots[0]); if (at < 2) return; const [word, col, , arrow] = verdict(b.suits(0, slot, q.i, at)), c = off ? '#4b4657' : col; let X = x + 8; for (let k = 0; k < Math.min(2, Math.abs(arrow)); k++) { const Y = y3 + (arrow > 0 ? 1 : 5) + k * (arrow > 0 ? 3 : -3); p.box(X + 2, Y, 1, 1, c); p.box(X + 1, Y + (arrow > 0 ? 1 : -1), 3, 1, c); p.box(X, Y + (arrow > 0 ? 2 : -2), 5, 1, c); } if (arrow) X += 8; p.text(word, X, y3, c); if (q.team) p.sign(x + w - 12, y3 + 1, m.teamUp.with, C.red);
  }
  cmd(p, q, r, lit, shake) { const x = r.x + shake; if (!p.cloth(q.off ? 'off' : lit ? 'pressed' : 'button', x, r.y, r.w, r.h)) { p.box(x, r.y, r.w, r.h, C.ink); p.box(x + 1, r.y + 1, r.w - 2, r.h - 2, q.off ? C.dusk : C.bark); } if (lit) p.rim(x, r.y, r.w, r.h); const c = q.off ? '#928b8c' : lit ? '#ffe88c' : C.paper, y = r.y + Math.round((r.h - 6) / 2); if (q.n !== undefined && r.w > 60) { p.text(q.name, x + 6, y, c); p.text(q.n, x + r.w - 6, y, c, { align: 1 }); } else p.text(q.name, x + r.w / 2, y, c, { align: .5 }); }
  paint_lantern(p, q, x, y, w, h) { const [word, n] = likely(Math.max(...q.chance)), off = !!q.off; p.lantern(x + 14, y + 25, q.l.colour, { glow: 1, key: q.l.key }); wrap(q.l.name.replace(' Lantern', ''), w - 30).forEach((s, i) => p.text(s, x + 25, y + 6 + i * 8, C.ink)); p.text('x' + q.n, x + w - 6, y + 16, C.bark, { align: 1 }); if (!off) p.text(word, x + 6, y + h - 19, C.ink); for (let i = 0; i < 5; i++) { p.box(x + 6 + i * 8, y + h - 9, 6, 3, C.ink); p.box(x + 7 + i * 8, y + h - 8, 4, 1, i < n ? C.amber : C.tan); } }
  paint_ware(p, q, x, y, w, h) { const c = { salve: ['#6ea84e', '#a2c95a'], tonic: ['#3580b0', '#8fdcdc'], starbell: ['#c98f36', '#ffe88c'] }[q.w.key] ?? ['#928b8c', '#dcd3b8']; if (p.icon('icon24/' + q.w.key, x + 2, y + 3)) { /* drawn */ } else if (q.w.key === 'starbell') { p.disc(x + 13, y + 14, 6, C.ink); p.disc(x + 13, y + 14, 5, c[0]); p.box(x + 7, y + 17, 13, 3, C.ink); p.box(x + 8, y + 17, 11, 1, c[1]); p.box(x + 12, y + 20, 3, 2, C.ink); p.box(x + 11, y + 10, 2, 5, c[1]); } else { p.box(x + 11, y + 6, 5, 4, C.ink); p.box(x + 12, y + 6, 3, 3, C.tan); p.box(x + 8, y + 9, 11, 13, C.ink); p.box(x + 9, y + 10, 9, 11, c[0]); p.box(x + 10, y + 11, 2, 7, c[1]); } wrap(q.w.name, w - 28).forEach((s, i) => p.text(s, x + 25, y + 6 + i * 8, C.ink)); p.text('x' + q.n, x + w - 6, y + h - 12, C.bark, { align: 1 }); }
  paint_mate(p, q, x, y, w, h) { const { kith: k, hp, maxHp, stamina, maxStamina, out, alive } = q.m, off = !!q.off; this.icon(p, k.species, x + 3, y + 4, !alive); let n = displayName(k); while (n.length > 3 && widthOf(n) > w - 34) n = n.slice(0, -1); p.text(n, x + 28, y + 6, C.ink); p.text(!alive ? 'Worn out' : out ? 'Out here' : 'Lv ' + k.level, x + 28, y + 16, !alive || out ? '#9c3a3c' : off ? '#4b4657' : C.bark); const s = hp / maxHp; p.bar(x + 6, y + 30, w - 12, 3, s, s > .5 ? ['', '#6ea84e', '#a2c95a'] : s > .2 ? ['', '#ffbd4a', '#ffe88c'] : ['', '#d9482f', '#ee8f58'], { back: '#6e4739' }); p.bar(x + 6, y + 36, w - 12, 1, stamina / maxStamina, ['', '#3580b0', '#8fdcdc'], { back: '#6e4739' }); void h; }
  icon(p, no, x, y, dim = false) { if (!p.icon('icon/kith-' + no, x, y, dim)) p.bead(x + 7, y + 7, getSpecies(no).primary, dim); }
  /** Faster: a small button for whoever has no keys. */
  drawHurry(p, x, y) { const on = this.stage.fast; this.hurry = { x: x - 10, y: y - 10, w: 34, h: 26 }; p.box(x, y, 17, 9, C.ink); p.box(x + 1, y + 1, 15, 8, on ? C.gold : C.dusk); for (const k of [0, 5]) for (let j = 0; j < 5; j++) p.box(x + 4 + k, y + 2 + j, j < 3 ? j + 1 : 5 - j, 1, on ? C.ink : '#b9b09f'); }
  onHurry(q) { return inside(this.hurry, q); }
}
void rules;
