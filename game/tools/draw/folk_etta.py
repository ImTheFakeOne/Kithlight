"""Etta Quick, your rival, fifteen: lean, long-legged, always leaning forward. Red hair blown back, freckles, a scraped nose, a short green jacket with a
button gone and a yellow scarf that flies behind her even when she stands. Nothing in her hands: she left it somewhere."""
from folk import *
def _pose(p):
    p.lamp = None
    if p.anim == "walk":
        p.tilt = 2.2; p.air *= 1.35; p.bob = [.2, 1.3, .3, .2, 1.3, .3][p.k]
        for s in (1, -1): f, y, h = p.hands[s]; p.hands[s] = (f * 1.25 + .6, y * 1.02, h + 2.6 + .25 * abs(f))
    else:
        p.tilt = 1.1; p.lean = -.9; p.air = [.7, .95, 1.15, .9][p.k]; p.hands[1] = (1.4, 9.2, 21.6 + p.breath); p.hands[-1] = (2.4, -7.6, 21.4) if p.anim == "idle" else [(7, -8, 28), (9, -8.5, 30)][p.k]; p.legs[1] = (5, 3.4, 2.6, 0)
BODY = dict(sex="f", size=.93, sh=.80, ch=.74, wa=.74, hi=.82, he=.86, dep=.80, arm=.70, leg=.76, up=1.9, feet=.92, neck=.72, bust=.15, stride=1.16, jaw=[.97, .95, .86, .80], pose=_pose, face={
"s": """
..hhh.....hhh..
..--h.....h--..
.......+.......
..kkkk...kkkk..
..WigW.+.WigW..
...ig-.+.-ig...
...--..+..--...
..-.-..+*.-.-..
...-.-=*n.-....
...............
.....nmmmm.....
.....-lll-.....
......---......
.......+.......""",
"se": """
...hhh...hhh..
..h.-......-..
...+++..+.++..
...kkkk..kkk..
...wigW+.wig..
...+ig++.+ig..
....--..+.....
....-.-.=+....
...-.-.-+-....
..............
.......mmmm...
.-.....Lll....
........--....
.......++.....""",
"e": """
......hhh....
.....h.......
.............
....kkkkk....
......Wig....
......+ig....
......--..+..
.....-.-.=*..
......-.-n...
.............
.......mmm...
........ll...
........--...
............."""}, edge=[0, 0, 0, 0, 0, 0, 0, -1, 0, 1, 2, 2, 0, 0, 0, 0, -1, 0, -1])
COLOURS = dict(skin="2c141a 642e2e a45c48 d4906c f0be96 fde4c4", hair="200a10 551820 962f24 cb5a2e ee9450 fccb88", eyes="0a1210 163026 2e5c42 5e9466 a8cf98", main="081412 14302a 23503e 3e7856 6ca67a a6d0a0",
 trim="16110f 2e241c 4e3e2c 74603f a08a5c cbb888", leather="180f12 34201f 5c3a2a 885a3a b48456 dcb482", metal="1c1410 4a3420 86602c c0923c ecc668 fdf0b0")
stuff("scarf", "2c1814 6a3c18 b07420 e2aa38 f8d672 fef2b8", -.03); stuff("cloth", "221e28 5a5258 988e84 cfc6b0 f2ecd8", -.05)
def leg(b, g, side):
    l = g.leg[side]; trousers(b, g, side, "trim"); boot(b, g, side, top=.62, cuff=None)
    b.lay(Form("cloth", bias=l["dim"] - .02, shade=.12).band(l["shin"](.44 if side == 1 else .55), l["shin"](.66), 2.0 * l["r"], 1.75 * l["r"]))      # socks: one up, one down
    b.lay(Form("trim", bias=l["dim"] + .02, shade=.12).band(l["shin"](.0), l["shin"](.16), 2.5 * l["r"], 2.45 * l["r"]))
