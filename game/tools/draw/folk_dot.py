"""Dot Dunnock, six, Posy's granddaughter: she draws everything and asks about the rest. Mustard smock with a charcoal thumbprint, round-collared blouse,
wool stockings, a fringe somebody cut at the kitchen table, two short plaits tied in red wool and a pencil behind her right ear."""
from folk import *
import heads
def _pose(p):
    p.lamp = None
    if p.anim == "walk":                                # she skips more than she walks
        p.bob = [.2, 1.1, -.9, .2, 1.1, -.9][p.k]; p.hands = {s: (h[0] * .95, h[1] * 1.04, h[2] + 1.6) for s, h in p.hands.items()}; p.sway *= 1.4; p.air *= 1.1
    elif p.anim == "run": p.hands = {1: (p.hands[1][0], 9.4, 26), -1: (p.hands[-1][0], -9.4, 26)}; p.tilt = 1.8
    else:
        p.lean *= .5; t = [0, .5, 1, .5][p.k % 4]; p.legs[1] = (2.6, 3.0, 2.6, 0); p.legs[-1] = (-.4, -2.6, 2.6, 0)
        p.hands[1] = (3.6, 6.4, 22.6 + t * .3); p.hands[-1] = (1.2, -8, 20 + t * .4) if p.anim == "idle" else [(7, -7.4, 28), (8, -8.4, 31)][p.k]
BODY = dict(sex="f", size=.70, sh=.98, ch=1.0, wa=1.10, hi=1.0, he=1.06, dep=1.10, arm=.92, leg=.98, up=-2., feet=.92, neck=.86, bust=0, stride=.66, jaw=[1.02, 1.06, 1.06, .92], pose=_pose, face={
"s": """
...............
...hh.....hh...
...............
..kkkk...kkkk..
..WigW...WigW..
..WigW...WigW..
...--..+..--...
.+.....+.....+.
.++...-*-...cc.
.............c.
.....nmmmn.....
......Lll......
...............
.......+.......""",
"se": """
...............
....hh....h...
..............
...kkkk..kkk..
...WigW..Wig..
...WigW..Wig..
....--..+.--..
..+.....+.....
.+++....-*-...
..+...........
.......nmmn...
........Ll....
..............
........+.....""",
"e": """
.............
.......hh....
.............
......kkk....
......Wig....
......Wig....
.......--....
.....++...+..
....+++..n...
.....+.......
........mm...
.........l...
.............
.............""",
"ne": "...\n..h\n...\n..k\n...\n.+."}, edge=[0, 0, 0, 0, 0, -1, -1, -1, -1, 0, 1, 1, 0, 0, 0, 0, -1, 0, -1])
heads.D["c"] = ("coal", 5)
COLOURS = dict(skin="2e181c 743c36 b46c54 dc9e7a f4caa6 fee8ca", hair="1c100e 40241a 6e4428 a07040 cc9e62 ecca94", eyes="0c0a0a 261a12 4e3420 80603a b89868", main="26160e 5c3a18 9a6a24 cc9a3c ecc668 fbe8a6",
 trim="1a141c 342a36 584a54 82707a ae9c9c d8ccc2", leather="180e10 331e1a 5e3a2a 8c5c3e b8875c dcb68a", metal="1c1410 4a3420 86602c c0923c ecc668 fdf0b0")
