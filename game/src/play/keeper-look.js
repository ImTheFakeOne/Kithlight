// The Keeper you made. A look is { body, hair, beard, outfit, colours: { skin, hair, beard, eyes, main, trim, leather, metal } }; from it this puts the layers of docs/KEEPER.md together
// frame by frame at the head points, with each zone's exact colours swapped, and gives single frames (for the page, at once) or one finished sheet (for the engine).
//   const k = createKeeper({ atlas, pal, base }); await k.need(look); k.figure(look, 'walk', 'se', 2) -> { canvas, x, y }; await k.sheet(look) -> { canvas, def }; k.face(look, 'glad') -> canvas
// Everything above createKeeper is plain data and works without a page: saves use it.
export const ZONES = ["skin", "hair", "beard", "eyes", "main", "trim", "leather", "metal"], BODIES = ["m1", "m2", "m3", "f1", "f2", "f3"], MANY = 10;
/** beard: null follows the hair. */
export const LOOK = { body: "m2", hair: 3, beard: 0, outfit: 1, colours: { skin: "fair", hair: "chestnut", beard: null, eyes: "brown", main: "lake", trim: "ash", leather: "saddle", metal: "steel" } };
// A Keeper of the first page: { body: 0 | 1, hair: "bob", skin, hue, coat }. Its colours kept their names.
const OLD_HAIR = { crop: 1, tousled: 3, braid: 5, tail: 6, curls: 7, bob: 10 }, isObject = x => x !== null && typeof x === "object" && !Array.isArray(x), number = (v, or) => Number.isInteger(v) && v >= 0 && v <= 99 ? v : or, word = (v, or) => typeof v === "string" && /^[\w-]{1,24}$/.test(v) ? v : or;
/** Any look, old, new or broken, as a whole new one. What it asks for may still not exist: createKeeper's fit() sees to that when it draws, and the save keeps the wish. */
export function mendLook(raw) {
  const l = isObject(raw) ? raw : {}, c = isObject(l.colours) ? l.colours : {}, D = LOOK.colours, old = !isObject(l.colours) && !BODIES.includes(l.body); if (old) { c.skin = l.skin; c.hair = l.hue; c.main = l.coat; }
  const colours = Object.fromEntries(ZONES.map(z => [z, word(c[z], D[z])])), body = BODIES.includes(l.body) ? l.body : l.body === 1 ? "f2" : LOOK.body; return { body, hair: typeof l.hair === "string" && Object.hasOwn(OLD_HAIR, l.hair) ? OLD_HAIR[l.hair] : number(l.hair, LOOK.hair), beard: number(l.beard, 0), outfit: number(l.outfit, 1) || 1, colours };
}
export const lookId = l => [l.body, l.hair, l.beard, l.outfit, ...ZONES.map(z => l.colours[z] ?? "")].join(".");
export const sexOf = l => l.body[0];
/** What there is to choose from when nobody has looked at the sheets. */
export const ALL = { bodies: BODIES, hair: Array.from({ length: MANY + 1 }, (_, i) => i), beard: Array.from({ length: MANY + 1 }, (_, i) => i), outfit: Array.from({ length: MANY }, (_, i) => i + 1), colours: Object.fromEntries(ZONES.map(z => [z, [LOOK.colours[z] ?? LOOK.colours.hair]])) };
const ODD = new Set(["sea", "violet", "rose", "moss"]);
/** Somebody new. random() gives 0..1. Women begin without a beard, and hair is mostly a colour that grows. */
export function anyLook(random, have = ALL) {
  const any = l => l[Math.floor(random() * l.length)], hairs = have.colours.hair, grown = hairs.filter(h => !ODD.has(h)), body = any(have.bodies), full = have.hair.filter(h => h > 0), beards = have.beard.filter(b => b > 0), main = any(have.colours.main), others = have.colours.trim.filter(c => c !== main), outfit = any(have.outfits?.(body) ?? have.outfit), own = random() < .5 ? have.own?.[outfit] : null;
  return { body, hair: random() < .05 || !full.length ? 0 : any(full), beard: body[0] === "m" && beards.length && random() < .6 ? any(beards) : 0, outfit, colours: { skin: any(have.colours.skin), hair: any(random() < .15 || !grown.length ? hairs : grown), beard: null, eyes: any(have.colours.eyes), main, trim: any(others.length ? others : have.colours.trim), leather: any(have.colours.leather), metal: any(have.colours.metal), ...own } };
}

