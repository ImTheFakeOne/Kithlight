"""Outfit 3, the Border Guard: studded brigandine buckled down the front, gorget, round shoulder cops, a quilted skirt, steel on shins and forearms, a short sword."""
from cut import *
GLOVES = "leather"
def _dome(b, x, y, tilt=0., flip=1, k=1., bias=0.):
    R = lambda *q: [(x + flip * (u * cos(tilt) - v * sin(tilt)) * k, y + (u * sin(tilt) + v * cos(tilt)) * k, *r) for u, v, *r in q]
    for v in (3.0, 1.4): q = F("metal", bias - .05, line=.42, shade=.2).shape(R((-3.9, v - 1.6, 1), (3.3, v - 1.8, 1), (3.4, v + .9, 1), (-.2, v + 1.9), (-4, v + 1.1, 1)), 2, .75); b.lay(q); b.lay(F("metal", bias + .16, line=0, shade=0).tube(R((-3.8, v + .85), (-.2, v + 1.6), (3.2, v + .7)), [.3, .34, .25]).inside(q))
    b.lay(F("metal", bias, line=.42, shade=.2).shape(R((-3.8, .6, 1), (-3.6, -1.4), (-1.6, -3.2), (1, -3.5), (3, -2.2), (3.4, .1, 1), (-.2, 1.5)), 3.4, .9))
def leg(b, g, side):
    leg_boot(b, g, side, "trim", .3, -.12, 0); l = g.leg[side]; K, A, d, k = l["knee"], l["ankle"], l["dim"], l["r"]; m = l["shin"]; back_ = g.face in ("n", "ne")
    q = F("metal", d - .04).tube([m(.10), m(.45), m(.80)], [2.2 * k, 2.25 * k, 1.75 * k]); b.lay(q)
    if not back_: u, v = m(.14), m(.76); b.lay(F("metal", d + .16, line=0, shade=0).tube([(u[0] - .4, u[1]), (v[0] - .3, v[1])], [.34, .3]).inside(q))
    for t in ((.36, .64) if not back_ else (.24, .44, .64)): b.lay(F("leather", d - .04, line=.15, shade=0).tube(across(K, A, t, 2.6), [.34, .34]).inside(q))
    if not back_: b.lay(F("metal", d + .02).shape([(K[0] + x * k, K[1] + y) for x, y in ((-2.3, -.4), (-1.4, -2.2), (1.4, -2.2), (2.3, -.4), (1.5, 1.5), (0, 2.2), (-1.5, 1.5))], 2.2, .95))
def arm(b, g, side):
    sleeve_(b, g, side, "trim", 1.06, .45); a = g.limb[side]; r = arm_k(g); m = a["mid"]; q = F("metal", a["dim"] - .02).tube([m(.40), m(.6), m(1.02)], [2.45 * r, 2.0 * r, 1.65 * r]); b.lay(q)
    b.lay(F("metal", a["dim"] + .16, line=.1, shade=0).tube(across(a["elbow"], a["wrist"], .45, 2.7), [.32, .32]).inside(q)); b.lay(F("leather", a["dim"] - .08, line=.18, shade=0).tube(across(a["elbow"], a["wrist"], .76, 2.3), [.4, .4]).inside(q))
def _sword(b, g, x, s=1):
    P, ph = g.hips, g.ph; b.lay(F("leather", -.1).tube(P((x + .4 * s, 35), (x - 2.4 * s - ph * .6, 43), (x - 4.6 * s - ph * 1.4, 50.2)), [1.05, 1.0, .75])); b.lay(F("metal", -.05).tube(P((x - 4.2 * s - ph * 1.2, 48.8), (x - 4.9 * s - ph * 1.5, 51.2)), [.95, .5]))
