"""Hodge Tolliver, carter, sixty: a big slow man, barrel and beard, red from every wind on the road. Straw hat with a red band, waistcoat that gave up
buttoning, a coil of rope over the shoulder, a hazel stick for a horse that knows the way. He leans back when he stands and rolls when he walks."""
from folk import *
def _pose(p):
    p.lamp = None; p.tilt = -.9
    if p.anim == "walk": p.hands = {1: (p.hands[1][0] * .8, p.hands[1][1], p.hands[1][2] + .6), -1: (p.hands[-1][0] * .45 + 2.4, p.hands[-1][1] - .4, 21.4)}; p.sway *= 1.6; p.bob *= 1.2
    else: p.hands[1] = (4.4, 7.4, 23.4 + p.breath * .3); p.hands[-1] = (4, -11.4, 22 + p.breath * .3) if p.anim == "idle" else [(4, -11.6, 23), (5, -12, 25)][p.k]
BODY = dict(sh=1.2, ch=1.34, wa=1.52, hi=1.34, he=1.26, dep=1.56, arm=1.3, leg=1.3, up=.5, feet=1.3, neck=1.35, stride=.82, jaw=[1.04, 1.1, 1.14, 1.12], pose=_pose, edge=[0, 0, 0, 0, 1, 1, 0, 0, 1, 2, 3, 4, 3, 1, 1, 1, 0, 1, 0], face={
"s": """
.hhhh.....hhhh.
..hhHh.-.hHhh..
...-==.+.==-...
..kkkk...kkkk..
..WigW.+-WigW..
..=ig=.+-=ig=..
...==..+-.==...
.+....+*+-...+.
.....=*n+=.....
......===......
....-nmmmmn....
.....-lLl-.....
......---......
.......+.......""",
"se": """
..hhhh....hh..
.-hHhhh.-hhh..
....-==.+-=...
...kkkk-.kkk..
...wigw+.wig..
...=ig=.+.ig..
....==..+*-...
-.......+**...
.-.....=n+n...
.-......==....
......-mmmn...
.-.....lLl....
..-.....--....
.......++....."""})
COLOURS = dict(skin="28121a 552428 8c4638 c0785a e2a87c f6d6a6", hair="1e1316 45291f 785038 a8845c d0b48c eee0c0", beard="1e1316 45291f 785038 a8845c d0b48c eee0c0", eyes="0c0a0e 1f2a2c 40565a 7c9698 c4d4d0", main="14100f 2c241e 4a3e2c 6e5e40 988660 c2b088",
 trim="101512 1e2a22 33453a 50665a 7c9082 aebcac", leather="170e12 33201c 5a3a2a 86593c b08454 d8b484", metal="16141c 38343c 625c60 948c88 c4bcb0 f0ead8")
stuff("straw", "2a1a16 5e4024 94703a c8a254 ead084 fdf0ba", -.02); stuff("cloth", "221c26 50474c 8a7c6e bcae90 e2d8b8 f8f2dc", -.05); stuff("red", "1e0a12 481420 7c2a2a ae4a3a d47a56 f0ae84", -.03); stuff("rope", "2a1c14 574026 8a6a3a b8965a dcc084 f4e4b4", -.04); stuff("stick", "140e10 2a1e1a 463226 6a4e36 8e6e4c b49268", .02)
def leg(b, g, side): trousers(b, g, side, "trim"); boot(b, g, side, top=.45, cuff=None); l = g.leg[side]; b.lay(Form("leather", bias=l["dim"] - .04, shade=.1, line=.3).tube([l["shin"](.44), l["shin"](.5)], [2.35 * l["r"], 2.3 * l["r"]], puff=.6))
def skirt(b, g):                                        # shirt tails and the seat of wide trousers
    P, w = g.hips, g.sway * .4; W0 = dict(s=5.5, n=5.5, se=5, ne=5.1, e=4)[g.face]; c = Form("trim").shape(P((-W0, 36, 1), (W0, 36, 1), (W0 + .5, 40), (W0 * .9, 43.4), (.6, 42.4 if g.face != "e" else 43.4), (-W0 * .9, 43.4), (-W0 - .5, 40)), 4, .8).slope(-.05, -.03, (0, 40))
    if g.face in "sn": c.fold(P((0, 37), (0, 42.6)), .4, -.5, 0)
    b.lay(c)
