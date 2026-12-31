// Wild kith: those who walk about in the open, each after its own nature, and those who wait in the thickets.
import { Actor } from "./actor.js"; import { Footsteps, meet, roamer } from "../rules/spawn.js"; import { getSpecies } from "../rules/data.js"; import { newSeed } from "../rules/rng.js";
const FAR = 26, SHY = { Shy: [4.6, 2.6], Calm: [2.2, .9], Curious: [2.4, .9], Bold: [0, 0] }, FACES = ["s", "se", "sw", "e", "w", "n", "ne", "nw"]; // how near you may come, running and walking
class Roamer extends Actor {
  constructor(game, kith, zone, at) { super(game, { sheet: `kith/${kith.species}`, x: at.x, z: at.z, r: .3, alpha: 0, solid: false, face: FACES[Math.floor(game.random() * 5)] }); const s = getSpecies(kith.species); this.kith = kith; this.sp = s; this.zone = zone; this.home = at; this.t = game.random() * 2; this.goal = null; this.alarm = 0; this.state = s.rhythm === 1 && !game.night || s.rhythm === -1 && game.night ? "sleep" : "idle"; }
  update(dt) {
    this.fade(dt); if (this.scripted) return; const g = this.game, p = g.player, d = Math.hypot(p.x - this.x, p.z - this.z), quick = g.speed > 4.6, [run, walk] = SHY[this.sp.manner] ?? SHY.Calm, near = g.speed < .2 ? 0 : quick ? run : walk; this.t -= dt; this.alarm = Math.max(0, this.alarm - dt);
    if (this.state === "sleep") { this.anim = "sleep"; if (quick && d < 1.8) { this.state = "idle"; this.t = .6; this.alarm = .8; } return; }
    if (this.state !== "flee" && d < near) { this.state = "flee"; this.t = 1.1 + g.random() * .5; this.alarm = .7; this.goal = this.away(p); }
    switch (this.state) {
      case "flee": if (!this.goal || this.go(this.goal, 4.4, dt) || this.t <= 0) { this.state = "idle"; this.t = 1 + g.random(); if (d < 9) this.look(p.x, p.z); } break;
      case "walk": if (!this.goal || this.go(this.goal, 1.3, dt) || this.t <= 0) { this.state = "idle"; this.t = 1 + g.random() * 3; } break;
      case "come": if (d > 6.5 || this.t <= 0) { this.state = "idle"; this.t = 2; } else if (d > 1.5) this.go(p, 1.6, dt); else { this.anim = "idle"; this.look(p.x, p.z); } break;
      default: this.anim = "idle"; if (d < 4 && this.sp.manner !== "Calm") this.look(p.x, p.z); if (this.t > 0) break; if (this.sp.manner === "Curious" && d < 5.5 && g.random() < .6 || this.sp.manner === "Bold" && d < 5 && g.random() < .7) { this.state = "come"; this.t = 5; } else if (g.random() < .7) { this.state = "walk"; this.t = 4; this.goal = this.stroll(); } else { this.t = 1 + g.random() * 2; this.face = FACES[Math.floor(g.random() * 8)]; }
    }
  }
  go(to, speed, dt) { const there = this.toward(to.x, to.z, speed, dt, undefined, .15); if (there) return true; this.bump = this.went < speed * dt * .3 ? (this.bump ?? 0) + dt : 0; if (this.bump > .4) { this.bump = 0; return true; } return false; }
  stroll() { const g = this.game; for (let i = 0; i < 6; i++) { const a = g.random() * 6.283, r = 1 + g.random() * 2.5, x = this.x + Math.cos(a) * r, z = this.z + Math.sin(a) * r; if (g.ground.free(x, z) && Math.hypot(x - this.home.x, z - this.home.z) < 5 && Math.abs(g.ground.y(x, z) - this.y) < .6) return { x, z }; } return null; }
  away(p) { const g = this.game, base = Math.atan2(this.z - p.z, this.x - p.x); for (const a of [0, .5, -.5, 1, -1, 1.5, -1.5]) for (const r of [4.5, 2.5]) { const x = this.x + Math.cos(base + a) * r, z = this.z + Math.sin(base + a) * r; if (g.ground.free(x, z) && g.ground.reach(x, z)) return { x, z }; } return null; }
}
export class Wild {
  constructor(game) { this.game = game; this.all = []; this.cells = new Map(); this.steps = new Footsteps(() => game.random()); this.again = 0; this.peace = 0; this.rustle = 0; this.first = 0; }
  load() {
    this.clear(); const g = this.game, m = g.map; this.cells = new Map(); for (const t of m.thickets ?? []) for (const [x, z] of t.cells) this.cells.set(z * m.w + x, t); this.spots = new Map(); const kept = (x, z) => (m.exits ?? []).some(e => x >= e.x - 3 && x <= e.x + e.w + 3 && z >= e.z - 4 && z <= e.z + 4);
    for (const zone of m.zones ?? []) { if (!zone.roam) continue; const l = []; for (let z = zone.z; z < zone.z + zone.h; z++) for (let x = zone.x; x < zone.x + zone.w; x++) if (x >= 0 && z >= 0 && x < m.w && z < m.h && g.ground.free(x, z) && g.ground.reach(x, z) && m.legend[m.ground[z][x]] !== "path" && !kept(x, z)) l.push({ x: x + .5, z: z + .5 }); this.spots.set(zone.id, l); }
    for (let i = 0; i < 30; i++) this.fill(true);
  }
  clear() { for (const a of this.all) a.remove(); this.all = []; }
  thicketAt(x, z) { return this.cells.get(Math.floor(z) * this.game.map.w + Math.floor(x)); }
  zoneAt(x, z) { return (this.game.map.zones ?? []).find(o => x >= o.x && z >= o.z && x < o.x + o.w && z < o.z + o.h); }
  /** Puts somebody somewhere you can't see, if a zone near you has room. */
  fill(first) {
    const g = this.game, p = g.player, zones = (g.map.zones ?? []).filter(z => this.spots.get(z.id)?.length && p.x > z.x - 14 && p.x < z.x + z.w + 14 && p.z > z.z - 14 && p.z < z.z + z.h + 14); if (!zones.length) return; const zone = zones[Math.floor(g.random() * zones.length)], here = this.all.filter(a => a.zone === zone); if (here.length >= zone.roam) return;
    let l = this.spots.get(zone.id), at = l[Math.floor(g.random() * l.length)], d = Math.hypot(at.x - p.x, at.z - p.z), out = null;
    // Where you can see all of it, they step out of the growth.
    if (!first && d < FAR && g.sees(at.x, at.z)) { l = l.filter(c => (out = this.thicketAt(c.x, c.z)) && Math.hypot(c.x - p.x, c.z - p.z) > 4.5); if (!l.length) return; at = l[Math.floor(g.random() * l.length)]; d = 9; out = this.thicketAt(at.x, at.z); g.engine.stir(out.id, at.x, at.z, .7); }
    if (d > FAR || d < (first ? 5 : 8) || this.all.some(a => Math.hypot(a.x - at.x, a.z - at.z) < 1.5)) return;
    const draw = () => roamer(g.map, zone.id, { time: g.time, seed: newSeed() }), k = draw(); if (!k) return; const n = { Pair: 2, Family: 2, Flock: 3 }[getSpecies(k.species).company] ?? 1, many = Math.min(zone.roam - here.length, 1 + Math.floor(g.random() * n));
    for (let i = 0; i < many; i++) { let kith = k, at2 = at; if (i) { for (let t = 0; t < 10; t++) { kith = draw(); if (kith.species === k.species) break; } if (kith.species !== k.species) break; at2 = g.ground.nearest(at.x + (i === 1 ? 1.2 : -1.2), at.z + .6, (x, z) => g.ground.reach(x, z) && !this.all.some(a => Math.hypot(a.x - x, a.z - z) < .7)); } const r = new Roamer(g, kith, zone, at2); if (first) r.alpha = 1; this.all.push(r); }
  }
  before() { for (const a of this.all) a.before(); }
  show(k) { for (const a of this.all) a.show(k); }
  update(dt) { const g = this.game, p = g.player; this.peace = Math.max(0, this.peace - dt); if ((this.again -= dt) <= 0) { this.again = 1.2; this.fill(false); } for (const a of this.all) { a.update(dt); if (!a.scripted && Math.hypot(a.x - p.x, a.z - p.z) > FAR + 4) a.remove(); } this.all = this.all.filter(a => !a.gone); }
  /** Who touched you, if anybody. */
  touched() { const p = this.game.player; return this.peace > 0 ? null : this.all.find(a => a.alpha > .9 && a.toAlpha > 0 && !a.scripted && Math.hypot(a.x - p.x, a.z - p.z) < .62 && Math.abs(a.y - p.y) < .6) ?? null; }
  /** For every bit you walk: who comes out of the thicket, or null. */
  walked(units) {
    const g = this.game, p = g.player, t = this.thicketAt(p.x, p.z); if (t && units > 0 && (this.rustle += units) > .45) { this.rustle = 0; g.engine.stir(t.id, p.x, p.z, .4 + this.steps.tension * .5); } if (!g.able()) return null;
    // The very first one doesn't keep you waiting.
    const early = t && !g.has("met:thicket") && (this.first += units) > 7; if (!this.steps.step(units, !!t) && !early || !t) return null; const m = meet(g.map, t.zone, { time: g.time, seed: newSeed() }); if (!m) return null; g.set("met:thicket"); this.steps.rest(); return { ...m, thicket: t };
  }
  calm() { this.steps.rest(); this.peace = 2.2; }
}
