// Anyone you can see: where they are, which way they look, and their sprite. Drawn between two steps, so movement is smooth at any speed of screen.
export const WAY = { n: [0, -1], ne: [.7071, -.7071], e: [1, 0], se: [.7071, .7071], s: [0, 1], sw: [-.7071, .7071], w: [-1, 0], nw: [-.7071, -.7071] }, FACES = ["e", "se", "s", "sw", "w", "nw", "n", "ne"];
export const facing = (dx, dz) => FACES[(Math.round(Math.atan2(dz, dx) / (Math.PI / 4)) + 8) % 8];
export class Actor {
  constructor(game, o) {
    this.game = game; this.x = this.ox = o.x; this.z = this.oz = o.z; this.y = o.y ?? game.ground?.y(o.x, o.z) ?? 0; this.r = o.r ?? .3; this.lift = this.olift = 0; this.face = o.face ?? "s"; this.anim = o.anim ?? "idle"; this.sheet = o.sheet; this.id = o.id; this.solid = o.solid ?? true; this.alpha = o.alpha ?? 1; this.toAlpha = 1;
    this.sprite = game.engine.addSprite({ sheet: o.sheet, x: o.x, z: o.z, face: this.face, anim: this.anim, scale: o.scale, glow: o.glow, main: o.main }); this.sprite.alpha = this.alpha;
  }
  before() { this.ox = this.x; this.oz = this.z; this.olift = this.lift; }
  look(x, z) { if (Math.hypot(x - this.x, z - this.z) > .05) this.face = facing(x - this.x, z - this.z); return this; }
  jump(x, z) { this.x = this.ox = x; this.z = this.oz = z; this.y = this.game.ground.y(x, z); this.lift = this.olift = 0; }
  /** Walks towards a place at a speed. True once there. others: whom to go round, or null to walk through everything. */
  toward(x, z, speed, dt, others, near = .06) {
    const dx = x - this.x, dz = z - this.z, d = Math.hypot(dx, dz); if (d <= near) { this.anim = "idle"; return true; } const s = Math.min(d, speed * dt); this.face = facing(dx, dz); this.anim = "walk";
    if (others === null) { this.x += dx / d * s; this.z += dz / d * s; this.y = this.game.ground.y(this.x, this.z); this.went = s; } else this.went = this.game.ground.move(this, dx / d * s, dz / d * s, others); return false;
  }
  show(a) { const s = this.sprite; s.x = this.ox + (this.x - this.ox) * a; s.z = this.oz + (this.z - this.oz) * a; const l = this.olift + (this.lift - this.olift) * a; s.y = l > .001 ? this.game.engine.heightAt(s.x, s.z) + l : undefined; s.face = this.face; s.anim = this.anim; s.alpha = this.alpha; }
  fade(dt) { if (this.alpha !== this.toAlpha) this.alpha = this.toAlpha > this.alpha ? Math.min(this.toAlpha, this.alpha + dt * 2.5) : Math.max(this.toAlpha, this.alpha - dt * 2.5); }
  remove() { this.sprite.remove(); this.gone = true; }
}
