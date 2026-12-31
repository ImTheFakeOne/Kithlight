"""The people: each one's own clothes, head and gear, facing by facing, over the shared body."""
from body import *
BASE = dict(
 coat="0a0e20 121935 1a274b 243a68 345587 4f78a6 83a8c8", leather="170e1a 2a1a24 412830 613c34 875539 b07a4a dcae70", metal="12131f 252a3c 3d4558 5d6a7e 8593a3 b8c6cc f4faf4",
 skin="2e1722 6a3a38 965843 c18560 e2ad80 f7d5a8", hair="1b0f1a 2f1c24 4a2c2c 6d4332 97623e c08d54", brass="2c1822 603a26 996629 d6a23e fbe290",
 cloth="16111c 262029 3d343a 594c4c 786859", boot="140e18 231a24 3a2a2e 573d36 7b5842 aa8560", scarf="230c1c 4c1a28 7c2a2e ae4434 da7646", glow="4c1c1e d8642a ffbe48 fff4b4",
 lining="120d18 1e1824 302833 473c43 62544f 85765f", linen="2a2230 5c5260 8f8580 c2b69c ece2c0", wood="1a1018 38242a 5f3d32 8c6040", rug="1e0b16 431623 6b242a 96432f c58a50")
def pal(**k): return colours({**BASE, **k})

# ---- a long coat, shared: torso, skirt panels and the dark inside of its back -------------------------------------------------
def torso(face, y, sh, wa):
    """The body of a coat from collar to belt. y moves it, sh and wa are the half widths of shoulder and waist."""
    l = Layer(); c = CX; P = lambda *a: [(c + p[0], y + p[1]) for p in a]
    if face in "sn":
        l.poly("c", *P((-3, 24), (3, 24), (sh - 2, 26), (sh, 29), (sh - 1, 32), (wa, 38), (-wa, 38), (1 - sh, 32), (-sh, 29), (2 - sh, 26)))
        l.fold("d", *P((-3, 24), (2 - sh, 26), (-sh, 29), (-sh + 2, 32), (-2, 32))); l.line("e", *P((2 - sh, 26), (-4, 24)))
        l.fold("b", *P((4, 27), (sh, 28), (sh - 1, 32), (wa, 38), (2, 38), (4, 33))); l.fold("a", *P((sh - 2, 31), (sh, 31), (wa, 38), (wa - 1, 38)))
    elif face in ("se", "ne"):
        l.poly("c", *P((-4, 24), (3, 24), (sh - 3, 26), (sh - 1, 30), (sh - 2, 33), (wa, 38), (-wa + 1, 38), (2 - sh, 32), (1 - sh, 28), (3 - sh, 26)))
        l.fold("d", *P((-4, 24), (3 - sh, 26), (1 - sh, 29), (-3, 33), (0, 27))); l.line("e", *P((3 - sh, 26), (-4, 24)))
        l.fold("b", *P((4, 28), (sh, 28), (sh - 1, 33), (wa, 38), (1, 38), (3, 33)))
    else:
        l.poly("c", *P((-3, 24), (2, 24), (5, 27), (6, 31), (5, 38), (-4, 38), (-6, 33), (-6, 28), (-5, 25)))
        l.fold("d", *P((-4, 24), (0, 25), (-2, 31), (-6, 31), (-6, 27))); l.fold("b", *P((3, 31), (6, 31), (5, 38), (0, 38)))
    return l
