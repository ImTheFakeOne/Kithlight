"""Shared cuts for outfits 2 to 5: things hero's tool leaves to the tailor. Everything is drawn for m2; g.chest and g.hips fit it to the other bodies."""
from keeper import *
F = lambda stuff, bias=0., **k: Form(stuff, bias=bias, **k)
mix = lambda a, b, t: (a[0] + (b[0] - a[0]) * t, a[1] + (b[1] - a[1]) * t)
def across(a, b, t, w): d = np.array(b, float) - a; n = np.array([-d[1], d[0]]) / max(np.hypot(*d), .1); c = np.array(a) + d * t; return [tuple(c - n * w), tuple(c + n * w)]
def band(b, a, z, t0, t1, w0, w1, stuff="leather", bias=0., **k):
    """A flat cuff round a limb from a to z, between t0 and t1 of its length; its lower edge bows a little."""
    (p, q), (r, s) = across(a, z, t0, w0), across(a, z, t1, w1); d = np.array(z, float) - a; d = d / max(np.hypot(*d), .1) * .45; m, n = mix(p, q, .5), mix(r, s, .5); f = F(stuff, bias, **{"shade": .14, "line": .32, **k}).shape([(*p, 1), (m[0] + d[0], m[1] + d[1]), (*q, 1), (*s, 1), (n[0] + d[0], n[1] + d[1]), (*r, 1)], 1.6, .85); b.lay(f); return f
def leg_boot(b, g, side, cloth="trim", top=.16, dim=-.08, cuff=.16, thigh=0., wide=1.):
    """Trousers and a leather boot. top: where the boot begins (0 the knee, 1 the ankle); thigh > 0 carries it that far above the knee."""
    l = g.leg[side]; H0, K, A, d, k = l["hip"], l["knee"], l["ankle"], l["dim"], l["r"] * wide
    b.lay(F(cloth, d + dim).tube([H0, K, l["shin"](.45)], [3.0 * k, 2.25 * k, 1.9 * k]).fold([(K[0] - 2, K[1] - 1.6), (K[0] + 1.6, K[1] - .8)], .5, -.35).fold([(H0[0] - 1, H0[1] + 2), (K[0] - .4, K[1] - 2)], .7, .35))
    boot(b, g, side, "boot", max(.02, top), None)
    if thigh: b.lay(F("boot", d, line=.2, shade=0).tube([mix(K, H0, thigh), K, mix(K, A, .34)], [2.55 * k, 2.3 * k, 2.12 * k]).fold([(K[0] - 2.4, K[1] - .6), (K[0] + 2, K[1] + .3)], .5, -.55).fold([(K[0] - 2.2, K[1] + 1.3), (K[0] + 2, K[1] + 1.8)], .5, .45)); band(b, H0, K, 1 - thigh - .03, 1 - thigh + .13, 2.9 * k, 2.75 * k, "leather", d)
    elif cuff: band(b, K, A, top - .03, top + cuff, 2.65 * k, 2.5 * k, "leather", d)
def sleeve_(b, g, side, stuff="trim", full=1., to=.28):
    a = g.limb[side]; S0, E, r, d = a["shoulder"], a["elbow"], (.35 + .65 * a["r"]) * full, a["dim"]
    b.lay(F(stuff, d).tube([S0, mix(S0, E, .5), E, a["mid"](to)], [2.6 * r, 2.5 * r, 2.2 * r, 2.05 * r]).fold([(E[0] - 2.4, E[1] - 1.6), (E[0] + .5, E[1] - 1)], .5, -.5).fold([(E[0] - 2, E[1] + .2), (E[0] + 1.6, E[1] - .3)], .45, -.45).fold([(S0[0] - 1, S0[1] + 1), (E[0] - .6, E[1] - 2.4)], .7, .35))
