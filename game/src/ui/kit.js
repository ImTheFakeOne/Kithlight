// The interface kit: letters, panels, buttons, lists, bars and the focus, drawn on the engine's overlay in the world's own pixels.
// Immediate mode: call everything again each frame, between begin() and end(). The kit keeps only what has the focus and how far a list is scrolled.
//   const kit = createKit(engine, { base: '', key: n => 'E', sound: name => {} }); await kit.ready
//   kit.begin(dt); if (kit.button('go', 10, 10, 80, 18, { label: 'Go' })) ...; kit.end();
// Input goes in as words: kit.press('up' 'down' 'left' 'right' 'ok' 'back' 'prev' 'next'), kit.point('move' 'down' 'up' 'wheel' 'leave', x, y, dy), kit.device('keys' 'pad' 'mouse' 'touch').
// Colours are names out of art/palette.json, or any CSS colour.
import { paint, OWN } from './cloth.js';
import { put, sizeOf } from './fine.js';

const FACES = { s: 0, se: 1, e: 2, ne: 3, n: 4, nw: 3, w: 2, sw: 1 }, MIRROR = { nw: 1, w: 1, sw: 1 }, inside = (r, x, y) => x >= r.x && y >= r.y && x < r.x + r.w && y < r.y + r.h;
const BAYER = [0, 8, 2, 10, 12, 4, 14, 6, 3, 11, 1, 9, 15, 7, 13, 5];
export const mix = (a, b, t) => a + (b - a) * t;
export const makeCanvas = (w, h) => { const c = document.createElement('canvas'); c.width = Math.max(1, w); c.height = Math.max(1, h); return c; };

