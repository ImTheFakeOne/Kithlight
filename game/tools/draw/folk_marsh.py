"""Mrs Marsh, sixty-eight, who grows beans in rows and would like you off one: tall, dry, straight as her poles. A wide linen garden hat with bean leaves in the band, a long
purple dress tied with twine, a coil of it on the shoulder, hide gloves, green boots, a trowel that points."""
from townsfolk import *
import hair as hairs
from strands import lay, Hair
from outfit_6 import rope
SEX = "f"; BODY = dict(sh=.86, ch=.80, wa=.80, hi=.94, he=.98, dep=.84, arm=.68, leg=.78, up=2.0, feet=.86, neck=.74, bust=.45)
INK = dict(skin=tones("2a161c 5e3436 a06658 d29c84 f2ccae fdeada"), hair=tones("26242c 58545c 908a8a c4beb6 ece8dc"), eyes=tones("0c1014 24363a 4c6a6a 86a49c c6dace"), main=tones("140e1c 32263e 58446a 846c94 b49cbc dccadc"), leather=tones("1a1210 443022 7c5c3a b08a58 dcbc84"))
cloth("straw", "28201a 5c4a2c 98803e ccb25e ecd88e fdf4c2"); cloth("leaf", "08140e 18341e 305c2e 578a40 90b860 cce094"); cloth("petal", "5a2030 a83c4c e07a74 f8c0a8"); mat("gum", "leaf", -.34, (.24, .96), .985); GLOVES = "leather"
DABS = dict(h=("hair", 4), H=("hair", 3), i=("eyes", 5))
FACE = dict(fs="""
...hh.....hh...
..hhhh...hhhh..
...-==.+.==-...
..kkkk...kkkk..
.-WigW.+.WigW-.
..-=--.+.--=-..
...-...+-..-...
.......+*-.....
..-...-*n-..-..
..-..-...-..-..
.....mmmmm.....
......l.l......
....-.-n-.-....
.......+.......""", fse="""
...hhh...hhh..
..hhhhh.-hhh..
..-==...+.=-..
...kkkk..kkk..
..-wigW+.wig..
...-=-.+.+-...
....-...+.....
........+*-...
.-....-+n.....
.-....-.......
......mmmm....
.-.....l.l....
....-...--....
.......++.....""", fe="""
......hhh....
....hhhh.....
......==.....
....kkkkk....
.....-Wig....
......-=-....
.....-...+..
.........-+..
..-......n...
..-....-.....
.......mmm...
.........l...
....-...--...
.............""")
def pose(p, m):
    """Straight-backed, small quick steps; the trowel hand goes first."""
    w = m["sh"]; u = m["up"]; p.tilt = -.5
    if p.anim == "walk": stride(p, m, .7, .9, .75, .8); p.hands[1] = (4.6 + (p.hands[1][0] - 1.3) * .3, 8 * w, 24 + u)
    else:
        p.lean = -.3; p.legs = {1: (2.0, 2.8, 2.6, 0), -1: (-.6, -2.4, 2.6, 0)}; p.hands[1] = (4.4, 8.2 * w, 23.4 + u + p.breath * .5); p.hands[-1] = (.8, -7.8 * w, 19.8 + u + p.breath * .4)
        if p.anim == "talk": p.hands[1] = [(7.6, 8.4 * w, 28 + u), (9.2, 8.8 * w, 30.4 + u)][p.k]
def leg(b, g, side): below(b, g, 52, lambda: (trousers(b, g, side, "trousers"), boot(b, g, side, "gum", .3, None)))
def under(b, g): inside(b, g, "main", 53.6, 1.8)
def skirt(b, g):
    f, at = bell("main", g, 54, 2.6, [(.06, .8, .5), (.2, .75, -.8), (.36, .75, .5), (.52, .7, -.6), (.72, .8, .5), (.88, .7, -.7)], step=2.2, full=3); b.lay(f); q = f.on & ~nd.shift(f.on, (-6, 0), order=0) & (b.part == b.n); b.L[q] -= .10       # earth on the hem
def torso(b, g):
    f = bodice("main", g, 5); b.lay(f)
    if g.face in ("s", "se"):
        X = round(g.chest((wrap(0, 6, g.face), 32))[0][0] * S) / S; q = Form("main").tube([(X, g.chest((0, 26))[0][1]), (X, g.chest((0, 37))[0][1])], [.3, .3]); b.L[q.on & f.on] -= .26
        for y in (28, 30.4, 32.8): b.dab(X, g.chest((0, y))[0][1], "ab\nbc", dict(a=("straw", 8), b=("straw", 6), c=("straw", 3)))
