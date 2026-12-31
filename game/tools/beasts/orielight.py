"""Orielight: the windows of a chapel that floated away. Four lancets of leaded glass on a body of lead and old silver, and the rose window for a tail. When it rests it stands on the ground and folds its glass together, and is a window again."""
from anatomy import *
Mat('lead', ['#0c0d14', '#1c1f2a', '#30343f', '#4a4e58', '#6c6f75', '#969690', '#c4c0b0'], gloss=.30, lo=.22, hi=1.12, tight=.96)
Mat('silver', ['#14161f', '#363c4a', '#5c6574', '#8b949c', '#bcc2c0', '#eceade'], gloss=.45, lo=.22, hi=1.08, tight=.95)
Mat('chapelstone', ['#1a181e', '#3c3840', '#625c60', '#8c8480', '#b8ae9e', '#dcd2bc'], lo=.22, hi=1.12)
glass = lambda n, *c: Mat(n, list(c), glow=True, n=6, lo=.12, hi=.95)
glass('gblue', '#141c40', '#1f3f86', '#2f6fb8', '#62aede', '#b8e4f8'); glass('ggold', '#40200f', '#a8641c', '#e8a430', '#fcd870', '#fff6cc'); glass('gred', '#360e18', '#8a1c2c', '#c8383c', '#f07860', '#ffd0b0'); glass('ggreen', '#0f2c26', '#1f6a50', '#3ea474', '#88d8a0', '#dcfcd8')
Mat('orieye', ['#142a40', '#4aa8d8', '#c0f0ff', '#ffffff'], glow=True, n=4, lo=.2, hi=.8)
Mat('oripit', ['#07080e', '#0c0d16', '#161823', '#232634'], n=3, lo=.5, hi=.9)
GB, GG, GR, GN, LEAD, ST = (NAMES[n] for n in ('gblue', 'ggold', 'gred', 'ggreen', 'lead', 'chapelstone'))
H1 = lambda a, b: np.modf(np.abs(np.sin(a * 12.9898 + b * 78.233)) * 43758.5453)[0]
def lancet(at, ex, ey, L, W, lit, t, seed=0, foot=False):
    """Leaded glass of a pointed window, measured in its own plane: along ex, across ey."""
    w = 2 * np.pi * t
    def f(q):
        d = q['p'] - at; x, y = d @ ex, d @ ey; hw = W * np.interp(x / L, [0, .10, .58, .82, 1.0], [.45, 1, 1.04, .66, 0]); edge = hw - np.abs(y); r = np.floor(x / 3.1 + .35 * (y > 0)); xx = np.modf(x / 3.1 + .35 * (y > 0))[0]; mid = np.abs(y) < .24; bar = (np.minimum(xx, 1 - xx) * 3.1) < .24; disc = np.hypot(x - L * .63, y) < W * .46; rim = np.abs(np.hypot(x - L * .63, y) - W * .46) < .26; h = H1(r + seed, np.sign(y)); frame_ = edge < .50
        m = np.where(h < .42, GB, np.where(h < .62, GG, np.where(h < .80, GN, GR))); m = np.where(disc, GG, m); m = np.where(disc & (np.hypot(x - L * .63, y) < W * .20), GR, m); lead = frame_ | rim | ((mid | bar) & ~disc); glow = .34 + .34 * lit + .18 * (h - .5) + .20 * np.sin(x * .32 - w + seed) * lit + .06 * (y > 0); return np.where(lead, q['L'] * .8 + .12, glow), np.where(lead, LEAD, m)
    return f
