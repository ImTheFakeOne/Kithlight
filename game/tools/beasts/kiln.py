"""Kilnit, Kilnox, Kilnarch: a rhinoceros beetle whose shell is a kiln."""
import numpy as np
from pen import *; from parts import eye, spin, whole, mix
Mat('shell', ['#1b0c15', '#33111b', '#561a20', '#7f2a24', '#a8432b', '#cb693a', '#e8955a', '#ffc890'], gloss=.30, lo=.25, hi=1.24, tight=.968)
Mat('dark', ['#150b14', '#23121c', '#3b1b24', '#592b2a', '#7d473b', '#a87257', '#d2a27c'], gloss=.18, lo=.22, hi=1.2, tight=.965)
Mat('pot', ['#1f1016', '#3c1e28', '#61332f', '#8a4e3f', '#b27756', '#dba97e'], hi=1.1)
Mat('horn', ['#1d1218', '#3c2429', '#664438', '#977152', '#c6a578', '#f0dcae'], gloss=.14)
Mat('slag', ['#131019', '#211d2a', '#332e3b', '#4a4248', '#6a5d59', '#8f7f70', '#b9a78b'], hi=1.12)
Mat('ember', ['#4a1118', '#8f2219', '#d2481b', '#f77f26', '#ffb244', '#ffdc7c', '#fff3b8'], glow=True, lo=.1, hi=.95)
Mat('soot', ['#120b12', '#170d15', '#24141c', '#3a1d22'], n=4, lo=.45, hi=1.)
Mat('steam', ['#8d95a6', '#b9bfc8', '#dcdfe0', '#f6f6f0'], n=4, lo=.3, hi=.95)
Mat('glaze', ['#1c2a38', '#35566a', '#5f8f9a', '#9cc4bd', '#dcebd6', '#fffdf0'], n=6, gloss=.4, lo=.15, hi=.9)
Mat('plaster', ['#33282c', '#6e5b54', '#a18c76', '#ccb89a', '#ead9b8'], n=6, lo=.15, hi=1.0)
Mat('thatch', ['#2a1c18', '#553a26', '#85603a', '#b38b52', '#d9b777'], n=6, lo=.2, hi=1.05)
Mat('beam', ['#160f12', '#2e1f1e', '#4c3429', '#6e4d38'], n=5, lo=.2, hi=1.0)
Mat('windowlight', ['#a35418', '#f2a63a', '#ffe08a', '#fff8cf'], n=3, lo=.2, hi=.6, glow=True)
EM, SOOT, DARK = NAMES['ember'], NAMES['soot'], NAMES['dark']
def ridged(n, a=.14): return lambda q: q['L'] - a * smooth(np.abs(np.modf(q['u'] * n)[0] - .5) * 2, .72, .96) * (q['u'] < .72)
def leg(b, hip, knee, ankle, toe, r, no):
    hip, knee, ankle, toe = map(lambda q: np.asarray(q, float), (hip, knee, ankle, toe)); out = unit((toe - hip) * [1, 0, 1]); shell = 'shell' if no == 1 else 'dark'
    b.loft([hip, hip * .5 + knee * .5 + [0, r * .35, 0], knee], [r * .8, r * 1.3, r * .8], [r * .9, r * 1.55, r * .85], shell, n=12, m=12, bias=.04)
    if no > 1:  # a knee plate, pointed over the shin
        d = unit(ankle - knee); b.loft([hip * .34 + knee * .66 + [0, r * .5, 0], knee + [0, r * .42, 0] - out * r * .2, knee + out * r * .75 + d * r * .5, knee + out * r * .62 + d * r * 2.1], [r * .55, r * 1.02, r * .86, r * .12], [r * .5, r * .72, r * .5, r * .1], 'shell', n=18, m=16, up=(0, 1, .01), bias=-.07)
    b.loft([knee, knee * .6 + ankle * .4 + out * r * .35, ankle], [r * .72, r * .92, r * .42], None, shell, n=12, m=12, bias=-.03)
    if no == 3:
        for f in (.34, .66): q = knee + (ankle - knee) * f + out * r * .5; b.horn([q, q + out * r * 1.2 + [0, r * .1, 0], q + out * r * 2.1 + [0, -r * .7, 0]], r * .5, 'dark', n=8, m=8, tip=.1, bias=.16)
    b.loft([ankle, (ankle + toe) / 2 + [0, r * .15, 0], toe], [r * .42, r * .46, r * .36], None, 'dark', n=8, m=10)
    s = unit(np.cross(out, [0, 1, 0]))
    for k in (-1, 1): b.horn([toe - out * r * .2, toe + out * r * .7 + s * k * r * .55 + [0, r * .25, 0], toe + out * r * 1.3 + s * k * r * .5 + [0, -r * .4, 0]], r * .40, 'horn' if no == 1 else 'horn', tip=.1, n=8, m=8, bias=-.1)
