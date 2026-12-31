"""Outfit 4, the Courier: a short fitted jacket, soft tall boots turned down at the knee, one heavy satchel, and a scarf that never quite catches up."""
from cut import *
GLOVES = "leather"
def leg(b, g, side):
    leg_boot(b, g, side, "trim", .02, .0, 0, 0, .97); l = g.leg[side]; K, A, k, d = l["knee"], l["ankle"], l["r"], l["dim"]
    b.lay(F("boot", d, line=.2, shade=0).tube([K, l["shin"](.34)], [2.3 * k, 2.12 * k]).fold([(K[0] - 2.2, K[1] + 2.6), (K[0] + 2, K[1] + 3.2)], .5, -.5).fold([(K[0] - 2.2, K[1] + 3.8), (K[0] + 2, K[1] + 4.2)], .5, .4)); band(b, K, A, -.10, .16, 2.7 * k, 2.85 * k, "leather", d + .02)
def arm(b, g, side): sleeve_(b, g, side, "main", .95, .84); a = g.limb[side]; r = arm_k(g); band(b, a["elbow"], a["wrist"], .74, 1.06, 2.05 * r, 1.75 * r, "leather", a["dim"] + .02)
def _tail(b, g, x, m):
    """Two ends of one long scarf: at rest they slip off the shoulder and hang, on the move they lift and stream."""
    P, w = g.chest, g.sway; l = min(1., max(0, g.air - .1) * 1.15); D = lambda *r: P(*[(x + m * c, v) for c, v in r]); rest = ((0, 0), (4, -.5), (7.4, 1.3), (9, 5.4), (9.3, 10)); run = ((0, 0), (3.8, -1.1), (7.2, -.4 - w * .4), (10.2, 2.0 - w * .9), (12.6, 5.2 + w * .5))
    for k, br, y in ((.74, -.13, 1.7), (1, 0, 0)):
        q = [((u[0] * (1 - l) + v[0] * l) * k, 25.6 + y * (1 if i else .6) + (u[1] * (1 - l) + v[1] * l) * k) for i, (u, v) in enumerate(zip(rest, run))]
        f = F("trim", br, shade=.15).tube(D(*q), [1.5, 1.7, 1.85, 2.0, 2.15]); d = lambda o: D(*[(c - o * .5 * (1 - l), v + o * (.25 + .7 * l)) for c, v in q]); f.fold(d(.5), .5, -.75, 0).fold(d(-.7), .45, .45, 0); b.lay(f)
        X, Y = P((x + m * q[-1][0], q[-1][1]))[0]; Z = P((x + m * q[-2][0], q[-2][1]))[0]; v = np.array([X - Z[0], Y - Z[1]]); v /= max(np.hypot(*v), .1); n = np.array([-v[1], v[0]])
        for o in (-1.5, -.5, .5, 1.5): c = np.array([X, Y]) + n * o + v * 1.6; b.lay(F("trim", br - .02, line=.2, shade=0).tube([tuple(c), tuple(c + v * 1.5)], [.42, .34]))
def back(b, g):
    if g.face == "se": _tail(b, g, -3, -1)
    if g.face == "e": _tail(b, g, -2.4, -1)
    if g.face == "ne": _tail(b, g, -2, -1)
    if g.face == "n": m = 1 if g.p.sit else -1; _tail(b, g, 2.6 * m, m)   # sitting: over the other shoulder, or it hides the lantern