def pane(b, root, ex, ey, L, W, lit, t, seed=0, group=None):
    """One window: a thin pointed sheet, seen through from both sides."""
    at, ex, ey = V(*root), unit(V(*ex)), unit(V(*ey)); n_ = np.cross(ex, ey); u = np.linspace(0, 1, 34); hw = W * np.interp(u, [0, .10, .58, .82, .93, 1.0], [.45, 1, 1.04, .66, .34, .02]); v = np.linspace(-1, 1, 21); P = at + (u[:, None] * L)[..., None] * ex + (hw[:, None] * v[None])[..., None] * ey + (np.sin(u * np.pi)[:, None] * .5)[..., None] * n_; tex = lancet(at, ex, ey, L, W, lit, t, seed); b.grid(P, 'lead', tex=tex, group=group); b.grid((P - n_ * .55)[:, ::-1], 'lead', tex=tex, group=group)
    E = np.vstack([P[:, 0], P[::-1, -1]]); b.loft(E[::3], [.42] * len(E[::3]), None, 'lead', n=46, m=8, group=group, up=tuple(n_), bias=.10)
def rose(b, c, n_, up_, R, lit, t, turn_=0.):
    """The rose window: twelve petals of glass round an eye of gold, in a ring of silver."""
    c, n_ = V(*c), unit(V(*n_)); s = unit(np.cross(V(*up_), n_)); u = np.cross(n_, s); w = 2 * np.pi * t
    def f(q):
        d = q['p'] - c; x, y = d @ s, d @ u; r, a = np.hypot(x, y) / R, np.arctan2(y, x) + turn_; k = np.modf((a / (2 * np.pi) + 2) * 12)[0]; seg = np.floor((a / (2 * np.pi) + 2) * 12) % 12; k2 = np.modf((a / (2 * np.pi) + 2) * 6 + .5)[0]; e = np.abs(k - .5) * 2; petal = (r > .40) & (r < .86 - .12 * e**3); inner = (r > .17) & (r < .36); eye_ = r < .13; lead = ~(petal | inner | eye_) | (petal & (np.minimum(k, 1 - k) * r * 2 * np.pi * R / 12 < .20)) | (inner & (np.minimum(k2, 1 - k2) * r * 2 * np.pi * R / 6 < .20)); m = np.where(eye_, GR, np.where(inner, GG, np.where(seg % 3 == 0, GN, np.where(seg % 3 == 1, GB, GR if False else GB)))); m = np.where(petal & (seg % 4 == 2), GG, m); return np.where(lead, q['L'] * .8 + .12, .40 + .34 * lit + .20 * np.sin(a * 2 - w) * lit * petal), np.where(lead, LEAD, m)
    rr = [.02, .3, .6, .9, 1.0]; A = np.linspace(0, 2 * np.pi, 49)
    for sg in (1, -1): P = np.array([[c + (s * np.cos(a) + u * np.sin(a)) * R * r_ + n_ * sg * .42 for a in A[::sg]] for r_ in np.linspace(.01, 1, 16)]); b.grid(P, 'lead', tex=f, group='rose')
    b.loft([c + (s * np.cos(a) + u * np.sin(a)) * (R + .35) for a in A], [.95] * 49, [1.0] * 49, 'silver', n=70, m=10, up=tuple(n_), group='rosering')
    for i in range(12): a = i * np.pi / 6 - turn_; b.ball(c + (s * np.cos(a) + u * np.sin(a)) * (R + 1.2), .72, 'silver', bias=.05)
