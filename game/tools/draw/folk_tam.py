"""Tam Weir, angler, thirty: loose, slow, heavy-lidded. A reed hat pushed well back with three flies in the band, an oiled coat that hangs open over
a thick jersey, river boots, and a cane rod held as if it grew there. He walks as though the river will wait, and it does."""
from folk import *
from math import pi
def _pose(p):
    p.lamp = None; u = 1.6
    if p.anim == "walk": p.bob *= 1.15; p.sway *= 1.2; p.tilt = -.5; p.hands[1] = (p.hands[1][0] * .7, 7.6, p.hands[1][2] + .2); p.hands[-1] = (5.4 + p.hands[-1][0] * .22, -8.4, 25.6)
    else: p.tilt = -.7; p.lean = -1.1; p.hands[1] = (2.6, 6.9, 22.6 + p.breath * .4); p.hands[-1] = (5.2, -8.6, 25.4 + p.breath * .5) if p.anim == "idle" else [(5.4, -8.8, 26), (5.8, -9.2, 27)][p.k]; p.legs[1] = (3.8, 4.4, 2.6, 0)
BODY = dict(sh=.98, ch=.98, wa=.98, hi=.94, he=1., dep=1.02, arm=1., leg=.96, up=1.8, feet=.98, neck=1., stride=.86, jaw=[1., 1., .96, .9], pose=_pose, face={
"s": """
..hhhh...hhhh..
..-hh-...-hh-..
...---.+.---...
..kkkk...kkkk..
...igW.+-Wig...
...---.+-.--...
.......+-......
......+*-......
......-n=n.....
.....hhhhh.....
....h.mmm.h....
......lLl......
.......h.......
......hhh......""",
"se": """
..hhhh...hhh..
.-hhhh..-hh-..
....---.+--...
...kkkk-.kkk..
....igW+.wig..
....---.+.--..
........+.-...
-.......+*-...
.-.....-n+n...
.-.....hhhhh..
......h.mm.h..
.-......lL....
..-......h....
........hh....""",
"e": """
......hhh....
.....hhh.....
......---....
.....kkkk....
.......ig....
......---....
.........+...
..........-+.
.-.......n-..
-.......hhh..
-......h.mm..
.-.......l...
..-......h...
.........hh.."""})
COLOURS = dict(skin="1a0c12 3c2024 6a392a 965a3a c08250 e6b276", hair="08070b 15131a 282430 423c48 6a6068", eyes="080507 1a0e0e 34201a 58382a 8c6448", main="07141a 12323c 205a60 3a8284 6aaaa2 aad4c4",
 trim="120f12 262022 40362e 5c4e40 80705a a89678", leather="140d0f 2a1c18 4a3324 6c5034 92744c bc9e70", metal="1c1410 4a3420 86602c c0923c ecc668 fdf0b0")
stuff("reed", "201814 4c3a26 80663c b09258 d6bc80 f2e2b2", -.03); stuff("jersey", "221c20 565050 8e8678 c2b89c e8e0c0 fbf6e0", -.05); stuff("cane", "1a100e 4a2e1a 84592c c08c4a ecc888", .02); stuff("fly", "3c1020 902c34 dc6c44 fcc078", .05); stuff("line", "3a4648 7e8c88 b4beb2 dce2d2", .1)
def leg(b, g, side):                                    # trousers pushed into river boots, the tops folded once
    trousers(b, g, side, "trim"); boot(b, g, side, top=.12, cuff=None); l = g.leg[side]; b.lay(Form("leather", bias=l["dim"] + .03, shade=.14).band(l["shin"](.04), l["shin"](.24), 2.65 * l["r"], 2.6 * l["r"]))
