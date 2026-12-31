"""Tussle: a pup made of tumbleweed. There is a storm-blue face in the middle of all that, and it does not walk anywhere: it rolls. Asleep it has blown to a stop, paws in the air."""
from anatomy import *
Mat('weed', ['#1a1110', '#3a261c', '#5f4028', '#8a6238', '#b48a50', '#d8b676', '#f2dca4'], lo=.22, hi=1.12)
Mat('weeddark', ['#0f0a0c', '#1e1416', '#33221f', '#4e3529', '#705039'], lo=.24, hi=1.12)
Mat('weedgreen', ['#121a10', '#2c3c1c', '#4e662a', '#7a9240', '#b0be66', '#dce09c'], lo=.20, hi=1.08)
Mat('stormhide', ['#0c1020', '#1a2440', '#2c3c64', '#465c88', '#6c86aa', '#9cb4c8'], gloss=.14, lo=.22, hi=1.12)
Mat('spark2', ['#20507c', '#58b4ec', '#c4f0ff', '#ffffff'], glow=True, n=4, lo=.15, hi=.9)
Mat('tusseye', ['#40240c', '#d88a1c', '#ffd458', '#fffce0'], glow=True, n=4, lo=.2, hi=.8)
Mat('tusspit', ['#06070e', '#0b0d18', '#141828', '#20263c'], n=3, lo=.5, hi=.9)
def bough(b, P, r, mat, group, bias=0., n=22): b.loft(P, r, None, mat, n=n, m=8, group=group, bias=bias)
def tussle(pose='idle', t=0.):
    b = Body(); w = 2 * np.pi * t; k = int(t * 4 + .01); s1 = np.sin(w); j = int(t * 6 + .01) % 6; walk = pose == 'walk'; at = pose == 'attack'
    spin = 2 * np.pi * t if walk else [-.5, -1.0, 2.0, 5.9][k] if at else {'hurt': -.35, 'faint': [-.3, -.7, -1.0, -1.1][k], 'sleep': -1.05 + .05 * s1}.get(pose, .05 * s1); hop = [0, 2.6, 4.2, 3.4, 1.2, 0][j] if walk else [0, 2, 6, 1.2][k] if at else 0; Z = [-2, -4, 7.5, 3][k] if at else -2 if pose == 'hurt' else 0; legs = 1. if pose in ('idle', 'hurt') else .55; R = 9.0; Y = (10.6 if pose in ('idle', 'hurt') else 9.4) + hop - (1.2 if pose == 'hurt' else 0) + .2 * s1 * (pose == 'idle')
    c = V(0, Y, Z); M = turned((0, 0, 0), spin, .10 * s1 * (pose == 'idle')); p = lambda x, y, z: c + M(x, y, z); o = lambda x, y, z: M(x, y, z)
    b.ball(p(0, 0, -.6), [R * .80, R * .78, R * .78], 'weeddark', bias=-.10)
    # hoops of dry stalk, round and round, never quite the same way
    rng = np.random.default_rng(12); A = np.linspace(0, 2 * np.pi, 15)
    for i in range(46):
        ax = unit(rng.normal(size=3)); u = unit(np.cross(ax, [.3, .9, .2])); v = np.cross(ax, u); off = rng.uniform(-.42, .42) * R; r = np.sqrt(R * R - off * off) * rng.uniform(.90, 1.04); wob = rng.uniform(.3, 1.0); a0, span = rng.uniform(0, 6.28), rng.uniform(3.2, 5.6); a = a0 + np.linspace(0, span, 13); P = [ax * off + (u * np.cos(x) + v * np.sin(x)) * r + ax * wob * np.sin(3 * x + i) for x in a]
        if any(q[2] > R * .34 and abs(q[0]) < 6.4 and -5.8 < q[1] < 6.0 for q in P): continue
        bough(b, [p(*q) for q in P], np.interp(np.linspace(0, 1, 13), [0, .1, .85, 1], [.3, .74, .56, .1]) * rng.uniform(.75, 1.25), 'weed' if i % 9 else 'weedgreen', f'h{i}', bias=rng.uniform(-.09, .09))
    for i in range(34):                                        # loose ends, thorns, a few leaves that still think it is spring
        d = unit(rng.normal(size=3))
        if d[2] > .52 and abs(d[1]) < .7: continue
        side_ = unit(np.cross(d, rng.normal(size=3))); q = d * R * .92; l = rng.uniform(2.6, 5.2); lag = side_ * l * .5; tip = q + d * l + lag
        if i % 5 == 0: lock(b, p(*q), p(*tip), 1.15, 'weedgreen', out=tuple(o(*d)), sag=.3)
        else: b.horn([p(*q), p(*(q + d * l * .6)), p(*tip)], .52, 'weed', n=9, m=7, bias=.05)
    # the face in the hollow
    f = lambda x, y, z: p(x, y, z + R * .30); nod = lambda x, y, z: f(x, y, z); fw = o(0, 0, 1)
    b.loft([f(0, .2, .6), f(0, .5, 2.8), f(0, .2, 5.0), f(0, -.9, 7.0), f(0, -1.4, 8.0)], [4.2, 4.9, 4.0, 2.4, 1.1], [3.8, 4.4, 3.6, 2.2, 1.0], 'stormhide', n=22, m=26, group='face', up=tuple(o(0, 1, 0))); b.ball(f(0, -.9, 8.0), [1.05, .8, .7], 'tusspit', bias=.3); b.loft([f(0, -2.2, 4.0), f(0, -2.9 - (1.2 if at else 0), 6.0), f(0, -2.5 - (1.4 if at else 0), 7.2)], [2.1, 1.6, .8], [.9, .7, .5], 'stormhide', n=9, m=12, bias=.10, up=tuple(o(0, 1, 0)))
    if at or pose == 'hurt': b.ball(f(0, -2.0, 6.4), [1.4, .8, 1.0], 'tusspit')
    for s in (-1, 1):
        shut = 1. if pose in ('sleep', 'faint') else .4 if pose == 'hurt' else .1; eye(b, f(s * 2.35, .9, 5.9), 1.65, o(s * .46, .08, .88), 'tusseye', 'tusspit', pupil=.42, lid='stormhide', tilt=-s * .30, shut=shut); b.loft([f(s * .7, 2.7, 6.0), f(s * 2.6, 3.7, 5.3), f(s * 4.5, 3.3, 3.4)], [.45, .8, .4], [.4, .7, .35], 'weed', n=10, m=10, bias=.06, up=tuple(fw))
        lock(b, f(s * 3.2, 3.2, 2.8), f(s * 6.2, 7.6 + .5 * s1 * (pose == 'idle'), .8), 1.7, 'stormhide', out=tuple(fw), sag=.5, thick=.4); lock(b, f(s * 2.9, 3.6, 3.4), f(s * 4.6, 8.8, 1.6), 1.2, 'weed', out=tuple(fw), sag=.5)
        for i in range(4): a = -.9 + i * .62; lock(b, f(s * np.cos(a) * 4.2, np.sin(a) * 3.8, 3.4), f(s * np.cos(a) * 8.0, np.sin(a) * 7.4 - .4, 3.0), 1.15, 'weed', out=tuple(fw), sag=.7, group=f'mn{s}{i}', bias=.05 * (-1) ** i)
        # paws: under it when it stands, tucked or waving when it rolls
        for fr in (True, False):
            hp = p(s * 3.9, -5.2, 3.0 if fr else -4.0)
            if pose in ('idle', 'hurt'): q = V(s * 4.4, 0, Z + (4.6 if fr else -4.4) + .5 * s * (1 if fr else -1)); b.loft([hp, (hp + q) / 2 + [s * .4, 0, .2], q + [0, 1.4, 0]], [2.2, 1.9, 1.6], None, 'stormhide', n=10, m=12, up=(0, 0, 1)); paw(b, q, (s * .15, 0, 1), 2.0, 'stormhide', group=f'pw{s}{fr}', toes=3, bias=.06)
            else: q = p(s * 4.6, -8.6 - 1.2 * (pose == 'sleep') - .4 * np.sin(w + s) * (pose == 'sleep'), 5.0 if fr else -5.0); b.loft([hp, q], [2.1, 1.7], None, 'stormhide', n=8, m=12, up=(.01, 0, 1)); b.ball(q + o(0, -.9, .5), [1.9, 1.6, 2.1], 'stormhide', bias=.06); [b.ball(q + o(x, -2.0, 1.2), [.55, .5, .55], 'tusspit', bias=.4) for x in (-.8, .8)]
    # sparks where it rubs against the weather
    n_ = {'idle': 2, 'walk': 4, 'attack': 6, 'hurt': 1}.get(pose, 0)
    for i in range(n_):
        a = i * 2.4 + 2 * (t * 4 // 1) * 1.3; d = V(np.cos(a), np.sin(a) * .9 + .2, -.35 + .5 * np.sin(i * 2)); d = unit(d); s_ = unit(np.cross(d, [0, .2, 1])); q = c + d * R * 1.06; Pz = [q, q + d * 1.4 + s_ * 1.0, q + d * 2.3 - s_ * .6, q + d * 4.0 + s_ * .5]; [b.loft([Pz[m], Pz[m + 1]], [.42 - .08 * m, .34 - .10 * m], None, 'spark2', n=4, m=6, bias=.3) for m in range(3)]
    if walk or at:
        for i in range(3): b.loft([[(-1) ** i * (4 + i * 2.2), max(.6, 5 + i * 5 - 2), Z - 11 - i], [(-1) ** i * (4.4 + i * 2.2), max(.6, 5.4 + i * 5 - 2), Z - 16 - 2 * i]], [.34, .05], None, 'weed', n=6, m=6, bias=.15)                                       # chaff left behind
    return b
