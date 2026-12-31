"""The dog: a middling drover's dog, deep in the chest and light in the loin, rough tan coat with a pale front, long grey muzzle. The right ear is folded, the
left one listens. Red neckerchief. Nobody has asked him his name; he answers to all of them."""
from fourlegs import *
stuff("d-fur", "1a0f0e 43261a 7a4c2a b07c44 dab072 f6dca8", -.05); stuff("d-ear", "120b0c 2c1a18 4e3022 744a30 9a6c46", .0); stuff("d-pale", "2a201e 6c5a4c a8967c d8c8a6 f8f0d8", -.04); stuff("d-nose", "08070a 1a171c 38343a 6a6468 b0a8a8", .0); stuff("d-eye", "0a0605 2a150b 5c3214 9c6424 dca850 fff0c8"); stuff("d-red", "1e0a10 541a22 922e2c c85844 f09878", -.02); stuff("d-tongue", "3a1418 8a3a40 c86a64 eca090")
E_ = dict(k=("d-nose", 1), n=("d-nose", 2), N=("d-nose", 4), w=("d-nose", 7), i=("d-eye", 4), I=("d-eye", 5), h=("d-eye", 8), d=("d-ear", 2), e=("d-fur", 7), m=("d-ear", 1))
def ruff(q, c, tufts, stuff="d-fur", r=.62, k=0.):
    """Ends of rough coat sticking out past the outline: (x, y, dx, dy)."""
    for x, y, u, v in tufts: q.b.lay(Form(stuff, bias=k, line=.12, shade=0).tube([(c[0] + x, c[1] + y), (c[0] + x + u * .55, c[1] + y + v * .6), (c[0] + x + u, c[1] + y + v)], [r, r * .8, .16]))