def belt(b, g):
    """Twine twice round, pods and a pair of leaves stuck in it."""
    P = g.hips; x0, x1 = WAIST[g.face]; c = (x0 + x1) / 2
    for y in (35.6, 36.9): b.lay(Form("straw", bias=-.10, line=.34, shade=.16).tube(P((x0, y), (c, y + .5), (x1, y)), [.52] * 3))
    if g.face in ("s", "se", "e"):
        X, Y = P((wrap(-.5, 5.8, g.face), 37))[0]
        for dx, l, k in ((-1.4, 4.2, -.02), (0, 5, .05), (1.4, 3.8, -.05)): b.lay(Form("leaf", bias=k, line=.36, shade=.14).tube([(X + dx * .4, Y - .6), (X + dx * .9, Y + l * .6), (X + dx * 1.3, Y + l)], [.5, .72, .3]))
def arm(b, g, side):
    sleeve(b, g, side, "main", 1.02, .62); l = g.limb[side]; r = l["r"]; q, d = np.array(l["wrist"]), np.array(l["dir"]); n = np.array([-d[1], d[0]]); c = q - d * 2.6; b.lay(Form("leather", bias=l["dim"]).tube([tuple(q + d * .3), tuple(q - d * 1), tuple(c)], [1.3 * r + .2, 1.5 * r + .2, 2.3 * r], .9)); b.lay(Form("leather", bias=l["dim"] + .1, line=.26, shade=.08).tube([tuple(c - n * 2 * r), tuple(c + n * 2 * r)], [.42, .42]))
def shoulder(b, g):
    """The coil of twine over the right shoulder."""
    P = g.chest; q = dict(s=((-4.4, 24.8), (-6.4, 27.4), (-7, 31), (-5.2, 33.4), (-3.4, 31), (-3.2, 27)), se=((-1.6, 24.6), (-4.4, 27), (-5.4, 30.8), (-3.4, 33.4), (-1, 31), (-.4, 27)), e=((-1.6, 24.4), (-2.8, 28), (-2.4, 32), (0, 33.6), (1.8, 31), (1.4, 26.6)), ne=((3.4, 24.6), (5, 27.4), (5.2, 31.6), (3.2, 33.6), (1.6, 30.6), (2, 26)), n=((4.4, 24.8), (6.4, 27.4), (6.8, 31.6), (4.8, 33.6), (3.2, 30.6), (3.2, 26.4)))[g.face]
    for dx, k in ((.7, -.12), (0, -.04), (-.7, .04)): b.lay(Form("straw", bias=k - .08, line=.3, shade=.12).tube(P(*[(x + dx, y + .5 * abs(dx)) for x, y in q]), [.42] * len(q)))
def top(b, g):
    P, F = g.chest, g.face; k = 1 if F == "n" else .9; f = lambda d, *q: b.lay(Form("main", bias=d, line=.36, shade=.14).shape(P(*q), 1.1))
    if F == "s": f(.05, (-3.4, 21.6, 1), (-1.8, 23.8), (-.2, 25.2, 1), (-1.6, 27.4, 1), (-4, 25.4)); f(-.05, (3.4, 21.6, 1), (1.8, 23.8), (.2, 25.2, 1), (1.6, 27.4, 1), (4, 25.4))
    if F == "se": f(-.05, (4, 23, 1), (3, 25, 1), (4, 27, 1), (4.8, 25.4)); f(.05, (-3.3, 21.4, 1), (-.4, 23.4), (2.6, 25.2, 1), (1.2, 27.4, 1), (-3.8, 24.8))
    if F == "e": f(.04, (-3.4, 21.2, 1), (-.8, 23), (2.6, 24.6, 1), (2, 27, 1), (-3.9, 24.8))
    if F in ("ne", "n"): f(.02, (-3.5 * k, 21.6, 1), (0, 22.4), (3.5 * k, 21.6, 1), (4 * k, 25), (0, 26), (-4 * k, 25))
