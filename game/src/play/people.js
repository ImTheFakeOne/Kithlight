// The people of a map: who is there at this hour of this part of the story, their walks, and turning to you.
import { Actor } from "./actor.js"; import { together } from "./routine.js"; import { getSpecies } from "../rules/data.js";
const inHours = (h, now) => !h || (h[0] < h[1] ? now >= h[0] && now < h[1] : now >= h[0] || now < h[1]);
export const present = (d, game) => (!d.when || game.has(d.when)) && (!d.until || !game.has(d.until)) && inHours(d.hours, game.hour);
class Person extends Actor {
  constructor(game, def, o = {}) { super(game, { sheet: def.sheet, id: def.id, x: def.x, z: def.z, face: def.face, anim: def.anim, r: def.id === "cat" ? .22 : .3, ...o }); this.def = def; this.leg = 0; this.wait = 1 + game.random() * 2; this.home = def.face ?? "s"; this.stuck = 0; this.rest = def.anim ?? "idle"; }
  update(dt) {
    this.fade(dt); const g = this.game, p = g.player, walk = this.def.walk; if (this.scripted) return; if (this.speaking) { this.anim = (this.talked -= dt) > 0 ? "talk" : this.rest; return; }
    const near = Math.hypot(p.x - this.x, p.z - this.z); this.wait -= dt;
    if (walk && near >= 1.15) {
      if (this.wait > 0) { this.anim = this.rest; return; } const [x, z] = walk[(this.leg + 1) % walk.length];
      if (this.toward(x, z, this.def.fast ? 3.4 : 1.5, dt, [p])) { this.leg = (this.leg + 1) % walk.length; this.wait = this.def.fast ? .3 : 1.5 + g.random() * 3; } else if (this.went < .3 * dt) { if ((this.stuck += dt) > 1.2) { this.stuck = 0; this.wait = 1.5; this.leg = (this.leg + 1) % walk.length; } } else this.stuck = 0; return;
    }
    this.anim = this.rest; if (this.def.anim) return; if (near < 1.9 && !this.def.over) { this.look(p.x, p.z); this.wait = Math.max(this.wait, 1); } else if (this.wait <= 0) { this.wait = 3 + g.random() * 4; this.face = g.random() < .6 ? this.home : ["s", "se", "sw", "e", "w"][Math.floor(g.random() * 5)]; }
  }
}
/** A kith that belongs to the story and stays where it is. */
export class Stand extends Actor {
  constructor(game, def) { super(game, { sheet: `kith/${def.species}`, id: def.id, x: def.x, z: def.z, face: def.face, anim: def.anim, r: .32 }); this.def = def; this.stand = true; this.rest = def.anim ?? "idle"; this.wait = 2; this.name = getSpecies(def.species).name; }
  update(dt) { this.fade(dt); if (this.scripted) return; this.anim = this.rest; if (this.rest === "sleep") return; const g = this.game, p = g.player; this.wait -= dt; if (Math.hypot(p.x - this.x, p.z - this.z) < 2.6) this.look(p.x, p.z); else if (this.wait <= 0) { this.wait = 1.5 + g.random() * 3; this.face = ["s", "se", "sw", "e", "w", "n"][Math.floor(g.random() * 6)]; } }
}
export class People {
  constructor(game) { this.game = game; this.all = []; this.guests = []; this.again = 0; }
  load() { this.clear(); this.refresh(true); }
  clear() { for (const a of [...this.all, ...this.guests]) a.remove(); this.all = []; this.guests = []; }
  /** After a flag or the hour has changed. */
  refresh(first = false) {
    const g = this.game, m = g.map, p = g.player, want = new Set([...(m.people ?? []).filter(d => present(d, g)), ...(m.stands ?? []).filter(d => present(d, g) && !g.has(`chose:${d.id}`))]);
    for (const a of this.all) { if (!want.has(a.def) && !a.scripted && !a.speaking) a.leaving = true; if (a.leaving) { a.toAlpha = 0; a.solid = false; if (first || a.alpha <= 0 || !g.sees(a.x, a.z)) a.remove(); } } this.all = this.all.filter(a => !a.gone);
    for (const d of want) if (!this.all.some(a => a.def === d && !a.leaving)) { const a = d.species ? new Stand(g, d) : new Person(g, d); if (!first && g.sees(a.x, a.z)) a.alpha = 0; if (Math.hypot(a.x - p.x, a.z - p.z) < .6 && !d.over) { const n = g.ground.nearest(a.x, a.z, (x, z) => Math.hypot(x - p.x, z - p.z) > .9); a.jump(n.x, n.z); } this.all.push(a); }
  }
  before() { for (const a of this.all) a.before(); for (const a of this.guests) a.before(); }
  update(dt) { if ((this.again -= dt) <= 0) { this.again = .5; this.refresh(); } for (const a of this.all) a.update(dt); for (const a of this.guests) a.update(dt); }
  show(k) { for (const a of this.all) a.show(k); for (const a of this.guests) a.show(k); }
  find(id) { return this.guests.find(a => a.id === id) ?? this.all.find(a => a.id === id && !a.leaving) ?? null; }
  def(id) { for (const m of Object.values(this.game.maps)) for (const d of m.people ?? []) if (d.id === id) return d; return null; }
  /** Somebody speaks who isn't here: they come walking in. */
  *bring(ids) {
    const g = this.game, p = g.player, come = [];
    for (const id of new Set(ids)) {
      if (!id) continue; const a = this.find(id), def = this.def(id); if (!def || a && (g.map.inside || Math.hypot(a.x - p.x, a.z - p.z) < 9)) continue;
      const spot = g.ground.nearest(p.x + (come.length ? -1.3 : 1.3), p.z + .4, (x, z) => Math.hypot(x - p.x, z - p.z) > .95 && !this.all.some(o => Math.hypot(o.x - x, o.z - z) < .8) && !come.some(o => o.x === x && o.z === z)), from = id === "tallow" ? spot : g.ground.nearest(spot.x + 5, spot.z + 2, (x, z) => g.ground.reach(x, z));
      const q = new Person(g, { ...def, walk: null, hours: null, over: false, x: from.x, z: from.z }, { alpha: 0, solid: false }); q.scripted = true; this.guests.push(q); come.push({ ...spot, q });
    }
    if (come.length) yield* together(...come.map(c => this.walkTo(c.q, c.x, c.z, 4.5))); for (const c of come) c.q.look(p.x, p.z);
  }
  *walkTo(a, x, z, speed) { const g = this.game; a.scripted = true; a.toAlpha = 1; for (let t = 0; t < 3; t += g.dt) { a.fade(g.dt * 2); if (a.toward(x, z, speed, g.dt, null) && a.alpha >= 1) break; yield; } a.alpha = 1; a.anim = "idle"; }
  *leave() { const l = this.guests; if (!l.length) return; for (const q of l) { q.scripted = false; q.speaking = false; q.toAlpha = 0; } yield .45; for (const q of l) q.remove(); this.guests = []; }
}
