// The ground: read from the map's rows, painted once into one picture at 24 pixels a unit, with cliff lines and shores cut pixel by pixel so no grid shows.
import * as THREE from 'three';
import { PX, hash, noiseTable, noiseAt, pixels, crisp, readPixels, material, VERT, FRAG, SHADOW_FRAG, hex } from './common.js';
export const WATER_DROP = 4;               // pixels the water's surface lies under its cell's height

const isWater = m => m === 'water' || m === 'deepwater';
const inRect = (r, x, z) => x >= r.x0 && x < r.x1 && z >= r.z0 && z < r.z1;
/** A place's walking shape: heights, stairs, bridges, what is solid. */
export function readMap(map) {
  const w = map.w, h = map.h, height = new Uint8Array(w * h), water = new Uint8Array(w * h), mat = new Array(w * h);
  for (let z = 0; z < h; z++) for (let x = 0; x < w; x++) { const i = z * w + x; height[i] = +(map.height?.[z]?.[x] ?? 0) || 0; mat[i] = map.legend[map.ground[z]?.[x]] || 'grass'; water[i] = isWater(mat[i]) ? 1 : 0; }
  const cell = (x, z) => height[Math.max(0, Math.min(h - 1, z)) * w + Math.max(0, Math.min(w - 1, x))], ramps = [], bridges = [];
  for (const p of map.props || []) {
    const W = p.w ?? (/^stair/.test(p.kind) ? 4 : 2), D = p.d ?? (/^stair/.test(p.kind) ? 2 : 1), r = { x0: p.x - W / 2, x1: p.x + W / 2, z0: p.z - D / 2, z1: p.z + D / 2, prop: p };
    if (/^(stair|slope|steps|ramp)/.test(p.kind)) {
      const up = r.up = p.up || ['n', 'w', 's', 'e'][(((p.turn || 0) / 90 % 4) + 4) % 4], cx = Math.floor(p.x), cz = Math.floor(p.z), n = cell(cx, Math.floor(r.z0 - .5)), s = cell(cx, Math.floor(r.z1 + .5)), a = cell(Math.floor(r.x0 - .5), cz), b = cell(Math.floor(r.x1 + .5), cz);
      [r.low, r.high] = up === 'n' ? [s, n] : up === 's' ? [n, s] : up === 'w' ? [b, a] : [a, b]; if (r.high < r.low) [r.low, r.high] = [r.high, r.low]; ramps.push(r);
    } else if (/^(bridge|jetty|plank|stepping)/.test(p.kind) && p.solid !== true) { r.y = p.y ?? cell(Math.floor(p.x), Math.floor(p.z)); bridges.push(r); }
  }
  const T = { map, w, h, height, water, mat, ramps, bridges, solids: [] };
  T.heightAt = (x, z) => {
    for (const r of ramps) if (inRect(r, x, z)) { const t = r.up === 'n' ? (r.z1 - z) / (r.z1 - r.z0) : r.up === 's' ? (z - r.z0) / (r.z1 - r.z0) : r.up === 'w' ? (r.x1 - x) / (r.x1 - r.x0) : (x - r.x0) / (r.x1 - r.x0); return r.low + (r.high - r.low) * Math.max(0, Math.min(1, t)); }
    for (const r of bridges) if (inRect(r, x, z)) return r.y;
    const X = Math.max(0, Math.min(w - 1, Math.floor(x))), Z = Math.max(0, Math.min(h - 1, Math.floor(z))), i = Z * w + X; return height[i] - water[i] * WATER_DROP / PX;
  };
  /** Solid for someone standing on `from` (a height). Without it: solid is water, things, and the outside. */
  T.solid = (x, z, from) => {
    if (x < 0 || z < 0 || x >= w || z >= h) return true;
    for (const s of T.solids) if (s.on !== false && x >= s.x0 && x < s.x1 && z >= s.z0 && z < s.z1) return true;
    const y = T.heightAt(x, z); if (from !== undefined && Math.abs(y - from) > .55) return true;
    for (const r of ramps) if (inRect(r, x, z)) return false; for (const r of bridges) if (inRect(r, x, z)) return false;
    const m = Math.floor(z) * w + Math.floor(x); return water[m] === 1 || mat[m] === 'woods' || mat[m] === 'wall';
  };
  return T;
}