def skirt(b, g):
    P, w, z, a, f = g.hips, g.sway * .45, abs(g.ph), g.air, g.face; W0 = dict(s=5.5, n=5.5, se=5, ne=5.1, e=4)[f]
    b.lay(Form("trim").shape(P((-W0, 36, 1), (W0, 36, 1), (W0 + .3, 40), (W0 * .85, 43), (0, 42.2), (-W0 * .85, 43), (-W0 - .3, 40)), 4, .8)); h = 47.6; C = lambda k=0: Form("main", bias=k)
    if f in ("s", "se", "e"): j = dict(s=((-4.2, 35), (4.2, 35), (4.7, 39.2), (0, 40), (-4.7, 39.2)), se=((-2.4, 35), (4.6, 35), (5.2, 39), (1.6, 39.8), (-2.4, 39)), e=((-1, 35), (4, 35), (4.6, 38.8), (1, 39.4), (-1.6, 39)))[f]; b.lay(Form("jersey", bias=-.03).shape(P(*j), 2.4, .8).fold(P((j[-1][0], 37.8), (j[2][0], 37.8)), .4, -.4, 0))
    if f == "s":
        for s in (-1, 1): b.lay(C(0 if s < 0 else -.1).shape(P((s * 2.6, 35, 1), (s * 6, 35, 1), (s * 7.6 + w * .4, 42), (s * (8.4 + .3 * a) + w, h - .8, 1), (s * 5.6 + w, h + .4), (s * 3.4 + w, h - .6, 1), (s * 3, 41)), 3, .9).fold(P((s * 5.2, 36.4), (s * 5.9, 42), (s * 6.2 + w, h)), .7, .5 if s < 0 else -.5, 0)); b.lay(C(.03 if s < 0 else -.07).shape(P((s * 4, 40.2, 1), (s * 7, 39.9, 1), (s * 7.2, 41.4), (s * 4.1, 41.8)), .8, .7))
    elif f == "se":
        b.lay(C(-.12).shape(P((4.4, 35, 1), (5.4, 35, 1), (6.9 + z * .4, 42), (7.4 + z, h - 1, 1), (5.6, h - .4, 1), (4.8, 41)), 1.4, .8)); b.lay(C().shape(P((-5.2, 35, 1), (.8, 35, 1), (.6, 41), (1.2 + z * .5, h - .4, 1), (-3, h + .5), (-7.6 - z - a * .5, h - .4, 1), (-6.6, 41)), 4, .9).slope(-.03, -.03, (-2, 41)).fold(P((-2.4, 37), (-3, 42), (-3.4 - z * .4, h)), .8, -.7, 0).fold(P((-4.6, 37), (-5.2, 42), (-5.8 - z * .8, h)), .7, .5, 0)); b.lay(C(.03).shape(P((-3.8, 40.4, 1), (.2, 40.2, 1), (.2, 41.8), (-3.8, 42.2)), .8, .7))
    elif f == "e": b.lay(C().shape(P((-3.9, 35, 1), (2, 35, 1), (2.4, 41), (3.4 + z * .9, h - .6, 1), (-1.4, h + .4), (-6 - z * 1.2 - a * .6, h - .4, 1), (-5, 41)), 4, .9).slope(-.03, -.03, (-1, 41)).fold(P((-.6, 37), (-.8, 42), (-1.2, h)), .8, -.7, 0).fold(P((-2.6, 37), (-3.2, 42), (-4 - z, h)), .7, .5, 0)); b.lay(C(.03).shape(P((-1.8, 40.4, 1), (1.8, 40.2, 1), (1.8, 41.8), (-1.8, 42.2)), .8, .7))
    else:
        c = C().shape(P((-W0 - .2, 35, 1), (W0 + .2, 35, 1), (W0 + 1.6, 41), (W0 + 2.6 + z * .3 + w, h - .6, 1), (.8 + w, h + .4, 1), (.2, 42.4), (-.5 + w, h + .4, 1), (-W0 - 2.6 - z * .4 + w, h - .6, 1), (-W0 - 1.6, 41)), 4.6, .85).slope(-.04, -.03, (0, 41))
        for x, d in ((-.55, .6), (-.28, -.7), (.32, .5), (.62, -.6)): c.fold(P((x * W0, 37), (x * W0 * 1.2, 42), (x * W0 * 1.4 + w, h)), .8, d, 0)
        b.lay(c)
def torso(b, g):
    P, f = g.chest, g.face; q = bodice(b, g, "jersey", False)
    for y in (30.4, 32.6, 34.8, 36.8):
        if f in ("s", "se", "e"): b.lay(Form("jersey", bias=-.16, line=0, shade=0).tube(P((-7, y - .4), (0, y + .3), (7, y - .4)), [.24] * 3).inside(q))
    C = lambda k=0: Form("main", bias=k)
    if f == "s":
        for s in (-1, 1): b.lay(C(0 if s < 0 else -.1).shape(P((s * 2.8, 24.8), (s * 5.7, 25.7), (s * 7.4, 28.6), (s * 6.9, 32), (s * 6, 37.6, 1), (s * 2.8, 37.6, 1), (s * 3.3, 32), (s * 3.4, 28)), 2.6, .9).slope(-.03, -.03, (s * 4, 31)))
    elif f == "se": b.lay(C(-.12).shape(P((4, 25.2), (5.6, 26.6), (6.4, 29.4), (6, 33), (5.3, 37.6, 1), (4.5, 37.6, 1), (5, 32)), 1.4, .85)); b.lay(C().shape(P((-3.2, 24.6), (-5.5, 25.8), (-6.6, 28.6), (-6, 33), (-5, 37.6, 1), (.8, 37.6, 1), (.4, 32), (-.8, 27.4)), 4, .9).slope(-.03, -.03, (-2, 31)))
    elif f == "e": b.lay(C().shape(P((-2.4, 24.6), (.4, 25), (1.6, 28.4), (2.2, 33), (2, 37.6, 1), (-3.8, 37.6, 1), (-4.8, 33), (-5.2, 28.6), (-4, 25.8)), 4, .9).slope(-.04, -.03, (0, 31)))
    else: bodice(b, g, "main", False)