def torso(b, g):
    P, face = g.chest, g.face; bodice(b, g, "cloth", False)
    v = Form("main")
    if face == "s":
        for s in (-1, 1): v = Form("main", bias=0 if s < 0 else -.1); v.shape(P((s * 3, 24.8), (s * 5.8, 25.8), (s * 6.8, 29), (s * 6.7, 33), (s * 5.9, 38.6, 1), (s * 3, 39.2, 1), (s * 2.6, 34), (s * 2.1, 29.5)), 2.8, .9).slope(-.03, -.04, (s * 4, 31)); b.lay(v)
        for y in (31, 33.6, 36.2): b.dab(*P((2.9, y))[0], "ab\nbc", dict(a=("metal", 7), b=("metal", 5), c=("metal", 2)))
        b.lay(Form("main", bias=.04, line=.3, shade=.1).shape(P((-5.4, 34.6, 1), (-3.2, 34.8, 1), (-3.3, 36.8, 1), (-5.2, 36.6, 1)), .8, .6))
    elif face == "se":
        v.shape(P((-3.4, 24.6), (-5.4, 25.8), (-6.4, 28.8), (-6, 33), (-5, 38.6, 1), (1, 39.4, 1), (1.4, 34), (.8, 29)), 4, .9).slope(-.03, -.04, (-2, 31)); b.lay(v); b.lay(Form("main", bias=-.12).shape(P((4.2, 25.6), (6, 28.6), (6, 33), (5, 38.4, 1), (4, 38.8, 1), (4.6, 33)), 1.2, .8))
        for y in (31, 33.6, 36.2): b.dab(*P((.7, y))[0], "ab\nbc", dict(a=("metal", 7), b=("metal", 5), c=("metal", 2)))
    elif face == "e": v.shape(P((-2.4, 24.6), (.6, 25), (2, 29), (2.6, 33), (2.2, 38.8, 1), (-3.8, 38.8, 1), (-4.8, 33), (-5.1, 28.6), (-4, 25.8)), 4, .9).slope(-.04, -.03, (0, 31)); b.lay(v)
    else: w = 6.6 if face == "n" else 5.9; v.shape(P((-2.8, 24.6), (2.8, 24.6), (w - 1.4, 25.8), (w, 28.6), (w - .4, 33), (5.4, 38.8, 1), (0, 39.6), (-5.3, 38.8, 1), (.4 - w, 33), (-w, 28.6), (1.4 - w, 25.8)), 6, .8).slope(-.05, -.04, (0, 31)).fold(P((0, 27), (0, 39)), .35, -.5, 0).fold(P((-3.6, 28), (-3, 38)), .8, .5); b.lay(v); b.lay(Form("main", line=.3, shade=.12, bias=.04).tube(P((-3, 35), (3, 35)), [.6, .6]))
def gear(b, g):                                         # rope: from the right shoulder to the left hip, three turns
    P = g.chest; Q = dict(s=((-4.8, 25.2), (-1.4, 31), (4.6, 37.4)), se=((-4.4, 25.2), (0, 31), (5, 36.8)), e=((-1.6, 25), (1.4, 30), (3.6, 35)), ne=((3.6, 25), (-.6, 31), (-5, 37)), n=((4.8, 25.2), (1.2, 31), (-5, 37.4)))[g.face]
    for i in (2, 1, 0):
        o = i * 1.25; f = Form("rope", line=.36, shade=.16, bias=-.05 * i).tube(P(*[(x + (o if g.face in ("s", "se", "e") else -o) * .55, y - o * .75) for x, y in Q]), [.72, .72, .72]); c = curve(P(*[(x + (o if g.face in ("s", "se", "e") else -o) * .55, y - o * .75) for x, y in Q]), False); L = np.linspace(0, len(c) - 1, 13).astype(int); u = np.sign(Q[-1][0] - Q[0][0])
        for j in L: f.fold([(c[j][0] - .7 * u, c[j][1] + .55), (c[j][0] + .7 * u, c[j][1] - .55)], .2, -.28, 0)
        b.lay(f)
def arm(b, g, side):
    sleeve(b, g, side, "cloth", 1.05, .15); a = g.limb[side]; b.lay(Form("skin", bias=a["dim"]).tube([a["mid"](.15), a["wrist"]], [1.75 * a["r"], 1.15 * a["r"]])); b.lay(Form("cloth", bias=a["dim"] - .03, shade=.14).tube([a["mid"](.08), a["mid"](.22)], [2.0 * a["r"], 1.9 * a["r"]]))
def held(b, g, side):
    if side == 1: return
    f, s, h = g.p.hands[-1]; x, y = g.limb[-1]["wrist"]; w = .5 * f if g.p.walk else 0; T, B = g.at(f + 1.4 - w * .2, s, 46), g.at(f - .4 + w * .3, s - .2, 1.2); m = (x + g.limb[-1]["dir"][0] * 1.6, y + 1.4)
    b.lay(Form("stick").tube([T, m, B], [.55, .62, .5])); b.lay(Form("stick", bias=.05).shape([(T[0] - .8, T[1] - .7), (T[0] + .7, T[1] - .9), (T[0] + .9, T[1] + .8), (T[0] - .7, T[1] + .9)], .9))