def skirt(face, p, y, wa, hem, flare, open_=1, split=37):
    """The coat below the belt: (inside, outside) layers. Panels follow the legs and the air; hems are cut straight, corners stay sharp."""
    a, b = Layer(), Layer(); c = CX; k0 = min(1, (hem - 36) / 15); w, t = p.sway * k0, p.trail * k0; L, R = p.legs[1], p.legs[-1]; ph = (L[0] - R[0]) / 2 * k0 if p.walk else 0
    P = lambda *q: [(c + u, y + v) for u, v in q]; x = wa + flare
    if face == "s":
        r, q = max(0, -ph) * .3, max(0, ph) * .3; o = open_ + 2; u = w * .4
        a.poly("J", *P((-wa, 37), (wa, 37), (wa + 2, hem - 3), (-wa - 2, hem - 3))).fold("K", *P((-wa, 37), (-2, 37), (-4, hem - 3), (-wa - 2, hem - 3)))
        b.poly("c", *P((-wa, 36), (-open_, 36), (-open_ - 1, 42), (-o - 1 + u, hem + 1 + r), (-x + u, hem - 1 + r), (-wa - 1, 42)))
        b.fold("d", *P((-wa, 36), (-wa + 2, 36), (-wa + 1, 43), (-x + 3 + u, hem + 3), (-x + u - 1, hem + 2), (-wa - 2, 42))); b.line("e", *P((-wa, 38), (-wa - 1, 42), (-x + 1 + u, hem - 4)))
        b.fold("b", *P((-open_ - 1, 38), (-open_, 38), (-o + u, hem + 3), (-o - 2 + u, hem + 3))); b.line("a", *P((-4, 42), (-o - 3 + u, hem + r)))
        b.poly("b", *P((open_, 36), (wa, 36), (wa + 1, 42), (x + u, hem - 1 + q), (o + 1 + u, hem + 1 + q), (open_ + 1, 42)))
        b.fold("c", *P((open_, 36), (open_ + 1, 36), (o + 3 + u, hem + 3), (o + u, hem + 3))); b.fold("a", *P((wa, 38), (wa + 2, 42), (x + 1 + u, hem + 2), (x - 2 + u, hem + 2), (wa - 1, 43)))
        if split > 37: b.poly("c", *P((-2, 36), (2, 36), (2 + u * .5, split), (0, split - 1), (-3 + u * .5, split))).line("a", *P((1, 36), (1 + u * .5, split))).line("b", *P((-1, 37), (-2, split))).line("b", *P((2, 37), (2 + u * .5, split)))
    elif face == "n":
        u = w * .5; b.poly("c", *P((-wa, 36), (wa, 36), (wa + 1, 42), (x + u, hem - 1), (1 + u, hem + 1), (u, 44), (-1 + u, hem + 1), (-x + u, hem - 1), (-wa - 1, 42)))
        b.fold("d", *P((-wa, 36), (-wa + 2, 36), (-wa + 1, 43), (-x + 3 + u, hem + 2), (-x - 1 + u, hem + 2), (-wa - 2, 42))); b.line("e", *P((-wa, 38), (-wa - 1, 42), (-x + 1 + u, hem - 4)))
        b.fold("b", *P((0, 37), (2, 37), (3 + u, hem + 2), (u, hem + 2))); b.fold("b", *P((wa - 2, 37), (wa, 37), (x + 1 + u, hem + 2), (x - 4 + u, hem + 2), (wa - 2, 44)))
        b.line("a", *P((-3, 41), (-5 + u, hem + 1))); b.fold("a", *P((wa, 38), (wa + 2, 42), (x + 1 + u, hem + 2), (x - 1 + u, hem + 2), (wa, 44)))
    elif face == "e":
        z = abs(ph) if p.walk else 0; f = 5 + z * .5; k = -5 - flare * .6 - z * .5 - t * .7
        a.poly("J", *P((-3, 37), (5, 37), (f + 1, hem - 4), (k + 4, hem - 2))).fold("K", *P((0, 37), (5, 37), (f + 1, hem - 4), (1, hem - 4)))
        b.poly("c", *P((-4, 36), (3, 36), (4, 41), (3 + z * .2, hem + 1), (k, hem - t * .3), (-6, 42)))
        b.fold("d", *P((-4, 36), (-2, 36), (-3, 43), (k + 3, hem + 2), (k - 1, hem + 1), (-7, 42))); b.line("e", *P((-5, 39), (-6, 42), (k + 1, hem - 4)))
        b.fold("b", *P((2, 37), (4, 37), (5, 41), (3 + z * .2, hem + 2), (0, hem + 2), (2, 43))); b.line("a", *P((-1, 40), (-3 - z * .2, hem + 1)))
    elif face == "se":
        z = abs(ph) if p.walk else 0; r, q = max(0, -ph) * .3, max(0, ph) * .3; k = -x - z * .3 - t * .4
        a.poly("J", *P((-4, 37), (wa, 37), (wa + 2, hem - 3), (-wa - 1, hem - 3))).fold("K", *P((0, 37), (4, 37), (5, hem - 3), (-1, hem - 3)))
        b.poly("c", *P((1 - wa, 36), (2, 36), (2, 42), (0 + r, hem + 1 + r), (k, hem - 1), (-wa, 42)))
        b.fold("d", *P((1 - wa, 36), (-wa + 3, 36), (-wa + 2, 43), (k + 3, hem + 1), (k - 1, hem + 1), (-wa - 1, 42))); b.line("e", *P((1 - wa, 38), (-wa, 42), (k + 1, hem - 4)))
        b.fold("b", *P((0, 37), (2, 37), (3, 42), (r + 1, hem + 3), (-3 + r, hem + 3), (0, 43))); b.line("a", *P((-3, 40), (-5, hem)))
        b.poly("b", *P((4, 36), (wa, 36), (wa + 1, 42), (wa + flare * .6 + q, hem - 2), (5 + q, hem - 1), (4, 42))); b.fold("a", *P((wa, 37), (wa + 2, 42), (wa + flare + q, hem - 1), (wa - 1 + q, hem - 1), (wa - 1, 43)))
    else:
        z = abs(ph) if p.walk else 0; k = -x - z * .3 - t * .4; q = z * .25
        b.poly("c", *P((1 - wa, 36), (wa, 36), (wa + 1, 42), (wa + flare * .7 + q, hem - 2), (0, hem), (-1, 45), (-2, hem + 1), (k, hem), (-wa, 42)))
        b.fold("d", *P((1 - wa, 36), (-wa + 3, 36), (-wa + 2, 43), (k + 4, hem + 2), (k - 1, hem + 2), (-wa - 1, 42))); b.line("e", *P((1 - wa, 38), (-wa, 42), (k + 1, hem - 4)))
        b.fold("b", *P((3, 37), (wa, 37), (wa + flare + q, hem), (1, hem + 1), (3, 44))); b.line("a", *P((-1, 40), (-1, hem - 2))); b.line("a", *P((-4, 42), (-6 - z * .3, hem))); b.fold("a", *P((wa, 37), (wa + 2, 42), (wa + flare + q, hem), (wa - 1 + q, hem), (wa - 1, 44)))
    return a, b
def belt(face, y, wa, buckle=True):
    l = Layer(); x0, x1 = {"s": (-wa, wa), "n": (-wa, wa), "se": (1 - wa, wa), "ne": (1 - wa, wa), "e": (-4, 5)}[face]
    for i, c in enumerate("ihg"): l.line(c, (CX + x0, y + 35 + i), (CX + x1, y + 35 + i), inside=False)
    l.line("j", (CX + x0, y + 35), (CX + x0 + 3, y + 35)); 
    if buckle and face != "n" and face != "ne": bx = {"s": -1, "se": 2, "e": 3}[face]; l.map(CX + bx, y + 35, "898\n9.7\n876" if face != "e" else "98\n9.\n87")
    return l

