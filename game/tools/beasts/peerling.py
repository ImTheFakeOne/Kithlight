"""Peerling: a chameleon hatchling with three young prisms along its back. Its eyes keep separate appointments; asleep they take the watch in turns, one open, one shut."""
from anatomy import *
Mat('peerskin', ['#1a1230', '#352a5c', '#574889', '#7e6eb2', '#a797d2', '#cbbfe8', '#ece6f8'], lo=.18, hi=1.16)
Mat('peerband', ['#171030', '#2c2152', '#46397c', '#6558a0', '#8779be', '#ab9fd6'], lo=.18, hi=1.14)
Mat('peerbelly', ['#241c30', '#564c60', '#8c8290', '#bcb4b4', '#e2dccc', '#f8f4e2'], lo=.16, hi=1.05)
Mat('peercyan', ['#0c2434', '#1a4c60', '#2c7c90', '#4cb0b8', '#8adcd6', '#d0f8ee'], lo=.18, hi=1.08)
Mat('peeriris', ['#4a1c10', '#c05a14', '#f09a2c', '#ffd878'], n=4, lo=.2, hi=.8, glow=True)
Mat('peerpit', ['#08060e', '#0e0a16', '#1a1426', '#2a2238'], n=3, lo=.5, hi=.95)
Mat('peertongue', ['#3a1024', '#8a2c4c', '#c4566c', '#ec9490', '#fcd0bc'], lo=.18, hi=1.05)
glass_ = lambda n, *c: Mat(n, list(c), glow=True, n=5, lo=.15, hi=.95)
glass_('pcyan', '#17405a', '#3a94b4', '#7cd4e0', '#c8f6f4', '#ffffff'); glass_('prose', '#4c1c44', '#b04a80', '#ec8caa', '#ffd0d4', '#ffffff'); glass_('pgold', '#5a2c14', '#d08430', '#f8c458', '#fff0ae', '#ffffff')
PC, PR, PG = (NAMES[n] for n in ('pcyan', 'prose', 'pgold'))
def prism(b, root, tip, r, group=None, lit=.5, mats=(PC, PR, PG), base='pcyan', cap=.80):
    """A three-sided glass crystal: each side throws another colour."""
    root, tip = V(*root), V(*tip); d = tip - root; ax = unit(d); s = unit(np.cross(ax, V(.02, .3, 1))); f = np.cross(s, ax); tri = [(s * np.cos(a) + f * np.sin(a)) * r for a in (np.pi / 2 + .5, np.pi / 2 + .5 + 2.0944, np.pi / 2 + .5 + 4.1888)]
    for i in range(3):
        p, q = tri[i], tri[(i + 1) % 3]; row = lambda u, k: np.array([root + d * u + (p * (1 - x) + q * x) * k for x in np.linspace(0, 1, 9)]); P = np.array([row(0, .8), row(.10, 1.), row(.4, 1.02), row(cap, .92), row(.93, .40), row(1., .02)]); P = np.stack([np.interp(np.linspace(0, 5, 21), range(6), P[:, a, c]) for a in range(9) for c in range(3)], 1).reshape(21, 9, 3)
        b.grid(P, base, tex=lambda q_, i=i: (.12 + .42 * lit + (.22, .02, .12)[i] + .30 * smooth(q_['u'], .45, 1.) - .10 * (np.abs(q_['v'] - .5) > .38), np.full(q_['u'].shape, mats[i])), group=f'{group}{i}')
def turret(b, c, look, r, skin, iris, pit, shut=0., group=None, tex=None):
    """A chameleon's eye: a cone of skin that turns as a whole, with a small round opening at its end."""
    c, d = V(*c), unit(V(*look)); sd = np.sign(c[0]) or 1; b.ball(c, [r * 1.02, r * 1.04, r * 1.04], skin, group=group, tex=tex)
    b.loft([c, c + d * r * .72, c + d * r * 1.06, c + d * r * 1.16], [r * .96, r * .80, r * .58, r * .50], None, skin, n=14, m=20, group=group, tex=(lambda q: q['L'] + .10 * smooth(q['u'], .6, .9)))
    if shut < .7: b.ball(c + d * r * 1.02, [r * .47, r * .47 * (1 - shut * .8), r * .47], iris); b.ball(c + d * r * 1.30, [r * .29, r * .31 * (1 - shut * .8), r * .27], pit)
    else: s = unit(np.cross([0, 1, 0], d)); u = np.cross(d, s); b.ball(c + d * r * .95, r * .54, skin, group=group); b.loft([c + d * r * (1.44 - .20 * x * x) + s * r * .72 * x - u * r * (.10 - .18 * x * x) for x in (-1, -.5, 0, .5, 1)], [.12, r * .17, r * .20, r * .17, .12], None, pit, n=10, m=8)
