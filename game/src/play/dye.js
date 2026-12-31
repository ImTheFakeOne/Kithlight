// The Keeper you made: swaps the exact colours of a sheet for the chosen ones, on a copy. pal is art/keeper.json, look is { body, hair, skin, hue, coat }.
const hexes = c => [1, 3, 5].map(i => parseInt(c.slice(i, i + 2), 16));
export function dye(im, pal, look) {
  const c = document.createElement("canvas"); c.width = im.width; c.height = im.height; const g = c.getContext("2d", { willReadFrequently: true }); g.drawImage(im, 0, 0); const d = g.getImageData(0, 0, c.width, c.height), a = d.data, to = new Map();
  for (const [part, choice] of [["skin", look.skin], ["hair", look.hue], ["coat", look.coat]]) { const set = pal.options[part][choice]; if (set) pal.base[part].forEach((k, i) => { const [r, h, b] = hexes(k); to.set(r << 16 | h << 8 | b, hexes(set[i])); }); }
  for (let i = 0; i < a.length; i += 4) { const t = a[i + 3] && to.get(a[i] << 16 | a[i + 1] << 8 | a[i + 2]); if (t) { a[i] = t[0]; a[i + 1] = t[1]; a[i + 2] = t[2]; } } g.putImageData(d, 0, 0); return c;
}
