"""Parallizard: the grown chameleon, up on its hind legs behind a crest of glass, and its own likeness in cold light a step to its left. Asleep the two lie down round each other: a loner, in good company."""
from peerling import *
Mat('paraskin', ['#120c24', '#241a48', '#3b2c6e', '#594796', '#7f6cba', '#aa98d8', '#d8ccf0'], lo=.18, hi=1.20)
Mat('paraband', ['#0f0a20', '#1b133a', '#2d2158', '#44357c', '#62509e', '#8876c0'], lo=.18, hi=1.18)
Mat('parapale', ['#1c1630', '#4a4064', '#7e7294', '#b0a6bc', '#dcd4dc', '#f6f0ea'], lo=.16, hi=1.08)
Mat('paracyan', ['#0a1e30', '#164258', '#267086', '#42a2ae', '#7cd0cc', '#c4f4e8'], lo=.18, hi=1.10)
Mat('paraclaw', ['#1a1424', '#564e5e', '#a49a9c', '#ece2d0'], n=4, lo=.2, hi=1.0)
Mat('twincold', ['#2c6c94', '#24406e', '#2c5a86', '#3f86a6', '#6cc0cc', '#b4f0ea'], n=5, lo=.18, hi=.92, glow=True)
Mat('twinwarm', ['#74408c', '#3c2c66', '#5a3a80', '#8a5298', '#cc80b4', '#ffc8d4'], n=5, lo=.18, hi=.92, glow=True)
COLD, WARM = NAMES['twincold'], NAMES['twinwarm']
class Twin:
    """Draws whatever it is told to in light alone: cold above, warm towards the ground."""
    def __init__(s, b, at, top=34., keep=1.): s.b, s.at, s.top, s.keep = b, V(*at), top, keep
    def paint(s, q): y = q['p'][..., 1] / s.top; return .14 + .20 * q['L'] + .80 * smooth(1 - q['n'] @ np.array([0, LEAN, UP]), .18, .75), np.where(y + .05 * np.sin(q['p'][..., 2] * .9) > .46, COLD, WARM)
    def loft(s, P, w, h=None, mat='x', **k): k.pop('tex', None); g = k.pop('group', None); s.b.loft([V(*p) + s.at for p in P], w, h, 'twincold', tex=s.paint, group=f'tw{g}', **k)
    def ball(s, c, r, mat, **k): k.pop('tex', None); g = k.pop('group', None); s.b.ball(V(*c) + s.at, r, 'twincold', tex=s.paint, group=f'tw{g}', **k)
    def horn(s, P, r, mat, **k): k.pop('tex', None); s.b.horn([V(*p) + s.at for p in P], r, 'twincold', tex=s.paint, **k)
    def grid(s, P, mat, **k): k.pop('tex', None); g = k.pop('group', None); s.b.grid(np.asarray(P) + s.at, 'twincold', tex=s.paint, group=f'tw{g}', **k)
def bands(q):
    z = q['u']; v = np.abs(q['v'] - .5); return q['L'] + .03 * np.sin(z * 40) * np.sin(q['v'] * 30), np.where(v > .41, NAMES['parapale'], np.where((np.sin(z * 34 - v * 9) > .35) & (v < .36), NAMES['paraband'], np.where((np.hypot(np.modf(z * 5.4 + .1)[0] - .5, (v - .20) * 9) < .20), NAMES['paracyan'], -1)))
def blades(b, F, B, lit, rows):
    for i, (p, d, h, r) in enumerate(rows): f = F if i < 2 else B; a = f(*p); prism(b, a, a + (f(*(V(*p) + unit(V(*d)))) - a) * h, r, f'bl{i}', lit, mats=((PC, PR, PG), (PR, PG, PC))[i % 2], cap=.62)
