# Where the meadow grows

`MeadowMap` reads the player's own FFXIV files on a thread of its own and makes `MeadowTile`s: height, cover, kind and colour of the ground, and FFXIV's own plants. Nothing of those files is in this repository. The tests write a zone of their own in the same formats (`tests/MeadowTest/MadeUp.cs`).

- `GameBytes`, `MeadowFiles`: the readers. Every look at a file is checked; a strange file means no meadow there.
- `MeadowWords`: what a texture's name says. `MeadowLand`: one zone, from files to tiles. `MeadowMap`: thread, order, memory.
- `src/Kithlight/Game/GameFiles.cs`: the files themselves, through Lumina.

## What the files hold (read from the bytes of two zones)
Little endian. `<zone>` is "bg/" and TerritoryType.Bg up to "/level/".
- `<zone>/grass/grass_zone_data.gzd`: "dzg\0"; at 8 three u16, the number of squares in each of three layers; at 15 the number of plant models; model names of 256 bytes from 0x7C; then 20 bytes for each square: centre (3 floats), radius, layer, z, y, x (a byte each).
- `<zone>/grass/XXX_YYY_ZZZ_h.ggd`, `_m`, `_l`: the plants of one square of 32 yalms. The three files hold different plants: all of them together are what FFXIV shows near by. " dgg"; at 8 the number of blocks; at 12 where they begin (numbers past the count are rubbish); at 0x44 the centre. A block: "dgs\0", low and high corner, 36 u16 (how many of each plant), and from byte 100 on 26 bytes for each plant, as halves: place from the centre (3), turn (4), height, width, two more; then 4 bytes, the first of them which of 8 pictures. Plants 0 to 2 are cards with the zone's `_grass1..3.tex`, from 3 on the models. Cards are sunk by a tenth of their height.
- `<zone>/bgplate/terrain.tera`: at 4 the number of plates and their size (128); from 52 on x and z of each as i16. Plate n is `NNNN.mdl`, its own middle in the middle of its square.
- A material `name.mtrl` blends two textures by the alpha of the vertex colours. `name_bgs0` and `name_bgs1` are those pieces of ground where only the first or only the second shows, and name that one as their only texture. So a material's own name says little, and its textures' names a lot.
- Red, green and blue of the vertex colours are the same .5 on all green ground. One family of materials carries .25 beside pieces without colours, so grey is not darkness. Only a hue is taken over.
- `<zone>/level/bg.lgb`: layers of placed parts, with place, turn, scale and model. Water is such a part, with `wat` in its name.

## Where grass belongs
1. FFXIV's plants come first. In some plates of the zone every texture of every material is asked how many plants it carries of those due to it by its area. Textures turned out to be either meadow (three quarters of their due and more) or not (a third and less), whatever they are called: a "grass" can be a trodden path, a "soil" a meadow.
2. Near FFXIV's plants the same question is asked within 14 yalms. Where the answer is in between (paths with overgrown edges), only spots with enough plants count. Specks go.
3. Where nobody planted, the texture's standing in the whole zone counts, then its name, then whether it is green.
4. Nothing on stone, rock, wood, floors, water, slopes over about 40 degrees, or without ground. Edges are soft for a yalm or two.

## How sure the words are
Seen in two zones, where the plants confirm them: grs (grass), soi (earth or leaves), stn, rck, min (stone), san (sand), trk, wod (bark, wood), mos (moss). That the names exist in other zones was found by asking the file index: many zones use these three letters; the first zones, and a good part of those after them, have four (gras, soil, ston, rock, wall, snow, sand, moss, road, grnd). What those show is taken from the word, nobody has looked at them. "grnd" says nothing, and there FFXIV's plants or the colour have to tell. Words like lef, snw, kusa or koke are guesses.

## What the map can't know
It knows terrain and water, nothing else: bridges, floors, houses, stairs, rocks, tree trunks, carts and fences stand on it as parts of their own. Before anything is planted, the live game has to be asked by ray from above each spot whether something lies between the ground and a yalm or so over it. Water inside shared groups (.sgb) or with an unknown name isn't seen either.
Where ground lies over ground, a tile has one layer: the one with most of FFXIV's plants, otherwise the topmost. In a cave or under an arch the height is that of the roof, so compare it with the player's own height before drawing.
