"""Footnote: a small hunting spider out of the bottom margin. The open book on its back is its own; asleep it shuts it, and is only an old book with green markers in it."""
from anatomy import *
Mat('margin', ['#100a1c', '#1f1438', '#33205a', '#4b317e', '#6846a2', '#8d68c2', '#b796de'], lo=.20, hi=1.16)
Mat('marginlow', ['#0e0918', '#1a1130', '#2a1b4a', '#3f2a6a', '#5a3f8c', '#7a5cac'], lo=.20, hi=1.12)
Mat('limefoot', ['#16210f', '#2f4618', '#557722', '#84a834', '#b4d054', '#dcec92'], lo=.18, hi=1.06)
Mat('limeeye', ['#1c2c10', '#5c8a1c', '#a4d42c', '#e0f878'], n=3, lo=.30, hi=.72, glow=True)
Mat('inkpit', ['#0a0712', '#0e0a18', '#171024', '#2a1f3c'], n=3, lo=.4, hi=.95)
Mat('leafpage', ['#3a2a30', '#8a7460', '#b8a284', '#dcc9a4', '#f0e3c4', '#faf4e0'], lo=.16, hi=.98)
Mat('leafedge', ['#33242a', '#6e5846', '#9a8262', '#c0a880', '#dcc8a0'], lo=.20, hi=1.0)
Mat('inkline', ['#1c1426', '#2a1f3c', '#3f3154', '#5a4a6c'], n=4, lo=.3, hi=1.0)
Mat('rednote', ['#4a1028', '#8a1f48', '#b83260', '#d65a80'], n=4, lo=.3, hi=1.0)
Mat('binding', ['#22081a', '#43102e', '#6a1a44', '#962a5c', '#bf4878', '#e07c9c'], gloss=.20, lo=.20, hi=1.12)
Mat('tooling', ['#2c1a10', '#5e3c18', '#94682a', '#c69a48', '#ecd08a'], gloss=.4, lo=.20, hi=1.1)
Mat('milkfang', ['#2a2028', '#8a7c78', '#c4b8a4', '#eee6d0'], n=4, lo=.2, hi=1.0)
INK, RED, EDGE, TOOL = (NAMES[n] for n in ('inkline', 'rednote', 'leafedge', 'tooling'))
def book(b, at, M, op, W=7.4, L=6.0, fat=1.0, name='bk'):
    """An open book: at the middle of its spine, M turns it (x across, y up out of the pages, z to the reader). op 0 flat open .. 1 shut upright."""
    at = V(*at); P = lambda x, y, z=0.: at + M @ V(x, y, z); a0 = .20 + op * 1.33
    for s in (-1, 1):
        c, n = np.cos(a0), np.sin(a0); out = lambda d, up_, z=0., s=s, c=c, n=n: P(s * (d * c - up_ * n), d * n + up_ * c, z)      # d along the cover, up_ off it
        def cover(q, s=s, c=c, n=n):
            l = (q['p'] - at) @ M; d = s * l[..., 0] * c + l[..., 1] * n; z = l[..., 2]; e = np.minimum(np.abs(np.abs(z) - (L - .7)), np.abs(d - W + .5)); e = np.where((np.abs(z) > L + .1) | (d > W + .2), 9, e); corner = (d > W - 1.5) & (np.abs(z) > L - 1.3); under = q['v'] < .5
            return q['L'], np.where(under & (corner | (np.hypot(z, d - W * .5) < 1.5)), TOOL, -1)
        b.loft([out(d, -.42) for d in (-.2, W * .5, W + .7)], [L + .6] * 3, [.42] * 3, 'binding', n=14, m=20, sq=7, up=tuple(out(0, 1) - out(0, 0)), tex=cover, group=f'{name}c{s}')
        def page(q, s=s, c=c, n=n):
            l = (q['p'] - at) @ M; d = s * l[..., 0] * c + l[..., 1] * n; z = l[..., 2]; x = d if s > 0 else W - d + .4; top = np.abs(q['v'] - .5) < .235; m = np.full(d.shape, -1); r = np.floor((z + L) / 1.62); f = np.modf((z + L) / 1.62)[0]
            ends = np.array([5.0, 5.6, 4.6, 5.4, 3.4, 5.5, 5.0, 5.0])[np.clip(r.astype(int) + (s < 0) * 1, 0, 7)]; line = (f > .42) & (f < .98) & (r >= 0) & (r < 5) & (x > 1.5) & (x < ends + .3)
            if s > 0: pic = np.hypot((x - 4.3) / 2.1, (z + L * .42) / 2.3); line &= ~((r < 3)); m[(pic < 1) & (np.abs(x - 4.3 + .3 * z) > .28)] = RED; m[(np.abs(x - 4.3 + .3 * z) < .28) & (pic < 1.4)] = INK          # a pressed leaf, drawn in red
            m[line] = INK; m[(np.abs(z - L * .52) < .22) & (x > 1.5) & (x < 4.2)] = INK; m[(np.abs(z - L * .76) < .42) & (x > 1.5) & (x < (5.8 if s < 0 else 4.9))] = RED                       # the rule, and the footnote under it
            m[~top] = EDGE; return q['L'] + np.where(top, .10 - .30 * smooth(-d, -1.5, -.2), -.05), m
        H = fat * 1.0; hump = [out(d, H * h_) for d, h_ in ((.05, .55), (.9, 1.35), (2.6, 1.42), (5.0, 1.05), (W, .80))]
        b.loft(hump, [L] * 5, [H * k for k in (.45, .95, .95, .80, .66)], 'leafpage', n=20, m=26, sq=7, up=tuple(out(0, 1) - out(0, 0)), tex=page, group=f'{name}p{s}')
    b.loft([P(0, -.35, z) for z in (-L - .6, 0, L + .6)], [1.0] * 3, [.75] * 3, 'binding', n=10, m=12, group=f'{name}s')
