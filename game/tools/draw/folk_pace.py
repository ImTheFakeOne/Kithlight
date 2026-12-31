"""Ambrose Pace, fifty-two, surveyor of roads: tall, spare, exact. Pale caped travelling coat, high white collar, red neckcloth, brass spectacles, the measuring
chain over his right shoulder, two rolled plans under the left arm. Even steps, each as long as the last; he counts them."""
from folk import *
def _pose(p):
    p.lamp = None; p.tilt = -.35; p.lean *= .35
    if p.anim == "walk": p.hands = {1: (3.2, 7.2, 25.6), -1: (p.hands[-1][0] * .8, p.hands[-1][1], p.hands[-1][2] + .8)}; p.bob = [.2, .6, 0, .2, .6, 0][p.k]; p.sway *= .6
    else: p.hands[1] = (3.4, 7.2, 25.8 + p.breath * .3); p.hands[-1] = (.6, -7.8, 21.6) if p.anim == "idle" else [(6, -6.6, 29), (8.4, -6.6, 31.6)][p.k]
BODY = dict(sh=.95, ch=.90, wa=.88, hi=.90, he=.92, dep=.88, arm=.84, leg=.82, up=2.7, feet=.8, neck=.94, stride=.94, jaw=[.97, .94, .90, .92], pose=_pose, face={
"s": """
.hhhh.....hhhh.
...-hh.-.hh-...
..bbbbb.bbbbb..
..bkkkb.bkkkb..
..bwigBbBwigb..
..bWgWb.bWgWb..
...bbb.+.bbb...
..=....+*....=.
..=...-n=n..=..
...=.......=...
....-nmmmmn....
.....-lLl-.....
......---......
.......+.......""",
"se": """
..hhhh....hh..
...-hhh.-hh...
..bbbbb.bbbb..
..bkkkb.bkkk..
bbbwigBbBwig..
..bWgWb.bWg...
...bbb..+bb...
..=.....++....
.-=....-n+n...
...=..........
......-mmmn...
.-.....lLl....
........--....
.......++.....""",
"e": """
......hhhh...
.....--hh....
.....bbbb....
bbbbbbkkkb...
.....bWigB...
.....bWgb....
......bb..+..
....=.....++.
.-..=....n-..
.....=.......
.......mmm...
.-......l+...
..-.....--...
.........+..."""})
COLOURS = dict(skin="180e14 38201f 60392c 8e5c40 bc8a5e e6bd8c", hair="08080c 131318 202028 33333c 54545c 8c8a8c", eyes="0a0708 20130f 3e2718 684628 9c7448", main="121824 2c3c50 50687e 7c98aa accad2 dceae8",
 trim="14121a 262430 3e3c4a 5c5a68 807f8a a8a8ae", leather="120d12 231a1e 3a2b2c 57423d 7a6154 a08872", metal="140f10 4a3a22 8a6e3a c8a85c f4e2a4")