def head(b, F, look, sh, gape=0., lit=.5):
    """Longer and leaner than the hatchling's; the casque sweeps up behind it."""
    jaw = lambda q: (q['L'], np.where(np.abs(q['v'] - .5) > .44, NAMES['parapale'], -1))
    b.loft([F(0, .6, -3.6), F(0, 1.6, -1.4), F(0, 1.9, 1.6), F(0, 1.1, 4.8), F(0, .4, 7.4), F(0, .2, 8.1)], [2.2, 2.9, 3.0, 2.2, 1.35, .3], [2.4, 2.8, 2.5, 1.8, 1.1, .3], 'paraskin', n=28, m=24, tex=jaw, group='head')
    b.loft([F(0, -1.0, -2.6), F(0, -1.3 - gape * .5, .8), F(0, -1.0 - gape * 1.7, 4.8), F(0, -.8 - gape * 2.3, 7.2)], [2.0, 2.5, 1.7, .6], [1.0, 1.05, .85, .4], 'parapale', n=18, m=20, group='jaw')
    if gape: b.ball(F(0, -.4 - gape * .5, 4.0), [1.7, .8 + gape * .5, 2.4], 'peerpit')
    b.loft([F(0, 3.6, 3.2), F(0, 5.4, -.4), F(0, 7.8, -4.4), F(0, 9.0, -7.4)], [.8, 1.8, 1.5, .12], [.7, 2.0, 1.9, .2], 'paraskin', n=22, m=18, tex=lambda q: q['L'] + .14 * (np.abs(q['v'] - .5) < .05), group='casque', bias=.03)
    for s in (-1, 1):
        b.loft([F(s * .7, 1.7, 7.0), F(s * 1.9, 3.0, 4.0), F(s * 2.4, 4.0, .6), F(s * 1.7, 6.0, -3.6)], [.25, .46, .55, .15], None, 'paraskin', n=18, m=10, bias=.12, group=f'keel{s}'); b.loft([F(s * 2.0, -.5 - gape * .3, -.6), F(s * 2.35, -.5 - gape * .4, 2.4), F(s * 1.35, -.2 - gape * .4, 6.4)], [.16, .22, .12], None, 'peerpit', n=12, m=8)
        d = unit(F(*look[s]) - F(0, 0, 0)); c = F(s * 2.45, 1.95, 1.7); turret(b, c, d, 1.80, 'paraskin', 'peeriris', 'peerpit', shut=sh, group=f'tur{s}'); e = unit(np.cross([0, 1, .01], d)); g = np.cross(d, e); b.loft([c + d * 1.18 + (e * np.cos(a) + g * np.sin(a)) * 1.46 for a in np.linspace(0, 2 * np.pi, 21)], [.30] * 21, None, 'paracyan', n=26, m=8, group=f'rim{s}', bias=.05)
def hand(b, wr, d, up_, r, group, grip=0.):
    """Two bundles of fingers, held as if there were a branch."""
    wr, d = V(*wr), unit(V(*d)); u = unit(V(*up_)); b.ball(wr + d * r * .3, [r * .92] * 3, 'paracyan', group=group)
    for k in (-1, 1):
        e = wr + d * r * 2.3 + u * k * r * (1.35 - grip); m_ = wr + d * r * 1.3 + u * k * r * (1.15 - grip * .4); b.loft([wr + d * r * .3, m_, e], [r * .7, r * .66, r * .34], None, 'paracyan', n=10, m=12, group=f'{group}{k}'); b.horn([e - d * r * .1, e + d * r * .55 - u * k * r * .15, e + d * r * .8 - u * k * r * .6], r * .26, 'paraclaw', n=6, m=7, tip=.1)