stuff("cloth", "24202a 565260 8e8a90 c6c0b8 ece6d8 fdfaf0", -.05); stuff("red", "1e0a12 501a22 8a302e bc5442 e49070", .02); stuff("wood", "1c100e 4a2e18 8a5e2e c89c54 f0d290", .06); stuff("coal", "0c0a10 2a262c 4c464a 7a6a66 a88a7a")
def leg(b, g, side): trousers(b, g, side, "trim"); l = g.leg[side]; b.lay(Form("trim", bias=l["dim"] - .06).tube([l["knee"], l["ankle"]], [2.05 * l["r"], 1.5 * l["r"]])); boot(b, g, side, top=.66, cuff=None)
def torso(b, g): bodice(b, g, "cloth", False)
def skirt(b, g): pass
def belt(b, g):
    """The smock: a yoke, straps, and a wide skirt to the knee that the wind and the knees move."""
    P, f, a, w, z = g.hips, g.face, g.air, g.sway * .7, abs(g.ph); C = g.chest; h = 47.4; back = (.6 * a + 1.1 * z) * (f not in "sn"); fr = 1.3 * z * (f in ("se", "e"))
    T = dict(s=(-4.5, 4.5), se=(-3.4, 4.6), e=(-3, 3.7), ne=(-4.2, 4), n=(-4.5, 4.5))[f]; R = dict(s=8.4, se=7.8, e=6.6, ne=7.8, n=8.4)[f]
    kx = max((l["knee"][0] + 2.5 * l["r"]) / g.size - g._tip(44, 0) for l in g.leg.values()) if f in ("se", "e") else 0; fr = max(fr, kx - R + .4); mid = max(R - 2, T[1] + 1.4 + (kx - T[1] - 1.4) * .62)      # the front knee lifts the cloth
    c = Form("main").shape([*C((T[0], 27.6, 1), (T[1], 27.6, 1)), *P((T[1] + 1.4, 32), (mid, 39), (R + fr + w, h - .8, 1), (R * .5 + fr * .5 + w, h + .7), (w, h + 1), (-R * .5 - back * .5 + w, h + .7), (-R - back + w, h - .8, 1), (2 - R, 39)), *C((T[0] - 1.4, 32))], 4.6, .9).slope(-.045, -.04, (0, 38))
    for x, d, t in ((-.66, .6, 1), (-.36, -.8, 0), (-.02, .6, 1), (.34, -.8, 0), (.68, .5, 1)): c.fold(P((x * 5, 33), (x * (R - 1.6), 40), (x * R + (fr if x > .3 else -back * .6 if x < -.3 else 0) + w, h + .8)), .85, d, t)
    b.lay(c); y = 32; x0, x1 = T[0] - 1.6, T[1] + 1.6; b.lay(Form("main", bias=-.18, line=0, shade=0).tube(C((x0, y - .2), ((x0 + x1) / 2, y + .4), (x1, y - .2)), [.3] * 3).inside(c))
    for s in dict(s=((-3.9, 28, -4.4, 25), (3.9, 28, 4.4, 25)), se=((-2.6, 28, -3.2, 25), (4.2, 28, 4.2, 25.4)), e=((-1.6, 28, -1.4, 25),), ne=((-3.6, 28, -3, 25), (3, 28, 3.2, 25)), n=((-3.6, 28, -3.2, 25), (3.6, 28, 3.2, 25)))[f]: b.lay(Form("main", line=.28, shade=.12).tube(C(s[:2], s[2:]), [1.15, 1.05]))
    if f in ("s", "se"):
        m = 0 if f == "s" else 1.8; X, Y = P((m - .3, 37.4))[0]; b.lay(Form("cloth", line=.34, shade=.05, bias=.05).shape([(X - 1.7, Y - 1.7, 1), (X + 1.5, Y - 2.1, 1), (X + 1.6, Y + 1, 1), (X - 1.6, Y + 1, 1)], .5, .3)); b.dab(X, Y - 1.4, "c..c.\n.cc.c", dict(c=("coal", 4)))      # a drawing in the pocket
        b.lay(Form("main", bias=.03, line=.32, shade=.1).shape(P((m - 3.2, 37.6, 1), (m + 3.2, 37.6, 1), (m + 3, 41.6), (m, 42.8), (m - 3, 41.6)), 1.2, .6)); X, Y = C((m + 1.6, 29.4))[0]; b.dab(X, Y, ".cc\nccc\ncc.", dict(c=("coal", 3)))      # and the thumb that drew it
    if f in ("n", "ne"):
        x = 0 if f == "n" else -.8
        for s in (-1, 1): b.lay(Form("main", shade=.14, bias=.03).shape(P((x, 34), (x + s * 2.6, 32.6), (x + s * 3, 34.6), (x + s * 2, 35.6)), .9)); b.lay(Form("main", shade=.12).tube(P((x + s * .3, 34.4), (x + s * 1.1, 37), (x + s * 1.3, 39.6)), [.5, .65, .5]))
def arm(b, g, side):
    sleeve(b, g, side, "cloth", 1.12, .8); a = g.limb[side]; b.lay(Form("cloth", bias=a["dim"] - .05, shade=.1).band(a["mid"](.76), a["mid"](.98), 1.6 * a["r"], 1.55 * a["r"]))
