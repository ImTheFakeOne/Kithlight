# Sculpting a kith

A kith is a piece of C# in `src/Kithlight.Sculpt/Kiths/`. It places rounded forms that melt into one another, hangs them on joints and paints them. `tests/Bake` turns it into one clean mesh in three levels of detail and writes `src/Kithlight.Core/Models/Kith/NNN.kith`, which ships. The sculpts themselves never ship.

`K002_Kilnox.cs` is the worked example. Read it beside this page.

## The way to work
1. Your species has a draft, `src/Kithlight.Sculpt/Drafts/KNNN_Name.cs`, written by a program from our own concept sculpt. Proportions, colours and groups are right; joints, blends, faces, fur and paint are missing. **Copy it to `Kiths/`** and edit the copy. Leave `Drafts/` alone.
2. Look at it, often (below). The concept sheet is put under your picture.
3. When it is good: `cd tests/Bake && dotnet run -c Release -- 8`, look once more with `baked`, and commit your `.cs` and your `.kith`.

One file for each species (or one for each family, with several `[Kith(n)]` methods). Nobody has to edit a common list, so three people can work at once.

## Looking
```
cd tests/ModelSheet && dotnet build -c Release -v q
dotnet bin/Release/net10.0/ModelSheet.dll look 8 out=/tmp/me          five sides, concept underneath   look_008.png
                                          look 8 face out=/tmp/me     the head from close by            face_008.png
                                          look 8 moves out=/tmp/me    walking, striking, fainted        moves_008.png
                                          look 8 lods out=/tmp/me     the three levels, large and at the size they are used
```
`everybody level=0 [night] cell=240 out=/tmp/me` puts all kith as they ship into one picture.

Add `big` (larger), `evening`, `night`, `fine` (as it ships; slower) or `baked` (through the file and back). Several numbers may be given. A look takes 4 to 8 seconds. It runs the very shader that runs in the game, compiled for the processor; what it can't show is four-sample edges, distance and FFXIV's own light. Use your own `out=` folder.

Judge like the director would: does it live, does it stand in FFXIV, is it *better* than the concept? Look at the face first. Improve it at least three times.

## Space
Units are free; drafts use the concept's (24 to a yalm). The finished body is scaled so that its highest point is the height of the species: **don't change heights in GameData**. Feet at y = 0, facing +z, its left is +x. Floating kith set `s.Hover` (in your units) and are modelled at the height they float.

Rest pose: standing calmly, limbs slightly bent, never dead straight (the animator solves knees from the bend), wings half open to the sides, tail in its resting curve, eyes open, jaw shut.

## Skins
`s.Use("trunk", melt: 1)` starts or goes back to a skin. Everything in one skin becomes one unbroken surface. Two skins only cut into one another, with a crisp edge: shell plates, hooves, horns, collars, teeth. Legs that grow out of a trunk belong to the trunk's skin.
- `melt` how softly shapes flow together, in units. A tenth to a third of a limb's width looks like flesh.
- `fine` size of the smallest detail. 0 lets the size of the kith decide (1/190 of its longest side). Give heads and paws a skin of their own with about half of that.
- `keep` over 1 keeps more triangles there (faces 1.5 to 2), under 1 fewer.

The three levels have 12000, 4000 and 1000 triangles (`s.Near`, `s.Middle`, `s.Far`). The coarser two may take more: each is tried with ever less freedom until its outline is that of the near level (Outline.cs), so that no limb gets lost. Bake prints how much of the outline differs and how much is gone; `ONLY=bodies` of tests/RulesTests fails above 18% and 0.5%. If something hidden shines through from afar, give what covers it a `keep` of 2 or 3. Lower `s.Near` for simple bodies; don't raise it without asking.