def shutbook(b, y, breath=0.):
    """Asleep: a shut book lying on the ground, the eight green feet left in it as markers."""
    a = .30; M = np.array([[np.cos(a), 0, np.sin(a)], [0, 1, 0], [-np.sin(a), 0, np.cos(a)]]); P = lambda x, y_, z: M @ V(x, y_, z); W, L, T = 6.3, 8.2, 2.0 + breath
    def lid(q):
        l = q['p'] @ M; x, z = l[..., 0], l[..., 2]; top = q['v'] > 0; fr = np.maximum(np.abs(x) / (W - 1.0), np.abs(z) / (L - 1.1)); m = np.full(x.shape, -1); m[(np.abs(fr - 1) < .055)] = TOOL; m[(np.abs(x) > W - 1.7) & (np.abs(z) > L - 1.7)] = TOOL
        for sx in (-1, 1):
            for i in range(4): m[near(sx * x, z, [(.5, -.6 + .4 * i), (2.0, -2.6 + 1.7 * i), (3.4, -3.3 + 2.5 * i - (i == 1) * .6 + (i == 2) * .4)], .34, .28) > 0] = TOOL                       # a gilt spider on the cover
        m[np.hypot(x / 1.2, (z - .1) / 1.7) < 1] = TOOL; return q['L'], m
    slab = lambda y_, h, w, l, mat, **k: b.loft([P(0, y_, z) for z in (-l, -l + .1, -l * .4, l * .4, l - .1, l)], [.1, w, w, w, w, .1], [.05, h, h, h, h, .05], mat, n=30, m=28, sq=8, **k)
    lines = lambda q: q['L'] - .13 * (np.modf(q['p'][..., 1] / .85 + 9)[0] < .42)
    slab(.55, .5, W, L, 'binding', group='sb0'); b.loft([P(0, y_, 0) for y_ in (.9, 1 + T, 1.2 + 2 * T)], [W - .8] * 3, [L - .8] * 3, 'leafedge', n=16, m=36, sq=9, up=tuple(P(0, 0, 1)), tex=lines, group='sbp'); slab(1.5 + 2 * T, .55, W, L, 'binding', tex=lid, group='sb1')
    b.loft([P(-W + .1, 1.0 + T, z) for z in (-L, 0, L)], [1.1] * 3, [T + 1.0] * 3, 'binding', n=20, m=16, sq=3, tex=lambda q: (q['L'], np.where(np.abs(np.abs((q['p'] @ M)[..., 2]) - 4.4) < .5, TOOL, -1)), group='sbs')
    for i, (x, z, h) in enumerate(((-2.8, 1, .4), (-.4, 1, 1.0), (1.9, 1, .3), (4.0, 1, .8), (1, 5.0, .9), (1, 1.6, .3), (1, -1.8, 1.0), (1, -5.0, .5))):                                       # markers: four at the foot, four down the long side
        yy = 1.0 + T * (.45 + h * 1.0); e = (V(x, yy, L - .9), V(x + .1, yy - .05, L + .9), V(x + .2, max(yy - 1.5, .5), L + 2.3 + .5 * h)) if i < 4 else (V(W - .9, yy, z), V(W + .9, yy - .05, z + .1), V(W + 2.2 + .5 * h, max(yy - 1.5, .5), z + .2))
        b.loft([P(*p) for p in e], [.72, .82, .42], [.62, .70, .40], 'limefoot', n=12, m=12, group=f'mk{i}')
    for s in (-1, 1): b.ball(P(1.0 + s * 1.25, 1.0 + T * 1.0, L - .55), [.62, .30, .3], 'inkpit')
