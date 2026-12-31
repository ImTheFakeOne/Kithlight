"""Posy Dunnock, past sixty, keeps the Second Helping: round, warm, quick on her feet and not easily fooled. Silver bun with a wooden spoon through it,
blue dress, plum apron, a towel over the shoulder, the house keys at her belt. She stands with a fist on her hip and walks in short, brisk steps."""
from folk import *
def _pose(p):
    p.lamp = None; p.lean *= .4
    if p.anim == "walk": p.hands = {s: (h[0] * .55 + .6, h[1] * 1.12, h[2] + 1.6) for s, h in p.hands.items()}; p.sway *= 1.3
    else: p.hands[-1] = (.6, -10.6, 24.6) if p.anim != "talk" else [(6, -9, 26), (7, -10.5, 28)][p.k]; p.hands[1] = (4.6, 6.6, 22.4 + p.breath * .4)
BODY = dict(sex="f", size=.95, sh=.98, ch=1.12, wa=1.42, hi=1.26, he=1.22, dep=1.42, arm=1.02, leg=.96, up=-.4, feet=.86, neck=.92, bust=1.3, stride=.72, jaw=[1., 1., .98, .92], pose=_pose, face={
"s": """
...hh.....hh...
..h--h...h--h..
...-=-.+.-=-...
..kkkk...kkkk..
.-WigW.+.WigW-.
..-ig-.+.-ig-..
..-=-..+..-=-..
.+.....+-....+.
......-*n-.....
...-.......-...
....-nmmmn-....
.....-lll-.....
......---......
.......+.......""",
"se": """
...hhh...-hh..
..h.-......-..
..-+++..+.++..
...kkkk..kkk..
.-.wigW+.wig..
...-ig-+.+ig..
....--...+....
..+.....++....
.......-+-....
.....-........
......-mmmn...
.-.....lll....
........--....
.......++.....""",
"e": """
......hhh....
.....h.......
.............
....kkkk.....
...-..Wig....
.....-=ig....
......==..+..
....+....-+..
.........n...
......-......
......-.mm...
........ll...
........--...
............."""})
COLOURS = dict(skin="2c141c 5e2c30 9a5648 cc8a6c ecba94 fce2c0", hair="221c28 4e4654 847c84 b6aeac dcd6cc faf6ea", eyes="0c0c14 1e2a3c 3e5674 7a96ae c6d8e0", main="0e1020 1e2844 34466c 54709a 86a2c2 b8ccdc",
 trim="1a0c18 3c1a34 6a2f50 964c6c be7c90 e0b0b6", leather="170e14 32201f 5c3a2c 8a5c3e b58a58 dcb888", metal="1c1410 4a3420 86602c c0923c ecc668 fdf0b0")
stuff("cloth", "26202a 5a5058 948a84 c8c0ac ece6d0 fdfaec", -.04); stuff("spoon", "1c1010 3e2218 6a4028 98663e c4925c e8c48c")
def leg(b, g, side): trousers(b, g, side); shoes(b, g, side)
def skirt(b, g):
    gown(b, g, "main", hem=55.6, flare=2.6); P, a, z, w = g.hips, g.air, abs(g.ph), g.sway * .5
    if g.face == "s": A = [(-4.4, 36, 1), (4.4, 36, 1), (5.4, 43), (5.7 + w, 52.6, 1), (w, 53.4), (-5.7 + w, 52.6, 1), (-5.4, 43)]
    elif g.face == "se": A = [(-1.8, 36, 1), (5, 36, 1), (6.3, 43), (7.2 + .8 * z, 52.4, 1), (3, 53.4), (-2.6, 52.8, 1), (-2.4, 43)]
    elif g.face == "e": A = [(.6, 36, 1), (4, 36, 1), (5.5, 43), (6.7 + .9 * z, 52.4, 1), (3.6, 53.2), (.4, 52.8, 1), (.2, 43)]
    else: A = None
    if A:
        c = Form("trim").shape(P(*A), 4.4, .75).slope(-.04, -.03, (0, 44)); m = (A[0][0] + A[1][0]) / 2; c.fold(P((m - 1.6, 37.4), (m - 2.4, 45), (m - 2.6 + w, 53)), .7, -.55, 0).fold(P((m + 1.4, 37.4), (m + 2, 45), (m + 2.4 + w, 53)), .7, .5); b.lay(c)
        if g.face != "e": k = Form("trim", bias=.03, line=.25, shade=.1).shape(P((m - 2.2, 41.4, 1), (m + 2.4, 41.4, 1), (m + 2.2, 45.2), (m, 46.2), (m - 2, 45.2)), 1.2, .6); b.lay(k)
    else:                                              # behind: the apron's bow
        x = 0 if g.face == "n" else -1
        for s in (-1, 1): b.lay(Form("trim", shade=.12).tube(P((x + s * .4, 37), (x + s * 1.2, 41), (x + s * (1.5 + .2 * a), 45.5)), [.5, .7, .55]))
        for s in (-1, 1): b.lay(Form("trim", shade=.15).shape(P((x, 36.6), (x + s * 2.6, 34.9), (x + s * 3.2, 36.8), (x + s * 2.4, 38.2)), .9))
        b.lay(Form("trim").shape(P((x - .8, 35.8), (x + .8, 35.8), (x + .8, 37.6), (x - .8, 37.6)), .7))
