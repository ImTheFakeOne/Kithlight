# Drawing the Keeper

Every part is drawn by hand as shapes in the plane, facing by facing, then lit once and turned into the eight exact colours of its zone. No scaling down, no blur, no dither.

- `form.py` the pen: `Form` (one shape with its fullness and folds), `Board` (the picture so far), the colour zones. Hero's file.
- `keeper.py` the six bodies, stance and stride, sleeves, boots, hands, lantern, and the tool that joins it all. Hero's file.
- `heads.py` the two bald heads. Hero's file.
- `outfit_<n>.py` one file an outfit (`outfit_1.py` is the example). `hair.py`, `beard.py` the barber's (`hair_example.py` shows one).

## See a part
```
cd game/tools/draw
python3 keeper.py show /tmp/me/a.png body=m2 outfit=1                       # five facings
python3 keeper.py show /tmp/me/b.png body=all outfit=1 face=s,se            # all six bodies
python3 keeper.py show /tmp/me/c.png body=f2 outfit=1 face=se anim=walk     # six steps
python3 keeper.py show /tmp/me/d.png body=m2 outfit=1,2,3 face=s black=1    # only the outlines
python3 keeper.py show /tmp/me/e.png hair=3 beard=5 zoom=6
python3 keeper.py body /tmp/me/f.png body=f2 outfit=1 face=s                # one see-through picture at 1x, bald
python3 keeper.py bake /tmp/me body=f2 outfit=1                              # the game sheet; its atlas entry is printed
```

## Units and frames
One unit is 2 pixels. x runs from the middle of the figure (left of the page is minus), y down the page: crown 10, chin 24.8, shoulders 28, belt 36, hem of a long coat 50, ground 60.
Always **draw for m2** and pass your points through a frame. It fits them to the other bodies, to the breath and to the stride:
`g.chest(p, p, ...)` above the belt, `g.hips(...)` below it, `g.head(...)` hair and beards. A point is `(x, y)`, or `(x, y, 1)` for a sharp corner.
Also there: `g.face` (`s se e ne n`; west is mirrored), `g.sex`, `g.m` (measures; `g.m["arm"]`, `g.m["bust"]`...), `g.air` (0 to 1.3, cloth trailing backwards), `g.sway` (-1 to 1, sideways), `g.ph` (-1 to 1, the stride: 1 = left foot in front), and the limbs: `g.limb[side]` (`shoulder elbow wrist dir r dim mid(t)`), `g.leg[side]` (`hip knee ankle r dim shin(t)`). side 1 is its own left (lantern), -1 its right. `dim` is darker for the far limb: pass it as `bias`.

## An outfit (copy, paste, change)
```python
from keeper import *
mat("o2-hide", "leather", -.10)                       # a stuff of your own, in a zone's colours: (name, zone, darker/lighter)
GLOVES = "skin"                                       # or "leather"

def torso(b, g):
    P = g.chest; f = Form("main")
    if g.face in "sn":
        f.shape(P((-2.8, 24.6), (2.8, 24.6), (5.6, 25.8), (7.3, 28), (6.8, 31.5), (5.4, 36.8, 1), (-5.4, 36.8, 1), (-6.8, 31.5), (-7.3, 28), (-5.6, 25.8)), 6, .8)
    # elif g.face == "se": ...                        # every facing has its own drawing
        f.slope(-.05, -.04, (0, 30))                  # calm darkening to the right and down
        f.fold(P((-5, 29), (-4, 33), (-4, 36.5)), .7, .5)    # a ridge; a minus makes a valley
    b.lay(f)

def arm(b, g, side):
    sleeve(b, g, side, "main"); bracer(b, g, side)
```
Slots you may define, all `(b, g)`, `leg` and `arm` with `side`: `back under leg skirt behind_neck torso belt gear arm shoulder collar top`. Order for each facing: `ORDER` in keeper.py. A `leg` or `arm` you leave out gets trousers and boots, sleeve and bracer. Hands, lantern, neck and head come by themselves.

