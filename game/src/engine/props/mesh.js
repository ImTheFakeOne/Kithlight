// Collects flat faces into one geometry. Laid out for the game's view: one unit of x, z or height is 24 pixels on screen, so a painting lands pixel for pixel.
import { Pix } from './pix.js';
import { region, SIZE } from './atlas.js';
export const U = 24;
export const snap = v => Math.round(v * U) / U;
const HULL = () => new Pix(4, 4, 0x47344d);
export class Mesh {
  constructor() { this.p = []; this.n = []; this.t = []; this.s = []; this.a = []; this.i = []; this.solid = []; this.lights = []; this.smoke = []; this.foot = [1, 1]; }
  // corners: bottom left, bottom right, top right, top left, as seen by the player. r: painting.
  // o.sway: [bottom, top] pixels the wind may move them; o.always: glows by day too; o.normal: light it as if it faced that way
  quad(a, b, c, d, r, o = {}) {
    const k = this.p.length / 3, sway = o.sway || [0, 0], al = o.always ? 1 : 0; this.p.push(...a, ...b, ...c, ...d); let N = o.normal;
    if (!N) { const u = [b[0] - a[0], b[1] - a[1], b[2] - a[2]], v = [d[0] - a[0], d[1] - a[1], d[2] - a[2]]; N = [u[1] * v[2] - u[2] * v[1], u[2] * v[0] - u[0] * v[2], u[0] * v[1] - u[1] * v[0]]; } const l = Math.hypot(...N) || 1; N = N.map(q => q / l);
    for (let q = 0; q < 4; q++) this.n.push(...N); const x0 = r.x / SIZE, x1 = (r.x + r.w) / SIZE, y0 = 1 - (r.y + r.h) / SIZE, y1 = 1 - r.y / SIZE;
    this.t.push(x0, y0, x1, y0, x1, y1, x0, y1); this.s.push(sway[0], sway[0], sway[1], sway[1]); this.a.push(al, al, al, al); this.i.push(k, k + 1, k + 2, k, k + 2, k + 3); return this;
  }
  // a face whose painting moves: `paint` gives all its pictures side by side, frames of them, fps a second. props.js turns the pages
  film(key, paint, frames, fps, a, b, c, d, o) { const r = region(key, paint), w = r.w / frames; (this.films ??= []).push({ at: this.p.length / 3, frames, fps, step: w / SIZE }); return this.quad(a, b, c, d, { ...r, w }, o); }
  // an upright picture facing the player, its bottom middle at x,y,z
  card(x, y, z, key, paint, o = {}) { const r = region(key, paint), w = r.w / U, h = r.h / U, x0 = snap(x - w / 2); y = snap(y); z = snap(z); return this.quad([x0, y, z], [x0 + w, y, z], [x0 + w, y + h, z], [x0, y + h, z], r, o); }
  // a picture lying flat, its middle at x,y,z
  flat(x, y, z, key, paint, o) { const r = region(key, paint), w = r.w / U, h = r.h / U, x0 = snap(x - w / 2), z0 = snap(z - h / 2); return this.quad([x0, y, z0 + h], [x0 + w, y, z0 + h], [x0 + w, y, z0], [x0, y, z0], r, o); }
  // a box from two paintings, front and top; its middle at x,z, standing on y
  block(x, y, z, front, top, o = {}) { const w = front.w / U, h = front.h / U, d = top ? top.h / U : o.d || .5, x0 = snap(x - w / 2), z1 = snap(z + d / 2), z0 = z1 - d, x1 = x0 + w, y1 = y + h;
    this.quad([x0, y, z1], [x1, y, z1], [x1, y1, z1], [x0, y1, z1], front, o); if (top) this.quad([x0, y1, z1], [x1, y1, z1], [x1, y1, z0], [x0, y1, z0], top, o); return o.open ? this : this.hull(x0, y, z0, w, h, d); }
  // sides and back the player never sees: they only stop the light
  hull(x0, y0, z0, w, h, d) { const s = region('hull', HULL), x1 = x0 + w, y1 = y0 + h, z1 = z0 + d, q = 1 / 48;
    this.quad([x0 + q, y0, z0], [x0 + q, y0, z1 - q], [x0 + q, y1 - q, z1 - q], [x0 + q, y1 - q, z0], s); this.quad([x1 - q, y0, z1 - q], [x1 - q, y0, z0], [x1 - q, y1 - q, z0], [x1 - q, y1 - q, z1 - q], s); return this.quad([x1 - q, y0, z0], [x0 + q, y0, z0], [x0 + q, y1 - q, z0], [x1 - q, y1 - q, z0], s); }
  geometry(THREE) { const g = new THREE.BufferGeometry(), f = (n, a, k) => g.setAttribute(n, new THREE.Float32BufferAttribute(a, k)); f('position', this.p, 3); f('normal', this.n, 3); f('uv', this.t, 2); f('sway', this.s, 1); f('always', this.a, 1); g.setIndex(this.i); g.computeBoundingSphere(); g.computeBoundingBox(); return g; }
}