# ---- the Keeper ------------------------------------------------------------------------------------------------------------
KEEPER_HEAD = {
"s": (-5, """
...33332...
..3454432..
.345543321.
.2444332221
2343t33t211
23uvvvuts21
.uvvvvvuts.
.t11vv11ts.
.uu1wv1uts.
.uvvwvtuts.
..uvutsut..
..tussstt..
...uvuts..."""),
"se": (-5, """
...33332....
..3455432...
.345544332..
.34443333211
23433223uts1
2332t2uvvvu.
232tu2vvvvu.
.22us11vv11.
.12tsuu1wv1.
..1tsuvvvvwt
...stuuvvts.
...sstuvss..
....sstuvt.."""),
"e": (-6, """
...33332....
..3455433...
.345544332..
.34443333211
234433332uv.
233332t3uvv.
23323tu2vvv.
.2221usuv11.
.1221stuvv1.
..11stuuvvvu
...1stuuvvt.
....sstuvss.
....sstuuvt."""),
"ne": (-5, """
...33332....
..3455433...
.345544332..
.34444333321
234443333221
2343333222u.
2333332su2v.
1233322tus1.
.122322suttu
.112222stut.
..11221sstt.
...1111sss..
....ssst...."""),
"n": (-5, """
...33332...
..3455432..
.345544332.
.3444433321
23444333221
23443333221
t2333332211
s233332221s
.223232211.
.112222111.
..1121111..
..stt1sss..
...suttss..""")}
def head(b, face, H, y, x=0):
    dx, rows = H[face]; b.lay(Layer().map(CX + dx + x, y + 11, rows))
def neck(b, face, y):
    x = {"s": -2, "se": -2, "e": -3, "ne": -2, "n": -2}[face]; b.lay(Layer().map(CX + x, y + 22, "ttuss\nttuss\nsttss"), line=False)
def lantern(x, y, lit=1):
    """An iron cage lamp on its bail: a tool with a job, not a toy."""
    return Layer().map(x - 4, y, """
...qnn...
..q...m..
..n...m..
...qpn...
..qponm..
.oponmmm.
..nZYnX..
.nZZZnYm.
.nZZYnYm.
.nYZYnXm.
.nYYXnXm.
.oponmmm.
..onnmm..""")
def pauldron(face, x, y):
    """A domed cop over two lames with a leather edge: flat planes, one glint, dark gaps."""
    M = {"s": """
......op...
....pqrqo..
..opqqppon.
.oqqpppoon.
.pqppooonn.
opppoonnnm.
nnmmmmmnnm.
oqpponnnm..
nnmmmmnm...
.oponnm....""", "se": """
....oppo...
..opqrqpo..
.opqqqppon.
.oqqpppoonm
opppppoonnm
.nnmmmmmnm.
oqqpponnnm.
.nmmmmmmn..
..oppoonm..""", "e": """
...oppo...
..pqrqpo..
.opqqppon.
.oqppppoom
.opppoonnm
.nmmmmmmnm
.oqpponnm.
.nmmmmmmn.
..oppoonm.""", "ne": """
...oppo...
..opqqppo..
.opqrqppon.
.oppppppoom
.nopppoonnm
..nmmmmmmnm
..oqpppoonm
...nmmmmnm.
....oppoom.""", "n": """
..oppo.....
.opqqppo...
.opqqpppon.
.nopppppoon
..nooppoonm
..nmmmmmmnnm
...oqppoonm
....nmmmmnm
.....oppom."""}[face]
    return Layer().map(x, y, M)
def halfcloak(face, p, y):
    """A weathered half cloak from the armoured shoulder down the back: deep folds, a torn hem."""
    l = Layer(); w, t = p.sway, p.trail; P = lambda *q: [(CX + u, y + v) for u, v in q]
    if face == "n":
        l.poly("L", *P((-6, 24), (5, 24), (10, 27), (11, 34), (11 + w * .5, 46), (9 + w, 51), (7 + w, 48), (5 + w, 52), (2 + w, 48), (0 + w * .5, 49), (-2, 43), (-6, 34), (-9, 28)))
        l.fold("Q", *P((-6, 24), (-2, 24), (1, 33), (2 + w, 50), (-1 + w, 50), (-3, 42), (-9, 29))); l.line("V", *P((-6, 25), (-4, 30), (-1, 38)))
        l.fold("K", *P((2, 27), (4, 27), (6 + w, 52), (3 + w, 52))); l.fold("K", *P((8, 27), (11, 28), (13, 46), (10 + w, 53), (7 + w, 50), (8, 38))); l.line("J", *P((3, 29), (5 + w * .8, 49))); l.line("J", *P((9, 34), (9 + w * .8, 49))); l.line("Q", *P((6, 28), (7 + w * .6, 46)))
        l.line("V", *P((-6, 24), (-1, 26), (4, 26)))
    elif face == "ne":
        T = t * .6; l.poly("L", *P((-6, 24), (4, 24), (6, 29), (6 + w * .2, 40), (4 + w * .4 - T, 48), (2 - T, 46), (0 - T, 50), (-3 - T, 47), (-5 - T, 50), (-8 - T, 46), (-9, 38), (-8, 28)))
        l.fold("Q", *P((-6, 24), (-3, 24), (-3, 34), (-5 - T, 51), (-9 - T, 50), (-10, 38), (-8, 28))); l.line("V", *P((-6, 26), (-7, 32), (-7 - T, 44)))
        l.fold("K", *P((-1, 27), (1, 27), (1 - T, 50), (-2 - T, 50))); l.fold("K", *P((4, 27), (6, 28), (7, 40), (4 - T, 49), (3 - T, 47), (4, 38))); l.line("J", *P((0, 29), (0 - T, 48))); l.line("J", *P((-4, 34), (-5 - T, 48))); l.line("Q", *P((3, 28), (2 - T, 44)))
    elif face == "e":
        T = t; l.poly("L", *P((-5, 24), (1, 25), (1, 32), (-2, 40), (-4 - T * .6, 48), (-6 - T, 46), (-8 - T, 49), (-10 - T, 46), (-9 - T * .5, 38), (-7, 30)))
        l.fold("Q", *P((-5, 24), (-3, 25), (-5, 34), (-8 - T, 50), (-11 - T, 48), (-10 - T * .5, 38), (-8, 30))); l.line("V", *P((-6, 28), (-7, 33), (-9 - T * .8, 44))); l.fold("K", *P((-1, 28), (1, 28), (0, 36), (-3 - T * .6, 50), (-5 - T * .7, 49), (-3, 38))); l.line("J", *P((-4, 32), (-6 - T * .8, 46)))
    elif face == "se": T = t * .7; l.poly("K", *P((-8, 27), (-3, 27), (-4, 44), (-7 - T, 50), (-9 - T, 47), (-11 - T, 49), (-10, 36))).fold("L", *P((-9, 28), (-8, 30), (-9 - T * .8, 49), (-12 - T, 50), (-11, 36)))
    else: u = w * .5; l.poly("K", *P((-9, 28), (0, 28), (-3, 44), (-7 + u, 50), (-9 + u, 47), (-11 + u, 49), (-11, 36))).fold("L", *P((-9, 28), (-8, 32), (-9 + u, 49), (-12 + u, 50), (-12, 36)))
    return l
