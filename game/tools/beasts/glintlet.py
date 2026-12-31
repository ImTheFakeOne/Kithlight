"""Glintlet: a loose thought from the sun. A globe of cooled sunstone with the fire still inside; the light leaks at the crown, and a ring of it goes round."""
from anatomy import *
Mat('sunstone', ['#24101a', '#472024', '#743824', '#a45a2a', '#cc8438', '#e9b25e', '#f8dc9c', '#fff6d6'], gloss=.40, lo=.20, hi=1.24, tight=.96)
Mat('sunhull', ['#1e0d16', '#3a1a1e', '#5e2e20', '#8a4a24', '#b8702f', '#dca050'], gloss=.25, lo=.20, hi=1.12)
Mat('sunlight', ['#7a2a14', '#c8561a', '#f08c26', '#fcbc4a', '#ffdf88', '#fff5cc', '#ffffff'], glow=True, lo=.08, hi=.95)
Mat('sunpit', ['#1a0a12', '#260f16', '#3a181a', '#55261e'], n=3, lo=.4, hi=.9)
LIGHT, HULL, PITS = NAMES['sunlight'], NAMES['sunhull'], NAMES['sunpit']
def glintlet(pose='idle', t=0.):
    b = Body(); w = 2 * np.pi * t; k = int(t * 4 + .01); idle, walk = pose == 'idle', pose == 'walk'; at = k if pose == 'attack' else -1; low = pose in ('sleep', 'faint'); s1 = np.sin(w)
    Y = {'idle': 14.5 + .9 * s1, 'walk': 14.5 + 1.1 * np.sin(2 * w), 'attack': [14, 15.5, 13, 14][k], 'hurt': 13, 'faint': [12, 8.6, 7.0, 6.6][k], 'sleep': 7.2 + .15 * s1}[pose]; Z = {'attack': [-1.6, -3.2, 5.5, 2.4][k], 'hurt': -2.4}.get(pose, 0)
    fire = {'idle': .5 + .14 * s1, 'walk': .56 + .1 * s1, 'attack': [.7, .95, 1.0, .6][k], 'hurt': .25, 'faint': [.4, .22, .1, .03][k], 'sleep': .18 + .05 * s1}[pose]
    nod = {'walk': .16, 'attack': [-.2, -.35, .30, .1][k], 'hurt': -.35, 'faint': [0, .2, .35, .4][k], 'sleep': .22}.get(pose, .04 * s1); roll = .10 * np.sin(w + .6) * (idle or walk) + (.22 * min(k, 2) if pose == 'faint' else 0); H = turned((0, Y, Z), nod, .10 * s1 * idle, roll); h = lambda x, y, z: H(x, Y + y, Z + z); R = 7.6
    # the fire inside, and the dark it looks out of
    b.ball(h(0, 0, -.2), [R * .84, R * .84, R * .84], 'sunlight', bias=-.50 + .74 * fire); b.ball(h(0, -.5, 3.1), [5.3, 3.3, 4.2], 'sunpit')
    def husk(az, y0, y1, half, mat, name, tip=.0, puff=1., bias=0.):
        """One leaf of the shell, along a meridian from y0 to its point at y1 (both -1..1), half wide in radians at its widest."""
        n = 9; pts, wd = [], []
        for i in range(n):
            u = i / (n - 1); y = y0 + (y1 - y0) * u; r = np.sqrt(max(0, 1 - y * y)) * R * puff * (1 + tip * u * u); pts.append(h(np.sin(az) * r, y * R * .96 * puff, np.cos(az) * r)); wd.append(max(.25, r * half * np.interp(u, [0, .35, .62, .85, 1], [1.0, 1.0, .88, .52, .05])))
        o = V(np.sin(az), .02, np.cos(az)); rib = lambda q: q['L'] + .07 * smooth(-np.abs(q['v'] - .5), -.05, -.01) - .10 * smooth(np.abs(q['v'] - .5), .17, .25) + .10 * fire * smooth(q['u'], .80, 1)
        b.loft(pts, wd, np.interp(np.linspace(0, 1, n), [0, .5, 1], [.55, .80, .28]), mat, n=26, m=20, up=tuple(h(*o) - h(0, 0, 0)), tex=rib, group=name, bias=bias)
    op = .05 * fire + {1: .06, 2: .14}.get(at, 0) - (.14 if low else 0)
    for i in range(5):                                         # the under leaves, points up
        a = (i + .5) * 2 * np.pi / 5; husk(a, -.985, -.10 - op * .6, .56, 'sunhull', f'lo{i}', puff=.97, bias=.03)
    husk(0, -.97, -.55 - op, .60, 'sunhull', 'chin', puff=1.02, bias=.05)
    for i in (2, 3, 1, 4): a = i * 2 * np.pi / 5; husk(a, .95, -.46 + op, .53, 'sunstone', f'up{i}', tip=.17, puff=1.03)
    husk(0, .95, .22 + op, .70, 'sunstone', 'hood', tip=.22, puff=1.05, bias=.03)                                                  # the front leaf is its brow
    for s in (-1, 1): sh = 1. if pose == 'sleep' or (pose == 'faint' and k > 0) else .45 if pose == 'hurt' else 0; eye(b, h(s * 2.45, -.70, 7.0), 1.36, h(s * 2.45 + s * .35, -.62, 8.0) - h(s * 2.45, -.70, 7.0), 'sunlight', 'sunpit', lid='sunpit', tilt=-s * .22, shut=sh)
    # light streams from the crown, one tongue behind another, like a crest
    for i, (z, ln, wd) in enumerate(((1.6, 5.6, 1.35), (-.4, 7.6, 1.55), (-2.4, 6.0, 1.35), (-4.0, 4.0, 1.05))):
        l_ = ln * (.40 + .75 * fire) * (1 + .12 * np.sin(w * (2 if walk else 1) + i * 1.9)); x = .5 * np.sin(w * (2 if walk else 1) - i * .9); bk = 2.4 + 2.2 * walk; y0 = R * np.sqrt(max(0, 1 - (z / R)**2)) * .92; T = [h(0, y0 - .8, z), h(x * .4, y0 + l_ * .45, z - bk * .25), h(x, y0 + l_ * .85, z - bk * .85), h(x * .6, y0 + l_, z - bk * 1.5)]
        b.loft(T, [wd * .8, wd, wd * .55, .08], [wd * 1.3, wd * 1.2, wd * .6, .08], 'sunlight', n=16, m=12, up=(0, 0, 1), group=f'fl{i}', tex=lambda q: .74 * (.4 + .6 * fire) + .28 - .62 * q['u'])
    # threads of light trail under it
    for i in range(5):
        a = i / 5 * 2 * np.pi + .3; o = V(np.sin(a), 0, np.cos(a)); ln = (10.5, 7.4, 9.4, 6.6, 8.6)[i] * (1 if not low else .4); sw = np.sin(w - .9 + i * 1.3) * (1.9 if not low else .1); q = o * 2.6 + V(0, -R * .86, 0); bk = 1.2 + 4.2 * walk
        T = [h(*q), h(*(q + o * 1.6 + V(sw * .5, -ln * .4, -bk * .25))), h(*(q + o * 1.7 + V(-sw * .7, -ln * .72, -bk * .7))), h(*(q + o * 1.0 + V(sw, -ln, -bk)))]; T = [V(p[0], max(p[1], .35), p[2]) for p in T]; b.loft(T, [.50, .40, .34, .06], None, 'sunlight', n=18, m=8, tex=lambda q_: .70 * (.4 + fire) - .55 * q_['u'])
    # the ring, with its four beads; it leans, and turns
    if pose == 'faint' and k > 1: G = turned((0, 0, 0), 0, 0, 0); c = V(0, 1.0, 0); RR = 11.2
    else: G = turned((0, 0, 0), .30 + nod * .6 + (.25 if pose == 'hurt' else 0), 0, .22 + roll + .08 * np.sin(w)); c = V(0, Y + (.2 if not low else -1.5), Z); RR = 11.6 + (.9 if at in (1, 2) else 0)
    A = np.linspace(0, 2 * np.pi, 49); b.loft([c + G(np.sin(a) * RR, 0, np.cos(a) * RR) for a in A], np.full(49, .46), np.full(49, .46), 'sunstone', n=70, m=10, bias=-.02, group='ring')
    spin = t * np.pi / 2 if (idle or walk) else .4 + .5 * max(at, 0)
    for i in range(4): a = i * np.pi / 2 + spin + .5; b.ball(c + G(np.sin(a) * RR, 0, np.cos(a) * RR), [1.15, 1.1, 1.15], 'sunlight', bias=-.50 + .5 * fire)
    return b