def skirt(b, g):                                        # the jacket's short tails over breeches
    P, z, a = g.hips, abs(g.ph), g.air; W0 = dict(s=5.5, n=5.5, se=5, ne=5.1, e=4)[g.face]
    c = Form("trim").shape(P((-W0, 36, 1), (W0, 36, 1), (W0 + .3, 40), (W0 * .85, 43), (0, 42), (-W0 * .85, 43), (-W0 - .3, 40)), 4, .8); b.lay(c); k = 0 if g.face in "sn" else a * .9 + z
    j = Form("main")
    if g.face == "s": 
        for s in (-1, 1): b.lay(Form("main", bias=0 if s < 0 else -.1).shape(P((s * .9, 35, 1), (s * 5.8, 35, 1), (s * (6.6 + .3 * a), 41, 1), (s * 3.4, 41.6), (s * 1.9, 40.6, 1)), 2.6, .9))
    elif g.face == "se": b.lay(j.shape(P((-5, 35, 1), (2, 35, 1), (1.4, 40.6, 1), (-3, 41.6), (-6.4 - k * .6, 41, 1)), 3, .9)); b.lay(Form("main", bias=-.12).shape(P((3.6, 35, 1), (5.4, 35, 1), (6, 40.6, 1), (4.4, 41, 1)), 1.4, .8))
    elif g.face == "e": b.lay(j.shape(P((-3.8, 35, 1), (2.6, 35, 1), (2.4, 40.6, 1), (-2, 41.8), (-5.4 - k * .7, 41.2, 1)), 3, .9))
    else: b.lay(j.shape(P((-W0 - .2, 35, 1), (W0 + .2, 35, 1), (W0 + 1.2, 41, 1), (.6, 41.8, 1), (0, 38.6), (-.6, 41.8, 1), (-W0 - 1.2 - k * .5, 41, 1)), 3.4, .85))
def torso(b, g):
    P = g.chest; bodice(b, g); D_ = dict(a=("metal", 8), b=("metal", 5))
    if g.face == "s":
        b.lay(Form("cloth", line=.32).shape(P((-1.9, 25, 1), (1.9, 25, 1), (1.7, 31), (1.3, 37, 1), (-1.3, 37, 1), (-1.7, 31)), 2, .7))
        for y in (29.6, 32, 36): b.dab(*P((2.9, y))[0], "ab\nbb", D_)
    elif g.face == "se":
        b.lay(Form("cloth", line=.32).shape(P((1.7, 25, 1), (4, 25.4, 1), (4.5, 30), (4, 37, 1), (2, 37, 1), (2.1, 31)), 1.8, .7))
        for y in (29.6, 32, 36): b.dab(*P((1, y))[0], "ab\nbb", D_)
    elif g.face == "e": b.lay(Form("cloth", line=.28).shape(P((3.2, 26, 1), (4.7, 30), (4, 37, 1), (3.1, 37, 1), (3.5, 31)), 1, .7))
def arm(b, g, side):
    sleeve(b, g, side, "main", 1.05, .72); a = g.limb[side]; b.lay(Form("cloth", bias=a["dim"], shade=.1).band(a["mid"](.7), a["mid"](.98), 1.6 * a["r"], 1.45 * a["r"]))
def _tail(b, P, root, n, side=0.):
    """One end of the scarf, flying."""
    pass
def back(b, g):
    if g.face not in ("n",): _fly(b, g)
def _fly(b, g):
    P, a, w = g.chest, g.air, g.sway; t = g.p.k; u = [.0, .9, .2, -.8, -.3, .6][t % 6]
    if g.face == "s": Q = [((-4, 25.4), (-8, 25.4 + u * .5), (-11.6 - a, 23.6 - u), (-15 - a * 1.4, 25 + u))], [((-4, 26), (-8, 28), (-11 - a * .8, 27.6 + u), (-13.6 - a, 30 - u))]
    elif g.face == "se": Q = [((-3.6, 25.4), (-8, 25 + u * .5), (-12 - a, 23 - u), (-16 - a * 1.6, 24.6 + u))], [((-3.6, 26), (-7.6, 27.6), (-11.4 - a, 26.8 + u), (-14.6 - a * 1.2, 29.4 - u))]
    elif g.face == "e": Q = [((-2.4, 25), (-7, 24.8 + u * .5), (-11.4 - a, 22.8 - u), (-16 - a * 1.8, 24.4 + u))], [((-2.4, 25.8), (-6.6, 27.2), (-11 - a, 26.4 + u), (-14.6 - a * 1.4, 28.8 - u))]
    elif g.face == "ne": Q = [((-2.6, 25.6), (-7, 27 + u * .5), (-11 - a, 26 - u), (-14.6 - a * 1.2, 28.6 + u))], [((-2, 26), (-5, 29.6), (-8.6 - a * .8, 30.6 + u), (-11 - a, 34 - u))]
    else: Q = [((-1.4, 25.8), (-3.6, 30), (-6.6 + u, 33.4), (-7.6 - a + u, 38.6))], [((.6, 26), (1.6, 30.6), (4 + u, 33.6), (4.6 + a + u, 37.4))]
    for i, (q,) in enumerate(Q[::-1]):
        f = Form("scarf", bias=-.05 * (i == 0)).tube(P(*q), [.95, 1.35, 1.45, 1.2]); f.fold(P(*q), .4, -.5, 0); b.lay(f); e, d = P(q[-1])[0], P(q[-2])[0]; v = np.array([e[0] - d[0], e[1] - d[1]]); v = v / max(np.hypot(*v), .1); n = np.array([-v[1], v[0]])
        for s in (-.8, 0, .8): c = np.array(e) + n * s + v * .8; b.lay(Form("scarf", line=.2, shade=0).tube([tuple(c), tuple(c + v * 1.5)], [.4, .25]))