## Shapes
| | |
| --- | --- |
| `s.Loft(points, widths, heights, coat, up, sq)` | The work horse: ovals along a curve. Half widths and half heights are spread evenly along it. `heights` may be null (round). `up` is where height points; give `V(0,0,1)` for upright limbs. `sq` 2 is round, 3 to 6 boxy. |
| `s.Ball(at, radii, coat, turn)` | An egg. `turn` in degrees. |
| `s.Bone(a, b, ra, rb, coat)` | A straight rounded limb. |
| `s.Box(at, half, round, coat, turn)` | Rounded box: stones, locks, books. |
| `s.Plate(points, widths, heights, coat, from, to, thick)` | A loft that goes only part of the way round, with a real thickness: shells, armour. 0 and 1 are underneath, .5 the ridge. |
| `s.Horn(points, r, coat)` | Ends in a sharp point, always a skin of its own: claws, horns, thorns, fangs. |
| `s.Alone(shape)` | Gives any shape a skin of its own. A single loft alone is laid out exactly, point and all. |

What a shape can be told, strung together with dots:
- `.On("joint")`, or `.On("neck1", "neck2", "head")`: shared out along its length, each joint taking over at its own pivot.
- `.Pair()` makes the mirror image too, and turns joints ending in L into R.
- `.Blend(.4f)` how softly this one shape melts in (0: a sharp crease). `.Ends(.3f)` how round its ends are. `.Bend(2)` how far round its joint the surface gives.
- `.Carve(.3f)` takes the form away: mouths, nostrils, ear hollows, a hoof's cleft, creases. Its coat lines the cut. What you add afterwards is not cut.
- `.Paint(soft, strength)` only colours what lies inside it. `.Paint(.5f, 1, true)` changes the stuff too. Bellies, socks, masks, spots, stripes.
- `.Colour(0x..)`, `.Tip(0x.., from, to)` along its length, `.Light(±.1f)`, `.Glow()`, `.Gloss()`, `.Hair()`, `.Comb(x, y, z)` which way hair lies (by itself: along the shape, to the tail and the ground).

For the whole skin: `s.Relief(most, p => depth)` pushes the surface in by any rule, `s.Tint((ref Spot p) => ...)` paints by any rule (`p.P` place, `p.N` which way it faces, `p.U`/`p.V` along and round the nearest shape, and `C`, `Glow`, `Gloss`, `Hair`, `Stuff` to change). Helpers: `Smooth(a, b, x)`, `Noise(p * often)`, `Cells(p * often)` for cracks and pieces, `Rgb(0x..)`. Edges are worn lighter and hollows darkened by themselves (`s.Wear`), and shade where parts meet is worked out for you: don't paint it.

## Thin things
Seen from both sides, each a handful of triangles. They hang on the skin where their root is, unless you say `.On(...)`. `.Tip`, `.Light`, `.Pair`, `.Like("skin")` (takes its colour there) and `.Tint` work as above.
- `s.Lock(root, tip, halfWidth, coat, face, sag)` a pointed lock of hair, arched towards `face`. Ruffs, manes, cheeks, elbows, tail ends: put them where fur meets the sky.
- `s.Feather`, `s.Leaf`, `s.Petal` the same way. `s.Crystal(root, tip, width, coat, sides)` with flat faces. `s.Whisker(points, r, coat)` threads.
- `s.Sheet((u, v) => place, nu, nv, coat)` a net of your own: wings, ears, fins, cloth.
- `Row(guide, n, (i, u, at, along) => ...)` repeats something along a curve. `s.Grow(count, spot => density, (spot, chance) => ...)` lets it grow all over the present skin where density says; `spot` has the place, direction and flow.

Flight feathers, big leaves and ruffs are pieces. A coat of small feathers or short hair is a stuff.