def standing(b, pose, t, k, lit):
    w = 2 * np.pi * t; s1 = np.sin(w); idle, walk = pose == 'idle', pose == 'walk'; at = k if pose == 'attack' else -1; fa = k if pose == 'faint' else -1
    dn = {'hurt': 1.6, 'faint': [1.0, 4.5, 8.8, 9.4][k], 'attack': [1.6, 2.4, 1.0, .6][k]}.get(pose, 0.); lean = {'attack': [-.06, -.14, .48, .20][k], 'hurt': -.12, 'faint': [.12, .45, .95, 1.02][k], 'walk': .12 + .04 * np.sin(2 * w)}.get(pose, .025 * s1); Y = -dn + .3 * s1 * idle + .4 * np.sin(2 * w) * walk; Z = {'attack': [-.8, -1.4, 3.0, 1.0][k], 'hurt': -1.4}.get(pose, 0) + .5 * np.sin(2 * w + .6) * walk
    T = turned((0, 13, -4), lean, .05 * s1 * walk, {'faint': [0, .05, .14, .18][k]}.get(pose, .05 * s1 * walk)); B = lambda x, y, z: T(x, y, z) + V(0, Y, Z)
    b.loft([B(0, 9.6, -8.4), B(0, 11.4, -6.6), B(0, 14.6, -4.6), B(0, 19.4, -2.2), B(0, 23.8, .6), B(0, 27.0, 3.4), B(0, 29.0, 5.6)], [1.7, 2.8, 3.4, 3.2, 2.9, 2.0, 1.9], [2.0, 3.6, 5.0, 4.8, 4.0, 2.7, 2.3], 'paraskin', n=40, m=30, up=(0, .6, -1), tex=bands, group='trunk')
    nod = {'attack': [.0, -.10, -.42, -.12][k], 'hurt': -.22, 'faint': [0, -.12, -.45, -.50][k], 'walk': -.10}.get(pose, .0) + .03 * np.sin(w + .5); N = turned((0, 0, 0), nod, .10 * np.sin(w + .7) * idle); F = lambda x, y, z: B(*(V(0, 30.4, 6.0) + N(x, y, z)))
    a_ = .5 * np.sin(w); look = {-1: V(-.80, .02 + .1 * s1, .62), 1: V(.80, .02 + .1 * s1, .62 + .2 * a_)}; sh = 0.
    if at >= 0: look = {s: V(s * .40, -.02, 1) for s in (-1, 1)}
    if pose == 'hurt': look, sh = {s: V(s, .1, -.1) for s in (-1, 1)}, .45
    if fa >= 0: sh = [.2, .6, 1, 1][k]
    head(b, F, look, sh, {0: 0, 1: .3, 2: 1., 3: .4}.get(at, .25 if pose == 'hurt' else 0), lit)
    for s in (-1, 1):
        f_, l_, fo = gait(t, .5 * (s > 0), 3.4, 3.0) if walk else (0, 0, 0); sp = 1 + .055 * dn; hip = B(s * 2.4, 12.6, -5.0); foot = V(s * 4.4 * sp, .2 + l_, -2.8 + f_ + Z * .2); kn = V(s * (6.2 + .28 * dn), max(8.6 - .55 * dn + fo * 1.6, 2.4), 1.6 + f_ * .5 + fo * 1.2 + .1 * dn); limb(b, hip, kn, foot, 1.62, 'paraskin', 'paracyan', 'paraclaw', f'hl{s}', tex=None, ahead=(s * .3, 0, 1))
        # the arms: one held out along a branch that is not there, one drawn up before the chin
        sh_ = B(s * 2.3, 23.6, 1.4); sway = .35 * np.sin(w + s)
        el, wr, d, u, g = (B(-5.6, 19.4, 3.4), B(-5.2, 20.6 + sway, 9.6), (-.1, .10, 1), (.5, 1, 0), 0.) if s < 0 else (B(5.8, 20.0, 3.0), B(3.0, 24.2 + sway, 8.4), (-.45, .75, .6), (1, .2, .3), .3)
        if walk: q = np.sin(w + (0 if s < 0 else np.pi)); el, wr, d, u = B(s * 5.6, 19.4, 2.6 + q), B(s * 4.8, 18.6 + .8 * q, 8.0 + 2.2 * q), (0, -.1, 1), (s * .5, 1, 0)
        if at >= 0: el, wr = [(B(s * 6.6, 20.4, .6), B(s * 6.8, 23.6, 5.4)), (B(s * 7.4, 22.6, -.8), B(s * 8.6, 28.0, 2.8)), (B(s * 5.6, 23.6, 6.4), B(s * 3.8, 25.6, 13.0)), (B(s * 5.8, 20.6, 4.0), B(s * 4.8, 21.4, 9.8))][at]; d, u, g = [(0, .3, 1), (s * .2, .7, .7), (-s * .2, .15, 1), (0, .1, 1)][at], (s * .4, 1, 0), [.2, -.2, .5, .1][at]
        if pose == 'hurt': el, wr, d, u = B(s * 5.6, 21, 3.6), B(s * 2.6, 27.4, 11.6), (-s * .3, .9, .3), (s, 0, .2)
        if fa > 0: q = [0, .5, 1, 1][k]; el = el * (1 - q) + V(s * 8.4, 2.6, wr[2] * .55) * q; wr = wr * (1 - q) + V(s * 7.0, 1.3, wr[2] * .8 + 5) * q; d, u = (s * .1, -.1 * (1 - q), 1), (s, .2, 0)
        el[1], wr[1] = max(el[1], 1.4), max(wr[1], 1.2); b.loft([sh_, sh_ * .5 + el * .5, el], [2.1, 1.65, 1.15], None, 'paraskin', n=14, m=14, up=(0, .1, 1), group='trunk'); b.ball(el, 1.18, 'paraskin', group=f'fl{s}'); b.loft([el, el * .5 + wr * .5, wr], [1.18, 1.10, .84], None, 'paraskin', n=12, m=14, up=(.1, 1, 0), group=f'fl{s}', bias=.04); b.loft([el * .35 + wr * .65, wr], [1.10, .95], None, 'paracyan', n=7, m=12, group=f'fc{s}'); hand(b, wr, d, u, 1.12, f'hd{s}', g)
    # tail: down to the ground, along it, and wound up at the end
    lo = {'faint': [.1, .4, .8, .9][k], 'attack': [0, .15, .4, .1][k]}.get(pose, 0.); r0 = B(0, 10.4, -7.6); R0 = 4.8 - .6 * lo; c = V(1.0 * np.sin(w) * (idle or walk), R0 + 1.2, -21.5 - 2 * lo); C = coil(c, R0, .9 + 1.6 * lo, 1.7 - .7 * lo, np.pi * .92, slip=1.2, n=28); C = [V(p[0], p[1], 2 * c[2] - p[2]) for p in C]; C = [V(p[0], max(p[1], 1.0), p[2]) for p in C]
    P = [r0, V(r0[0], r0[1] * .62 + .6, -11.6), V(0, max(r0[1] * .26, 1.6), -15.4)] + [V(*p) for p in C]; tw = np.interp(np.linspace(0, 1, len(P)), [0, .12, .55, 1], [2.0, 1.55, .92, .34]); m_ = len(P)
    for g, (i0, i1) in enumerate(((0, 19), (17, m_))): b.loft(P[i0:i1], tw[i0:i1], None, 'paraskin', n=46, m=14, up=(1, 0, 0), group=f'tail{g}', tex=lambda q, i0=i0, i1=i1: (lambda u: (q['L'], np.where((np.sin(u * 52) > .4) & (u < .74), NAMES['paraband'], np.where(u > .82, NAMES['paracyan'], -1))))((i0 + q['u'] * (i1 - 1 - i0)) / (m_ - 1)))
    blades(b, F, B, lit, [((0, 5.6, -1.2), (0, 1.5, -.8), 6.0, 1.25), ((0, 7.4, -4.4), (0, 1.1, -1.1), 7.2, 1.35), ((0, 25.6, -2.6), (0, .8, -1.3), 7.4, 1.5), ((0, 21.6, -5.6), (0, .7, -1.4), 8.4, 1.65), ((0, 17.4, -8.2), (0, .6, -1.5), 6.6, 1.45), ((0, 13.6, -9.2), (0, .5, -1.6), 4.4, 1.15)])
    if at in (2, 3): L_ = 15. if at == 2 else 4.; a, e = F(0, -.3, 6.4), F(0, -.6, 7.6 + L_); b.loft([a, a * .5 + e * .5 + V(0, -.3, 0), e], [.70, .55, .66], None, 'peertongue', n=20, m=10, group='tongue'); b.ball(e, [1.5, 1.4, 1.8], 'pcyan', bias=.12)
