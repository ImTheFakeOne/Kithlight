"""Pip Ottery, nine: skinny, freckled, ears like jug handles. A rust jumper knitted for somebody with longer arms, short trousers, one sock that stays up,
and Grandad's brass lantern, lit, held as high as the right arm goes, because that is how Keepers do it."""
from folk import *
ARM = dict(s=(3, -10.6, 41.6), se=(-1, -11.4, 42), e=(9.2, -7, 40), ne=(1, -10.4, 42), n=(3, -10.6, 41.6))      # the lantern hand, by facing: beside the face, never over it
def _pose(p, face="s"):
    p.lamp = None; q = [0, .5, 1, .5][p.k % 4]
    if p.anim == "walk": p.hands[1] = (p.hands[1][0] * .95, 7.8, p.hands[1][2] + 1); A = ARM[face]; p.hands[-1] = (A[0] + [.4, .2, 0, -.4, -.2, 0][p.k], A[1], A[2] - p.bob); p.sway *= 1.3
    else: p.tilt = -.5; p.lean *= .6; p.legs = {1: (3, 3.6, 2.6, 0), -1: (-.8, -2.8, 2.6, 0)}; p.hands[1] = (.4, 8.4, 20.6 + q * .4); A = ARM[face]; p.hands[-1] = (A[0], A[1], A[2] + (q * .5 if p.anim == "idle" else p.k))
BODY = dict(sex="m", size=.81, sh=.84, ch=.78, wa=.78, hi=.80, he=.86, dep=.84, arm=.72, leg=.74, up=-.6, feet=.9, neck=.72, stride=.74, jaw=[1., 1.02, 1., .88], face={
"s": """
...............
..hhh.....hhh..
...............
..kkkk...kkkk..
..WigW...WigW..
..WigW...WigW..
...--..+..--...
..-.-..+..-.-..
...-..-*-..-...
...............
.....nmmmn.....
......WWl......
......---......
.......+.......""",
"se": """
...............
...hhh....hh..
..............
...kkkk..kkk..
...WigW..Wig..
...WigW..Wig..
....--..+.--..
...-.-..+..-..
....-...-*-...
..............
......nmmmn...
........WW....
.......---....
........+.....""",
"e": """
.............
......hhh....
.............
......kkk....
......Wig....
......Wig....
.......--....
.....-.-..+..
......-..n...
.............
.......mmm...
.........W...
........--...
.............""",
"ne": "...\n..h\n...\n..k\n...\n.-."}, edge=[0, 0, 0, 0, 0, -1, -1, -1, -1, 0, 1, 1, 0, 0, 0, 0, -1, 0, -1])
COLOURS = dict(skin="2c161a 6a3628 ac623e dc9a64 f6ca94 feebc2", hair="160c10 3c1f1a 6c3e26 a46a38 d89c58 f8d08c", eyes="0c0a0a 2c1c12 5c3a1e 94663a d0a464", main="200c10 5a2018 a0401c d8702c f4a854 fee0a0",
 trim="14121a 26242e 403c48 625c66 8c8688 bab4ac", leather="180e10 331e1a 5c3828 88583a b4825a dab284", metal="1c100e 4a2a14 86581e c08c34 ecc460 fff0b0")
