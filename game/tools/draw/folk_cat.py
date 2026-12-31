"""Tuppence: an old lean tabby with a torn right ear, who has seen it already. She sits like a jug, walks as if on a wall, sleeps like a loaf with an ear out."""
from fourlegs import *
stuff("c-fur", "121218 2c2c34 4e4e56 787674 a49e94 d0c8b8", .02); stuff("c-dark", "08080c 15151b 26262d 3a3a41 54525a", .05); stuff("c-pale", "2c2a30 68646a a49e98 d8d0c2 f8f4e6", -.05); stuff("c-in", "1e1016 502c34 8c5656 bc8878", -.05); stuff("c-eye", "0a0f0a 2c3c1a 5c7030 929c48 ccc880 f8f4d0"); stuff("c-nose", "2a1218 6a343c a85c5c d89084")
E_ = dict(k=("c-dark", 1), K=("c-dark", 4), g=("c-eye", 6), G=("c-eye", 7), p=("c-eye", 0), n=("c-nose", 6), N=("c-nose", 4), w=("c-pale", 8))
def stripes(q, on, L, w=.42):
    for p in L: q.b.lay(Form("c-dark", line=0, shade=0).tube(p, [w * .5, w, w * .3]).inside(on))
def head(q, c, shut=False, flick=0.):
    """c: the middle of the skull on the board."""
    f = q.face; L = lambda a, p, *r, **o: q.flat(a, c, p, *r, **o); t = flick
    R = dict(s=((-2.9, -.9), (-3 - t, -3.2, 1), (-2.4, -2.9, 1), (-2 - t * .5, -4.3, 1), (-.7, -2)), se=((-2.6, -1.1), (-2.8 - t, -3.4, 1), (-2.2, -3.1, 1), (-1.8 - t * .5, -4.4, 1), (-.4, -2.1)), e=((-1.8, -1.4), (-1.7 - t, -3.7, 1), (-1.1, -3.3, 1), (-.6 - t * .5, -4.4, 1), (.6, -2)), ne=((.5, -2.1), (1.5 + t * .5, -4.4, 1), (2, -3.2, 1), (2.6 + t, -3.6, 1), (2.7, -1.1)), n=((.7, -2.1), (2 + t * .5, -4.3, 1), (2.4, -2.9, 1), (3 + t, -3.3, 1), (2.9, -.9)))[f]
    W_ = dict(s=((.7, -2), (2.4, -4.5, 1), (2.9, -.9)), se=((.9, -2.2), (2.3, -4.5, 1), (2.7, -1.2)), e=((0, -2), (1.2, -4.3, 1), (1.7, -1.5)), ne=((-2.6, -1.2), (-2.1, -4.5, 1), (-.4, -2.2)), n=((-2.9, -.9), (-2.4, -4.5, 1), (-.7, -2)))[f]
    ear = lambda p, d, inn: (L("c-fur", p, 1, .7, bias=d, line=.36, shade=.1), L("c-in", inn, .6, .3, line=0, shade=0) if inn else None)
    inn = lambda p, k=.55: [((x - mx) * k + mx, (y - my) * k + my + .25) for mx, my in [np.mean([v[:2] for v in p], 0)] for x, y, *_ in p]
    if f == "e": ear(W_, -.14, inn(W_)); 
    sk = dict(s=((-2.9, .3), (-2.5, -1.7), (0, -2.5), (2.5, -1.7), (2.9, .3), (2.2, 1.9), (0, 2.6), (-2.2, 1.9)), se=((-2.7, .3), (-2.3, -1.8), (0, -2.5), (2.2, -2), (2.8, -.3), (2.7, 1.3), (1.2, 2.5), (-1.4, 2.1)), e=((-2.6, .3), (-2.1, -1.7), (0, -2.4), (1.7, -1.8), (2.5, -.6), (3.4, .2), (3.5, 1.2), (2.5, 2), (.4, 2.4), (-1.9, 1.7)), ne=((-2.7, .1), (-2.2, -1.9), (0, -2.5), (2.2, -1.9), (3, -.2), (2.8, 1.2), (.6, 2.2), (-1.8, 1.7)), n=((-2.9, .1), (-2.4, -1.8), (0, -2.6), (2.4, -1.8), (2.9, .1), (2.1, 1.7), (0, 2.2), (-2.1, 1.7)))[f]
    if f in ("s", "se"): ear(W_, -.08, inn(W_)); ear(R, .02, inn(R))
    h = L("c-fur", sk, 2.2, .8, line=.36, shade=.16); x, y = c; z = q.z
    if f == "e": ear(R, .04, inn(R))
    if f in ("ne", "n"): ear(W_, -.02, None); ear(R, -.06, None)
    muz = dict(s=((-1.6, .9), (-.5, .2), (.5, .2), (1.6, .9), (1.2, 2.1), (0, 2.5), (-1.2, 2.1)), se=((.1, 1), (1, .2), (2, .2), (2.9, .9), (2.4, 2), (1.3, 2.4), (.3, 1.9)), e=((1.7, .7), (2.8, .2), (3.6, .6), (3.4, 1.5), (2.4, 2), (1.5, 1.6))).get(f)
    P = lambda *q_: [(x + a * z, y + b_ * z) for a, b_ in q_]
    if f == "s": stripes(q, h, [P((0, -2.6), (0, -1.9), (0, -1.2)), P((-1, -2.4), (-.9, -1.8), (-.7, -1.2)), P((1, -2.4), (.9, -1.8), (.7, -1.2)), P((-3, .3), (-2.3, .7), (-1.8, .7)), P((3, .3), (2.3, .7), (1.8, .7))])
    elif f == "se": stripes(q, h, [P((.8, -2.6), (.9, -1.9), (1, -1.3)), P((-.2, -2.5), (0, -1.8), (.2, -1.2)), P((1.8, -2.4), (1.8, -1.8), (1.7, -1.3)), P((-2.7, .1), (-1.8, .6), (-1.1, .7)), P((-2.5, 1.2), (-1.7, 1.5), (-.9, 1.3))])
    elif f == "e": stripes(q, h, [P((.4, -2.5), (1, -1.9), (1.6, -1.5)), P((1.2, .1), (.2, .5), (-.8, .4)), P((1, 1.1), (0, 1.5), (-1, 1.2))])
    else: k = .4 if f == "ne" else 0; stripes(q, h, [P((k, -2.4), (k, -1), (k * .5, .6)), P((k - 1, -2), (k - 1.1, -.8), (k - 1.2, .4)), P((k + 1, -2), (k + 1.1, -.8), (k + 1, .4))])
    if muz: L("c-pale", muz, 1, .75, line=.06, shade=0)
    eye = dict(s=("kk.....kk\\ngpk...kpg\\n.g.....g.", 0, -.35), se=("kkk..kk\\nkgp..gp\\n.g...g.", 1.0, -.4), e=("kk\\n.gp\\n.g.", 1.55, -.45)); sh = dict(s=("k.......k\\n.kk...kk.", 0, .2), se=("k.......\\n.kkk..kk", .9, .15), e=("k..\\n.kk", 1.5, .1))
    if f in eye: r, a, b_ = (sh if shut else eye)[f]; q.b.dab(x + a * z, y + b_ * z, r.replace("\\\\n", "\\n").replace("\\n", "\n"), E_)
    if f == "s": q.b.dab(x, y + .75 * z, "nn\nNN" if 0 else ".n.\n.N.\nK.K", E_)
    elif f == "se": q.b.dab(x + 1.8 * z, y + .75 * z, "nn\n.N\nK.K", E_)
    elif f == "e": q.b.dab(x + 3.4 * z, y + .35 * z, "n.\n.N", E_); q.b.dab(x + 2.7 * z, y + 1.4 * z, "KK", E_)