def torso(b, g):
    bodice(b, g); P = g.chest
    if g.face in "s": b.lay(Form("trim", line=.28).shape(P((-3.4, 28, 1), (3.4, 28, 1), (4.6, 32), (4.4, 37.4, 1), (-4.4, 37.4, 1), (-4.6, 32)), 3.6, .7).fold(P((-3.8, 32.4), (0, 33), (3.8, 32.4)), .7, -.35)); S = (((-3, 28.2), (-4, 25.6)), ((3, 28.2), (4, 25.6)))
    elif g.face == "se": b.lay(Form("trim", line=.28).shape(P((-.6, 28, 1), (4.6, 28.2, 1), (5.8, 32), (5, 37.4, 1), (-1.6, 37.4, 1), (-1.4, 32)), 3.2, .75)); S = (((-.4, 28.2), (-2.6, 25.6)), ((4.4, 28.3), (3.8, 25.8)))
    elif g.face == "e": b.lay(Form("trim", line=.28).shape(P((2.2, 28.2, 1), (4.2, 28.4), (4.8, 31), (4, 37.4, 1), (1.4, 37.4, 1), (1.6, 32)), 1.6, .8)); S = (((2.6, 28.4), (-.2, 25)),)
    else: S = (((-3.4, 25.4), (2.4, 36.4)), ((3.4, 25.4), (-2.4, 36.4))) if g.face == "n" else (((-3.6, 25.4), (1, 36.4)), ((2.6, 25.4), (-2.6, 36.4)))
    for q in S: b.lay(Form("trim", line=.25, shade=.12, bias=.02).tube(P(*q), [.75, .7]))
def belt(b, g):
    P = g.hips; x0, x1 = dict(s=(-5.5, 5.5), se=(-4.7, 5.1), e=(-3.7, 3.9), ne=(-4.8, 5.4), n=(-5.3, 5.3))[g.face]; b.lay(Form("trim", bias=-.06, shade=.18).shape(P((x0, 35.2, 1), (x1, 35.2, 1), (x1, 36.8, 1), (x0, 36.8, 1)), .8, .7))
    if g.face in ("s", "se", "e"):                       # the keys of the house
        x, y = P(({"s": 4.4, "se": -3.4, "e": -1.4}[g.face], 37))[0]
        b.lay(Form("metal", shade=.12).tube([(x - .8, y + .2), (x - .9, y + 1.5), (x, y + 2), (x + .9, y + 1.5), (x + .8, y + .2)], [.3] * 5))
        for q, l in ((-.7, 3.4), (.1, 4.2), (.9, 3.2)): b.lay(Form("metal", shade=.1).tube([(x + q * .8, y + 1.8), (x + q * 1.3, y + 1.8 + l * .8)], [.34, .34])); b.lay(Form("metal", shade=0).shape([(x + q * 1.3, y + l), (x + q * 1.3 + .9, y + l), (x + q * 1.3 + .9, y + l + .9), (x + q * 1.3, y + l + .9)], .4))
def arm(b, g, side):
    sleeve(b, g, side, "main", 1.02, .1); a = g.limb[side]; b.lay(Form("skin", bias=a["dim"]).tube([a["mid"](.12), a["wrist"]], [1.62 * a["r"], 1.05 * a["r"]])); E = a["mid"](.1); b.lay(Form("cloth", bias=a["dim"] - .04, shade=.12).tube([a["mid"](.06), a["mid"](.2)], [1.95 * a["r"], 1.85 * a["r"]]))
