# Props: what there is

x,z is the middle of the footprint; sizes are width (east-west) x depth (north-south) in units. The front faces south, always: `turn` is only honoured where it is listed. `solid` follows the painted foot, so there is often a walkable strip in front of a house for its step and pots.
`seed: 0,1,2...` picks another painting where "seeds" is given. More different paintings cost picture space; the same kind and options cost nothing.

## Houses
| kind | size | what |
| --- | --- | --- |
| house-rest | 9x6 | The Keeper's rest house. Blue roof, tall gable with balcony, big lantern on a bracket. Door at x -1.9, stand at z +3.2 |
| house-lantern | 7x5 | Lantern shop. Plum and teal, shop window, lanterns hung along the eave. Door at x +2 |
| house-baker | 8x5 | Bakery. Thick thatch, stone front, awning, loaves in the window. Door at x -2.1 |
| house-laundry | 7x5 | Laundry. Boards and a tin-blue roof, tubs, a barrel. Door at x +1.7 |
| house-a | 6x5 | Cottage. Red tiles, gable to the street, crooked. Door at x -1.2 |
| house-b | 7x5 | Cottage. Thatch pulled low over two round windows. Door at x 0 |
| house-c | 5x5 | Cottage. Narrow, two floors, green roof, ivy. Door at x +.9 |
| house-boat | 6x5 | Boathouse. Weathered boards, big double doors, oars, net |
| house-hall | 9x6 | Small hall. Bell turret, tall windows, double door at x 0 |
| oven | 2x2 | Outdoor brick oven, always glowing |

## Trees and plants
| kind | size | options |
| --- | --- | --- |
| tree-great | 3x3 trunk, crown 11 wide, 7 high | `lanterns: true` hangs small lanterns in it. `ring: true` puts the bench ring round it (5x4) |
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
| stair | w x d | `w` 1-8, `d` 1, `rise` 1, `up` "n" "s" "e" "w", `style` "stone" or "wood" |
| bridge-wood | w x d, 4x5 | `w`,`d`, `along` "ns" or "ew". Deck at y .17 |
| bridge-stone | w x d, 4x6 | the same |
| jetty | w x d, 2x3 | the same as bridge-wood, no rails, posts in the water |
| stepping-stone | 1x1 | seeds 0-1 |
| plank | 1 x d | |
| fence | 1x1, joins | `turn` 90 for north-south, seeds 0-2 |
| wall | 1x1, low stone wall, joins | `turn` 90, seeds 0-1 |
| gate-wood | 3x1 | `open: true` |
| gatepost | 1x1 | |
| gate-arch | 5x1 | the town's gate, open 3 wide, two lanterns |

## Town
| kind | size | options |
| --- | --- | --- |
| lamp-dead | 1x1, 4 high | Wickway lamp. `lit: true` for lit |
| lamp-post | 1x1, 2.6 high | small town lamp |
| lantern-string | w x 1 | `w` 4-8, posts at both ends; `posts: false` to hang it between houses |
| well 2x2, bench 2x1, table 2x1, chair 1x1, market-stall 3x2 (seeds 0-1), cart 3x2 (`broken: true`), barrel, crate (seeds 0-1), sacks, planter, pots, beehive, scarecrow, firepit, haystack 2x2, letterbox, notice 2x1 | | |
| sign | 1x1 | signpost with an arm; `arms: 2` |
| washing-line | 4x1 | seeds 0-1 |
| rowboat | 3x2 | on water or land |
| string-post, chalk (flat, 2x2) | 1x1 | seeds |

## Inside
bed 2x2, stove 2x1, counter (`w`) x1, shelf 2x1, bookcase 2x1, table, chair, rug (flat, 3x2), lantern-rack 2x1, window (on a wall, 1 wide), stair-in 2x2, hook, door-mat (flat, 1x1).

## Ground
grass, meadow, path, dirt, cobble, sand, field, forest, moss, stone, water, deep, plank, floor-wood, floor-stone. Cliff faces: earth (default), stone.