def sit(q, k):
    """Upright on her haunches, front feet together, the tail put round them."""
    f, b = q.face, q.b; br = [0, .12, .2, .1][k]; T = lambda p: (p[0], p[1], p[2]); C = q.at((2.5, 0, 14.3 + br)); near = -1; back_ = f in ("ne", "n"); fl = [0, 0, .5, 0][k]
    def legs():
        for s in ((1, -1)): d = -.13 if q.far(s) else 0; q.tube("c-fur", [(1.9, s * 1.15, 8.2 + br), (2.7, s * 1.15, 4.4), (3.0, s * 1.05, .9)], [1.35, .95, .8], bias=d, line=.22, shade=.08); g = Form("c-fur", bias=d); paw(q, 3.1, s * 1.05, 0, 0, .85, d + .04, "c-pale", .95)
    def trunk():
        g = Form("c-fur", line=.32, shade=.15); q.tube("", [(-3.6, 0, 3.3), (-2.9, 0, 6), (-.9, 0, 8.8 + br), (.7, 0, 10.7 + br)], [3.3, 3.25, 2.8, 2.0], into=g); q.tube("", [(1.2, 0, 7.6), (1.4, 0, 10.6 + br)], [2.0, 1.85], into=g); g.slope(-.02, -.04, q.at((-1, 0, 7))); b.lay(g); side = -2.6
        if f == "e": stripes(q, g, [[q.at(p) for p in L_] for L_ in ([(-3.2, 0, 8.6), (-2.2, 0, 7.2), (-1.8, 0, 5.6)], [(-1.9, 0, 10.4), (-.7, 0, 9), (-.2, 0, 7.4)], [(-4.9, 0, 6.4), (-4, 0, 5.4), (-3.6, 0, 4.4)], [(-.4, 0, 11.8), (.4, 0, 10.4), (1, 0, 9.6)])], .5)
        elif f == "se": x, y = q.at((-1.6, 0, 8)); stripes(q, g, [[(x - 2.6, y - 1.6), (x - 1.4, y - .8), (x - .8, y + .4)], [(x - 3.3, y + .8), (x - 2, y + 1.2), (x - 1.2, y + 2.2)], [(x - 1.6, y - 3.4), (x - .6, y - 2.6), (x, y - 1.6)]], .5)
        elif back_:
            x, y = q.at((-2.8, 0, 7)); o = 0 if f == "n" else .6; b.lay(Form("c-dark", line=0, shade=0).tube([(x + o * 2, y - 5.5), (x + o, y - 1), (x, y + 4.4)], [.4, .6, .5]).inside(g))
            for v in (-3.4, -1.2, 1, 3.2):
                for s in (-1, 1): stripes(q, g, [[(x + s * (3.6 - .2 * abs(v)), y + v - .2), (x + s * 2.3, y + v), (x + s * 1.2 + o * .5, y + v + 1)]], .5)
    def thigh(s): d = -.12 if q.far(s) else 0; g = q.tube("c-fur", [(-2.6, s * 2.3, 3.0), (-.6, s * 2.5, 2.6)], [2.5, 1.9], lay=False, bias=d, line=.24, shade=.1); b.lay(g); x, y = q.at((-1.8, s * 2.5, 3)); stripes(q, g, [[(x - 1.8, y - 1.4), (x - .9, y - .2), (x - 1, y + 1)], [(x - .1, y - 2), (x + .5, y - .8), (x + .3, y + .4)]], .45) if f != "n" else None; paw(q, 1.0, s * 2.4, 0, 0, .9, d, "c-fur", .9)
    def tail():
        w = [0, .2, .9, .3][k]; P = dict(e=[(-6, -1, 1.3), (-5, -3.6, 1), (-1.6, -5.4, .9), (2.4, -5, .9), (4.4 + w * .4, -3.6, 1.1 + w)], n=[(-6.2, .4, 1.3), (-7.4, -2.6, 1), (-5.4, -5.6, .9), (-2, -6.2, .9), (.4, -6 - w * .4, 1.1 + w)]).get(f if f == "n" else "e"); P = P if f != "ne" else [(-6.2, 0, 1.3), (-6.6, -2.6, 1), (-4.4, -5, .9), (-.8, -5.6, .9), (1.6, -5.2, 1.1 + w)]
        g = q.tube("c-fur", P, [1.05, 1.05, 1, .95, .75], line=.36, shade=.14); Q = [q.at(p) for p in P]
        for i in range(1, 4): v = np.array(Q[i + 1]) - Q[i - 1]; v = v / max(np.hypot(*v), .1); n = np.array([-v[1], v[0]]); c = np.array(Q[i]); stripes(q, g, [[tuple(c - n * 1.3), tuple(c), tuple(c + n * 1.3)]], .42)
        stripes(q, g, [[Q[3], ((Q[3][0] + Q[4][0]) / 2, (Q[3][1] + Q[4][1]) / 2), Q[4]]], 0.0) ; b.lay(Form("c-dark", line=0, shade=0, bias=.06).tube([tuple(np.array(Q[4]) * .75 + np.array(Q[3]) * .25), Q[4]], [1.1, 1]).inside(g))
    if back_: head(q, C, flick=fl); thigh(1); trunk(); thigh(-1) if f == "ne" else None; tail(); return
    thigh(1); trunk(); 
    x, y = q.at((2.4, 0, 8.4)); legs()
    b.lay(Form("c-pale", line=.08, shade=0, bias=-.04).shape([(x - 1.5, y - 3.2), (x + 1.5, y - 3.2), (x + 1.6, y - .4), (x + .7, y + 2.6), (x, y + 3.4), (x - .7, y + 2.6), (x - 1.6, y - .4)] if f != "e" else [(x + .2, y - 2.8), (x + 1.5, y - 1.4), (x + 1.5, y + .8), (x + .6, y + 2.8), (x - .4, y + 1), (x - .5, y - 1.2)], 1.3, .8)); thigh(-1); tail(); head(q, C, shut=k == 3, flick=fl)
