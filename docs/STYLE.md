# Looking like the same game

The director, 1 January: the whole world covered in our grass, and it should still look like FFXIV, only another game mode.

Two zones were measured, a grassy mountain and a tropical island. The numbers are averages and ranges, nothing from the game's files is in here. Where a rule is judgement it says so. Snow, desert, towns, people and the interface were not measured.

**What we share is light, palette, gloss and amount of detail. Every shape, plant, creature, name and sign stays our own design.** Don't rebuild a plant, a creature or a window of FFXIV, not even changed a little.

## The world in numbers (sRGB, before light)
| | Hue | Saturation | Brightness (largest channel) |
| --- | --- | --- | --- |
| Grassy ground | 35 to 80 | .35 to .65 | .19 to .44 |
| Earth | 25 to 45 | .40 to .75 | .20 to .53 |
| Stone, rock | 35 to 55 | .02 to .45 | .23 to .55 |
| Sand | 37 | .24 | .76 |
| Wood, trunks | 30 to 50 | .30 to .60 | .32 to .48 |
| Plants, foot | 35 to 105 | .25 to .75 | .20 to .40 (one pale kind .71) |
| Plants, tips | 30 to 95, mostly 55 to 80 | .35 to .83 | .31 to .64 |

- **Everything leans warm.** Greens are olive. Blue green and lime are rare.
- **Matt.** Ground materials mostly carry a shine (F0) of .015, a third to a half of what ours had. Their gloss varies over a surface far more than its strength.
- **Detail is painted in, not modelled.** Ground relief tilts 14 to 31 degrees on average (sand 3, moss 38). Plants have no relief at all: brightness alone draws them.
- **Contrast inside one material** is mild: brightness varies by .06 to .17 (standard deviation).
- Plants have some 100 to 600 painted dots to a yalm. Finer detail than about 2 millimetres looks like another game.

## Rules
**Grass and flowers.** Hue 55 to 80 unless the ground says otherwise. Foot as bright as the ground, tip about twice that. Tips get brighter, not yellower. Broad blades (1.5 to 2.5 cm), crisp edges, clumps with gaps. The game sets about one clump to a square yalm; ours is denser on purpose. No sparkle. Petals at most .55 saturated. Nothing glows in a meadow.

**Thickets** are a place where the meadow itself grows wilder, not something laid on it. They stand out by height (up to one and a half times the meadow), by one accent colour in drifts, and by a faint point of light in each head at night. Not by a greener green. Accent: at most .65 saturated by day. Their sward has the meadow's hues.

**Kith.** At most .6 saturated over large areas, one accent may go further.
| | Roughness | F0 |
| --- | --- | --- |
| Fur, feather, cloth | .66 to .88 | .022 to .026 |
| Skin | .60 | .028 |
| Shell, horn, scale | .47 to .52 | .034 to .036 |
| Wet skin | .33 | .038 |
| Stone, clay, bark, moss | .80 to .95 | .016 to .022 |
| Metal | .38 | its own colour |
Judgement: a highlight is broad and soft. Only eyes, metal and ice may have a small bright one. The edge light is the sky's colour, never white, and weaker than the sun. No outline. Shade where parts meet is soft and warm. Fur shows as tufts and tone; single hairs only within three yalms.

**Lanterns** (judgement). Worn brass, wood and paper, roughness over .45, warm light within .7 to 1 brightness. The flame is small, its light on the surroundings does the work.

**Screens** (judgement). Quiet dark panels, thin warm edges, little saturation, one accent at a time. Our own frames and signs, in the same calm and at the same text sizes as what is beside them.

## Should the meadow use the zone's own plant models? No
- **Look:** they are large clumps (1.3 to 7.3 yalms wide), made to stand about one to a yalm. Set thicker, the same few shapes repeat and cut through each other.
- **Cost:** 12 to 1248 triangles each, and a texture of up to 4096 x 4096 per material, mostly see-through: 54 to 94% of their surface is cut away. Thick fields of that are overdraw, the one thing we can't afford. Our blades have no empty area.
- **Work:** reading vertex declarations, half floats, materials and block compressed textures, an alpha tested path with mip care, our own wind and levels of detail. Two to three times the painter we have, for a field that looks less ours.
- **Rights:** they are the game's art. The game already draws them where its artists put them. We leave them there, and our own plants grow between.
- What we do take, on the player's PC only: where plants stand (so that ours leave them room), the height and the average colour of the ground.

## To do
- **Grass engineer:** ground colour is the key. Average each material's colour over at least 4 yalms, or the blades pick up pebbles.
- **Sculptors:** kith 42 and 46 to 47 are the most saturated large surfaces. Take a tenth off their main colour the next time they are baked. 15's eyes are large for its head.
- **Folk:** bring people to the kith's shader and materials: cloth .88, skin .60. The black outlines go.
- **Battle marks:** rings and flashes are flat and neon beside the world. Brightness down a fifth, soft edges, and lit by the hour of the day.
- **Lanterns:** share the kith's metal, no white highlights, a small pool of light on the ground at night.
- **Screens:** warm the greys, one accent a screen, drop shadows instead of outlines. Check beside the real interface with the director's own screenshots.
- **Everybody:** judge in the real game. The pictures here are our own preview light.