K = {1: dict(L=13.5, W=10.2, H=8.8, y=10.5, leg=9.0, r=1.55, head=8.6, thW=9.0, thL=7, rear=.6),
     2: dict(L=21, W=11.0, H=9.5, y=15, leg=18, r=1.9, head=9, thW=11.6, thL=12, rear=2.),
     3: dict(L=36, W=21, H=18, y=26, leg=30, r=3.5, head=14.5, thW=21, thL=19, rear=5.)}
def cup(b, x, z, r, h, handle=0):
    b.loft([[x, .1, z], [x, h * .30, z], [x, h * .65, z], [x, h, z]], [r * .60, r * .92, r * .92, r * 1.05], None, 'glaze', n=16, m=20, up=(0, 0, 1), group='cup', bias=-.16, tex=lambda q: (q['L'], np.where(np.abs(q['u'] - .55) < .09, NAMES['pot'], -1))); b.loft([[x, h - .1, z], [x, h + .12, z], [x, h + .16, z]], [r * .86, r * .84, .05], None, 'soot', n=6, m=18, up=(0, 0, 1), bias=.1)
    if handle: b.loft([[x + handle * r * .85, h * .78, z], [x + handle * r * 1.6, h * .7, z], [x + handle * r * 1.5, h * .35, z], [x + handle * r * .8, h * .28, z]], [r * .17] * 4, None, 'glaze', n=12, m=8, up=(0, 0, 1))
