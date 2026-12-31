"""Musette: an owlet that hears the question first. Rose and dust, a cream face, two crooked horns of feather, a grey pearl on the brow that wakes when it thinks."""
from anatomy import *
Mat('rose', ['#1f0f1e', '#3f1e34', '#653049', '#8d4a5e', '#b56c78', '#d6979a', '#efc6c0'], lo=.22, hi=1.14)
Mat('rosedark', ['#170b18', '#2b1428', '#471f39', '#68304a', '#8b4960', '#ae6e7c'], lo=.22, hi=1.12)
Mat('cream', ['#241722', '#54404a', '#8a7070', '#b99e90', '#dfcab0', '#f5e8d0', '#fffaf0'], lo=.20, hi=1.10)
Mat('beak', ['#1b1016', '#4c2f24', '#8a5c30', '#c89446', '#f0cd84'], gloss=.4, lo=.2, hi=1.05, tight=.95)
Mat('owleye', ['#3a1810', '#b06a1c', '#f0b03c', '#ffe9a0'], glow=True, n=4, lo=.2, hi=.8)
Mat('owlpit', ['#0e0810', '#150c18', '#241424', '#382238'], n=3, lo=.5, hi=.9)
Mat('pearl', ['#2c2448', '#6a5aa0', '#a898d8', '#dcd4f6', '#ffffff'], glow=True, n=5, lo=.15, hi=.95)
DARK, CREAM = NAMES['rosedark'], NAMES['cream']
def wing(b, s, sh, up_, fwd, spread, lift, sweep):
    """A real wing: arm and hand bones under coverts, ten long feathers fanned from them. spread 0 folded .. 1 open; lift: up (+) or down."""
    c, sn = np.cos(lift), np.sin(lift); X = lambda x, y, z: V(*sh) + V(s * (x * c - y * sn), x * sn + y * c, z)
    el, wr, tp = X(4.6, .3, -1.6 - sweep), X(9.4, .8, 1.2 - sweep), X(13.0, .4, .2 - sweep * 1.6); b.loft([V(*sh), el, wr, tp], [1.9, 1.7, 1.25, .5], [1.3, 1.1, .9, .4], 'rose', n=22, m=14, up=(0, 1, .1), group=f'arm{s}')
    for i in range(10):
        u = i / 9; base = V(*sh) * (1 - min(u * 2, 1)) + el * min(u * 2, 1) if u < .5 else el * (1 - (u - .5) * 2) + wr * (u - .5) * 2 if u < .8 else wr * (1 - (u - .8) * 5) + tp * (u - .8) * 5; a = np.interp(u, [0, .5, .8, 1], [-1.45, -1.25, -.75, -.18]); ln = np.interp(u, [0, .5, .8, 1], [6.6, 8.0, 9.6, 8.6]); d = X(np.cos(a), .0, np.sin(a)) - V(*sh); lock(b, base - d * .3, base + d * ln + V(0, -.35 * abs(ln) * .1, 0), 1.35, 'rosedark' if i % 2 else 'rose', group=f'pr{s}{i}', sag=.25, thick=.16, out=X(0, 1, 0) - V(*sh), bias=-.03 + .03 * (i % 2), n=10)
        if i < 9: lock(b, base + V(0, .4, 0), base + d * ln * .48 + V(0, .25, 0), 1.45, 'rose', group=f'cv{s}{i % 2}', sag=.3, thick=.22, out=X(0, 1, 0) - V(*sh), bias=.04)
