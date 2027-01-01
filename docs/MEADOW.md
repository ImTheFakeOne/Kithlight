# Where the meadow grows

`MeadowMap` reads the player's own FFXIV files on a thread of its own and makes `MeadowTile`s (32 yalms, a point every yalm) and `MeadowBroad`s (128 yalms, a point every 4): height, cover, kind and colour of the ground. Nothing of those files is in this repository. The tests write a zone of their own in the same formats (`tests/MapTest/MadeUp.cs`).

- `GameBytes`, `MeadowFiles`: the readers. Every look at a file is checked; a strange file means no meadow there.
- `PackedFiles`: unpacks single files out of FFXIV's archives. `src/Kithlight/Game/GameFiles.cs` asks Lumina where a file lies, and lets Lumina unpack whatever `PackedFiles` refuses.
- `MeadowWords`: what a texture's name says. `MeadowThings`: what stands on the ground. `MeadowLand`: one zone, from files to what is known of its earth. `MeadowLook`: from there to squares, on a `MeadowSheet`. `MeadowMap`: thread, order, memory. `MeadowDesk`: the large memory, kept from zone to zone.
- `source.Ask(x, z, out cover, out ground, out kind)`: what a finished tile says of one spot, for a few nanoseconds.

## Wide squares
Both sizes are made on a sheet with one value for every yalm, by the same code, so they can't disagree: a wide square then sums up its sheet. That costs about as much as four tiles, not sixteen, because the margin round a square and the reading are shared.
The first time anybody asks for a wide square, all of the zone's are made, asked for or not. Order: tiles within 128 yalms of the player, then wide squares and the other tiles by distance. A wide square whose plates are in memory goes a little before its turn.
Sums over an area (`MeadowSheet.Box`) are in whole numbers. With floats two sheets that overlap would differ in the last bit, and there would be seams.

## Memory
.NET stops everybody while it collects, and arrays over 85 KB are only collected together with everything else. So the map hardly allocates: a square costs its own 11 KB. Everything large lies on the `MeadowDesk` and goes from one zone to the next, 25 to 30 MB in all, wide squares of a large zone included (3 MB). Borrowed arrays go back with `Shelf.Back`; who forgets it only loses the saving.
`MeadowTile.Plants` is empty in the game, because nothing there uses it and it was the largest part. `MeadowLand.Open(..., plants: true)` fills it, for tools and tests.
`tests/HitchTest` prints every collection with GC=1.

## What the files hold (read from the bytes of two zones)
Little endian. `<zone>` is "bg/" and TerritoryType.Bg up to "/level/".
- `<zone>/grass/grass_zone_data.gzd`: "dzg\0"; at 8 three u16, the number of squares in each of three layers; at 15 the number of plant models; model names of 256 bytes from 0x7C; then 20 bytes for each square: centre (3 floats), radius, layer, z, y, x (a byte each).
- `<zone>/grass/XXX_YYY_ZZZ_h.ggd`, `_m`, `_l`: the plants of one square of 32 yalms. The three files hold different plants: all of them together are what FFXIV shows near by. " dgg"; at 8 the number of blocks; at 12 where they begin (numbers past the count are rubbish); at 0x44 the centre. A block: "dgs\0", low and high corner, 36 u16 (how many of each plant), and from byte 100 on 26 bytes for each plant, as halves: place from the centre (3), turn (4), height, width, two more; then 4 bytes, the first of them which of 8 pictures. Plants 0 to 2 are cards with the zone's `_grass1..3.tex`, from 3 on the models. Cards are sunk by a tenth of their height.
- `<zone>/bgplate/terrain.tera`: at 4 the number of plates and their size (128); from 52 on x and z of each as i16. Plate n is `NNNN.mdl`, its own middle in the middle of its square.
- A material `name.mtrl` blends two textures by the alpha of the vertex colours. `name_bgs0` and `name_bgs1` are those pieces of ground where only the first or only the second shows, and name that one as their only texture. So a material's own name says little, and its textures' names a lot.
- Red, green and blue of the vertex colours are the same .5 on all green ground. One family of materials carries .25 beside pieces without colours, so grey is not darkness. Only a hue is taken over.
- `<zone>/level/bg.lgb`: layers of placed parts. From byte 12 of a part: place, turn, scale (3 floats each), then where the model's name is, where its collision file's name is, and a number: 1 uses that file, 2 is a box round the model, 0 has none. Type 6 instead of 1 is a shared group: an `.sgb` file with layers of the same kind. Water is a part with `wat` in its name. The turn was checked for things turned about the upright axis only.
- `<zone>/collision/list.pcb`: a count, then from 32 on 32 bytes for each piece: number, low and high corner. Piece n is `trNNNN.pcb`: the ground as one walks on it, and much that was built into it. Files that are not in the list are far-off walls and are left alone.
- A `.pcb` file: from 16 on a tree of boxes. Each has where its two children are (from its own start), low and high corner, three u16 (packed corners, triangles, plain corners), the corners, and 12 bytes for each triangle: three corner numbers and what it is made of. The low four bits of that are the sound of a step: 1 earth, 2 grass, 4 stone, 5 rock or wood, 9 sand, 7 and 10 something hard. 99.8% of FFXIV's plants stand on 1 and 2.