def keeper(face, p):
    b = Board(); y = p.bob + TOP; br = p.breath; sh, wa, hem = 9, 6, 51; inner, outer = skirt(face, p, y, wa, hem, 3)
    T = torso(face, y, sh, wa); c = CX
    if face == "s":   # leather jerkin in the open front, strap across, high collar
        T.poly("i", (c - 2, y + 25), (c + 2, y + 25), (c + 2, y + 37), (c - 3, y + 37), (c - 3, y + 30)); T.line("j", (c - 2, y + 27), (c - 2, y + 35)); T.line("h", (c + 2, y + 26), (c + 2, y + 36)); T.line("e", (c - 4, y + 25), (c - 4, y + 35)); T.line("a", (c + 3, y + 26), (c + 3, y + 36))
        for k in (28, 31, 34): T.line("g", (c - 1, y + k), (c + 1, y + k))
    if face == "se":
        T.poly("i", (c + 2, y + 25), (c + 4, y + 25), (c + 5, y + 31), (c + 5, y + 37), (c + 2, y + 37)); T.line("j", (c + 3, y + 27), (c + 3, y + 35)); T.line("e", (c + 1, y + 25), (c + 1, y + 36)); T.line("a", (c + 6, y + 27), (c + 6, y + 36))
        for k in (28, 31, 34): T.line("g", (c + 3, y + k), (c + 5, y + k))
    if face == "e": T.line("e", (c + 3, y + 27), (c + 3, y + 37)); T.line("i", (c + 5, y + 27), (c + 6, y + 31), (c + 5, y + 37)); T.line("h", (c + 4, y + 30), (c + 4, y + 37))
    if face == "n": T.line("a", (c, y + 27), (c, y + 36))
    collar = {"s": (-5, 21, "e.......b\ndd.....bb\nddd...bba\n.ddc.cba."), "se": (-5, 21, "dd......b\nddc....bb\ndddc..cba\n.ddccbba."), "e": (-5, 21, "dd.....\nddcb..b\ndddccbb\n.dccbb."), "ne": (-5, 21, "ddccb..b\ndddccbbb\ndddccbba\n.dccbba."), "n": (-5, 21, ".ddccccbb.\n.dddccbbb.\ndddccccbba\n.ddcccbba.")}[face]
    def near(side, **k):
        if side == 1 and not p.walk and face in ("e", "se"): k["to"] = (7, 9, 21)
        return arm(b, face, p, side, **k)
    def lamp(Q): b.lay(lantern(Q[0] + (p.sway * .5 if p.walk else 0), Q[1] + 2))
    pouch = {"s": (4, 37), "se": (-6, 37), "e": (-5, 37), "ne": (4, 37), "n": (-6, 37)}[face]
    def top(cloak=False):
        b.lay(T); b.lay(belt(face, y, wa)); b.lay(Layer().map(c + pouch[0], y + pouch[1], ".iii.\nijjih\nhhghg\nijihg\n.hhg.") if face != "e" else Layer().map(c - 3, y + 37, "iijh\nhhgg\nijhg\n.hg."))
        if cloak: b.lay(halfcloak(face, p, y - br * 0))
        neck(b, face, y); b.lay(Layer().map(c + collar[0], y + collar[1], collar[2]))
    if face == "s":
        b.lay(halfcloak(face, p, y)); b.lay(inner)
        for s in sorted((1, -1), key=lambda s: p.legs[s][0]): leg(b, face, p, s)
        b.lay(outer); top(); near(-1); b.lay(pauldron(face, c - 14, y + 23 - br)); Q = near(1); lamp(Q); head(b, face, KEEPER_HEAD, y - br)
    elif face == "se":
        b.lay(halfcloak(face, p, y)); Q = near(1, tones="abc"); lamp(Q); b.lay(inner); leg(b, face, p, 1); leg(b, face, p, -1); b.lay(outer); top(); near(-1); b.lay(pauldron(face, c - 12, y + 24 - br)); head(b, face, KEEPER_HEAD, y - br, 1)
    elif face == "e":
        Q = near(1, tones="abc"); lamp(Q); b.lay(inner); leg(b, face, p, 1); leg(b, face, p, -1); b.lay(outer); top(True); near(-1); b.lay(pauldron(face, c - 7, y + 24 - br)); head(b, face, KEEPER_HEAD, y - br, 1)
    elif face == "ne":
        Q = near(1, tones="abc"); lamp(Q); leg(b, face, p, 1); leg(b, face, p, -1); b.lay(outer); top(True); near(-1); b.lay(pauldron(face, c + 0, y + 24 - br)); head(b, face, KEEPER_HEAD, y - br, 1)
    else:
        for s in sorted((1, -1), key=lambda s: -p.legs[s][0]): leg(b, face, p, s)
        Q = near(1); lamp(Q); near(-1); b.lay(outer); top(True); b.lay(pauldron(face, c + 4, y + 24 - br)); head(b, face, KEEPER_HEAD, y - br)
    return b.done()

