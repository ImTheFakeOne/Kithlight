"""Snowpip: a leveret of the high snows with a single snowdrop growing from its crown. Frightened or asleep it is a small heap of snow with a flower in it, and nothing else that you can see."""
from anatomy import *
Mat('pipfur', ['#1a2232', '#3e4e64', '#6d8296', '#9db2bf', '#c8d8da', '#e8f0ea', '#fdfdf6'], lo=.22, hi=1.10)
Mat('pipshade', ['#1c2234', '#46526a', '#76869a', '#a6b4be', '#d0d8d6', '#eceee6'], lo=.22, hi=1.12)
Mat('pipleaf', ['#0e1c1c', '#1a3a34', '#2c5e4a', '#4a8660', '#7cae7c', '#b4d4a0'], gloss=.14, lo=.20, hi=1.08)
Mat('drop', ['#2a3c44', '#7898a0', '#b4ccce', '#e0ece6', '#ffffff'], n=7, lo=.14, hi=.95)
Mat('snow', ['#3c4c62', '#8ea2b6', '#bccdd8', '#dfe9ec', '#fbfdfa'], n=7, lo=.18, hi=1.0)
Mat('pipeye', ['#1a1418', '#5a3820', '#a87038', '#f0cc88'], glow=True, n=4, lo=.2, hi=.85)
Mat('pippit', ['#0c0c14', '#14141e', '#20202e', '#30303e'], n=3, lo=.5, hi=.9)
LEAF, SHADE = NAMES['pipleaf'], NAMES['pipshade']
def snowdrop(b, root, fw, sway, big=1., droop=1.):
    """The one flower: a stalk that bends over, three long petals and the green-edged cup in them."""
    r, f = V(*root), unit(V(*fw)); T = [r, r + V(0, 4.6, 0) * big - f * .8 * big, r + V(0, 8.6, 0) * big + f * .8 * big + sway * .5, r + V(0, 9.6 * droop, 0) * big + f * 3.8 * big + sway, r + V(0, 7.6 * droop, 0) * big + f * 5.2 * big + sway]; b.loft(T, np.array([.60, .52, .46, .40, .40]) * big, None, 'pipleaf', n=24, m=9); c = T[-1]; b.ball(c, [.85 * big, .95 * big, .85 * big], 'pipleaf', bias=.05); dn = unit(T[-1] - T[-2] + V(0, -1.2, 0)); sd = unit(np.cross([0, .1, 1], f) + [1e-6, 0, 0]); sd2 = np.cross(dn, sd)
    b.loft([c, c + dn * 1.6 * big, c + dn * 2.9 * big], np.array([.7, 1.15, 1.1]) * big, None, 'drop', n=10, m=14, up=tuple(sd2), tex=lambda q: (q['L'], np.where((q['u'] > .72), LEAF, -1)))
    for i in range(3): a = i * 2 * np.pi / 3 + .4; o = sd * np.cos(a) + sd2 * np.sin(a); b.loft([c + dn * .2 * big, c + dn * 1.9 * big + o * 1.5 * big, c + dn * 3.9 * big + o * 1.9 * big, c + dn * 5.0 * big + o * 1.2 * big], np.array([.4, 1.35, 1.25, .12]) * big, np.array([.3, .45, .4, .1]) * big, 'drop', n=14, m=12, up=tuple(o), group=f'pt{i}')
    q = r + V(0, 5.0, 0) * big; lock(b, q, q + (V(0, 4.4, 0) - f * 3.2) * big, .7 * big, 'pipleaf', out=-f, sag=.4)