def arm(b, g, side):
    sleeve(b, g, side, "main", 1.1, .7); a = g.limb[side]; b.lay(Form("main", bias=a["dim"] + .03, shade=.14).band(a["mid"](.66), a["mid"](.92), 2.05 * a["r"], 1.95 * a["r"]))
def held(b, g, side):
    """The rod: butt under the elbow, tip high and a little back; the line comes down again to the handle, with a red and white float."""
    if side == 1: return
    a = g.limb[-1]; x, y = a["wrist"][0] + a["dir"][0] * 1.5, a["wrist"][1] + a["dir"][1] * 1.5 + .2; k = g.p.k; sw = [.2, .5, .1, -.4, -.3, 0][k % 6] * (1 if g.p.walk else .25)
    lean = dict(s=-2.6, se=-11.5, e=7.5, ne=1.8, n=2.6)[g.face]; T = (x + lean * 1.15 + sw, y - 35); B = (x - lean * .22, y + 6.6)
    m = (x + lean * .42, y - 15); b.lay(Form("cane", line=.3, shade=.12).tube([B, (x, y), m, T], [.62, .56, .42, .27]))
    b.lay(Form("leather", shade=0, line=.2).band((x - lean * .16, y + 4.8), (x - lean * .05, y + 1.8), .8, .75))
    for t in (.3, .62): c = (x + lean * (t * 1.05), y - 34 * t); b.lay(Form("main", line=.15, shade=0, bias=.04).band((c[0], c[1] + .5), (c[0], c[1] - .3), .62))
    s = -1 if g.face in ("s", "se") else 1; F = (T[0] + s * 1.9 + sw * 1.4, T[1] + 13.5); b.lay(Form("line", line=0, shade=0).tube([T, (T[0] + s * 1.3 + sw, T[1] + 6), F], [.28, .28, .28], n=12)); b.dab(F[0], F[1], ".a.\naab\nbbb\nwww\n.w.", dict(a=("fly", 5), b=("fly", 3), w=("jersey", 8)))
def collar(b, g):
    P, f = g.chest, g.face; J = lambda k=0: Form("jersey", bias=k, line=.34)
    if f == "s":
        b.lay(J(-.05).tube(P((-3, 23.6), (0, 24.9), (3, 23.6)), [1, 1.2, 1])); b.lay(J().tube(P((-3.7, 24.8), (-1.6, 26.2), (1.6, 26.2), (3.7, 24.8)), [1.05, 1.3, 1.3, 1.05]))
        for s in (-1, 1): b.lay(Form("main", bias=.05 if s < 0 else -.06).shape(P((s * 3.6, 24), (s * 5.4, 25), (s * 5.6, 28), (s * 3.8, 31.4, 1), (s * 2.9, 28)), 1.4, .8))
    elif f == "se":
        b.lay(J(-.05).tube(P((-2.8, 23.4), (.8, 24.9), (3.8, 24.2)), [1, 1.2, .9])); b.lay(J().tube(P((-3.4, 24.6), (0, 26.2), (2.8, 26.4), (4.6, 25.2)), [1.05, 1.3, 1.3, .95]))
        b.lay(Form("main", bias=.05).shape(P((-3.8, 23.8), (-2, 25.2), (.4, 27.6), (.8, 31.6, 1), (-1.6, 29), (-4.4, 26.4)), 1.4, .8)); b.lay(Form("main", bias=-.08).shape(P((4.8, 24.8), (5.8, 26.6), (5.4, 31, 1), (4.6, 28)), 1, .8))
    elif f == "e": b.lay(J(-.04).tube(P((-2.8, 23.4), (0, 24.6), (2.8, 24.8)), [1.05, 1.15, .9])); b.lay(J().tube(P((-3.4, 24.8), (-.4, 26.1), (3.2, 26.4)), [1.15, 1.3, 1.1])); b.lay(Form("main", bias=.05).shape(P((-3.6, 24), (-1, 25.4), (1.4, 27.4), (1.9, 31, 1), (-.4, 29), (-3.8, 26.8)), 1.4, .8))
    else: b.lay(J(-.03).tube(P((-3, 24), (0, 24.3), (3, 24)), [1.1, 1.2, 1.1])); b.lay(Form("main", bias=.04).tube(P((-3.9, 25.2), (0, 25.8), (3.9, 25.2)), [1, 1.25, 1]))