def collar(b, g):
    P = g.chest; F = lambda **k: Form("red", line=.34, **k)
    if g.face == "s": b.lay(F().tube(P((-3.4, 24.4), (-1.8, 26), (0, 26.6), (1.8, 26), (3.4, 24.4)), [1, 1.2, 1.3, 1.2, 1])); K, D_ = (-1.2, 27), ((-2.8, 30.2), (-.6, 30.8))
    elif g.face == "se": b.lay(F().tube(P((-3.6, 24.2), (-.8, 26.2), (2.2, 26.6), (4, 25.4)), [1, 1.25, 1.3, 1])); K, D_ = (1.4, 27.2), ((.2, 30.2), (2.4, 30.8))
    elif g.face == "e": b.lay(F().tube(P((-3.4, 24), (-.6, 25.8), (2.6, 26.6)), [1.05, 1.2, 1.1])); K, D_ = (3, 27), ((2.2, 30), (3.8, 30.4))
    else: b.lay(F().tube(P((-3.6, 24.6), (0, 25), (3.6, 24.6)), [1, 1.1, 1])); return
    for e in D_: b.lay(F(shade=.12).tube(P(K, ((K[0] + e[0]) / 2, (K[1] + e[1]) / 2), e), [.6, .95, .35]))
    b.lay(F(bias=.04, shade=.1).shape(P((K[0] - .9, K[1] - .7), (K[0] + .9, K[1] - .7), (K[0] + .8, K[1] + .8), (K[0] - .8, K[1] + .8)), .9))
def _sides(h):
    from hair import Hair, line
    q = Hair(h, mass=.42, shine=.18); q.scalp(line(.62, .72, 1.3, back=1.5), k=-.12, r=.5)
    for i, az in enumerate((66, 84, 104, 126, 150, 176, -66, -84, -104, -126, -150)): q.lock([(az, .7, 1.05), (az, 1.0, 1.12), (az, 1.42 + .08 * (i % 2), 1.09)], [.6, .85, .25], k=.05 * (-1) ** i)
    return q
def _beard(sex, face):
    from beard import Beard, bulk
    q = Beard(sex); bulk(q, lambda a: np.interp(a, [0, 30, 60, 84], [6.2, 5.2, 2.2, -.8]), 1.1, 1.3); q.P = [p + [0, 0, .55 * (face == "e")] for p in q.P]; q.K = [np.asarray(k) - .02 for k in q.K]; return q
def on_head(b, g):
    from strands import lay; from beard import Face
    lay(b, g, lambda: _beard("m", g.face), ("beard", "hodge"), "beard", "over", thr=-9, shade=.12, line=.22, solid=Face("m").solid()); own_hair(b, g, "hodge", _sides)
    P = g.head; e = {"s": 0, "se": .5, "e": .8, "ne": .3, "n": 0}[g.face]; back = g.face in ("ne", "n"); y = 14.6 if not back else 15.4
    f = Form("straw", line=.5, shade=.3)                 # the brim, seen from a little above; wavy, nobody has ever ironed it
    f.shape(P((-14 + e, y - .2), (-9, y - 2.5), (0 + e, y - 3.3), (9, y - 2.8), (14.2 + e, y - 1), (12.4 + e, y + .7), (7 + e, y + (1.7 if not back else 1.2)), (0 + e, y + (2.2 if not back else 1.4)), (-7 + e, y + 2), (-12.4 + e, y + 1.2)), 2.4, .5).fold(P((-12.6 + e, y + .2), (-5, y + 1.2), (0 + e, y + 1.3), (6, y + 1), (12.8 + e, y - .2)), .5, .35, 0); b.lay(f)
    c = Form("straw", line=.4, shade=.22).shape(P((-5.2 + e, y - .6, 1), (-5, y - 4), (-3.9, y - 7), (-1.4, y - 8.3), (1.8, y - 8.2), (4.3, y - 6.8), (5.2 + e, y - 3.8), (5.4 + e, y - .8, 1), (0 + e, y + .7)), 4.6, .85)
    for k in (2.8, 4.6, 6.4): c.fold(P((-5 + e, y - k), (0 + e, y - k + 1.1), (5.1 + e, y - k)), .22, -.28, 0)
    b.lay(c); b.lay(Form("red", line=.3, shade=.1).tube(P((-5.1 + e, y - 1.5), (0 + e, y - .3), (5.3 + e, y - 1.7)), [.85, .95, .85]).inside(c) if 0 else Form("red", line=.3, shade=.1).tube(P((-4.9 + e, y - 1.5), (0 + e, y - .3), (5 + e, y - 1.7)), [.8, .95, .8]))