## Eyes
```csharp
s.Use("head");    // after the head's own shapes
s.Eye(V(4.3f, 13.5f, 19), r: 1.3f, look: V(.86f, .1f, .5f), iris: 0xFFC24A, Pupil.Slit, size: .8f, upper: 22, lower: 24, tilt: -14, joint: "head");
```
Cuts a socket into the present skin, sets a wet ball in it and adds lids (joints `lidUL`, `lidDL` and their twins) that shut by themselves. `upper` and `lower` are how far the lids stand open in degrees: 34/26 is calm, 22/24 stern, over 45 young. `tilt` raises the outer corner. `size` is how much of the ball is iris: near 1 for animals, which show hardly any white. Put a brow over it: a loft melted into the head that throws a shadow on the ball. The highlight comes from the light. Small eyes look real; big ones look like a toy. Centre the ball so that about a third of it is outside the head.

## Coats: `new Coat(Stuff.ShortFur, colour, under, Gloss: 0, Hair: .6f, Glow: 0)`
`under` is the colour of whatever faces down. Give the plain colour as it looks in even light: the shader adds sun, shade and fine detail. Earthy and a bit darker than you think, with one strong accent.

| Stuff | For | Notes |
| --- | --- | --- |
| ShortFur | stag, hare, bull | `Hair` is its length in your units: about .3 to .7 |
| LongFur | lynx, ram, moth's collar | 1 to 2.5. Add locks at ruff, cheeks and tail |
| Feather | small body feathers | as large as suits the height of the kith, or `Hair` = the length of one in your units. Large ones are `s.Feather` |
| Chitin | beetles, crickets, spiders | `Gloss` .1 to .4 |
| Skin, WetSkin | noses, bellies; snails, rays, frogs | light shines a little through |
| Scale | reptiles, fish, pangolins | as large as suits the height, or `Hair` = the size of one in your units |
| Stone, Bark, Moss, Clay | | relief of their own; big cracks are `Relief` with `Cells` |
| Horn | horn, claw, beak, bone, tooth | |
| Metal | | the colour is the colour of its shine |
| Crystal | ice, glass, gems | goes well with a little `Glow` |
| Cloth, Fungus, Leaf, Petal | | leaves and petals let light through |
| Ember | fire, lamps, runes | `Glow` .6 to 1. Anything may glow; nothing but the accent should |

Keep `Hair` even over a skin of scales or small feathers. Where two stuffs meet, the edge is crisp.