def collar(b, g):
    P, f = g.chest, g.face; K = lambda k=0: Form("cloth", bias=k, line=.36, shade=.18)
    if f == "s":
        for s in (-1, 1): b.lay(K(.04 if s < 0 else -.05).shape(P((s * .2, 25.4), (s * 2.8, 23.6), (s * 5, 24.4), (s * 4.8, 27), (s * 2.6, 28.4), (s * .4, 27.4)), 1.3, .8))
    elif f == "se": b.lay(K(-.06).shape(P((2.2, 25.4), (4.2, 24.4), (5.4, 25.6), (5, 27.6), (2.8, 27.6)), 1.1, .8)); b.lay(K(.04).shape(P((2, 25.4), (-1, 24.4), (-4.4, 23.8), (-5, 26), (-2.8, 28), (.6, 28.6), (2.4, 27.4)), 1.3, .8))
    elif f == "e": b.lay(K(.02).shape(P((3.6, 25.2), (0, 24.2), (-3.4, 23.6), (-4.4, 25.6), (-2.2, 27.4), (1.4, 28), (3.8, 27)), 1.3, .8))
    else: b.lay(K(.02).shape(P((-3, 23.8), (3, 23.8), (5, 25.2), (4.2, 27.4), (.3, 27.6), (0, 26.6), (-.3, 27.6), (-4.2, 27.4), (-5, 25.2)), 1.3, .8))
TIE = []
def _hair(h, w):
    from hair import Hair, line, plait, drift
    q = Hair(h, mass=.42, shine=.30); q.scalp(line(.54, .70, back=1.4), k=-.2); part = 0
    for i, (a, t1) in enumerate(((-60, .70), (-46, .63), (-32, .69), (-18, .61), (-4, .68), (10, .60), (24, .69), (38, .63), (52, .70), (64, .72))): q.lock([(a * .6, .10, 1.08), (a * .95, .40, 1.12), (a, t1, 1.05)], [.7, .86, .16], k=.05 + .075 * (-1) ** i, tip=.05)     # the fringe, cut by eye
    for i, az in enumerate(range(-160, 181, 32)):
        s = 1 if az > 0 else -1; q.lock([(s * 6, .06 + .02 * (i % 2), 1.10), (az, .5, 1.13), (az * .55 + s * 50, 1.0, 1.10), (s * 106, 1.12, 1.08)], [.75, .95, .95, .6], k=.045 * (-1) ** i)
    s_ = drift(w, .8); TIE.clear()
    for s in (1, -1):
        r = h.at(s * 104, 1.08, 1.12); p = [r, r + [s * 1.4, -.5, .3], r + [s * 2.2, -3.2, .8] + s_ * .5, r + [s * 1.9, -6.4, 1.5] + s_ * 1.2]; plait(q, p, 1.2, k=.06, tuft=3.4, step=1.9); TIE.append(p[-1])
    return q
def on_head(b, g):
    from strands import lay, YAW, PITCH, HS; from hair import HEADS
    P, f = g.head, g.face; w = (round(g.sway * 2) / 2 * dict(s=1, se=1, e=0, ne=-1, n=-1)[f], round(max(0, g.air - .3) * 2) / 2); pen = dict(s=((-4.4, 17.4), (-8.6, 15.4)), se=((-2.6, 17.4), (-7.6, 15)), e=((.6, 18), (-4.8, 15.8)), ne=((3.2, 17.8), (.2, 16.6)), n=((4.6, 17.2), (8.2, 15.6)))[f]
    make = lambda: _hair(HEADS["f"], w); lay(b, g, make, ("hair", "dot", w), "hair", "over", thr=-2.6); make()
    c, q, cp, sp = cos(np.radians(YAW[f])), sin(np.radians(YAW[f])), cos(PITCH), sin(PITCH)
    for t, s in zip(TIE, (1, -1)):                     # red wool, wound three times and never tied the same way
        x, d = t[0] * c + t[2] * q, t[2] * c - t[0] * q; X, Y = .25 + x * HS + g.head_at[0], 25.05 + (-t[1] * cp + d * sp) * HS + g.head_at[1]
        if f in ("se", "e") and s == 1: continue
        b.lay(Form("red", line=.25, shade=.08).tube([(X - .8, Y), (X + .8, Y)], [.55, .55])); b.lay(Form("red", line=.12, shade=0).tube([(X + s * .5, Y + .1), (X + s * 1.5, Y + .9)], [.26, .26]))
    A, B = P(*pen); b.lay(Form("wood", line=.4, shade=.16, bias=.16).tube([A, B], [.42, .42])); u = (np.array(B) - A) / np.hypot(*(np.array(B) - A)); b.lay(Form("red", line=.1, shade=0).tube([tuple(np.array(B) - u * .6), tuple(np.array(B) + u * .3)], [.52, .5]))