def head(q, C, anim, k):
    f = q.face; c = q.at(C); op = anim == "run" or anim == "idle" and k in (1, 2); F, L = "d-fur", lambda *a, **o: q.flat(a[0], c, *a[1:], **o)
    fold = dict(s=((-3.4, -1.4), (-2.7, -2.7), (-1.6, -2.6), (-2.4, -1.2), (-3, .9), (-3.9, 1.5), (-4.4, 0)), se=((-3.4, -1.6), (-2.6, -2.8), (-1.4, -2.5), (-1.8, -1), (-2.5, 1.3), (-3.5, 1.8), (-4, 0)), e=((-2.8, -1.7), (-1.9, -2.8), (-.6, -2.4), (-.7, -.8), (-1.3, 1.2), (-2.3, 1.7), (-3.1, .2)), ne=((.8, -2.5), (2, -2.7), (3, -1.5), (3.4, .3), (2.8, 1.8), (1.9, 1.4), (1.3, -.5)), n=((.9, -2.4), (2.2, -2.7), (3.2, -1.6), (3.9, 0), (3.6, 1.6), (2.6, 1.3), (1.6, -.8)))[f]
    up = dict(s=((1, -2.2), (1.9, -4), (3, -5.3), (3.3, -3.4), (2.8, -1.2)), se=((.8, -2.4), (1.6, -4.2), (2.5, -5.4), (2.9, -3.6), (2.6, -1.5)), e=((-.5, -2.2), (.2, -4.2), (.9, -5.4), (1.5, -3.8), (1.6, -1.8)), ne=((-2.7, -1.2), (-2.8, -3.6), (-2.3, -5.3), (-1.2, -4), (-.5, -2.3)), n=((-2.9, -1.2), (-3.2, -3.4), (-2.9, -5.3), (-1.7, -4), (-.8, -2.3)))[f]
    nod = [0, .25, .1, -.1][k % 4] if anim == "idle" else 0; up = [(x + (nod if y < -3 else 0), y, *(1,) * (y < -5)) for x, y in up]
    L("d-ear", up, 1, .7, bias=-.02)
    if f in ("s", "se", "e"): L("d-tongue", [(x * .55 + (up[2][0] - .1) * .45 + (.1 if f != "e" else .3), y * .62 - 1.25) for x, y, *_ in up], .7, .3, line=.1, shade=0, bias=-.25)
    muz = dict(s=((-1.2, -.2), (0, -1.2), (1.2, -.2), (2.1, 1.6), (1.6, 3.2), (0, 3.8), (-1.6, 3.2), (-2.1, 1.6)), se=((.2, -.4), (1.9, -.6), (3.9, .5), (4.7, 1.6), (4.2, 2.9), (2.4, 3.5), (.6, 2.8), (-.2, 1.2)), e=((2.4, .3), (4, -.2), (5.6, -.1), (6.3, .7), (6.1, 1.9), (4.4, 2.5), (2.4, 2.8), (1, 2.2)), ne=((1.4, -1), (3.4, -1), (4.9, -.5), (5.1, .5), (4.2, 1.2), (1.8, 1.4)))
    sk = dict(s=((-3.1, .1), (-2.6, -2), (-1, -2.9), (1, -2.9), (2.6, -2), (3.1, .1), (2.3, 2.3), (0, 3.2), (-2.3, 2.3)), se=((-3, .3), (-2.6, -1.9), (-.8, -2.9), (1.4, -2.7), (2.8, -1.4), (2.8, .8), (1.6, 2.6), (-.6, 3), (-2.4, 2.1)), e=((-3, .4), (-2.6, -1.8), (-.9, -2.9), (1, -2.7), (2.3, -1.5), (3.8, -.8), (5.6, -.4), (5.6, .8), (3.6, 1.8), (1.4, 2.9), (-1.2, 3), (-2.7, 2)), ne=((-3, .2), (-2.5, -2), (-.4, -3), (1.8, -2.6), (3, -.9), (2.6, 1.2), (.6, 2.6), (-1.8, 2.2)), n=((-3.1, 0), (-2.5, -2.2), (0, -3.1), (2.5, -2.2), (3.1, 0), (2.4, 2), (0, 2.8), (-2.4, 2)))[f]
    if f == "ne": L("d-pale", muz[f], 1.3, .8, bias=-.08); q.b.dab(c[0] + 4.9 * q.z, c[1] - .8 * q.z, ".n\nnn\nkn", E_)
    if op and f in ("s", "se", "e"):                     # jaw down, tongue out
        j = dict(s=((-1.2, 2.6), (1.2, 2.6), (1.1, 4.3), (0, 4.8), (-1.1, 4.3)), se=((.8, 2.6), (3.6, 2.4), (3.6, 3.9), (2.4, 4.6), (1.1, 3.9)), e=((1.6, 1.8), (5, 1.9), (5.2, 3.1), (4, 3.9), (2, 3.5)))[f]; L("d-pale", j, 1, .7, bias=-.14); t = dict(s=((0, 3), (.2, 4.4), (.3, 5.4)), se=((2.8, 2.9), (3.3, 4.2), (3.3, 5.2)), e=((3.8, 2.6), (5, 3), (5.3, 4.5)))[f]; q.b.lay(Form("d-tongue", line=.3, shade=.05).tube([(c[0] + x * q.z, c[1] + y * q.z) for x, y in t], [.8, .85, .6]))
    L(F, sk, 2.6, .8, bias=.05)
    if f in muz and f != "ne": L("d-pale", muz[f], 1.5, .85, line=.1, shade=.03, bias=.03)
    if f == "s": q.b.lay(Form(F, line=0, shade=0).tube([(c[0], c[1] - 2 * q.z), (c[0], c[1] + .1)], [.9, .5]))
    brow = dict(s=(c[0], c[1] - 1.5 * q.z, "..dd.....dd..\n.............\n.kkk.....kkk.\n.kih.....kih.\n..k.......k.."), se=(c[0] + .35 * q.z, c[1] - 1.4 * q.z, ".ddd...dd.\n..........\nkkkk...kk.\n.kih...ih.\n..k....k.."), e=(c[0] + 1.5 * q.z, c[1] - 1.5 * q.z, ".ddd\n....\nkkkk\n.kih\n..k."))
    nose = dict(s=(c[0], c[1] + .7 * q.z, ".nwn.\nnnNnn\n.nnn.\n..k..\n.k.k."), se=(c[0] + 3.7 * q.z, c[1] + .3 * q.z, ".nwn\nnnNn\n.nnn\n..k."), e=(c[0] + 5.8 * q.z, c[1] - .6 * q.z, "nwn\nnNn\n.nn"))
    if f in brow: q.b.dab(*brow[f], E_); q.b.dab(*nose[f], E_)
    if f == "e": q.b.lay(Form("d-ear", line=0, shade=0, bias=-.12).tube([(c[0] + 5.7 * q.z, c[1] + 1.4 * q.z), (c[0] + 4.2 * q.z, c[1] + 1.8 * q.z), (c[0] + 2.8 * q.z, c[1] + 1.3 * q.z)], [.24, .26, .24]))
    if f == "se": q.b.lay(Form("d-ear", line=0, shade=0, bias=-.12).tube([(c[0] + 3.6 * q.z, c[1] + 2.5 * q.z), (c[0] + 2.2 * q.z, c[1] + 2.6 * q.z), (c[0] + 1, c[1] + 1.9 * q.z)], [.24, .26, .24]))
    ruff(q, c, dict(s=((-.8, -2.6, -.9, -1.5), (.4, -2.7, .5, -1.8), (0, -2.6, -.2, -1.4)), se=((-.6, -2.6, -.9, -1.5), (.4, -2.7, .3, -1.8), (-.1, -2.6, -.4, -1.5)), e=((-.4, -2.5, -1, -1.4), (.4, -2.5, -.2, -1.8)), ne=((-.4, -2.7, -.6, -1.5), (.4, -2.7, .4, -1.7)), n=((-.6, -2.8, -.8, -1.4), (.3, -2.8, .4, -1.7)))[f]); L("d-ear", fold, 1.2, .85, bias=.03, line=.4, shade=.2)
