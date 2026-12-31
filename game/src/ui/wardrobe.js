// The Keeper you made, in their own colours. look: { body, hair, skin, hue, coat }, all keys of art/keeper.json.
import { dye } from '../play/dye.js';
export function createWardrobe(kit, pal) {
  const made = new Map(), dyed = (name, look) => {
    const d = kit.atlas[name]; if (!d) return null; const k = `${d.image}|${look.skin}|${look.hue}|${look.coat}`; if (made.has(k)) return made.get(k); const p = kit.picture(d.image); if (!p.ok) return null; if (made.size > 60) made.delete(made.keys().next().value); const c = dye(p.image, pal, look); made.set(k, c); return c;
  };
  return {
    pal, options: { hair: pal.hairs, skin: Object.keys(pal.options.skin), hue: Object.keys(pal.options.hair), coat: Object.keys(pal.options.coat) },
    /** The colour that stands for a choice, for a swatch. */
    swatch: (part, choice) => pal.options[part === 'hue' ? 'hair' : part][choice][part === 'skin' ? 3 : 3], shade: (part, choice) => pal.options[part === 'hue' ? 'hair' : part][choice][1],
    figure(look, x, y, o = {}) { const n = `keeper/${look.body}-${look.hair}`, picture = dyed(n, look); return !!picture && kit.sprite(n, x, y, { ...o, picture }); },
    face(look, x, y, mood = 'plain') { const n = `portrait/keeper-${look.body}-${look.hair}`, picture = dyed(n, look); return !!picture && kit.portrait(n, x, y, { picture, mood }); },
  };
}