stuff("shirt", "24202a 58505a 948a80 ccc0a0 f4ecc8 fefae6", -.04); stuff("wool", "1e1a20 443e42 746a68 a89c8c d8ccb0 f4ecd2", -.05); stuff("fire", "8a3014 d8701c fcb040 ffe48c fffcdc")
def leg(b, g, side):
    l = g.leg[side]; r, d = l["r"], l["dim"]; K, A, m = l["knee"], l["ankle"], l["shin"]
    b.lay(Form("skin", bias=d + .1).tube([l["hip"], K, A], [2.4 * r, 2.0 * r, 1.5 * r])); b.lay(Form("wool", bias=d - .04).tube([m(.22 if side == 1 else .56), m(.6), A], [2.1 * r, 1.95 * r, 1.6 * r])); b.lay(Form("wool", bias=d, shade=.06, line=.2).band(m(.20 if side == 1 else .52), m(.32 if side == 1 else .70), 2.35 * r, 2.3 * r)); boot(b, g, side, top=.70, cuff=None)
    h = np.array(l["hip"]); k = np.array(K); b.lay(Form("trim", bias=d).tube([tuple(h), tuple(h + (k - h) * .5), tuple(h + (k - h) * .86)], [3.1 * r, 3.1 * r, 3.0 * r])); b.lay(Form("trim", bias=d - .05, shade=.14).band(tuple(h + (k - h) * .74), tuple(h + (k - h) * .92), 3.15 * r, 3.1 * r))
def skirt(b, g):                                        # the seat of the trousers, then the jumper's hem hanging well over it
    P, w, f = g.hips, g.sway * .3, g.face; W0 = dict(s=5.4, n=5.4, se=4.9, ne=5, e=3.9)[f]; b.lay(Form("trim").shape(P((-W0, 36, 1), (W0, 36, 1), (W0 + .4, 40), (W0 * .9, 43), (0, 42.2), (-W0 * .9, 43), (-W0 - .4, 40)), 4, .8))
def torso(b, g): pass
def belt(b, g):
    P, C, f, w = g.hips, g.chest, g.face, g.sway * .3
    S = dict(s=((2.8, 24.6), (5.6, 25.8), (7.4, 28), (7.2, 32)), n=((3, 24.6), (5.6, 25.8), (7.3, 28.2), (7.1, 32)), se=((3, 24.8), (5.4, 26.6), (6.4, 29), (6.5, 32.4)), ne=((3, 24.6), (4.8, 25.8), (6.4, 28.2), (6.4, 32)), e=((1.8, 24.8), (3.8, 27), (4.8, 30), (4.8, 33)))[f]; Z = dict(s=S, n=S, se=((3.4, 24.6), (5.4, 25.8), (6.6, 28.4), (6.6, 32)), ne=((3, 24.6), (4.8, 25.8), (6.6, 28.2), (6.6, 32)), e=((2.4, 24.6), (4, 25.8), (5.2, 28.6), (5.2, 33)))[f]; R, L = S[-1][0], Z[-1][0]
    c = Form("main").shape([*C(*S), *P((R + .2, 36.4), (R + .1 + w, 40.2), (R - .8 + w, 41.8, 1), (w, 42.6), (.8 - L + w, 41.8, 1), (-L - .1 + w, 40.2), (-L - .2, 36.4)), *C(*[(-x, y) for x, y in Z[::-1]])], 5, .88).slope(-.045, -.04, (0, 32))
    c.fold(P((-L, 38.4), (0, 39.2), (R, 38.2)), .6, -.5, 0).fold(P((-L + 1, 36), (0, 36.6), (R - 1, 35.6)), .6, .3)
    if f in ("s", "se"): c.fold(C((-L + 1.8, 30), (-2.6, 33), (-2.4, 37)), .8, .45)
    b.lay(c); m = 0 if f in "sn" else .3
    for i, y in enumerate((28.4, 31, 33.6, 36.2)): b.lay(Form("main", bias=-.12, line=0, shade=0).tube(C((-7.4, y - .6), (m, y + (.5 if f in ("s", "se", "e") else -.2)), (7.4, y - .6)), [.24] * 3).inside(c))      # rows of knitting
    rib = Form("main", bias=-.07, line=.24, shade=.1).tube(P((-L + .5 + w, 40.8), (w, 41.6), (R - .5 + w, 40.8)), [1, 1.05, 1])
    for x in np.linspace(-L + 1, R - 1, 8 if f in "sn" else 7): rib.fold(P((x + w, 39.6), (x + w, 42.6)), .2, -.35, 0)
    b.lay(rib)