def _hilt(b, g, x, s=1):
    P = g.hips; b.lay(F("metal").tube(P((x - 1.4 * s, 35.2), (x + 2.2 * s, 34.2)), [.55, .55])); b.lay(F("leather", .02).tube(P((x + .4 * s, 34.4), (x + 1.4 * s, 31.6)), [.62, .6])); b.lay(F("metal", .05).tube(P((x + 1.5 * s, 31.4), (x + 1.7 * s, 30.9)), [.95, .8]))
def back(b, g):
    if g.face in ("s", "se"): _sword(b, g, -5.8 if g.face == "s" else -5.0)
def skirt(b, g):
    P, a, w, ph, face = g.hips, g.air, g.sway, g.ph, g.face; z = abs(ph); hem = 47.4; kx = knee(g)
    o = dict(s=((-6, 36, 1), (6, 36, 1), (7.8, 41), (9.2 + w * .4, hem - .8, 1), (4.8, hem + .8), (0, hem + 1), (-4.8, hem + .8), (-9.2 + w * .4, hem - .8, 1), (-7.8, 41)), se=((-5, 36, 1), (5.4, 36, 1), (max(7, 5.4 + (kx - 5.4) * .52), 41), (max(7.8 + z, kx + .5), hem - 1, 1), (3.4, hem + .8), (-3, hem + 1), (-8.4 - z - a * .4, hem - .6, 1), (-6.9, 41)), e=((-3.9, 36, 1), (4.1, 36, 1), (max(5.4, 4.1 + (kx - 4.1) * .52), 41), (max(6.2 + z * 1.4, kx + .5), hem - .8, 1), (0, hem + .9), (-6.8 - z * 1.4 - a * .4, hem - .6, 1), (-5.6, 41)))
    pts = o.get(face, ((-5.6, 36, 1), (5.8, 36, 1), (7.5, 41), (8.8 + w * .4, hem - .8, 1), (4.6, hem + .6), (0, hem + .8), (-4.6, hem + .6), (-8.8 + w * .4, hem - .8, 1), (-7.4, 41))); k = dict(e=.66, se=.86, ne=.9).get(face, 1); c = .4 if face == "se" else 0; q = F("main", .02).shape(P(*pts), 4, .9).slope(-.045, -.03, (0, 42)); n = [x * k + c for x in (-6.8, -4.6, -2.3, 0, 2.3, 4.6, 6.8)]
    for x in n: q.fold(P((x * .74, 36.6), (x * .95, 42), (x * 1.12 + w * .4, hem + 1.4)), .34, -1.05, 0)
    for x0, x1 in zip(n, n[1:]): m = (x0 + x1) / 2; q.fold(P((m * .74, 37), (m * .95, 42), (m * 1.12 + w * .4, hem + 1)), .6, .5, 0)
    b.lay(q); L = min(x for x, *_ in pts); R = max(x for x, *_ in pts); b.lay(F("leather", -.03, line=.2, shade=.08).tube(P((L - .2, hem - 1.6), (L * .5, hem - .1), (R * .5, hem - .1), (R + .2, hem - 1.7)), [.75] * 4).inside(q))
    if face in ("ne", "n"): _sword(b, g, 5.2, -1)
def torso(b, g):
    P, face = g.chest, g.face; q = trunk(b, g, "main", 6.4, 37.8, 1.04, folds=False)
    for y in (30.6, 33.2, 35.6): b.lay(F("main", -.16, line=0, shade=0).tube(P((-8.6, y - .5), (0, y + .5 * (1 if face in ("s", "se", "e") else -.6)), (8.6, y - .5)), [.26] * 3).inside(q))
    xs = dict(s=(-5.1, -3.1, 3.1, 5.1), se=(-4.4, -2.2, .2, 4.9), e=(-3.4, -1.2, 1), ne=(-4.2, -1.6, 1.2, 4), n=(-4.8, -2.4, 0, 2.4, 4.8))[face]
    for y in (29.4, 32.0, 34.4):
        for x in xs: X, Y = P((x, y))[0]; b.dab(X, Y, "a", dict(a=("metal", 8 if x < 1 else 6)))
    if face in ("s", "se", "e"):
        c = dict(s=0, se=2.6, e=3.7)[face]; w = 1.7 if face != "e" else .9
        for y in (30.0, 32.6): X, Y = P((c, y))[0]; b.lay(F("leather", .03, line=.24, shade=.1).tube([(X - w, Y), (X + w, Y)], [.55, .55])); b.dab(X + .9 * (w > 1), Y - .5, "ab\nab\nbc", dict(a=("metal", 8), b=("metal", 5), c=("metal", 3)))
