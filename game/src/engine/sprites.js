// People and kith: drawn frames on upright cards, one pixel of the frame to one pixel of the picture, hidden by the world pixel by pixel.
import * as THREE from 'three';
import { PX, material, VERT, FRAG, SHADOW_FRAG, LIT, KIND, crisp } from './common.js';
const ORDER = { s: [0, 0], se: [1, 0], e: [2, 0], ne: [3, 0], n: [4, 0], nw: [3, 1], w: [2, 1], sw: [1, 1] }, NOTHING = { row: 0, frames: 1, fps: 1, loop: true };
/** A small stand-in, so a missing sheet is seen and never breaks the picture. */
function standIn() { const c = document.createElement('canvas'); c.width = 24; c.height = 40; const g = c.getContext('2d'); g.fillStyle = '#47344d'; g.fillRect(6, 2, 12, 13); g.fillRect(4, 14, 16, 24); g.fillStyle = '#dda277'; g.fillRect(7, 3, 10, 11); g.fillStyle = '#7391b8'; g.fillRect(5, 15, 14, 14); g.fillStyle = '#343a63'; g.fillRect(6, 29, 12, 8); return { canvas: c, w: 24, h: 40, foot: [12, 38], anims: { idle: NOTHING }, faces: 1 }; }
export function makeSprites(shared, world, shade, base = '') {
  const sheets = new Map(), all = []; let atlas = {}, serial = 0;
  // Three rows of corners: the head and feet stand up, whatever is drawn below the feet lies on the ground in front.
  const card = () => { const g = new THREE.InstancedBufferGeometry(); g.setAttribute('position', new THREE.Float32BufferAttribute([0, 1, 0, 1, 1, 0, 0, 0, 0, 1, 0, 0, 0, -1, 0, 1, -1, 0], 3)); g.setIndex([0, 2, 1, 1, 2, 3, 2, 4, 3, 3, 4, 5]); return g; };
  const vert = (dark, ghost) => VERT + LIT + `in vec3 position; in vec4 place, frame, look, tone; uniform vec4 cut; uniform vec2 sheet; out vec2 uv; out float lit; out vec4 V, C;
void main(){ float w=cut.x, up=cut.y, below=cut.z-cut.y, fx=frame.z>.5?w-cut.w:cut.w; float scale=max(look.w,.01); float x=(position.x*w-fx)*scale/24.; float y=position.y>0.?up*scale/24.:0.; float low=position.y<0.?below*scale/24.:0.;
  vec3 P=place.xyz; ${dark ? 'vec2 a=normalize(vec2(-sun.z,sun.x)); if(a.x<0.) a=-a; P+=vec3(a.x*x,y,a.y*x); if(low>0.) P.y-=.01;' : `P.x=floor(P.x*24.+.5)/24.; float s=floor((P.z-P.y)*24.+.5)/24.; P.z=s+P.y; P+=vec3(x,y+(low>0.?.0:0.),low); P+=vec3(0.,1.,1.)*(${ghost ? '.09' : '.07'}+place.w*.0009);`}
  float u=position.x; if(frame.z>.5) u=1.-u; uv=vec2(frame.x+u*w, frame.y+(position.y>0.?0.:position.y<0.?cut.z:cut.y)); ${dark ? 'lit=1.;' : 'vec3 q=place.xyz+vec3(sun.x,0.,sun.z)*.45; lit=position.y>0.?litAt(q+vec3(0.,up*scale/24.*.85,0.)):litAt(q+vec3(0.,.12,0.));'} V=look; C=tone; gl_Position=projectionMatrix*viewMatrix*vec4(P,1.); }`;
  const grab = `uniform sampler2D picture; uniform vec4 cut; in vec2 uv; in float lit; in vec4 V, C; vec4 dot_(){ ivec2 q=ivec2(floor(uv)); vec4 c=texelFetch(picture,q,0); if(c.a<.5) discard; float m=mod(gl_FragCoord.x,2.)*2.+mod(gl_FragCoord.y,2.); float th=m==0.?.125:m==3.?.375:m==1.?.625:.875; if(V.x<th) discard; return c; }`;
  function sheetOf(name) {
    let s = sheets.get(name); if (s) return s; s = { name, list: [], room: 0, tex: null, d: null, uniforms: { picture: { value: null }, cut: { value: new THREE.Vector4() }, sheet: { value: new THREE.Vector2(1, 1) } } }; sheets.set(name, s);
    const def = atlas[name]; if (def) { s.d = def; if (def.canvas) fill(s, def.canvas); else { const im = new Image(); im.onload = () => fill(s, im); im.onerror = () => { s.d = standIn(); fill(s, s.d.canvas); }; im.src = base + def.image; } } else { s.d = standIn(); fill(s, s.d.canvas); }
    s.uniforms.cut.value.set(s.d.w, s.d.foot[1], s.d.h, s.d.foot[0]); s.geo = card(); grow(s, 4);
    const m = material(shared, { uniforms: s.uniforms, vert: vert(false), frag: FRAG + grab + `void main(){ vec4 c=dot_(); c.rgb=mix(c.rgb*C.rgb,vec3(1.,.97,.88),V.y); flatly(c.rgb,max(V.z,V.y),lit>.5?1.:0.,${KIND.sprite}.); }`, side: THREE.DoubleSide });
    const k = material(shared, { uniforms: s.uniforms, vert: vert(true), frag: SHADOW_FRAG + grab.replace('if(V.x<th) discard;', 'if(V.x<.5) discard;') + `void main(){ dot_(); o=vec4(1); }`, side: THREE.DoubleSide });
    s.mesh = new THREE.Mesh(s.geo, m); s.dark = new THREE.Mesh(s.geo, k); s.mesh.renderOrder = 2; for (const x of [s.mesh, s.dark]) { x.frustumCulled = false; x.matrixAutoUpdate = false; x.visible = false; } world.add(s.mesh); shade.add(s.dark); return s;
  }
  function fill(s, im) { const old = s.tex; s.tex = im.getContext ? new THREE.CanvasTexture(im) : new THREE.Texture(im); s.tex.flipY = false; s.tex.premultiplyAlpha = false; crisp(s.tex); s.uniforms.picture.value = s.tex; s.ready = true; old?.dispose(); }
  function grow(s, n) { s.room = n; s.geo.dispose(); const g = card(); for (const k of ['place', 'frame', 'look', 'tone']) { const a = new THREE.InstancedBufferAttribute(new Float32Array(n * 4), 4); a.setUsage(THREE.DynamicDrawUsage); g.setAttribute(k, a); s[k] = a; } s.geo = g; if (s.mesh) { s.mesh.geometry = g; s.dark.geometry = g; if (s.ghost) s.ghost.geometry = ghostGeo(s); } }
  function ghostGeo(s) { const g = card(); for (const k of ['place', 'frame', 'look', 'tone']) g.setAttribute(k, new THREE.InstancedBufferAttribute(new Float32Array(4), 4).setUsage(THREE.DynamicDrawUsage)); g.instanceCount = 1; return g; }
  class Sprite {
    constructor(o) { this.x = o.x; this.z = o.z; this.y = o.y; this.face = o.face || 's'; this.anim = o.anim || 'idle'; this.scale = o.scale || 1; this.glow = o.glow || 0; this.alpha = o.alpha ?? 1; this.tint = o.tint || null; this.flash = 0; this.speed = 1; this.t = Math.random() * 3; this.id = ++serial % 64; this.main = !!o.main; this.hidden = false; this.sheet = sheetOf(o.sheet); this.sheet.list.push(this); this.once = null; all.push(this); }
    play(anim, then) { this.once = { anim, then }; this.t = 0; return this; }
    get length() { const a = this.sheet.d.anims[this.once?.anim || this.anim]; return a ? a.frames / (a.fps || 6) : 0; }
    setSheet(name) { const l = this.sheet.list; l.splice(l.indexOf(this), 1); this.sheet = sheetOf(name); this.sheet.list.push(this); }
    remove() { const l = this.sheet.list, i = l.indexOf(this); if (i >= 0) l.splice(i, 1); const j = all.indexOf(this); if (j >= 0) all.splice(j, 1); this.gone = true; }
  }
  const hero = { it: null };
  function write(s, a, i, p, y) {
    const d = s.d, name = p.once?.anim || p.anim, an = d.anims[name] || d.anims.idle || d.anims.walk || NOTHING; let f = Math.floor(p.t * (an.fps || 6)); if (an.loop === false || p.once) f = Math.min(f, an.frames - 1); else f %= an.frames; const o = ORDER[p.face] || ORDER.s, row = Math.min(o[0], (d.faces || 1) - 1), j = i * 4;
    a.place.array[j] = p.x; a.place.array[j + 1] = y; a.place.array[j + 2] = p.z; a.place.array[j + 3] = p.id; a.frame.array[j] = f * d.w; a.frame.array[j + 1] = (an.row + row) * d.h; a.frame.array[j + 2] = o[1]; a.look.array[j] = p.alpha; a.look.array[j + 1] = p.flash; a.look.array[j + 2] = p.glow; a.look.array[j + 3] = p.scale; const t = p.tint; a.tone.array[j] = t ? t[0] : 1; a.tone.array[j + 1] = t ? t[1] : 1; a.tone.array[j + 2] = t ? t[2] : 1;
  }
  return {
    all, hero, Sprite, setAtlas(a, where) { atlas = { ...atlas, ...a }; if (where !== undefined) base = where; },
    setSheet(name, canvas, def) { if (def) atlas[name] = { ...def, canvas }; const s = sheets.get(name); if (s) { if (def) { s.d = def; s.uniforms.cut.value.set(def.w, def.foot[1], def.h, def.foot[0]); } fill(s, canvas); } else if (atlas[name]) atlas[name] = { ...atlas[name], canvas }; },
    update(dt, heightAt, fx, fz, x0, x1, z0, z1) {
      let near = .35; hero.it = null; for (let i = 0; i < all.length; i++) { const p = all[i]; if (p.main) { hero.it = p; near = -1; } else { const d = Math.abs(p.x - fx) + Math.abs(p.z - fz); if (d < near) { near = d; hero.it = p; } } p.t += dt * p.speed; if (p.once) { const a = p.sheet.d.anims[p.once.anim]; if (!a || p.t >= a.frames / (a.fps || 6)) { const then = p.once.then; if (!(a && then === 'hold')) { p.once = null; p.t = 0; if (typeof then === 'function') then(p); else if (typeof then === 'string') p.anim = then; } } } }
      for (const s of sheets.values()) {
        let n = 0; if (s.ready) { if (s.list.length > s.room) grow(s, Math.max(s.list.length, s.room * 2)); for (let i = 0; i < s.list.length; i++) { const p = s.list[i]; if (p.hidden || p.alpha <= .02 || p.x < x0 || p.x > x1 || p.z < z0 || p.z > z1) continue; write(s, s, n++, p, p.y ?? heightAt(p.x, p.z)); } }
        s.geo.instanceCount = n; s.mesh.visible = s.dark.visible = n > 0; if (n) { s.place.needsUpdate = s.frame.needsUpdate = s.look.needsUpdate = s.tone.needsUpdate = true; }
        const g = hero.it && hero.it.sheet === s && n > 0 && !hero.it.hidden; if (g && !s.ghost) { const m = material(shared, { uniforms: s.uniforms, vert: vert(false, true), frag: FRAG + grab + `void main(){ vec4 c=dot_(); if(uv.y>cut.y-2.) discard; float k=dot(c.rgb,vec3(.3,.5,.2)); flatly(mix(vec3(.16,.13,.27),vec3(.34,.33,.58),step(.42,k)),0.,0.,${KIND.ghost}.); }`, depthFunc: THREE.GreaterDepth, depthWrite: false, side: THREE.DoubleSide }); s.ghost = new THREE.Mesh(ghostGeo(s), m); s.ghost.frustumCulled = false; s.ghost.matrixAutoUpdate = false; s.ghost.renderOrder = 3; world.add(s.ghost); }
        if (s.ghost) { s.ghost.visible = !!g; if (g) { const a = s.ghost.geometry.attributes; write(s, a, 0, hero.it, hero.it.y ?? heightAt(hero.it.x, hero.it.z)); a.place.needsUpdate = a.frame.needsUpdate = a.look.needsUpdate = a.tone.needsUpdate = true; } }
      }
    },
    dispose() { for (const s of sheets.values()) { s.geo.dispose(); s.tex?.dispose(); s.mesh.material.dispose(); s.dark.material.dispose(); s.ghost?.material.dispose(); } },
  };
}
