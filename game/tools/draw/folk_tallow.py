"""Tallow, a lantern in a hat that was told to wait, and has. Knee-high iron cage on three thin iron legs under a rust-red cloak worn as if there were shoulders;
a flame with two dark hollows that look out; fifty years of wax down the front like a judge's beard. It does not hop: it proceeds."""
from folk import *
for n_, c_, k_ in (("ta-iron", "07070c 15131b 2b2830 4a464c 78716e aca08c e2d6b6", -.03), ("ta-wax", "2e1614 5e3420 97683a cda062 efd498 fdf3cc", 0.), ("ta-felt", "06060b 12111a 242330 3e3d4c 626270 93939c", -.02), ("ta-cloak", "12070c 2c0f18 521c24 82342e b05a42 d8906a", -.02), ("ta-band", "1a0a0c 451a18 7c3020 b0502c da7e48 f4b482", 0.), ("ta-brass", "1c1410 4a3420 86602c c0923c ecc668 fdf0b0", .03)): stuff(n_, c_, k_)
zone("ta-flame", "4a1a14", "8e3316", "b84a1a", "d8701f", "f09634", "fab64a", "fdd06c", "feeaa0", "fffbe2"); mat("ta-flame", "ta-flame", 0.)
Z = .64                                                 # knee-high: the drawing below is laid out large and set down small, the pen stays the same
_z = lambda pts: [(a[0] * Z, 60 - (60 - a[1]) * Z, *a[2:]) for a in pts]
class Small(Form):
    def shape(s, pts, full=3., puff=.85, soft=1.): return Form.shape(s, _z(pts), full * Z, puff, soft)
    def tube(s, pts, r, puff=.95, n=8): return Form.tube(s, _z(pts), [max(.36, q * Z) for q in r], puff, n)
    def fold(s, pts, w, d, taper=1): return Form.fold(s, _z(pts), max(.4, w * Z), d * (Z + .1), taper)
