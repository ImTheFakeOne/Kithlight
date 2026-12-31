// The Keeper: walking, running, hopping down, footsteps. And the first kith, a few steps behind.
import { Actor, facing } from "./actor.js"; import { over } from "./routine.js";
export const WALK = 4, RUN = 6.5;
export class Player extends Actor {
  constructor(game, at) { super(game, { ...at, sheet: at.sheet ?? "folk/keeper", id: "player", r: .28, main: true }); this.dist = 0; this.pushing = 0; this.trail = [{ x: this.x, z: this.z }]; }
  walk(dt, input, others) {
    const ix = input.x, iz = input.z; if (!ix && !iz) { this.anim = "idle"; this.pushing = 0; return 0; }
    const run = input.holding("run") !== !!this.game.settings.alwaysRun || input.push > 1, speed = run ? RUN : WALK; this.face = facing(ix, iz);
    // Straight across: both ways step to the next pixel at the same moment, or the ground would shiver in little stairs.
    if (Math.abs(Math.abs(ix) - Math.abs(iz)) < .01) { const f = v => v - Math.floor(v), want = ix * iz > 0 ? f(this.x * 24) : 1 - f(this.x * 24); let d = want - f(this.z * 24); d -= Math.round(d); this.z += d / 24 * Math.min(1, dt * 12); }
    const went = this.game.ground.move(this, ix * speed * dt, iz * speed * dt, others); this.anim = went > speed * dt * .25 ? run ? "run" : "walk" : "idle"; this.stepOn(went, run);
    if (went < speed * dt * .4) { this.pushing += dt; if (this.pushing > .16) { const to = this.game.ground.landing(this, ix, iz); if (to) { this.pushing = 0; this.game.run(this.hop(to)); } } } else this.pushing = 0;
    return went;
  }
  stepOn(went, run) {
    this.dist += went; const t = this.trail, l = t[t.length - 1]; if (Math.hypot(this.x - l.x, this.z - l.z) > .1) { t.push({ x: this.x, z: this.z }); if (t.length > 60) t.shift(); }
    const s = run ? 1.15 : .85; if (this.dist > s) { this.dist -= s; const k = this.game.ground.kind(this.x, this.z), deep = this.game.wild?.thicketAt(this.x, this.z); this.game.audio.step(deep ? "thicket" : k); if (run && (k === "dirt" || k === "path" || k === "sand")) this.game.engine.burst("dust", this.x, this.y + .05, this.z, { count: 3 }); }
  }
  *hop(to) {
    this.game.audio.play("Step"); const x = this.x, z = this.z, y0 = this.y, d = Math.hypot(to.x - x, to.z - z); this.anim = "run";
    yield* over(.2 + d * .1, t => { this.x = x + (to.x - x) * t; this.z = z + (to.z - z) * t; this.lift = Math.max(0, y0 + (to.y - y0) * t * t + Math.sin(t * Math.PI) * .5 - this.game.engine.heightAt(this.x, this.z)); });
    this.lift = 0; this.y = to.y; this.anim = "idle"; this.game.audio.play("Soft"); this.game.engine.burst("dust", this.x, this.y + .05, this.z, { count: 6 }); this.trail.push({ x: this.x, z: this.z });
  }
}
export class Follower extends Actor {
  constructor(game, kith, at) { super(game, { ...at, sheet: `kith/${kith.species}`, id: "follower", r: .25, solid: false, alpha: 0 }); this.kith = kith; this.still = 0; this.next = 2; }
  update(dt) {
    const p = this.game.player, t = p.trail, gap = 1.25, d = Math.hypot(p.x - this.x, p.z - this.z); this.fade(dt); if (d > 9) { this.jump(p.x, p.z); this.alpha = 0; return; }
    let back = 0, goal = null, lx = p.x, lz = p.z; for (let i = t.length - 1; i >= 0; i--) { back += Math.hypot(t[i].x - lx, t[i].z - lz); lx = t[i].x; lz = t[i].z; if (back >= gap) { goal = t[i]; break; } }
    const far = goal && d > gap * .92 ? Math.hypot(goal.x - this.x, goal.z - this.z) : 0;
    if (far > .12) { const y = this.y; this.toward(goal.x, goal.z, Math.max(2, Math.min(9, far * 7)), dt, null, .08); if (Math.abs(this.y - y) > .5) this.lift = Math.max(0, y - this.y); this.still = 0; } else this.rest(dt);
    if (this.lift > 0) this.lift = Math.max(0, this.lift - dt * 5);
  }
  rest(dt) { const g = this.game; this.anim = "idle"; this.still += dt; if (this.still < this.next) return; this.still = 0; this.next = 1.5 + g.random() * 3.5; if (g.random() < .45) this.look(g.player.x, g.player.z); else this.face = ["s", "se", "sw", "e", "w", "ne", "n"][Math.floor(g.random() * 7)]; }
}