# ---- Corin, who keeps the lamps of the watch: greatcoat, shoulder cape, peaked cap, the long pole ---------------------------------
CORIN_HEAD = {
"s": (-6, """
...dddccbb...
.eeddccccbba.
eddddcccccbba
.cdccccbbbba.
..789988776..
.ghjkkjihggg.
..1ssttsss1..
..211uu11t1..
..2t1vt1tt1..
..2tuvttst1..
..13tuutt31..
...343343 2..
...4454432...
....34432....
.....33......""".replace("343 2", "33432")),
"se": (-6, """
...dddccbb...
.eedddccccbb.
eddddccccccba
.cdcccccbbba.
..7789998876.
..11ghjkkjihg
..112sststss.
..1ts2u11u11.
..12tsuuvvtu.
...1stuuvvuu.
...123tuuutt.
....3343 343.
....4454 443.
.....445 432.
......3332...""".replace("43 3","433").replace("54 4","554").replace("45 4","455")),
"e": (-7, """
...dddccbb...
.eedddccccb..
eddddccccccb.
.cdcccccbbba.
..7789998887.
..111gghjkkjih
..11122sstss..
..112ts2tu11..
..1122stuv1u..
...112stuuvvu.
...1123tuuuu..
.....34434 33.
.....34454 43.
......3445 43.
.......3333..""".replace("34 3","343").replace("54 4","544").replace("45 4","454")),
"ne": (-6, """
...dddccbb...
.eedddccccbb.
eddddcccccbba
.cdcccccbbbba
..7899988877.
..11221111ghi
..1222211ts1.
..1222211stu.
..1122111stu.
...11221113u.
...s1111s343.
....ssttss33.
....ssttts...
....ssttss..."""),
"n": (-6, """
...dddccbb...
.eeddccccbba.
eddddcccccbba
.cdcccccbbbba
..7899988776.
..1122211111.
..1122221111.
.t1222221111s
.s1122211111s
..1112211111.
...11111111..
...sstttsss..
....stttss...
....stttss...""")}
def mantle(face, p, y):
    """The watch's short cape: over both shoulders, brass at the edge."""
    l = Layer(); P = lambda *q: [(CX + u, y + v) for u, v in q]; w = p.sway * .5
    if face == "s":
        l.poly("c", *P((-4, 23), (-2, 24), (-5, 33), (-8, 34), (-12, 32), (-11, 28), (-8, 25))); l.fold("d", *P((-5, 23), (-8, 25), (-12, 30), (-12, 33), (-9, 34), (-6, 27))); l.line("e", *P((-5, 24), (-8, 26), (-11, 30)))
        l.poly("b", *P((4, 23), (2, 24), (5, 33), (8, 34), (12, 32), (11, 28), (8, 25))); l.fold("c", *P((4, 23), (2, 24), (5, 33), (6, 33), (5, 26))); l.fold("a", *P((9, 28), (12, 30), (12, 34), (9, 34)))
        l.line("8", *P((-12, 32), (-8, 34), (-5, 33), (-2, 24))); l.line("7", *P((12, 32), (8, 34), (5, 33), (2, 24)))
    elif face == "n":
        l.poly("c", *P((-4, 23), (4, 23), (9, 25), (12, 31), (11 + w, 34), (4 + w, 35), (-4 + w, 35), (-11 + w, 34), (-12, 31), (-9, 25))); l.fold("d", *P((-4, 23), (-1, 23), (-4, 35), (-12, 35), (-12, 30), (-9, 25))); l.line("e", *P((-5, 24), (-9, 27), (-11, 32)))
        l.fold("b", *P((3, 24), (9, 25), (13, 32), (12, 36), (3, 36))); l.fold("a", *P((8, 27), (12, 31), (12, 35), (9, 35))); l.line("b", *P((-3, 28), (-5, 34))); l.line("a", *P((3, 27), (4, 34)))
        l.line("8", *P((-12, 32), (-11 + w, 34), (-4 + w, 35), (1 + w, 35))); l.line("7", *P((1 + w, 35), (4 + w, 35), (11 + w, 34), (12, 32)))
    elif face == "se":
        l.poly("c", *P((-4, 23), (1, 24), (1, 33), (-4, 35), (-10, 33), (-11, 29), (-8, 25))); l.fold("d", *P((-4, 23), (-2, 24), (-5, 35), (-11, 34), (-11, 28), (-8, 25))); l.line("e", *P((-5, 24), (-8, 26), (-10, 30))); l.line("b", *P((0, 25), (0, 33))); l.line("b", *P((-3, 28), (-4, 34)))
        l.poly("b", *P((5, 24), (8, 26), (9, 31), (6, 32))); l.line("8", *P((-10, 33), (-4, 35), (1, 33), (1, 24))); l.line("7", *P((5, 24), (6, 32), (9, 31)))
    elif face == "ne":
        l.poly("c", *P((-4, 23), (4, 23), (8, 26), (10, 31), (9, 34), (2, 35), (-6, 34), (-10, 31), (-8, 25))); l.fold("d", *P((-4, 23), (-1, 23), (-4, 35), (-11, 32), (-8, 25))); l.line("e", *P((-5, 24), (-8, 27), (-9, 31))); l.fold("b", *P((3, 25), (8, 26), (11, 31), (9, 35), (2, 35))); l.fold("a", *P((7, 28), (10, 30), (10, 35), (7, 35))); l.line("b", *P((-2, 28), (-3, 34)))
        l.line("8", *P((-10, 31), (-6, 34), (1, 35))); l.line("7", *P((1, 35), (9, 34), (10, 31)))
    else:
        l.poly("c", *P((-4, 23), (2, 24), (5, 28), (6, 33), (1, 35), (-6, 34), (-8, 30), (-6, 25))); l.fold("d", *P((-4, 23), (0, 24), (-2, 35), (-7, 35), (-8, 30), (-6, 25))); l.line("e", *P((-4, 24), (-6, 27), (-7, 31))); l.fold("b", *P((2, 25), (5, 28), (7, 34), (2, 35), (2, 30))); l.line("b", *P((-2, 28), (-3, 34)))
        l.line("8", *P((-8, 31), (-6, 34), (1, 35))); l.line("7", *P((1, 35), (6, 33)))
    return l