## Where grass belongs
1. FFXIV's plants come first. In some plates of the zone every texture of every material is asked how many plants it carries of those due to it by its area. Textures turned out to be either meadow (three quarters of their due and more) or not (a third and less), whatever they are called: a "grass" can be a trodden path, a "soil" a meadow. What is called grass is only taken for a path after many missing plants, anything else after a few dozen.
2. Near FFXIV's plants the same question is asked within 14 yalms. Where the answer is in between (paths with overgrown edges), only spots with enough plants count. Specks go, unless the ground is plainly green: a flower bed is small as well.
3. Where nobody planted, the texture's standing in the whole zone counts, then its name, then whether it is green.
4. Where neither plants nor the name tell, the sound of a step does: grass is meadow. With every name made unreadable the two zones came out the same; with every plant gone as well, three points in four did.
5. Earth nobody told anything about grows half as thick where grass is near by, and not at all where there is none within 14 yalms.
6. Nothing where a step sounds hard, and nothing under a thing whose surface lies between the ground and 2.5 yalms over it. Under a bridge higher than that it goes on. A thing with its top higher still, such as a big rock, is bare along its rim only: inside nobody sees.
7. Beds and terraces built as models are lawns of their own, at their own height, where a step on them sounds like grass: at least a dozen square yalms together, and not if the model's name says plant or tree. The ground round such a lawn counts as being as high as it is, and bare.
8. Nothing on stone, rock, wood, floors, water, slopes over 45 degrees, or without ground.
9. Cover is full (255) wherever grass belongs. It is only less on the last yalm before something bare, on slopes between 37 and 45 degrees, and on the earth of rule 5 (half).

## Land without grass
`MeadowTile.Wild` says where the ground is soft and level of its own accord, grass or not: sand, earth, snow. Never on what is called or sounds hard, in water or under things. Only thickets ask, and only in lands that have next to no meadow. An earthen road counts as soft there: nothing in the files tells it from the earth beside it where FFXIV planted nothing.

## How sure the words are
Seen in two zones, where the plants confirm them: grs (grass), soi (earth or leaves), stn, rck, min (stone), san (sand), trk, wod (bark, wood), mos (moss). That the names exist in other zones was found by asking the file index: many zones use these three letters; the first zones, and a good part of those after them, have four (gras, soil, ston, rock, wall, snow, sand, moss, road, grnd). What those show is taken from the word, nobody has looked at them. "grnd" says nothing, and there FFXIV's plants or the colour have to tell. Words like lef, snw, kusa or koke are guesses.

## What the map can't know
Things that are in none of these files: what the server places (people, monsters, aetherytes, gathering spots, treasure, event objects, housing and its furniture) and what quests or the season put up or take away. It takes every layer of `bg.lgb` as present, also those the game may show only at times; none of the two zones had one that said so. It reads no other `.lgb`.
Models without any collision (small plants, banners, some floors whose collision was built into the ground) count only through the ground below them. Trunks and posts thinner than a third of a yalm can slip through the net. Water in a model with an unknown name isn't seen.
A raised bed whose collision sounds like stone all over stays bare: nothing in the files says that something grows in it. Rule 7 has been tried on made-up files and on the few such pieces of two zones; no town has been looked at, because none was at hand.
So a ray near the player is still worth having for aetherytes, event objects and furniture.
Where ground lies over ground, a tile has one layer: the one with most of FFXIV's plants, otherwise the topmost. In a cave or under an arch the height is that of the roof, so compare it with the player's own height before drawing.
Which kind is expected in which zone: [MEADOW-ZONES.md](MEADOW-ZONES.md).
