// People and kith: drawn frames on upright cards, in a finer picture of their own laid over the world's. The world's small picture says, pixel by pixel, what hides them.
// A plain sheet has 24 pixels to a unit, each as big as a pixel of the world. A sheet with `dense: 2` in the atlas has 48, half as big; w, h and foot count its own pixels.
import * as THREE from 'three';
import { PX, material, VERT, FRAG, SHADOW_FRAG, LIT, KIND, crisp, pixels, hex } from './common.js';
const ORDER = { s: [0, 0], se: [1, 0], e: [2, 0], ne: [3, 0], n: [4, 0], nw: [3, 1], w: [2, 1], sw: [1, 1] }, NOTHING = { row: 0, frames: 1, fps: 1, loop: true };
/** A small stand-in, so a missing sheet is seen and never breaks the picture. */
function standIn() { const c = document.createElement('canvas'); c.width = 24; c.height = 40; const g = c.getContext('2d'); g.fillStyle = '#47344d'; g.fillRect(6, 2, 12, 13); g.fillRect(4, 14, 16, 24); g.fillStyle = '#dda277'; g.fillRect(7, 3, 10, 11); g.fillStyle = '#7391b8'; g.fillRect(5, 15, 14, 14); g.fillStyle = '#343a63'; g.fillRect(6, 29, 12, 8); return { canvas: c, w: 24, h: 40, foot: [12, 38], anims: { idle: NOTHING }, faces: 1 }; }
export function makeSprites(shared, world, shade, base = '', room = 8192) {
  const sheets = new Map(), all = []; let atlas = {}, serial = 0, turn = 0;
  // Three rows of corners: the head and feet stand up, whatever is drawn below the feet lies on the ground in front.
  const card = () => { const g = new THREE.InstancedBufferGeometry(); g.setAttribute('position', new THREE.Float32BufferAttribute([0, 1, 0, 1, 1, 0, 0, 0, 0, 1, 0, 0, 0, -1, 0, 1, -1, 0], 3)); g.setIndex([0, 2, 1, 1, 2, 3, 2, 4, 3, 3, 4, 5]); return g; };
  const vert = (dark, ghost) => VERT + LIT + `in vec3 position; in vec4 place, frame, look, tone; uniform vec4 cut; uniform float dots; out vec2 uv; out float lit; out vec4 V, C; flat out vec2 F;
void main(){ float w=cut.x, up=cut.y, below=cut.z-cut.y, fx=frame.z>.5?w-cut.w:cut.w; float scale=max(look.w,.01); float x=(position.x*w-fx)*scale/dots; float y=position.y>0.?up*scale/dots:0.; float low=position.y<0.?below*scale/dots:0.; F=frame.xy;
  vec3 P=place.xyz; ${dark ? 'vec2 a=normalize(vec2(-sun.z,sun.x)); if(a.x<0.) a=-a; P+=vec3(a.x*x,y,a.y*x); if(low>0.) P.y-=.01;' : `P.x=floor(P.x*24.+.5)/24.; float s=floor((P.z-P.y)*24.+.5)/24.; P.z=s+P.y; P+=vec3(x,y+(low>0.?.0:0.),low); P+=vec3(0.,1.,1.)*(${ghost ? '.09' : '.07'}+place.w*.0009);`}
  float u=position.x; if(frame.z>.5) u=1.-u; uv=vec2(frame.x+u*w, frame.y+(position.y>0.?0.:position.y<0.?cut.z:cut.y)); ${dark ? 'lit=1.;' : 'vec3 q=place.xyz+vec3(sun.x,0.,sun.z)*.45; lit=position.y>0.?litAt(q+vec3(0.,up*scale/dots*.85,0.)):litAt(q+vec3(0.,.12,0.));'} V=look; C=tone; gl_Position=projectionMatrix*viewMatrix*vec4(P,1.); }`;
  // One pixel of the sheet. Where the picture is too small for a dense sheet (the low setting), the truest of four is taken, never a blur of them.
  const grab = `
#define MANY true
uniform sampler2D picture, colours; uniform float listed; uniform vec4 cut; uniform float dots, fine; in vec2 uv; in float lit; in vec4 V, C; flat in vec2 F;
vec4 at(ivec2 p){ vec4 c=texelFetch(picture,p,0); return listed>.5?texelFetch(colours,ivec2(int(c.r*255.+.5),0),0):c; }
vec4 texel(vec2 p){ return at(ivec2(clamp(floor(p),F,F+vec2(cut.x,cut.z)-1.))); }
vec4 dot_(){ vec4 c; if(MANY&&dots>24.*fine*1.5){ vec4 t[4]; vec4 m=vec4(0.); for(int i=0;i<4;i++){ t[i]=texel(uv-.5+vec2(i&1,i>>1)); if(t[i].a>=.5) m+=vec4(t[i].rgb,1.); } if(m.a<1.5) discard; m.rgb/=m.a; float best=9.; for(int i=0;i<4;i++) if(t[i].a>=.5){ vec3 d=t[i].rgb-m.rgb; float far=dot(d,d)+dot(t[i].rgb,vec3(.0003)); if(far<best){ best=far; c=t[i]; } } }
  else { c=at(ivec2(floor(uv))); if(c.a<.5) discard; }
  vec2 g=dots>24.?gl_FragCoord.xy:floor(gl_FragCoord.xy/fine); float m=mod(floor(g.x),2.)*2.+mod(floor(g.y),2.); float th=m==0.?.125:m==3.?.375:m==1.?.625:.875; if(V.x<th) discard; return c; }`;
  // What the world has here, asked at the middle of the world's own pixel, so that a figure is cut off along whole pixels of what hides it.
  const behind = `uniform sampler2D worldDepth, worldShape; float mine(){ vec2 to=(floor(gl_FragCoord.xy/fine)+.5)*fine-gl_FragCoord.xy; return gl_FragCoord.z+dFdx(gl_FragCoord.z)*to.x+dFdy(gl_FragCoord.z)*to.y; } bool covered(float z){ return texelFetch(worldDepth,ivec2(gl_FragCoord.xy/fine),0).r<z; }`;
  function sheetOf(name) {
    let s = sheets.get(name); if (s) return s; s = { name, list: [], room: 0, tex: null, d: null, uniforms: { picture: { value: null }, colours: { value: null }, listed: { value: 1 }, cut: { value: new THREE.Vector4() }, dots: { value: PX } } }; sheets.set(name, s);
    const def = atlas[name]; if (def) { s.d = def; if (def.canvas) fill(s, def.canvas); else { const im = new Image(); im.onload = () => fill(s, im); im.onerror = () => { s.d = standIn(); fill(s, s.d.canvas); }; im.src = base + def.image; } } else { s.d = standIn(); fill(s, s.d.canvas); }
    measure(s); s.geo = card(); grow(s, 4);
    const m = material(shared, { uniforms: s.uniforms, vert: vert(false), frag: FRAG + grab + behind + `void main(){ if(covered(mine())) discard; vec4 c=dot_(); c.rgb=mix(c.rgb*C.rgb,vec3(1.,.97,.88),V.y); flatly(c.rgb,max(max(V.z,V.y),c.a<.9?1.:0.),lit>.5?1.:0.,${KIND.sprite}.); oShape.g=dots>24.&&fine>1.?1.:0.; }`, side: THREE.DoubleSide });
    const k = material(shared, { uniforms: s.uniforms, vert: vert(true), frag: SHADOW_FRAG + grab.replace('if(V.x<th) discard;', 'if(V.x<.5) discard;').replace('MANY true', 'MANY false') + `void main(){ dot_(); o=vec4(1); }`, side: THREE.DoubleSide });
    s.mesh = new THREE.Mesh(s.geo, m); s.dark = new THREE.Mesh(s.geo, k); s.mesh.renderOrder = 2; for (const x of [s.mesh, s.dark]) { x.frustumCulled = false; x.matrixAutoUpdate = false; x.visible = false; } world.add(s.mesh); shade.add(s.dark); return s;
  }
  const measure = s => { const d = s.d; s.uniforms.cut.value.set(d.w, d.foot[1], d.h, d.foot[0]); s.uniforms.dots.value = PX * (d.dense || 1); };
  // A sheet is kept as numbers into its own colours, a byte for a pixel, a quarter of what it would take. Colours the atlas marks with `glow` keep their own light: in the list they have an alpha of three quarters.
  // Big sheets are read a strip at a time, one sheet after the other, so that nothing stutters; what a canvas holds (a dyed Keeper, a test) is read at once.
  const cv = document.createElement('canvas'), cg = cv.getContext('2d', { willReadFrequently: true }), rest = () => new Promise(r => setTimeout(r)), queue = []; let pumping = false, pace = 16;
  function fill(s, im) {
    const w = im.width, h = im.height, job = s.job = {}; s.image = im; if (Math.max(w, h) > room) console.warn(`sheet ${s.name} is ${w} x ${h}; this machine draws ${room} at most`);
    const run = reading(s, im, w, h, job); if (im.getContext || w * h < 4e5) { while (!run.next().done); settle(s); return; }
    Promise.resolve(im.decode?.()).catch(() => { /* it is drawn as it is */ }).then(() => { queue.push({ s, run }); pump(); });
  }
  const settle = s => { if (!s.ready) return; s.urgent = false; for (const f of s.waiting?.splice(0) ?? []) f(); };
  /** Reads what is in the queue, those somebody waits for first and with nearly the whole time of a picture, the others with a quarter of it. */
  async function pump() {
    if (pumping) return; pumping = true;
    while (queue.length) { const i = Math.max(0, queue.findIndex(q => q.s.urgent)), { s, run } = queue[i], long = s.urgent ? Math.max(14, pace * .8) : Math.max(5, pace * .25), t = performance.now(); let over = false; try { while (!over && performance.now() - t < long) over = run.next().done; } catch (e) { console.warn(`sheet ${s.name}: ${e.message}`); over = true; } if (over) { queue.splice(i, 1); settle(s); } await rest(); }
    pumping = false;
  }
  /** Loads and reads sheets before they are needed. Resolves once all of them can be drawn. quiet: nobody waits for them, so they come after the rest and in small bites. */
  function want(names, quiet = false) {
    return Promise.all([...new Set(names)].map(n => { if (!n || !atlas[n] && !sheets.has(n)) return null; const s = sheetOf(n); s.seen = turn; if (s.ready) return null; if (!quiet) s.urgent = true; if (s.away) { s.away = false; fill(s, s.image); } return new Promise(r => { (s.waiting ??= []).push(r); }); }));
  }
  /** Can it be drawn right now? A name the atlas doesn't know has nothing to wait for. */
  const has = n => { const s = sheets.get(n); return s ? !!s.ready : !atlas[n]; };
  function* reading(s, im, w, h, job) {
    const colours = new Map(), list = new Uint8Array(1024), list32 = new Uint32Array(list.buffer), shine = new Set((s.d.glow || []).map(c => { const [r, g, b] = hex(c); return (b << 16 | g << 8 | r) >>> 0; })), high = Math.max(1, Math.min(h, Math.floor(131072 / w))); let out = new Uint8Array(w * h), full = null, n = 1, was = 0, at = 0;
    const strip = (y, H) => { if (cv.width < w || cv.height < H) { cv.width = Math.max(cv.width, w); cv.height = Math.max(cv.height, H); } cg.clearRect(0, 0, w, H); cg.drawImage(im, 0, y, w, H, 0, 0, w, H); return new Uint32Array(cg.getImageData(0, 0, w, H).data.buffer); }, solid = v => ((v & 0xffffff) | (shine.has(v & 0xffffff) ? 0xbf000000 : 0xff000000)) >>> 0;
    for (let y = 0; y < h && !full; y += high) {
      if (s.job !== job) return; const H = Math.min(high, h - y), p = strip(y, H); let o = y * w;
      for (let i = 0; i < p.length; i++, o++) { const v = p[i]; if (v < 0x80000000) continue; if (v !== was) { was = v; const c = solid(v); at = colours.get(c); if (at === undefined) { if (n > 255) { full = new Uint8Array(w * h * 4); break; } at = n++; colours.set(c, at); list32[at] = c; } } out[o] = at; } yield;
    }
    if (full) { const f = new Uint32Array(full.buffer); out = null; for (let y = 0; y < h; y += high) { if (s.job !== job) return; const H = Math.min(high, h - y), p = strip(y, H); for (let i = 0, o = y * w; i < p.length; i++, o++) if (p[i] >= 0x80000000) f[o] = solid(p[i]); yield; } }
    if (s.job !== job) return; drop(s); const tex = full ? pixels(full, w, h) : crisp(new THREE.DataTexture(out, w, h, THREE.RedFormat)); s.tex = tex; s.list_ = pixels(list, 256, 1); s.bytes = full ? w * h * 4 : w * h; tex.onUpdate = () => { tex.image.data = null; tex.onUpdate = null; }; // the graphics card has it now
    s.uniforms.picture.value = tex; s.uniforms.colours.value = s.list_; s.uniforms.listed.value = full ? 0 : 1; s.ready = true; s.away = false; s.tall = undefined;
  }
  function drop(s) { s.tex?.dispose(); s.list_?.dispose(); s.tex = s.list_ = null; s.bytes = 0; }
  function tallOf(s) {
    if (s.tall !== undefined || !s.ready) return s.tall ?? 0; const d = s.d, x0 = (d.anims.idle?.col ?? 0) * d.w, y0 = (d.anims.idle?.row ?? 0) * d.h, c = document.createElement('canvas'); c.width = d.w; c.height = d.h; s.tall = d.foot[1] / PX / (d.dense || 1);
    try { const g = c.getContext('2d', { willReadFrequently: true }); g.drawImage(s.image, x0, y0, d.w, d.h, 0, 0, d.w, d.h); const p = g.getImageData(0, 0, d.w, d.h).data; for (let i = 3; i < p.length; i += 4) if (p[i] > 127) { s.tall = Math.max(0, d.foot[1] - Math.floor(i / 4 / d.w)) / PX / (d.dense || 1); break; } } catch { /* the frame's own height will do */ } return s.tall;
  }
  function grow(s, n) { s.room = n; s.geo.dispose(); const g = card(); for (const k of ['place', 'frame', 'look', 'tone']) { const a = new THREE.InstancedBufferAttribute(new Float32Array(n * 4), 4); a.setUsage(THREE.DynamicDrawUsage); g.setAttribute(k, a); s[k] = a; } s.geo = g; if (s.mesh) { s.mesh.geometry = g; s.dark.geometry = g; if (s.ghost) s.ghost.geometry = s.ghost2.geometry = ghostGeo(s); } }
  function ghostGeo(s) { const g = card(); for (const k of ['place', 'frame', 'look', 'tone']) g.setAttribute(k, new THREE.InstancedBufferAttribute(new Float32Array(4), 4).setUsage(THREE.DynamicDrawUsage)); g.instanceCount = 1; return g; }
  // Sheets nobody has worn or wanted for five seconds leave the graphics memory, the longest unseen first, once all together take more than this. The browser keeps the file; the sheet is read again when somebody needs it.
  const PLENTY = 48 * 1048576; let held = 0;
  function tidy() {
    held = 0; let old = null; for (const s of sheets.values()) { if (s.list.length) { s.seen = turn; if (s.away) { s.away = false; fill(s, s.image); } } if (s.ready) { held += s.bytes; if (!s.list.length && turn - s.seen > 5 && (!old || s.seen < old.seen)) old = s; } }
    if (held > PLENTY && old) { drop(old); old.ready = false; old.away = true; }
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
    a.place.array[j] = p.x; a.place.array[j + 1] = y; a.place.array[j + 2] = p.z; a.place.array[j + 3] = p.id; a.frame.array[j] = ((an.col || 0) + f) * d.w; a.frame.array[j + 1] = (an.row + row) * d.h; a.frame.array[j + 2] = o[1]; a.look.array[j] = p.alpha; a.look.array[j + 1] = p.flash; a.look.array[j + 2] = p.glow; a.look.array[j + 3] = p.scale; const t = p.tint; a.tone.array[j] = t ? t[0] : 1; a.tone.array[j + 1] = t ? t[1] : 1; a.tone.array[j + 2] = t ? t[2] : 1;
  }
  return {
    all, hero, Sprite, want, has, get held() { return held; },
    /** The graphics card has forgotten everything: read every sheet that is in use again. */
    again() { for (const s of sheets.values()) if (s.ready) { s.tex = s.list_ = null; s.bytes = 0; s.ready = false; if (s.list.length) { const run = reading(s, s.image, s.image.width, s.image.height, s.job = {}); while (!run.next().done); } else s.away = true; settle(s); } },
    setAtlas(a, where) { atlas = { ...atlas, ...a }; if (where !== undefined) base = where; },
    setSheet(name, canvas, def) { if (def) atlas[name] = { ...def, canvas }; const s = sheets.get(name); if (s) { if (def) { s.d = def; measure(s); } fill(s, canvas); } else if (atlas[name]) atlas[name] = { ...atlas[name], canvas }; },
    update(dt, heightAt, fx, fz, x0, x1, z0, z1) {
      let near = .35, shown = 0; hero.it = null; turn += dt; pace += (Math.min(200, dt * 1000) - pace) * .1; for (let i = 0; i < all.length; i++) { const p = all[i]; if (p.main) { hero.it = p; near = -1; } else { const d = Math.abs(p.x - fx) + Math.abs(p.z - fz); if (d < near) { near = d; hero.it = p; } } p.t += dt * p.speed; if (p.once) { const a = p.sheet.d.anims[p.once.anim]; if (!a || p.t >= a.frames / (a.fps || 6)) { const then = p.once.then; if (!(a && then === 'hold')) { p.once = null; p.t = 0; if (typeof then === 'function') then(p); else if (typeof then === 'string') p.anim = then; } } } }
      for (const s of sheets.values()) {
        let n = 0; if (s.ready) { if (s.list.length > s.room) grow(s, Math.max(s.list.length, s.room * 2)); for (let i = 0; i < s.list.length; i++) { const p = s.list[i]; if (p.hidden || p.alpha <= .02 || p.x < x0 || p.x > x1 || p.z < z0 || p.z > z1) continue; write(s, s, n++, p, p.y ?? heightAt(p.x, p.z)); } }
        shown += n; s.geo.instanceCount = n; s.mesh.visible = s.dark.visible = n > 0; if (n) { s.place.needsUpdate = s.frame.needsUpdate = s.look.needsUpdate = s.tone.needsUpdate = true; }
        const g = hero.it && hero.it.sheet === s && n > 0 && !hero.it.hidden; if (g && !s.ghost) makeGhost(s);
        if (s.ghost) { s.ghost.visible = s.ghost2.visible = !!g; if (g) { const a = s.ghost.geometry.attributes; write(s, a, 0, hero.it, hero.it.y ?? heightAt(hero.it.x, hero.it.z)); a.place.needsUpdate = a.frame.needsUpdate = a.look.needsUpdate = a.tone.needsUpdate = true; } }
      } tidy(); return shown;
    },
    dispose() { for (const s of sheets.values()) { s.job = null; s.geo.dispose(); drop(s); s.mesh.material.dispose(); s.dark.material.dispose(); s.ghost?.material.dispose(); s.ghost2?.material.dispose(); } },
  };
}