def pole(x, top, foot):
    """A lamplighter's pole: ash wood, iron shod, a hooked iron head with the lit wick in its cage."""
    l = Layer(); l.line("y", (x, top + 9), (x, foot), inside=False).line("z", (x - 1, top + 9), (x - 1, foot - 4), inside=False)
    for k in (18, 19, 30, 31): l.line("8" if k in (18, 30) else "6", (x - 1, top + k), (x, top + k), inside=False)
    l.map(x - 1, foot - 3, "pn\nqn\npm\n.n"); return l.map(x - 4, top, """
...qpnm..
..qn..nm.
..p..Y.n.
.op.YZY..
.on.YZYX.
.on.qpnm.
..opqpn..
...pqn...
...onm...
...qpn...""")
def corin(face, p):
    b = Board(); y = p.bob + TOP; br = p.breath; c = CX; sh, wa, hem = 9, 6, 54; inner, outer = skirt(face, p, y, wa, hem, 3, 0, 45); T = torso(face, y, sh, wa)
    if face == "s":
        T.line("a", (c + 1, y + 25), (c + 1, y + 36)); T.line("e", (c - 4, y + 26), (c - 3, y + 35))
        for k in (26, 29, 32): T.map(c - 3, y + k, "98"); T.map(c + 3, y + k, "87")
    if face == "se":
        T.line("a", (c + 5, y + 25), (c + 5, y + 36))
        for k in (26, 29, 32): T.map(c + 1, y + k, "9"); T.map(c + 4, y + k, "87")
    if face == "e":
        for k in (28, 31, 34): T.map(c + 4, y + k, "8")
    S = dict(cuff="abc", grip=8, wide=2.8)
    hold = {"s": (4, 13.5, 24), "se": (3, 15.5, 24), "e": (12.5, 7, 25), "ne": (9, 10, 25), "n": (4, 13.5, 24)}[face]
    if p.walk: hold = (hold[0] + SWING[(p.k + 3) % 6] * .25, hold[1], hold[2] + 1)
    def staff():
        h = (hold[0], -hold[1], hold[2]); x, yy = at(face, *h); x0, foot = at(face, h[0], h[1], 0); up = 2 if p.walk and p.k in (1, 2, 4, 5) else 0
        b.lay(pole(round(x) + 1, round(foot) - 57 - up, round(foot) - up)); Q = arm(b, face, p, -1, to=h, hand=False, **S); b.lay(Layer().map(Q[0] - 1, Q[1] - 1, "ihh\nihg\nhgg"))
    def cuffed(side, tones="bcd"): Q = arm(b, face, p, side, tones, hand=False, **S); b.lay(Layer().map(Q[0] - 2, Q[1] - 1, "8887\n.jih\n.iih\n.hhg"))
    def top():
        b.lay(T); b.lay(belt(face, y, wa)); 
        if face == "s": b.lay(Layer().map(c - 5, y + 37, "hhg\nihg\nhgg\n.g."))
        if face == "n": T2 = Layer().map(c - 4, y + 39, "98"); T2.map(c + 3, y + 39, "87"); b.lay(T2)
        if face in ("se", "e", "ne"): b.lay(Layer().map(c - 5, y + 37, "ihhg\njihg\nhhgg"))
    def cap():
        b.lay(mantle(face, p, y)); neck(b, face, y); b.lay(Layer().map(c - 5, y + 21, {"s": "dc......bb\ndcc....bba\nddcc..bbba\n.dc8..7ba.", "se": "dc......b.\nddc....bb.\ndddcc.bbb.\n.ddcc8bba.", "e": "dc........\nddcc..b...\ndddcccbb..\n.ddcccb...", "ne": "ddcccccb..\ndddcccbbb.\ndddcccbba.\n.ddccbba..", "n": ".ddccccbb.\n.dddccbbb.\ndddccccbba\n.ddcccbba."}[face])); head(b, face, CORIN_HEAD, y - br - 1, 1 if face in ("e",) else 0)
    if face == "s":
        b.lay(inner)
        for s in sorted((1, -1), key=lambda s: p.legs[s][0]): leg(b, face, p, s)
        b.lay(outer); top(); cuffed(1); staff(); cap()
    elif face == "n":
        staff()
        for s in sorted((1, -1), key=lambda s: -p.legs[s][0]): leg(b, face, p, s)
        cuffed(1); b.lay(outer); top(); cap()
    else:
        cuffed(1, "abc"); b.lay(inner) if face != "ne" else None
        if face == "ne": staff()
        leg(b, face, p, 1); leg(b, face, p, -1); b.lay(outer); top()
        if face != "ne": staff()
        cap()
    return b.done()

