# Props: what there is

x,z is the middle of the footprint; sizes are width (east-west) x depth (north-south) in units. The front faces south, always: `turn` is only honoured where it is listed. `solid` follows the painted foot, so there is often a walkable strip in front of a house for its step and pots.
`seed: 0,1,2...` picks another painting where "seeds" is given. More different paintings cost picture space; the same kind and options cost nothing.

## Houses
A door you may walk through has a red mat with a lamp on it and a lit lamp beside it. On by default for house-rest, house-lantern, house-baker and house-b (`enter: false` turns it off); the others take `enter: true`. house-boat always has its lamp lit, house-hall both.
| kind | size | what |
| --- | --- | --- |
| house-rest | 9x6 | The Keeper's rest house. Blue roof, tall gable with balcony, big lantern on a bracket. Door at x -1.9, stand at z +3.2 |
| house-lantern | 7x5 | Lantern shop. Violet roof, wide shop window, lanterns hung along the eave. Door at x +1.9 |
| house-baker | 8x5 | Bakery. Thick thatch, stone front, awning, loaves in the window. Door at x -2.1 |
| house-laundry | 7x5 | Laundry. Whitewashed boards, grey slates, a tub and a line of washing. Door at x +1.7 |
| house-a | 6x5 | Cottage. Red tiles, tall gable, lean-to. Door at x -1.45 |
| house-b | 7x5 | Cottage. Mossy thatch that lifts over the door, two round windows. Door at x 0 |
| house-c | 5x5 | Cottage. Narrow, two floors, green roof, ivy. Door at x +1.1 |
| house-boat | 6x5 | Boathouse. Weathered boards, big double doors, oars, net |
| house-hall | 9x6 | Small hall. Bell turret, tall windows, double door at x 0 |
| oven | 2x2 | Outdoor brick oven, always glowing |

## Trees and plants
| kind | size | options |
| --- | --- | --- |
| tree-great | 3x3 trunk, crown 11 wide, 7 high | `lanterns: true` hangs small lanterns in it (`lit: true` lights them). `ring: true` puts a half ring of bench in front (5x3) |
| tree-oak | 1x1, crown 4 | seeds 0-2 |
| tree-birch | 1x1, crown 3 | seeds 0-1 |
| tree-pine | 1x1, crown 3, 6 high | seeds 0-2 |
| tree-apple | 1x1, crown 3.4 | seeds 0-1 |
| tree-blossom | 1x1, crown 3.4 | |
| bush | 1x1 | seeds 0-2 (1 has roses) |
| hedge | 1x1, joins | `turn: 90` for north-south, seeds 0-1 |
| flowers | 1x1, walk through | seeds 0-5 |
| tallgrass | 1x1, walk through | seeds 0-2 (decoration; lanterngrass belongs to thickets) |
| reeds | 1x1, walk through | seeds 0-1 |
| lilypad | 1x1, on water | seeds 0-2 |
| mushrooms, stump, log (2x1), rock (1x1, seeds 0-2), boulder (2x2, seeds 0-1) | | |
| bramble | 2x2 | seeds 0-1 |
| bramble-wall | 8x2 | |

## Ways
| kind | size | options |
| --- | --- | --- |
| stair | w x d, as it lies on the ground | `rise` 1, `up` "n" "s" "e" "w", `style` "stone" or "wood" |
| bridge-wood | w x d, 4x5 | `w`,`d`, `along` "ns" or "ew". Deck at y .17 |
| bridge-stone | w x d, 4x6 | the same |
| jetty | w x d, 2x3 | the same as bridge-wood, no rails, posts in the water |
| stepping-stone | 1x1 | seeds 0-1 |
| plank | 1 x d | |
| waterfall | w x 1, 3x1 | moves. For a river going over a ledge 1 high: z half a unit south of the ledge, `y` the lower ground |
| fence | 1x1, joins | `turn` 90 for north-south, seeds 0-2 |
| wall | 1x1, low stone wall, joins | `turn` 90, seeds 0-1 |
| gate-wood | 3x1 | `open: true` |
| gatepost | 1x1 | |
| gate-arch | 5x1 | the town's gate, open 2.9 wide, two lanterns, `lit: true`. A gate-wood fits in it |

## Town
| kind | size | options |
| --- | --- | --- |
| lamp-dead | 1x1, 4 high | Wickway lamp. `lit: true` for lit |
| lamp-post | 1x1, 2.6 high | small town lamp, dark unless `lit: true` |
| lantern-string | w x 1 | `w` 4-8, posts at both ends; `posts: false` to hang it between houses, `lit: true` |
| well 2x2, bench 2x1, table 2x1, chair 1x1, market-stall 3x2 (seeds 0-1), cart 3x2 (`broken: true`), barrel, crate (seeds 0-1), sacks, planter, pots, beehive, scarecrow, firepit, haystack 2x2, letterbox, notice 2x1 | | |
| sign | 1x1 | signpost with an arm; `arms: 2` |
| washing-line | 4x1 | seeds 0-1 |
| rowboat | 3x2 | on water or land |
| string-post, chalk (flat, 2x2) | 1x1 | seeds |

## Inside
The back wall is 2 high. Things for the wall (window, picture) go at the wall's own z; furniture against it half a unit in front.
| kind | size | options |
| --- | --- | --- |
| hearth | 3x1 | big fire, mantel, kettle, candles |
| stove 2x1, bed 2x2 (seeds 0-2), curtain 2x1 (`open: true`, seeds 0-2), stair-in 2x2 | | |
| counter | w x 1 | `with: "inn"` kettle, pies and mugs; `"shop"` till and wrapping; `turn: 90` |
| shelf | 2x1 | `with: "jars"`, `"bread"`, `"plates"` |
| table | 2x1 | `with: "meal"`, `"pie"`, `"tea"` for two, `"dough"`, `"none"` |
| bookcase 2x1, chair, stool, armchair (seeds 0-2), kegs 2x1, clock, coat-stand, boots, rug 3x2 (seeds 0-2), door-mat | | |
| window 1x1, picture 1x1 (seeds 0-2), sunbeam 2x2 (`on: "stone"` for flagstones, z on a whole or half unit) | | |
| lantern-wall | w x 1 | a wall of lit lanterns, the eight kinds you can buy |
| lantern-stand 2x1 (seeds 0-1), lantern-case (the Everlight under glass), lantern-rack 2x1, workbench 3x1 | | |
| hook | 1x1 | Mr Ambler's bare hook, on its post |
| dough-cradle | 1x1 | Olwen's very old dough, tucked in |

The nine lanterns are drawn in `lanterns.js`: `lanternOf("paper" ... "everlight", lit)` gives a 17x21 picture, also good for menus.

## Ground
grass, meadow, path, dirt, cobble, sand, field, forest (also called woods), moss, stone, water, deep, plank, floor-wood, floor-stone. Cliff faces: earth (default), stone.

## For the engine
buildProp gives one mesh; the geometry is the same object for the same kind and options. Attributes: position, normal, uv, `sway` (pixels a corner may move in the wind), `always` (1: glows by day too). Material: `.map` and `.emissiveMap` are the one atlas of 2048x2048 (all maps together fill about 40%). `lights` may carry `always: true` (fires). `smoke` lists chimney tops. `deck` is the height of a bridge or jetty to walk on.
Look at everything: `node game/tests/shot.mjs "tests/props.html?set=houses&time=dusk" out.png 1920 1104` (sets: houses, nature, plants, town, small, ways, inside). Check: `node game/tests/props-check.mjs`.