def heap(t, sleeping, rise=1.):
    b = Body(); w = 2 * np.pi * t; g = .25 * np.sin(w); A = np.linspace(0, 2 * np.pi, 41); prof = [(12.4, 0), (11.6, 1.0), (9.8, 2.6), (8.0, 5.0), (5.8, 7.4), (3.2, 8.9), (.05, 9.5)]; P = np.array([[[np.sin(a) * r * (1 + .07 * np.sin(3 * a + 1) + .04 * np.sin(7 * a)), (y + (g if y > 2 else 0)) * rise, np.cos(a) * r * .92 * (1 + .06 * np.cos(2 * a))] for a in A] for r, y in spline(prof, 30)]); b.grid(P[:, ::-1], 'snow', group='heap')
    for x, z, r in ((-10.6, 4.6, 2.3), (10.2, 5.4, 1.9), (8.4, -7.4, 2.2), (-6.6, 8.8, 1.6)): b.ball([x, r * .3, z], [r * 1.3, r * .8, r], 'snow', group='heap')
    for s in (-1, 1): b.loft([[s * 2.6, 8.0 * rise + g, -1.6], [s * 4.4, 11.2 * rise + g, -2.8], [s * 5.4, 13.4 * rise + g, -4.4]], [1.2, 1.35, .15], [.5, .5, .12], 'pipleaf', n=12, m=12, up=(0, .3, 1))      # only the ear tips
    snowdrop(b, (0, 8.6 * rise + g, .6), (0, 0, 1), V(.5 * np.sin(w), .2 * np.sin(w), 0), 1.12, 1. if sleeping else .7)
    b.ball([0, 3.1, 11.0], [.85, .65, .6], 'pippit', bias=.25)                                                                                # and a nose, if you look
    return b