def walk(q, k, anim):
    """On all fours. The spine stays level; the shoulders do the climbing."""
    f, b = q.face, q.b; t = k / 6; tips = {}
    if anim == "walk":
        feet = {}; q.lift = [.1, 0, -.1, .1, 0, -.1][k]
        for w, p in WALK.items(): u, h, tp = step(t + p, 2.9 if w[0] > 0 else 2.8, 1.5); feet[w] = ((4.5 if w[0] > 0 else -5.4) + u, w[1] * .75, h); tips[w] = tp
    else: feet = {(-1, 1): (-4.8, 1.2, 0), (-1, -1): (-6, -1.2, 0), (1, 1): (5.2, 1.1, 0), (1, -1): (4.2, -1.1, 0)}; q.lift = [0, .08, .14, .07][k]
    U = q.up; LF, LH = (3.0, 4.2, 1.5), (3.6, 3.8, 2.7); wd = 1.3 if f in "sn" else 1; feet = {w: (p[0], p[1] * wd, p[2]) for w, p in feet.items()}
    def limb(i, s):
        w = (i, s); roll = .35 * sin(2 * pi * (t + WALK[w])) if anim == "walk" and i > 0 else 0
        if i > 0: e = fore(q, s, U((4.5, s * 1.35 * wd, 8.1 + roll)), feet[w], tips.get(w, 0), LF, (1.7, 1.1, .82), "c-fur", "c-pale", .85)
        else: e = hind(q, s, U((-5, s * 1.4 * wd, 8.1)), feet[w], tips.get(w, 0), LH, (2.05, 1.3, .8), "c-fur", "c-pale", .85)
        if f in ("e", "se", "ne"):
            top = U((4.5, s * 1.35, 8.1)) if i > 0 else U((-5, s * 1.4, 8.1)); on = Form("c-fur"); on.on = b.part == b.n - 1 if i > 0 else np.isin(b.part, [b.n - 2, b.n - 1])
            for v in (.35, .75): c = np.array(q.at((top[0] * (1 - v) + e[0] * v, top[1], top[2] * (1 - v) + e[1] * v))); stripes(q, on, [[tuple(c + (-1.7, -.5)), tuple(c), tuple(c + (1.5, -.2))]], .4)
    def trunk():
        g = Form("c-fur", line=.32, shade=.14); q.tube("", [U(p) for p in ((5.4, 0, 8.4), (3.2, 0, 7.9), (0, 0, 7.8), (-3, 0, 8.3), (-5.6, 0, 8.3))], [2.0, 2.55, 2.5, 2.2, 2.15], into=g); g.slope(-.02, -.06, q.at((0, 0, 8))); b.lay(g)
        if f in ("e", "se"): 
            for x in (2.6, .9, -.8, -2.5): stripes(q, g, [[q.at(U((x + .5, -1, 10.6))), q.at(U((x, -2.4, 8.8))), q.at(U((x - .5, -2.4, 6.6)))]], .5)
            b.lay(q.tube("c-pale", [U((4.4, -1, 6)), U((.6, -1.2, 5.3)), U((-2.6, -1, 6.2))], [.9, .7, .3], lay=False, line=0, shade=0, bias=-.2).inside(g))
        elif f in ("ne", "n"):
            Q = [q.at(U(p)) for p in ((5, 0, 10.4), (0, 0, 10.3), (-6, 0, 10.4))]; stripes(q, g, [Q], .7 if f == "ne" else .5)
            for x in (3.4, 1.2, -1, -3.2) if f == "ne" else (3.2, -1.6):
                for s in (-1, 1): stripes(q, g, [[q.at(U((x, s * .4, 10.4))), q.at(U((x - .4, s * 1.6, 9.8))), q.at(U((x - .9, s * 2.6, 8.4)))]], .45)
    def tail():
        r = U((-7, 0, 9.2)); w = sin(2 * pi * t) if anim == "walk" else [-.5, .1, .5, .1][k]
        P = [(0, 0, 0), (-2.4, .2 * w, -.2), (-4.8, .5 * w, .5), (-6.6, 1.0 * w, 2.4), (-7.0, 1.6 * w, 4.6)] if anim == "walk" else [(0, 0, 0), (-1.2, .1 * w, 2.4), (-1.3, .3 * w, 5.0), (-1.4, .7 * w, 7.4), (-2.8, 1.3 * w, 8.8)]; P = [(r[0] + a, c + dict(s=1.2, n=-6.4 if anim == "stand" else -4.4).get(f, 0) * (i / 4) ** .8, r[2] + h * (.62 if f == "n" and anim == "stand" else 1)) for i, (a, c, h) in enumerate(P)]; g = q.tube("c-fur", P, [.95, .95, .92, .9, .7], line=.36 if f != "n" else .55, shade=.14 if f != "n" else .15); Q = [q.at(p) for p in P]
        for i in range(1, 4): v = np.array(Q[i + 1]) - Q[i - 1]; v = v / max(np.hypot(*v), .1); n = np.array([-v[1], v[0]]); c = np.array(Q[i]); stripes(q, g, [[tuple(c - n * 1.3), tuple(c), tuple(c + n * 1.3)]], .42)
        b.lay(Form("c-dark", line=0, shade=0, bias=.06).tube([tuple(np.array(Q[4]) * .7 + np.array(Q[3]) * .3), Q[4]], [1.1, 1]).inside(g))
    low = dict(n=1.0, ne=.6).get(f, 0); C3 = U((8.4, 0, 12.0 - low)) if anim == "walk" else U((7.6, 0, 13.2 - low)); C3 = (C3[0] + ([.2, 0, -.1, .2, 0, -.1][k] if anim == "walk" else 0), 0, C3[2]); C = q.at(C3)
    def neck():
        g = q.tube("c-fur", [U((4.9, 0, 9)), ((C3[0] + 5) / 2 + .3, 0, C3[2] - 1.9), (C3[0] - .6, 0, C3[2] - .6)], [2.0, 1.75, 1.6], lay=False, line=.18, shade=.08); b.lay(g)
        if f in ("s", "se"): x, y = q.at(U((6.6, 0, 8.4))); b.lay(Form("c-pale", line=.08, shade=0, bias=-.06).shape([(x - 1.2, y - 2), (x + 1.2, y - 2), (x + 1.2, y + .4), (x, y + 2.4), (x - 1.2, y + .4)], 1.1, .8))
    fl = .5 if anim == "stand" and k == 2 else 0
    if f in ("e", "se"): tail(); limb(-1, 1); limb(1, 1); trunk(); limb(-1, -1); limb(1, -1); neck(); head(q, C, flick=fl)
    elif f == "s": tail(); limb(-1, 1); limb(-1, -1); trunk(); [limb(1, s) for s in sorted((1, -1), key=lambda s: feet[1, s][0])]; neck(); head(q, C, flick=fl)
    elif f == "ne": head(q, C, flick=fl); neck(); limb(1, 1); limb(-1, 1); trunk(); limb(1, -1); limb(-1, -1); tail()
    else: head(q, C, flick=fl); neck(); limb(1, 1); limb(1, -1); trunk(); [limb(-1, s) for s in sorted((1, -1), key=lambda s: -feet[-1, s][0])]; tail()