def arm(b, g, side):
    a = g.limb[side]; r, d, m = a["r"], a["dim"], a["mid"]; sleeve(b, g, side, "main", 1.12, .82); b.lay(Form("main", bias=d - .06, shade=.12).band(m(.72), m(1.0), 1.95 * r, 1.8 * r))
    if side == -1: b.lay(Form("main", bias=d + .03, shade=.12, line=.24).band(m(.44), m(.68), 2.45 * r, 2.25 * r))      # pushed up, slides down
def held(b, g, side):
    if side == 1: return
    a = g.limb[-1]; v = a["dir"]; x = round((a["wrist"][0] + v[0] * 1.3 + ([.4, .2, -.2, -.4, -.2, .2][g.p.k] if g.p.walk else 0)) * 2) / 2; y = round((a["wrist"][1] + v[1] * 1.3 + .4) * 2) / 2; M = lambda k=0., **q: Form("metal", bias=k, **q)
    b.lay(M(shade=0).tube([(x - 1.7, y + 3.2), (x - 1.6, y + 1), (x, y - .1), (x + 1.6, y + 1), (x + 1.7, y + 3.2)], [.32] * 5))
    b.lay(Form("fire", shade=0, line=0).shape([(x - 2, y + 4.8, 1), (x + 2, y + 4.8, 1), (x + 2.1, y + 9.4, 1), (x - 2.1, y + 9.4, 1)], 1)); b.dab(x, y + 4.8, "aabbbbaa\nabbccbba\nabccccba\nbbcddcbb\nbccddccb\nbccddccb\nbbcddcbb\nabbccbba\naabbbbaa", dict(a=("fire", 3), b=("fire", 5), c=("fire", 6), d=("fire", 8)))
    b.lay(M().shape([(x - .7, y + 2, 1), (x + .7, y + 2, 1), (x + 1.6, y + 3.1), (x + 3, y + 4.4), (x + 3, y + 5.1, 1), (x - 3, y + 5.1, 1), (x - 3, y + 4.4), (x - 1.6, y + 3.1)], 1.9))
    for k in (-2.1, 2.1): b.lay(M(line=.1, shade=0).tube([(x + k, y + 5), (x + k * 1.05, y + 9.5)], [.34, .34]))
    b.lay(M(line=.1, shade=0).tube([(x, y + 5), (x, y + 9.5)], [.2, .2])); b.lay(M().shape([(x - 2.9, y + 9.3, 1), (x + 2.9, y + 9.3, 1), (x + 3, y + 10.6), (x + 2.2, y + 11.4, 1), (x - 2.2, y + 11.4, 1), (x - 3, y + 10.6)], 1.3))
def collar(b, g):
    P, f = g.chest, g.face; K = lambda k=0: Form("shirt", bias=k, line=.34); N = lambda k=0: Form("main", bias=k, line=.3)
    if f == "s":
        b.lay(N().tube(P((-4, 25), (-1.8, 27), (0, 27.6), (1.8, 27), (4, 25)), [.95, 1.1, 1.1, 1.1, .95]))
        for s in (-1, 1): b.lay(K(.04 if s < 0 else -.06).shape(P((s * .3, 26.2), (s * 2.6, 23.8), (s * 4.4, 23.8), (s * 4, 26), (s * 2, 27.8, 1)), 1, .8))
    elif f == "se": b.lay(N().tube(P((-4, 24.8), (-.4, 27), (2.6, 27.4), (4.6, 25.8)), [.95, 1.1, 1.1, .9])); b.lay(K(-.06).shape(P((2.4, 26.2), (4.2, 24.4), (5, 25), (4.6, 26.8), (3.4, 27.6, 1)), .9, .8)); b.lay(K(.04).shape(P((2, 26.2), (-1, 24.4), (-3.8, 23.4), (-4.2, 25), (-1.6, 27), (.8, 28, 1)), 1, .8))
    elif f == "e": b.lay(N().tube(P((-3.8, 24.8), (-.4, 26.4), (3.4, 27.2)), [1, 1.1, 1])); b.lay(K(.02).shape(P((3.2, 25.6), (0, 24.2), (-3, 23.4), (-3.6, 25), (-1, 26.6), (2, 27.8, 1)), 1, .8))
    else: b.lay(N().tube(P((-4, 25), (0, 25.8), (4, 25)), [.95, 1.05, .95])); b.lay(K(.02).shape(P((-3, 23.4), (3, 23.4), (3.8, 24.8), (0, 25.8), (-3.8, 24.8)), 1, .8))