def _trowel(b, g):
    l = g.limb[1]; w, d = np.array(l["wrist"]), np.array(l["dir"]); v = d * .8 + (dict(s=.1, se=.55, e=.8, ne=.5, n=-.1)[g.face], dict(s=.6, n=1.6).get(g.face, .15)); v = v / np.hypot(*v); n = np.array([-v[1], v[0]]); e = w + d * 1.4; q = lambda t, s=0.: tuple(e + v * t + n * s)
    b.lay(Form("jerkin", line=.4, bias=.06).tube([q(-1), q(2.4)], [.6, .62])); b.lay(Form("metal", line=.4).tube([q(2.4), q(3.8)], [.36, .36])); b.lay(Form("metal", line=.42, shade=.18).shape([(*q(3.6, -1.2), 1), (*q(3.6, 1.2), 1), q(5.6, 1.25), (*q(7.8), 1), q(5.6, -1.25)], 1, .8).fold([q(3.8), q(7.2)], .25, .4, 0))
def hand(b, g, side):
    if side == 1: _trowel(b, g); grip(b, g, 1, "leather")
    else: keeper.hand(b, g, -1, "leather")
def _wisps():
    g = Hair(hairs.HEADS["f"], mass=.34, shine=.14); g.scalp(hairs.line(.56, .70, back=1.3), k=-.12)
    for i, az in enumerate((78, 92, 108, 126, 146, 166, 186, 206, 226, 246, 262, 280)):
        a = (az + 180) % 360 - 180; g.lock([(a, .70, 1.05), (a, 1.05, 1.13), (a, 1.45, 1.14), (a * .97, 1.75 + .2 * (i % 2), 1.10)], [.6, .85, .8, .22], k=.05 * (-1) ** i)
    return g
def hair(b, g, layer): lay(b, g, _wisps, ("hair", "marsh"), "hair", layer)
def hat(b, g):
    """Soft linen: a round crown, a wide brim that dips, leaves and a few red flowers in the band."""
    P, F = g.head, g.face; dx = dict(s=0, se=.6, e=.6, ne=-.2, n=0)[F]; w = 1 + .02 * g.air
    brim = [(-9.6 + dx, 15.8 + .4 * g.air), (-7.4 + dx, 13), (0 + dx, 11.4), (7.4 + dx, 12.6), (9.8 + dx, 14.4), (7.4 + dx, 15.4), (2 + dx, 15.4), (-3 + dx, 15.8), (-7 + dx, 17.2)] if F != "n" and F != "ne" else [(-9.8 + dx, 14.8), (-7, 12.6), (0, 11.2), (7, 12.4), (9.8 + dx, 14.8), (6.4, 16.8), (0, 17.6), (-6.4, 17)]
    b.lay(Form("straw", line=.5, shade=.34, bias=-.03).shape(P(*brim), 2.4, .7).fold(P(*brim[-4:]), .5, .3)); b.lay(Form("straw", line=.4, shade=.2, bias=.02).shape(P((-5 + dx, 13.6), (-5.2 + dx, 10.4), (-3.4 + dx, 7.4), (.2 + dx, 6.4), (3.6 + dx, 7.4), (5.2 + dx, 10.4), (5 + dx, 13.4), (0 + dx, 14.2)), 4, .95).fold(P((-1.4 + dx, 7), (-2.2 + dx, 10), (-2.4 + dx, 13)), .5, -.45).fold(P((2.2 + dx, 7.2), (3 + dx, 10), (3 + dx, 13)), .5, -.35))
    b.lay(Form("leaf", line=.36, shade=.14).tube(P((-5.1 + dx, 12.6), (0 + dx, 13.5), (5.1 + dx, 12.4)), [.75] * 3)); m = dict(s=-2.6, se=-.6, e=1, ne=3, n=4)[F] + dx
    for x, y, a in ((-1.6, .2, 2.6), (1.4, -.4, .5), (.2, .9, 1.4)): X, Y = P((m + x, 12.8 + y))[0]; v = np.array([np.cos(a), -np.sin(a) * .7]); n = np.array([-v[1], v[0]]); c = np.array([X, Y]); b.lay(Form("leaf", line=.4, shade=.14, bias=.05).shape([tuple(c - v * 1.5) + (1,), tuple(c + n * .9), tuple(c + v * 1.7) + (1,), tuple(c - n * .9)], .8, .9))
    for x, y in ((0, -.6), (1.6, .5)): b.dab(*P((m + x, 12.4 + y))[0], ".b.\nbab\n.c.", dict(a=("petal", 8), b=("petal", 6), c=("petal", 3)))