const STEPS = 9, OWN = 1 + ZONES.length * STEPS, FACES = { s: 0, se: 1, e: 2, ne: 3, n: 4, nw: 3, w: 2, sw: 1 }, WEST = new Set(["nw", "w", "sw"]), MOVING = new Set(["walk", "run", "throw"]);
const rgba = c => (255 << 24 | parseInt(c.slice(5, 7), 16) << 16 | parseInt(c.slice(3, 5), 16) << 8 | parseInt(c.slice(1, 3), 16)) >>> 0; // as a page keeps a pixel in memory
/** The outline that belongs to a ramp: its darkest step, darker still. */
const darker = c => { const v = rgba(c); return (255 << 24 | (v >> 16 & 255) * .56 << 16 | (v >> 8 & 255) * .56 << 8 | (v & 255) * .56) >>> 0; };
const makeCanvas = (w, h) => { const c = document.createElement("canvas"); c.width = Math.max(1, w); c.height = Math.max(1, h); return c; };
/** A cache that forgets what was not asked for longest. */
function shelf(most) { const m = new Map(); return { get(k) { const v = m.get(k); if (v !== undefined) { m.delete(k); m.set(k, v); } return v; }, put(k, v) { m.set(k, v); if (m.size > most) m.delete(m.keys().next().value); return v; }, clear: () => m.clear(), get size() { return m.size; } }; }
/** atlas: art/atlas.json. extra: the Keeper's own atlas, art/keeper/atlas.json; a sheet of the same name in the big one comes first. pal: art/keeper.json. */
export function createKeeper({ atlas, extra = null, pal, base = "" }) {
  const parts = { ...extra, ...Object.fromEntries(Object.entries(atlas).filter(([k]) => /^(portrait\/)?keeper/.test(k))) }, pictures = new Map(), frames = shelf(1600), figures = shelf(700), faces = shelf(260), luts = shelf(160), fixed = new Map(), scratch = makeCanvas(1, 1), pen = scratch.getContext("2d", { willReadFrequently: true });
  const zoneOf = new Map(); ZONES.forEach((z, i) => [...pal.base[z], ...(pal.line ? [pal.line[z]] : [])].forEach((c, j) => zoneOf.set(rgba(c), 1 + i * STEPS + j))); const sheetOf = n => parts[n] ?? null, bodyName = l => `keeper/${l.body}-${l.outfit}`, bit = (what, n, sex) => [`${what}-${n}-${sex}`, `${what}-${n}`].find(k => parts[k]) ?? null;

  // ---------- what there is ----------
  const bodies = BODIES.filter(b => ALL.outfit.some(n => parts[`keeper/${b}-${n}`])), both = (what, n) => ["m", "f"].every(s => !bodies.some(b => b[0] === s) || bit(`keeper/${what}`, n, s));
  const have = { bodies, hair: ALL.hair.filter(n => !n || both("hair", n)), beard: ALL.beard.filter(n => !n || both("beard", n)), outfits: b => ALL.outfit.filter(n => parts[`keeper/${b}-${n}`]), colours: Object.fromEntries(ZONES.map(z => [z, Object.keys(pal.options[z])])) }; have.own = pal.outfits ?? {}; have.outfit = ALL.outfit.filter(n => bodies.every(b => parts[`keeper/${b}-${n}`]));
  const near = (l, v) => l.includes(v) ? v : l[0];
  /** The same look, with only what is there. */
  function fit(raw) { const l = mendLook(raw), body = have.bodies.includes(l.body) ? l.body : have.bodies.find(b => b[0] === l.body[0]) ?? have.bodies[0] ?? l.body, c = {}; for (const z of ZONES) c[z] = z === "beard" && l.colours.beard === null ? null : near([LOOK.colours[z] ?? LOOK.colours.hair, ...have.colours[z]].filter(k => pal.options[z][k]), l.colours[z]); return { body, hair: near(have.hair, l.hair), beard: near(have.beard, l.beard), outfit: near(have.outfits(body), l.outfit) ?? 1, colours: c }; }

  // ---------- pictures ----------
  const load = src => { let p = pictures.get(src); if (!p) { const i = new Image(); p = { image: i, ok: false, bad: false }; p.ready = new Promise(r => { i.onload = () => { p.ok = true; r(p); }; i.onerror = () => { p.bad = true; console.warn("the Keeper: no " + src); r(p); }; }); i.src = base + src; pictures.set(src, p); } return p; };
  /** One frame of a sheet, as numbers: 0 nothing, then nine for each zone (its eight steps and its outline), from OWN on a colour of the sheet's own. */
  function cut(name, row, f) {
    const k = `${name}|${row}|${f}`; let c = frames.get(k); if (c !== undefined) return c; const d = sheetOf(name), p = load(d.image); if (!p.ok) return null; const w = d.w, h = d.h; if ((f + 1) * w > p.image.width || (row + 1) * h > p.image.height) return frames.put(k, null) && null; if (scratch.width < w || scratch.height < h) { scratch.width = Math.max(scratch.width, w); scratch.height = Math.max(scratch.height, h); }
    pen.clearRect(0, 0, w, h); pen.drawImage(p.image, f * w, row * h, w, h, 0, 0, w, h); const px = new Uint32Array(pen.getImageData(0, 0, w, h).data.buffer), ix = new Uint16Array(w * h); let own = fixed.get(d.image); if (!own) fixed.set(d.image, own = { list: [], at: new Map() }); let last = 0, was = 0, x0 = w, x1 = -1, y0 = h, y1 = -1;
    for (let i = 0; i < px.length; i++) { const v = px[i]; if (v >>> 24 < 128) continue; if (v !== last) { last = v; was = zoneOf.get(v) ?? own.at.get(v); if (was === undefined) { was = OWN + own.list.length; own.at.set(v, was); own.list.push((v | 0xff000000) >>> 0); } } ix[i] = was; const x = i % w, y = (i - x) / w; if (x < x0) x0 = x; if (x > x1) x1 = x; if (y < y0) y0 = y; if (y > y1) y1 = y; }
    return frames.put(k, { ix, w, h, x0, x1, y0, y1, own: own.list });
  }
  function lutOf(l) { const k = ZONES.map(z => l.colours[z] ?? "").join("."); let t = luts.get(k); if (t) return t; t = new Uint32Array(OWN); ZONES.forEach((z, i) => { const follow = z === "beard" && !l.colours.beard, from = pal.options[follow ? "hair" : z], set = from[follow ? l.colours.hair : l.colours[z]] ?? pal.base[z]; set.forEach((c, j) => { t[1 + i * STEPS + j] = rgba(c); }); if (pal.line) t[1 + i * STEPS + 8] = set.join() === pal.base[z].join() ? rgba(pal.line[z]) : darker(set[0]); }); return luts.put(k, t); }
  function stamp(out, W, H, c, X, Y, lut) { if (!c) return; const { ix, w, own } = c; for (let y = Math.max(c.y0, -Y); y <= c.y1 && y + Y < H; y++) { let i = y * w + c.x0, o = (y + Y) * W + c.x0 + X; for (let x = c.x0; x <= c.x1; x++, i++, o++) { const v = ix[i], q = x + X; if (v && q >= 0 && q < W) out[o] = v < OWN ? lut[v] : own[v - OWN]; } } }

  // ---------- the figure ----------
  /** Where an animation lies in its picture: its first row, and its first column if it shares the rows with others. */
  const placeOf = a => `${a.col ?? 0},${a.row}`;
  /** Where the hair sits in a frame of a body. Animations that share rows share their points. */
  function headOf(d, anim, face, f) {
    const h = d.head; if (!h) return null; if (typeof h[0] === "number") return h; let l = h[anim]; if (!l) { const at = placeOf(d.anims[anim]), k = Object.keys(h).find(k => d.anims[k] && placeOf(d.anims[k]) === at) ?? "idle"; l = h[k]; } if (!l) return null; if (typeof l[0] === "number") return l; const q = l[Math.min(face, l.length - 1)]; return typeof q[0] === "number" ? q : q[f % q.length];
  }
  const partRow = (d, anim, face, f, n) => { const a = d.anims[anim] ?? (MOVING.has(anim) ? d.anims.sway : null) ?? d.anims.rest ?? d.anims.idle; return [a.row + Math.min(face, (d.faces ?? 1) - 1), (a.col ?? 0) + Math.floor(f * a.frames / n) % a.frames]; };
  const partsOf = l => ({ body: bodyName(l), hair: l.hair ? bit("keeper/hair", l.hair, sexOf(l)) : null, beard: l.beard ? bit("keeper/beard", l.beard, sexOf(l)) : null });
  /** How much room a look needs round the frame of its body, and where its feet are in it. */
  const rooms = new Map(); function roomOf(P) {
    const k = `${P.body}|${P.hair}|${P.beard}`; let r = rooms.get(k); if (r) return r; const d = sheetOf(P.body), b = { l: 0, t: 0, r: d.w, b: d.h }; for (const n of [P.hair, P.beard]) { if (!n) continue; const q = sheetOf(n), at = headOf(q, "rest", 0, 0) ?? q.foot ?? [q.w >> 1, q.h >> 1]; for (const anim in d.anims) for (let face = 0; face < (d.faces ?? 1); face++) for (let f = 0; f < d.anims[anim].frames; f++) { const h = headOf(d, anim, face, f); if (!h) continue; b.l = Math.min(b.l, h[0] - at[0]); b.t = Math.min(b.t, h[1] - at[1]); b.r = Math.max(b.r, h[0] - at[0] + q.w); b.b = Math.max(b.b, h[1] - at[1] + q.h); } }
    r = { l: -b.l, t: -b.t, w: b.r - b.l, h: b.b - b.t }; r.x = r.l + d.foot[0]; r.y = r.t + d.foot[1]; rooms.set(k, r); return r;
  }
  function draw(out, W, H, l, P, R, anim, face, f) { // face is 0..4 here
    const d = sheetOf(P.body), a = d.anims[anim] ?? d.anims.idle, h = headOf(d, d.anims[anim] ? anim : "idle", face, f), lut = lutOf(l), lay = (n, under) => { if (!n || !h) return; const q = sheetOf(n); if (under && !q.under) return; const at = headOf(q, "rest", 0, 0) ?? q.foot ?? [q.w >> 1, q.h >> 1], [row, g] = partRow(q, anim, face, f, a.frames); stamp(out, W, H, cut(n, row + (under ? q.under : 0), g), R.l + h[0] - at[0], R.t + h[1] - at[1], lut); };
    lay(P.hair, true); lay(P.beard, true); stamp(out, W, H, cut(P.body, a.row + Math.min(face, (d.faces ?? 1) - 1), (a.col ?? 0) + f), R.l, R.t, lut); lay(P.beard, false); lay(P.hair, false);
  }
  const there = names => names.map(n => !n || (p => p.ok || p.bad)(load(sheetOf(n).image))).every(Boolean);
  /** One frame, at once: { canvas, x, y, head } with its feet at x, y. Null while a picture is still on its way. */
  function figure(raw, anim = "idle", face = "s", f = 0) {
    const l = fit(raw), P = partsOf(l), k = `${lookId(l)}|${anim}|${face}|${f}`; let c = figures.get(k); if (c) return c; if (!sheetOf(P.body) || !there([P.body, P.hair, P.beard]) || load(sheetOf(P.body).image).bad) return null; const R = roomOf(P), im = new ImageData(R.w, R.h), d = sheetOf(P.body), an = d.anims[anim] ? anim : "idle", way = FACES[face] ?? 0; f %= d.anims[an].frames; draw(new Uint32Array(im.data.buffer), R.w, R.h, l, P, R, an, way, f);
    const canvas = makeCanvas(R.w, R.h), g = canvas.getContext("2d"), h = headOf(d, an, way, f) ?? [d.foot[0], 20]; g.putImageData(im, 0, 0); let x = R.x, hx = R.l + h[0]; if (WEST.has(face)) { const m = makeCanvas(R.w, R.h), q = m.getContext("2d"); q.translate(R.w, 0); q.scale(-1, 1); q.drawImage(canvas, 0, 0); g.clearRect(0, 0, R.w, R.h); g.drawImage(m, 0, 0); x = R.w - x; hx = R.w - hx; } return figures.put(k, { canvas, x, y: R.y, head: [hx, R.t + h[1]] });
  }
  const animOf = (raw, anim) => { const d = sheetOf(bodyName(fit(raw))); return d?.anims[anim] ?? d?.anims.idle ?? { frames: 1, fps: 1 }; };

  // ---------- the face ----------
  const facesOf = l => { const s = sexOf(l), n = `portrait/keeper-head-${s}`; return { head: parts[n] ? n : null, hair: l.hair ? bit("portrait/keeper-hair", l.hair, s) : null, beard: l.beard ? bit("portrait/keeper-beard", l.beard, s) : null, collar: bit("portrait/keeper-collar", l.outfit, s), ground: parts["portrait/keeper-ground"] ? "portrait/keeper-ground" : null }; };
  /** The portrait, 128x128. Null while a picture is still on its way, or if there is none. */
  function face(raw, mood = "plain") {
    const l = fit(raw), P = facesOf(l); if (!P.head) return null; const k = `${lookId(l)}|${mood}`; let c = faces.get(k); if (c) return c; if (!there(Object.values(P)) || load(sheetOf(P.head).image).bad) return null; const d = sheetOf(P.head), m = d.moods?.[mood] ?? 0, im = new ImageData(d.w, d.h), out = new Uint32Array(im.data.buffer), lut = lutOf(l);
    const lay = (n, under) => { if (!n) return; const q = sheetOf(n); if (under && !q.under) return; const a = q.anims.idle ?? q.anims.rest, many = a.frames > 1 ? q.moods?.[mood] ?? m : 0; stamp(out, d.w, d.h, cut(n, a.row + (under ? q.under : 0), (a.col ?? 0) + Math.min(many, a.frames - 1)), 0, 0, lut); }; lay(P.ground, false); lay(P.collar, true); lay(P.hair, true); lay(P.beard, true); lay(P.head, false); lay(P.collar, false); lay(P.beard, false); lay(P.hair, false); c = makeCanvas(d.w, d.h); c.getContext("2d").putImageData(im, 0, 0); return faces.put(k, c);
  }

  // ---------- a whole sheet ----------
  const need = raw => { const l = fit(raw), P = partsOf(l), Q = facesOf(l); return Promise.all([...Object.values(P), ...Object.values(Q)].filter(n => n && sheetOf(n)).map(n => load(sheetOf(n).image).ready)); };
  /** Everything the engine needs: { canvas, def }, cut to what is really drawn. Null if there is no such body. most: the highest picture this machine can take; if need be, small movements show the standing one. */
  async function sheet(raw, most = Infinity) {
    const l = fit(raw), P = partsOf(l), d = sheetOf(P.body); if (!d) return null; await need(l); if (load(d.image).bad) return null; const R = roomOf(P), n = d.faces ?? 1, blocks = new Map(); for (const [anim, a] of Object.entries(d.anims)) { const how = [P.hair, P.beard].map(q => { if (!q) return ""; const s = sheetOf(q); return partRow(s, anim, 0, 1, a.frames).join() + (s.anims[anim] ? placeOf(s.anims[anim]) : ""); }).join(); const k = `${placeOf(a)}|${how}`, b = blocks.get(k); if (!b) blocks.set(k, { anim, frames: a.frames, all: [anim] }); else { b.all.push(anim); if (a.frames > b.frames) { b.frames = a.frames; b.anim = anim; } } }
    const cells = []; let x0 = R.w, x1 = 0, y0 = R.h, y1 = 0, row = 0, wide = 1; const anims = {}; for (const b of blocks.values()) { for (const q of b.all) anims[q] = { ...d.anims[q], row, col: 0 }; wide = Math.max(wide, b.frames); for (let face = 0; face < n; face++) for (let f = 0; f < b.frames; f++) { const px = new Uint32Array(R.w * R.h); draw(px, R.w, R.h, l, P, R, b.anim, face, f); for (let y = 0, i = 0; y < R.h; y++) for (let x = 0; x < R.w; x++, i++) if (px[i]) { if (x < x0) x0 = x; if (x > x1) x1 = x; if (y < y0) y0 = y; if (y > y1) y1 = y; } cells.push([px, f, row + face]); } row += n; }
    if (x1 < x0) return null; y1 = Math.max(y1, R.y); const w = x1 - x0 + 1, h = y1 - y0 + 1; for (const q of ["talk", "sit", "hold", "throw", "run"]) { if (h * row <= most) break; const a = anims[q], to = anims[q === "run" ? "walk" : "idle"]; if (!a || !to || a.row === to.row || Object.values(anims).some(b => b !== a && b.row === a.row)) continue; const gone = a.row; anims[q] = { ...a, row: to.row, frames: to.frames }; for (const b of Object.values(anims)) if (b.row > gone) b.row -= n; for (let i = cells.length; i--;) if (cells[i][2] >= gone && cells[i][2] < gone + n) cells.splice(i, 1); else if (cells[i][2] >= gone + n) cells[i][2] -= n; row -= n; }
    const im = new ImageData(w * wide, h * row), all = new Uint32Array(im.data.buffer); for (const [px, f, r] of cells) for (let y = 0; y < h; y++) all.set(px.subarray((y + y0) * R.w + x0, (y + y0) * R.w + x0 + w), (r * h + y) * w * wide + f * w); const canvas = makeCanvas(w * wide, h * row); canvas.getContext("2d").putImageData(im, 0, 0);
    return { canvas, def: { image: `made:${lookId(l)}`, w, h, foot: [R.x - x0, R.y - y0], faces: n, anims, ...(d.dense ? { dense: d.dense } : {}), ...(d.glow ? { glow: d.glow } : {}) } };
  }
  /** The face with all its moods, the same way. */
  async function portrait(raw) { const l = fit(raw), P = facesOf(l); if (!P.head) return null; await need(l); const d = sheetOf(P.head), moods = d.moods ?? { plain: 0 }, n = Math.max(...Object.values(moods)) + 1, canvas = makeCanvas(d.w * n, d.h), g = canvas.getContext("2d"); for (const [m, i] of Object.entries(moods)) { const c = face(l, m); if (!c) return null; g.drawImage(c, i * d.w, 0); } return { canvas, def: { image: `made:face.${lookId(l)}`, w: d.w, h: d.h, foot: d.foot ?? [d.w >> 1, d.h], faces: 1, anims: { idle: { row: 0, frames: n, fps: 1, loop: true } }, moods, ...(d.dense ? { dense: d.dense } : {}) } }; }
  return { pal, have, parts, fit, need, figure, animOf, face, sheet, portrait, names: pal.names, colourOf: (zone, name, i = 5) => pal.options[zone][name]?.[i] ?? pal.base[zone][i] };
}
/** Reads keeper.json and the Keeper's own atlas, and gives the above. */
export async function openKeeper(atlas, base = "", pal = null) { const json = async f => { const r = await fetch(base + f); if (!r.ok) throw new Error(`${f} (${r.status})`); return r.json(); }; pal ??= await json("art/keeper.json"); const extra = pal.sheets ? await json(pal.sheets).catch(() => null) : null; return createKeeper({ atlas, extra, pal, base }); }
