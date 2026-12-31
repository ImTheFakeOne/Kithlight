// Small things that fly: leaves, sparks, dust, motes of light, drops, chimney smoke, and fireflies at night. A fixed pool, so nothing is made or thrown away while playing.
import * as THREE from 'three';
import { material, VERT, FRAG, KIND, hex } from './common.js';
const ROOM = 560, FLIES = 46;
// colours, how many, speed out, speed up, pull down, drag, life, size, glow, flutter
const KINDS = {
  leaves: { c: ['#46844a', '#6ea84e', '#a2c95a', '#d6e27e'], n: 14, out: 1.6, up: 2.6, pull: 3.4, drag: 1.9, life: 1.1, size: 2, glow: 0, flutter: 1.3 },
  sparks: { c: ['#fff7d6', '#ffe88c', '#ffbd4a', '#f58432'], n: 16, out: 3.2, up: 3.6, pull: 7, drag: 1.2, life: .6, size: 1.6, glow: 1 },
  dust: { c: ['#dcb578', '#f1d9a2', '#bd8b57'], n: 8, out: 1.1, up: .7, pull: .2, drag: 3.2, life: .5, size: 3, glow: 0 },
  motes: { c: ['#ffe88c', '#fff7d6', '#ffbd4a'], n: 18, out: .8, up: 1.2, pull: -.9, drag: 1.1, life: 1.5, size: 1.4, glow: 1, flutter: .8 },
  smoke: { c: ['#b9b09f', '#dcd3b8', '#928b8c'], n: 1, out: .1, up: .8, pull: -.25, drag: .3, life: 2.4, size: 4, glow: 0, flutter: .25 },
  drops: { c: ['#d3f5ea', '#8fdcdc', '#4fb3cc'], n: 12, out: 1.5, up: 3.1, pull: 9, drag: .4, life: .7, size: 1.6, glow: .1 },
  snow: { c: ['#e6f3fb', '#a9c5da'], n: 14, out: 1.6, up: 1.8, pull: 2, drag: 2, life: 1, size: 1.7, glow: .3, flutter: .8 },
  shade: { c: ['#5f4396', '#8f6cc4', '#3a2760'], n: 16, out: 1.2, up: 1, pull: -.8, drag: 1.6, life: 1.1, size: 2.6, glow: .4, flutter: .6 },
  stones: { c: ['#6c6673', '#928b8c', '#966544'], n: 10, out: 2, up: 3.4, pull: 11, drag: .3, life: .8, size: 2.6, glow: 0 },
  hearts: { c: ['#ee8ba8', '#fbc6c4'], n: 6, out: .6, up: 1.4, pull: -.3, drag: 1, life: 1.2, size: 2.4, glow: .6, flutter: .9 },
};
export function makeEffects(shared, world) {
  const N = ROOM + FLIES, p = new Float32Array(ROOM * 12), kind = new Array(ROOM).fill(null), hue = new Map(), fly = new Float32Array(FLIES * 4); let next = 0, live = 0;
  const g = new THREE.InstancedBufferGeometry(), moving = () => new THREE.InstancedBufferAttribute(new Float32Array(N * 4), 4).setUsage(THREE.DynamicDrawUsage), place = moving(), tone = moving(); g.setAttribute('position', new THREE.Float32BufferAttribute([0, 0, 0, 1, 0, 0, 0, 1, 0, 1, 1, 0], 3)); g.setIndex([0, 1, 2, 2, 1, 3]); g.setAttribute('place', place); g.setAttribute('tone', tone);
  const mesh = new THREE.Mesh(g, material(shared, { vert: VERT + `in vec3 position; in vec4 place, tone; out vec4 C; void main(){ vec3 P=place.xyz; float s=floor(place.w+.5); vec2 q=floor(vec2(P.x,P.y-P.z)*24.-s*.5+.5)/24.; P=vec3(q.x,q.y+P.z,P.z)+vec3(position.xy*s/24.,0.)+vec3(0.,1.,1.)*.12; C=tone; gl_Position=projectionMatrix*viewMatrix*vec4(P,1.); }`, frag: FRAG + `in vec4 C; void main(){ flatly(C.rgb,C.a,1.,C.a>.9?${KIND.bright}.:${KIND.sprite}.); }`, side: THREE.DoubleSide })); mesh.frustumCulled = false; mesh.matrixAutoUpdate = false; mesh.renderOrder = 5; mesh.visible = false; world.add(mesh);
  const colour = s => { let v = hue.get(s); if (!v) { v = hex(s).map(x => x / 255); hue.set(s, v); } return v; };
  for (let i = 0; i < FLIES; i++) { fly[i * 4] = Math.random(); fly[i * 4 + 1] = Math.random(); fly[i * 4 + 2] = Math.random() * 6.28; fly[i * 4 + 3] = .6 + Math.random(); }
  return {
    kinds: Object.keys(KINDS),
    burst(name, x, y, z, o = {}) {
      const k = KINDS[name] || KINDS.motes, n = Math.round(o.count ?? k.n * (o.strength ?? 1));
      for (let i = 0; i < n; i++) { const j = next * 12, a = Math.random() * 6.283, v = Math.sqrt(Math.random()) * k.out * (o.spread ?? 1), c = colour(o.colours ? o.colours[i % o.colours.length] : o.colour && i % 2 ? o.colour : k.c[Math.random() * k.c.length | 0]); p[j] = x + Math.cos(a) * .12; p[j + 1] = y + Math.random() * .2; p[j + 2] = z + Math.sin(a) * .12; p[j + 3] = Math.cos(a) * v; p[j + 4] = k.up * (.5 + Math.random() * .7) * (o.up ?? 1); p[j + 5] = Math.sin(a) * v; p[j + 6] = 0; p[j + 7] = k.life * (.6 + Math.random() * .6) * (o.life ?? 1); p[j + 8] = c[0]; p[j + 9] = c[1]; p[j + 10] = c[2]; p[j + 11] = (o.size ?? k.size) * (.7 + Math.random() * .6); kind[next] = k; next = (next + 1) % ROOM; } live = 1;
    },
    update(dt, time, night, cx, cz, ww, hh, heightAt) {
      let n = 0; const P = place.array, C = tone.array;
      if (live) { live = 0; for (let i = 0; i < ROOM; i++) { const j = i * 12, k = kind[i]; if (!k) continue; p[j + 6] += dt; const a = p[j + 6], l = p[j + 7]; if (a >= l) { kind[i] = null; continue; } live = 1; const d = Math.exp(-k.drag * dt); p[j + 3] *= d; p[j + 5] *= d; p[j + 4] = (p[j + 4] - k.pull * dt) * (k.pull < 5 ? d : 1); p[j] += (p[j + 3] + (k.flutter ? Math.sin(a * 9 + i) * k.flutter : 0)) * dt; p[j + 1] += p[j + 4] * dt; p[j + 2] += p[j + 5] * dt; const q = n * 4, t = a / l; P[q] = p[j]; P[q + 1] = p[j + 1]; P[q + 2] = p[j + 2]; P[q + 3] = Math.max(1, p[j + 11] * (t > .6 ? (1 - t) * 2.5 : 1)); C[q] = p[j + 8]; C[q + 1] = p[j + 9]; C[q + 2] = p[j + 10]; C[q + 3] = k.glow; n++; } }
      if (night > .45) for (let i = 0; i < FLIES; i++) { const j = i * 4, on = Math.sin(time * fly[j + 3] * 1.4 + fly[j + 2] * 3); if (on < .1) continue; const X = Math.floor((cx - fly[j] * ww) / ww + 1) * ww + fly[j] * ww - ww * .5, x = X + Math.sin(time * .5 * fly[j + 3] + fly[j + 2]) * .9, Z = Math.floor((cz - fly[j + 1] * hh) / hh + 1) * hh + fly[j + 1] * hh - hh * .5, z = Z + Math.cos(time * .37 * fly[j + 3] + fly[j + 2] * 2) * .8, q = n * 4; P[q] = x; P[q + 1] = heightAt(x, z) + .5 + .35 * Math.sin(time * .8 + fly[j + 2]); P[q + 2] = z; P[q + 3] = on > .75 ? 2 : 1; C[q] = on > .5 ? 1 : .64; C[q + 1] = on > .5 ? .91 : .79; C[q + 2] = on > .5 ? .55 : .35; C[q + 3] = 1; n++; }
      g.instanceCount = n; mesh.visible = n > 0; if (n) { place.needsUpdate = true; tone.needsUpdate = true; }
    }, dispose() { g.dispose(); mesh.material.dispose(); },
  };
}
