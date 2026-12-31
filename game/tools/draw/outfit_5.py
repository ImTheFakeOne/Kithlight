"""Outfit 5, the Quarryman: a stiff leather apron on a wide harness, sleeves rolled over bare arms, gloves like shovels, a pad on the carrying shoulder, a stone hammer."""
from cut import *
GLOVES = "leather"
def leg(b, g, side):
    leg_boot(b, g, side, "trim", .46, .03, .2, 0, 1.06); l = g.leg[side]; A, d, k = l["ankle"], l["dim"], l["r"]
    if g.face == "s": x = A[0] + side * .5; b.lay(F("metal", d - .06, line=.25, shade=0).shape([(x - 1.7 * k, A[1] + 2.0), (x, A[1] + 1.4), (x + 1.7 * k, A[1] + 2.0), (x + 1.8 * k, A[1] + 3.6), (x - 1.8 * k, A[1] + 3.6)], 1.4))
def arm(b, g, side):
    a = g.limb[side]; S0, E, Q, d, m = a["shoulder"], a["elbow"], a["wrist"], a["dim"], a["mid"]; r = arm_k(g); v = np.array(a["dir"]); e = np.array(Q) + v * 1.6
    b.lay(F("skin", d).tube([mix(S0, E, .7), E, m(.4), Q], [2.1 * r, 2.05 * r, 2.0 * r, 1.5 * r]).fold([m(.1), m(.8)], .6, .4)); b.lay(F("main", d).tube([S0, mix(S0, E, .5), mix(S0, E, .88)], [2.75 * r, 2.75 * r, 2.6 * r]).fold([(S0[0] - 1, S0[1] + 1), mix(S0, E, .8)], .7, .4)); band(b, S0, E, .72, .98, 2.95 * r, 2.8 * r, "main", d + .06)
    b.lay(F("leather", d + .02).tube([Q, tuple(e), tuple(e + (0, .9))], [1.75 * r, 1.95 * r, 1.6 * r])); band(b, E, Q, .60, 1.02, 2.6 * r, 1.95 * r, "leather", d + .03)
def torso(b, g): trunk(b, g, "main", 6, 37)
def _hammer(b, g, x, s=1):
    P, ph = g.hips, g.ph; b.lay(F("leather", .10).tube(P((x + 1.6 * s, 35.6), (x - .4 * s - ph * .4, 41), (x - 2.0 * s - ph, 47)), [.75, .72, .7])); b.lay(F("metal", .02).shape(P((x - 5.0 * s - ph, 45.4, 1), (x + .8 * s - ph, 46.8, 1), (x + .2 * s - ph, 50, 1), (x - 5.6 * s - ph, 48.6, 1)), 1.8, .95))
def back(b, g):
    if g.face in ("s", "se"): _hammer(b, g, -7.2 if g.face == "s" else -5.2)