def window(t, sleeping, tip=0.):
    """At rest: three lancets and the rose above them, standing on their own sill."""
    b = Body(); w = 2 * np.pi * t; lit = .75 + .25 * np.sin(w) if sleeping else .15; M = turned((0, 0, 0), -.02 + tip); m = lambda x, y, z: M(x, y, z); ey, ez = M(1, 0, 0), M(0, 0, 1)
    for i, (x, L, y0) in enumerate(((-8.2, 21, 3.4), (0, 24, 3.4), (8.2, 21, 3.4))): pane(b, m(x, y0, 0), M(0, 1, 0), ey, L, 3.7, lit, t + i * .3, i * 3, group=f'p{i}')
    rose(b, m(0, 32.6, 0), ez, M(0, 1, 0), 7.0, lit, t, .2 * np.sin(w) * 0)
    arch = [m(-12.8, 1.4, 0), m(-12.9, 18, 0), m(-11.4, 28, 0), m(-7.0, 37, 0), m(0, 43.6, 0), m(7.0, 37, 0), m(11.4, 28, 0), m(12.9, 18, 0), m(12.8, 1.4, 0)]; b.loft(arch, [1.25] * 9, [1.6] * 9, 'lead', n=70, m=12, sq=2.8, up=tuple(ez), bias=.06, group='arch')
    for x in (-4.1, 4.1): b.loft([m(x, 2.6, .2), m(x, 14, .2), m(x, 23.5, .2)], [.8, .7, .5], [.95, .85, .6], 'lead', n=18, m=10, up=tuple(ez), bias=.05)
    b.loft([m(-15, 1.4, 0), m(0, 1.4, 0), m(15, 1.4, 0)], [2.6] * 3, [1.5] * 3, 'chapelstone', n=20, m=14, sq=4, up=(0, 1, 0)); b.loft([m(-13.4, 3.4, 0), m(0, 3.4, 0), m(13.4, 3.4, 0)], [1.9] * 3, [.8] * 3, 'chapelstone', n=20, m=14, sq=4, up=(0, 1, 0), bias=.08)
    b.horn([m(0, 43, 0), m(0, 46, 0), m(0, 49, 0)], [1.0, .8, .08], 'silver', n=8, m=8)
    for s in (-1, 1): eye(b, m(s * 2.1, 41.0 - .0, 1.4), .8, ez + V(s * .3, 0, 0), 'orieye', 'oripit', lid='lead', shut=1. if sleeping else 1.)                                      # its eyes, shut, in the point of the arch
    return b