/** Cells with nothing but their own height and no water within two cells. Most of a map: no line runs there, so nothing has to be worked out. */
function plainCells(T, H2) {
  const { w, h, water } = T, out = new Uint8Array(w * h); for (let z = 0; z < h; z++) for (let x = 0; x < w; x++) { const a = H2[z * w + x]; let ok = 1; for (let j = -2; j < 3 && ok; j++) for (let i = -2; i < 3; i++) { const c = Math.max(0, Math.min(h - 1, z + j)) * w + Math.max(0, Math.min(w - 1, x + i)); if (H2[c] !== a || water[c]) { ok = 0; break; } } out[z * w + x] = ok; } return out;
}
/** Cuts cliffs and shores to the pixel. Returns the height of every pixel, in pixels. */
function cut(T) {
  const { w, h, height, water } = T, W = w * PX, H = h * PX, out = new Int16Array(W * H), wet = new Uint8Array(W * H), calm = new Float32Array(w * h).fill(1), H2 = height.slice();
  const quiet = (r, pad) => { for (let z = Math.floor(r.z0 - pad); z < r.z1 + pad; z++) for (let x = Math.floor(r.x0 - pad); x < r.x1 + pad; x++) if (x >= 0 && z >= 0 && x < w && z < h) calm[z * w + x] = 0; };
  for (const r of T.ramps) { quiet(r, 1); for (let z = Math.floor(r.z0); z < r.z1; z++) for (let x = Math.floor(r.x0); x < r.x1; x++) if (x >= 0 && z >= 0 && x < w && z < h) H2[z * w + x] = r.low; }
  for (const r of T.bridges) quiet(r, .5);
  if (T.map.inside) calm.fill(0);
  const n1 = noiseTable(32, 11), n2 = noiseTable(32, 12), n3 = noiseTable(8, 13), n4 = noiseTable(8, 14), v = [0, 0, 0, 0], g = [0, 0, 0, 0], plain = T.plain = plainCells(T, H2);
  for (let c = 0; c < plain.length; c++) if (plain[c]) { const X = c % w * PX, Z = (c / w | 0) * PX, y = H2[c] * PX; for (let j = 0; j < PX; j++) out.fill(y, (Z + j) * W + X, (Z + j) * W + X + PX); }
  for (let pz = 0; pz < H; pz++) for (let px = 0; px < W; px++) { if (plain[(pz / PX | 0) * w + (px / PX | 0)]) { px += PX - 1 - px % PX; continue; }
    const bx = (px + .5) / PX - .5, bz = (pz + .5) / PX - .5, x0 = Math.floor(bx), z0 = Math.floor(bz);
    // Far from any border nothing has to be worked out.
    let same = true; const c0 = Math.max(0, Math.min(h - 1, z0)) * w + Math.max(0, Math.min(w - 1, x0)), a0 = H2[c0], w0 = water[c0];
    for (let j = -1; j < 3 && same; j++) for (let i = -1; i < 3; i++) { const c = Math.max(0, Math.min(h - 1, z0 + j)) * w + Math.max(0, Math.min(w - 1, x0 + i)); if (H2[c] !== a0 || water[c] !== w0) { same = false; break; } }
    const at = pz * W + px; if (same) { out[at] = a0 * PX - w0 * WATER_DROP; wet[at] = w0; continue; }
    const cl = (x, z) => calm[Math.max(0, Math.min(h - 1, z)) * w + Math.max(0, Math.min(w - 1, x))], fx = bx - x0, fz = bz - z0, k = (cl(x0, z0) * (1 - fx) + cl(x0 + 1, z0) * fx) * (1 - fz) + (cl(x0, z0 + 1) * (1 - fx) + cl(x0 + 1, z0 + 1) * fx) * fz;
    const qx = bx + k * (noiseAt(n1, px, pz) * .24 + noiseAt(n3, px, pz) * .09), qz = bz + k * (noiseAt(n2, px, pz) * .24 + noiseAt(n4, px, pz) * .09), X = Math.floor(qx), Z = Math.floor(qz), a = qx - X, b = qz - Z; g[0] = (1 - a) * (1 - b); g[1] = a * (1 - b); g[2] = (1 - a) * b; g[3] = a * b; let wc = 0, best = 0, wh = -1;
    for (let n = 0; n < 4; n++) { const c = Math.max(0, Math.min(h - 1, Z + (n >> 1))) * w + Math.max(0, Math.min(w - 1, X + (n & 1))); v[n] = H2[c]; if (water[c]) { wc += g[n]; if (g[n] > wh) { wh = g[n]; best = H2[c]; } } }
    let level = 0; for (let n = 0; n < 4; n++) { let cov = 0; for (let m = 0; m < 4; m++) if (v[m] >= v[n]) cov += g[m]; if (cov >= .5 && v[n] > level) level = v[n]; }
    for (const r of T.ramps) if (inRect(r, bx + .5, bz + .5)) level = r.low;
    const s = wc > .5 ? 1 : 0; if (s && best < level) level = best; out[at] = level * PX - s * WATER_DROP; wet[at] = s;
  }
  return { W, H, top: out, wet };
}