def torso(b, g):
    P, f = g.chest, g.face; q = trunk(b, g, "main", 5.2, 37.4)
    if f in ("s", "se"):
        c, e = (1.6, -2.4) if f == "s" else (4.0, .8); b.lay(F("main", .07, line=.34).shape(P((e - .6, 25, 1), (c - .2, 25, 1), (c + 1.0, 29), (c + .4, 37.4, 1), (e + .8, 37.4, 1), (e - .6, 30)), 2, .8)); studs(b, P, *[(x, y) for y in (28.8, 31.4, 34) for x in (e + .5, c - .2)])
    elif f == "e": b.lay(F("main", .05, line=.3).shape(P((2.2, 25.4, 1), (3.8, 27), (4.7, 30.2), (4.2, 33.5), (3.8, 37.4, 1), (2, 37.4, 1), (2.6, 31)), 1.6, .8)); studs(b, P, (3, 28.8), (3.2, 31.4), (3, 34))
    else: b.lay(F("main", -.12, line=0, shade=0).tube(P((-7, 28.6), (0, 30), (7, 28.6)), [.28] * 3).inside(q))
    for s in dict(s=(((5, 26.4), (1.4, 31), (-3.4, 36), (-5.4, 38.6)),), se=(((4.6, 26.6), (3.2, 31), (-.6, 36), (-3.2, 39)),), e=(((2.6, 26.4), (2.8, 31), (.6, 38)), ((-3.6, 26.4), (-3.4, 32), (-1.6, 38))), ne=(((-4.4, 26.2), (-1, 31), (3.4, 38.4)),), n=(((-5, 26.2), (-1, 31), (5.2, 38.4)),))[f]: b.lay(F("leather", .02, line=.34, shade=.16).tube(P(*s), [.85] * len(s)))
def belt(b, g):
    P = g.hips; a, e = dict(s=(-5.9, 5.9), se=(-5, 5.4), e=(-3.9, 4.1), ne=(-5.2, 5.6), n=(-5.6, 5.6))[g.face]; m = (a + e) / 2; q = F("leather", -.03, shade=.2).shape(P((a, 36.4, 1), (m, 37), (e, 36.4, 1), (e + .2, 38.4, 1), (m, 39.2), (a - .2, 38.4, 1)), 1.2, .85).slope(-.05, 0); b.lay(q)
def gear(b, g):
    if g.face == "s": _tail(b, g, 2.4, 1)
    x, y, k = dict(s=(-6.2, 38.6, 1), se=(-4.6, 39, 1), e=(-.8, 39, 1.04), ne=(4.6, 38.8, .92), n=(5.8, 38.6, .96))[g.face]; m = 1 if g.face in ("s", "se", "e") else -1; q = lambda *r: g.hips(*[(x + u * k * m - g.ph * .7 * m, y + v, *t) for u, v, *t in r])
    b.lay(F("leather", -.1).shape(q((-3.6, 0, 1), (3.4, 0, 1), (3.9, 5), (3, 8), (-3.2, 8), (-4.1, 5)), 2.2, .95)); b.lay(F("leather", .03, line=.36).shape(q((-3.9, -.6, 1), (3.7, -.6, 1), (4, 2.6), (3, 5.4), (0, 6), (-3.2, 5.4), (-4.2, 2.6)), 2, .9))
    for u in (-1.8, 1.8): b.lay(F("leather", -.12, line=.16, shade=0).tube(q((u, -.4), (u, 6.4)), [.42, .42])); X, Y = q((u, 5.2))[0]; b.dab(X, Y, "ab\nab\nbc", dict(a=("metal", 8), b=("metal", 5), c=("metal", 3)))
def collar(b, g):
    P, f = g.chest, g.face; k = dict(s=0, se=.8, e=1).get(f, 0); o = dict(s=((-4.2, 22.2), (-2, 24), (0, 24.8), (2, 24), (4.2, 22.2), (5.9, 24.2), (5.5, 26.8), (2.6, 28.8), (-1.6, 29), (-5.2, 27.2), (-5.9, 24.2)), se=((-4.4, 21.6), (-1, 23.6), (2, 24.8), (4.4, 23.8), (5.5, 25.4), (5, 27.6), (2, 29), (-2.6, 28.4), (-6, 26.2), (-6, 23)), e=((-4.2, 21.6), (-1, 23.4), (2.4, 24.8), (4, 25.2), (4, 27.4), (1.4, 28.8), (-2.6, 28), (-5.6, 26.4), (-5.6, 23.2))).get(f, ((-4.2, 22.4), (0, 23.4), (4.2, 22.4), (5.8, 24.4), (5.2, 27), (0, 28.4), (-5.2, 27), (-5.8, 24.4)))
    b.lay(F("trim", .03).shape(P(*o), 2.4, 1).fold(P((-5.4, 24.4), (-1.6 + k, 26.6), (2 + k, 26.2), (5, 24.4)), .5, -.8, 0).fold(P((-5, 26), (-1 + k, 28), (3 + k, 27.4)), .42, -.6).fold(P((-4.6, 23.2), (-1 + k, 25.2), (2.4 + k, 25)), .4, .4))