def curled(b, s, br, lit):
    """Lying down, half of a ring: its chin comes to rest on the other one's tail."""
    M = turned((0, 0, 0), 0, 0 if s > 0 else np.pi); R = 11.6; P = lambda a, r, y: M(np.sin(a) * r, y, np.cos(a) * r)
    A = np.linspace(.05, 2.35, 9); b.loft([P(a, R, y) for a, y in zip(A[::-1], [2.6, 3.2, 3.9, 4.3, 4.4, 4.2, 4.0, 4.2, 4.4])], np.array([1.7, 2.7, 3.3, 3.5, 3.4, 3.1, 2.7, 2.2, 1.9]), np.array([1.9, 2.8, 3.7, 4.1 + br, 4.2 + br, 3.9 + br, 3.3, 2.6, 2.2]), 'paraskin', n=40, m=28, tex=bands, group='trunk')
    a0 = -.12; f = P(a0 - .5, R - .4, 0) - P(a0, R, 0); fw = unit(f); sd = V(fw[2], 0, -fw[0]); o = P(a0, R, 4.2 + br * .5); F = lambda x, y, z: o + sd * x + V(0, y * .88 + .47 * z, 0) + fw * (z * .88 - y * .47); head(b, F, {q: V(q * .8, -.1, .6) for q in (-1, 1)}, 1., 0., lit)
    for a, r_, y in ((.55, 1, 0), (1.95, 1.1, 0)): h, kn, ft = P(a, R + 2.0, 4.2), P(a - .08, R + 5.0, 4.6), P(a - .36, R + 4.8, .3); limb(b, h, kn, ft, 1.35 * r_, 'paraskin', 'paracyan', 'paraclaw', f'cl{a}', ahead=tuple(P(a - .8, R, 0) - P(a - .36, R, 0)))
    A = np.linspace(2.35, 4.3, 13); b.loft([P(a, R + 1.2 * np.sin((a - 2.35) * 1.1) + 1.2, max(2.4 - .9 * i / 6, 1.0)) for i, a in enumerate(A)], np.linspace(1.75, .45, 13), None, 'paraskin', n=36, m=14, group='tail', tex=lambda q: (q['L'], np.where((np.sin(q['u'] * 34) > .4) & (q['u'] < .7), NAMES['paraband'], np.where(q['u'] > .8, NAMES['paracyan'], -1))))
    for i, (a, h, r) in enumerate(((.75, 4.6, 1.2), (1.12, 5.8, 1.4), (1.5, 5.2, 1.35), (1.86, 4.0, 1.15), (2.18, 2.8, .9))): p = P(a, R, 7.6 - .6 * abs(i - 1.5)); prism(b, p, P(a + .22, R + .8, 7.4 + h * .9), r, f'cb{i}', lit)
