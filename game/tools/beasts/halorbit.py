"""Halorbit: the thought has grown into a small stern sun. The husk has split into long hooked leaves, the dark of it looks out under a pointed brow, and three rings keep three different days."""
from glintlet import *
def halorbit(pose='idle', t=0.):
    b = Body(); w = 2 * np.pi * t; k = int(t * 4 + .01); idle, walk = pose == 'idle', pose == 'walk'; at = k if pose == 'attack' else -1; low = pose in ('sleep', 'faint'); s1 = np.sin(w)
    Y = {'idle': 27.5 + 1.1 * s1, 'walk': 27.5 + 1.4 * np.sin(2 * w), 'attack': [27, 30, 25, 26.5][k], 'hurt': 25.5, 'faint': [23, 16, 11.6, 11][k], 'sleep': 12 + .2 * s1}[pose]; Z = {'attack': [-2.4, -4.6, 7.5, 3.4][k], 'hurt': -3.4}.get(pose, 0)
    fire = {'idle': .52 + .14 * s1, 'walk': .58 + .1 * s1, 'attack': [.7, 1.0, 1.05, .6][k], 'hurt': .28, 'faint': [.4, .22, .1, .03][k], 'sleep': .16 + .05 * s1}[pose]
    nod = {'walk': .14, 'attack': [-.2, -.34, .28, .1][k], 'hurt': -.3, 'faint': [0, .16, .3, .36][k], 'sleep': .2}.get(pose, .04 * s1) + .06; roll = .07 * np.sin(w + .6) * (idle or walk) + (.18 * min(k, 2) if pose == 'faint' else 0); H = turned((0, Y, Z), nod, .10 * s1 * idle, roll); h = lambda x, y, z: H(x, Y + y, Z + z); R = 9.6; TALL = 1.16; dr = lambda *o: tuple(h(*o) - h(0, 0, 0))
    b.ball(h(0, 0, -.4), [R * .80, R * .94, R * .80], 'sunlight', bias=-.48 + .76 * fire); b.ball(h(0, -.6, 3.4), [7.6, 7.4, 5.5], 'sunpit')
    def husk(az, y0, y1, half, mat, name, hook=0., puff=1., bias=0., curl=0.):
        """A leaf of the shell down a meridian; near its point it stands off (hook) or bends in under (curl)."""
        n = 11; pts, wd = [], []
        for i in range(n):
            u = i / (n - 1); y = y0 + (y1 - y0) * u; r = np.sqrt(max(0, 1 - min(1, abs(y))**2)) * R * puff + hook * R * u**3; pts.append(h(np.sin(az) * r, y * R * TALL * puff - curl * u**4, np.cos(az) * r)); wd.append(max(.25, np.sqrt(max(0, 1 - y * y)) * R * half * np.interp(u, [0, .30, .55, .80, 1], [1.0, 1.0, .80, .42, .04])))
        rib = lambda q: q['L'] + .08 * smooth(-np.abs(q['v'] - .5), -.05, -.01) - .13 * smooth(np.abs(q['v'] - .5), .16, .24) + .12 * fire * smooth(q['u'], .80, 1)
        b.loft(pts, wd, np.interp(np.linspace(0, 1, n), [0, .5, 1], [.70, 1.05, .30]), mat, n=30, m=20, up=dr(np.sin(az), .02, np.cos(az)), tex=rib, group=name, bias=bias)
    op = .05 * fire + {1: .08, 2: .18}.get(at, 0) - (.16 if low else 0)
    for i in range(6): husk((i + .5) * np.pi / 3, -.985, -.12 - op * .6, .46, 'sunhull', f'lo{i}', hook=.10, puff=.96, bias=.03)
    husk(0, -.97, -.30 - op, .72, 'sunhull', 'chin', puff=1.03, bias=.05)
    for s in (-1, 1): husk(s * .72, -.97, -.22 - op, .56, 'sunhull', f'jaw{s}', puff=1.0, hook=.05, bias=.03)
    for i in (3, 2, 4, 1, 5): husk(i * np.pi / 3, .94, -.62 + op, .46, 'sunstone', f'up{i}', hook=.30 - .16 * low, puff=1.04, curl=1.0)
    husk(0, .94, .20 + op, .60, 'sunstone', 'hood', hook=.30, puff=1.07, bias=.03, curl=2.2)
    # its two lights, narrow under the brow leaf
    sh = 1. if low and not (pose == 'faint' and k == 0) else .45 if pose == 'hurt' else 0
    for s in (-1, 1):
        eye(b, h(s * 3.3, .3, 8.0), 2.05, V(*dr(s * .30, .05, 1)), 'sunlight', 'sunpit', lid='sunpit', tilt=-s * .52, shut=max(sh, .30))
    # the crown is a blade of light now, with two lower ones beside it
    for s, x0, scale in ((0, 0, 1.), (-1, -3.0, .62), (1, 3.0, .62)):
        for i, (z, ln, wd) in enumerate(((2.4, 8.0, 1.6), (0, 11.4, 1.9), (-2.6, 9.0, 1.65), (-4.8, 5.8, 1.25))[:4 if s == 0 else 3]):
            f2 = w * (2 if walk else 1); l_ = ln * scale * (.40 + .72 * fire) * (1 + .12 * np.sin(f2 + i * 1.9 + s)); x = .7 * np.sin(f2 - i * .9 + s); bk = 3.4 + 3.0 * walk; z = z - abs(s) * .8; y0 = R * TALL * np.sqrt(max(.1, 1 - (z / R)**2 - (x0 / R)**2)) * .92; T = [h(x0, y0 - 1, z), h(x0 * 1.25 + x * .4, y0 + l_ * .45, z - bk * .25), h(x0 * 1.5 + x, y0 + l_ * .85, z - bk * .85), h(x0 * 1.5 + x * .6, y0 + l_, z - bk * 1.5)]
            b.loft(T, [wd * .8 * (1 if s == 0 else .8), wd * (1 if s == 0 else .8), wd * .55, .08], [wd * 1.4, wd * 1.25, wd * .6, .08], 'sunlight', n=18, m=12, up=(0, 0, 1), group=f'fl{s}{i}', tex=lambda q: .74 * (.4 + .6 * fire) + .28 - .62 * q['u'])
    for i in range(6):
        a = i / 6 * 2 * np.pi + .3; o = V(np.sin(a), 0, np.cos(a)); ln = (19, 13, 16.5, 11.5, 18, 12.5, 15.5, 14)[i] * (1 if not low else .5); sw = np.sin(w - .9 + i * 1.3) * (2.0 if not low else .2); q = o * 2.8 + V(0, -R * TALL * .88, 0); bk = 2 + 6.5 * walk; T = [h(*q), h(*(q + o * 2.2 + V(sw * .4, -ln * .33, -bk * .2))), h(*(q + o * 2.6 + V(-sw * .8, -ln * .66, -bk * .6))), h(*(q + o * 1.4 + V(sw, -ln, -bk)))]; T = [V(p[0], max(p[1], .35), p[2]) for p in T]
        b.loft(T, [.72, .52, .42, .06], None, 'sunlight', n=26, m=8, tex=lambda q_: .72 * (.4 + fire) - .60 * q_['u'])
    # three rings, each with its own lean and pace
    down = pose == 'faint' and k > 1; turn_ = t if (idle or walk) else .12 * max(at, 0) * 3
    for j, (RR, lx, lz, beads, pace, th) in enumerate(((13.6, .52, .16, 4, .25, .62), (16.6, -.80, -.20, 3, -1 / 3, .50), (19.2, 1.02, .30, 2, .5, .42))):
        if at in (1, 2): RR += 1.5
        if down: G = turned((0, 0, 0), .06 * (j - 1), 0, .05 * (1 - j)); c = V((j - 1) * 1.2, 1.2 + j * .3, j - 1)
        else: G = turned((0, 0, 0), lx * (.45 if low else 1) + nod * .5 + (.25 if pose == 'hurt' else 0) + .05 * np.sin(w + j), 0, lz * (.45 if low else 1) + roll); c = V(0, Y, Z)
        A = np.linspace(0, 2 * np.pi, 61); b.loft([(lambda v: V(v[0], max(v[1], .6), v[2]))(c + G(np.sin(a) * RR, 0, np.cos(a) * RR)) for a in A], np.full(61, th), np.full(61, th), 'sunstone', n=90, m=9, bias=-.03 - .04 * j, group=f'ring{j}')
        for i in range(beads): a = i * 2 * np.pi / beads + turn_ * pace * 2 * np.pi + j * 1.1 + .5; v = c + G(np.sin(a) * RR, 0, np.cos(a) * RR); v[1] = max(v[1], 1.3); b.ball(v, [1.55 - .2 * j] * 3, 'sunlight', bias=-.50 + .5 * fire)
    return b
