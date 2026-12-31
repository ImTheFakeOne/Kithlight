"""Outfit 5, the Quarryman: a wide leather apron that flares to the knee, cloth wound round the waist, sleeves rolled over bare forearms, short thick gloves,
and a great stone hammer slung across the back, its head over the right shoulder, away from the lantern."""
from cut import *
GLOVES = "leather"
def leg(b, g, side):
    leg_boot(b, g, side, "trim", .56, .05, .2, 0, 1.08); l = g.leg[side]; A, d, k = l["ankle"], l["dim"], l["r"]
    if g.face == "s": x = A[0] + side * .5; b.lay(F("metal", d - .06, line=.25, shade=0).shape([(x - 1.7 * k, A[1] + 2.0), (x, A[1] + 1.4), (x + 1.7 * k, A[1] + 2.0), (x + 1.8 * k, A[1] + 3.6), (x - 1.8 * k, A[1] + 3.6)], 1.4))
def arm(b, g, side):
    a = g.limb[side]; S0, E, Q, d, m = a["shoulder"], a["elbow"], a["wrist"], a["dim"], a["mid"]; r = arm_k(g); e = np.array(Q) + np.array(a["dir"]) * 1.6
    b.lay(F("skin", d).tube([mix(S0, E, .62), E, m(.4), Q], [2.15 * r, 2.15 * r, 2.15 * r, 1.45 * r]).fold([m(.05), m(.75)], .6, .4)); b.lay(F("main", d).tube([S0, mix(S0, E, .45), mix(S0, E, .74)], [2.75 * r, 2.75 * r, 2.65 * r]).fold([(S0[0] - 1, S0[1] + 1), mix(S0, E, .7)], .7, .4)); band(b, S0, E, .56, .84, 2.95 * r, 2.85 * r, "main", d + .06)
    b.lay(F("leather", d + .02).tube([Q, tuple(e), tuple(e + (0, .9))], [1.7 * r, 1.9 * r, 1.55 * r])); band(b, E, Q, .82, 1.06, 2.15 * r, 1.85 * r, "leather", d + .04)
def torso(b, g): trunk(b, g, "main", 6, 37)
def _hammer(b, g):
    """Handle from the left hip to past the right shoulder, clear of the raised lantern; a block of dressed iron on the end, banded, one face chipped."""
    P, w = g.chest, g.sway * .35; lo, hi, k = dict(s=((4.6, 37.5), (-10.8, 19.8), 1), se=((4.0, 37.5), (-9.4, 19.8), .94), e=((-4.4, 39), (-6.6, 20.2), .82), ne=((-4.4, 37.4), (8.8, 20.0), .94), n=((-5.2, 37.4), (10.6, 19.8), 1))[g.face]
    lo, hi = P((lo[0] + w, lo[1]))[0], P((hi[0] + w, hi[1]))[0]; v = np.array(hi) - lo; v = v / np.hypot(*v); n = np.array([-v[1], v[0]]); c = np.array(hi); at = lambda *q: [(*(c + v * a * k + n * s * k), *r) for a, s, *r in q]
    b.lay(F("leather", .08).tube([lo, mix(lo, hi, .5), tuple(c + v * 2.6 * k)], [.8, .8, .75])); b.lay(F("metal", .0, line=.42, shade=.2).shape(at((-2.2, -4.2, 1), (2.0, -4.4, 1), (2.6, -3.4), (2.5, 3.2), (2.0, 4.0, 1), (-2.2, 4.2, 1), (-2.5, 0)), 2.0, .9)); b.lay(F("metal", -.14, line=.2, shade=0).tube(at((-2.4, -1.1), (2.5, -1.1)), [.34, .34])); b.lay(F("metal", -.14, line=.2, shade=0).tube(at((-2.4, 1.2), (2.5, 1.2)), [.34, .34]))
def _harness(b, g, back_):
    P, k = g.chest, 1 if g.face == "n" else .9
    if back_:
        for s in (-1, 1): b.lay(F("leather", .03 if s < 0 else 0, line=.36, shade=.18).tube(P((-s * 4.4 * k, 25), (0, 30.4), (s * 4.4 * k, 35.4)), [1.1] * 3))
def back(b, g):
    _hammer(b, g)
    if g.face in ("ne", "n"): X, Y = g.chest((.4 if g.face == "n" else .2, 29.4))[0]; b.lay(F("leather", .04, line=.36, shade=.16).tube([(X + 2.4, Y - .9), (X - 2.6, Y + 1.7)], [1.0, 1.0])); b.dab(X, Y - .6, "cddb\nd==b\nd==a\nbbba", BK)