def mitten(b, foot, ahead, r, mat, claw, group, grip=0.):
    """Toes bound in two bundles that close on a twig like tongs."""
    f, a = V(*foot), unit(V(*ahead)); s = np.cross([0, 1, 0], a); b.ball(f + V(0, r * .95, 0), [r * .95, r * .95, r * .95], mat, group=group)
    for k, l in ((-1, 1.), (1, 1.1)):
        e = f + (s * k * .95 + a * .85) * r * 1.35 * l * (1 - grip * .4) + V(0, r * .45, 0); b.loft([f + V(0, r * .8, 0), f * .45 + e * .55 + V(0, r * .35, 0), e], [r * .75, r * .78, r * .46], [r * .7, r * .66, r * .42], mat, n=10, m=12, group=f'{group}{k}')
        for j in (-.35, .4): q = e + (s * k * .5 + a * .5) * r * .15 + (a * k - s) * r * j * .7; b.horn([q, q + (s * k * .9 + a * .8) * r * .38 - V(0, r * .22, 0)], r * .20, claw, n=5, m=6, tip=.1)
def limb(b, hip, knee, foot, r, skin, low, claw, group, body='trunk', tex=None, ahead=(0, 0, 1)):
    """Held out from the body, then straight down: hip, knee, foot."""
    h, k, f = V(*hip), V(*knee), V(*foot); wr = f + V(0, r * .8, 0)
    b.loft([h, h * .5 + k * .5 + V(0, r * .2, 0), k], [r * 1.45, r * 1.28, r * .96], None, skin, n=14, m=14, up=(0, .1, 1), group=body, tex=tex); b.ball(k, r * .98, skin, group=f'{group}k'); b.loft([k, k * .5 + wr * .5, wr], [r * .98, r * .88, r * .70], None, skin, n=12, m=14, up=(0, .1, 1), group=f'{group}k', bias=.04)
    b.loft([k * .42 + wr * .58, wr], [r * .94, r * .80], None, low, n=8, m=14, up=(0, .1, 1), group=f'{group}l', bias=.02); mitten(b, f, ahead, r * .92, low, claw, f'{group}m')
def coil(c, R0, R1, turns, a0, x=0., slip=0., n=26):
    """A flat watch-spring of a tail in the upright plane, from the outside in; a0 where it begins (0 is up, going back and down)."""
    A = np.linspace(0, turns * 2 * np.pi, n); R = np.linspace(R0, R1, n); return [V(c[0] + x * (1 - r / R0) + slip * i / n, c[1] + np.cos(a0 + a) * r, c[2] - np.sin(a0 + a) * r) for i, (a, r) in enumerate(zip(A, R))]