def orielight(pose='idle', t=0.):
    w = 2 * np.pi * t; k = int(t * 4 + .01)
    if pose == 'sleep': return window(t, True)
    if pose == 'faint' and k == 3: return window(0, False)
    b = Body(); s1 = np.sin(w); idle, walk = pose == 'idle', pose == 'walk'; lit = {'idle': .62 + .25 * s1, 'walk': .8, 'attack': [.7, 1.1, 1.3, .7][k], 'hurt': .3, 'faint': [.45, .3, .2][min(k, 2)]}[pose]
    Y = {'idle': 21 - 1.0 * np.sin(w - .5), 'walk': 21.5 - 1.2 * np.sin(2 * w - .5), 'attack': [22, 25, 19, 20][k], 'hurt': 19, 'faint': [18, 11, 6][min(k, 2)]}[pose]; Z = {'attack': [-2.4, -5, 8.5, 3.6][k], 'hurt': -3.6}.get(pose, 0); tilt = {'idle': .98, 'walk': .78, 'attack': [1.05, 1.25, .30, .6][k], 'hurt': 1.15, 'faint': [.8, .4, .1][min(k, 2)]}[pose]; B = turned((0, Y, Z), -tilt); p = lambda x, y, z: B(x, Y + y, Z + z)
    beat = {'idle': .16 + .30 * np.sin(w), 'walk': .10 + .55 * np.sin(2 * w), 'attack': [.5, .95, -.55, -.1][k], 'hurt': .7, 'faint': [.3, -.2, -.35][min(k, 2)]}[pose]
    # a long body of turned lead, jointed like a candlestick
    jo = lambda n: lambda q: q['L'] - .22 * smooth(np.abs(np.modf(q['u'] * n)[0] - .5) * 2, .74, .95) + .06 * np.cos(q['u'] * n * 2 * np.pi)
    curl = 1.0 * np.sin(w - 1) * (idle or walk); q1 = p(0, .2, -4.0); T = [p(0, .2, -3.0), q1 + unit(p(0, 0, -1) - p(0, 0, 0)) * 4.0, q1 + V(0, -6.0 * np.sin(tilt) + 1.0, -8.4), q1 + V(0, 1.0 + curl * .4, -13.0), q1 + V(0, 11.5 + curl, -13.6)]; b.loft(T, [2.6, 1.7, 1.35, 1.1, .9], None, 'lead', n=40, m=16, tex=jo(9), bias=.06)
    b.loft([p(0, 0, -4.6), p(0, .7, -1.6), p(0, .8, 2.4), p(0, .4, 5.6)], [2.0, 3.8, 3.9, 2.2], [2.0, 3.8, 3.8, 2.2], 'silver', n=22, m=26, group='chest', tex=lambda q: q['L'] - .18 * smooth(-np.abs(np.abs(q['v'] - .5) - .16), -.02, -.006) - .14 * smooth(-np.abs(q['u'] - .45), -.03, -.01))
    e = T[-1]; ax = unit(p(0, .35, -1) - p(0, 0, 0)); rose(b, e + V(0, 7.6, .4), V(0, .22, 1), V(0, 1, -.2), 7.8, lit, t, w / 12 if idle or walk else .3 * k)
    # head: a small helm with a pointed visor
    q0 = p(0, 1.0, 5.6) + V(0, .4, 2.6 * np.sin(tilt)); H = turned(q0, {'attack': [.1, -.1, .3, .1][k], 'hurt': .2}.get(pose, .16), .14 * s1 * idle); h = lambda x, y, z: H(*(q0 + V(x, y, z) * 1.08)); fw = h(0, 0, 1) - h(0, 0, 0)
    b.loft([h(0, 0, -2.4), h(0, .6, -.6), h(0, .5, 1.8), h(0, -.7, 4.2), h(0, -1.7, 5.8)], [1.9, 3.1, 3.0, 1.9, .3], [1.9, 2.9, 2.8, 1.8, .3], 'silver', n=24, m=24, group='head', tex=lambda q: q['L'] - .2 * smooth(-np.abs(q['v'] - .5), -.02, -.006) * (q['u'] > .3)); b.loft([h(-2.2, 2.6, .6), h(0, 3.7, 1.6), h(2.2, 2.6, .6)], [.5, .9, .5], [.4, .6, .4], 'lead', n=12, m=10, up=tuple(fw))
    for s in (-1, 1):
        b.ball(h(s * 2.3, .6, 1.7), [1.3, 1.4, 1.4], 'oripit', bias=-.1); eye(b, h(s * 2.5, .75, 2.7), 1.45, h(s * .62, .05, .8) - h(0, 0, 0), 'orieye', 'oripit', tilt=-s * .3, shut=.5 if pose == 'hurt' else .9 if pose == 'faint' and k > 0 else .1); fl = .5 * np.sin(w + 1 + s) ; b.loft([h(s * .9, 3.0, 1.4), h(s * 2.2, 5.8, 3.6), h(s * 4.4 + fl * .4, 7.2 + fl, 6.8)], [.34, .28, .18], None, 'lead', n=12, m=7, bias=.1); b.ball(h(s * 4.4 + fl * .4, 7.4 + fl, 7.0), [.75, .9, .75], 'ggold', bias=-.1 + .3 * lit)       # candles for feelers
        for z, W_, L_, sw_, up_, sd in ((3.0, 3.9, 21.5, .34, 1.0, 1), (-1.6, 3.5, 17.5, -.42, .72, 5)):
            a = beat * up_ + (.10 if z > 0 else -.02) ; ex = p(s * np.cos(a), np.sin(a), sw_) - p(0, 0, 0); ey = p(0, 0, 1) - p(0, 0, 0); ey = ey - unit(ex) * (ey @ unit(ex)); r = p(s * 2.8, 2.0, z); b.loft([p(s * 1.8, 1.6, z), r + unit(ex) * 1.2], [1.3, .9], None, 'silver', n=7, m=10); pane(b, r + unit(ex) * .8, ex, ey * s, L_, W_, lit, t + sd * .1, sd + (s > 0) * 2, group=f'wg{s}{sd}')
        for i, z in enumerate((3.4, .6, -2.0)): a0 = p(s * 1.7, -2.6, z); m1 = a0 + V(s * 2.4, -1.4, .8 - i * .9); m2 = m1 + V(s * -.4, -3.0, -.8 - .5 * i + .4 * np.sin(w + i)); m1[1], m2[1] = max(m1[1], .8), max(m2[1], .3); b.loft([a0, m1, m2], [.55, .42, .12], None, 'lead', n=12, m=8, bias=.1)
    return b