def parallizard(pose='idle', t=0.):
    b = Body(); w = 2 * np.pi * t; k = int(t * 4 + .01); s1 = np.sin(w); lit = {'attack': [.45, .8, 1.0, .5][k], 'hurt': .15, 'faint': [.35, .2, .08, .02][k], 'sleep': .22 + .08 * s1}.get(pose, .42 + .12 * s1)
    if pose == 'sleep': curled(b, 1, .15 * s1, lit); curled(Twin(b, (0, .02, 0), .01), -1, -.15 * s1, lit); return b
    standing(b, pose, t, k, lit)
    # the likeness: a step to the left, and a moment out of time
    off = {'idle': (5.6 + .5 * np.sin(w + 1), 0, -2.6), 'walk': (5.4, 0, -3.0), 'attack': [(5.4, 0, 1), (4.0, 0, 9.0), (5.6, 0, -6.0), (5.6, 0, -3)][k], 'hurt': (9.5, 0, -4.6), 'faint': [(7, 0, -3), (3.4, 0, -1.6), None, None][k]}[pose]
    if off is not None: kk = {'attack': min(k + 1, 3) if k < 2 else k}.get(pose, k); standing(Twin(b, off), pose, kk / 4 if pose in ('attack', 'faint') else (t - .09) % 1, kk, lit)
    return b