def peerling(pose='idle', t=0.):
    b = Body(); w = 2 * np.pi * t; k = int(t * 4 + .01); idle, walk, sleep = pose == 'idle', pose == 'walk', pose == 'sleep'; at = k if pose == 'attack' else -1; fa = k if pose == 'faint' else -1; s1 = np.sin(w); turnof = int(t * 2 + .01) % 2
    down = {'sleep': 1., 'faint': [.25, .62, 1.0, 1.0][k], 'hurt': .30, 'attack': [.22, .30, 0, .05][k]}.get(pose, 0.); Y = 7.6 - 3.9 * down + .16 * s1 * (idle or sleep) + .22 * np.sin(2 * w) * walk; Z = {'attack': [-1.6, -2.4, 1.4, .4][k], 'hurt': -1.8}.get(pose, 0.) + .5 * np.sin(2 * w + .5) * walk     # it rocks as it goes, like a leaf
    roll = {'faint': [0, .10, .34, .42][k]}.get(pose, .05 * np.sin(w) * walk); B0 = turned((0, Y, Z), {'attack': [-.10, -.16, .06, 0][k], 'hurt': -.14}.get(pose, 0), 0, roll); B = lambda x, y, z: B0(x, Y + y, Z + z)
    band = lambda q: (lambda l, z: (l + .02, np.where((np.sin(z * 1.42 + .5 * np.sin(q['p'][..., 1] * .9)) > .52) & (np.abs(q['v'] - .5) < .33), NAMES['peerband'], np.where(np.abs(q['v'] - .5) > .40, NAMES['peerbelly'], -1))))(q['L'], q['p'][..., 2] - Z)
    b.loft([B(0, -.6, -8.4), B(0, .2, -6.2), B(0, 1.3, -2.4), B(0, 1.2, 1.4), B(0, 1.2, 4.2), B(0, 2.0, 6.0)], [1.3, 2.3, 3.0, 2.9, 2.3, 2.2], [1.4, 2.7, 4.0, 3.7, 2.7, 2.5], 'peerskin', n=30, m=28, sq=2.1, tex=band, group='trunk')
    # head
    nod = {'idle': -.20 + .05 * s1, 'walk': -.14 + .05 * np.sin(2 * w), 'attack': [-.15, -.28, -.04, -.1][k], 'hurt': -.34, 'faint': [.06, .16, .22, .24][k], 'sleep': .06}[pose]; T = turned((0, 2.0, 5.0), nod, {'sleep': -.22}.get(pose, .07 * np.sin(w + .6) * idle), {'idle': .12 * np.sin(w)}.get(pose, 0)); hy = {'sleep': -1.6, 'faint': [0, -.8, -1.6, -1.7][k]}.get(pose, 0.); F = lambda x, y, z: B(*(T(x, y, z) + V(0, hy, 0)))
    gape = {0: .0, 1: .25, 2: 1., 3: .4}.get(at, .22 if pose == 'hurt' else 0)
    b.loft([F(0, 2.2, 4.4), F(0, 3.4, 6.2), F(0, 3.7, 8.8), F(0, 2.9, 11.4), F(0, 2.4, 12.9), F(0, 2.3, 13.3)], [2.3, 3.3, 3.5, 2.5, 1.5, .3], [2.5, 3.1, 2.9, 2.0, 1.2, .3], 'peerskin', n=26, m=24, tex=lambda q: (q['L'], np.where((np.abs(q['v'] - .5) > .43), NAMES['peerbelly'], -1)), group='head')
    b.loft([F(0, .7, 5.2), F(0, .5 - gape * .6, 8.4), F(0, .85 - gape * 1.7, 11.6), F(0, 1.2 - gape * 2.1, 12.7)], [2.2, 2.9, 2.0, .7], [1.0, 1.15, .9, .4], 'peerbelly', n=16, m=20, group='jaw')
    if gape: b.ball(F(0, 1.5 - gape * .5, 10.2), [2.0, .9 + gape * .4, 2.0], 'peerpit')
    for s in (-1, 1): b.loft([F(s * 2.4, .95 - gape * .4, 6.8), F(s * 2.7, 1.05 - gape * .4, 9.0), F(s * 1.7, 1.45 - gape * .4, 12.0)], [.16, .22, .12], None, 'peerpit', n=12, m=8)
    b.loft([F(0, 5.4, 9.2), F(0, 6.3, 6.4), F(0, 6.9, 4.0), F(0, 6.4, 3.2)], [1.2, 1.9, 1.3, .2], [.7, 1.4, 1.1, .2], 'peerskin', n=16, m=16, tex=lambda q: q['L'] + .13 * (np.abs(q['v'] - .5) < .05), group='casque', bias=.04)
    for s in (-1, 1): b.loft([F(s * 1.0, 3.6, 12.2), F(s * 1.9, 5.0, 10.0), F(s * 2.2, 5.9, 7.4), F(s * 1.2, 6.7, 4.2)], [.3, .46, .5, .2], None, 'peerskin', n=16, m=10, bias=.10, group=f'keel{s}')
    # the two eyes, each about its own business
    for s in (-1, 1):
        look_ = V(s * .80, .10 + .10 * s1, .62) if s < 0 else V(s * .82, .42 + .3 * np.sin(w + 1), .10 + .55 * np.cos(w)); sh = 0.
        if walk: look_ = V(-.7, .05, .75) if s < 0 else V(.85, .2 + .2 * s1, -.45 + .3 * np.cos(w))
        if at >= 0: look_ = V(s * .42, .02, 1)
        if pose == 'hurt': look_, sh = V(s, .3, -.2), .4
        if fa >= 0: look_, sh = V(s * .9, (-.1, .1, .2, .2)[k] * s, .3), (.2, .55, 1, 1)[k]
        if sleep: up = (s < 0) ^ bool(turnof); look_, sh = V(s * .85, .25 if up else -.05, .55), 0. if up else 1.
        d = (F(*look_) - F(0, 0, 0)); c = F(s * 2.75, 3.7, 8.0); turret(b, c, d, 2.15, 'peerskin', 'peeriris', 'peerpit', shut=sh, group=f'tur{s}'); u_ = unit(d)
        b.loft([c + u_ * 1.42 + (unit(np.cross([0, 1, .01], u_)) * np.cos(a) + np.cross(u_, unit(np.cross([0, 1, .01], u_))) * np.sin(a)) * 1.74 for a in np.linspace(0, 2 * np.pi, 21)], [.34] * 21, None, 'peercyan', n=26, m=8, group=f'rim{s}', bias=.05)
    # legs
    for s in (-1, 1):
        for fr in (True, False):
            f_, l_, fo = gait(t, PHASE[(fr, s)], 2.4, 2.0) if walk else (0, 0, 0); hz = 3.6 if fr else -5.0; sp = 1 + .45 * down; foot = V(s * 4.0 * sp, .2 + l_, (6.2 if fr else -5.4) + f_ + Z * .2); hip = B(s * 1.9, -.5, hz); knee = hip * .42 + foot * .58 + V(s * (1.5 + .8 * down), 1.5 + fo * .5 + .5 * down, (-1.2 if fr else 1.3)); knee[1] = max(knee[1], 1.5)
            if idle and fr and s > 0: q = max(0, s1); foot += V(.4, 2.6, 1.0) * q                                          # it thinks better of the step, and thinks again
            limb(b, hip, knee, foot, 1.12, 'peerskin', 'peercyan', 'peerbelly', f'leg{s}{fr}', ahead=(s * .25, 0, 1))
    # the tail, a watch-spring
    loose = {'faint': [.1, .4, .8, 1.][k], 'attack': [.0, .1, .5, .2][k]}.get(pose, .05 * s1 * idle); c = B(0, -1.0 + (1.2 if sleep else 0), -11.4 - loose); R0 = 4.3; c[1] = max(c[1], 5.0 - 1.9 * loose); P = coil(c, R0 * (1 + .1 * loose), .75 + 1.6 * loose, 1.55 - .7 * loose, -.5 + .12 * np.sin(w + 1) * (idle or walk), slip=1.4 + 2.5 * loose); P = [B(0, -.5, -7.4)] + P[1:]
    m_, tw = len(P), np.interp(np.linspace(0, 1, len(P)), [0, .15, .6, 1], [1.5, 1.02, .66, .30])
    for g, (i0, i1) in enumerate(((0, 19), (17, m_))): b.loft(P[i0:i1], tw[i0:i1], None, 'peerskin', n=44, m=14, up=(1, 0, 0), group=f'tail{g}', tex=lambda q, i0=i0, i1=i1: (lambda u: (q['L'], np.where((np.sin(u * 40) > .5) & (u < .72), NAMES['peerband'], np.where(u > .80, NAMES['peercyan'], -1))))((i0 + q['u'] * (i1 - 1 - i0)) / (m_ - 1)))
    # three young prisms, the middle one ahead of its age
    lit = {'attack': [.5, .9, 1.0, .6][k], 'hurt': .2, 'faint': [.4, .25, .1, .05][k], 'sleep': .22 + .08 * s1}.get(pose, .5 + .12 * s1)
    for i, (z, y, h, r) in enumerate(((2.6, 4.2, 3.6, .95), (-.6, 4.8, 5.4, 1.25), (-3.8, 3.7, 3.4, .9))): prism(b, B(0, y - .8, z), B((.5, -.4, .5)[i], y + h, z - 1.0 - .3 * i), r, f'pr{i}', lit)
    # its tongue goes out like a beam
    if at in (2, 3): L_ = 17. if at == 2 else 5.; a_, e_ = F(0, 1.9, 11.4), F(0, 1.6, 12.5 + L_); b.loft([a_, a_ * .5 + e_ * .5 + V(0, -.3, 0), e_], [.62, .50, .60], None, 'peertongue', n=20, m=10, group='tongue'); b.ball(e_, [1.3, 1.25, 1.5], 'pcyan', bias=.12)
    return b