def cottage(b, at, yaw, i):
    """Somebody has wintered in the warm lee of it."""
    M = spin(0, yaw, 0); at = np.array(at, float); P = lambda *v: at + M @ np.array(v, float); D = lambda *v: tuple(M @ np.array(v, float)); wx, wz, wh = 7.2, 5.4, 7.6
    b.loft([P(0, y, 0) for y in (0, wh * .5, wh)], [wx] * 3, [wz] * 3, 'plaster', n=12, m=40, sq=12, up=D(0, 0, 1), group='wall')
    for x in (-wx + .3, wx - .3): 
        for z in (-wz + .2, wz - .2): b.loft([P(x, 0, z), P(x, wh, z)], [.55] * 2, None, 'beam', n=4, m=8, sq=5, up=D(0, 0, 1), group='beam')
    b.loft([P(-wx, wh - .5, wz + .1), P(wx, wh - .5, wz + .1)], [.5] * 2, None, 'beam', n=4, m=8, sq=5, group='beam')
    for x in (-wx - .1, wx + .1): b.loft([P(x, wh - .2, 0), P(x, wh + 5.2, 0)], [.5, .5], [wz, .2], 'plaster', n=6, m=16, sq=8, up=D(0, 0, 1), group='wall')
    for z in (-1, 1): b.loft([P(x, wh + 2.35, z * 3.3) for x in (-wx - 1.5, -wx - 1.4, 0, wx + 1.4, wx + 1.5)], [.1, .85, .85, .85, .1], [.1, 4.7, 4.7, 4.7, .1], 'thatch', n=18, m=24, sq=7, up=D(0, .80, -z * .72), group=f'roof{z}', tex=lambda q: q['L'] + .08 * np.sin(q['u'] * 70 + 2 * np.sin(q['v'] * 30)))
    b.loft([P(-wx - 1.6, wh + 5.6, 0), P(wx + 1.6, wh + 5.6, 0)], [.9] * 2, None, 'thatch', n=8, m=10, group='ridge', bias=.05)
    b.loft([P(-2.6, 0, wz + .1), P(-2.6, 4.9, wz + .1)], [1.5] * 2, [.5] * 2, 'beam', n=5, m=14, sq=8, up=D(0, 0, 1), group='door', bias=.1); b.loft([P(2.0, 2.6, wz + .2), P(2.0, 5.2, wz + .2)], [1.6] * 2, [.4] * 2, 'windowlight', n=5, m=14, sq=8, up=D(0, 0, 1), bias=.15 * i); b.loft([P(wx + .2, 2.8, .2), P(wx + .2, 5.2, .2)], [.4] * 2, [1.4] * 2, 'windowlight', n=5, m=14, sq=8, up=D(0, 0, 1)); b.loft([P(-wx - .2, 2.8, .2), P(-wx - .2, 5.2, .2)], [.4] * 2, [1.4] * 2, 'windowlight', n=5, m=14, sq=8, up=D(0, 0, 1))
    b.loft([P(3.9, wh + 2.5, -1.8), P(3.9, wh + 8.4, -1.8)], [1.25, 1.1], None, 'slag', n=6, m=12, sq=5, up=D(0, 0, 1), bias=.1)
    for k in range(3): r = 1.1 + k * .55; b.ball(P(3.9 + k * 1.1 + .5 * i, wh + 9.8 + k * 2.4 + i * .9, -1.8), [r, r * .85, r], 'steam', group=f'puff{k}')