def scarf(q, a, b, w):
    """A knotted kerchief across the neck; a and b are the two ends of the line it follows, w how far it sags."""
    f = q.face; m = ((a[0] + b[0]) / 2, (a[1] + b[1]) / 2 + w); q.b.lay(Form("d-red", line=.4, shade=.2).tube([a, m, b], [1.0, 1.25, 1.0]).fold([a, (m[0], m[1] + .2), b], .3, -.4, 0))
    if f in ("s", "se", "e"): x, y = (m[0], m[1] + .4) if f != "e" else (b[0] - .6, b[1] + .2); q.b.lay(Form("d-red", line=.34, shade=.16).shape([(x - 1.7, y - .1), (x + 1.7, y - .2), (x + .9, y + 1.9), (x + .1, y + 3.6, 1), (x - .9, y + 2)], 1.2, .8)); q.b.lay(Form("d-red", bias=.06, line=.3, shade=.1).shape([(x - .8, y - .7), (x + .8, y - .7), (x + .8, y + .6), (x - .8, y + .6)], .8))
def figure(face, anim, k):
    q = Beast(face, .98); t = k / 6; b = q.b; wag = 0.; feet = {}; tips = {}
    if anim == "walk": q.lift = [.25, 0, -.2, .25, 0, -.2][k]; q.pitch = [.01, 0, -.01, .01, 0, -.01][k]; G, R, A, st = WALK, (3.5, 3.4), 2.0, .62; wag = sin(2 * pi * t) * 1.3
    elif anim == "run": q.lift = [-.3, .7, 1.2, .1, -.5, .7][k]; q.pitch = [-.07, -.02, .04, .07, .03, -.04][k]; G, R, A, st = GALLOP, (6.6, 6.4), 3.6, .36; wag = .6 * sin(2 * pi * t)
    else: br = [0, .12, .2, .1][k]; q.lift = br * .5; wag = [-2.2, .4, 2.4, .2][k]; feet = {(-1, 1): (-6.4, 1.9, 0), (-1, -1): (-8.2, -1.9, 0), (1, 1): (6.6, 1.8, 0), (1, -1): (5.2, -1.8, 0)}
    if not feet:
        for w, p in G.items(): f, h, tp = step(t + p, R[w[0] < 0], A * (1 if w[0] > 0 else .9), st); feet[w] = ((5.6 if w[0] > 0 else -7.4) + f, w[1] * (1.7 if anim == "walk" else 1.5), h); tips[w] = tp
    U = q.up; wd = 1.28 if face in "sn" else 1.; S = lambda s: U((5.9, s * 2.0 * wd, 11.6)); Hp = lambda s: U((-6.9, s * 1.9 * wd, 11.7)); feet = {w: (p[0], p[1] * wd, p[2]) for w, p in feet.items()}; LF, LH = (4.6, 5.9, 2.2), (5.0, 5.3, 4.0)
    if anim == "run": LF, LH = (4.9, 6.2, 2.3), (5.3, 5.7, 4.2)
    def limb(i, s):
        w = (i, s); a = (S(s), feet[w], tips.get(w, 0), LF, (2.35, 1.5, 1.0), "d-fur") if i > 0 else (Hp(s), feet[w], tips.get(w, 0), LH, (2.7, 1.75, .95), "d-fur"); (fore if i > 0 else hind)(q, s, *a, sock="d-pale", toes=1.15)
        if i < 0 and s == -1 and face in ("e", "se"): x, y = q.at(U((-8.6, -2, 10.6))); ruff(q, (x, y), ((.3, -1, -.9, 1.3), (.6, .6, -.9, 1.3)), "d-fur", .7, -.05)
    def trunk():
        g = Form("d-fur", line=.34, shade=.16); q.tube("", [U(p) for p in ((7.0, 0, 11.9), (4.6, 0, 11.7), (.6, 0, 11.9), (-3.6, 0, 12.6), (-7.2, 0, 12.2))], [3.2, 3.9, 3.5, 2.75, 2.9], into=g); q.tube("", [U((7.2, 0, 12.6)), U((3.4, 0, 14.2)), U((-2, 0, 13.6))], [2.4, 2.0, 1.4], into=g); g.slope(-.02, -.05, q.at((0, 0, 12)))
        if face in ("e", "se", "ne"):                   # the lie of the coat, and a paler belly
            for x, h, u, d in ((3.8, 14, -.9, .4), (1.4, 13.4, -1.2, -.45), (-1, 13.8, -1.2, .35), (-3.2, 13.2, -1.3, -.4), (.2, 11, -1.4, .35), (2.4, 10.4, -1.2, -.4)): g.fold([q.at(U((x, -2, h))), q.at(U((x + u * .6, -2.4, h - 1))), q.at(U((x + u * 1.5, -2.4, h - 1.9)))], .45, d)
        b.lay(g)
        if face in ("e", "se"): b.lay(q.tube("d-pale", [U((7.4, -1, 9)), U((3, -1.4, 8.1)), U((-1.6, -1.2, 9.2))], [1.4, 1.0, .6], lay=False, line=0, shade=0, bias=-.12).inside(g))
        if face != "s":                                   # rough: ends of the coat along the back, the thigh and the brisket
            for (f_, s_, h_), u, v in (((3.6, -1, 15.6), -1.5, .5), ((.4, -1, 15.0), -1.5, .4), ((-3, -1, 14.9), -1.5, .5), ((-6, -1, 14.9), -1.4, .7)): x_, y_ = q.at(U((f_, s_ * (face != "n"), h_))); w_ = FWD[face][0]; ruff(q, (x_, y_), ((0, 0, u * w_ - .3 * (w_ == 0), v),), "d-fur", .6, .1) if w_ else None
        x = [q.at(U(p)) for p in ((4.4, -2, 8.0), (2.0, -2, 8.1), (-.4, -1.6, 8.8), (-2.6, -1.6, 9.9))]
        if face in ("e", "se"):
            for i, p in enumerate(x[:3]): ruff(q, p, ((0, -.3, -1.0, 1.1),), "d-pale", .6, -.16)
    def tail():
        r = U((-8.6, 0, 13.4)); run = anim == "run"; P = [(0, 0, 0), (-2.2, .15, .5), (-4.3, .5, 1.9), (-5.7, .95, 4.1), (-6.0, 1.4, 6.6)] if not run else [(0, 0, 0), (-2.4, .3, .5), (-4.8, .7, .6), (-7, 1, 1.3), (-8.8, 1.2, 2.6)]
        P = [(r[0] + x, y * wag * (1 if run else 1.15), r[2] + h * (.42 if face == "s" and not run else .8 if face == "n" and not run else 1)) for x, y, h in P]; R = [1.15, 1.45, 1.65, 1.35, .3]; Q = [q.at(p) for p in P]
        if face not in "sn":
            for a, b_ in zip(Q[1:4], Q[2:]): v = np.array(b_) - a; n = np.array([-v[1], v[0]]); n = n if n[1] > 0 or run else n; n = n / max(np.hypot(*n), .1) * (1 if face != "ne" else 1); ruff(q, ((a[0] + b_[0]) / 2, (a[1] + b_[1]) / 2), ((-abs(n[0]) * .4, .5, -.9 - .5 * abs(n[0]), 1.5),), "d-fur", .7, -.08)
        g = q.tube("", P, R, into=Form("d-fur", line=.44, shade=.22)); g.fold(Q[1:], .4, .4, 0); b.lay(g); b.lay(q.tube("d-pale", P[3:], [1.5, .3], lay=False, line=0, shade=0, bias=.14).inside(g))
    N0, N1 = U((6.4, 0, 13.4)), U((9.2, 0, 17.4 - dict(n=1.6, ne=.9).get(face, 0))); C = U((10.6, 0, 19.6)); C = (C[0], 0, C[2] - dict(n=1.9, ne=1.1).get(face, 0) + ([0, .2, .35, .15][k] if anim == "idle" else 0) - (1.8 if anim == "run" else 0) + (.25 * sin(4 * pi * t) if anim == "walk" else 0))
    if anim == "run": C = (C[0] + 1.8, 0, C[2]); N1 = (N1[0] + 1.2, 0, N1[2] - 1.2)
    def neck():
        g = Form("d-fur", line=.2 if face not in ("ne", "n") else .3, shade=.1); q.tube("", [N0, ((N0[0] + N1[0]) / 2 + .2, 0, (N0[2] + N1[2]) / 2 + .2), N1], [3.1, 2.75, 2.4], into=g); b.lay(g); n0, n1 = np.array(q.at(N0)), np.array(q.at(N1))
        if face in ("s", "se"):                          # pale front, rough
            x, y = q.at(U((8.6, 0, 12.6))); x += .9 * (face == "se"); b.lay(Form("d-pale", line=.12, shade=0).shape([(x - 1.9, y - 2.4), (x + 1.9, y - 2.4), (x + 2.1, y + .6), (x + 1, y + 3), (x, y + 4.2), (x - 1, y + 3), (x - 2.1, y + .6)], 1.6, .8).fold([(x - .8, y - 1), (x - .6, y + 3)], .4, -.5, 0).fold([(x + .9, y - 1), (x + .6, y + 3)], .4, -.4, 0))
        if face == "e": x, y = q.at(U((9.3, 0, 12.6))); b.lay(Form("d-pale", line=.1, shade=0, bias=-.03).shape([(x - .4, y - 3), (x + .9, y - 1.6), (x + 1, y + .8), (x + .2, y + 3), (x - 1.4, y + 3.6), (x - 1.2, y)], 1.3, .8)); ruff(q, (x, y), ((.3, -.6, .8, 1.1), (.4, 1, .5, 1.2), (-.4, 2.4, .1, 1.3)), "d-pale", .6)
        v = (n1 - n0) / max(np.hypot(*(n1 - n0)), .1); p = np.array([-v[1], v[0]]); m = n0 * .52 + n1 * .48; z = q.z
        if face == "e": scarf(q, tuple(m - p * 2.6 * z), tuple(m + p * 2.7 * z), .5)
        elif face == "s": x, y = q.at(N0); y -= .8; scarf(q, (x - 2.9, y - 1), (x + 2.9, y - 1), 1.7)
        elif face == "se": x, y = m; scarf(q, (x - 2.9, y - 1.1), (x + 2.7, y + .3), 1.5)
        elif face == "ne": x, y = m; scarf(q, (x - 2.6, y - .4), (x + 2.6, y + 1), .3)
        else: x, y = m; scarf(q, (x - 2.7, y + .3), (x + 2.7, y + .3), -.3)
    if face in ("e", "se"): tail(); limb(-1, 1); limb(1, 1); trunk(); limb(-1, -1); limb(1, -1); neck(); head(q, C, anim, k)
    elif face == "s": tail(); limb(-1, 1); limb(-1, -1); trunk(); [limb(1, s) for s in sorted((1, -1), key=lambda s: feet[1, s][0])]; neck(); head(q, C, anim, k)
    elif face == "ne": head(q, C, anim, k); neck(); limb(1, 1); limb(-1, 1); trunk(); limb(1, -1); limb(-1, -1); tail()
    else: head(q, C, anim, k); neck(); limb(1, 1); limb(1, -1); trunk(); [limb(-1, s) for s in sorted((1, -1), key=lambda s: -feet[-1, s][0])]; tail()
    return b.done()
