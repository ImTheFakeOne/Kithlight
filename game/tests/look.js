// The look test. ?map=<id> loads a real map if src/world has it, else a small scene. &hour= &x= &z= &quality= &still=1 &kind=<thicket> &sheet= &atlas=1
import { createEngine } from '../src/engine/engine.js';
const q = new URLSearchParams(location.search), num = (k, d) => q.has(k) ? +q.get(k) : d;
const rows = (w, h, f) => Array.from({ length: h }, (_, z) => Array.from({ length: w }, (_, x) => f(x, z)).join('')), W = 34, H = 30;
const pond = (x, z) => ((x - 26) / 5.4) ** 2 + ((z - 20) / 3.6) ** 2 < 1, up = (x, z) => z < 9 + (x > 19 ? 2 : 0) + (x > 28 ? -4 : 0), high = (x, z) => z < 5 && x > 3 && x < 12;
export const SCENE = {
  id: 'look', name: 'Look', w: W, h: H, height: rows(W, H, (x, z) => high(x, z) ? 3 : up(x, z) ? 1 : 0), ground: rows(W, H, (x, z) => pond(x, z) ? 'w' : ((x === 14 || x === 15) && z > 6) || (z === 17 && x < 15) || (z === 18 && x < 20) ? 'p' : z > 12 && z < 17 && x > 9 && x < 14 ? 'c' : x > 28 && z < 9 ? 'm' : 'g'), legend: { g: 'grass', p: 'path', w: 'water', c: 'cobble', m: 'meadow' },
  props: [{ kind: 'stair', x: 15, z: 10, w: 2, d: 2, up: 'n' }, { kind: 'house-rest', x: 7, z: 13 }, { kind: 'lamp-post', x: 13.5, z: 17.5 }, { kind: 'tree-oak', x: 20.5, z: 13.5 }, { kind: 'tree-oak', x: 31.5, z: 14.5 }, { kind: 'tree-oak', x: 3.5, z: 21.5 }, { kind: 'bush', x: 17.5, z: 14.5 }],
  thickets: [{ id: 'a', kind: q.get('kind') || 'lanterngrass', cells: [[16, 20], [17, 20], [18, 20], [16, 21], [17, 21], [18, 21], [19, 21], [17, 22], [18, 22], [19, 22], [15, 22], [16, 22]] }, { id: 'b', kind: 'glowfern', cells: [[8, 21], [9, 21], [10, 21], [8, 22], [9, 22], [10, 22], [11, 22]] }], people: [], exits: [],
};
export async function start(o = {}) {
  let map = SCENE, at = [16.4, 19]; if (q.has('map')) { const w = await import('../src/world/index.js'); map = w.MAPS[q.get('map')]; at = map.start?.at || [map.w / 2, map.h / 2]; }
  const e = createEngine(document.getElementById('c'), { quality: q.get('quality') || 'high', base: '../', atlasUrl: q.has('atlas') ? '../art/atlas.json' : undefined, ...o }); await e.setMap(map);
  const x = num('x', at[0]), z = num('z', at[1]), sheet = q.get('sheet') || 'stand-in', add = (x, z) => e.addSprite({ sheet, x, z }); e.setTime(num('hour', 11)); e.follow(x, z);
  const me = e.addSprite({ sheet, x, z, face: q.get('face') || 's', main: true }), more = map === SCENE ? [add(17.6, 21.4), add(20.3, 12.9), add(10, 10.2)] : (map.people || []).map(p => e.addSprite({ sheet: q.has('atlas') ? p.sheet : sheet, x: p.x, z: p.z, face: p.face }));
  e.walkers([me, ...more].map(s => ({ x: s.x, z: s.z, r: .35 }))); let last = performance.now(); window.kith = { e, me, more, map, frames: 0 };
  const tick = t => { const dt = q.has('still') ? 1 / 60 : Math.min(.1, (t - last) / 1000); last = t; e.render(dt); window.kith.frames++; if (!window.kith.stop) requestAnimationFrame(tick); }; requestAnimationFrame(tick); return window.kith;
}
start().catch(e => console.error(e.stack || e.message));
