// People and kith: drawn frames on upright cards, in a finer picture of their own laid over the world's. The world's small picture says, pixel by pixel, what hides them.
// A plain sheet has 24 pixels to a unit, each as big as a pixel of the world. A sheet with `dense: 2` in the atlas has 48, half as big; w, h and foot count its own pixels.
import * as THREE from 'three';
import { PX, material, VERT, FRAG, SHADOW_FRAG, LIT, KIND, crisp } from './common.js';
const ORDER = { s: [0, 0], se: [1, 0], e: [2, 0], ne: [3, 0], n: [4, 0], nw: [3, 1], w: [2, 1], sw: [1, 1] }, NOTHING = { row: 0, frames: 1, fps: 1, loop: true };
/** A small stand-in, so a missing sheet is seen and never breaks the picture. */
function standIn() { const c = document.createElement('canvas'); c.width = 24; c.height = 40; const g = c.getContext('2d'); g.fillStyle = '#47344d'; g.fillRect(6, 2, 12, 13); g.fillRect(4, 14, 16, 24); g.fillStyle = '#dda277'; g.fillRect(7, 3, 10, 11); g.fillStyle = '#7391b8'; g.fillRect(5, 15, 14, 14); g.fillStyle = '#343a63'; g.fillRect(6, 29, 12, 8); return { canvas: c, w: 24, h: 40, foot: [12, 38], anims: { idle: NOTHING }, faces: 1 }; }
export function makeSprites(shared, world, shade, base = '', room = 8192) {
  const sheets = new Map(), all = []; let atlas = {}, serial = 0;
  // Three rows of corners: the head and feet stand up, whatever is drawn below the feet lies on the ground in front.
  const card = () => { const g = new THREE.InstancedBufferGeometry(); g.setAttribute('position', new THREE.Float32BufferAttribute([0, 1, 0, 1, 1, 0, 0, 0, 0, 1, 0, 0, 0, -1, 0, 1, -1, 0], 3)); g.setIndex([0, 2, 1, 1, 2, 3, 2, 4, 3, 3, 4, 5]); return g; };
  const vert = (dark, ghost) => VERT + LIT + `in vec3 position; in vec4 place, frame, look, tone; uniform vec4 cut; uniform float dots; out vec2 uv; out float lit; out vec4 V, C; flat out vec2 F;
void main(){ float w=cut.x, up=cut.y, below=cut.z-cut.y, fx=frame.z>.5?w-cut.w:cut.w; float scale=max(look.w,.01); float x=(position.x*w-fx)*scale/dots; float y=position.y>0.?up*scale/dots:0.; float low=position.y<0.?below*scale/dots:0.; F=frame.xy;
  vec3 P=place.xyz; ${dark ? 'vec2 a=normalize(vec2(-sun.z,sun.x)); if(a.x<0.) a=-a; P+=vec3(a.x*x,y,a.y*x); if(low>0.) P.y-=.01;' : `P.x=floor(P.x*24.+.5)/24.; float s=floor((P.z-P.y)*24.+.5)/24.; P.z=s+P.y; P+=vec3(x,y+(low>0.?.0:0.),low); P+=vec3(0.,1.,1.)*(${ghost ? '.09' : '.07'}+place.w*.0009);`}
  float u=position.x; if(frame.z>.5) u=1.-u; uv=vec2(frame.x+u*w, frame.y+(position.y>0.?0.:position.y<0.?cut.z:cut.y)); ${dark ? 'lit=1.;' : 'vec3 q=place.xyz+vec3(sun.x,0.,sun.z)*.45; lit=position.y>0.?litAt(q+vec3(0.,up*scale/dots*.85,0.)):litAt(q+vec3(0.,.12,0.));'} V=look; C=tone; gl_Position=projectionMatrix*viewMatrix*vec4(P,1.); }`;
  // One pixel of the sheet. Where the picture is too small for a dense sheet (the low setting), the truest of four is taken, never a blur of them.
  const grab = `
#define MANY true
uniform sampler2D picture; uniform vec4 cut; uniform float dots, fine; in vec2 uv; in float lit; in vec4 V, C; flat in vec2 F;
vec4 texel(vec2 p){ return texelFetch(picture,ivec2(clamp(floor(p),F,F+vec2(cut.x,cut.z)-1.)),0); }
vec4 dot_(){ vec4 c; if(MANY&&dots>24.*fine*1.5){ vec4 t[4]; vec4 m=vec4(0.); for(int i=0;i<4;i++){ t[i]=texel(uv-.5+vec2(i&1,i>>1)); if(t[i].a>=.5) m+=vec4(t[i].rgb,1.); } if(m.a<1.5) discard; m.rgb/=m.a; float best=9.; for(int i=0;i<4;i++) if(t[i].a>=.5){ vec3 d=t[i].rgb-m.rgb; float far=dot(d,d)+dot(t[i].rgb,vec3(.0003)); if(far<best){ best=far; c=t[i]; } } }
  else { c=texelFetch(picture,ivec2(floor(uv)),0); if(c.a<.5) discard; }
  vec2 g=dots>24.?gl_FragCoord.xy:floor(gl_FragCoord.xy/fine); float m=mod(floor(g.x),2.)*2.+mod(floor(g.y),2.); float th=m==0.?.125:m==3.?.375:m==1.?.625:.875; if(V.x<th) discard; return c; }`;
  // What the world has here, asked at the middle of the world's own pixel, so that a figure is cut off along whole pixels of what hides it.
  const behind = `uniform sampler2D worldDepth, worldShape; float mine(){ vec2 to=(floor(gl_FragCoord.xy/fine)+.5)*fine-gl_FragCoord.xy; return gl_FragCoord.z+dFdx(gl_FragCoord.z)*to.x+dFdy(gl_FragCoord.z)*to.y; } bool covered(float z){ return texelFetch(worldDepth,ivec2(gl_FragCoord.xy/fine),0).r<z; }`;
  function sheetOf(name) {
    let s = sheets.get(name); if (s) return s; s = { name, list: [], room: 0, tex: null, d: null, uniforms: { picture: { value: null }, cut: { value: new THREE.Vector4() }, dots: { value: PX } } }; sheets.set(name, s);
    const def = atlas[name]; if (def) { s.d = def; if (def.canvas) fill(s, def.canvas); else { const im = new Image(); im.onload = () => fill(s, im); im.onerror = () => { s.d = standIn(); fill(s, s.d.canvas); }; im.src = base + def.image; } } else { s.d = standIn(); fill(s, s.d.canvas); }
    measure(s); s.geo = card(); grow(s, 4);
    const m = material(shared, { uniforms: s.uniforms, vert: vert(false), frag: FRAG + grab + behind + `void main(){ if(covered(mine())) discard; vec4 c=dot_(); c.rgb=mix(c.rgb*C.rgb,vec3(1.,.97,.88),V.y); flatly(c.rgb,max(V.z,V.y),lit>.5?1.:0.,${KIND.sprite}.); oShape.g=dots>24.&&fine>1.?1.:0.; }`, side: THREE.DoubleSide });
    const k = material(shared, { uniforms: s.uniforms, vert: vert(true), frag: SHADOW_FRAG + grab.replace('if(V.x<th) discard;', 'if(V.x<.5) discard;').replace('MANY true', 'MANY false') + `void main(){ dot_(); o=vec4(1); }`, side: THREE.DoubleSide });
    s.mesh = new THREE.Mesh(s.geo, m); s.dark = new THREE.Mesh(s.geo, k); s.mesh.renderOrder = 2; for (const x of [s.mesh, s.dark]) { x.frustumCulled = false; x.matrixAutoUpdate = false; x.visible = false; } world.add(s.mesh); shade.add(s.dark); return s;
  }
  const measure = s => { const d = s.d; s.uniforms.cut.value.set(d.w, d.foot[1], d.h, d.foot[0]); s.uniforms.dots.value = PX * (d.dense || 1); };
  function fill(s, im) { s.away = false; if (Math.max(im.width, im.height) > room) console.warn(`sheet ${s.name} is ${im.width} x ${im.height}; this machine draws ${room} at most`); const old = s.tex; s.tex = im.getContext ? new THREE.CanvasTexture(im) : new THREE.Texture(im); s.tex.flipY = false; s.tex.premultiplyAlpha = false; crisp(s.tex); s.uniforms.picture.value = s.tex; s.ready = true; s.tall = undefined; old?.dispose(); }
  function tallOf(s) {
    if (s.tall !== undefined || !s.ready) return s.tall ?? 0; const d = s.d, y0 = (d.anims.idle?.row ?? 0) * d.h, c = document.createElement('canvas'); c.width = d.w; c.height = d.h; s.tall = d.foot[1] / PX / (d.dense || 1);
    try { const g = c.getContext('2d', { willReadFrequently: true }); g.drawImage(s.tex.image, 0, y0, d.w, d.h, 0, 0, d.w, d.h); const p = g.getImageData(0, 0, d.w, d.h).data; for (let i = 3; i < p.length; i += 4) if (p[i] > 127) { s.tall = Math.max(0, d.foot[1] - Math.floor(i / 4 / d.w)) / PX / (d.dense || 1); break; } } catch { /* the frame's own height will do */ } return s.tall;
  }
  function grow(s, n) { s.room = n; s.geo.dispose(); const g = card(); for (const k of ['place', 'frame', 'look', 'tone']) { const a = new THREE.InstancedBufferAttribute(new Float32Array(n * 4), 4); a.setUsage(THREE.DynamicDrawUsage); g.setAttribute(k, a); s[k] = a; } s.geo = g; if (s.mesh) { s.mesh.geometry = g; s.dark.geometry = g; if (s.ghost) s.ghost.geometry = s.ghost2.geometry = ghostGeo(s); } }
  function ghostGeo(s) { const g = card(); for (const k of ['place', 'frame', 'look', 'tone']) g.setAttribute(k, new THREE.InstancedBufferAttribute(new Float32Array(4), 4).setUsage(THREE.DynamicDrawUsage)); g.instanceCount = 1; return g; }
  // Dense sheets are big. Those nobody has worn for longest leave the graphics memory once all of them together are too much; the browser keeps the file, and they come back when they are needed.
  const PLENTY = 48e6; let turn = 0;
  function tidy() {
    turn++; let sum = 0; for (const s of sheets.values()) { if (s.list.length) s.seen = turn; if (s.ready && !s.away) sum += s.tex.image.width * s.tex.image.height; } if (sum <= PLENTY) return;
    let old = null; for (const s of sheets.values()) if (s.ready && !s.away && !s.list.length && s.seen !== undefined && (!old || s.seen < old.seen)) old = s; if (old) { old.tex.dispose(); old.away = true; }
  }
  /** The silhouette of the one who is followed: once where the world hides them (plants and sparks don't count), once where somebody else does. */
  function makeGhost(s) {
    const make = (world_, depthFunc) => { const m = material(shared, { uniforms: s.uniforms, vert: vert(false, true), frag: FRAG + grab + behind + `void main(){ ${world_ ? `if(!covered(mine())) discard; float k0=floor(texelFetch(worldShape,ivec2(gl_FragCoord.xy/fine),0).a*8.+.5); if(k0!=1.&&k0!=3.) discard;` : ''} vec4 c=dot_(); if(uv.y>cut.y-dots/12.) discard; float k=dot(c.rgb,vec3(.3,.5,.2)); flatly(mix(vec3(.16,.13,.27),vec3(.34,.33,.58),step(.42,k)),0.,0.,${KIND.ghost}.); oShape.g=dots>24.&&fine>1.?1.:0.; }`, depthFunc, depthWrite: false, side: THREE.DoubleSide }), o = new THREE.Mesh(geo, m); o.frustumCulled = false; o.matrixAutoUpdate = false; o.renderOrder = 3; world.add(o); return o; }, geo = ghostGeo(s);
    s.ghost = make(true, THREE.AlwaysDepth); s.ghost2 = make(false, THREE.GreaterDepth);
  }
  class Sprite {
    constructor(o) { this.x = o.x; this.z = o.z; this.y = o.y; this.face = o.face || 's'; this.anim = o.anim || 'idle'; this.scale = o.scale || 1; this.glow = o.glow || 0; this.alpha = o.alpha ?? 1; this.tint = o.tint || null; this.flash = 0; this.speed = 1; this.t = Math.random() * 3; this.id = ++serial % 64; this.main = !!o.main; this.hidden = false; this.sheet = sheetOf(o.sheet); this.sheet.list.push(this); this.once = null; all.push(this); }
    play(anim, then) { this.once = { anim, then }; this.t = 0; return this; }
    get length() { const a = this.sheet.d.anims[this.once?.anim || this.anim]; return a ? a.frames / (a.fps || 6) : 0; }
    /** How high its head is over its feet, in units, as drawn in the first frame. 0 until its picture is here. */
    get tall() { return tallOf(this.sheet) * this.scale; }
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
    setSheet(name, canvas, def) { if (def) atlas[name] = { ...def, canvas }; const s = sheets.get(name); if (s) { if (def) { s.d = def; measure(s); } fill(s, canvas); } else if (atlas[name]) atlas[name] = { ...atlas[name], canvas }; },
    update(dt, heightAt, fx, fz, x0, x1, z0, z1) {
      let near = .35, shown = 0; hero.it = null; for (let i = 0; i < all.length; i++) { const p = all[i]; if (p.main) { hero.it = p; near = -1; } else { const d = Math.abs(p.x - fx) + Math.abs(p.z - fz); if (d < near) { near = d; hero.it = p; } } p.t += dt * p.speed; if (p.once) { const a = p.sheet.d.anims[p.once.anim]; if (!a || p.t >= a.frames / (a.fps || 6)) { const then = p.once.then; if (!(a && then === 'hold')) { p.once = null; p.t = 0; if (typeof then === 'function') then(p); else if (typeof then === 'string') p.anim = then; } } } }
      for (const s of sheets.values()) {
        let n = 0; if (s.ready) { if (s.list.length > s.room) grow(s, Math.max(s.list.length, s.room * 2)); for (let i = 0; i < s.list.length; i++) { const p = s.list[i]; if (p.hidden || p.alpha <= .02 || p.x < x0 || p.x > x1 || p.z < z0 || p.z > z1) continue; write(s, s, n++, p, p.y ?? heightAt(p.x, p.z)); } }
        shown += n; if (n) s.away = false; s.geo.instanceCount = n; s.mesh.visible = s.dark.visible = n > 0; if (n) { s.place.needsUpdate = s.frame.needsUpdate = s.look.needsUpdate = s.tone.needsUpdate = true; }
        const g = hero.it && hero.it.sheet === s && n > 0 && !hero.it.hidden; if (g && !s.ghost) makeGhost(s);
        if (s.ghost) { s.ghost.visible = s.ghost2.visible = !!g; if (g) { const a = s.ghost.geometry.attributes; write(s, a, 0, hero.it, hero.it.y ?? heightAt(hero.it.x, hero.it.z)); a.place.needsUpdate = a.frame.needsUpdate = a.look.needsUpdate = a.tone.needsUpdate = true; } }
      } tidy(); return shown;
    },
    dispose() { for (const s of sheets.values()) { s.geo.dispose(); s.tex?.dispose(); s.mesh.material.dispose(); s.dark.material.dispose(); s.ghost?.material.dispose(); s.ghost2?.material.dispose(); } },
  };
}
