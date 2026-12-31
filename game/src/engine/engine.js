// Kithlight's engine: real 3D under a small picture, lit pixel by pixel, shown with hard pixels. People and kith are drawn over it in a picture twice as fine. docs/GAME.md has the seam.
import * as THREE from 'three';
import { PX, makeShared, material, VERT, FRAG, SHADOW_FRAG, crisp, hash } from './common.js';
import { readMap, buildTerrain } from './terrain.js';
import { buildWater } from './water.js';
import { makeSprites } from './sprites.js';
import { makeThickets } from './thickets.js';
import { makeEffects } from './effects.js';
import { makeLight, skyAt, MAX_LIGHTS } from './light.js';
const FAR = 160, UP = 70, CHUNK = 14, RAMP = /^(slope|ramp)/, SMOKE = { count: 1 };
/** options: quality 'auto' | 'high' | 'low'; materials, paintGround, props (else materials.js and props.js); base (folder of the atlas), atlas (object) or atlasUrl; overlay: false for none; decor 0..1 */
export function createEngine(canvas, options = {}) {
  const phone = typeof matchMedia === 'function' && matchMedia('(pointer: coarse)').matches; let low = options.quality === 'low' || (options.quality !== 'high' && phone), finer = options.quality !== 'low';
  const renderer = new THREE.WebGLRenderer({ canvas, antialias: false, alpha: false, depth: false, stencil: false, powerPreference: 'high-performance' }); renderer.autoClear = false; renderer.outputColorSpace = THREE.LinearSRGBColorSpace; renderer.info.autoReset = false;
  const shared = makeShared(), world = new THREE.Scene(), shade = new THREE.Scene(), figures = new THREE.Scene(); world.matrixWorldAutoUpdate = shade.matrixWorldAutoUpdate = figures.matrixWorldAutoUpdate = false;
  const cam = new THREE.OrthographicCamera(-1, 1, 1, -1, 0, FAR), sunCam = new THREE.OrthographicCamera(-1, 1, 1, -1, 0, 120), still = new THREE.Camera(); cam.matrixWorldAutoUpdate = sunCam.matrixWorldAutoUpdate = still.matrixWorldAutoUpdate = false;
  let light = makeLight(low), target, lit, shadow, fig, figLit; const size = { w: 640, h: 360, scale: 3, fine: 2, ink: 1 }, stats = { calls: 0, triangles: 0, ms: 0, low, finer, lights: 0 }, sky = { dir: new THREE.Vector3(), sun: new THREE.Vector3(), shade: new THREE.Vector3(), night: 0, rich: 1 };
  const overlay = options.overlay === false ? null : document.createElement('canvas'); if (overlay) { overlay.style.cssText = 'position:absolute;pointer-events:none;image-rendering:pixelated;'; overlay.className = 'kith-overlay'; canvas.after(overlay); }
  const sprites = makeSprites(shared, figures, shade, options.base ?? '', renderer.capabilities.maxTextureSize), thickets = makeThickets(shared), effects = makeEffects(shared, world), propMats = new Map(), shake = { t: 0, s: 0 };
  let map = null, T = null, lamps = [], moving = [], smokes = [], puff = 0, now = null, hour = 12, zoomed = 0, time = 0, fx = 0, fz = 0, cx = 0, cz = 0, ground = 0, fresh = true, look = null, lost = false, mats, props, paint, slow = 0, gone = false;
  if (options.atlas) sprites.setAtlas(options.atlas);

  // --- The size of the small picture: whole steps, as near 360 high as the window allows ---
  function pickScale(w, h) { let best = 1, off = 99; for (let s = 1; s < 16; s++) { if (s > 1 && (h / s < 262 || w / s < 320)) break; const d = Math.abs(Math.log(h / s / 360)); if (d < off - 1e-6) { off = d; best = s; } } return Math.max(1, best + zoomed); }
  function fit() {
    const dpr = window.devicePixelRatio || 1, w = Math.max(64, Math.round((canvas.clientWidth || canvas.width) * dpr)), h = Math.max(64, Math.round((canvas.clientHeight || canvas.height) * dpr)), s = pickScale(w, h), k = finer && s > 1 ? 2 : 1; if (canvas.width === w && canvas.height === h && size.scale === s && size.fine === k && target) return;
    renderer.setPixelRatio(1); renderer.setSize(w, h, false); size.scale = s; size.w = Math.ceil(w / s); size.h = Math.ceil(h / s); const W = size.w + 2, H = size.h + 2, o = { minFilter: THREE.NearestFilter, magFilter: THREE.NearestFilter, generateMipmaps: false, stencilBuffer: false }; for (const t of [target, fig]) { t?.dispose(); t?.depthTexture?.dispose(); } lit?.dispose(); figLit?.dispose(); size.fine = k;
    const both = n => { const d = new THREE.DepthTexture(W * n, H * n, THREE.UnsignedIntType); d.minFilter = d.magFilter = THREE.NearestFilter; return new THREE.WebGLRenderTarget(W * n, H * n, { ...o, count: 2, depthBuffer: true, depthTexture: d }); }, flat = n => new THREE.WebGLRenderTarget(W * n, H * n, { ...o, depthBuffer: false }); target = both(1); lit = flat(1); fig = both(k); figLit = flat(k);
    const hw = W / (2 * PX), hh = H / (2 * PX * Math.SQRT2); cam.left = -hw; cam.right = hw; cam.top = hh; cam.bottom = -hh; cam.updateProjectionMatrix(); light.v.high.value = h;
    // The overlay is drawn in small-picture pixels too, but has the window's own room under them where that is needed to show a dense portrait whole.
    size.ink = k === 1 ? 1 : s % 2 && w * h < 9e6 ? s : 2; if (overlay) { overlay.width = size.w * size.ink; overlay.height = size.h * size.ink; overlay.getContext('2d').setTransform(size.ink, 0, 0, size.ink, 0, 0); const y = overlay.style; y.left = canvas.offsetLeft + 'px'; y.top = canvas.offsetTop + 'px'; y.width = size.w * s / dpr + 'px'; y.height = size.h * s / dpr + 'px'; } api.onresize?.(size);
  }
  function makeShadow() { shadow?.dispose(); shadow?.depthTexture?.dispose(); const n = low ? 1024 : 2048, d = new THREE.DepthTexture(n, n, THREE.UnsignedIntType), o = { minFilter: THREE.NearestFilter, magFilter: THREE.NearestFilter }; Object.assign(d, o); shadow = new THREE.WebGLRenderTarget(n, n, { ...o, depthTexture: d, generateMipmaps: false }); shared.shadowMap.value = d; }
  makeShadow();
  /** Too slow: first the light gets simpler, then the figures go back to the world's own pixels. */
  function lower() { slow = 0; if (low) { finer = stats.finer = false; return; } low = stats.low = true; makeShadow(); const old = light; light = makeLight(true); light.v.high.value = canvas.height; light.v.fade.value.copy(old.v.fade.value); light.u.void_.value.copy(old.u.void_.value); old.dispose(); }

  // --- Things on the map: every still thing is welded into a few big pieces, by neighbourhood and picture ---
  function propMaterial(m) {
    const key = m?.map?.uuid + ':' + m?.emissiveMap?.uuid + ':' + (m?.map ? '' : m?.color?.getHexString()); let q = propMats.get(key); if (q) return q; const map = m?.map ? crisp(m.map) : null, glow = m?.emissiveMap ? crisp(m.emissiveMap) : null, c = m?.color ? m.color.clone().convertLinearToSRGB() : new THREE.Color(1, 1, 1);
    const U = { map: { value: map }, glow: { value: glow }, tint: { value: new THREE.Vector3(c.r, c.g, c.b) } }, D = (map ? '#define MAP\n' : '') + (glow ? '#define GLOW\n' : '');
    const vert = VERT + `in vec3 position, normal, colour; in vec2 uv; in float sway, always; out vec3 W; out vec2 V; out vec3 N, K; out float A; void main(){ vec4 P=modelMatrix*vec4(position,1.); P.x+=floor(gust(P.xz)*sway+.5)/24.; V=uv; N=mat3(modelMatrix)*normal; K=colour; A=always; W=P.xyz; gl_Position=projectionMatrix*viewMatrix*P; }`;
    q = { key, m: material(shared, { uniforms: U, vert, side: THREE.DoubleSide, frag: D + FRAG + `uniform sampler2D map, glow; uniform vec3 tint; uniform float nightGlow; uniform vec4 clear[6]; uniform float clearWide[6]; in vec3 W; in vec2 V; in vec3 N, K; in float A;
// Whatever stands in front of someone who has to be seen turns into a sieve: three pixels of four go, fewer at the rim.
void sieve(){ float open=0.; for(int i=0;i<6;i++){ vec4 q=clear[i]; if(q.w<=0.||W.z<q.z+.15) continue; float dx=W.x-q.x, up=q.y-(W.z-W.y), d=length(vec2(dx,up-clamp(up,0.,2.2))); open=max(open,q.w*clamp((clearWide[i]-d)*4.+.2,0.,1.)); } if(open<=0.) return; vec2 p=mod(floor(vec2(W.x,W.z-W.y)*24.),2.); float th=p.x==p.y?(p.x<.5?.15:.45):(p.x<.5?.75:9.); if(open>=th) discard; }
void main(){ sieve(); vec4 c=vec4(1.);
#ifdef MAP
c=texture(map,V); if(c.a<.5) discard;
#endif
vec3 k=c.rgb*tint*K; float e=0.;
#ifdef GLOW
vec4 g=texture(glow,V); if(max(g.r,max(g.g,g.b))*g.a>.02){ e=max(A,nightGlow); k=mix(k,min(vec3(1.),k*.22+g.rgb),e); }
#endif
solid(k,e,normalize(N)); }` }), s: material(shared, { uniforms: U, vert, side: THREE.DoubleSide, frag: D + SHADOW_FRAG + `uniform sampler2D map; in vec2 V; void main(){
#ifdef MAP
if(texture(map,V).a<.5) discard;
#endif
o=vec4(1); }` }) }; propMats.set(key, q); return q;
  }
  const m3 = new THREE.Matrix3(), v3 = new THREE.Vector3(), bin = () => ({ p: [], n: [], u: [], s: [], a: [], c: [], i: [] });
  function pour(b, geo, M) { const { position: p, normal: n, uv: u, sway: s, always: a, color: c } = geo.attributes, base = b.p.length / 3; m3.getNormalMatrix(M); for (let i = 0; i < p.count; i++) { v3.fromBufferAttribute(p, i).applyMatrix4(M); b.p.push(v3.x, v3.y, v3.z); if (n) { v3.fromBufferAttribute(n, i).applyMatrix3(m3).normalize(); b.n.push(v3.x, v3.y, v3.z); } else b.n.push(0, 1, 0); b.u.push(u ? u.getX(i) : 0, u ? u.getY(i) : 0); b.s.push(s ? s.getX(i) : 0); b.a.push(a ? a.getX(i) : 0); if (c) b.c.push(c.getX(i), c.getY(i), c.getZ(i)); else b.c.push(1, 1, 1); } const ix = geo.index; if (ix) for (let i = 0; i < ix.count; i++) b.i.push(base + ix.getX(i)); else for (let i = 0; i < p.count; i++) b.i.push(base + i); }
  function weld(b) { const g = new THREE.BufferGeometry(), A = (k, v, n) => g.setAttribute(k, new THREE.Float32BufferAttribute(v, n)); A('position', b.p, 3); A('normal', b.n, 3); A('uv', b.u, 2); A('sway', b.s, 1); A('always', b.a, 1); A('colour', b.c, 3); g.setIndex(b.i); g.computeBoundingSphere(); g.boundingSphere.radius += .5; return g; }
  function pair(P, geo, q) { const two = [new THREE.Mesh(geo, q.m), new THREE.Mesh(geo, q.s)]; for (const m of two) m.matrixAutoUpdate = false; P.world.push(two[0]); P.shade.push(two[1]); return two; }
  function pourAll(object, bins, chunk, M0) { object.updateMatrixWorld(true); object.traverse(o => { if (!o.isMesh || !o.geometry) return; const M = M0 ? M0.clone().multiply(o.matrixWorld) : o.matrixWorld, q = propMaterial(Array.isArray(o.material) ? o.material[0] : o.material), key = chunk + '|' + q.key; let b = bins.get(key); if (!b) { b = { q, ...bin() }; bins.set(key, b); } if (o.isInstancedMesh) { const I = new THREE.Matrix4(); for (let i = 0; i < o.count; i++) { o.getMatrixAt(i, I); pour(b, o.geometry, M.clone().multiply(I)); } } else pour(b, o.geometry, M); }); }
  const colourOf = c => { if (Array.isArray(c)) return c[0] > 1 || c[1] > 1 || c[2] > 1 ? c.map(v => v / 255) : c; const k = new THREE.Color(c ?? '#ffbd4a').convertLinearToSRGB(); return [k.r, k.g, k.b]; };
  const lampOf = (lamps, l, x, y, z) => ({ x, y, z, colour: colourOf(l.colour), radius: l.radius || 4, flicker: l.flicker || 0, always: !!l.always, day: !!l.day, seed: lamps.length * 1.7 }), warned = new Set();
  async function placeProps(P, rest_) {
    const { map, T, lamps, moving, smokes } = P, bins = new Map(), M = new THREE.Matrix4();
    const put = (p, gate) => {
      const ramp = T.ramps.find(r => r.prop === p), bridge = T.bridges.find(r => r.prop === p); if (ramp && RAMP.test(p.kind)) return true;
      // Size would break the pixels, so a tree's scale only picks another drawing of it.
      const { scale, wood, id, opens, x, z: asked_, ...rest } = p; let z = asked_; if (map.inside && /^(window|picture)/.test(p.kind)) { const cell = Z => T.mat[Math.max(0, Math.min(T.h - 1, Z)) * T.w + Math.max(0, Math.min(T.w - 1, Math.floor(x)))]; if (cell(Math.floor(z)) === 'wall') { z = Math.floor(z); while (z < T.h && cell(z) === 'wall') z++; } } // things for a wall hang on its face
      if (scale && rest.seed === undefined) rest.seed = Math.floor(hash(Math.floor(x), Math.floor(z), 7) * 4); let b; try { b = props?.buildProp?.({ ...rest, x: 0, z: 0 }, { THREE, tex: mats }); } catch (e) { if (!warned.has(p.kind)) { warned.add(p.kind); console.warn('prop ' + p.kind + ': ' + e.message); } }
      const block = r => { const q = { x0: x + r[0], z0: z + r[1], x1: x + r[0] + r[2], z1: z + r[1] + r[3], on: true }; T.solids.push(q); return q; }, W = p.w ?? 1, D = p.d ?? 1;
      if (!b?.object) return { meshes: [], solid: ramp || bridge || p.solid === false || (!gate && p.w === undefined && !/tree|house|fence|hedge/.test(p.kind)) ? [] : [block([-W / 2, -D / 2, W, D])] };
      const X = Math.max(0, Math.min(T.w - 1, Math.floor(x))), Z = Math.max(0, Math.min(T.h - 1, Math.floor(z))), y = p.y ?? (ramp ? ramp.low : T.height[Z * T.w + X]), rx = Math.round(x * PX) / PX, rz = Math.round(z * PX) / PX; M.makeTranslation(rx, y, rz);
      const solid = p.solid === false || ramp || bridge ? [] : (b.solid || []).map(block); for (const l of b.lights || []) lamps.push(lampOf(lamps, l, rx + l.x, y + l.y, rz + l.z + .5)); for (const s of b.smoke || []) smokes.push(Array.isArray(s) ? [x + s[0], y + s[1], z + s[2]] : [x + s.x, y + s.y, z + s.z]);
      if (gate || b.tick || p.moves) { const own = new Map(), meshes = []; pourAll(b.object, own, 'own'); for (const o of own.values()) for (const m of pair(P, weld(o), o.q)) { m.matrix.copy(M); m.matrixWorld.copy(M); meshes.push(m); } moving.push({ id: gate?.id ?? id, meshes, solid, tick: b.tick, base: M.clone(), prop: p }); return true; }
      pourAll(b.object, bins, Math.floor(x / CHUNK) + ',' + Math.floor(z / CHUNK), M); return true;
    };
    let t = performance.now(); for (const p of map.props || []) { put(p); if (performance.now() - t > 14) { await rest_(); t = performance.now(); } } for (const g of map.gates || []) { const r = put(g, g); if (r !== true) moving.push({ id: g.id, ...r, prop: g }); }
    for (const b of bins.values()) pair(P, weld(b), b.q); for (const l of map.lamps || []) lamps.push(lampOf(lamps, l, l.x, (l.y ?? 1.6) + (l.y === undefined ? T.heightAt(l.x, l.z) : 0), l.z));
  }
  // A place that has been built is kept for a while, so going through a door and back costs nothing.
  const kept = [], KEEP = 4;
  function leave() { if (!now) return; for (const m of now.world) world.remove(m); for (const m of now.shade) shade.remove(m); now = null; }
  function enter(P) { leave(); now = P; ({ map, T, lamps, moving, smokes } = P); for (const m of P.world) world.add(m); for (const m of P.shade) shade.add(m); for (const g of moving) { for (const x of g.meshes) x.visible = true; for (const q of g.solid) q.on = true; } fresh = true; look = null; const i = kept.indexOf(P); if (i >= 0) kept.splice(i, 1); kept.push(P); while (kept.length > KEEP) drop(kept.shift()); }
  function drop(P) { P.terrain.dispose(); P.water.material.dispose(); for (const m of [...P.world, ...P.shade]) m.geometry.dispose(); }

  // --- Parts made by others. Without them the engine still draws ---
  const plain = c => { const k = document.createElement('canvas'); k.width = k.height = 96; const g = k.getContext('2d'); g.fillStyle = c; g.fillRect(0, 0, 96, 96); return k; };
  const ready = (async () => { const none = e => { console.warn('engine: ' + e.message); return null; }, m = options.materials ? options : await import('./materials.js').catch(none); props = options.props || await import('./props.js').catch(none); mats = m?.materials?.(renderer) || { grass: { top: plain('#6ea84e') }, 'cliff-earth': { side: plain('#966544') } }; paint = m?.paintGround; if (options.atlasUrl) try { sprites.setAtlas(await (await fetch(options.atlasUrl)).json()); } catch (e) { none(e); } })();

  // --- Every frame ---
  const pick = new Array(MAX_LIGHTS).fill(null), far2 = new Float32Array(MAX_LIGHTS), extra = []; let picked = 0;
  function take(l) { const dx = Math.max(0, Math.abs(l.x - cx) - size.w / 48), dz = Math.max(0, Math.abs(l.z - l.y - cz) - size.h / 48), most = low ? 12 : MAX_LIGHTS; if (dx > l.radius || dz > l.radius) return; const d = (l.x - cx) ** 2 + (l.z - l.y - cz) ** 2; if (picked < most) { pick[picked] = l; far2[picked++] = d; return; } let w = 0; for (let i = 1; i < most; i++) if (far2[i] > far2[w]) w = i; if (d < far2[w]) { pick[w] = l; far2[w] = d; } }
  function chooseLights() { picked = 0; const u = light.u; for (let i = 0; i < lamps.length; i++) if (lamps[i].always || lamps[i].day || sky.night > .02) take(lamps[i]); for (let i = 0; i < extra.length; i++) if (extra[i].power > 0) take(extra[i]);
    for (let i = 0; i < picked; i++) { const l = pick[i], f = l.flicker ? 1 - Math.min(1, l.flicker) * .22 * (.5 + .5 * Math.sin(Math.floor(time * 9) * 2.4 + l.seed * 9)) : 1; u.lights.value[i].set(l.x, l.y, l.z, l.radius * (f * .15 + .85)); u.hues.value[i].set(l.colour[0], l.colour[1], l.colour[2], f * (l.power ?? 1) * (l.day ? 1 - sky.night : l.always || l.extra ? .65 + .35 * sky.night : Math.min(1, sky.night * 1.4))); u.warms.value[i] = (l.warm || 0) * Math.min(1, l.power ?? 1); } u.count.value = picked; stats.lights = picked; }
  const axis = { r: new THREE.Vector3(), u: new THREE.Vector3(), c: new THREE.Vector3() }; let left = 0, top = 0, remX = 0, remZ = 0;
  function aim(dt) {
    const want = T ? T.heightAt(fx, fz) : 0; ground = fresh || !Number.isFinite(ground) ? want : ground + (want - ground) * Math.min(1, dt * 7); fresh = false; let gx = fx, gz = fz - ground - .7;
    if (look) { look.t = Math.min(look.t + dt, look.long); const k = look.long ? look.t / look.long : 1, e = k * k * (3 - 2 * k), tx = look.back ? gx : look.x, tz = look.back ? gz : look.z; gx = look.x0 + (tx - look.x0) * e; gz = look.z0 + (tz - look.z0) * e; if (look.back && k >= 1) look = null; }
    if (T && !map.free) { const vw = size.w / PX, vh = size.h / PX; gx = T.w <= vw ? T.w / 2 : Math.max(vw / 2, Math.min(T.w - vw / 2, gx)); gz = T.h <= vh ? T.h / 2 - .5 : Math.max(vh / 2 - T.height[0], Math.min(T.h - vh / 2 - T.height[(T.h - 1) * T.w], gz)); } cx = gx; cz = gz;
    let sx = 0, sz = 0; if (shake.t > 0) { shake.t -= dt; const k = shake.s * Math.max(0, shake.t); sx = Math.sin(time * 71) * k; sz = Math.cos(time * 57) * k; }
    const X = (cx + sx) * PX - size.w / 2, Z = (cz + sz) * PX - size.h / 2; left = Math.floor(X); top = Math.floor(Z); remX = X - left; remZ = Z - top; const W = size.w + 2, H = size.h + 2, wx = (left + W / 2) / PX, wz = (top + H / 2) / PX;
    cam.position.set(wx, UP, wz + UP); cam.matrixWorld.makeRotationX(-Math.PI / 4).setPosition(cam.position); cam.matrixWorldInverse.copy(cam.matrixWorld).invert(); const u = light.u, v = light.v; u.corner.value.set(left, top); u.full.value.set(W, H); u.eye.value.set(UP + wz + UP, 0); u.span.value.set(0, FAR); u.gColour.value = target.textures[0]; u.gShape.value = target.textures[1]; u.gDepth.value = target.depthTexture; u.shadowMap.value = shadow.depthTexture; u.fColour.value = fig.textures[0]; u.fShape.value = fig.textures[1]; u.fDepth.value = fig.depthTexture; u.fine.value = shared.fine.value = size.fine; shared.worldDepth.value = target.depthTexture; shared.worldShape.value = target.textures[1]; v.people.value = figLit.texture; v.picture.value = lit.texture; v.tall.value = H; v.scale.value = size.scale; v.shift.value.set(Math.floor(remX * size.scale), Math.floor(remZ * size.scale));
  }
  function aimSun() { // the sun looks at what the camera sees, and moves in whole steps of its own picture so shadows stand still
    const s = shared.sun.value.copy(sky.dir), hw = Math.max(size.w / 48 + 5, size.h / 48 + 9), n = low ? 1024 : 2048, step = 2 * hw / n; axis.r.set(0, 1, 0).cross(s).normalize(); axis.u.copy(s).cross(axis.r).normalize(); const mx = cx, mz = cz + 2, a = Math.round((mx * axis.r.x + mz * axis.r.z) / step) * step, b = Math.round((mx * axis.u.x + mz * axis.u.z + axis.u.y * 1.5) / step) * step, c = mx * s.x + mz * s.z;
    axis.c.set(0, 0, 0).addScaledVector(axis.r, a).addScaledVector(axis.u, b).addScaledVector(s, c + 60); sunCam.left = sunCam.bottom = -hw; sunCam.right = sunCam.top = hw; sunCam.updateProjectionMatrix(); sunCam.matrixWorld.makeBasis(axis.r, axis.u, s).setPosition(axis.c); sunCam.matrixWorldInverse.copy(sunCam.matrixWorld).invert(); shared.shadowMatrix.value.multiplyMatrices(sunCam.projectionMatrix, sunCam.matrixWorldInverse); light.u.shadowMatrix.value.copy(shared.shadowMatrix.value);
  }
  const onLost = e => { e.preventDefault(); lost = true; }, onBack = () => { lost = false; target = shadow = lit = fig = figLit = null; makeShadow(); sprites.again(); } /* the old pictures went with the old context */; canvas.addEventListener('webglcontextlost', onLost); canvas.addEventListener('webglcontextrestored', onBack);
  let stirAt = 0, asked = 0; const opened = Array.from({ length: 6 }, () => ({ x: 0, z: 0, y: undefined, r: 1.1, on: false, k: 0 })); const voidOf = m => m.inside || m.indoor ? [.075, .06, .10] : [.10, .16, .20], black = new THREE.Color(0, 0, 0);
  const api = {
    ready, size, stats, overlay, renderer, sky, sprites: sprites.all,
    async setMap(m) {
      const turn = ++asked; await ready; if (gone) return api; const old = kept.find(P => P.map === m); if (old) { enter(old); light.u.void_.value.set(...voidOf(m)); return api; }
      const pause = () => new Promise(r => setTimeout(r)), P = { map: m, T: readMap(m), world: [], shade: [], lamps: [], moving: [], smokes: [] }, cells = new Set(), t = P.T; for (const g of m.thickets || []) for (const [x, z] of g.cells) cells.add(z * t.w + x);
      P.terrain = buildTerrain(t, shared, mats, paint, cells); P.world.push(...P.terrain.meshes); P.shade.push(...P.terrain.shades); P.water = buildWater(P.terrain, shared); P.world.push(P.water); await pause(); await placeProps(P, pause); await pause();
      const foot = (x, z) => t.solids.some(s => x >= s.x0 - .2 && x < s.x1 + .2 && z >= s.z0 - .2 && z < s.z1 + .3) || t.ramps.some(r => x > r.x0 - .2 && x < r.x1 + .2 && z > r.z0 - .3 && z < r.z1 + .3), grown = thickets.build(t, foot, options.decor ?? m.decor ?? 1); if (grown) { P.world.push(grown.mesh); P.shade.push(grown.dark); }
      if (gone || turn !== asked) { drop(P); return api; } enter(P); light.u.void_.value.set(...voidOf(m)); return api;
    },
    setTime(h) { hour = h; }, get hour() { return hour; }, follow(x, z) { if (Number.isFinite(x + z)) { fx = x; fz = z; } /* a camera that is nowhere sees nothing, for good */ }, zoom(level) { zoomed = level | 0; fit(); },
    lookAt(x, z, seconds = 1) { look = { x, z: z - (T ? T.heightAt(x, z) : 0) - .7, x0: cx, z0: cz, t: 0, long: seconds }; }, lookBack(seconds = .6) { if (look) look = { x0: cx, z0: cz, t: 0, long: seconds, back: true }; },
    /** Loads and reads sheets ahead: a promise for when all can be drawn. has(name) asks without waiting. */
    want: (names, quiet) => sprites.want(names, quiet), has: name => sprites.has(name),
    addSprite: o => new sprites.Sprite(o), setSheet: (n, c, def) => sprites.setSheet(n, c, def), setAtlas: (a, b) => sprites.setAtlas(a, b),
    walkers(list) { const v = shared.walkers.value; for (let i = 0; i < 16; i++) { const w = list[i]; if (w) v[i].set(w.x, w.z, w.r ?? .35, w.y ?? (T ? T.heightAt(w.x, w.z) : 0)); else v[i].w = -99; } },
    /** Up to six {x, z, r?, y?} that must be seen: trees and houses in front of them thin out. An empty list ends it. */
    clearView(list = []) { for (let i = 0; i < 6; i++) { const c = list[i], s = opened[i]; s.on = !!c; if (c) { s.x = c.x; s.z = c.z; s.y = c.y; s.r = c.r ?? 1.1; } } },
    stir(id, x, z, strength = 1) { if (x === undefined) { const c = map?.thickets?.find(t => t.id === id); if (!c) return; x = c.cells[0][0] + .5; z = c.cells[0][1] + .5; } shared.stirs.value[stirAt++ % 6].set(x, z, time, strength); }, burst: (k, x, y, z, o) => effects.burst(k, x, y, z, o),
    addLight(o) { const l = { x: 0, y: 1, z: 0, radius: 4, flicker: 0, power: 1, seed: extra.length, extra: true, ...o, colour: colourOf(o.colour) }; l.remove = () => { const i = extra.indexOf(l); if (i >= 0) extra.splice(i, 1); }; extra.push(l); return l; },
    shake(strength = .1, seconds = .3) { shake.t = seconds; shake.s = strength / seconds; }, flash(amount, colour = '#fff7d6') { const c = colourOf(colour); light.u.flash.value.set(c[0], c[1], c[2], amount); }, fade(amount, colour = '#1d1626') { const c = colourOf(colour); light.v.fade.value.set(c[0], c[1], c[2], amount); },
    openGate(id, open = true) { for (const m of moving) if (m.id === id) { for (const x of m.meshes) x.visible = !open; for (const s of m.solid) s.on = !open; } },
    project(x, y, z, out = {}) { out.x = x * PX - left - remX; out.y = (z - y) * PX - top - remZ; return out; }, unproject(px, py, out = {}) { out.x = (px + left + remX) / PX; const s = (py + top + remZ) / PX; let z = s; for (let i = 0; i < 6; i++) z = s + (T ? T.heightAt(out.x, z) : 0); out.z = z; return out; },
    heightAt: (x, z) => T ? T.heightAt(x, z) : 0, solid: (x, z, from) => T ? T.solid(x, z, from) : false,
    render(dt = 1 / 60) {
      if (lost || gone) return; const t0 = performance.now(), inside = map?.inside || map?.indoor; fit(); if (options.quality !== 'high' && (!low || finer)) { slow = dt > .024 && dt < .2 ? slow + 1 : Math.max(0, slow - 2); if (slow > 150) lower(); } dt = Math.min(dt, .1); time += dt; shared.time.value = time; shared.beat.value = Math.floor(time * 10) / 10;
      skyAt(inside ? (hour > 6 && hour < 18.5 ? 12 : 0) : hour, sky); if (inside) { sky.shade.set(.60, .52, .56).lerp(v3.set(.44, .37, .50), sky.night); sky.sun.set(.22, .18, .10).multiplyScalar(1 - sky.night); }
      shared.nightGlow.value = Math.floor(Math.min(1, sky.night * 1.8) * 8) / 8; const u = light.u; u.sun.value.copy(sky.dir); u.sunColour.value.copy(sky.sun); u.shade.value.copy(sky.shade); u.night.value = sky.night; u.rich.value = sky.rich; u.time.value = time; u.clouds.value = inside ? 0 : 1 - sky.night * .6; aim(dt); aimSun(); chooseLights(); for (let i = 0; i < 6; i++) { const s = opened[i]; s.k = Math.max(0, Math.min(1, s.k + (s.on ? dt : -dt) * 4)); shared.clear.value[i].set(s.x, s.z - (s.y ?? api.heightAt(s.x, s.z)), s.z, s.k); shared.clearWide.value[i] = s.r; }
      const mw = size.w / 48 + 4, mh = size.h / 48 + 12; const seen = sprites.update(dt, api.heightAt, fx, fz, cx - mw, cx + mw, cz - mh, cz + mh); u.figures.value = seen ? 1 : 0; puff -= dt; if (puff < 0) { puff = .22; for (let i = 0; i < smokes.length; i++) { const s = smokes[i]; if (Math.abs(s[0] - cx) < mw && Math.abs(s[2] - cz) < mh) effects.burst('smoke', s[0], s[1], s[2], SMOKE); } }
      effects.update(dt, time, inside ? 0 : sky.night, cx, cz, size.w / 24 + 3, size.h / 24 + 3, api.heightAt); for (const m of moving) if (m.tick) m.tick(time, m.meshes, m.base);
      renderer.info.reset(); renderer.setClearColor(black, 0); renderer.setRenderTarget(shadow); renderer.clear(); renderer.render(shade, sunCam); renderer.setRenderTarget(target); renderer.clear(); renderer.render(world, cam); if (seen) { renderer.setRenderTarget(fig); renderer.clear(); renderer.render(figures, cam); } renderer.setRenderTarget(lit); renderer.render(light.scene, still); if (seen) { renderer.setRenderTarget(figLit); renderer.render(light.people, still); } renderer.setRenderTarget(null); renderer.render(light.screen, still);
      stats.sheets = sprites.held; stats.calls = renderer.info.render.calls; stats.triangles = renderer.info.render.triangles; stats.ms += (performance.now() - t0 - stats.ms) * .05;
    },
    dispose() { gone = true; canvas.removeEventListener('webglcontextlost', onLost); canvas.removeEventListener('webglcontextrestored', onBack); leave(); for (const P of kept) drop(P); sprites.dispose(); thickets.dispose(); effects.dispose(); light.dispose(); for (const t of [target, lit, shadow, fig, figLit]) t?.dispose(); overlay?.remove(); renderer.dispose(); },
  };
  fit(); return api;
}
