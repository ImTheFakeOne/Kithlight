"""Silas Ambler, seventy-eight: thin, stooped, polite, in a long pale coat and a blue scarf, a stick in the left hand. The right is up, as if to hang something on a lamp;
there's nothing in it."""
from townsfolk import *
import hair as hairs
from strands import lay, Hair
SEX = "m"; BODY = dict(sh=.84, ch=.80, wa=.88, hi=.86, he=.92, dep=.88, arm=.70, leg=.74, up=.4, feet=.8, neck=.72, bust=0)
INK = dict(skin=tones("28161e 58343a 94645a c89a82 eac8a8 fbe8d0"), hair=tones("242634 545868 8c92a0 c2c6cc e8e8e4 fcfaf2"), eyes=tones("0c1018 283a4c 54728a 90b0c0 d4e6ea"), main=tones("1c1a20 48423e 7e7460 b2a684 dcd2ae f4eed4"), leather=tones("190e16 42282a 744b38 ac7a52 e0b683"))
cloth("blue", "0c1224 1c2c50 34507e 5678a4 8aa8c6")
DABS = dict(h=("hair", 5), H=("hair", 4), i=("eyes", 5))
FACE = dict(ms="""
.hhhh.....hhhh.
hhhHh..-..hHhhh
..=.-..+..-.=..
...kkk.+-kkk...
.-WigW.+-WigW-.
...--=.+-=--...
..-=...+-..=-..
.-.....+*-...-.
.--...-n=n..--.
..-..-...-..-..
..-..mmmmm..-..
.....-l.l-.....
...-..---..-...
.......+.......""", mse="""
..hhhh....hh..
.hhhHh..-hhh..
...=..-.+-.=..
....kkk-.kkk..
...Wigw.+.wig.
...-=--.+.--..
..-=...++-....
.-.....+*-....
.--....-n+n...
.--...-.......
.-....-mmmm...
.--....l.l....
..--....--....
.......++.....""", me="""
......hhhh...
....hhhhh....
......=..-...
......kkk....
......Wig....
.....-=--....
....-=...+..
...-....-.-+.
.--......n-..
.--...-..-...
.-.....nmmm..
.--......+...
..--....--...
.............""")
def pose(p, m):
    """Bent from the shoulders, feet hardly leaving the ground."""
    w = m["sh"]; u = m["up"]; p.tilt = 2.9
    if p.anim == "walk":
        stride(p, m, .48, .35, .3); z = [1.6, 1, 0, -1.4, -.6, .6][p.k]; p.hands[1] = (4.2 + z, 8.2, 20.6 + u + .4 * abs(z)); p.hands[-1] = (6.4, -7.6, 32.6 + u - p.bob); p.sway *= .5
    else:
        p.lean = -.2; p.legs = {1: (1.8, 2.9, 2.6, 0), -1: (-.6, -2.4, 2.6, 0)}; p.hands[1] = (4.2, 8.2, 20.6 + u); p.hands[-1] = (6.6, -7.8, 36.6 + u + [0, .3, .5, .3][p.k % 4])
        if p.anim == "talk": p.hands[-1] = [(7.4, -7.8, 33.6 + u), (7.8, -8.6, 35 + u)][p.k]
    f, s, h = p.hands[-1]; p.hands[-1] = dict(e=(f + 5.6, s, h - 1.4), se=(f - .6, s - 7.4, h + 1.6)).get(p.face, (f, s, h))            # clear of his face
def leg(b, g, side): below(b, g, 51, lambda: (trousers(b, g, side, "trousers"), boot(b, g, side, "boot", .6, None)))
def arm(b, g, side):
    sleeve(b, g, side, "main", 1.12, .82); l = g.limb[side]; q = np.array(l["mid"](.8)); d = np.array(l["dir"]); n = np.array([-d[1], d[0]]); r = l["r"]; b.lay(Form("main", bias=l["dim"] + .08, shade=.16).tube([tuple(q - n * 1.5 * r), tuple(q + n * 1.5 * r)], [.9, .9]))
def under(b, g): inside(b, g, "main", 53, 1.8)
def skirt(b, g):
    f, at = bell("main", g, 53.6, 2.2, [(.1, .8, .5), (.26, .75, -.8), (.42, .7, .45), (.7, .75, -.8), (.9, .7, .45)], dict(s=.54, se=.8, n=.5).get(g.face), step=1.8, full=3); b.lay(f)
def torso(b, g):
    f = bodice("main", g, 5); b.lay(f)
    if g.face in ("s", "se"):
        X = round(g.chest((wrap(.06, 6, g.face), 32))[0][0] * S) / S; q = Form("main").tube([(X, g.chest((0, 26))[0][1]), (X, g.hips((0, 46))[0][1])], [.3, .3]); b.L[q.on & (b.mat == ID["main"])] -= .28
        for y in (31, 34, 37.4, 41): b.dab(X, g.chest((0, y))[0][1] if y < 36 else g.hips((0, y))[0][1], "ab\nbc", dict(a=("leather", 7), b=("leather", 5), c=("leather", 2)))
        for t in ((-.62, .72) if g.face == "s" else (-.62,)): b.lay(Form("main", line=.3, shade=.14, bias=.03).shape([(x + dx, y + dy, 1) for x, y in [g.hips((wrap(t, 7, g.face), 42))[0]] for dx, dy in ((-1.7, 0), (1.7, 0), (1.6, 1.3), (-1.6, 1.3))], .8))