# ---- Wenna Marl, who sells pans and rugs and keeps kith: pack frame, rolled rug, iron pans, a long braid ----------------------------
WENNA_HEAD = {
"s": (-5, """
...12231...
..2343432..
.234321342.
.TUTTSTTSR.
23tuuuutt31
22uvvvvut21
21t11v11t21
.1uu1v1ut1.
.2uvvvvts2.
.1tuvttst1.
..tussstt..
...tuuts...
....tts...."""),
"se": (-5, """
...12231....
..2343432...
.233432343..
.TTUUTTTSSR.
2234323tuuu.
2223322uvvv.
1222t2u11v1.
.122ttuu1v1.
.112stuvvvu.
..1.stuvvut.
....ssusst..
.....stuut..
......sst..."""),
"e": (-6, """
....12231...
...2343432..
..2334323432
.STTUUTTTSS.
1233432322uu
2223343221vv
1222333sts11
12222322tuu1
.1221221stuvv
.1112211stuuu
..111..sstss.
.......sstuu.
........stt.."""),
"ne": (-5, """
...12231....
..2343432...
.23344332 2.
.STUUTTTSSR.
122343323221
223233322221
12232233221u
122322322s1u
.12222221stu
.1122221.stt
..1112211st.
...112211...
....1221....""".replace("332 2", "33232")),
"n": (-5, """
...12231...
..2343432..
.233433232.
.TTUUTTSSR.
12234323321
22233233221
12232332221
12223232211
.122322221.
..1222211..
...12221...
...12321...
....232....""")}
SCARF = {"s": (-5, "..TTUUTSS..\n.TUUTTTTSR.\nTUTSSTTTSSR\n.RSTTTSSSR.\n..RRSSSRR.."), "se": (-5, "..TTTT..SS.\n.TUUTTTTSSR\nTUTTSSTTTSR\nRSSTTTTSSR.\n.RRSSSSRR.."), "e": (-6, ".TTT....S..\nTUUTTTTSS..\nTTTSSTTTSR.\nRSSTTTSSR..\n.RRSSSRR..."), "ne": (-5, ".TTUUTTSS..\nTUUTTTTSSR.\nTTTSSTTTSSR\nRSSTTTSSRR.\n.RRSSSRR..."), "n": (-5, "..TUUTTSS..\n.TUUTTTTSR.\nTTSSTTTTSSR\nRSTTTSSSSR.\n.RRSSSSRR..")}
PAN = "...oqp...\n.oqpoonn.\n.qonmmnm.\noqnmmmnnm\npomllmnom\noonmmnoom\n.onnnoon.\n.mnooonm.\n...mmm...".replace("l", "m")
def wenna(face, p):
    b = Board(); y = p.bob + 1 + TOP; br = p.breath; c = CX; sh, wa, hem = 8, 5, 47; inner, outer = skirt(face, p, y, wa, hem, 3); T = torso(face, y, sh, wa); P = lambda *q: [(c + u, y + v) for u, v in q]; sw = p.sway * .5; lag = [1, 0, -1, 1, 0, -1][p.k] if p.walk else 0; yp = y + lag * 0
    if face == "s":
        T.line("a", *P((0, 26), (0, 31))); T.line("e", *P((-3, 26), (-2, 31))); T.poly("i", *P((-5, 31), (5, 31), (5, 36), (-5, 36))); T.line("j", *P((-5, 31), (-5, 36))); T.line("j", *P((-5, 31), (0, 31))); T.fold("h", *P((2, 32), (5, 32), (5, 36), (2, 36)))
        for k in (32, 34): T.map(c - 1, y + k, "OgO")
    if face in ("se", "ne"): T.poly("i", *P((-5, 31), (5, 31), (5, 36), (-4, 36))); T.line("j", *P((-5, 31), (0, 31))); T.fold("h", *P((2, 32), (5, 32), (5, 36), (2, 36)))
    if face == "se": T.map(c + 2, y + 32, "OgO\n...\nOgO")
    if face == "e": T.poly("i", *P((-4, 31), (5, 31), (5, 36), (-4, 36))); T.fold("h", *P((1, 32), (5, 32), (5, 36), (1, 36))); T.line("j", *P((-4, 31), (0, 31)))
    A = dict(cuff="MNO", grip=6.8, reach=.86, wide=2.4)
    strap = {"s": (5, 5.6, 26.5), "se": (5, 6, 26.5), "e": (6, 6, 26)}.get(face)
    def right():
        k = dict(A)
        if strap: k["to"] = (strap[0], -strap[1] / .86, strap[2] - p.bob)
        arm(b, face, p, -1, **k)
    def pan(x, yy): b.lay(Layer().map(x + 3, yy - 4, "nm\nqn\npm\npm").map(x, yy, PAN))
    def rug(x0, x1, yy, slope=0, sag=1):
        l = Layer(); x0, x1 = round(x0), round(x1); q = lambda x: round(yy + (x - x0) * slope + (sag if x < x0 + 4 or x > x1 - 4 else 0))
        for x in range(x0, x1 + 1):
            u = min(x - x0, x1 - x); band = 4 <= u <= 5 or u == 7; strap = 9 <= u <= 10
            l.map(x, q(x), "\n".join("jjiihhg" if strap else "&*&&%%@" if band else "%&&%%@@" if (x - x0) * 2 < x1 - x0 else "%&%%@@@"))
        return l
    END = ".%&&%.\n%&@@&%\n&@&%@&\n&@%@&%\n%&&&@@\n.%%@@."
    if face == "s":
        b.lay(Layer().poly("h", *P((-9, 26), (9, 26), (9, 39), (-9, 39))).fold("i", *P((-9, 26), (-7, 26), (-7, 39), (-9, 39))))
        pan(c + 9 + sw, y + 32); r = rug(c - 12, c + 12, y + 18); r.map(c - 13, y + 19, ".&&\n&*&\n&%&\n&@&\n%&%\n.%%"); b.lay(r); b.lay(inner)
        for s in sorted((1, -1), key=lambda s: p.legs[s][0]): leg(b, face, p, s, .5)
        b.lay(outer); b.lay(T); b.lay(belt(face, y, wa)); b.lay(Layer().line("j", *P((-6, 25), (-5, 32)), inside=False).line("h", *P((6, 25), (5, 32)), inside=False), line=False); arm(b, face, p, 1, **A); right()
        neck(b, face, y); b.lay(Layer().map(c - 5, y + 23, SCARF[face][1])); head(b, face, WENNA_HEAD, y - br); b.lay(Layer().map(c + 3, y + 23 - br, ".232\n.343\n.232\n2331\n3432\n232.\n.343\n.232\n.331\n.88.\n.21."))
    elif face == "se":
        arm(b, face, p, 1, tones="abc", **A)
        b.lay(Layer().poly("h", *P((-13, 25), (-2, 25), (-2, 39), (-12, 39))).fold("i", *P((-13, 25), (-10, 25), (-10, 39), (-13, 39)))); r = rug(c - 14, c + 8, y + 19, -.12); r.map(c - 16, y + 18, END); b.lay(r); pan(c - 16 + sw, y + 32); b.lay(inner)
        leg(b, face, p, 1, .5); leg(b, face, p, -1, .5); b.lay(outer); b.lay(T); b.lay(belt(face, y, wa)); b.lay(Layer().line("j", *P((-5, 25), (-4, 32)), inside=False), line=False); right()
        neck(b, face, y); b.lay(Layer().map(c - 4, y + 23, SCARF[face][1])); head(b, face, WENNA_HEAD, y - br, 1); b.lay(Layer().map(c + 5, y + 25 - br, "232\n343\n232\n331\n343\n232\n.31\n.88\n.2."))
    elif face == "e":
        arm(b, face, p, 1, tones="abc", **A); b.lay(inner); leg(b, face, p, 1, .5); leg(b, face, p, -1, .5); b.lay(outer); b.lay(T); b.lay(belt(face, y, wa))
        l = Layer().poly("i", *P((-15, 26), (-5, 25), (-5, 39), (-14, 40))); l.fold("j", *P((-15, 26), (-12, 26), (-12, 40), (-15, 40))); l.fold("h", *P((-8, 26), (-5, 26), (-5, 40), (-8, 40))); l.line("g", *P((-15, 31), (-5, 30))); l.line("k", *P((-14, 26), (-9, 26))); b.lay(l)
        b.lay(Layer().map(c - 14, y + 17, "..%&&%..\n.&**&&%.\n%*&@@&%@\n&*@&%@&@\n&&@%@&%@\n%&&&&%@@\n.%%%%@@.\n..@@@@..")); pan(c - 13 + sw, y + 32); b.lay(Layer().line("j", *P((-4, 25), (0, 25), (1, 31), (-4, 34)), inside=False), line=False); right()
        neck(b, face, y); b.lay(Layer().map(c - 5, y + 23, SCARF[face][1])); head(b, face, WENNA_HEAD, y - br, 1)
    elif face == "ne":
        arm(b, face, p, 1, tones="abc", **A); leg(b, face, p, 1, .5); leg(b, face, p, -1, .5); b.lay(outer); b.lay(T); b.lay(belt(face, y, wa)); arm(b, face, p, -1, **A)
        neck(b, face, y); head(b, face, WENNA_HEAD, y - br, 1); b.lay(Layer().map(c - 4, y + 23, SCARF[face][1]))
        l = Layer().poly("i", *P((-12, 27), (3, 26), (4, 39), (-11, 41))); l.fold("j", *P((-12, 27), (-9, 27), (-8, 41), (-12, 41))); l.fold("h", *P((0, 27), (3, 26), (4, 41), (1, 41))); l.fold("h", *P((-12, 33), (4, 32), (4, 33), (-12, 34))); l.line("k", *P((-11, 28), (-3, 27))); l.line("g", *P((-7, 27), (-6, 41))); l.line("g", *P((-1, 27), (0, 40))); b.lay(l)
        r = rug(c - 13, c + 7, y + 23, .1); b.lay(r); pan(c - 9 + sw, y + 33)
    else:
        for s in sorted((1, -1), key=lambda s: -p.legs[s][0]): leg(b, face, p, s, .5)
        arm(b, face, p, 1, **A); arm(b, face, p, -1, **A); b.lay(outer); b.lay(T); neck(b, face, y); head(b, face, WENNA_HEAD, y - br); b.lay(Layer().map(c - 5, y + 23, SCARF[face][1]))
        l = Layer().poly("i", *P((-8, 26), (8, 26), (8, 40), (6, 42), (-6, 42), (-8, 40))); l.fold("j", *P((-8, 26), (-5, 26), (-5, 42), (-8, 42))); l.fold("h", *P((5, 26), (8, 26), (8, 42), (4, 42))); l.fold("h", *P((-8, 34), (8, 34), (8, 35), (-8, 35))); l.line("k", *P((-7, 28), (-7, 33))); l.line("g", *P((-4, 26), (-4, 42))); l.line("g", *P((4, 26), (4, 42))); l.map(c - 5, y + 36, "898"); l.map(c + 3, y + 36, "887"); b.lay(l)
        b.lay(rug(c - 11, c + 12, y + 25, -.04)); pan(c - 4 + sw, y + 34)
    return b.done()
CAST = {"keeper": (keeper, pal()),
 "corin": (corin, pal(coat="0b0d18 141828 1e263c 2b3753 3f5073 5f7597 91a6bd", skin="1e1018 41241f 6b3d30 935b40 b67c55 d9a578", hair="141018 25222b 3c3942 5b5860 86848a b8b6b4", cloth="0f0f18 1a1c28 292c3a 3e4250 5b5f6a", boot="0f0c14 1a171f 2a262e 413b40 5f575a 8b8280", leather="110d14 1d171e 2e252a 45373a 62504c 8a7468 b8a28e")),
 "wenna": (wenna, pal(coat="0a1618 11262a 1a3c3f 275654 3c746b 609585 97bda2", skin="26141a 583029 854c37 b0724e d39b6e efc696", hair="100a12 1b131b 2a1f29 403039 5e4950 8a7070", scarf="2a1718 5a3620 946326 cd9836 f0cd6c", cloth="1a1214 2c2022 46332f 654a3e 8a6a52"))}
