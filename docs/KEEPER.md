# Making your Keeper (31 December, 13:12, the director)

"show me the main character both female and male id like to also have 10 hairs, 10 facial hairs, 10 started outfits to choose from and each part can be coloured also 3 body types per gender"

Look: docs/CHARACTERS.md, section "finer". One method for all: hero's shaded forms (game/tools/draw/form.py, keeper.py), double detail. All designs our own. Serious, handsome, worn by weather and work; women as practical and strong as men, clothed for the road, no pin-ups.

## The choices
- **Bodies (6):** man lean, athletic, broad (`m1 m2 m3`); woman lean, athletic, broad (`f1 f2 f3`). Real differences in shoulders, chest, waist, hips, limbs and stance, clear at game size; two heads (man, woman).
- **Hair (10, all for both):** 1 cropped, 2 swept back, 3 tousled, 4 long and loose, 5 long braid, 6 tied back, 7 curls, 8 locs, 9 shaved sides with a crest, 10 chin-length. (And bald, for free.)
- **Facial hair (10):** 1 stubble, 2 moustache, 3 handlebar, 4 goatee, 5 short beard, 6 full beard, 7 long beard, 8 braided beard, 9 side whiskers, 10 moustache and chin tuft. (And none.)
- **Starter outfits (10, each cut for all six bodies):**
  1 Road Warden: long blue coat, layered steel pauldron, half cloak. 2 Forester: hooded cloak, leather jerkin, bracers. 3 Border Guard: brigandine, gorget, padded skirt. 4 Courier: short jacket, scarf, satchel, tall soft boots. 5 Quarry Hand: heavy leather apron-harness, rolled sleeves, thick gloves. 6 River Guide: oilskin coat, rope belt, high collar. 7 Drover: fur mantle, thick wool, wraps on the legs. 8 Scholar: long buttoned robe-coat, book straps, stole. 9 Duellist: fitted doublet, short cape on one side, high boots. 10 Pilgrim: wrapped tunic, broad sash, hood down, staff-worn hands.
  Ten different outlines: tell them apart as black shapes. The lantern is always in the left hand.
- **Colours, each on its own:** skin, hair, facial hair (follows the hair until changed), eyes, main cloth, second cloth, leather, metal. At least 12 good choices each (skin 12 natural tones, metal 6).

## How it is stored
- Zones: `skin hair beard eyes main trim leather metal`. Each has ONE base ramp of 8 exact colours, reserved for that zone and the same in every sheet (`game/art/keeper.json`: `base` and `options`). The game swaps those exact colours. So an in-between pixel never mixes two zones: it takes a tone of one of them. Outline, white of the eye, lantern glass and glow are fixed colours.
- `keeper/<body>-<outfit>` (60 sheets): body, bald head and outfit together with the lantern; idle 4, walk 6 frames and the other movements today's keeper sheets have; five faces; `"dense": 2`. For every frame the atlas gives `head: [x, y]`, the point on the skull where hair sits.
- `keeper/hair-<n>-<m|f>` and `keeper/beard-<n>-<m|f>`: five faces, frames for rest and sway (long ones), set on that point. Hair has two layers, `under` (behind the body) and `over` (in front), split by facing.
- Draw order: hair under, body and outfit, beard, hair over.
- Portraits the same way at 128x128: a man's and a woman's head, 10 hairs, 10 beards, 10 collars, same zones.

## Who
hero: bodies, heads, movement, the tool that joins parts, outfit 1. sprites: outfits 2 to 5. tailor: outfits 6 to 10. barber: hair and facial hair. faces: portraits. creator: the page and the joining and colouring in the game.
Each works in his own files under game/tools/draw/ (`outfit_<n>.py`, `hair.py`, `beard.py`) so nothing collides; hero owns form.py and keeper.py.

## The files, exactly (creator)
`python3 game/tools/keeper/bake.py` makes all of them from the drawings in `game/tools/draw` and `game/art/face`, into `game/art/keeper/` with its own `atlas.json`. After a change to one part only that one is needed: `bake.py m2-1`, `bake.py hair-5-f beard-3-m`, `bake.py missing` goes on after a stopped bake, `bake.py face` (after `game/tools/faces/export.py`). What is missing there is not offered in the game; nothing in the code changes. `node game/tests/keeper.mjs` checks every sheet and how they join, `node game/tests/keeper.mjs keeper/m2-1` one of them.

**Colours:** `game/art/keeper.json`, written by `game/tools/keeper/colours.py`: `base` (eight steps for each zone) and `line` (its outline) are taken from `ZONES` in `game/tools/draw/form.py`; the choices in `options` are kept there, and in `outfits` the colours each outfit has when it is new. The outline follows the choice: its darkest step at 56 in 100. The portraits are painted with ramps of their own; `bake.py` turns each step into the nearest of ours. Every pixel is fully opaque or fully empty. Eyebrows are `hair`, the iris is `eyes`.

| Atlas name | How many | Frames |
| --- | --- | --- |
| `keeper/<m1 m2 m3 f1 f2 f3>-<1..10>` | 60 | `faces: 5`, `dense: 2`, `foot: [x, y]`, `head`, `anims`: idle, walk, run, hold, throw, sit, talk |
| `keeper/hair-<1..10>-<m f>`, `keeper/beard-<1..10>-<m f>` | 40 | `faces: 5`, `dense: 2`, `head`, `anims`: `rest` and, if it moves, `sway`; `under` for the layer behind the body |
| `portrait/keeper-head-<m f>` | 2 | 128x128, `moods`: plain, glad, sad, cross |
| `portrait/keeper-hair-<1..10>-<m f>`, `portrait/keeper-beard-<1..10>-<m f>`, `portrait/keeper-collar-<1..10>`, `portrait/keeper-ground` | 51 | 128x128, in their place on the picture; one frame, or one for each mood; `under` for a layer behind the head |

- Rows are as everywhere: the row of an animation, then s, se, e, ne, n. West is mirrored. `col`, if there is one, is the column an animation begins at, where several share their rows.
- `glow`: the exact colours that keep their own light at night, the lantern's flame (`glow` in form.py). No choice of colour may be one of them.
- `head` of a body: `{ "idle": [ [[x, y], one for each frame], one list for each face ], "walk": ... }`, the crown, in pixels from the frame's own corner. Animations that share rows share their points.
- `head` of a hair or beard: `[x, y]`, the pixel of its own frame that lies on the crown.
- `under: n` means that the same frames, n rows further down, are the layer behind the body.
- `rest` is shown while standing, sitting and talking, `sway` while walking, running and throwing, spread over the frames of the body. An animation with the body's own name (`run`) comes before both.
- A collar or beard may have `-m` and `-f`, or neither.
- Body frames at most 117 high: 35 rows of them just fit 4096, the most some phones can take. Where hair makes a finished sheet higher than the machine can take, talking, sitting and the like show the standing rows.
- Order: hair under, body with outfit, beard, hair over. In a portrait: ground, collar under, hair under, head, collar, beard, hair over.