stuff("white", "242832 585e6a 9298a0 cccfce f4f2e8", -.05); stuff("cravat", "1e0a12 4e1820 88302e bc5444 e8947a", 0.); stuff("map", "201a1a 524838 8c7e5c c0b184 e8dcb0", 0.)
import heads
heads.D.update(b=("metal", 5), B=("metal", 8))
def leg(b, g, side): trousers(b, g, side); boot(b, g, side, top=.2, cuff=None)
def skirt(b, g):                                        # the long coat, closed to the knee, then open by a hand
    P, face, a, w, ph = g.hips, g.face, g.air, g.sway * .4, g.ph; z = abs(ph); hem = 53.6
    if face == "s":
        b.lay(Form("lining", shade=0).shape(P((-5, 37, 1), (5, 37, 1), (6, 51, 1), (-6, 51, 1)), 3, .5)) if 0 else None
        for s in (1, -1): f = Form("main", bias=0 if s < 0 else -.08); o = .3 + 1.3 * z; f.shape(P((s * -.6, 36, 1), (s * 5.4, 36, 1), (s * 6, 42), (s * 7.6 + w, hem - 1, 1), (s * (o + 2.6) + w, hem + .4), (s * o + w, hem + .2, 1), (s * .1, 45)), 3.8, .9).slope(-.04, -.035, (0, 44)).fold(P((s * 3, 37), (s * 3.5, 45), (s * 4.6 + w, hem)), .75, -.8, 0).fold(P((s * 1.6, 38), (s * 1.8, 45), (s * 2.6 + w, hem)), .6, .5); b.lay(f)
    elif face == "se":
        b.lay(Form("main", bias=-.12).shape(P((2.4, 36, 1), (5, 36, 1), (5.8, 43), (6.4 + z * 1.3, hem - 1.2, 1), (3.4 + z, hem - .6, 1), (2.8, 44)), 2, .9))
        b.lay(Form("main").shape(P((-4.6, 36, 1), (3, 36, 1), (3, 44), (2.8 + z * .6, hem + .4, 1), (-2, hem + .6), (-6.6 - a * .8 - z, hem - .6, 1), (-5.6, 43)), 4.4, .9).slope(-.04, -.035, (-1, 44)).fold(P((-1.4, 37), (-2, 45), (-3 - a * .3, hem)), .8, -.85, 0).fold(P((.8, 37), (.8, 45), (.4, hem)), .65, .5).fold(P((-3.4, 38), (-4.2, 45), (-5.2 - a * .5, hem)), .65, .5))
    elif face == "e": b.lay(Form("main").shape(P((-3.6, 36, 1), (3.6, 36, 1), (4.2 + z * .3, 43), (4.6 + z * 1.3, hem, 1), (-.4, hem + .7), (-5.4 - a - z * 1.3, hem - .2, 1), (-4.8, 43)), 4, .9).slope(-.04, -.035, (0, 44)).fold(P((-.8, 37), (-1.2, 45), (-1.8 - z * .4, hem)), .75, -.85, 0).fold(P((1.4, 37), (1.6, 45), (2 + z * .6, hem)), .65, .5).fold(P((-2.4, 38), (-3.2, 45), (-4.2 - a * .6, hem)), .65, .5))
    else:
        k = 0 if face == "n" else 1; x = -.4 * k; b.lay(Form("main").shape(P((-5 + .4 * k, 36, 1), (5.2, 36, 1), (6, 43), (7.2 + w + k * z * .4, hem - .8, 1), (3.4 + w, hem + .3), (x + .5 + w, hem + .4, 1), (x, 46), (x - .5 + w, hem + .4, 1), (-3.6 + w, hem + .3), (-7 + w - k * (a * .6 + z), hem - .8, 1), (-5.8, 43)), 4.6, .9).slope(-.04, -.035, (0, 44)).fold(P((-2.6, 37), (-3, 45), (-4 + w, hem)), .75, -.8, 0).fold(P((2.8, 37), (3.2, 45), (4 + w, hem)), .75, -.75, 0).fold(P((-4, 38), (-4.6, 45), (-5.6 + w, hem)), .6, .45))
        for s in (-1, 1): b.dab(*P((x + s * 1.6, 37.4))[0], "ab\nbc", dict(a=("metal", 8), b=("metal", 6), c=("metal", 3)))
def torso(b, g):
    bodice(b, g); P = g.chest
    if g.face in ("s", "se"):
        x = 0 if g.face == "s" else 2.6; c = Form("main", line=.0, shade=0); b.lay(Form("main", line=.36, shade=.1, bias=.02).shape(P((x - 1.6, 27, 1), (x + 1.6, 27, 1), (x + 1.5, 37.4, 1), (x - 1.5, 37.4, 1)), 1.4, .5))
        for y in (31.6, 34, 36.6): b.dab(*P((x + .9, y))[0], "ab\nbc", dict(a=("metal", 8), b=("metal", 6), c=("metal", 3)))
def arm(b, g, side):
    sleeve(b, g, side, "main", 1.0, .86); a = g.limb[side]; b.lay(Form("main", bias=a["dim"] + .05, shade=.12).band(a["mid"](.62), a["mid"](.92), 1.9 * a["r"], 1.8 * a["r"])); b.lay(Form("white", bias=a["dim"], shade=.1).band(a["mid"](.92), a["mid"](1.04), 1.45 * a["r"], 1.35 * a["r"]))