def collar(b, g):
    P = g.chest; F = lambda k=0.: Form("scarf", bias=k, line=.36)
    if g.face == "s": b.lay(F(-.06).tube(P((-3.6, 23.8), (0, 25), (3.6, 23.8)), [1.1, 1.3, 1.1])); b.lay(F().tube(P((-4.4, 25.2), (-1.6, 26.8), (1.6, 27), (4.4, 25)), [1.2, 1.5, 1.5, 1.1]).fold(P((-4, 25.6), (0, 27.4), (4, 25.4)), .35, -.5, 0)); b.lay(F(.04).shape(P((-5.2, 24.4), (-3.2, 24.2), (-2.8, 26.6), (-4.8, 27.2)), 1.2))
    elif g.face == "se": b.lay(F(-.06).tube(P((-3.4, 23.6), (.6, 25), (4.2, 24.4)), [1.1, 1.3, 1])); b.lay(F().tube(P((-4.2, 25), (-.6, 26.8), (3, 27), (5, 25.6)), [1.2, 1.5, 1.5, 1]).fold(P((-3.8, 25.4), (1, 27.2), (4.6, 26)), .35, -.5, 0)); b.lay(F(.04).shape(P((-4.8, 24.2), (-2.8, 24), (-2.4, 26.4), (-4.4, 27)), 1.2))
    elif g.face == "e": b.lay(F(-.05).tube(P((-3.2, 23.6), (0, 24.6), (3, 25)), [1.1, 1.2, .9])); b.lay(F().tube(P((-3.8, 25), (-.6, 26.4), (3.2, 26.8)), [1.25, 1.5, 1.2]).fold(P((-3.4, 25.2), (0, 26.8), (3, 27)), .35, -.5, 0)); b.lay(F(.04).shape(P((-4.2, 23.9), (-2.4, 23.9), (-2, 26.4), (-4, 26.7)), 1.1))
    else: b.lay(F().tube(P((-4, 25), (0, 25.4), (4, 25)), [1.2, 1.4, 1.2]).fold(P((-3.6, 25.2), (0, 25.8), (3.6, 25.2)), .35, -.5, 0))
    if g.face == "n": _fly(b, g)
def _hair(h):
    from hair import Hair, line
    q = Hair(h, mass=.34, shine=.20, seam=.20); q.scalp(line(.58, .62, 1.1, back=1.36), k=-.14, lift=1.06); R = np.random.default_rng(7)
    for row, (a0, back_, up, tl) in enumerate(((-.60, .30, 1.26, 1.62), (-.34, .62, 1.28, 1.60), (-.02, .92, 1.24, 1.50), (.40, 1.16, 1.18, 1.36))):      # brow to nape, every lock with its tip in the wind
        for i, x in enumerate(np.linspace(-3.7, 3.7, 7 - row % 2)):
            j = R.uniform(-.07, .07); u = abs(x) / 3.9; q.lock([h.over(x * .94, a0 + .2 * u * u, 1.04), h.over(x, (a0 + back_) / 2 - .1, up - .06 * u), h.over(x * 1.02, back_ + j, up + .06 - .06 * u), h.over(x * (1.02 + .1 * j), back_ + .16 + j, tl + j)], [.6, .95, .75, .14], k=.06 * (-1) ** (i + row) + j * .5, polar=False)
    for s in (1, -1):
        for j, (a, t) in enumerate(((60, .70), (74, .90), (98, .92), (122, 1.08), (148, 1.22))): q.lock([(s * a, t, 1.02), (s * (a + 18), t - .02, 1.12), (s * (a + 40), t + .02, 1.24)], [.45, .72, .14], k=.05 * (-1) ** j)
    return q
def on_head(b, g): own_hair(b, g, "etta", _hair)