def shoulder(b, g):                                     # the towel
    P = g.chest; f = Form("cloth")
    if g.face == "s": f.shape(P((-7, 25.6), (-3.6, 24.8), (-3, 28), (-3.4, 34.6, 1), (-7, 34, 1), (-7.4, 29)), 1.8, .8).fold(P((-5.4, 26), (-5.2, 34.4)), .5, -.5, 0)
    elif g.face == "se": f.shape(P((-6.4, 26), (-2.6, 24.8), (-1.6, 28), (-1.8, 34, 1), (-5, 34.4, 1), (-6, 29)), 1.8, .8).fold(P((-4.2, 26), (-3.6, 34)), .5, -.5, 0)
    elif g.face == "e": f.shape(P((-3.4, 25.4), (1.4, 25.2), (2, 28), (1.4, 32.6, 1), (-2.6, 32.6, 1), (-3.8, 28)), 1.8, .8).fold(P((-1, 25.6), (-.8, 32.6)), .5, -.5, 0)
    elif g.face == "ne": f.shape(P((1.6, 24.8), (5.4, 26), (5.8, 30), (5, 35, 1), (1.4, 34.6, 1), (1.2, 29)), 1.8, .8).fold(P((3.4, 26), (3.2, 34.6)), .5, -.5, 0)
    else: f.shape(P((3.4, 24.8), (7, 25.8), (7.2, 30), (6.8, 35.4, 1), (3, 35, 1), (2.8, 29)), 1.8, .8).fold(P((5, 26), (5, 35)), .5, -.5, 0)
    b.lay(f)
    P2 = {"s": ((-7, 32.2), (-3.4, 32.8)), "se": ((-5.2, 32.4), (-1.9, 32.2)), "e": ((-2.8, 30.8), (1.6, 30.8)), "ne": ((1.4, 32.8), (5.2, 33.2)), "n": ((3, 33.2), (6.9, 33.6))}[g.face]
    b.lay(Form("main", line=0, shade=0, bias=.1).tube(P(*P2), [.3, .3]).inside(f))
def collar(b, g):
    P = g.chest; F = lambda: Form("cloth", line=.3)
    if g.face == "s": b.lay(F().tube(P((-3.4, 24.2), (-1.9, 25.6), (0, 26.2), (1.9, 25.6), (3.4, 24.2)), [.8, .95, 1, .95, .8])); b.dab(*P((0, 25.6))[0], "ab\nbc", dict(a=("metal", 8), b=("metal", 6), c=("metal", 3)))
    elif g.face == "se": b.lay(F().tube(P((-3.6, 24), (-1, 25.8), (2, 26.2), (4, 25)), [.8, .95, 1, .8])); b.dab(*P((2.3, 25.6))[0], "ab\nbc", dict(a=("metal", 8), b=("metal", 6), c=("metal", 3)))
    elif g.face == "e": b.lay(F().tube(P((-3.4, 23.8), (-.6, 25.2), (2.4, 25.8)), [.85, .95, .85]))
    else: b.lay(F().tube(P((-3.6, 24.6), (0, 24.9), (3.6, 24.6)), [.75, .8, .75]))
def _hair(h):
    from hair import Hair, line
    q = Hair(h, mass=.42, shine=.26); q.scalp(line(.60, .78, back=1.3), k=-.16); K = h.at(180, .14, 1.30)
    for i, az in enumerate((0, 22, -22, 44, -44, 66, -66, 88, -88, 114, -114, 142, -142, 168, -168)):
        t0 = line(.56, .74, back=1.3)(az) - .04; m = h.at(az + (180 - abs(az)) * (.26 if az >= 0 else -.26), t0 * (.5 if abs(az) < 100 else .66), 1.17); q.lock([h.at(az, t0, 1.03), h.at(az, t0 * .8, 1.14), m, K + [0, -.4, .2]], [.45, .9, .95, .5], k=.035 * (-1) ** i, polar=False)
    for i in range(7): a = i * 51.4; e = lambda d, r_: K + [r_ * cos(radians(a + d)), 1.2 + .3 * sin(radians(a * 2)), -.5 + r_ * .8 * sin(radians(a + d))]; q.lock([e(0, 1.9), e(40, 2.2), e(80, 1.7)], [1.1, 1.35, .8], k=.05 * (-1) ** i, polar=False)
    q.ball(K + [0, 2.6, -.5], 1.7, k=.05)
    for s in (1, -1): q.lock([(s * 54, .72, 1.08), (s * 66, .95, 1.17), (s * 68, 1.3, 1.12)], [.3, .42, .15], k=.05)
    return q
from math import radians
def on_head(b, g):
    P = g.head; a, c = dict(s=((-4.6, 5.4), (4.4, 9.4)), se=((-6.4, 6), (1.2, 8.6)), e=((-6.2, 5.2), (-1, 8.8)), ne=((-4.4, 5.6), (4, 8.6)), n=((-4.4, 5.6), (4.8, 9.2)))[g.face]
    b.lay(Form("spoon").tube(P(a, c), [.42, .36])); b.lay(Form("spoon").shape(P((a[0] - 1.1, a[1] - .9), (a[0] + .5, a[1] - 1.1), (a[0] + .9, a[1] + .5), (a[0] - .6, a[1] + .9)), 1)); own_hair(b, g, "posy", _hair)