def _crop(h):
    from hair import cropped
    return cropped(h, False)
def on_head(b, g):
    """The hat sits on the back of the head: from in front you see under its brim, from behind you see all of it."""
    own_hair(b, g, "tam", _crop); P, f = g.head, g.face; R = lambda k=0, **q: Form("reed", bias=k, **q); fl = ".a.\nab.\n.bc\n.b.\n.b."; D_ = dict(a=("fly", 7), b=("fly", 5), c=("fly", 2))
    if f in ("s", "se"):
        x = 0 if f == "s" else -1.3; crown = ((-5.1 + x, 11, 1), (-5.3 + x, 7.4), (-3.9 + x, 4.4), (-.4 + x, 3.3), (3.2 + x, 4), (5 + x, 7), (5.1 + x, 10.6, 1)); band = P((-5.2 + x, 8.5), (x, 7.4), (5.1 + x, 8.2)); F = (-3.6 + x, -1.9 + x, -.2 + x)
        brim = ((-12.2, 14.4), (-8, 10.8), (0, 9), (8, 10.4), (12, 13), (9.4, 14.2), (5, 12.9), (0, 12.1), (-5, 13.4), (-9.6, 15.6)) if f == "s" else ((-13, 16), (-9.4, 12.2), (-2, 9.6), (5.6, 9.2), (10.4, 10.4), (9, 12.1), (4.4, 12.2), (-.4, 12.8), (-5, 14.8), (-10, 17.4)); up = ((-12, 14.2), (-7.6, 11.2), (0, 9.5), (7.6, 10.8), (11.6, 12.8)) if f == "s" else ((-12.8, 15.8), (-9, 12.6), (-2, 10.1), (5.4, 9.7), (10, 10.6))
    elif f == "e":
        crown = ((-7.4, 14, 1), (-7.9, 9.8), (-6.4, 6.2), (-3, 4.2), (.6, 4.6), (2.6, 7), (3.4, 10.6, 1)); band = P((-7.3, 12), (-2.2, 9.6), (3, 9)); F = (-4.6, -2.8, -1)
        brim = ((-13, 18.2), (-9.4, 14.6), (-3, 11.4), (3.6, 9.4), (8.8, 8.6), (9.2, 9.7), (4.6, 11.7), (-1.4, 13.6), (-6.4, 16.2), (-11, 19.2)); up = ((-12.6, 17.8), (-8.8, 14.8), (-2.8, 11.8), (3.8, 9.9), (8.6, 9.2))
    else:
        x = 0 if f == "n" else -.8; brim = ((-12.4 + x, 15.4), (-7 + x, 12), (x, 11), (7 + x, 11.8), (12.2 + x, 14.6), (9 + x, 17.8), (x, 19.4), (-8.6 + x, 18.2)); b.lay(R(.0, line=.5, shade=.3).shape(P(*brim), 3, .5)); up = None
        crown = ((-5.3 + x, 14.6, 1), (-5.5 + x, 9.4), (-3.8 + x, 5.6), (-.4 + x, 4.3), (3.2 + x, 5.2), (5.2 + x, 9), (5.3 + x, 14.2, 1), (x, 15.8)); band = P((-5.3 + x, 13), (x, 14.4), (5.2 + x, 12.6)); F = ()
    c = R(0, line=.36, shade=.2).shape(P(*crown), 4.4, .85); ys = (5.6, 7.2) if up else (7.2, 9.2, 11)
    for y in ys: c.fold(P((crown[1][0] - .4, y + (2 if f == "e" else .3)), ((crown[1][0] + crown[-2][0]) / 2, y + (.4 if f == "e" else -.5 if up else 1)), (crown[-2][0] + .6, y)), .22, -.28, 0)
    b.lay(c); b.lay(Form("main", line=.3, shade=.1, bias=.02).tube(band, [.95, 1, .95]))
    for q in F: X, Y = P((q, 5.9 if f != "e" else 10.2 - (q + 4.6) * .45))[0]; b.dab(X, Y, fl, D_)
    if up: b.lay(R(-.2, line=.5, shade=.26).shape(P(*brim), 1.8, .5)); b.lay(R(.06, line=.1, shade=0).tube(P(*up), [.4, .55, .6, .55, .4]))