def musette(pose='idle', t=0.):
    b = Body(); w = 2 * np.pi * t; k = int(t * 4 + .01); s1 = np.sin(w); idle, fly = pose == 'idle', pose in ('walk', 'attack') and not (pose == 'attack' and k == 0); lie = pose in ('sleep', 'faint') and not (pose == 'faint' and k == 0)
    G = {'walk': 7.5 - .9 * np.sin(2 * w - .4), 'attack': [0, 4.5, 3.0, .6][k]}.get(pose, 0); Z = {'attack': [-1.2, -2.4, 5.5, 2.5][k], 'hurt': -2}.get(pose, 0); lean = {'walk': .62, 'attack': [-.12, -.35, .55, .2][k], 'hurt': -.22, 'faint': [.1, .5, .95, 1.1][k], 'sleep': .10}.get(pose, .02 * s1); sink = {'sleep': 2.0, 'faint': [.6, 2.4, 3.8, 4.4][k], 'hurt': .8, 'attack': [1.4, 0, 0, 0][k]}.get(pose, 0); br = s1 * (idle or pose == 'sleep')
    P = turned((0, 5.4 + G, Z), lean); p = lambda x, y, z: P(x, y + G - sink, z + Z)
    def breast(q):
        a = np.abs(q['v'] - .5); front = a < .22 + .06 * np.sin(q['u'] * np.pi); r = q['u'] * 9; bar = front & (np.abs(np.modf(r)[0] - .5 + .22 * np.cos(q['v'] * 60)) < .15) & (a < .16) & (q['u'] > .2) & (q['u'] < .74); return fur(16, 6, .03)(q), np.where(bar, DARK, np.where(front, CREAM, -1))
    b.loft([p(0, 3.6, -2.4), p(0, 5.4, -1.0), p(0, 8.8, -.1), p(0, 12.4, .2), p(0, 15.4, .7)], [1.8, 4.7, 5.9 + br * .12, 5.4, 4.0], [1.8, 4.2, 5.3 + br * .15, 4.8, 3.8], 'rose', n=32, m=34, up=tuple(p(0, 0, 1) - p(0, 0, 0)), tex=breast, group='trunk')
    for i in range(5): u = (i - 2) / 2; fan = 1.6 if fly else .8; lock(b, p(u * 1.4, 5.2, -3.4), p(u * 1.4 + u * fan * 1.5, 1.6 - (2.2 if fly else .4) + .4 * abs(u), -7.6 - (2.0 if fly else 0)), 1.35, 'rosedark' if i % 2 else 'rose', group=f'tl{i}', thick=.18, sag=.3, out=(0, 1, -.4), bias=-.02)
    # head: round, set low on the shoulders; it tilts before you have asked
    tl = {'idle': [0, .10, .42, .38][k % 4], 'walk': .05 * s1, 'sleep': .18, 'attack': [.2, 0, 0, 0][k], 'hurt': -.3, 'faint': .3 * k / 3}[pose]; nod = {'attack': [.1, -.2, .10, 0][k], 'hurt': .15, 'sleep': .34, 'faint': [.1, .25, .3, .3][k]}.get(pose, 0) - .10; q0 = p(0, 18.6, 1.3 + .8 * lean); H = turned(q0 - [0, 2, 0], nod, .12 * s1 * idle, tl); h = lambda x, y, z: H(*(q0 + V(x, y, z))); fw = tuple(h(0, 0, 1) - h(0, 0, 0))
    b.loft([h(0, -.2, -5.0), h(0, .4, -3.2), h(0, .5, -.4), h(0, .2, 2.4), h(0, 0, 3.7)], [2.0, 5.0, 6.3, 5.6, 3.6], [1.9, 4.5, 5.5, 5.0, 3.4], 'rose', n=26, m=34, group='head', tex=fur(16, 4, .035), up=tuple(h(0, 1, 0) - h(0, 0, 0)))
    for s in (-1, 1):
        # the face: two shallow dishes of cream, with a dark rim, meeting at the beak
        c = h(s * 2.45, -.1, 3.35); o = unit(h(s * .34, 0, 1) - h(0, 0, 0)); side = unit(np.cross([0, 1, 0], o)); up = np.cross(o, side); X = np.linspace(-1, 1, 11); bow = np.sqrt(np.maximum(0, 1 - X**2))
        b.loft([c + side * 3.55 * x - o * .55 for x in X], bow * 1.0, bow * 4.05, 'rosedark', n=16, m=16, up=tuple(up), group='rim'); b.loft([c + side * 3.05 * x - o * .20 for x in X], bow * .95, bow * 3.5, 'cream', n=16, m=20, up=tuple(up), group='dish', tex=lambda q, c=c, side=side, up=up: q['L'] + .02 - .10 * smooth(-np.hypot((q['p'] - c) @ side, (q['p'] - c) @ up), -2.3, -1.3))
        sh = 1. if pose == 'sleep' or (pose == 'faint' and k > 0) else .45 if pose == 'hurt' else 0; ec = c - side * s * .30 * 1 + o * .35 + up * .0; eye(b, ec, 1.62, o, 'owleye', 'owlpit', pupil=None, lid='cream', shut=sh)
        if sh < .7: b.ball(ec + o * 1.0, [.78, .84, .55], 'owlpit')
        lock(b, h(s * .7, 2.7, 4.7), h(s * 5.6, 2.3 + .7 * (s > 0), 2.4), .85, 'cream', sag=.5, thick=.5, out=fw, group=f'brow{s}', bias=.06)                                                        # the brow, a pale feather from beak to temple
        # horns of feather, one straight, one crooked
        fl = .4 * np.sin(w + s) * (idle or fly); bk = 1.8 if pose in ('hurt', 'attack') else 2.6 if lie else 0
        for j, (dx, ln, wd) in enumerate(((0, 1.0, 1.35), (1.0, .72, 1.1))): e0 = h(s * (3.3 + dx), 3.9 - dx * .5, .6); e1 = h(s * (4.9 + dx * 1.2 + bk * .4), 7.4 * ln + .8 - bk * .5, -.3 - bk * .5); e2 = h(s * (5.0 + dx * 1.6 + bk * .8) + (1.8 if s > 0 else -.4) + fl, (10.6 if s < 0 else 10.0) * ln - bk * 1.6, -1.6 - bk); b.loft([e0, e1, e2], [wd, wd * .85, .12], [wd * .55, wd * .4, .1], 'rose' if j == 0 else 'rosedark', n=12, m=12, up=fw, bias=.02)
        # wings
        if fly: beat = np.sin(2 * w) * .75 + .15 if pose == 'walk' else [0, 1.0, -.55, .5][k]; wing(b, s, p(s * 4.6, 13.2, -.6), None, None, 1, beat, .6 + .6 * (beat < 0))
        else:
            op = {'hurt': 1.6, 'faint': .6 * k, 'attack': 1.0}.get(pose, .15 * max(0, br)); b.loft([p(s * 4.7, 14.0, .4), p(s * (6.2 + op), 11.2, .2), p(s * (6.2 + op * 1.3), 7.4, -1.6), p(s * (4.6 + op * 1.4), 4.0, -4.4)], [1.5, 2.6, 2.4, .6], [1.0, 1.5, 1.3, .4], 'rose', n=22, m=18, up=tuple(p(s, .2, 0) - p(0, 0, 0)), group=f'w{s}', bias=.0)
            for i in range(5): z = 1.9 - i * 1.15; y = 9.6 - i * .55; lock(b, p(s * (6.6 + op), y, z), p(s * (5.4 + op * 1.5), y - 5.6 + i * .15, z - 3.3), 1.35, 'rosedark' if i % 2 == 0 else 'rose', group=f'f{s}{i}', sag=.45, thick=.28, out=p(s, 0, 0) - p(0, 0, 0), bias=.02)
        # feathered shanks, gold talons
        st = 0; tuck = fly; a = p(s * 2.4, 5.0, .6); f = V(s * 2.6, 0, 1.6 + Z) if not tuck else p(s * 2.2, 1.2, -1.2 if pose == 'walk' else 3.4)
        if tuck: f = f + V(0, .3 * np.sin(2 * w + s), 0)
        b.loft([a, a * .45 + f * .55 + [0, .6, 0], f + [0, .9, 0]], [2.1, 1.6, 1.0], [2.2, 1.6, 1.0], 'cream', n=12, m=14, up=(0, 0, 1), group=f'lg{s}', bias=-.05)
        for i in (-1, 0, 1): q = f + [0, .55, .2]; d = V(i * .95, 0, 1.9 - abs(i) * .35) if not tuck else V(i * .7, -1.3, .9); b.horn([q, q + d * .7 + [0, .45, 0], q + d * 1.35 + [0, -.35, 0]], [.62, .52, .08], 'beak', n=8, m=8)
    b.loft([h(0, .9, 4.6), h(0, .1, 5.6), h(0, -1.4, 5.7), h(0, -2.3, 5.0)], [.55, .95, .62, .08], [.5, .8, .6, .08], 'beak', n=14, m=12, up=fw)
    think = {'idle': .35 + .45 * max(0, s1), 'attack': [.7, 1, 1, .5][k], 'walk': .4}.get(pose, .08); b.ball(h(0, 3.5, 4.0), [.95, 1.15, .8], 'pearl', bias=-.45 + .6 * think)
    return b