def belt(b, g):
    strap_belt(b, g, 36.8)
    if g.face in ("s", "se"): _hilt(b, g, -5.4 if g.face == "s" else -4.6)
def gear(b, g):
    if g.face == "e": _sword(b, g, -1.2); _hilt(b, g, -1)
    if g.face in ("ne", "n"): _hilt(b, g, 5, -1)
def shoulder(b, g):
    f = g.face; r = arm_k(g); L = dict(s=(7.0, 27.2, .26, 1, .78, -.05), n=(-7.0, 27.4, .26, -1, .8, -.03), ne=(-5.6, 27.4, .16, -1, .66, -.12), se=(5.8, 27.4, .2, 1, .66, -.12)).get(f); R = dict(s=(-7.0, 27.2, -.26, 1, .82, 0), se=(-5.6, 27.2, -.16, 1, .84, 0), e=(-.8, 27.3, -.03, 1, .88, 0), ne=(5.4, 27.3, -.18, -1, .84, -.02), n=(7.0, 27.4, -.26, -1, .82, -.04))[f]
    for q in (L, R):
        if q: x, y, t, fl, k, d = q; X, Y = g.chest((x, y))[0]; _dome(b, X, Y, t, fl, k * r, d)
def collar(b, g):
    P, f = g.chest, g.face; o = dict(s=((-3.9, 22.4, 1), (0, 24.6), (3.9, 22.4, 1), (4.5, 24.4), (5.4, 25.8, 1), (2.8, 27.2), (0, 28.2, 1), (-2.8, 27.2), (-5.4, 25.8, 1), (-4.5, 24.4)), se=((-4.1, 21.8, 1), (0, 23.8), (3.8, 23.4, 1), (4.5, 24.8), (5.4, 26.4, 1), (3, 28.4, 1), (-1.4, 27.6), (-5.6, 26, 1), (-5, 24)), e=((-3.8, 21.6, 1), (-.6, 23.4), (3, 24.6, 1), (3.8, 26), (3.4, 27.8, 1), (-.6, 27.2), (-5, 26.4, 1), (-4.8, 24)))
    r = dict(s=((-4, 22.7), (0, 24.9), (4, 22.7)), se=((-4.2, 22.1), (0, 24.1), (3.9, 23.7)), e=((-3.9, 21.9), (-.6, 23.7), (3, 24.9))).get(f, ((-3.8, 22.9), (0, 23.7), (3.8, 22.9))); c = dict(s=0, se=2.6).get(f)
    q = F("metal", -.01, line=.42, shade=.22).shape(P(*o.get(f, ((-3.8, 22.6, 1), (0, 23.4), (3.8, 22.6, 1), (4.6, 24.6), (5.4, 26, 1), (0, 27.4), (-5.4, 26, 1), (-4.6, 24.6)))), 3, .9)
    if c is not None: q.fold(P((c, 24.4), (c, 28.4)), .55, .9, 0)
    b.lay(q); b.lay(F("metal", .12, line=.3, shade=.12).tube(P(*r), [.55] * 3)); studs(b, P, *dict(s=((-3.8, 25.6), (3.8, 25.6)), se=((-3.8, 25.4), (4.2, 26)), e=((-3, 25),)).get(f, ((-3.6, 25.2), (3.6, 25.2))), rows="a\nb")