## Joints
`s.Joint("head", "neck1", x, y, z, Anim.Skull)`. A name ending in L makes its twin in R (+x is left; give the left one; the twin's Axis is mirrored for you). `s.Chain("tail", "root", Anim.Link, [places])` makes tail1, tail2... Every joint moves by itself from where it stands: the animator's rules work out sides, order of legs and gait. Amp 1 and Phase 0 are normal. Hang everything on something; `root` is there already.

| Anim | Hangs on | Does | Amp, Phase |
| --- | --- | --- | --- |
| Spine | root, Spine | bends into turns; 1 to 3 links | |
| Chest | Spine, root | breathes | |
| Neck | Chest, Neck; 1 to 2 links | carries the head | |
| Skull | Neck, Chest | looks about | |
| Jaw | Skull | opens | Amp: radians. Axis: `V(0,1,0)` for jaws that open sideways |
| Ear, Feeler | Skull, links | flick and lag | looseness |
| Hip, Knee, Foot, Toe | Chest or root, then each other | any leg, 2 to 8 of them. Foot's pivot is the ankle (hock, wrist) | |
| Arm, Elbow, Hand | Chest | arms of two-legged ones | |
| WingA, WingB, WingC | Chest, then each other | flap, glide, fold | Phase: how far it folds at rest, 0 (moths) to 1 |
| Case | Chest, root | wing covers | radians about Axis |
| Link | root, Link; 2 to 8 | tail | looseness; Phase raises it at rest, under 0 it hangs (radians) |
| Hang | anything, links | moss, cloth, barbels | looseness |
| Coil | root, Coil; 4 to 12 | snake body, head end first; `root` itself is the piece behind the neck | wave size |
| Lid | Skull | made by `s.Eye` | radians to shut: over 0 for the upper lid, under 0 for the lower |
| Fin | anything | slow fanning | size, offset |

Four legs: root is the pelvis; Spine1 > Spine2 > Chest > Neck1 > Neck2 > Skull; fore Hip > Knee > Foot on Chest, hind ones on root; tail Links on root. Bird: root > Chest > Neck1 > Neck2 > Skull; two legs on root; WingA > B > C on Chest; one to three Links for the tail. Two-legged, snakes and floaters likewise.

## Short example
```csharp
[Kith(99)] public static void Make(Sculpt s)
{
    var fur = new Coat(Stuff.ShortFur, 0x7A4E30, 0xC9A77C, Hair: .5f); var nose = new Coat(Stuff.WetSkin, 0x1E1517); var hoof = new Coat(Stuff.Horn, 0x3A2A28);
    s.Joint("chest", "root", 0, 30, 8, Anim.Chest).Joint("neck1", "chest", 0, 34, 12, Anim.Neck).Joint("head", "neck1", 0, 46, 18, Anim.Skull);
    s.Joint("fore1L", "chest", 4, 28, 9, Anim.Hip).Joint("fore2L", "fore1L", 4.4f, 15, 8, Anim.Knee).Joint("fore3L", "fore2L", 4.3f, 4, 9, Anim.Foot);

    s.Use("trunk", melt: 2);
    s.Loft([V(0, 29, -14), V(0, 30, -4), V(0, 30, 9)], [5, 5.5f, 6], [7, 6.5f, 8], fur).On("root", "chest");
    s.Loft([V(0, 33, 10), V(0, 40, 15), V(0, 46, 18)], [4.5f, 3.3f, 2.8f], [6, 4, 3.2f], fur).On("chest", "neck1", "head");
    s.Loft([V(4, 28, 9), V(4.4f, 15, 8), V(4.3f, 3, 9)], [2.6f, 1.6f, 1.2f], [3.6f, 1.9f, 1.4f], fur, V(0, 0, 1)).On("fore1L", "fore2L", "fore3L").Pair();
    s.Alone(s.Loft([V(4.3f, 3, 9), V(4.3f, .8f, 10)], [1.4f, 1.7f], [1.6f, 2.2f], hoof, V(0, 0, 1))).Ends(.3f).On("fore3L").Pair();

    s.Use("head", melt: 1, fine: .2f, keep: 1.6f);
    s.Loft([V(0, 47, 16), V(0, 47, 20), V(0, 44, 28)], [3, 3.4f, 1.7f], [3.2f, 3.5f, 1.6f], fur).On("head");
    s.Loft([V(2.4f, 49, 19), V(3, 48.6f, 22)], [.8f, .6f], null, fur).Blend(.6f).On("head").Pair();   // brow
    s.Ball(V(0, 44.4f, 29.2f), V(1.2f, .9f, .7f), nose).Blend(.2f).On("head"); s.Ball(V(.6f, 44.3f, 29.8f), V(.3f, .25f, .5f), nose).Carve(.1f).Pair();
    s.Eye(V(2.6f, 47.4f, 21.2f), 1, V(.9f, .1f, .5f), 0x6B8F2E, Pupil.Bar, .9f, joint: "head");
}
```

## Good to know
- If something has vanished, its skin has no matter, or it lies deep inside another skin (that is thrown away).
- A skin that looks melted needs a smaller `fine` or `melt`. One that is lumpy needs smoother widths: use few points.
- Two shapes of one skin with different joints bend softly where they overlap. Two skins don't: let them overlap well at joints.
- Tubes thinner than three times `fine` break up. Use `Horn`, `Whisker`, or `Alone`.
- Files should stay near 150 KB. All kith together may take 8 MB.

## How it works, for engineers
Shape.cs holds the distance functions; Mesher.cs throws a surface net over each skin's field, pulls every corner onto the surface, takes normals from the field, shade from rays through a coarse volume of everything, weights from nearness; Simplify.cs folds edges by quadric error down to the three levels. KithSkin.cs is the file. The look is `SkinShaders.Surface`, compiled both for the card and, by tests/ModelSheet/soft.cpp, for the processor.