def beetle(no, pose='idle', t=0.):
    k = K[no]; L, W, H, Y, R, thW, thL, hd = (k[x] for x in ('L', 'W', 'H', 'y', 'r', 'thW', 'thL', 'head')); b = Body(); w2 = 2 * np.pi * t
    breath = np.sin(w2) if pose == 'idle' else 0; bob = -abs(np.sin(w2)) * .9 if pose == 'walk' else 0; nod = {'attack': [-.25, -.4, .5, .2]}.get(pose, [0])[int(t * 4) if pose == 'attack' else 0] + .03 * breath
    i4 = int(t * {'faint': 4, 'sleep': 2, 'hurt': 2, 'attack': 4}.get(pose, 1) + .01); asleep = pose == 'sleep' or (pose == 'faint' and i4 > 0); low = {'sleep': 1., 'faint': [.35, .8, 1., 1.][i4 % 4]}.get(pose, 0.); curl = [0, .45, 1, 1][i4 % 4] if pose == 'faint' and no < 3 else 0
    if pose == 'hurt': nod = [-.42, -.15][i4 % 2]
    if pose == 'sleep': nod = .16
    if pose == 'faint': nod = [.2, .45, .75, .75][i4 % 4] * (1 if no < 3 else .6)
    Y = Y + bob + breath * .3 - low * (Y - H * 1.0 + .06 * i4 * (pose == 'sleep')); roll = np.sin(w2) * .7 if pose == 'walk' else 0; heat = .5 + .5 * breath if pose == 'idle' else {'hurt': 1.3, 'sleep': .25 + .7 * i4, 'faint': [.2, -.4, -1.1, -1.5][i4 % 4]}.get(pose, .6); zb, zf = -L, 1.5; up = lambda z: np.interp(z, [zb, zf, zf + thL], [-k['rear'] * .6, k['rear'] * .5, k['rear'] * .8])
    def rings(q): f = np.modf(q['u'] * (3 if no < 3 else 5) + .15)[0]; hot = (f < .34) & (q['u'] < .8) & (q['u'] > .22) & (np.abs(q['v'] - .5) < (.36 if no > 1 else .40)) & (q['n'][:, 1] < .5); return np.where(hot, .22 + .26 * heat + .22 * smooth(-np.abs(f - .17), -.15, 0), q['L'] - .08), np.where(hot, EM, -1)
    b.loft([[0, Y - H * .30 + up(zb), zb + 1.5], [0, Y - H * .40, zb * .55], [0, Y - H * .40 + up(zf), zf], [0, Y - H * .2 + up(zf), zf + thL * .7]], [W * .3, W * .84, W * .88, thW * .55], [H * .25, H * .62, H * .62, H * .4], 'dark', tex=rings, n=34, m=30)
    span = np.linspace(0, 1, 9); prof = lambda u: np.interp(u, [0, .06, .18, .4, .7, .9, 1], [.12, .46, .76, .98, 1.02, .93, .82]); proh = lambda u: np.interp(u, [0, .06, .18, .4, .7, .9, 1], [.1, .36, .68, .97, 1.02, .9, .78])
    if True: b.loft([[0, Y + H * .1 + up(z), z] for z in zb + 1 + (zf - zb - 1) * span], prof(span) * W * .94, proh(span) * H * .94, 'ember', bias=-.40 + .20 * heat, n=20, m=26)
    cuts = {1: [(0, 1)], 2: [(0, .52), (.48, 1)], 3: [(0, .50), (.46, 1)]}[no]
    def tex2(q): g = np.abs(np.modf(q['v'] * 7)[0] - .5) * 2; return q['L'] - .07 * smooth(g, .80, 1) * (no > 1)
    CR = [([(.10, -31), (.34, -22), (.22, -13), (.48, -4)], .55, 1.05), ([(.30, -20), (.72, -17), (1.02, -22), (1.36, -20)], .85, .25), ([(.40, -7), (.80, -8), (1.10, -3), (1.42, -5)], .9, .25)]
    def tex3(q):  # cooled crust: calm slabs, and a few long cracks with the fire down in them
        a = np.abs(np.arctan2(q['p'][:, 0], q['p'][:, 1] - Y - up(q['p'][:, 2]))); d = np.max([near(a * W, q['p'][:, 2], [(x * W, y) for x, y in l], w0, w1) for l, w0, w1 in CR], 0); hot = d > 0
        return np.where(hot, .10 + .46 * np.clip(d, 0, 1) + .22 * heat, q['L'] - .16 * smooth(d, -1.7, 0)), np.where(hot, EM, -1)
    for sd in (-1, 1):
        for j, (u0, u1) in enumerate(cuts):
            u = np.linspace(u0, u1, 6); gap = {1: .024, 2: .026, 3: .016}[no]; lo = .14; arc = (.5 + gap, 1 - lo) if sd > 0 else (.5 - gap, lo); out = np.linspace(.9 if no < 3 else 1.6, 0, 6) * (no > 1)
            b.loft([[sd * (.2 if no < 3 else .6), Y + H * .1 + up(z), z] for z in zb + (zf - zb) * u], prof(u) * W + out, proh(u) * H + out, 'slag' if no == 3 else 'shell', arc=arc, tex=tex3 if no == 3 else tex2, n=26, m=26, bias=-.02 if no < 3 else .04)
    # vents: short funnels of fired clay grown out of the shell, wide at the root, burnt black at the mouth, fire down inside
    vents = {1: [(0, .46, 2.3, 2.8)], 2: [(0, .84, 1.9, 3.8), (0, .52, 2.4, 5.6), (0, .20, 1.8, 3.4)], 3: [(0, .74, 4.6, 8.5), (-.34, .42, 3.4, 6.5), (.34, .42, 3.4, 6.5), (0, .17, 3.2, 5)]}[no]
    tips = []
    for x, u, r, h in vents:
        z = zb + (zf - zb) * u; ang = x * 1.25; base = np.array([np.sin(ang) * W * prof(u) * .95, Y + H * .1 + up(z) + np.cos(ang) * H * proh(u) * .95, z]); d = unit(np.array([np.sin(ang) * .9, 1, -.5 if no > 1 else -.25])); tip = base + d * h; tips.append(tip); m = 'pot' if no < 3 else 'slag'
        b.loft([base - d * 1.5, base + d * h * .25, base + d * h * .7, tip], np.array([1.9 if no == 3 else 1.5, 1.25, .95, 1.0]) * r, None, m, n=16, m=18, up=(0, 0, 1), tex=lambda q: (q['L'], np.where(q['u'] > .86, SOOT, -1)), bias=.05)
        b.loft([tip - d * .3, tip, tip - d * .5], [r * 1.06, r * .95, r * .62], None, 'soot', n=9, m=18, up=(0, 0, 1), bias=.35); b.ball(tip - d * .28, [r * .70, r * .28, r * .70], 'ember', bias=-.52 + .22 * heat)
    # chest shield
    z0, z1 = zf - thL * .12, zf + thL; zz = np.linspace(z0, z1, 6)
    def chest(q):
        l = q['L'] - .10 * smooth(-np.abs(q['v'] - .5), -.014, -.004) - .14 * smooth(-np.abs(q['u'] - .12), -.03, -.012) 
        return l
    b.loft([[roll * .3, Y - H * .02 - i * i * H * .014 + up(z), z] for i, z in enumerate(zz)], thW * np.array([.94, 1.04, 1.0, .88, .70, .48]), H * np.array([.94, 1.04, 1.0, .86, .66, .40]) * (1.06 if no > 1 else .95), 'shell', arc=(.13, .87), tex=chest, n=28, m=34, bias=.03)
    b.ball([0, Y - H * .30 + up(z1), (z0 + z1) / 2], [thW * .72, H * .55, thL * .5], 'dark', bias=-.1)
    # head: a low wedge thrust out from under the shield, jaws in front, a heavy brow over a small eye
    c, s = np.cos(nod), np.sin(nod); hc = np.array([roll * .5, Y - H * (.36 if no > 1 else .16) + up(z1), z1 + hd * .30]); rot = lambda v: np.array([v[0], v[1] * c - v[2] * s, v[2] * c + v[1] * s]); h = lambda x, y, z: hc + rot(np.array([x, y, z]) * hd)
    b.loft([h(0, .02, -.6), h(0, .08, .0), h(0, -.04, .50), h(0, -.20, .86 if no > 1 else .72)], np.array([.58, .66, .50 if no > 1 else .54, .30 if no > 1 else .36]) * hd, np.array([.48, .54, .38, .20]) * hd, 'shell', n=18, m=20, sq=2.5, bias=-.04)
    b.loft([h(0, -.28, .1), h(0, -.32, .6), h(0, -.32, .95 if no > 1 else .78)], np.array([.44, .36, .20]) * hd, np.array([.22, .18, .10]) * hd, 'dark', n=12, m=14)
    op = (.06 * breath if no == 3 else 0) + (.3 if (pose == 'attack' and t < .6) or pose == 'hurt' else 0)
    for sd in (-1, 1):
        if no == 1: eye(b, h(sd * .52, .10, .34), (sd * .80, .16, .56), 1.55, 'amber', shut=1 if asleep else 0)
        else:
            b.ball(h(sd * .52, .10, .26), np.array([.17, .19, .24]) * hd * (1.18 if no == 1 else 1), 'soot'); e = {1: 1.0, 2: 1.0, 3: 1.35}[no]; asleep or b.ball(h(sd * (.67 if no == 1 else .66), .08, .34), [e * .7, e * .75, e * 1.2], 'ember', bias=.06)
        if no == 1: b.loft([h(sd * .30, .46, .02), h(sd * .52, .42, .34), h(sd * .50, .30, .62)], np.array([.05, .09, .04]) * hd, np.array([.05, .07, .04]) * hd, 'shell', n=12, m=12, bias=.12)
        else: b.loft([h(sd * .42, .36, -.10), h(sd * .62, .34 + .06 * (no == 1), .26), h(sd * .46, .16 + .1 * (no == 1), .66)], np.array([.12, .17, .07]) * hd * (.7 if no == 1 else 1), np.array([.10, .13, .06]) * hd * (.8 if no == 1 else 1), 'shell', n=12, m=12, bias=.14)
        if no > 1:
            J = {2: .75, 3: .95}[no]; q = [h(sd * .28, -.28, .72), h(sd * (.56 + op), -.34, .80 + J * .35), h(sd * (.46 + op), -.36, .85 + J * .75), h(sd * (.12 + op * .6), -.32, .85 + J)]; b.horn(q, np.array([.17, .17, .12, .03]) * hd, 'horn', n=16, m=12, bias=.0)
            if no == 3: b.horn([q[1] * .5 + q[2] * .5, h(sd * (.20 + op), -.30, 1.28)], .10 * hd, 'horn', n=6, m=8)
        else: b.horn([h(sd * .20, -.28, .56), h(sd * .28, -.34, .78), h(sd * .10, -.34, .90)], np.array([.10, .08, .03]) * hd, 'horn', n=8, m=8)
    # the horn: an old branding iron, forked, with fire in the fork
    hl = {1: .78, 2: 2.0, 3: 2.35}[no] * hd; th = {1: .19, 2: .21, 3: .27}[no] * hd; q0 = h(0, .30, .22); f = hl * {1: .55, 2: .34, 3: .36}[no]
    pts = [q0 + rot(np.array(v) * hl) for v in ([0, 0, 0], [0, .20, .42], [0, .56, .70], [0, .92, .70])]
    b.loft([q0 + rot(np.array([0, -.10, -.12]) * hl)] + pts, np.array([1.9, 1.5, 1.05, .82, .85]) * th, np.array([1.9, 1.65, 1.2, .9, .75]) * th, 'dark' if no > 1 else 'shell', n=26, m=18, tex=ridged(6 if no > 1 else 1), bias=.08)
    for sd in (-1, 1): b.horn([pts[-1] + rot(np.array(v) * [sd * f, f, f]) for v in ([-.05, -.10, 0], [.50, .22, .05], [.80, .95, -.10])], np.array([.88, .66, .08]) * th, 'horn', n=14, m=12, bias=.02)
    if no > 1: b.ball(pts[-1] + rot(np.array([0, .07, .02]) * hl), th * .55, 'ember', bias=-.20 + .2 * heat)
    if no == 3:
        for sd in (-1, 1):  # two horns on the shield
            q = np.array([sd * thW * .56, Y + H * .66 + up(z1), z0 + thL * .55]); b.horn([q - [0, 2, 2], q + [sd * 2.5, 2.5, 6], q + [sd * 3.5, 5.5, 14], q + [sd * 1.5, 10.5, 20]], np.array([4.6, 3.6, 2.4, .3]), 'dark', n=20, m=14, tex=ridged(5), bias=.12)
    # legs: three pairs, walking in two tripods; knees high and wide
    ll = k['leg']
    for i, (hz, fz, out) in enumerate(((zf + thL * .50, .80, .62), (zf - L * .16, -.02, .88), (zf - L * .44, -.90, .62))):
        for sd in (-1, 1):
            ph = (t + (0 if (i + (sd > 0)) % 2 == 0 else .5)) % 1; st = lf = 0
            if pose == 'walk': st = np.interp(ph, [0, .5, 1], [1, -1, 1]) * ll * .22; lf = max(0, np.sin((ph - .5) * 2 * np.pi)) * ll * .24 if ph > .5 else 0
            hip = np.array([sd * W * .55, Y - H * .45, hz]); toe = np.array([sd * (W * .62 + ll * out), .6 + lf, hz + ll * fz + st]); knee = np.array([sd * (W * .74 + ll * .52 * out), Y + H * (.34 if no > 1 else .0) + lf * .5, hz + ll * fz * .52 + st * .4]); ank = toe * [.90, 1, .93] + knee * [.10, 0, .07] + [0, ll * .07 + .6, 0]
            if pose == 'hurt' and i == 0: toe, ank = toe + [0, ll * [.34, .08][i4 % 2], ll * .10], ank + [0, ll * [.34, .08][i4 % 2], ll * .08]; knee = knee + [0, ll * .10, 0]
            if low: tk = np.array([sd * (W * .92 + ll * .34 * out), .6, hz + ll * fz * .62]); kk = np.array([sd * (W * .98 + ll * .20 * out), Y + H * .30, hz + ll * fz * .34]); toe, knee = mix(toe, tk, low), mix(knee, kk, low); ank = toe * [.90, 1, .93] + knee * [.10, 0, .07] + [0, ll * .05 + .6, 0]
            if curl: tk = np.array([sd * W * .30, Y - H * 1.55 - .6 * i, hz * .7 + ll * fz * .18]); kk = np.array([sd * W * 1.05, Y - H * 1.45, hz + ll * fz * .22]); toe, knee = mix(toe, tk, curl), mix(knee, kk, curl); ank = mix(toe, knee, .18)
            leg(b, hip, knee, ank, toe, R, no)
    # its own way of taking a blow, of falling and of sleeping
    g = L / 20
    if pose == 'attack': whole(b, spin([.06, .12, -.10, -.03][i4 % 4] * -1, 0, 0), (0, 0, -L * .6), (0, 0, [-3, -4, 7, 3][i4 % 4] * (1 + g * .5)))
    if pose == 'hurt': whole(b, spin([-.20, -.07][i4 % 2], 0, .03), (0, 0, -L * .8), (0, 0, [-4, -2][i4 % 2] * g))
    if pose == 'faint' and no < 3: whole(b, spin(0, 0, [.10, .85, 2.3, 2.85][i4 % 4]), (0, Y, 0), ground=True)
    if pose == 'faint' and no == 3: whole(b, spin([.03, .07, .10, .08][i4 % 4], 0, [.02, .06, .11, .13][i4 % 4]), (0, 0, 0), ground=True)
    if pose == 'sleep':
        if no == 1: cup(b, -17.5, 3.5, 2.9, 4.4, -1); cup(b, -15.0, 10.5, 2.6, 3.2, 0)
        if no == 2:
            for j, q in enumerate(tips):
                for k in range(3): r = .9 + .55 * k; b.ball(q + [.7 * np.sin(k * 2 + j + i4 * 2), 2.0 + 2.6 * k + 1.2 * i4, -1.0 - .9 * k], [r, r * .9, r], 'steam', group=f'puff{j}{k}')
        if no == 3: cottage(b, (-W - 13.0, 0, -3.0), -.72, i4)
    for v in b.v: v[:, 1] = np.maximum(v[:, 1], .1)
    return b
KITH = {1: dict(make=lambda p, t: beetle(1, p, t), size=(72, 56, 44), own=True, face=((0, 11.5, 11), 2.1, 36)), 2: dict(make=lambda p, t: beetle(2, p, t), size=(110, 84, 62), own=True, face=((0, 17, 14), 1.35, 36)), 3: dict(make=lambda p, t: beetle(3, p, t), size=(170, 136, 100), grow=.88, own=True, face=((0, 31, 24), .92, 36))}