const ARROWS = { left: '←', right: '→', up: '↑', down: '↓' };
export function createKit(engine, { base = '', key = n => n, sound = () => {} } = {}) {
  const kit = { t: 0, dt: 0, W: 640, H: 360, ink: 1, touch: 15, level: 0, kind: 'keys', key: n => key(n) ?? ARROWS[n] ?? n, sound }, colours = {}, fonts = {}, pictures = new Map(), tinted = new Map(), lines = new Map(), panels = new Map();
  let ctx = null, atlas = {}, events = [], hits = [], last = [], cur = '', top = '', focus = null, fire = null, sideOf = 0, held = null, words = new Set(), reveal = false, regions = new Map(), region = null, drag = null, lamp = null, glow = 0, order = [], wish = null, wishes = 0, ghosts = new Map(); const remembered = new Map(), clips = [];
  const at = f => base + f;

  // ---------- art ----------
  const load = src => { let p = pictures.get(src); if (!p) { const i = new Image(); p = { image: i, ok: false }; p.ready = new Promise(r => { i.onload = () => { p.ok = true; r(p); }; i.onerror = () => r(p); }); i.src = at(src); pictures.set(src, p); } return p; };
  const json = f => fetch(at(f)).then(r => r.ok ? r.json() : null).catch(() => null);
  async function font(name, file) { const d = await json(`art/${file}.json`); if (!d) return; const p = await load(d.image).ready; if (p.ok) fonts[name] = { ...d, picture: p.image }; }
  kit.ready = (async () => {
    const [a, p] = await Promise.all([json('art/atlas.json'), json('art/palette.json'), font('small', 'font-small'), font('normal', 'font'), font('big', 'font-big')]); Object.assign(colours, p?.colors); atlas = a ?? {}; kit.atlas = atlas;
    await Promise.all([...new Set(Object.keys(atlas).filter(k => k.startsWith('icon')).map(k => atlas[k].image))].map(f => load(f).ready)); return kit;
  })();
  kit.colour = c => colours[c] ?? c; kit.picture = f => load(f); kit.has = n => !!atlas[n];
  /** The atlas the engine uses, once the game has put its own sheets in it. */
  kit.setAtlas = a => { atlas = kit.atlas = a; };
  /** Fetches pictures of the atlas before they are needed. A promise for when all are here; has(name) asks without waiting. */
  kit.want = names => Promise.all(names.map(n => { const d = atlas[n]; return d && !d.canvas ? load(d.image).ready.then(p => p.image.decode?.().catch(() => {})) : null; })); kit.here = n => { const d = atlas[n]; return !d || !!d.canvas || load(d.image).ok; };
  const pictureOf = d => d.canvas ?? (p => p.ok ? p.image : null)(load(d.image));

  // ---------- letters ----------
  // level 0: as asked. 1: nothing smaller than normal, for phones. 2: bigger text, the setting.
  const pick = f => { if (kit.level > 0 && f === 'small') f = 'normal'; else if (kit.level > 1 && f === 'normal') f = 'big'; return fonts[f] ? f : 'normal'; };
  const glyph = (F, c) => F.glyphs[c] ?? F.glyphs[c.normalize('NFD')[0]] ?? F.glyphs['?'];
  kit.line = f => fonts[pick(f ?? 'normal')]?.line ?? 14; kit.cap = f => fonts[pick(f ?? 'normal')]?.cap ?? 8;
  const width = (s, n) => { const F = fonts[n]; if (!F) return 0; let w = 0; for (const c of s) w += c === ' ' ? F.space + F.gap : glyph(F, c)[2] + F.gap; return Math.max(0, w - F.gap); };
  kit.measure = (s, f) => width(String(s), pick(f ?? 'normal'));
  /** Breaks text into lines no wider than w. A word that is too long by itself is broken too. */
  kit.wrap = (s, w, f) => {
    const n = pick(f ?? 'normal'), out = [];
    for (const part of String(s).split('\n')) { let l = ''; for (let word of part.split(' ')) { const t = l ? l + ' ' + word : word; if (width(t, n) <= w) { l = t; continue; } if (l) out.push(l); while (width(word, n) > w && word.length > 1) { let i = word.length - 1; while (i > 1 && width(word.slice(0, i), n) > w) i--; out.push(word.slice(0, i)); word = word.slice(i); } l = word; } out.push(l); }
    return out;
  };
  /** The longest beginning that fits, with three dots. */
  kit.fit = (s, w, f) => { s = String(s); const n = pick(f ?? 'normal'); if (width(s, n) <= w) return s; while (s.length > 1 && width(s + '…', n) > w) s = s.slice(0, -1); return s.trimEnd() + '…'; };
  function sheetOf(n, colour) { const k = n + colour; let c = tinted.get(k); if (!c) { c = flat(fonts[n].picture, colour); tinted.set(k, c); } return c; }
  function flat(pic, colour) { const c = makeCanvas(pic.width, pic.height), g = c.getContext('2d'); g.drawImage(pic, 0, 0); g.globalCompositeOperation = 'source-in'; g.fillStyle = kit.colour(colour); g.fillRect(0, 0, c.width, c.height); return c; }
  function letters(g, s, x, y, n, colour) { const F = fonts[n], sheet = sheetOf(n, colour); for (const c of s) { if (c === ' ') { x += F.space + F.gap; continue; } const [gx, gy, gw] = glyph(F, c); g.drawImage(sheet, gx, gy, gw, F.height, x, y, gw, F.height); x += gw + F.gap; } }
  /** One line, kept as a picture once drawn. */
  function lineOf(s, n, colour, outline, shadow) {
    const k = n + '|' + colour + '|' + outline + '|' + shadow + '|' + s; let c = lines.get(k); if (c) return c; if (lines.size > 900) for (const old of lines.keys()) { lines.delete(old); if (lines.size < 700) break; }
    const F = fonts[n], pad = outline ? 1 : 0, more = shadow ? 1 : 0; c = makeCanvas(width(s, n) + pad * 2 + more, F.height + pad * 2 + more); c.pad = pad; const g = c.getContext('2d'); g.imageSmoothingEnabled = false;
    if (outline) for (let i = -1; i <= 1; i++) for (let j = -1; j <= 1 + more; j++) letters(g, s, pad + i, pad + j, n, outline); if (shadow) letters(g, s, pad, pad + 1, n, shadow); letters(g, s, pad, pad, n, colour); lines.set(k, c); return c;
  }
  /** Text. x,y is the top left of its first line. o: font, color, outline, shadow, align, w (wraps there), lines (most lines, then dots), chars (letters shown so far), gap, alpha. Gives { w, h, count }. */
  kit.text = (s, x, y, o = {}) => {
    s = String(s ?? ''); const n = pick(o.font ?? 'normal'), F = fonts[n]; if (!F) return { w: 0, h: 0, count: 0 }; const col = kit.colour(o.color ?? 'ink2'), out = o.outline ? kit.colour(o.outline) : '', sh = o.shadow ? kit.colour(o.shadow) : '', lh = F.line + (o.gap ?? 0);
    let rows = o.w ? kit.wrap(s, o.w, o.font) : [s], cut = false; if (o.lines && rows.length > o.lines) { cut = true; rows = rows.slice(0, o.lines); let l = rows[o.lines - 1]; while (l.length > 1 && width(l + '…', n) > (o.w ?? 1e9)) l = l.slice(0, -1); rows[o.lines - 1] = l.trimEnd() + '…'; }
    let left = o.chars ?? Infinity, most = 0; x = Math.round(x); y = Math.round(y); if (o.alpha !== undefined) ctx.globalAlpha = o.alpha;
    rows.forEach((r, i) => {
      const w = width(r, n); most = Math.max(most, w); if (left <= 0) return; const px = o.align === 'center' ? x + Math.floor(((o.w ?? 0) - w) / 2) : o.align === 'right' ? x + (o.w ?? 0) - w : x, py = y + i * lh;
      if (left < r.length) letters(ctx, r.slice(0, Math.floor(left)), px, py, n, col); else if (r) { const c = lineOf(r, n, col, out, sh); ctx.drawImage(c, px - c.pad, py - c.pad); } left -= r.length + 1;
    }); ctx.globalAlpha = 1;
    if (kit.watch) kit.watch.push({ kind: 'text', s, cut: !o.spill && cut || s.endsWith('…') && !!o.fitted, x: o.align === 'center' ? x + Math.floor(((o.w ?? 0) - most) / 2) : o.align === 'right' ? x + (o.w ?? 0) - most : x, y: y + F.base - F.cap, w: most, h: rows.length * lh - (lh - F.cap), clip: clips.at(-1), layer: cur });
    return { w: most, h: rows.length * lh, count: rows.length };
  };
  /** Text in the middle of a box, both ways. o.wrap: over more lines if it needs them. */
  kit.middle = (s, x, y, w, h, o = {}) => { const rows = o.wrap ? kit.wrap(s, w, o.font).length : 1, F = fonts[pick(o.font ?? 'normal')]; if (!F) return { w: 0, h: 0 }; const th = F.cap + (rows - 1) * F.line, t = o.wrap ? s : kit.fit(s, w, o.font); return kit.text(t, x, y + Math.round((h - th) / 2) - (F.base - F.cap), { align: 'center', ...o, w: o.wrap || o.align !== 'left' ? w : undefined, fitted: t !== String(s) }); };

  // ---------- pictures ----------
  /** A frame of a sheet out of the atlas. o: anim, face, t (seconds), frame, foot (x,y is where it stands), scale (whole), alpha, picture (another drawing of the same sheet), shade (one flat colour). */
  kit.sprite = (name, x, y, o = {}) => {
    const d = atlas[name]; if (!d) return false; let pic = o.picture ?? pictureOf(d); if (!pic) return false; const a = d.anims[o.anim ?? 'idle'] ?? d.anims.idle, n = a.frames, f = o.frame ?? (a.loop === false ? Math.min(n - 1, Math.floor((o.t ?? 0) * a.fps)) : Math.floor((o.t ?? kit.t) * a.fps) % n), face = o.face ?? 's', s = o.scale ?? 1, row = a.row + (d.faces > 1 ? FACES[face] : 0), z = sizeOf(d), ink = kit.ink;
    x = Math.round(x); y = Math.round(y); if (o.foot) { x = Math.round((x - z.foot[0] * s) * ink) / ink; y = Math.round((y - z.foot[1] * s) * ink) / ink; } if (o.shade) { const k = 'shade' + (d.image ?? name) + o.shade; if (!tinted.has(k)) tinted.set(k, flat(pic, o.shade)); pic = tinted.get(k); } if (o.alpha !== undefined) ctx.globalAlpha = o.alpha;
    if (MIRROR[face]) { ctx.save(); ctx.translate(x + z.w * s, y); ctx.scale(-1, 1); put(ctx, pic, d, ((a.col ?? 0) + f) * d.w, row * d.h, 0, 0, ink, s); ctx.restore(); } else put(ctx, pic, d, ((a.col ?? 0) + f) * d.w, row * d.h, x, y, ink, s); ctx.globalAlpha = 1; return true;
  };
  /** 'fire', 'paper', 'tab-bag', 'kith-3' ... or with its folder: 'icon24/paper'. */
  kit.icon = (name, x, y, o = {}) => { if (OWN[name]) { ctx.drawImage(ownOne(name), Math.round(x), Math.round(y)); return true; } return kit.sprite(name.includes('/') ? name : 'icon/' + name, x, y, o); };
  kit.iconSize = name => OWN[name] ? [OWN[name].w, OWN[name].h] : (d => d ? [sizeOf(d).w, sizeOf(d).h] : [0, 0])(atlas[name.includes('/') ? name : 'icon/' + name]);
  function ownOne(name) { const k = 'own' + name; let c = tinted.get(k); if (!c) { const o = OWN[name]; c = makeCanvas(o.w, o.h); const g = c.getContext('2d'); o.art.forEach((r, y) => [...r].forEach((q, x) => { if (q !== '.') { g.fillStyle = kit.colour(o.key[q]); g.fillRect(x, y, 1, 1); } })); tinted.set(k, c); } return c; }
  kit.portrait = (name, x, y, o = {}) => { const n = name.startsWith('portrait/') ? name : 'portrait/' + name, d = atlas[n]; return !!d && kit.sprite(n, x, y, { ...o, frame: d.moods?.[o.mood ?? 'plain'] ?? 0 }); };

  // ---------- boxes ----------
  kit.rect = (x, y, w, h, c, alpha = 1) => { ctx.globalAlpha = alpha; ctx.fillStyle = kit.colour(c); ctx.fillRect(Math.round(x), Math.round(y), Math.round(w), Math.round(h)); ctx.globalAlpha = 1; };
  const cache = (k, make) => { let c = panels.get(k); if (c) panels.delete(k); else { if (panels.size > 260) for (const old of panels.keys()) { panels.delete(old); if (panels.size < 200) break; } c = make(); } panels.set(k, c); return c; };
  /** A panel made to measure, so its grain and its edge are never stretched: paper note leather button pressed off dark tag brass slot lit well night tab tabon key frame. o.lift: a shadow under it. */
  kit.panel = (style, x, y, w, h, o = {}) => {
    x = Math.round(x); y = Math.round(y); w = Math.round(w); h = Math.round(h); if (w < 3 || h < 3) return; if (kit.watch) kit.watch.push({ kind: 'panel', style, x, y, w, h, clip: clips.at(-1), layer: cur }); const c = cache(`${style}|${w}|${h}|${o.seed ?? 0}`, () => paint(style, w, h, kit.colour, o.seed ?? 0));
    if (o.lift) { kit.rect(x + 2, y + h - 2, w - 4, o.lift + 2, 'ink1', .4); kit.rect(x + w - 2, y + 3 + o.lift, 1 + (o.lift >> 1), h - 5, 'ink1', .4); } ctx.globalAlpha = o.alpha ?? 1; ctx.drawImage(c, x, y); ctx.globalAlpha = 1;
  };
  /** A dithered pool of lantern light. */
  kit.light = (x, y, r, { color = 'fire3', alpha = .3 } = {}) => {
    r = Math.round(r); const c = cache(`light|${r}|${color}`, () => { const c = makeCanvas(r * 2, r * 2), g = c.getContext('2d'); g.fillStyle = kit.colour(color); for (let j = 0; j < r * 2; j++) for (let i = 0; i < r * 2; i++) { const d = 1 - Math.hypot(i - r + .5, j - r + .5) / r; const b = (BAYER[(j & 3) * 4 + (i & 3)] + .5) / 16; if (d * 1.15 > b) { g.globalAlpha = Math.min(1, .55 + Math.floor(d * 3 + b * .99) * .15); g.fillRect(i, j, 1, 1); } } return c; });
    ctx.globalAlpha = alpha; ctx.drawImage(c, Math.round(x - r), Math.round(y - r)); ctx.globalAlpha = 1;
  };
  /** A soft dark patch, dithered at its edges, for words over the world. */
  kit.shadow = (x, y, w, h, a = 1) => { w = Math.round(w); h = Math.round(h); const c = cache(`soft|${w}|${h}`, () => { const c = makeCanvas(w, h), g = c.getContext('2d'); g.fillStyle = kit.colour('ink1'); for (let j = 0; j < h; j++) for (let i = 0; i < w; i++) { const e = Math.min(i, w - 1 - i, (j) * 1.2, (h - 1 - j) * 1.2) / 26; if (e > (BAYER[(j & 3) * 4 + (i & 3)] + .5) / 16) g.fillRect(i, j, 1, 1); } return c; }); ctx.globalAlpha = .58 * a; ctx.drawImage(c, Math.round(x), Math.round(y)); ctx.globalAlpha = 1; };
  /** Darkness that thins out over h, dithered: from the top down, or from the foot up. */
  kit.fadeEdge = (y, h, a = .6, up = false) => { const W = kit.W, c = cache(`edge|${W}|${h}|${up}`, () => { const c = makeCanvas(W, h), g = c.getContext('2d'); g.fillStyle = kit.colour('ink1'); for (let j = 0; j < h; j++) { const t = (up ? j + 1 : h - j) / h * 4; for (let i = 0; i < W; i++) { const q = Math.floor(t + (BAYER[(j & 3) * 4 + (i & 3)] + .5) / 16); if (q > 0) { g.globalAlpha = q / 4 > 1 ? 1 : q / 4; g.fillRect(i, j, 1, 1); } } } return c; }); ctx.globalAlpha = a; ctx.drawImage(c, 0, Math.round(y)); ctx.globalAlpha = 1; };
  /** The world steps back: dark at the edges, a little lighter in the middle. */
  kit.dim = (a = 1) => { const W = kit.W, H = kit.H, c = cache(`dim|${W}|${H}`, () => { const c = makeCanvas(W, H), g = c.getContext('2d'), im = g.createImageData(W, H), p = im.data; for (let y = 0; y < H; y++) for (let x = 0; x < W; x++) { const d = Math.hypot((x - W / 2) / W, (y - H / 2) / H) * 1.5, i = (y * W + x) * 4, q = Math.floor(d * 3 + (BAYER[(y & 3) * 4 + (x & 3)] + .5) / 16); p[i] = 29; p[i + 1] = 22; p[i + 2] = 38; p[i + 3] = [140, 166, 192, 212][Math.max(0, Math.min(3, q))]; } g.putImageData(im, 0, 0); return c; }); ctx.globalAlpha = a; ctx.drawImage(c, 0, 0); ctx.globalAlpha = 1; };
  const BARS = { vigor: ['grass3', 'grass4', 'grass5'], low: ['gold2', 'fire3', 'fire4'], last: ['roof2', 'fire1', 'roof4'], stamina: ['water2', 'water4', 'water5'], xp: ['violet2', 'violet3', 'violet4'], light: ['gold2', 'fire3', 'fire4'] };
  /** A bar. share 0..1. o.color ('vigor' turns gold, then red), o.from (where it was, shown pale), o.id (then it slides there by itself), o.bare. */
  kit.bar = (x, y, w, h, share, o = {}) => {
    x = Math.round(x); y = Math.round(y); w = Math.round(w); h = Math.round(h); share = Math.max(0, Math.min(1, share || 0)); let from = o.from; if (o.id) { const g = ghosts.get(o.id) ?? share; from = g; ghosts.set(o.id, Math.abs(g - share) < .004 ? share : mix(g, share, Math.min(1, kit.dt * 5))); }
    const c = BARS[o.color === 'vigor' || !o.color ? share > .5 ? 'vigor' : share > .2 ? 'low' : 'last' : o.color] ?? BARS.vigor, iw = w - 2, ih = h - 2, n = share > 0 ? Math.max(1, Math.round(iw * share)) : 0; if (!o.bare) { kit.rect(x + 1, y, w - 2, h, 'ink2'); kit.rect(x, y + 1, w, h - 2, 'ink2'); } kit.rect(x + 1, y + 1, iw, ih, 'ink3');
    if (from > share) kit.rect(x + 1, y + 1, Math.round(iw * Math.min(1, from)), ih, 'light', .75); if (n) { kit.rect(x + 1, y + 1, n, ih, c[1]); if (ih > 1) kit.rect(x + 1, y + 1, n, 1, c[2]); if (ih > 2) kit.rect(x + 1, y + ih, n, 1, c[0]); }
  };
  /** A round leather button with a brass rim, for thumbs. */
  kit.disc = (x, y, r, lit = false) => { x = Math.round(x); y = Math.round(y); r = Math.round(r); const c = cache(`disc|${r}|${lit}`, () => { const n = r * 2 + 1, c = makeCanvas(n, n), g = c.getContext('2d'); for (let j = 0; j < n; j++) for (let i = 0; i < n; i++) { const d = Math.hypot(i - r, j - r), up = i + j < r * 2; if (d > r + .3) continue; const q = d > r - .8 ? 'ink1' : d > r - 3 ? up ? lit ? 'fire4' : 'fire3' : lit ? 'fire3' : 'gold1' : d > r - 4 ? 'ink2' : lit ? 'wood2' : 'wood1'; g.globalAlpha = q === 'wood1' ? .8 : 1; g.fillStyle = kit.colour(q); g.fillRect(i, j, 1, 1); } return c; }); ctx.drawImage(c, x - r, y - r); };
  /** A faint ring, for the thumb that walks. */
  kit.ring = (x, y, r, a = .7) => { x = Math.round(x); y = Math.round(y); const c = cache(`ring|${r}`, () => { const n = r * 2 + 1, c = makeCanvas(n, n), g = c.getContext('2d'); for (let j = 0; j < n; j++) for (let i = 0; i < n; i++) { const d = Math.hypot(i - r, j - r); if (d > r + .3) continue; const e = d > r - 1; g.globalAlpha = e ? .9 : d > r - 2 ? .7 : .35; g.fillStyle = kit.colour(e || d <= r - 2 ? 'ink1' : 'earth6'); g.fillRect(i, j, 1, 1); } return c; }); ctx.globalAlpha = a; ctx.drawImage(c, x - r, y - r); ctx.globalAlpha = 1; };
  /** Draws only inside this box. */
  kit.clip = (x, y, w, h, draw) => { ctx.save(); ctx.beginPath(); ctx.rect(Math.round(x), Math.round(y), Math.round(w), Math.round(h)); ctx.clip(); const c = clips.at(-1), n = { x, y, w, h }; if (c) { n.x = Math.max(x, c.x); n.y = Math.max(y, c.y); n.w = Math.min(x + w, c.x + c.w) - n.x; n.h = Math.min(y + h, c.y + c.h) - n.y; } clips.push(n); draw(); clips.pop(); ctx.restore(); };

  // ---------- focus, pressing, pointing ----------
  kit.press = n => { events.push({ n }); }; kit.point = (kind, x = 0, y = 0, dy = 0) => { events.push({ kind, x, y, dy }); };
  kit.device = d => { kit.kind = d; }; kit.focus = id => { focus = wish = id; wishes = 4; reveal = true; }; Object.defineProperty(kit, 'focused', { get: () => focus }); kit.isTop = () => cur === top;
  /** Everything after this is on top of what came before, and takes the input. The focus comes back when it's gone. */
  kit.layer = id => { cur = id; if (!order.includes(id)) order.push(id); };
  /** True once if that word was pressed and nothing nearer took it: 'back', 'prev', 'next', and 'ok' when nothing has the focus. */
  kit.took = n => cur === top && words.delete(n);
  /** A place that can have the focus. o: off (can't be pressed), nav false (only for pointing), side (left and right belong to it), first (has the focus to begin with), silent. Gives { focus, down, pressed, tried, side }. */
  kit.area = (id, x, y, w, h, o = {}) => {
    const live = cur === top; hits.push({ id, x: Math.round(x), y: Math.round(y), w: Math.round(w), h: Math.round(h), layer: cur, off: !!o.off, nav: o.nav !== false, side: !!o.side, first: !!o.first, clip: clips.at(-1), region, silent: !!o.silent, slop: o.slop !== false });
    if (kit.watch) kit.watch.push({ kind: 'area', id, x, y, w, h, clip: clips.at(-1), layer: cur, nav: o.nav !== false }); const f = live && focus === id, pressed = live && fire === id; if (pressed) fire = null; const side = f && sideOf ? sideOf : 0; if (side) sideOf = 0; if (pressed && o.off) kit.tried = id; return { focus: f, down: live && held?.id === id, pressed: pressed && !o.off, tried: pressed && !!o.off, side };
  };
  const cx = r => r.x + r.w / 2, cy = r => r.y + r.h / 2;
  function go(d) {
    const list = last.filter(h => h.nav && h.layer === top); if (!list.length) return; const me = list.find(h => h.id === focus); if (!me) { focus = (list.find(h => h.first) ?? list[0]).id; reveal = true; return; }
    if (me.side && (d === 'left' || d === 'right')) { sideOf = d === 'left' ? -1 : 1; return; } const v = d === 'up' || d === 'down', s = d === 'up' || d === 'left' ? -1 : 1; let best = null, bs = 1e9;
    const over = h => v ? Math.min(h.x + h.w, me.x + me.w) - Math.max(h.x, me.x) : Math.min(h.y + h.h, me.y + me.h) - Math.max(h.y, me.y);
    for (const h of list) { if (h === me) continue; const a = v ? (cy(h) - cy(me)) * s : (cx(h) - cx(me)) * s; if (a <= 1) continue; const gap = v ? Math.max(0, s > 0 ? h.y - me.y - me.h : me.y - h.y - h.h) : Math.max(0, s > 0 ? h.x - me.x - me.w : me.x - h.x - h.w), off = Math.abs(v ? cx(h) - cx(me) : cy(h) - cy(me)), o = over(h); if (o <= 0 && (v ? a < off * .25 : a < off * .5)) continue; const q = gap + a * .3 + (o > 0 ? off * .15 : off * 1.4 + 30) + (h.region === me.region ? 0 : 6); if (q < bs) { bs = q; best = h; } }
    if (!best && v) for (const h of list) if (h !== me && over(h) > 0 && h.region === me.region) { const a = -cy(h) * s; if (!best || a > bs) { bs = a; best = h; } } // round to the other end
    if (best) { focus = best.id; reveal = true; if (!best.silent) sound('Move'); }
  }
  function under(x, y) {
    let slop = null, sd = 1e9; for (let i = last.length - 1; i >= 0; i--) { const h = last[i]; if (h.layer !== top || h.clip && !inside(h.clip, x, y)) continue; if (inside(h, x, y)) return h; if (!h.slop) continue; const px = Math.max(0, (kit.touch - h.w) / 2), py = Math.max(0, (kit.touch - h.h) / 2); if ((px || py) && x >= h.x - px && y >= h.y - py && x < h.x + h.w + px && y < h.y + h.h + py) { const d = Math.hypot(x - cx(h), y - cy(h)); if (d < sd) { sd = d; slop = h; } } } return slop;
  }
  function pointed(e) {
    if (e.kind === 'leave') { held = drag = null; return; } kit.x = e.x; kit.y = e.y; const h = e.kind === 'wheel' ? null : under(e.x, e.y), find = () => [...regions.values()].findLast(r => r.layer === top && inside(r, e.x, e.y));
    if (e.kind === 'move') { if (drag) { const r = regions.get(drag.region); if (r && (drag.on || Math.abs(e.y - drag.y) > 5)) { drag.on = true; held = null; r.target = r.pos = Math.max(0, Math.min(r.most, drag.from - (e.y - drag.y))); } } else if (kit.kind !== 'touch' && h?.nav) focus = h.id; }
    else if (e.kind === 'down') { held = h; if (h?.nav) focus = h.id; const r = find(); drag = r && kit.kind !== 'mouse' ? { region: r.id, y: e.y, from: r.pos } : null; if (!h) kit.missed = true; }
    else if (e.kind === 'up') { if (held && !drag?.on && h?.id === held.id) hit(h); held = drag = null; }
    else if (e.kind === 'wheel') { const r = find(); if (r) r.target = Math.max(0, Math.min(r.most, r.target + Math.sign(e.dy) * 36)); }
  }
  const hit = h => { fire = h.id; if (!h.silent) sound(h.off ? 'Deny' : 'Click'); };

  // ---------- a list longer than its place ----------
  /** kit.scroll(id, x, y, w, h, tall, y0 => draw everything from y0 on). Follows the focus, the wheel and a finger. Its bar stands just right of w. */
  kit.scroll = (id, x, y, w, h, tall, draw) => {
    x = Math.round(x); y = Math.round(y); w = Math.round(w); h = Math.round(h); let r = regions.get(id); if (!r) regions.set(id, r = { id, pos: 0, target: 0 }); r.most = Math.max(0, Math.ceil(tall - h)); Object.assign(r, { x, y, w, h, layer: cur, seen: kit.t }); r.target = Math.max(0, Math.min(r.most, r.target)); r.pos = Math.min(r.most, Math.abs(r.pos - r.target) < 1 ? r.target : mix(r.pos, r.target, Math.min(1, kit.dt * 16)));
    const was = region; region = id; kit.clip(x, y, w, h, () => draw(y - Math.round(r.pos))); region = was;
    if (r.most > 0) { const n = Math.max(12, Math.round(h * h / tall)), by = y + Math.round((h - n) * r.pos / r.most); kit.rect(x + w + 2, y, 2, h, 'earth5', .55); kit.rect(x + w + 1, by, 4, n, 'gold1'); kit.rect(x + w + 2, by + 1, 2, n - 2, 'fire3'); } return r;
  };
  kit.scrollTo = (id, y = 0) => { const r = regions.get(id); if (r) r.pos = r.target = y; };

  // ---------- made of the above ----------
  /** The mark of what has the focus: a brass rim. The little lantern beside it is drawn last, in end(). */
  kit.rim = (x, y, w, h, o = {}) => { x = Math.round(x); y = Math.round(y); w = Math.round(w); h = Math.round(h); const c = Math.sin(kit.t * 5) > .3 ? 'fire4' : 'fire3'; kit.rect(x + 1, y - 1, w - 2, 1, 'gold1'); kit.rect(x + 1, y + h, w - 2, 1, 'gold1'); kit.rect(x - 1, y + 1, 1, h - 2, 'gold1'); kit.rect(x + w, y + 1, 1, h - 2, 'gold1'); kit.rect(x + 1, y, w - 2, 1, c); kit.rect(x + 1, y + h - 1, w - 2, 1, 'gold2'); kit.rect(x, y + 1, 1, h - 2, c); kit.rect(x + w - 1, y + 1, 1, h - 2, 'gold2'); if (o.lamp !== false) lamp = { x: x - 4, y: y + Math.round(h / 2) - 7, clip: clips.at(-1) }; };
  /** A button. o: label, icon, sub (small, at the right), off, align, font, style 'button' (leather) | 'paper' | 'plain', chosen, first, side, lamp false. True when pressed. If one that is off was tried, kit.tried is its id. */
  kit.button = (id, x, y, w, h, o = {}) => {
    const f = kit.area(id, x, y, w, h, o), style = o.style ?? 'button', paper = style !== 'button', d = f.down && !o.off ? 1 : 0;
    if (style !== 'plain') kit.panel(o.off ? paper ? 'slot' : 'off' : d ? paper ? 'lit' : 'pressed' : o.chosen || f.focus && paper ? 'lit' : paper ? 'slot' : 'button', x, y + d, w, h - d, { seed: o.seed }); else if (f.focus || o.chosen) kit.panel('lit', x, y, w, h);
    const lit = f.focus || o.chosen, col = o.off ? 'stone3' : o.faint && !lit ? 'earth3' : paper || o.chosen ? 'ink2' : lit ? 'fire4' : 'earth6', shade = paper || o.chosen || o.off ? undefined : 'ink1', pad = o.pad ?? 6; let tx = x + pad, tw = w - pad * 2; if (o.icon) { const [iw, ih] = kit.iconSize(o.icon); kit.icon(o.icon, tx, y + d + Math.round((h - ih) / 2), { alpha: o.off ? .5 : 1 }); tx += iw + 4; tw -= iw + 4; }
    if (o.sub !== undefined && o.sub !== '') { const sw = kit.measure(o.sub, 'small'); kit.middle(o.sub, tx + tw - sw, y + d, sw, h, { font: 'small', color: o.off ? 'stone3' : paper || o.chosen ? 'earth2' : 'earth5' }); tw -= sw + 5; }
    if (o.label) kit.middle(o.label, tx, y + d, tw, h, { font: o.font, color: col, shadow: shade, align: o.align ?? (o.icon || o.sub !== undefined ? 'left' : 'center') }); if (f.focus && kit.kind !== 'touch') kit.rim(x, y + d, w, h - d, { lamp: o.lamp }); return f.pressed;
  };
  /** Leather index tabs along the top of a page. tabs: [{ key, label, icon, dot }]. Gives the one to show. 'prev' and 'next' go through them. */
  kit.tabs = (id, x, y, w, h, tabs, now) => {
    const was = Math.max(0, tabs.findIndex(t => t.key === now)), n = tabs.length, tw = Math.floor(w / n); let i = was; if (kit.took('prev')) i = (i + n - 1) % n; if (kit.took('next')) i = (i + 1) % n;
    tabs.forEach((t, k) => {
      const on = k === was, X = x + k * tw, up = on ? 0 : 3, H = h - up; if (kit.area(`${id}.${t.key}`, X, y, tw - 2, h, { nav: false, silent: true }).pressed) i = k; kit.panel(on ? 'tabon' : 'tab', X, y + up, tw - 2, H + (on ? 3 : 0)); const [iw, ih] = t.icon ? kit.iconSize(t.icon) : [0, 0], lw = t.label ? kit.measure(t.label, 'small') : 0, show = lw && lw + iw + 12 <= tw, all = iw + (show ? lw + 3 : 0), X0 = X + Math.floor((tw - 2 - all) / 2);
      if (t.icon) kit.icon(t.icon, X0, y + up + Math.floor((H - ih) / 2) + 1); if (show) kit.middle(t.label, X0 + iw + 3, y + up + 1, lw, H, { font: 'small', color: on ? 'ink2' : 'earth6', shadow: on ? undefined : 'ink2' }); if (t.dot) { kit.rect(X + tw - 10, y + up + 3, 5, 5, 'ink2'); kit.rect(X + tw - 9, y + up + 4, 3, 3, 'fire3'); }
    });
    if (i !== was) sound('Page'); return tabs[i].key;
  };
  /** Which button does what, in one quiet line. list: [['ok', 'Choose'], ['prev+next', 'Pages']]. Gives its width. Nothing on a touch screen. */
  kit.keys = (x, y, list, { align = 'left', color = 'earth6' } = {}) => {
    if (kit.kind === 'touch') return 0; const m = list.map(([k, s]) => { const n = k.split('+').map(q => ARROWS[q] ?? kit.key(q)); return { n, s, w: n.reduce((a, q) => a + kit.capWidth(q) + 2, 0) + 2 + kit.measure(s, 'small') + 10 }; }), all = m.reduce((a, q) => a + q.w, 0) - 10, h = kit.capHeight(); if (align === 'right') x -= all; else if (align === 'center') x -= Math.round(all / 2);
    for (const q of m) { let X = x; for (const n of q.n) { kit.keycap(n, X, y); X += kit.capWidth(n) + 2; } kit.middle(q.s, X + 2, y - 1, kit.measure(q.s, 'small'), h, { font: 'small', color, outline: 'ink1' }); x += q.w; } return all;
  };
  kit.capWidth = n => Math.max(kit.capHeight(), kit.measure(n, 'small') + 8); kit.capHeight = () => Math.max(13, kit.cap('small') + 7);
  kit.keycap = (n, x, y) => { const w = kit.capWidth(n), h = kit.capHeight(); kit.panel('key', x, y, w, h); kit.middle(n, x, y - 1, w, h - 1, { font: 'small', color: 'ink2' }); return w; };

  // ---------- a frame ----------
  kit.begin = (dt, { clear = true } = {}) => {
    const s = engine.size, c = engine.overlay; ctx = kit.ctx = c.getContext('2d'); ctx.imageSmoothingEnabled = false; kit.dt = Math.min(.1, dt); kit.t += kit.dt; kit.ink = s.ink ?? 1; kit.W = c.width / kit.ink; kit.H = c.height / kit.ink; const dpr = globalThis.devicePixelRatio || 1; kit.touch = Math.ceil(44 * dpr / (s.scale || 1)); if (clear) ctx.clearRect(0, 0, kit.W, kit.H);
    hits = []; words.clear(); fire = null; sideOf = 0; cur = ''; order = ['']; lamp = null; kit.missed = false; kit.tried = null; clips.length = 0; region = null; if (kit.watch) kit.watch.length = 0;
    // One press a frame, so that nothing is pressed on a page that isn't there yet.
    while (events.length) { const e = events.shift(); if (e.kind) { pointed(e); if (fire !== null || kit.missed) break; continue; } if (e.n === 'up' || e.n === 'down' || e.n === 'left' || e.n === 'right') { go(e.n); if (focus === null) words.add(e.n); break; } if (e.n === 'ok') { const h = last.find(h => h.id === focus && h.layer === top); if (h) hit(h); else words.add('ok'); break; } words.add(e.n); break; }
  };
  kit.end = () => {
    const now = order.at(-1); if (now !== top) { if (order.includes(top)) remembered.set(top, focus); else remembered.delete(top); top = now; focus = remembered.get(top) ?? null; held = drag = null; events = []; } last = hits; const mine = last.filter(h => h.layer === top && h.nav); if (wish !== null) { if (mine.some(h => h.id === wish)) { focus = wish; wish = null; reveal = true; } else if (--wishes < 0) wish = null; } if (!mine.some(h => h.id === focus)) { const f = mine.find(h => h.first) ?? mine[0]; focus = f?.id ?? null; if (f) reveal = true; }
    if (reveal) { reveal = false; const h = mine.find(h => h.id === focus), r = h?.region && regions.get(h.region); if (r) { const y = h.y - r.y + Math.round(r.pos), pad = Math.min(12, h.h / 2); if (y - pad < r.target) r.target = Math.max(0, y - pad); else if (y + h.h + pad > r.target + r.h) r.target = Math.min(r.most, y + h.h + pad - r.h); } }
    if (lamp && (!lamp.clip || inside(lamp.clip, lamp.clip.x, lamp.y + 7))) { glow += (lamp.y - glow) * Math.min(1, kit.dt * 26); if (Math.abs(glow - lamp.y) > 160 || Math.abs(glow - lamp.y) < 1) glow = lamp.y; const x = Math.max(6, lamp.x); kit.light(x, glow + 8, 14, { alpha: .34 }); kit.icon('lamp', x - 5, glow + Math.round(Math.sin(kit.t * 4) * .9)); }
    for (const [id, r] of regions) if (kit.t - r.seen > 2) regions.delete(id);
  };
  /** Forget the focus of a layer that has closed. */
  kit.forget = id => { remembered.delete(id); if (top === id) focus = null; };
  return kit;
}