arm_k = lambda g: .35 + .65 * g.m["arm"]
_T = dict(s=((-2.8, 24.6), (2.8, 24.6), (5.6, 25.8), (7.3, 28), (6.8, 31.5), (5.5, 36.8, 1), (-5.5, 36.8, 1), (-6.8, 31.5), (-7.3, 28), (-5.6, 25.8)), se=((-3.4, 24.6), (3, 24.8), (5.4, 26.6), (6.4, 29), (6, 32), (5, 36.8, 1), (-4.7, 36.8, 1), (-5.8, 32), (-6.6, 28.4), (-5.4, 25.8)), e=((-2.4, 24.6), (1.8, 24.8), (3.8, 27), (4.7, 30.2), (4.2, 33.5), (3.8, 36.8, 1), (-3.6, 36.8, 1), (-4.6, 33), (-5, 28.6), (-4, 25.8)), ne=((-3, 24.6), (3, 24.6), (4.4, 25.8), (6.4, 28.2), (5.7, 32), (5.2, 36.8, 1), (-5.1, 36.8, 1), (-5.7, 32), (-6.4, 28.2), (-4.4, 25.8)), n=((-3, 24.6), (3, 24.6), (5.3, 25.8), (7.3, 28.2), (6.6, 32), (5.2, 36.8, 1), (-5.1, 36.8, 1), (-6.6, 32), (-7.3, 28.2), (-5.3, 25.8)))
def trunk(b, g, stuff, full=6, low=None, wide=1., folds=True, bias=0.):
    q = F(stuff, bias).shape(g.chest(*[(x * wide, low if low and y > 36 else y, *r) for x, y, *r in _T[g.face]]), full, .82).slope(-.05, -.035, (0, 30)); u = g.m["bust"]
    if folds and g.face in ("s", "se"): q.fold(g.chest((-6.2, 29), (-4.4, 32.4), (-4.2, 36.6)), .7, .45).fold(g.chest((6.2, 30), (4.6, 33), (4.2, 36.6)), .6, -.55)
    if folds and g.face in ("n", "ne"): q.fold(g.chest((-4.4, 28), (-3.4, 32), (-3, 36.5)), .7, .4).fold(g.chest((0, 27), (0, 36.6)), .35, -.5, 0)
    if u and g.face in ("s", "se", "e"):
        for c in dict(s=(-3, 3), se=(-1.6, 3.8), e=(2.8,))[g.face]: q.fold(g.chest((c - 1.9, 31.0), (c, 31.8), (c + 1.7, 31.0)), .55, -.42 * u).fold(g.chest((c - 1.4, 28.8), (c + .8, 28.6)), .9, .32 * u)
    b.lay(q); return q
BK = dict(a=("metal", 2), b=("metal", 4), c=("metal", 6), d=("metal", 8)); ST = dict(a=("metal", 8), b=("metal", 5), c=("metal", 2))
def studs(b, P, *at, rows="ab\nbc", low=1.):
    for x, y in at: X, Y = P((x, y))[0]; b.dab(X, Y, rows, ST if low == 1 else dict(a=("metal", 6), b=("metal", 4), c=("metal", 2)))
def strap_belt(b, g, y=36.2, h=1.2, bias=-.06, buckle=True):
    a, e = dict(s=(-5.8, 5.8), se=(-4.9, 5.2), e=(-3.8, 4), ne=(-5, 5.5), n=(-5.5, 5.5))[g.face]; sag = .5 if g.face in ("s", "se") else -.1; m = (a + e) / 2; b.lay(F("leather", bias, shade=.2).shape(g.hips((a, y - h, 1), (m, y - h + sag), (e, y - h, 1), (e, y + h, 1), (m, y + h + sag), (a, y + h, 1)), 1, .8).slope(-.06, 0))
    if buckle and g.face in ("s", "se", "e"): X, Y = g.hips((dict(s=-.2, se=2.7, e=3.4)[g.face], y - 1.35 + sag))[0]; b.dab(X, Y, "cddddcb\nd=====b\nd=.dd.b\nc=-..-b\nc.....a\nbcbbbba" if g.face != "e" else ".bdc\nbdcb\nda.b\ncd.b\nca.b\nbcba", BK)
def pocket(b, P, x, y, w=2.0, h=4.4, bias=0.):
    X, Y = P((x, y))[0]; b.lay(F("leather", bias - .06).shape([(X - w, Y, 1), (X + w, Y, 1), (X + w + .2, Y + h * .7), (X + w * .7, Y + h), (X - w * .7, Y + h), (X - w - .2, Y + h * .7)], 1.8, .9)); b.lay(F("leather", bias + .02, line=.3).shape([(X - w - .2, Y - .3, 1), (X + w + .2, Y - .3, 1), (X + w + .2, Y + h * .32), (X, Y + h * .58), (X - w - .2, Y + h * .32)], 1.2)); b.dab(X, Y + h * .38, "ab\nbc", ST)
def knee(g):
    """How far forward the front knee reaches, in g.hips units: cloth that hangs in front (skirt, apron) must go at least this far."""
    return max((l["knee"][0] + 2.7 * l["r"] - g.p.lean * g.turn) / g.wide(l["knee"][1]) for l in g.leg.values()) if g.face in ("se", "e") else -99