def _hair(h):
    from hair import Hair, line
    q = Hair(h, shine=.24); q.scalp(line(.60, .72, 1.2, back=1.42), k=-.18, lift=1.06)
    for i, (a0, a1, t1, a2, t2, l2) in enumerate(((-30, -50, .55, -60, 1.0, 1.22), (-16, -30, .50, -38, .84, 1.16), (0, -12, .46, -18, .92, 1.14), (12, 8, .46, 4, .82, 1.15), (26, 26, .50, 22, .92, 1.16), (44, 46, .55, 42, .84, 1.20), (60, 66, .60, 66, 1.02, 1.24),
            (-60, -84, .62, -88, 1.18, 1.18), (60, 84, .62, 90, 1.16, 1.18), (-90, -112, .70, -122, 1.32, 1.22), (90, 112, .70, 124, 1.34, 1.22), (-130, -146, .74, -144, 1.52, 1.20), (130, 146, .74, 150, 1.5, 1.20), (170, 180, .74, 182, 1.6, 1.18))): q.lock([(a0, .12, 1.10), (a1, t1, 1.25), (a2, t2, l2)], [.8, 1.05, .18], k=.05 * (-1) ** i)
    for i, (x, z, dx, dz, up, k) in enumerate(((-2.6, .2, -2.0, .6, 1.5, .05), (-1.2, -1.4, -1.5, -1.4, 2.5, -.03), (.5, -1.0, .9, -1.0, 2.9, .05), (1.8, -.6, 2.2, -.2, 1.8, -.02), (.4, 1.2, -.9, 1.6, 1.6, .06), (-.4, -3.0, .2, -2.4, 1.2, 0))):
        o = h.c + np.array([x, h.r[1] * (1.13 - .035 * abs(x)), z]); q.lock([o, o + [dx * .35, up * .5, dz * .3], o + [dx, up, dz]], [1.0, .6, .12], k=k, polar=False, root=.06)      # the crown, which no comb has ever won
    return q
def on_head(b, g):
    P, f = g.head, g.face; own_hair(b, g, "pip", _hair); E = lambda x, k, w: b.lay(Form("skin", bias=k, line=.12, shade=.06).shape(P((x - .9 * w, 16.9), (x + w, 16.6), (x + 1.35 * w, 18.2), (x + .6 * w, 20.4), (x - .8 * w, 20.6)), 1))
    if f in ("s", "n"): E(-5.1, .02, -1); E(5.1, -.14, 1); [b.dab(*P((x, 18.1))[0], "=\n-", {}) for x in (-5.4, 5.4)] if f == "s" else 0
    elif f == "se": E(-3.4, .04, -1); b.dab(*P((-3.6, 18))[0], "-=\n.-", {})
    elif f == "e": E(-1.5, .04, -1); b.dab(*P((-1.8, 18))[0], "-=\n.-", {})
    else: E(1.4, .02, 1); b.dab(*P((1.7, 18))[0], "=-\n-.", {})
def figure(face, anim, k):
    """Like everybody else, but his arm goes up where the light doesn't hide his face."""
    m = sys.modules[__name__]; m.crown = on_head; BODIES["pip"]["pose"] = lambda p: _pose(p, face); return recolour(body(Figure("pip", face, anim, k), m).done(), COLOURS)