def _wrap(b, g):
    """Cloth wound twice round the waist, a narrow belt and a ring over it."""
    f, P = g.face, g.hips; a, e = dict(s=(-6, 6), se=(-5, 5.4), e=(-3.9, 4.1), ne=(-5.1, 5.6), n=(-5.6, 5.6))[f]; sag = .6 if f in ("s", "se") else 0; m = (a + e) / 2
    b.lay(F("trim", .03, shade=.2).shape(P((a, 33.8, 1), (m, 33.8 + sag), (e, 33.8, 1), (e + .3, 35.8), (e, 38.2, 1), (m, 38.4 + sag), (a, 38.2, 1), (a - .3, 35.8)), 1.8, .9).slope(-.05, 0).fold(P((a, 35.6), (m, 34.9 + sag), (e, 35.0)), .42, -.65, 0).fold(P((a, 37.2), (m, 37.0 + sag), (e, 36.4)), .42, -.6, 0).fold(P((a, 34.7), (m, 34.2 + sag), (e, 34.3)), .4, .35, 0))
    b.lay(F("leather", -.02, line=.3, shade=.12).tube(P((a, 36.4), (m, 36.3 + sag), (e, 36.2)), [.72] * 3))
    if f in ("s", "se"): X, Y = P((dict(s=0, se=2.6)[f], 35.2))[0]; b.dab(X, Y, ".cddc.\ncd==db\nd=..=b\nd=..=b\nbd==ba\n.bbba.", BK)
    if f in ("e", "ne", "n"):                          # the knot and its ends, at the back
        x = dict(e=-3.8, ne=.8, n=1.2)[f]; w = g.sway
        for u, v, z in ((-.9, 43.6, -.04), (1.1, 44.8, .02)): b.lay(F("trim", z).tube(P((x, 37), (x + u * .8, 40.4), (x + u * 1.3 + w * .4 - (g.air * 1.2 if f == "e" else 0), v)), [1.1, 1.15, 1.35]))
        b.lay(F("trim", .06).shape(P((x - 1.6, 35.4), (x + 1.6, 35.4), (x + 1.9, 37), (x, 38.2), (x - 1.9, 37)), 1.5, .95))