`Form(mat, line=.34, shade=.17, bias=0)`: line = how dark its line on what lies behind, shade = its shadow there. `.shape(points, full, puff)`: rounded over from the edge for `full` units. `.tube(points, half_widths)`: limbs, straps, locks. `.fold(points, width, height, taper)` taper 1 both ends, 0 none. `.tone(d, points)`, `.slope(x, y, at)`, `.inside(form)`, `.cut(form)`.
`b.lay(form)`, and by hand at the end `b.dab(x, y, rows, mats)`: `-` `=` `#` darker by 1, 2, 3 steps, `+` `*` lighter, letters from `mats` as `("metal", 8)`.

## Colours
Zones `skin hair beard eyes main trim leather metal`, eight colours each, exact and reserved: everything you draw must be a stuff made from a zone. Stuffs there already: `main lining trim trousers leather boot jerkin metal iron skin hair beard`. Outline, white of the eye and lantern glass are fixed.

## Hair and beards
`def hair_3(b, g, layer)`: `"under"` = behind the body, on an empty board; `"over"` = on the bare head. Only what you change is kept, so your shadow and line on the skin come along. `def beard_2(b, g, layer)` the same, only `"over"`. The head moves in whole pixels, so one drawing fits every frame.

Judge at 4x and at 1x, on green, and as a black shape.

## Movements
`idle` 4, `walk` 6, `run` 6, `hold` 4 (lantern held up), `throw` 4 (lantern leaves the hand after the second), `sit` 4 (on the ground, lantern beside it), `talk` 2. Look at your outfit in all of them: `anim=sit` and `anim=run` show the most.
In `run` the cloth trails further: `g.air` reaches 2.2. In `sit` everything below the belt is folded into the space above the ground by `g.hips` and `g.chest`; if a piece looks wrong there, ask `g.p.sit` and leave it out or draw it lying. `g.p.anim` names the movement.

## Joining and checking
`python3 keeper.py bake <folder> body=all outfit=all` writes `keeper-<body>-<outfit>.png` and its atlas entry (`.json`). `python3 check.py` joins hair to baked sheets by the head points alone and names every frame that differs from this tool's own drawing.

## Changes to know about when you merge
- Skull, crown and hairline have not moved (`g.head`). Head pictures are now the same pixels in every frame.
- Profile faces are new: the edge of the face is set row by row (`EDGE` in heads.py), the face ends about 1 pixel further forward, the mouth sits at y 22.4 as before. Beards in profile: look again.
- Her three-quarter face is lighter, with finer brows; her eyes sit 1 pixel further to the left.
- Legs are about 0.7 units longer on every body, feet about an eighth smaller, boots have a welt and a dark sole. Shoulders and everything above rise with it by themselves.
- The free hand hangs; feet in three-quarter view have round toes.

## The people (`folk.py`, `folk_<name>.py`)
Same pen, same slots as an outfit, plus: `BODY` (measures, `sex`, `size` of the body with the head left as it is, `stride`, `jaw`, `face` and `edge` for features of their own, `pose(p)` to move hands, tilt, back or drop the lantern with `p.lamp = None`), `COLOURS` (zone -> six colours dark to light, as in tools/faces), `stuff("straw", "six colours")` for stuffs of their own, and the slots `on_head(b, g)` (hair, beard, hat) and `held(b, g, side)` (what is in a hand). Ready to wear: `bodice`, `gown`, `shoes`, `own_hair` (the barber's locks). Somebody not built like a person has `figure(face, anim, k)` returning a finished picture on the 136x152 board.
```
python3 folk.py show /tmp/me/a.png posy,hodge            # five facings; anim=walk, idle or talk for the frames
python3 folk.py bake /tmp/me posy                        # folk-posy.png and its atlas entry
```
`folk_posy.py` (a gown and apron) and `folk_hodge.py` (hat, beard, stick) are the examples.