def belt(b, g):
    P, H_, f, w, ph = g.chest, g.hips, g.face, g.sway, g.ph; z = abs(ph); hem = 47.2; J = lambda *q: [(P if a[1] < 34 else H_)(a)[0] for a in q]
    if f in ("s", "se", "e"):
        c = dict(s=0, se=2.2, e=3.2)[f]; o = dict(s=((-3.8, 26.6, 1), (3.8, 26.6, 1), (4.5, 31), (6.0, 36), (6.7, 42), (7.1 + w * .4, hem - 1, 1), (3.6 + w * .4, hem + .6), (0, hem + .4), (-3.6 + w * .4, hem + .6), (-7.1 + w * .4, hem - 1, 1), (-6.7, 42), (-6.0, 36), (-4.5, 31)), se=((-.4, 26.8, 1), (4.9, 27, 1), (5.6, 31), (5.6, 36), (6.2 + z * .4, 42), (6.6 + z, hem - 1.4, 1), (3, hem + .4), (-1.4 - z * .5, hem, 1), (-1.6, 42), (-1.6, 36), (-.8, 31)), e=((2, 26.6, 1), (3.9, 27), (5, 30.4), (4.5, 36), (5 + z * .6, 42), (5.4 + z * 1.4, hem - .8, 1), (2.4 + z * .4, hem, 1), (1, 42), (.6, 36), (1.8, 31)))[f]
        q = F("leather", 0, line=.4, shade=.2).shape(J(*o), 4.6 if f != "e" else 2.6, .95).slope(-.04, -.035, (0, 38))
        if f != "e":
            for x, d in ((-3.2, -.55), (3.2, -.55), (-1.5, .4), (1.9, .35)): q.fold(H_((c + x * .7, 39), (c + x, 43), (c + x * 1.15 + w * .4 - ph * .5, hem + .6)), .7, d, 0)
        b.lay(q); m = dict(s=((-6.8 + w * .4, hem - 2.2), (-3.4, hem - .8), (0, hem - .9), (3.4, hem - .8), (6.8 + w * .4, hem - 2.2)), se=((-1.3 - z * .5, hem - 1.3), (3, hem - .9), (6.2 + z, hem - 2.6))).get(f)
        if m: b.lay(F("leather", -.17, line=0, shade=0).tube(H_(*m), [.26] * len(m)).inside(q)); b.lay(F("leather", .07, line=.3).tube(P((-3.9, 27), (0, 27.5), (3.9, 27)) if f == "s" else P((-.4, 27.1), (2.4, 27.6), (4.9, 27.4)), [.75] * 3)); X, Y = H_((-2.8 if f == "s" else c + .2, 41.4))[0]; b.lay(F("metal", .02).tube([(X - .8, Y - 3), (X - .8, Y + 1)], [.5, .5])); b.lay(F("leather", .1).tube([(X + .9, Y - 3.4), (X + .9, Y + 1)], [.55, .5])); b.lay(F("leather", -.06, line=.34).shape([(X - 2.2, Y - .4, 1), (X + 2.2, Y - .4, 1), (X + 2.1, Y + 3.4), (X - 2.1, Y + 3.4)], 1.4, .8))
        for q in dict(s=(((-4.1, 25), (-3.5, 27.6)), ((4.1, 25), (3.5, 27.6))), se=(((-2.2, 25), (.2, 27.8)), ((4.4, 25.8), (4.4, 27.8))), e=(((-.6, 24.8), (1.8, 26), (3, 28)),))[f]: b.lay(F("leather", .03, line=.36).tube(P(*q), [1.3] * len(q))); X, Y = P(q[-1])[0]; b.dab(X, Y - .3, "cddb\nd==b\nd==a\nbbba", BK)
        if f == "e": b.lay(F("leather", .0, line=.36).tube(P((-1, 25), (-3.6, 29), (-3.4, 35)), [1.3] * 3))
    else:                                              # the harness crosses between the shoulders; the apron's edges show at the hips
        k = 1 if f == "n" else .9
        for s in (-1, 1): b.lay(F("leather", -.06).shape(H_((s * 5.4 * k, 36, 1), (s * 3.6 * k, 36, 1), (s * 4.6 * k, 42), (s * (5.2 * k + z * .5), hem - .6, 1), (s * (7.2 * k + z * .6), hem - 1.4, 1), (s * 6.5 * k, 41)), 1.6, .9))
        for s in (-1, 1): b.lay(F("leather", .03 if s < 0 else 0, line=.36, shade=.18).tube(P((-s * 4.4 * k, 25), (0, 30.4), (s * 4.4 * k, 35.6)), [1.25] * 3))
        X, Y = P((0, 29))[0]; b.dab(X, Y, ".cddc.\ncd==db\nd=..=b\nd=..=b\nbd==ba\n.bbba.", BK)
    strap_belt(b, g, 36.4, 1.8, -.03, False)
    if f in ("s", "se"): X, Y = H_((dict(s=0, se=2.6)[f], 35))[0]; b.dab(X, Y, "..cddc..\n.d====b.\nd==..==b\nd=....=a\nc=....=a\nc==..==a\n.b====a.\n..baaa..", dict(a=("metal", 3), b=("metal", 5), c=("metal", 7), d=("metal", 8)))
def gear(b, g):
    if g.face == "e": _hammer(b, g, -1)
    if g.face in ("ne", "n"): _hammer(b, g, 5.6 if g.face == "n" else 4.6, -1)
def shoulder(b, g):
    P = g.chest; x, y, m = dict(s=(-6.7, 27.2, 1), se=(-5.2, 27, 1), e=(-.4, 27, 1), ne=(5.2, 27.1, -1), n=(6.7, 27.2, -1))[g.face]; c = P((x, y))[0]; r = .3 + .7 * arm_k(g); q = lambda *t: [(c[0] + u * m * r, c[1] + v * r, *k) for u, v, *k in t]
    b.lay(F("leather", .02, line=.42, shade=.22).shape(q((4.2, -2.6), (.6, -3.7), (-2.6, -2.3), (-3.9, .8), (-3.5, 3.8, 1), (-.4, 4.8), (2.4, 3.4, 1), (3.8, .3)), 3.4, 1).fold(q((2.8, -1.9), (.8, .7), (1, 4.2)), .5, -.6).fold(q((-.4, -2.9), (-1.9, .7), (-1.7, 4.2)), .5, -.6))
    for u, v in ((2.6, 2.3), (-2.9, 2.5)): X, Y = q((u, v))[0]; b.dab(X, Y, "ab\nbc", ST)
def collar(b, g):
    P, f = g.chest, g.face; o = dict(s=((-3.8, 22.8), (0, 25), (3.8, 22.8), (5, 25), (2.6, 27.2), (0, 28.8, 1), (-2.6, 27.2), (-5, 25)), se=((-4.2, 22), (0, 24.2), (3.8, 23.8), (4.7, 25.4), (3.2, 28.4, 1), (-1.6, 27), (-5.3, 25.2)), e=((-3.8, 22), (-.6, 23.8), (3, 25), (3.8, 26.4), (2.4, 28.4, 1), (-1, 27), (-4.8, 25.6))).get(f, ((-3.8, 22.8), (0, 23.6), (3.8, 22.8), (4.6, 25), (0, 26.8), (-4.6, 25)))
    b.lay(F("trim", .06).shape(P(*o), 2, 1).fold(P((-4.4, 24.4), (0, 26.2 if f in ("s", "se", "e") else 25.2), (4.2, 24.8)), .45, -.6))