/** Our own ground painter, for materials without a painter of their own. Materials meet in soft, uneven lines, and the taller one hangs over. */
const RANK = { deepwater: 0, water: 0, mud: 1, sand: 2, earth: 3, path: 4, soil: 4, floor: 5, stone: 5, cobble: 5, paving: 5, plaza: 5, moss: 7, grass: 8, meadow: 9, tallgrass: 9 };
export function paintGroundSimply({ w, h, at, seed = 1 }, mats) {
  const W = w * PX, H = h * PX, out = new Uint8ClampedArray(W * H * 4), names = [], id = new Uint8Array(w * h), src = [], ids = new Uint8Array(W * H), n1 = noiseTable(32, 21 + seed), n2 = noiseTable(32, 22 + seed), n3 = noiseTable(8, 23), n4 = noiseTable(8, 24), n5 = noiseTable(4, 25);
  for (let z = 0; z < h; z++) for (let x = 0; x < w; x++) { let m = at(x, z) || 'grass'; if (!mats[m]) m = mats.grass ? 'grass' : Object.keys(mats)[0]; let k = names.indexOf(m); if (k < 0) { k = names.push(m) - 1; src.push(readPixels(mats[m].top)); } id[z * w + x] = k; }
  const rank = names.map(n => RANK[n] ?? 6), g = [0, 0, 0, 0], c = [0, 0, 0, 0];
  for (let pz = 0; pz < H; pz++) for (let px = 0; px < W; px++) {
    const qx = (px + .5) / PX - .5 + noiseAt(n1, px, pz) * .3 + noiseAt(n3, px, pz) * .12 + noiseAt(n5, px, pz) * .05, qz = (pz + .5) / PX - .5 + noiseAt(n2, px, pz) * .3 + noiseAt(n4, px, pz) * .12, X = Math.floor(qx), Z = Math.floor(qz), a = qx - X, b = qz - Z; g[0] = (1 - a) * (1 - b); g[1] = a * (1 - b); g[2] = (1 - a) * b; g[3] = a * b;
    for (let n = 0; n < 4; n++) c[n] = id[Math.max(0, Math.min(h - 1, Z + (n >> 1))) * w + Math.max(0, Math.min(w - 1, X + (n & 1)))];
    let win = c[0], top = -1; for (let n = 0; n < 4; n++) { let s = 0; for (let m = 0; m < 4; m++) if (c[m] === c[n]) s += g[m]; if (s > top) { top = s; win = c[n]; } }
    ids[pz * W + px] = win;
  }
  for (let pz = 0; pz < H; pz++) for (let px = 0; px < W; px++) {
    const i = pz * W + px, m = ids[i], s = src[m], o = (((pz % s.h) * s.w) + px % s.w) * 4, r = rank[m]; let k = 1;
    const other = (dx, dz) => { const X = px + dx, Z = pz + dz; return X < 0 || Z < 0 || X >= W || Z >= H ? m : ids[Z * W + X]; };
    if (r >= 7) { if (rank[other(0, 1)] < 7) k = .62; else if (rank[other(1, 0)] < 7 || rank[other(-1, 0)] < 7) k = .8; else if (rank[other(0, 2)] < 7) k = 1.12; else if (rank[other(0, -1)] < 7) k = 1.1; }
    else if (rank[other(0, -1)] >= 7) k = .66; else if (rank[other(0, -2)] >= 7 || rank[other(-1, 0)] >= 7) k = .82; else if (rank[other(0, -3)] > r && (px + pz & 1)) k = .9; else if (other(0, -1) !== m) k = .86;
    out[i * 4] = s.data[o] * k; out[i * 4 + 1] = s.data[o + 1] * k; out[i * 4 + 2] = s.data[o + 2] * (k < 1 ? k * .85 + .15 : k); out[i * 4 + 3] = 255;
  }
  return { data: out, w: W, h: H };
}

