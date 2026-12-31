# Kithlight, the game

31 December: the director wants Kithlight out of FFXIV and into a game of its own. "Instead of being 3D I want it to be more like Pokémon art style but more like Drakantos the game, something pixel ... but also I'd love to keep some 3D elements if possible." Playable from an artifact link. First goal: one town and one route. The FFXIV plugin is frozen at 0.6.0.

Everything is our own: we follow how the genre works, never another game's names, looks, words, maps or music. **Nothing of FFXIV comes along**: no place names, maps, people, lore, jobs or terms.

## What it is
You are a Keeper. Kith live on the sheltered side of the land, the Lee, and only a Keeper's lantern shows them. You walk, meet kith in thickets and in the open, battle, befriend them with lanterns, and find out why forty Keepers put their lights down in one night. `docs/STORY.md` holds the story; its places get names of our own.

## The look
- Rich, detailed 16-bit style pixel art seen from above at a slant, warm and lively, with real 3D under it: ground with height, cliffs, houses, trees, light, long shadows, water, all drawn into one small picture and enlarged in whole steps. One pixel size everywhere: sprites, world, effects and letters.
- **The small picture is 360 pixels high** (width follows the window), enlarged by a whole number with hard pixels: 3x on 1080p, 4x on 1440p. On odd window sizes the small picture gets a little taller or wider, never blurred.
- **One world unit is 24 pixels.** A grown Keeper is about 40 pixels tall. Camera: orthographic, fixed direction (looking north), 45 degrees down. North is -Z, east +X, up +Y. It moves in whole pixels.
- Sprites stand upright facing the camera, drawn 1:1. They are lit by the scene's colour and cast a shadow. Dark outline in the sprite's own hue, never pure black. Light from the upper left by day.
- Time of day: morning, day, dusk, night. Lamps, windows and lanterns glow.
- Palette: a master palette of about 64 colours in `game/art/palette.json`, owned by the pixel artist. World textures and sprites are made from it.

## How it's built
- Plain JavaScript modules, no bundling, no framework. three.js 0.17x from `cdn.jsdelivr.net/npm/three@<exact>/build/three.module.js` through an import map; for tests here a local copy in `game/lib` (not published).
- It's published as an artifact: relative paths only, no request to other sites, no alert/prompt/confirm, sound only after a click, localStorage in try/catch. Total under 40 MB, first load under 6 MB, 60 fps on an ordinary laptop.
- Works with keyboard (WASD/arrows, E or Space, Tab, Esc) and touch.

## Seams
**Map** (`src/world/<id>.js`, default export):
```
{ id, name, w, h, levels:[2,5],
  height: ["0001122", ...],        // h rows of w digits, steps of 1 unit; a change of 1+ is a cliff unless a stair or slope prop joins it
  ground: ["ggppg..", ...],        // h rows of w letters
  legend: { g:"grass", p:"path", w:"water", ... },
  props:   [{ kind:"house-baker", x, z, turn:0, ... }],     // x,z may be fractions; kinds from src/engine/props.js
  thickets:[{ id, kind:"lanterngrass", cells:[[x,z],...] }],
  people:  [{ id, name, sheet:"folk/hodge", x, z, face:"s", walk?:[[x,z],...] }],
  exits:   [{ x, z, w, h, to:"map id", at:[x,z], face }],
  signs, lamps, spawns:[{ species, weight, min, max, time? }], music }
```
Cell (x,z) covers x..x+1, z..z+1. Row 0 is the north edge.
**Engine** (`src/engine/engine.js`): `createEngine(canvas, { atlasUrl, base, quality:'auto'|'high'|'low', decor:0..1 })` gives
`await setMap(map)`, `setTime(hour)`, `follow(x,z)`, `lookAt(x,z,seconds)`, `lookBack(seconds)`, `zoom(level)` (whole steps nearer or farther), `addSprite({sheet,x,z,y?,face,anim,scale?,glow?,main?})` returning a handle `{x,y,z,face,anim,play(anim,then),tint:[r,g,b],alpha,flash,hidden,setSheet(name),remove()}`, `setSheet(name,canvas)`, `walkers([{x,z,r}])`, `stir(thicketId,x,z,strength)`, `burst(kind,x,y,z,{count,colour,colours,spread,up,size,life})` (leaves, sparks, dust, motes, drops, smoke, snow, shade, stones, hearts), `addLight({x,y,z,colour,radius,flicker,power})` with `remove()`, `clearView([{x,z,r}])`, `openGate(id,open)`, `shake`, `flash(amount,colour)`, `fade(amount,colour)`, `project(x,y,z)` to small-picture pixels, `unproject(px,py)`, `heightAt(x,z)`, `solid(x,z,from)`, `render(dt)` with dt in seconds, `size {w,h,scale}`, `overlay` (a 2D canvas the same size as the small picture, for text and menus in the same pixels; it is cleared when the window changes, see `onresize`), `stats`, `dispose()`.

How the engine draws, for everyone who makes something for it:
- **Up, along and across are all 24 px a unit.** The camera is a true 45 degree one, but its picture is stretched upwards by the square root of two. So screen y = 24 * (z - y): a ground cell is square, a wall 3 high is 72 px, a sprite is 1:1, and every painting keeps its pixels. Only tops and south faces are seen. A roof that rises 1 while going back 1 covers 48 px.
- A step of 1 hides 1 cell of ground north of it; a house 5 high hides 5 cells behind it. The followed sprite (`main`, else whoever stands where the camera follows) shows there as a dark silhouette.
- The camera and every sprite land on whole small pixels. The rest of the movement is a shift of the enlarged picture, so scrolling is smooth; the walker itself may be off by half a small pixel.
- The small picture is as near 360 high as whole steps allow, never narrower than 320 (a phone held upright gets a tall one). Menus have to fit 320 x 262.
- Colours are the painted ones at noon; shade is darker and cooler. Light is worked out once for each small pixel from two pictures (colour with glow, direction with kind), so a lamp costs no extra drawing.
- Cliff lines and shores are cut by the pixel, up to 6 px off the cell line. Walking goes by cells. Where a river crosses an edge the engine draws falls. In maps with `inside:true` it draws the back wall (2 high) and the rims.
- Loose tree `scale` only picks another drawing, since scaling would break the pixels.
- Built maps are kept (the last four), so a door back costs nothing. Always give the same map object.
- `node game/tests/engine.mjs` proves scrolling, depth, silhouettes, thickets, sizes, a lost picture and memory. `tests/look.html?map=bidewell&hour=19&x=22&z=26&atlas=1&sheet=folk/keeper` shows any place.
**Sprites** (`art/atlas.json`): `{ "folk/hodge": { image:"art/folk-hodge.png", w, h, foot:[x,y], anims:{ idle:{row,frames,fps,loop}, walk:{...} }, faces:5 } }`. Five faces are drawn, one block of rows each, in the order s, se, e, ne, n; west is mirrored. Kith sheets are `kith/<number>`, with idle, walk, attack, hurt, faint, and a `portrait`.
**Rules** (`src/rules/*.js`): the C# rules of the plugin, the same results for the same seed. Data in `data/*.json`, written by a C# tool from the original so they never drift.

## House rules
Each file has one owner. Small commits. Look at your own work in a real picture before calling it done. Report honestly what isn't checked.

## Looking at it
`node game/tests/shot.mjs <page under game/> <out.png> [width height] [wait ms] [script]` takes a real picture in Chrome (slow software graphics here, so judge looks, not speed) and prints errors. `open()` in the same file drives the page from a test. three.js is pinned at 0.180.0.