def sleep(q, k):
    """Curled on her side of the ring: back outward, chin on the hind feet, tail over the nose. She breathes, and one ear keeps watch."""
    b, f = q.b, q.face; br = [0, .15, .25, .12][k]; o = dict(s=0, se=0, e=0, ne=pi, n=pi)[f]; m = -1 if f == "ne" else 1      # the ring lies in the plane of the ground: x across, y towards us
    A = lambda a, r, h: (m * r * cos(a) * 1.0, 60 - 1.9 - h - (r * sin(a) * .42 if o == 0 else -r * sin(a) * .42)); ring = [A(a, 3.6, 1.6 + .3 * br) for a in np.linspace(-.35, pi + .45, 9)]
    if o: b.lay(Form("c-fur", bias=-.08).shape([(m * -3.6, 54.6), (m * -1, 53.2), (m * 2.4, 53.8), (m * 3.6, 56), (0, 58)], 2, .7))
    g = Form("c-fur", line=.34, shade=.16).tube(ring, [2.5, 2.9 + br * .5, 3.2 + br, 3.3 + br, 3.3 + br, 3.2 + br, 3.0 + br * .5, 2.7, 2.3]).shape([(-4, 57), (0, 54), (4, 57), (3.6, 59.2), (-3.6, 59.2)], 2, .6); g.slope(-.03, -.05, (0, 55)); b.lay(g)
    for a in np.linspace(.35, pi - .25, 6): c = np.array(A(a, 3.6, 1.6)); w = np.array([m * cos(a), -sin(a) * (.8 if not o else 1.0) - .25]); w /= np.hypot(*w); stripes(q, g, [[tuple(c + w * 3.4), tuple(c + w * 1.9 + (.2, 0)), tuple(c + w * .3)]], .5)
    if o == 0:
        T = [A(pi + .3, 5.2, .6), (m * -4.4, 59.0), (m * -1.4, 59.4), (m * 1.4, 59.0)]; hf = q.face; c = (m * 2.6, 55.9 - br * .4)
        b.lay(Form("c-fur", line=.26, shade=.1).tube([(m * -1.2, 57.4), (m * .6, 58.6)], [1.6, 1.1])); b.lay(Form("c-pale", line=.2, shade=.04).tube([(m * .2, 59.0), (m * 1.3, 59.1)], [.75, .7]))
        q.face = "s" if hf == "s" else "se"; head(q, c, True, .45 if k == 2 else 0); q.face = hf
        t = Form("c-fur", line=.36, shade=.12).tube(T, [1.05, 1.05, 1.0, .75]); b.lay(t); stripes(q, t, [[(m * x, 57.6), (m * x, 59), (m * x, 60.4)] for x in (-4.4, -2.7, -1)], .42); b.lay(Form("c-dark", line=0, shade=0, bias=.06).tube([(m * .7, 59.1), (m * 1.6, 59)], [1.1, 1]).inside(t))
    else: ear = dict(ne=1, n=-1)[f]; [b.lay(Form("c-fur", bias=-.02, line=.34, shade=.1).shape([(x - .9, y + 1.2), (x - .2, y - 1.5, 1), (x + 1, y + 1.1)], .8, .7)) for x, y in ((m * 1.9 - .4, 52.4), (m * 3.6, 52.9))]
def figure(face, anim, k):
    q = Beast(face, 1.); {"idle": lambda: sit(q, k), "sleep": lambda: sleep(q, k)}.get(anim, lambda: walk(q, k, anim))(); return q.b.done()