def figure(face, anim, k):
    b = Board(); walk = anim == "walk"; t = k * 2 * np.pi / MOVES[anim][0]; bob = [0, -.5, -.3, 0, -.5, -.3][k] if walk else -.25 * (1 - cos(t)); w = (.5 * sin(t) if walk else .22 * sin(t)); air = {"walk": 1.}.get(anim, .15) + .15 * sin(t)
    tx, ty = dict(s=(0, 1), se=(.72, .8), e=(1, 0), ne=(.72, -.8), n=(0, -1))[face]; mirror = {"s": 0, "se": .72, "e": 1, "ne": .72, "n": 0}[face]; T = -air * 1.7 * mirror; Y = lambda y: 60 + (y - 60) + bob; X = .5 * mirror * walk
    F = lambda m, **q: Small("ta-" + m, **q); P = lambda *q: [(x_ + X + w * max(0, (50 - y_)) / 26, Y(y_), *r_) for x_, y_, *r_ in q]
    # three thin legs, stepping by turns
    A = [(-3.4, .9), (3.2, .8), (.4, -1.6)] if face in ("s", "n") else [(-3.2, .5), (2.8, 1.1), (.8, -1.5)]
    for i, (x, d) in sorted(enumerate(A), key=lambda q: q[1][1]):
        q = (k + 2 * i) % 6 if walk else 1; f = [2.6, 1.3, 0, -1.3, -2.4, .4][q] if walk else 0; h = [0, 0, 0, 0, 1., 1.3][q] if walk else 0; fx, fy = x + f * tx, 60.4 + d + f * ty * .42 - h
        b.lay(F("iron", bias=-.08 if d < 0 else 0).tube([(x * .72, Y(51)), (x * .95 + f * tx * .3, 56 + bob), (fx, fy - .8)], [.62, .5, .5])); b.lay(F("iron", bias=-.05 if d < 0 else .04).tube([(fx - .5, fy - .3), (fx + .3 + .9 * mirror, fy)], [.75, .55]))
    # the cloak falls from the cage's foot like a coat from shoulders
    c = F("cloak", shade=.2); R = 8.6
    if face == "s": c.shape(P((-4.6, 41, 1), (4.6, 41, 1), (7.2, 43.4), (8.2, 49), (8.8 + w, 57.4, 1), (4.4 + w, 58.6), (0 + w, 58.2), (-4.4 + w, 58.6), (-8.8 + w, 57.4, 1), (-8.2, 49), (-7.2, 43.4)), 6.4, .85)
    elif face == "n": c.shape(P((-4.6, 40.6, 1), (4.6, 40.6, 1), (7.2, 43.2), (8.2, 49), (9 + w, 57.4, 1), (4.4 + w, 58.8), (0 + w, 58.4), (-4.4 + w, 58.8), (-9 + w, 57.4, 1), (-8.2, 49), (-7.2, 43.2)), 6.4, .85)
    else: c.shape(P((-4.4, 41, 1), (4.4, 41, 1), (6.6, 43.8), (7, 50), (7 + T * .1, 57.4, 1), (2.6, 58.6), (-2.6 + T * .5, 58.4), (-8.6 + T, 57.6, 1), (-8 + T * .5, 50), (-6.8, 43.6)), 6, .85)
    c.slope(-.05, -.045, (0, 49))
    for x, d in ((-.7, .7), (-.38, -.95), (-.05, .6), (.3, -.9), (.66, .5)): c.fold(P((x * 5, 42), (x * 8, 49), (x * 9.4 + (T * .6 if x < 0 else 0), 58.8)), .8, d, 0)
    if face in ("s", "se", "e"): x = dict(s=0, se=2.6, e=4.6)[face]; c.fold(P((x, 42), (x + .3, 58.8)), .4, -1.1, 0)
    b.lay(c); lin = F("cloak", bias=-.02, line=.34, shade=.14).shape(P((-5.4, 40.8), (0, 42.2 if face != "n" else 41.2), (5.4, 40.8), (7.2, 43.2), (5.4, 45.6), (0, 46.8), (-5.4, 45.6), (-7.2, 43.2)), 2, .8).fold(P((-5.6, 43.4), (0, 44.9), (5.6, 43.4)), .5, -.45, 0); b.lay(lin)
    if face in ("s", "se"):                               # the ring brooch, on its own left
        x, y = _z(P((4.4 if face == "s" else 5.4, 46)))[0]; b.dab(x, y - .8, "ab.\na.c\n.bc", dict(a=("ta-brass", 8), b=("ta-brass", 6), c=("ta-brass", 4)))
    # the cage: foot, glass with its fire, four posts, crown
    b.lay(F("iron").shape(P((-5, 39.4, 1), (5, 39.4, 1), (5.7, 41), (4.8, 42, 1), (-4.8, 42, 1), (-5.7, 41)), 1.4))
    g0, g1 = 27.4, 39.6; fl = F("flame", line=0, shade=0).shape(P((-4.3, g0, 1), (4.3, g0, 1), (4.7, g1, 1), (-4.7, g1, 1)), 1, .2); b.lay(fl); on = fl.on & (b.part == b.n)
    cx, cy = px(*_z(P((0, 34.6)))[0]); fx = .5 * sin(t * 2 + 1) + .4 * mirror; dx = np.abs(XX - cx - fx); r = np.hypot(dx, (YY - cy) / 1.3); r = r + .8 * (YY < cy - 4) * np.abs(np.sin((XX - cx) * 1.1 + t))
    lv = np.digitize(-r, [-7.4, -6.3, -5.3, -4.3, -3.3, -2.2, -1.2]) + 1; lv = np.clip(lv + (anim == "talk" and k == 1), 1, 8); b.fix[on] = lv[on]
    if face != "n" and face != "ne":                       # two hollows, an ember in each, and never a mouth
        e = dict(o=("ta-flame", 0), x=("ta-flame", 3)); y = _z(P((0, 31.6 - .3 * (anim == "talk"))))[0][1]; shut = anim == "idle" and k == 3; x0 = _z(P((0, 32)))[0][0]
        rows = dict(s="ooo..ooo\noxo..oxo\n.o....o.", se="..ooo.oo\n..oxo.ox\n...o...o", e=".....oo\n....oox\n.....o.")[face]
        if shut: rows = dict(s="........\nooo..ooo\n........", se="........\n..ooo.oo\n........", e=".......\n....ooo\n.......")[face]
        b.dab(x0, y, rows, e)
    for x, o in ((-4.6, 0), (4.6, 1)) + (((-1.4, 2),) if face in ("ne",) else ((.0, 2),) if face == "n" else ((-1.8, 2),) if face == "se" and 0 else ()): b.lay(F("iron", line=.2, shade=0, bias=-.05 * (o == 1)).tube(P((x * .94, 26.8), (x * 1.04, 40)), [.5, .52]))
    # the beard of wax
    W_ = dict(s=((-3.6, 40, 44), (-2.1, 39, 48.6), (-.5, 38.6, 46.6), (1.1, 38.8, 51), (2.6, 39.2, 45.8), (3.8, 40, 47.6)), se=((-1.4, 39.6, 44.4), (.2, 39, 48.6), (1.8, 38.8, 46.4), (3.2, 39, 50.4), (4.6, 39.8, 45.4)), e=((2.6, 39.4, 45), (3.9, 39, 49.4), (5.1, 39.8, 46.2)), ne=((4.4, 39.8, 45.6),), n=())[face]
    if W_: b.lay(F("wax", line=.3).shape(P((W_[0][0] - 1, 38.2), (W_[len(W_) // 2][0], 37.4), (W_[-1][0] + .9, 38.2), (W_[-1][0] + .9, 41.6), (W_[len(W_) // 2][0], 42.4), (W_[0][0] - .9, 41.6)), 1.4))
    for i, (x, y0, y1) in enumerate(W_): b.lay(F("wax", line=.3, shade=.12, bias=.03 * (-1) ** i).tube(P((x, y0), (x + .1, (y0 + y1) / 2), (x, y1)), [1.05, .85, .5]))
    # the hat, with the carrying ring standing up through it
    b.lay(F("iron").tube(P((-3, 20.4), (-3.1, 14.6), (0, 11.8), (3.1, 14.6), (3, 20.4)), [.5] * 5)); e = dict(s=0, se=.4, e=.7, ne=.3, n=0)[face]
    b.lay(F("iron").shape(P((-4.9, 25.4, 1), (4.9, 25.4, 1), (5.4, 27.4, 1), (-5.4, 27.4, 1)), 1))
    b.lay(F("felt", line=.5, shade=.26).shape(P((-9.4 + e, 25), (-5.4, 22.8), (0 + e, 22.4), (5.6, 22.6), (9.8 + e, 23.8), (9 + e, 25.8), (4.6 + e, 26.8), (0 + e, 27.1), (-4.8 + e, 27.1), (-8.6 + e, 26.4)), 1.8, .6).fold(P((-8 + e, 25.4), (0 + e, 26.2), (8.6 + e, 24.8)), .4, .35, 0))
    c = F("felt", line=.4, shade=.2).shape(P((-5 + e, 24.4, 1), (-4.7, 20.6), (-3.9, 17.6), (-1.8, 16.4), (.4, 17.5), (2.6, 16.2), (4.2, 17.8), (4.9, 21), (5 + e, 24, 1), (0 + e, 25.2)), 3.6, .9).fold(P((-1.6, 17), (.2, 18.6), (.8, 21)), .7, -.8).fold(P((-3.4, 18), (-3.8, 22)), .6, .4); b.lay(c)
    b.lay(F("band", line=.3, shade=.1).tube(P((-4.8 + e, 23.2), (0 + e, 24.4), (4.9 + e, 22.9)), [.72, .8, .72])); return b.done()