GLOVES = "skin"
def held(b, g, side):                                    # two rolled plans, tucked under the left arm
    if side == -1: return
    x, y = g.limb[1]["elbow"]; f = dict(s=(-1.2, -4.6), se=(1.4, -4), e=(2.6, -2.6), ne=(1.6, -4), n=(1, -4.6))[g.face]
    for i, (o, l) in enumerate(((1.3, 1.), (0, .9))):
        A = (x + f[0] * .9 * l + o * .7, y + f[1] * l + o * .7 - 1.4); B = (x - f[0] * 1.5 * l + o * .7, y - f[1] * 1.3 * l + o * .7 - 1.4) if g.face != "e" else (x - 6, y + 2 + o); A = A if g.face != "e" else (x + 7.4, y - 1.6 + o * .8)
        b.lay(Form("map", bias=.08 - .04 * i).band(A, B, .95, .95)); b.lay(Form("cravat", shade=.08, line=.25).band(((A[0] + B[0]) / 2 - (B[0] - A[0]) * .22, (A[1] + B[1]) / 2 - (B[1] - A[1]) * .22), ((A[0] + B[0]) / 2 - (B[0] - A[0]) * .17, (A[1] + B[1]) / 2 - (B[1] - A[1]) * .17), 1.05, 1.05))
def shoulder(b, g):                                      # the coat's short cape, then the chain
    P, w = g.chest, g.sway * .4; f = Form("main", bias=.05, shade=.3, line=.55)
    if g.face == "s":
        for s in (1, -1): f = Form("main", bias=.05 if s < 0 else -.04, shade=.3, line=.55); b.lay(f.shape(P((s * 1.4, 24.4), (s * 4.4, 24.4), (s * 7.8, 26.4), (s * 9.4, 30.6), (s * 8.6 + w, 32.4, 1), (s * 5, 33.2), (s * 2.2 + w, 31.8, 1), (s * 1.6, 28)), 3.2, .85).fold(P((s * 4.2, 26), (s * 5, 32.6)), .6, -.5, 0))
    elif g.face == "se": b.lay(Form("main", bias=-.08).shape(P((4.4, 25), (7, 27), (7.8, 30.6), (6.4, 32, 1), (4.8, 31, 1)), 1.6, .85)); b.lay(f.shape(P((-4, 24.4), (1.4, 25), (2, 28), (1.6, 32, 1), (-2.8, 33.4), (-7.8, 32.2, 1), (-8.4, 29), (-6.6, 26)), 3.4, .85).fold(P((-2.4, 26), (-2.4, 32.8)), .6, -.55, 0).fold(P((-5, 27), (-5.8, 32)), .5, -.4))
    elif g.face == "e": b.lay(f.shape(P((-3.4, 24.4), (1.6, 24.8), (4.4, 27.6), (4.8, 31.6, 1), (.6, 33.2), (-5, 32.4, 1), (-5.8, 28.6)), 3.4, .85).fold(P((-.6, 26), (-.4, 32.6)), .6, -.55, 0).fold(P((1.8, 27), (2.8, 32)), .5, -.4))
    else: k = 9 if g.face == "n" else 8.2; b.lay(f.shape(P((-3.6, 24.4), (3.6, 24.4), (k - 1.6, 26.2), (k, 30.4), (k - .8 + w, 32.4, 1), (3 + w, 33.4), (-3 + w, 33.4), (.8 - k + w, 32.4, 1), (-k, 30.4), (1.6 - k, 26.2)), 4, .85).fold(P((-3, 26), (-3.8, 33)), .65, -.55, 0).fold(P((3, 26), (3.8, 33)), .65, -.55, 0).fold(P((0, 26), (0, 33)), .6, .4))
    Q = dict(s=((-5, 25), (-3.4, 30), (.6, 36), (4.8, 39.6)), se=((-4.4, 24.8), (-2, 30), (1.6, 35.6), (5, 38.2)), e=((-1, 24.8), (1.2, 29.6), (3, 34), (4, 38)), ne=((3.6, 24.8), (1.2, 30), (-2.4, 35.4), (-5.2, 38.8)), n=((4.8, 25), (2.6, 30.4), (-1.4, 35.6), (-5.2, 39.4)))[g.face]
    c = curve(P(*Q), False, 14); L = np.r_[0, np.cumsum(np.hypot(*np.diff(c, axis=0).T))]; b.lay(Form("metal", bias=-.16, line=.4, shade=.18).tube(P(*Q), [.62] * 4))
    for d in np.arange(.6, L[-1], 1.5): i = int(np.searchsorted(L, d)); b.dab(c[min(i, len(c) - 1)][0], c[min(i, len(c) - 1)][1] - .4, "ab\nb.", dict(a=("metal", 8), b=("metal", 6)))