def footnote(pose='idle', t=0.):
    b = Body(); w = 2 * np.pi * t; k = int(t * 4 + .01); idle, walk = pose == 'idle', pose == 'walk'; at = k if pose == 'attack' else -1; s1 = np.sin(w)
    if pose == 'sleep': shutbook(b, 0, .10 * s1); return b
    if pose == 'faint' and k == 3: shutbook(b, 0, 0); return b
    fa = k if pose == 'faint' else -1
    Y = {'idle': 6.3 + .35 * s1, 'walk': 6.5 + .35 * np.sin(2 * w), 'attack': [5.2, 7.4, 6.0, 6.2][k], 'hurt': 4.9, 'faint': [5.2, 3.6, 2.9, 2.9][k]}[pose]; Z = {'attack': [-2.0, -2.6, 4.4, 1.6][k], 'hurt': -2.2}.get(pose, 0.)
    nod = {'attack': [.10, -.42, .10, .05][k], 'hurt': -.18, 'faint': [.05, .12, .14, .14][k]}.get(pose, 0.); T = turned((0, Y, Z - 2), nod, .0, {'faint': [0, .06, .10, .1][k]}.get(pose, .03 * np.sin(w) * walk)); B = lambda x, y, z: T(x, Y + y, Z + z)
    look_ = (lambda f: lambda x, y, z: f(x, y + 1.0, z + 1.3))(turned(V(0, .2, 2.4), .05 * np.cos(w) * idle, .16 * np.sin(w) * idle, .20 * np.sin(w) * idle)); F = lambda x, y, z: B(*look_(x, y, z))
    vel = fur(9, 6, .05)
    # the hind body, the waist, the fore body
    band = lambda q: vel(q) + .14 * (np.abs(np.modf(q['u'] * 3.4)[0] - .5) < .16) * (q['v'] > .2) * (q['v'] < .8)
    b.loft([B(0, .4, -3.2), B(0, 1.4, -4.8), B(0, 1.6, -7.6), B(0, .7, -10.4), B(0, .1, -11.6)], [1.6, 3.7, 4.5, 2.7, .5], [1.4, 3.1, 3.7, 2.3, .5], 'margin', n=22, m=22, tex=band, group='hind')
    b.loft([B(0, .1, -3.6), B(0, .8, -1.4), F(0, 1.1, 1.4), F(0, .95, 3.8), F(0, .6, 5.1)], [2.1, 3.7, 4.3, 3.9, 3.1], [1.8, 2.8, 3.2, 3.0, 2.2], 'margin', n=20, m=22, tex=vel, group='fore')
    # jaws with their milk-white fangs, feelers beside them
    gape = {0: .1, 1: .8, 2: .5, 3: .2}.get(at, .05)
    for s in (-1, 1):
        b.loft([F(s * 1.15, -.2, 4.2), F(s * 1.3, -1.3, 5.2), F(s * (1.25 + gape * .3), -2.6, 5.2 + gape)], [1.15, 1.2, .8], [1.1, 1.15, .75], 'marginlow', n=12, m=14, group=f'jaw{s}'); b.horn([F(s * (1.25 + gape * .3), -2.5, 5.4 + gape), F(s * (1.2 + gape * .2), -3.4, 5.8 + gape * 1.2), F(s * .8, -4.2, 5.3 + gape * .9)], .50, 'milkfang', n=8, m=8, tip=.15)
        q = .5 * np.sin(w * 2 + s) * (idle or walk); b.loft([F(s * 2.3, -.7, 3.8), F(s * 3.0, -.3, 6.0), F(s * 2.6, -1.9 + q, 7.4), F(s * 2.3, -3.0 + q, 7.2)], [.62, .6, .68, .4], None, 'marginlow', n=14, m=10, group=f'palp{s}'); b.ball(F(s * 2.35, -2.8 + q, 7.3), [.72, .8, .72], 'limefoot', group=f'palpt{s}')
        # eyes: a pair that looks, a small pair beside, a smaller pair behind
        sh = {'hurt': .55}.get(pose, [0, .6, 1, 1][fa] if fa >= 0 else 0)
        eye(b, F(s * 1.62, 1.55, 5.05), 1.34, F(s * 1.9, 1.85, 6.4) - F(s * 1.62, 1.55, 5.05), 'limeeye', 'inkpit', pupil=.40, lid='marginlow', tilt=-s * .10, shut=sh); b.ball(F(s * 1.62 - .45, 2.15, 5.95), [.24, .24, .2], 'milkfang', bias=.4) if sh < .5 else None
        if sh < .7: b.ball(F(s * 3.55, 1.9, 3.6), [.62, .64, .5], 'limeeye', bias=.05); b.ball(F(s * 3.0, 2.75, 1.5), [.40, .40, .40], 'limeeye', bias=0)
        lock(b, F(s * .3, 3.3, 4.6), F(s * 3.3, 3.5, 4.0), .75, 'margin', out=(0, .4, 1), thick=.6, sag=.4, group=f'brow{s}', bias=.05)
    # eight legs: thigh up to the knee, shin down, the foot dipped in green
    for s in (-1, 1):
        for i, (az, R, kn, hz) in enumerate(((.62, 12.2, 6.2, 2.0), (1.22, 11.0, 6.7, .6), (1.88, 10.9, 6.9, -.8), (2.62, 12.8, 7.0, -2.2))):
            ph = (.5 * ((i + (s > 0)) % 2) + i * .06); f, l_, fo = gait(t, ph, 2.5, 2.4) if walk else (0, 0, 0); base = B(s * 2.8, -.5, hz); g = V(s * np.sin(az) * R, .35 + l_, np.cos(az) * R - 1 + f + Z * .35 * (pose != 'attack'))
            if idle and i == 0 and s > 0: tap = max(0, np.sin(w)); g += V(-1.2 * tap, 3.6 * tap, 1.5 * tap)                    # it lifts a foot, like someone about to add a remark
            if at >= 0 and i == 0: g = [V(s * 6.4, .4, 6.5), V(s * 6.8, 14.5, 8.0), V(s * 3.4, 3.0, 16.5), V(s * 4.6, .4, 12)][at]
            if at >= 0 and i == 1: g = [V(s * 9.4, .4, 2), V(s * 9.2, 6.5, 8), V(s * 7.4, .4, 9.8), V(s * 9.6, .4, 5)][at]
            if pose == 'hurt': g = g * V(.86, 1, .86) + V(0, 0, -.6)
            if fa > 0: g *= V(*[(1, 1, 1), (1.06, 1, 1.04), (1.0, 1, .94)][fa])
            up_ = kn * (.62 if pose == 'hurt' else [1, .72, .55][fa] if fa >= 0 else 1); K = base * .50 + g * .50; K = V(K[0], max(base[1], g[1] * .8) + up_ * .62 + fo * .8, K[2]); sh_ = K * .42 + g * .58 + V(s * np.sin(az) * 1.3, .4, np.cos(az) * 1.3); r = (.90, .84, .84, .90)[i]
            b.loft([base, base * .5 + K * .5 + V(0, .7, 0), K], [r * 1.05, r * 1.15, r * .85], None, 'margin', n=14, m=12, group=f'th{s}{i}', tex=vel); b.ball(K, r * .98, 'margin', group=f'th{s}{i}')
            b.loft([K, K * .5 + sh_ * .5, sh_], [r * .86, r * .82, r * .66], None, 'marginlow', n=12, m=12, group=f'sh{s}{i}', bias=.05); b.loft([K * .12 + sh_ * .88, sh_ * .45 + g * .55, g], [r * .80, r * .80, r * .42], None, 'limefoot', n=12, m=12, group=f'ft{s}{i}')
    # the book, held up to whoever stands in front
    lift = {'attack': [.0, .1, .32, .1][k], 'hurt': .30, 'faint': [.1, .38, .72, 1][k]}.get(pose, 0.) + (.07 * np.sin(2 * w + .5) if walk else .035 * np.sin(w - .6)); a = .52 + nod * .5 - .25 * (fa >= 1); M = np.array([[1, 0, 0], [0, np.cos(a), -np.sin(a)], [0, np.sin(a), np.cos(a)]])
    book(b, B(0, 5.9 - .5 * max(fa, 0), -6.9), M, max(lift, -.1), 6.7, 5.4); b.loft([B(0, 3.6, -7), B(0, 5.8, -6.7)], [1.3, 1.0], None, 'marginlow', n=6, m=10)
    R0 = V(*B(0, 5.9, -6.9)); rb = lambda x, y, z: R0 + M @ V(x, y, z); sw = .6 * np.sin(w + 1); b.loft([rb(.1, 1.3, -5.0), rb(.1, 1.1, 0), rb(.1, 1.2, 5.5), rb(.3 + sw * .4, -.4, 6.6), rb(.5 + sw, -1.6, 6.9)], [.42] * 4 + [.5], [.16] * 5, 'limefoot', n=24, m=8, group='ribbon')
    return b