def top(b, g):
    """The scarf, one end hanging in front."""
    P, F, w = g.chest, g.face, g.sway; k = 1 if F in "sn" else .92
    if F in ("s", "se", "e"): x = dict(s=.9, se=3, e=3.6)[F]; b.lay(Form("blue", bias=-.04, line=.4, shade=.22).tube(P((x, 27), (x + .5, 32), (x + .4 + w * .5, 37.4)), [1.4, 1.5, 1.6], .6).fold(P((x + .3, 28), (x + .5, 37)), .35, -.5, 0)); X, Y = P((x + .4 + w * .5, 38.2))[0]; [b.lay(Form("blue", line=.1, shade=.05).tube([(X + i, Y), (X + i, Y + 1.4)], [.34, .3])) for i in (-1, 0, 1)]
    S_ = dict(s=[(-3.8, 22.4, 1), (-2.2, 24.2), (0, 25.2), (2.2, 24.2), (3.8, 22.4, 1), (5.2, 24), (4.6, 26.8), (0, 28.6), (-4.6, 26.8), (-5.2, 24)], se=[(-3.4, 22, 1), (-.8, 24), (2, 25.2), (4, 24, 1), (5.2, 25.4), (3.6, 27.8), (.4, 28.2), (-3.4, 27), (-5.2, 24.6), (-4.8, 22.8)], e=[(-3.6, 21.6, 1), (-.8, 23.6), (2.6, 24.8, 1), (3.8, 26), (3, 27.8), (0, 28), (-3.8, 27), (-5.2, 24.6)]).get(F, [(-4.2 * k, 22, 1), (0, 22.8), (4.2 * k, 22, 1), (5 * k, 24.4), (4.2 * k, 26.6), (0, 27.6), (-4.2 * k, 26.6), (-5 * k, 24.4)])
    b.lay(Form("blue", shade=.24, line=.42).shape(P(*S_), 1.8, 1.).fold(P(*dict(s=((-4.6, 24.4), (0, 26.8), (4.6, 24.4)), se=((-4.4, 24.2), (0, 26.6), (4.6, 25.8)), e=((-4.4, 24), (-1, 26), (3.2, 26.4))).get(F, ((-4.6 * k, 24), (0, 25.2), (4.6 * k, 24)))), .42, -.75, 0))
def _stick(b, g):
    f, s, h = g.p.hands[1]; l = g.limb[1]; x = l["wrist"][0] + l["dir"][0] * 1.4; y = l["wrist"][1] + l["dir"][1] * 1.4; foot = g.at(f + 1.6, s, 1)
    b.lay(Form("leather", line=.42, shade=.16).tube([(foot[0], foot[1]), (x, y - .2)], [.5, .6])); b.lay(Form("leather", line=.42, bias=.06).tube([(x - 1.2, y - .5), (x + .2, y - 1), (x + 1.6, y - .2)], [.62, .7, .6]))
def hand(b, g, side):
    if side == 1: _stick(b, g); grip(b, g, 1); return
    l = g.limb[-1]; w, d = np.array(l["wrist"]), np.array(l["dir"]); e = w + d * 1.3; f = Form("skin", line=.42, shade=.14, bias=l["dim"] * .5).tube([tuple(w), tuple(e)], [.95, 1.3]); b.lay(f)           # open, fingers a little curled round a handle that isn't there
    for i, (a, r) in enumerate(((-.75, 1.7), (-.2, 2.1), (.3, 2.0), (.8, 1.6))): v = np.array([a, -1.]); v /= np.hypot(*v); b.lay(Form("skin", line=.3, shade=.06, bias=l["dim"] * .5 + .02 * (i % 2)).tube([tuple(e + v * .4), tuple(e + v * r), tuple(e + v * r + (.5, .3))], [.5, .45, .3]))
def _fringe():
    g = Hair(hairs.HEADS["m"], mass=.30, shine=.12, seam=.16); r = hairs.rnd(4)
    for i, az in enumerate(range(74, 287, 14)):
        a = (az + 180) % 360 - 180; e = 1.72 + .22 * (i % 2) - .25 * (abs(a) < 95); g.lock([(a, .86, 1.03), (a, 1.05, 1.14), (a, 1.4, 1.17), (a * .985, e, 1.24)], [.55, .9, .85, .2], k=.05 * (-1) ** i)
    return g
def hair(b, g, layer): lay(b, g, _fringe, ("hair", "silas"), "hair", layer)
def hat(b, g):
    """The long ears, in front of the fringe."""
    P = g.head
    for x, k in dict(s=((-4.9, .02), (4.9, -.12)), se=((-3.1, .02),), e=((-1.2, .02),), ne=((1.3, .02),), n=())[g.face]: b.lay(Form("skin", bias=k, line=.4, shade=.14).shape(P((x - .55, 17.4), (x + .55, 17.2), (x + .75, 19.2), (x + .3, 21.6), (x - .3, 21.8), (x - .65, 20)), 1)); b.dab(*P((x, 18))[0], ".-\n-=\n-=\n.-", {}, on="skin")