def belt(b, g):
    P, H_, f, w, ph = g.chest, g.hips, g.face, g.sway, g.ph; z = abs(ph); hem = 48.4; kx = knee(g); J = lambda *q: [(P if a[1] < 34 else H_)(a)[0] for a in q]
    if f in ("s", "se", "e"):
        c = dict(s=0, se=2.0, e=3.2)[f]; o = dict(s=((-3.3, 27, 1), (3.3, 27, 1), (4.0, 31), (5.9, 35), (7.4, 41), (9.0 + w * .4, hem - 1.6, 1), (4.6 + w * .4, hem + .5), (0, hem + .7), (-4.6 + w * .4, hem + .5), (-9.0 + w * .4, hem - 1.6, 1), (-7.4, 41), (-5.9, 35), (-4.0, 31)), se=((-.2, 27, 1), (4.8, 27.2, 1), (5.4, 31), (5.6, 35), (max(7 + z * .4, 5.6 + (kx - 5.6) * .52), 41), (max(8.2 + z, kx + .5), hem - 2.2, 1), (3.6, hem + .5), (-3.6 - z * .5, hem - .2, 1), (-2.9, 41), (-1.9, 35), (-.6, 31)), e=((2, 26.8, 1), (3.9, 27.2), (5, 30.4), (4.6, 35), (max(6 + z * .4, 4.6 + (kx - 4.6) * .52), 41), (max(7.2 + z * 1.4, kx + .5), hem - 1.4, 1), (3, hem + .2), (-.4 + z * .4, hem - .4, 1), (.2, 41), (.4, 35), (1.8, 31)))[f]
        q = F("leather", 0, line=.4, shade=.2).shape(J(*o), 4.6 if f != "e" else 2.8, .95).slope(-.04, -.035, (0, 38))
        for x, d in ((-4, -.6), (4, -.6), (-1.7, .45), (2.1, .4)) if f != "e" else ((-.6, -.5), (1.4, .4)): q.fold(H_((c + x * .6, 39), (c + x * .95, 43), (c + x * 1.3 + w * .4 - ph * .5, hem + .6)), .75, d, 0)
        b.lay(q); m = dict(s=((-8.6 + w * .4, hem - 2.8), (-4.4, hem - .9), (0, hem - .7), (4.4, hem - .9), (8.6 + w * .4, hem - 2.8)), se=((-3.6 - z * .5, hem - 1.6), (3.4, hem - .9), (max(7.8 + z, kx + .1), hem - 3.4)), e=((-.4, hem - 1.7), (3, hem - 1.1), (max(7 + z * 1.4, kx + .3), hem - 2.6)))[f]; b.lay(F("leather", -.17, line=0, shade=0).tube(H_(*m), [.26] * len(m)).inside(q))
        if f != "e": b.lay(F("leather", .07, line=.3).tube(P((-3.4, 27.4), (0, 27.9), (3.4, 27.4)) if f == "s" else P((-.2, 27.3), (2.4, 27.9), (4.8, 27.6)), [.7] * 3)); X, Y = H_((3.4 if f == "s" else c + 1.6, 42.4))[0]; b.lay(F("metal", .02).tube([(X - .8, Y - 2.6), (X - .8, Y + 1)], [.5, .5])); b.lay(F("metal", -.06).tube([(X + .8, Y - 2), (X + .8, Y + 1)], [.45, .45])); b.lay(F("leather", -.06, line=.34).shape([(X - 1.9, Y - .4, 1), (X + 1.9, Y - .4, 1), (X + 1.8, Y + 3.2), (X - 1.8, Y + 3.2)], 1.4, .8))
        for q in dict(s=(((-4.3, 25), (-3.0, 28)), ((4.3, 25), (3.0, 28))), se=(((-2.4, 25), (.4, 28.2)), ((4.4, 25.8), (4.3, 28))), e=(((-.6, 24.8), (1.8, 26), (3, 28.2)),))[f]: b.lay(F("leather", .03, line=.36).tube(P(*q), [1.05] * len(q))); X, Y = P(q[-1])[0]; b.dab(X, Y - .3, "ab\nab\nbc", ST)
        if f == "e": b.lay(F("leather", .0, line=.36).tube(P((-1, 25), (-3.4, 29), (-3.2, 34)), [1.05] * 3))
    else:
        k = 1 if f == "n" else .9
        for s in (-1, 1): b.lay(F("leather", -.06).shape(H_((s * 5.2 * k, 36, 1), (s * 3.8 * k, 36, 1), (s * 5.2 * k, 41), (s * (6.6 * k + z * .5), hem - 1.0, 1), (s * (9 * k + z * .5), hem - 1.8, 1), (s * 7.2 * k, 41)), 1.6, .9))
        _harness(b, g, True)
    _wrap(b, g)
def collar(b, g):
    P, f, a = g.chest, g.face, g.air; o = dict(s=((-4, 22.6), (0, 25), (4, 22.6), (5.6, 24.8), (3.8, 27.2), (.4, 29.6), (-3.4, 27.4), (-5.6, 25)), se=((-4.4, 21.8), (0, 24.2), (3.9, 23.8), (5.1, 25.4), (3.8, 28.4), (1.6, 29.6), (-2, 27.6), (-5.8, 25.2)), e=((-4, 21.8), (-.6, 23.8), (3.1, 25), (4.1, 26.4), (2.8, 28.8), (-1, 27.8), (-5.2, 26))).get(f, ((-4, 22.6), (0, 23.5), (4, 22.6), (5.2, 25), (0, 27.4), (-5.2, 25)))
    b.lay(F("trim", .06).shape(P(*o), 2.2, 1).fold(P((-4.8, 24.2), (0, 26.6 if f in ("s", "se", "e") else 25.4), (4.6, 24.4)), .5, -.75).fold(P((-4.2, 25.6), (0, 28.2 if f in ("s", "se", "e") else 26.4), (3.8, 26)), .42, .4))
    if f in ("s", "se"):                               # knotted in front, two short ends
        x = 0 if f == "s" else 2.6
        for u, v, z in ((-1.7, 32.6, -.05), (1.3, 33.6, .03)): b.lay(F("trim", z).tube(P((x, 29), (x + u * .7, 31), (x + u, v)), [.9, 1.15, 1.35]))
        b.lay(F("trim", .1).shape(P((x - 1.3, 28.2), (x + 1.3, 28.2), (x + 1.5, 29.6), (x, 30.6), (x - 1.5, 29.6)), 1.4, .95))
