// Every object of the world. buildProp({kind, ...options}, {THREE}) -> { object, solid, lights, smoke, foot }.
// One shared material (one painted atlas) and one cached geometry for each kind with the same options.
import { sheet, SIZE, used } from './props/atlas.js';
import { Mesh } from './props/mesh.js';
import { houses } from './props/houses.js';
import { nature } from './props/nature.js';
import { nature2 } from './props/nature2.js';
import { town } from './props/town.js';
import { goods } from './props/goods.js';
import { goods2 } from './props/goods2.js';
import { ways } from './props/ways.js';
import { inside } from './props/inside.js';
import { rooms } from './props/rooms.js';
export const KINDS = { ...houses, ...nature, ...nature2, ...town, ...goods, ...goods2, ...ways, ...inside, ...rooms };
const cache = new Map(); let mat = null, map = null, glow = null, drawn = -1, cv, cg;
function picture(THREE) {
  if (!mat) { cv = document.createElement('canvas'); cg = document.createElement('canvas'); cv.width = cv.height = cg.width = cg.height = SIZE; const t = c => { const x = new THREE.CanvasTexture(c); x.magFilter = x.minFilter = THREE.NearestFilter; x.generateMipmaps = false; x.colorSpace = THREE.SRGBColorSpace; return x; };
    map = t(cv); glow = t(cg); mat = new THREE.MeshLambertMaterial({ map, emissiveMap: glow, emissive: 0xffffff, emissiveIntensity: 0, alphaTest: .5, side: THREE.DoubleSide }); mat.name = 'props'; }
  return mat;
}
// paints new props into the shared picture. Called by buildProp; the upload happens once, at the next frame
function refresh() { if (drawn === sheet.version) return; drawn = sheet.version; const put = (c, d) => c.getContext('2d').putImageData(new ImageData(new Uint8ClampedArray(d.buffer), SIZE, SIZE), 0, 0); put(cv, sheet.pix.d); put(cg, sheet.glow); map.needsUpdate = glow.needsUpdate = true; }
let waiting = false;
export function propShape(o) { const { x, z, y, id, ...rest } = o, key = JSON.stringify(rest, Object.keys(rest).sort()); let s = cache.get(key); if (!s) { const f = KINDS[o.kind]; if (!f) throw new Error('no prop called ' + o.kind); s = new Mesh(); f(s, { turn: 0, seed: 0, ...rest }); cache.set(key, s); } return s; }
export function buildProp(o, { THREE }) {
  const s = propShape(o); s.geo ??= s.geometry(THREE); const mesh = new THREE.Mesh(s.geo, picture(THREE)); mesh.name = o.kind; mesh.castShadow = mesh.receiveShadow = true;
  if (!waiting) { waiting = true; queueMicrotask(() => { waiting = false; refresh(); }); }
  return { object: mesh, solid: s.solid, lights: s.lights, smoke: s.smoke, foot: s.foot, deck: s.deck };
}
export function propNight(v) { if (mat) mat.emissiveIntensity = v; }
export { used };
