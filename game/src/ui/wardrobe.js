// The Keeper you made, drawn by the kit. keeper comes from play/keeper-look.js, a look is { body, hair, beard, outfit, colours }. One pixel of the drawing is one pixel of the interface, or `scale` of them.
import { makeCanvas } from './kit.js';
import { put as fine, sizeOf } from './fine.js';
export function createWardrobe(kit, keeper) {
  const wait = (x, y, w, h) => { for (let i = 0; i < 3; i++) kit.rect(x + (w >> 1) - 7 + i * 6, y + (h >> 1), 2, 2, 'earth4', Math.floor(kit.t * 4) % 3 === i ? 1 : .4); };
  const put = (c, x, y, s = 1) => kit.ctx.drawImage(c, Math.round(x), Math.round(y), c.width * s, c.height * s), chips = new Map();
  const frameOf = (look, o) => { const a = keeper.animOf(look, o.anim ?? 'idle'); return o.frame ?? Math.floor((o.t ?? kit.t) * a.fps) % a.frames; };
  const W = {
    keeper, have: keeper.have, names: keeper.names, fit: keeper.fit,
    /** Standing with its feet at x, y. o: anim, face, t or frame, scale. */
    figure(look, x, y, o = {}) { const f = keeper.figure(look, o.anim, o.face, frameOf(look, o)), s = o.scale ?? 1; if (f) put(f.canvas, x - f.x * s, y - f.y * s, s); return !!f; },
    /** Its head in the middle of a box. dy moves it down. The head point is the crown, a head is about 24 high. */
    head(look, x, y, w, h, o = {}) { const f = keeper.figure(look, 'idle', o.face ?? 's', 0); kit.clip(x, y, w, h, () => { if (f) put(f.canvas, x + (w >> 1) - f.head[0], y + (h >> 1) - 11 - f.head[1] + (o.dy ?? 0)); else wait(x, y, w, h); }); return !!f; },
    /** All of it in a box, or from the crown down if the box is lower. */
    whole(look, x, y, w, h, o = {}) { const f = keeper.figure(look, 'idle', o.face ?? 's', 0); kit.clip(x, y, w, h, () => { if (f) put(f.canvas, x + (w >> 1) - f.x, y + Math.max(h - 13 - f.y, 10 - f.head[1])); else wait(x, y, w, h); }); return !!f; },
    face(look, x, y, mood = 'plain') { const c = keeper.face(look, mood); if (c) put(c, x, y); return !!c; },
    /** The middle of the face, for a small frame. */
    closeUp(look, x, y, w, h, mood) { const c = keeper.face(look, mood), d = c && { w: c.width, h: c.height, foot: [0, 0], dense: 2 }; if (c) kit.clip(x, y, w, h, () => { const z = sizeOf(d); fine(kit.ctx, c, d, 0, 0, x + Math.round((w - z.w) / 2), y + Math.round(h * .5 - z.h * .46), kit.ink); }); else W.head(look, x, y, w, h); return true; },
    /** A colour to choose: its light, its middle and its shade. */
    chip(zone, name, x, y, w, h) {
      const k = `${zone}|${name}|${w}|${h}`; let c = chips.get(k); if (!c) {
        const set = keeper.pal.options[zone][name] ?? keeper.pal.base[zone], skin = zone === 'skin'; c = makeCanvas(w, h); const g = c.getContext('2d'), box = (q, a, b, u, v) => { g.fillStyle = q; g.fillRect(a, b, u, v); }; box(kit.colour('ink2'), 1, 0, w - 2, h); box(kit.colour('ink2'), 0, 1, w, h - 2); box(set[skin ? 5 : 4], 1, 1, w - 2, h - 2); const lo = Math.max(2, Math.round(h * .28)), hi = Math.max(1, Math.round(h * .2)); box(set[skin ? 3 : 2], 1, h - 1 - lo, w - 2, lo); box(set[skin ? 6 : 6], 1, 1, w - 2, hi); if (zone === 'metal') { box(set[7], 2, 1, Math.max(2, w >> 2), hi + 1); } if (w > 8) for (let i = 1; i < w - 1; i += 2) { box(set[skin ? 3 : 2], i, h - 2 - lo, 1, 1); box(set[6], i, 1 + hi, 1, 1); }
        if (chips.size > 400) chips.clear(); chips.set(k, c);
      } kit.ctx.drawImage(c, Math.round(x), Math.round(y));
    },
    /** Asks for the pictures of everything on offer for this body, so that they are there when they are looked at. */
    warm(look) { const l = keeper.fit(look); keeper.need(l).then(() => { for (const hair of keeper.have.hair) keeper.need({ ...l, hair }); for (const beard of keeper.have.beard) keeper.need({ ...l, beard }); for (const outfit of keeper.have.outfits(l.body)) keeper.need({ ...l, outfit }); }); },
  };
  return W;
}