def collar(b, g):
    P = g.chest; F = lambda m, **k: Form(m, **k)
    if g.face == "s":
        b.lay(F("cravat").shape(P((-2.4, 24.4), (2.4, 24.4), (2, 27), (.2, 28.6, 1), (-1.8, 27)), 1.6).fold(P((-1.6, 25), (0, 27.8)), .35, -.4).fold(P((1.6, 25), (.4, 27.6)), .35, -.4))
        for s in (1, -1): b.lay(F("white", line=.36, bias=-.08 * (s > 0)).shape(P((s * 3.6, 24.8), (s * 3.9, 21.4), (s * 2.7, 20.9, 1), (s * .7, 24.6, 1), (s * 1.6, 25.8)), 1.3))
        b.dab(*P((0, 26))[0], "ab\nbc", dict(a=("metal", 8), b=("metal", 7), c=("metal", 4)))
    elif g.face == "se": b.lay(F("cravat").shape(P((.8, 24.6), (4.6, 24.8), (4.2, 27), (3, 28.4, 1), (1.4, 27)), 1.5)); b.lay(F("white", bias=-.08).shape(P((4.6, 24.6), (4.8, 21.8, 1), (3.4, 24.4, 1), (3.8, 25.6)), 1)); b.lay(F("white", line=.36).shape(P((-3.8, 24.8), (-3.9, 21.2), (-1.4, 21, 1), (2.6, 24.8, 1), (1.6, 26.2), (-1, 25.8)), 1.5)); b.dab(*P((3, 26))[0], "ab\nbc", dict(a=("metal", 8), b=("metal", 7), c=("metal", 4)))
    elif g.face == "e": b.lay(F("cravat").shape(P((1.6, 24.6), (4, 25), (4.2, 27, 1), (2.6, 27.2)), 1.2)); b.lay(F("white", line=.36).shape(P((-3.4, 24.8), (-3.6, 21), (-1, 21, 1), (3.4, 24.4, 1), (2.4, 26), (-.6, 25.8)), 1.5))
    else: b.lay(F("white").shape(P((-3.6, 24.8), (-3.4, 22.2, 1), (0, 22.6), (3.4, 22.2, 1), (3.6, 24.8), (0, 25.4)), 1.3))
def _hair(h):
    from hair import Hair, line
    q = Hair(h, mass=.6, shine=.20, seam=.06); q.scalp(line(.46, .58, 1.2, back=1.34), k=-.10, lift=1.03, r=.46); p = 1.9       # parted with a ruler, on his left
    for i, (x0, s) in enumerate(((p, -1), (p, 1))):
        for j, z in enumerate(np.linspace(-.44, .9, 6)): e = 3.9 if s > 0 else -4.0; q.lock([h.over(x0 + s * .12, z, 1.06), h.over((x0 * 1.3 + e) / 2.3, z + .02, 1.15), h.over(e, z + .10, 1.10)], [.5, .85, .4], k=-.05 + .02 * (-1) ** j, polar=False)
    for s in (1, -1):
        for j, (a, t) in enumerate(((66, .76), (84, .92), (106, .94), (130, 1.06), (156, 1.16))): q.lock([(s * a, t - .2, 1.08), (s * (a + 8), t, 1.10), (s * (a + 14), t + .2, 1.05)], [.6, .7, .3], k=.20 if j < 2 else -.04)
    return q
def on_head(b, g): own_hair(b, g, "pace", _hair)