def snowpip(pose='idle', t=0.):
    w = 2 * np.pi * t; k = int(t * 4 + .01)
    if pose == 'sleep': return heap(t, True)
    if pose == 'faint' and k > 1: return heap(0, False, [0, 0, .82, .70][k])
    b = Body(); s1 = np.sin(w); idle, walk = pose == 'idle', pose == 'walk'; br = s1 * idle; hop = {0: 0, 1: 2.4, 2: 4.6, 3: 5.0, 4: 2.6, 5: .2}[int(t * 6 + .01) % 6] if walk else [0, 0, 6.0, 1.4][k] if pose == 'attack' else 0; st = [0, .5, 1, .6, -.5, -.6][int(t * 6 + .01) % 6] if walk else [-.6, -1, 1.1, .2][k] if pose == 'attack' else 0
    low = {'hurt': 1.6, 'faint': [1.2, 3.0][min(k, 1)], 'attack': [1.2, 2.4, 0, .6][k]}.get(pose, 0); Z = {'attack': [-1.2, -2.6, 5.5, 2.4][k], 'hurt': -1.8}.get(pose, 0); Y = 6.6 + hop - low + br * .15; pt = -.10 * st if walk or pose == 'attack' else 0; B = turned((0, Y, Z), pt); p = lambda x, y, z: B(x, Y + y, Z + z)
    b.loft([p(0, -.8, -8.0), p(0, .8, -6.0), p(0, 1.5, -2.4), p(0, .8, 1.8), p(0, 1.0, 4.4)], [2.0, 5.4, 6.0 + br * .1, 5.0, 3.6], [2.0, 5.0, 5.6, 4.6, 3.8], 'pipfur', n=30, m=30, tex=lambda q: (fur(18, 5, .035)(q), np.where(np.abs(q['v'] - .5) > .37, SHADE, -1)), group='trunk'); b.ball(p(0, 1.8, -8.6), [2.3, 2.2, 1.9], 'pipfur', group='scut', bias=.08)
    nod = {'attack': [.1, .2, -.15, 0][k], 'hurt': .25}.get(pose, -.12) + .04 * br; twitch = [0, .10, .34, .16][k % 4] if idle else 0; q0 = p(0, 6.0, 6.0); H = turned(q0 - [0, 1.5, 1.5], nod, .14 * s1 * idle, twitch * .5); h = lambda x, y, z: H(*(q0 + V(x, y, z) * 1.10)); fw = h(0, 0, 1) - h(0, 0, 0)
    b.loft([h(0, -.1, -3.8), h(0, .5, -2.0), h(0, .6, .4), h(0, 0, 2.8), h(0, -.8, 4.3), h(0, -1.0, 5.0)], [2.6, 4.4, 4.7, 3.5, 2.1, 1.0], [2.4, 3.9, 4.0, 3.1, 1.9, .9], 'pipfur', n=26, m=28, group='head', tex=lambda q: (fur(14, 3, .03)(q) + .02, np.where((q['u'] > .84) | (np.abs(q['v'] - .5) > .36), SHADE, -1)))
    for s in (-1, 1): b.ball(h(s * .8, -1.35, 4.1), [1.15, .95, 1.1], 'pipfur', group='head', bias=.05); b.ball(h(s * 2.9, -1.4, 1.6), [1.9, 1.9, 2.1], 'pipfur', group='head', bias=.03)
    b.ball(h(0, -.7, 5.0), [.75, .5, .45], 'pippit', bias=.3)
    for s in (-1, 1):
        eye(b, h(s * 2.95, .8, 2.3), 1.28, h(s * .9, .16, .52) - h(0, 0, 0), 'pipeye', 'pippit', pupil=.62, lid='pipfur', shut=.5 if pose == 'hurt' else 0); b.ball(h(s * 3.45, 1.15, 2.95), .34, 'drop', bias=.5); b.loft([h(s * 1.7, 2.1, 3.0), h(s * 3.1, 2.4, 2.4), h(s * 4.0, 1.7, .9)], [.3, .5, .3], [.3, .42, .3], 'pipfur', n=8, m=9, group='head', bias=.06)
        fl = .4 * np.sin(w + s) * idle; back = 3.0 if pose in ('hurt', 'faint') or walk or pose == 'attack' else 0; E = [h(s * 1.7, 3.4, -1.6), h(s * (4.2 + fl), 7.0 - back * .7, -3.4 - back * .5), h(s * (6.4 + fl), 9.0 - back * 1.5, -6.0 - back)]; leafy = lambda q: (q['L'] - .14 * smooth(-np.abs(q['v'] - .5), -.05, -.012), np.where(q['u'] < .20 + .06 * np.sin(q['v'] * 30), NAMES['pipfur'], -1)); b.loft(E, [1.0, 2.2, .14], [.7, .6, .12], 'pipleaf', n=20, m=16, up=(0, .3, 1), tex=leafy, group=f'ear{s}')      # ears that are leaves
        for front in (True, False):
            if front: f = p(s * 2.5, 0, 3.8 + st * 2.6); f[1] = max(0, hop * .75 - .2 + (1.4 if st > .5 else 0)); q = p(s * 2.4, .2, 3.2); b.loft([q, q * .5 + f * .5 + [0, .8, -.5], f + [0, .8, 0]], [1.9, 1.5, 1.1], None, 'pipfur', n=10, m=12, up=(0, 0, 1), group=f'fl{s}'); paw(b, f, (0, 0, 1), 1.45, 'pipshade', group=f'pf{s}', toes=3, bias=.06)
            else:
                f = p(s * 3.6, 0, -2.0 - st * 3.6); f[1] = max(0, hop * .8 - (1.2 if st > 0 else 0)); hq = p(s * 3.4, 1.0, -4.4); b.loft([hq + [0, 1.6, -.4], hq + [s * 1.1, -.6, .6], (hq + f) / 2 + [s * .9, .2, 1.0]], [2.2, 2.8, 1.6], [2.8, 3.6, 2.0], 'pipfur', n=14, m=16, up=(0, 0, 1), group=f'hl{s}', bias=.02); b.loft([(hq + f) / 2 + [s * .9, .6, .8], f + [0, 2.4, -2.0], f + [0, 1.0, -2.2]], [1.9, 1.5, 1.2], None, 'pipfur', n=10, m=12, up=(0, 0, 1), group=f'hl{s}'); b.loft([f + [0, .9, -2.6], f + [0, 1.0, .4], f + [0, .8, 3.0]], [1.2, 1.4, .9], [.9, 1.0, .7], 'pipshade', n=12, m=12, group=f'ph{s}', bias=.05)
    snowdrop(b, h(0, 4.2, -.4), fw, V(.8 * np.sin(w - .6), .3 * s1, 0) * (1 if idle else 1.4) + fw * (-2.0 * (walk or pose == 'attack')), 1.05)
    for x, y, z, r in ((-1.8, 6.4, -3.6, 1.5), (1.6, 6.8, -1.6, 1.3), (.2, 6.6, -5.4, 1.4)): b.ball(p(x, y, z), [r * 1.2, r * .55, r], 'snow', group='cap', bias=.05)                              # snow it hasn't shaken off
    return b