/** Builds the ground's meshes. `scenes.world` is what is seen, `scenes.shade` what throws shadows. */
export function buildTerrain(T, shared, mats, paintGround, thicketCells) {
  const { w, h, map } = T, { W, H, top, wet } = cut(T);
  // The nearest land's material goes under the water's edge, so a shore is grass to the last pixel.
  const name = m => m === 'woods' && mats.forest ? 'forest' : m, at = (x, z) => { if (x < 0 || z < 0 || x >= w || z >= h) return null; if (!T.water[z * w + x]) return name(T.mat[z * w + x]); for (let r = 1; r < 4; r++) for (let j = -r; j <= r; j++) for (let i = -r; i <= r; i++) { const X = x + i, Z = z + j; if (X >= 0 && Z >= 0 && X < w && Z < h && !T.water[Z * w + X]) return name(T.mat[Z * w + X]); } return 'sand'; };
  let ground; if (paintGround) { const c = paintGround({ w, h, at, seed: map.seed ?? 1 }); ground = readPixels(c); if (ground.w !== W || ground.h !== H) ground = null; } if (!ground) ground = paintGroundSimply({ w, h, at, seed: 1 }, mats);
  const src = ground.data, data = new Uint8Array(W * H * 4), nb = noiseTable(8, 31); data.set(src);
  const T0 = (x, z) => top[Math.max(0, Math.min(H - 1, z)) * W + Math.max(0, Math.min(W - 1, x))];
  const scale = (o, k, blue = 0) => { data[o] = Math.min(255, data[o] * k); data[o + 1] = Math.min(255, data[o + 1] * k); data[o + 2] = Math.min(255, data[o + 2] * (k + blue)); };
  // Distance to the shore for every water pixel, up to 60.
  const river = T.water.includes(1), span = []; for (let z = 0; z < h; z++) { let a = w, b = -1; for (let j = -3; j < 4; j++) { const Z = z + j; if (Z < 0 || Z >= h) continue; for (let x = 0; x < w; x++) if (T.water[Z * w + x]) { a = Math.min(a, x); b = Math.max(b, x); } } span.push([Math.max(0, a - 3) * PX, Math.min(w, b + 4) * PX]); } const from = z => span[z / PX | 0][0], to = z => span[z / PX | 0][1];
  const far = new Uint8Array(W * H); if (river) for (let i = 0; i < far.length; i++) far[i] = wet[i] ? 60 : 0;
  if (river) for (let z = 0; z < H; z++) for (let x = from(z), e = to(z); x < e; x++) { const i = z * W + x; if (far[i]) far[i] = Math.min(far[i], x ? far[i - 1] + 1 : 60, z ? far[i - W] + 1 : 60, x && z ? far[i - W - 1] + 1.4 : 60); } if (river) for (let z = H - 1; z >= 0; z--) for (let x = to(z) - 1, e = from(z); x >= e; x--) { const i = z * W + x; if (far[i]) far[i] = Math.min(far[i], x < W - 1 ? far[i + 1] + 1 : 60, z < H - 1 ? far[i + W] + 1 : 60, x < W - 1 && z < H - 1 ? far[i + W + 1] + 1.4 : 60); }
  const dry = new Uint8Array(W * H).fill(9); if (river) for (let i = 0; i < dry.length; i++) if (wet[i]) dry[i] = 0; if (river) for (let z = 0; z < H; z++) for (let x = from(z), e = to(z); x < e; x++) { const i = z * W + x; dry[i] = Math.min(dry[i], x ? dry[i - 1] + 1 : 9, z ? dry[i - W] + 1 : 9); } if (river) for (let z = H - 1; z >= 0; z--) for (let x = to(z) - 1, e = from(z); x >= e; x--) { const i = z * W + x; dry[i] = Math.min(dry[i], x < W - 1 ? dry[i + 1] + 1 : 9, z < H - 1 ? dry[i + W] + 1 : 9); }
  // Old paving: warmer here and there, mossy where it meets the grass, worn pale down the middle where feet have gone.
  const stony = m => m === 'cobble' || m === 'stone', edge = new Uint8Array(w * h).fill(9); for (let z = 0; z < h; z++) for (let x = 0; x < w; x++) if (!stony(T.mat[z * w + x])) edge[z * w + x] = 0; for (let k = 0; k < 6; k++) for (let z = 0; z < h; z++) for (let x = 0; x < w; x++) { const i = z * w + x; if (edge[i]) edge[i] = Math.min(edge[i], 1 + Math.min(x ? edge[i - 1] : 9, z ? edge[i - w] : 9, x < w - 1 ? edge[i + 1] : 9, z < h - 1 ? edge[i + w] : 9)); }
  const nw = noiseTable(64, 41), nm = noiseTable(16, 42), deep = (x, z) => { const X = x / PX - .5, Z = z / PX - .5, a = Math.floor(X), b = Math.floor(Z), u = X - a, v = Z - b, E = (i, j) => edge[Math.max(0, Math.min(h - 1, j)) * w + Math.max(0, Math.min(w - 1, i))]; return (E(a, b) * (1 - u) + E(a + 1, b) * u) * (1 - v) + (E(a, b + 1) * (1 - u) + E(a + 1, b + 1) * u) * v; };
  for (let c = 0; c < w * h; c++) if (edge[c]) for (let z = (c / w | 0) * PX, z1 = z + PX; z < z1; z++) for (let x = c % w * PX, x1 = x + PX; x < x1; x++) { const o = (z * W + x) * 4, R = data[o], G = data[o + 1], B = data[o + 2]; if (Math.abs(R - G) > 34 || G > R + 8) continue; const d = deep(x, z), n = noiseAt(nw, x, z), m = noiseAt(nm, x, z), joint = R + G + B < 400;
    if (d < 1.15 + m * .8 && (joint || hash(x >> 1, z >> 1, 5) < .1)) { data[o] = R * .62 + 12; data[o + 1] = G * .78 + 26; data[o + 2] = B * .52 + 10; continue; } const worn = Math.max(0, Math.min(1, (d - 2.1 + n * 1.3) * .8)), k = 1 + (Math.round(worn * 3) / 3) * .09, warm = Math.round((n * .5 + .5) * 3) / 3 * .06 + .035; data[o] = Math.min(255, R * (k + warm * .6)); data[o + 1] = Math.min(255, G * k); data[o + 2] = B * (k - warm * 1.2); }
  const nearThicket = new Uint8Array(w * h); if (thicketCells) for (const c of thicketCells) for (let j = -1; j < 2; j++) for (let i = -1; i < 2; i++) { const X = c % w + i, Z = (c / w | 0) + j; if (X >= 0 && Z >= 0 && X < w && Z < h) nearThicket[Z * w + X] = 1; }
  const SAND = [[241, 217, 162], [220, 181, 120], [189, 139, 87]], ns = noiseTable(16, 33);
  for (let z = 0; z < H; z++) for (let x = 0; x < W; x++) {
    const cell = (z / PX | 0) * w + (x / PX | 0); if (T.plain[cell] && !(thicketCells && nearThicket[cell]) && !map.inside) { const code = top[z * W + x] / PX * 2 + 1; for (const e = x + PX; x < e; x++) data[(z * W + x) * 4 + 3] = code; x--; continue; }
    const i = z * W + x, o = i * 4, t = top[i]; if (dry[i] > 0 && dry[i] < 8) { const reach = 3.4 + noiseAt(ns, x, z) * 3.6; if (dry[i] <= reach) { const c = SAND[dry[i] > reach - 1 ? 2 : hash(x >> 1, z, 3) < .12 ? 0 : 1]; data[o] = c[0]; data[o + 1] = c[1]; data[o + 2] = c[2]; } }
    if (wet[i]) { data[o] = far[i]; let n = 0; while (n < 40 && z - n - 1 >= 0 && wet[i - W * (n + 1)] && top[i - W * (n + 1)] === t) n++; const fall = n < 40 && z - n - 1 >= 0 && wet[i - W * (n + 1)] && top[i - W * (n + 1)] > t; data[o + 1] = n; data[o + 2] = fall ? 255 : T.mat[Math.floor(z / PX) * w + Math.floor(x / PX)] === 'deepwater' ? 128 : 0; }
    else {
      const s = T0(x, z + 1), l = T0(x - 1, z), r = T0(x + 1, z), n = T0(x, z - 1), cliff = 10;
      if (t - s >= WATER_DROP) scale(o, 1.16); else if (t - l >= cliff || t - n >= cliff) scale(o, 1.2); else if (t - r >= cliff) scale(o, .72, .1);
      else if (T0(x, z - 1) - t >= cliff || T0(x, z - 2) - t >= cliff) scale(o, .55, .12); else if (T0(x, z - 4 - (nb[(z & 511) * 512 + (x & 511)] * 2 | 0)) - t >= cliff) scale(o, .74, .1); else if (T0(x - 1, z) - t >= cliff || T0(x + 1, z) - t >= cliff) scale(o, .6, .1); else if (T0(x - 2, z) - t >= cliff || T0(x + 2, z) - t >= cliff) scale(o, .8, .08);
      // A band of lighter turf just behind a cliff's lip gives it a rounded shoulder.
      else if (t - T0(x, z + 2) >= cliff || (t - T0(x, z + 4) >= cliff && (x + z & 1))) scale(o, 1.08);
      if (thicketCells) { const c = Math.floor((z + noiseAt(nb, z, x) * 3) / PX) * w + Math.floor((x + noiseAt(nb, x, z) * 3) / PX); if (thicketCells.has(c)) scale(o, .62, .1); }
    }
    data[o + 3] = Math.round(t / PX) * 2 + wet[i] + 1; if (map.inside) { const wallAt = (X, Z) => X < 0 || Z < 0 || X >= W || Z >= H || T.mat[Math.floor(Z / PX) * w + Math.floor(X / PX)] === 'wall'; if (wallAt(x, z)) { // outside the room is nothing, but its walls show their cut edge
        const near = !wallAt(x - 5, z) || !wallAt(x + 5, z) || !wallAt(x, z - 5) || !wallAt(x - 5, z - 5) || !wallAt(x + 5, z - 5), line = !wallAt(x - 1, z) || !wallAt(x + 1, z) || !wallAt(x, z - 1); if (near) { const k = line ? [91, 48, 50] : [135, 74, 56]; data[o] = k[0]; data[o + 1] = k[1]; data[o + 2] = k[2]; } else data[o + 3] = 0; }
      else { const up = wallAt(x, z - 1) || wallAt(x, z - 2) || wallAt(x, z - 3), side = wallAt(x - 1, z) || wallAt(x + 1, z) || wallAt(x - 2, z); if (up) scale(o, .62, .08); else if (side || wallAt(x, z - 5)) scale(o, .8, .05); } }
  }
  const tex = pixels(data, W, H), size = { value: new THREE.Vector2(w, h) }, U = { ground: { value: tex }, size };
  // Flat tops: one strip for each run of cells that shows a level.
  const strips = (want) => { const p = [], ix = []; for (let z = 0; z < h; z++) { const has = []; for (let x = 0; x < w; x++) { const s = new Set(); if (T.plain[z * w + x]) { if (!want) s.add(T.height[z * w + x] * PX); has.push(s); continue; } for (let j = 0; j < PX; j++) for (let i = 0; i < PX; i++) { const k = (z * PX + j) * W + x * PX + i; if (wet[k] === want) s.add(top[k]); } has.push(s); } const all = new Set(has.flatMap(s => [...s])); for (const y of all) for (let x = 0; x < w; x++) if (has[x].has(y)) { let e = x + 1; while (e < w && has[e].has(y)) e++; const b = p.length / 3, Y = y / PX; p.push(x, Y, z, e, Y, z, e, Y, z + 1, x, Y, z + 1); ix.push(b, b + 2, b + 1, b, b + 3, b + 2); x = e; } } const g = new THREE.BufferGeometry(); g.setAttribute('position', new THREE.Float32BufferAttribute(p, 3)); g.setIndex(ix); return g; };
  const flat = strips(0), pond = strips(1);
  const topVert = VERT + `in vec3 position; out vec3 P; void main(){ P=position; gl_Position=projectionMatrix*viewMatrix*vec4(P,1.); }`, code = `uniform sampler2D ground; uniform vec2 size; in vec3 P; vec4 here(){ ivec2 q=clamp(ivec2(floor(P.xz*24.)),ivec2(0),ivec2(size*24.)-1); return texelFetch(ground,q,0); } bool other(vec4 c,float wet){ float a=floor(c.a*255.+.5)-1.; return abs(a-(floor(P.y+.5)*2.+wet))>.5; }`;
  const topMat = material(shared, { uniforms: U, vert: topVert, frag: FRAG + code + `void main(){ vec4 c=here(); if(other(c,0.)) discard; solid(c.rgb,0.,vec3(0,1,0)); }` });
  const topShade = material(shared, { uniforms: U, vert: topVert, frag: SHADOW_FRAG + code + `void main(){ if(other(here(),0.)) discard; o=vec4(1); }`, side: THREE.DoubleSide });
  // Cliff faces follow the cut line, column by column.
  const wp = [], wn = [], wt = [], wi = [], sp = [], si = [], fp = [], fi = [];
  const lean = (x, z, t, s) => { const find = X => { if (X < 0 || X >= W) return z; for (let d = 0; d < 9; d++) for (const q of [z - d, z + d]) if (q > 0 && q < H && top[(q - 1) * W + X] >= t && top[q * W + X] < t) return q; return z + 9; }; return (find(x + 3) - find(x - 3)) / 6; };
  for (let z = 1; z < H; z++) for (let x = 0; x < W; x++) { if (T.plain[(z / PX | 0) * w + (x / PX | 0)]) { x += PX - 1 - x % PX; continue; }
    const t = top[(z - 1) * W + x], b = top[z * W + x]; if (t <= b) continue; const s = lean(x, z, t), run = wet[(z - 1) * W + x] && t - b > 9; let e = x + 1; while (e < W && e - x < 24 && (wet[(z - 1) * W + e] && t - b > 9) == run && top[(z - 1) * W + e] === t && top[z * W + e] === b && Math.abs(lean(e, z, t) - s) < .12) e++;
    if (run) { const n = fp.length / 4; for (const [X, Y] of [[x, t], [e, t], [e, b], [x, b]]) fp.push(X / PX, Y / PX, z / PX, t / PX); fi.push(n, n + 2, n + 1, n, n + 3, n + 2); x = e - 1; continue; }
    const n = wp.length / 3, L = Math.hypot(s, 1), nx = -s / L, nz = 1 / L; wp.push(x / PX, t / PX, z / PX, e / PX, t / PX, z / PX, e / PX, b / PX, z / PX, x / PX, b / PX, z / PX); for (let k = 0; k < 4; k++) { wn.push(nx, 0, nz); wt.push(t / PX, (t - b) / PX); } wi.push(n, n + 2, n + 1, n, n + 3, n + 2); x = e - 1;
  }
  for (let x = 1; x < W; x++) for (let z = 0; z < H; z++) { const a = top[z * W + x - 1], b = top[z * W + x]; if (Math.abs(a - b) < 10) continue; let e = z + 1; while (e < H && top[e * W + x - 1] === a && top[e * W + x] === b) e++; const n = sp.length / 3, X = x / PX, hi = Math.max(a, b) / PX, lo = Math.min(a, b) / PX; sp.push(X, hi, z / PX, X, hi, e / PX, X, lo, e / PX, X, lo, z / PX); si.push(n, n + 1, n + 2, n, n + 2, n + 3); z = e - 1; }
  const wall = new THREE.BufferGeometry(); wall.setAttribute('position', new THREE.Float32BufferAttribute(wp, 3)); wall.setAttribute('normal', new THREE.Float32BufferAttribute(wn, 3)); wall.setAttribute('face', new THREE.Float32BufferAttribute(wt, 2)); wall.setIndex(wi);
  const sides = new THREE.BufferGeometry(); sides.setAttribute('position', new THREE.Float32BufferAttribute(sp, 3)); sides.setIndex(si);
  const cliff = mats['cliff-' + (map.cliff || 'earth')] || mats.cliff || Object.values(mats).find(m => m.side) || {}, sideTex = texOf(cliff.side || cliff.top || Object.values(mats)[0].top), edgeTex = mats.grass?.edge ? texOf(mats.grass.edge) : null;
  const wallMat = material(shared, {
    uniforms: { ...U, side: { value: sideTex }, edge: { value: edgeTex || sideTex }, hasEdge: { value: edgeTex ? 1 : 0 } },
    vert: VERT + `in vec3 position, normal; in vec2 face; out vec3 P; out vec3 N; out vec2 F; void main(){ P=position; N=normal; F=face; gl_Position=projectionMatrix*viewMatrix*vec4(P,1.); }`,
    frag: FRAG + `uniform sampler2D side, edge, ground; uniform float hasEdge; in vec3 P; in vec3 N; in vec2 F; void main(){ float v=F.x-P.y, foot=F.y-v; vec3 c; 
      if(F.y<.3){ c=v*24.<1.?vec3(.86,.71,.47):v*24.<3.?vec3(.74,.55,.34):vec3(.43,.36,.34); solid(c,0.,normalize(N)); return; }
      c=texture(side,vec2(P.x*.25,1.-fract(v*.25))).rgb; float px=foot*24.; if(px<2.) c*=.6; else if(px<5.&&mod(floor(P.x*24.)+floor(px),2.)<1.) c*=.8;
      if(hasEdge>.5&&v<.5){ vec4 e=texture(edge,vec2(P.x*.25,1.-v*2.)); if(e.a>.5){ solid(e.rgb,0.,normalize(vec3(0,1,.6))); return; } if(v*24.>1.){ vec4 u=texture(edge,vec2(P.x*.25,1.-(v-1.5/24.)*2.)); if(u.a>.5) c*=.55; } }
      solid(c,0.,normalize(N)); }`,
  });
  const wallShade = material(shared, { vert: VERT + `in vec3 position; void main(){ gl_Position=projectionMatrix*viewMatrix*vec4(position,1.); }`, frag: SHADOW_FRAG + `void main(){ o=vec4(1); }`, side: THREE.DoubleSide });
  // Grassy ramps, drawn with the ground's own paint, unrolled so its pixels stay whole.
  const rp = [], rn = [], ro = [], ri = []; for (const r of T.ramps) if (/^(slope|ramp)/.test(r.prop.kind) && r.high > r.low) { const n = rp.length / 3, { x0, x1, z0, z1, low: a, high: b } = r, y = r.up === 'n' ? [b, b, a, a] : r.up === 's' ? [a, a, b, b] : r.up === 'w' ? [b, a, a, b] : [a, b, b, a]; rp.push(x0, y[0], z0, x1, y[1], z0, x1, y[2], z1, x0, y[3], z1); const nn = new THREE.Vector3(r.up === 'e' ? -(b - a) / (x1 - x0) : r.up === 'w' ? (b - a) / (x1 - x0) : 0, 1, r.up === 'n' ? (b - a) / (z1 - z0) : r.up === 's' ? -(b - a) / (z1 - z0) : 0).normalize(); for (let k = 0; k < 4; k++) { rn.push(nn.x, nn.y, nn.z); ro.push(a); } ri.push(n, n + 2, n + 1, n, n + 3, n + 2); }
  const meshes = [new THREE.Mesh(flat, topMat), new THREE.Mesh(wall, wallMat)], shades = [new THREE.Mesh(flat, topShade), new THREE.Mesh(wall, wallShade), new THREE.Mesh(sides, wallShade)];
  if (rp.length) { const g = new THREE.BufferGeometry(); g.setAttribute('position', new THREE.Float32BufferAttribute(rp, 3)); g.setAttribute('normal', new THREE.Float32BufferAttribute(rn, 3)); g.setAttribute('low', new THREE.Float32BufferAttribute(ro, 1)); g.setIndex(ri); const m = material(shared, { uniforms: U, vert: VERT + `in vec3 position, normal; in float low; out vec3 P, N; out float L; void main(){ P=position; N=normal; L=low; gl_Position=projectionMatrix*viewMatrix*vec4(P,1.); }`, frag: FRAG + `uniform sampler2D ground; uniform vec2 size; in vec3 P, N; in float L; void main(){ ivec2 q=clamp(ivec2(floor(vec2(P.x,P.z-(P.y-L))*24.)),ivec2(0),ivec2(size*24.)-1); vec4 c=texelFetch(ground,ivec2(floor(P.xz*24.)),0); solid(c.rgb,0.,normalize(N)); }` }); meshes.push(new THREE.Mesh(g, m)); shades.push(new THREE.Mesh(g, wallShade)); }
  if (fp.length) { // where a river goes over an edge it falls: streaks that run down in whole pixels
    const g = new THREE.BufferGeometry(), a = new THREE.InterleavedBuffer(new Float32Array(fp), 4); g.setAttribute('position', new THREE.InterleavedBufferAttribute(a, 3, 0)); g.setAttribute('high', new THREE.InterleavedBufferAttribute(a, 1, 3)); g.setIndex(fi);
    const m = material(shared, { vert: VERT + `in vec3 position; in float high; out vec3 P; out float T; void main(){ P=position; T=high; gl_Position=projectionMatrix*viewMatrix*vec4(P,1.); }`, frag: FRAG + `uniform float time; in vec3 P; in float T; float h(float x){ return fract(sin(x*127.1)*43758.5453); } void main(){ float x=floor(P.x*24.), v=floor((T-P.y)*24.), c=floor(x/2.), s=h(c), r=h(c+91.), t=floor(time*12.); float run=fract((v+s*60.-t*(1.6+r))/(14.+s*16.)), wide=h(floor(x/5.)+7.); vec3 k=wide<.3?vec3(.161,.322,.541):wide<.72?vec3(.208,.502,.690):vec3(.31,.702,.8); if(run>.86) k=vec3(.827,.961,.918); else if(run>.66) k=vec3(.561,.863,.863); else if(run<.12) k=vec3(.161,.322,.541); if(v<2.) k=vec3(.827,.961,.918); solid(k,.0,normalize(vec3(0.,.8,1.))); }` }); meshes.push(new THREE.Mesh(g, m)); shades.push(new THREE.Mesh(g, wallShade)); }
  if (map.inside) { const p = [], u = [], ix = []; for (let z = 1; z < h; z++) for (let x = 0; x < w; x++) if (T.mat[(z - 1) * w + x] === 'wall' && T.mat[z * w + x] !== 'wall') { const n = p.length / 3, y = T.height[z * w + x]; p.push(x, y + 2, z, x + 1, y + 2, z, x + 1, y, z, x, y, z); u.push(x / 4, 1, (x + 1) / 4, 1, (x + 1) / 4, 0, x / 4, 0); ix.push(n, n + 2, n + 1, n, n + 3, n + 2); }
    const g = new THREE.BufferGeometry(); g.setAttribute('position', new THREE.Float32BufferAttribute(p, 3)); g.setAttribute('uv', new THREE.Float32BufferAttribute(u, 2)); g.setIndex(ix); const m = material(shared, { uniforms: { pic: { value: texOf(roomWall()) } }, vert: VERT + `in vec3 position; in vec2 uv; out vec2 V; void main(){ V=uv; gl_Position=projectionMatrix*viewMatrix*vec4(position,1.); }`, frag: FRAG + `uniform sampler2D pic; in vec2 V; void main(){ solid(texture(pic,V).rgb,0.,normalize(vec3(0,.35,1))); }` }); meshes.push(new THREE.Mesh(g, m)); }
  for (const m of [...meshes, ...shades]) { m.frustumCulled = false; m.matrixAutoUpdate = false; }
  return { meshes, shades, pond, uniforms: U, tex, dispose() { tex.dispose(); for (const m of [...meshes, ...shades]) { m.geometry.dispose(); m.material.dispose(); } pond.dispose(); } };
}
/** The back wall of a room: plaster between beams over a panelled foot, 4 units wide and 2 high. Drawn here, in the palette. */
function roomWall() {
  const c = document.createElement('canvas'); c.width = 96; c.height = 48; const g = c.getContext('2d'), r = (x, y, w, h, k) => { g.fillStyle = k; g.fillRect(x, y, w, h); };
  r(0, 0, 96, 48, '#dcd3b8'); for (let i = 0; i < 60; i++) r(hash(i, 1, 9) * 94 | 0, 6 + hash(i, 2, 9) * 24 | 0, 2 + hash(i, 3, 9) * 4 | 0, 1, hash(i, 4, 9) < .5 ? '#f6f0dc' : '#b9b09f'); r(0, 5, 96, 2, '#b9b09f');
  r(0, 0, 96, 5, '#874a38'); r(0, 0, 96, 1, '#b56f45'); r(0, 4, 96, 1, '#5b3032'); for (const x of [0, 48]) { r(x, 5, 5, 27, '#874a38'); r(x, 5, 1, 27, '#b56f45'); r(x + 4, 5, 1, 27, '#5b3032'); r(x + 5, 7, 1, 25, '#928b8c'); }
  r(0, 31, 96, 17, '#874a38'); r(0, 31, 96, 1, '#dcb578'); r(0, 32, 96, 1, '#b56f45'); r(0, 33, 96, 1, '#5b3032'); for (let x = 0; x < 96; x += 12) { r(x, 34, 1, 14, '#5b3032'); r(x + 1, 34, 1, 14, '#b56f45'); r(x + 5, 37 + (x % 5), 1, 4, '#5b3032'); } r(0, 45, 96, 3, '#5b3032'); r(0, 45, 96, 1, '#874a38'); return c;
}
function texOf(s) { const t = s.isTexture ? s : new THREE.CanvasTexture(s); t.flipY = !t.isDataTexture; return crisp(t, THREE.RepeatWrapping); }
