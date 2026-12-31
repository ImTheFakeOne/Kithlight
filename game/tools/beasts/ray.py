"""Skatelet: a young skate that swims in the air."""
import numpy as np
from pen import *; from parts import *
Mat('ray', ['#0d1830', '#13264a', '#1a3a64', '#23547f', '#2f739a', '#4a99b2', '#7cc3c6', '#c2e8dc'], gloss=.22, lo=.24, hi=1.24, tight=.972)
Mat('rayrim', ['#40201e', '#6d3524', '#a3572a', '#d08636', '#efb55a', '#ffe2a0'], gloss=.14, hi=1.1)
Mat('raypale', ['#1c2c46', '#3d5672', '#6f8c9c', '#a3bcc0', '#d3e2d8', '#f5f7e8'], hi=1.1)
RIM, PALE = NAMES['rayrim'], NAMES['raypale']
def skatelet(pose='idle', t=0.):
    b = Body(); w2 = 2 * np.pi * t; i = {'attack': int(t * 4 + .01), 'faint': int(t * 4 + .01), 'hurt': int(t * 2 + .01), 'sleep': int(t * 2 + .01)}.get(pose, 0)
    fly = {'idle': 9.5 + 1.1 * np.sin(w2), 'walk': 9.5 + .8 * np.sin(w2 + 1), 'attack': [12, 14, 6, 8][i % 4], 'hurt': [8, 9][i % 2], 'faint': [7, 4, 1.6, 1.0][i % 4], 'sleep': 1.4 + .25 * i}[pose]; amp = {'idle': 2.6, 'walk': 5.4, 'attack': [7, 8, -4, 1][i % 4], 'hurt': [6, 3][i % 2], 'faint': [3, 1, 0, 0][i % 4], 'sleep': 0}[pose]; beat = w2 if pose in ('idle', 'walk') else np.pi / 2; lift = {'faint': [3, 1, -.6, -1][i % 4], 'sleep': -1.0, 'walk': 2.5}.get(pose, 3.2); pitch = {'attack': [.12, .22, -.30, -.1][i % 4], 'hurt': [.25, .1][i % 2]}.get(pose, .05)
    Sp, n, m = 27.5, 44, 97; a = np.linspace(-1, 1, m); A = np.abs(a); front = 15.5 - 17.5 * A**1.25 + 4.6 * np.exp(-((A - .0) / .12)**2) + 1.2 * np.sin(np.pi * A)**2; back = -11.5 + 7.2 * A**1.5 - 2.4 * np.sin(np.pi * np.minimum(A * 1.15, 1))**2; back = np.minimum(back, front - .15)
    wave = lambda A, z: lift * A**1.7 + amp * A**1.5 * np.sin(beat - 1.9 * A + z * .055)
    def skin(top):
        c = np.linspace(0, 1, n)[:, None]; z = front * (1 - c) + back * c; prof = (np.maximum(c**1.25 * (1 - c)**1.35, 0) / .1555)**.82; hump = 5.6 * np.exp(-(A / .20)**2) + 2.3 * np.exp(-(A / .42)**2) + .9 * (1 - A**3) + .12
        y = wave(A, z) + prof * hump * (1 if top else -.42); return np.stack([np.broadcast_to(a * Sp * (1 - .05 * abs(amp) / 6 * A), z.shape), y, z], 2)
    def hide(q):
        A_, c = np.abs(q['v'] * 2 - 1), q['u']; L = q['L'] - .13 * smooth(-np.abs(A_ - .30 - .05 * np.sin(c * 4)), -.05, -.01) * (c > .16) * (c < .9)
        d = np.hypot((A_ - .54) * 1.5, (c - .52) * .80); L = L - .30 * smooth(-np.abs(d - .145), -.045, -.02); d2 = np.hypot((A_ - .43) * 1.5, (c - .25) * .62); d3 = np.hypot((A_ - .72) * 1.5, (c - .34) * .62)
        gold = (d < .10) | (d2 < .035) | (d3 < .032) | (A_ > .90 - .05 * np.sin(c * 3.1)) | ((c > .955 - .10 * smooth(A_, .45, .9)) & (A_ > .16)); return L, np.where(gold, RIM, -1)
    b.grid(skin(True), 'ray', tex=hide, group='disc'); b.grid(skin(False), 'raypale', group='under', bias=-.08)
    # pelvic fins, tail with two small sails and a forked tip
    for sd in (-1, 1): b.loft([[sd * 2.5, .6, -8], [sd * 5.2, .5 + .3 * np.sin(beat), -13], [sd * 6.0, .3, -17.5]], [1.6, 2.6, .3], [.9, .6, .15], 'ray', n=14, m=14, bias=.02)
    sw = lambda k: np.sin(w2 - k * 2.2) * k * (3.2 if pose == 'walk' else 2.2 if pose == 'idle' else .8); up = 0 if pose in ('sleep', 'faint') else 1
    tail = np.array([[sw(k), 1.4 + up * (1.0 * k + 6.2 * k * k), -8 - 28 * k] for k in np.linspace(0, 1, 6)]); b.loft(tail, [2.5, 1.7, 1.25, 1.0, .85, .6], [2.2, 1.5, 1.2, 1.0, .85, .6], 'ray', n=34, m=14, group='disc', bias=.02, tex=lambda q: q['L'] - .10 * smooth(-np.abs(q['v'] - .5), -.05, -.015))
    for k, s in ((3, 1.0), (4, .8)): p = tail[k]; b.loft([p + [0, .4, 1.8], p + [0, 2.6 * s, .2], p + [0, 4.6 * s, -2.6]], [.35, .3, .1], [1.6 * s, 1.5 * s, .3], 'rayrim', n=12, m=12, up=(0, 0, 1))
    e = tail[-1]
    for sd in (-1, 1): b.loft([e + [0, 0, .5], e + [sd * 2.6, .7 * up, -1.8], e + [sd * 5.2, 1.6 * up, -5.4]], [.7, 1.35, .1], [.45, .4, .1], 'rayrim', n=14, m=12, up=(0, 1, .01), bias=.03)
    # face: eyes on two low knolls, breathing holes behind them, a hooked snout, thorns down the middle of the back
    for sd in (-1, 1):
        k = np.array([sd * 4.0, 4.9, 7.2]); b.loft([k + [-sd * .6, -1.6, -2.6], k + [0, .35, -.2], k + [sd * .1, -1.3, 2.6]], [1.4, 1.9, .9], [1.0, 1.45, .7], 'ray', n=14, m=16, group='disc', bias=.05); eye(b, k + [sd * 1.15, .15, .75], (sd * .85, .35, .55), 1.3, 'amber', shut=1 if pose in ('sleep', 'faint') else 0)
        b.loft([k + [sd * .0, 1.5, -1.4], k + [sd * 1.35, 1.62, .4], k + [sd * 1.15, .75, 2.1]], [.5, .75, .3], [.35, .45, .2], 'ray', n=10, m=10, bias=.16)
        b.ball(k + [-sd * .1, -.5, -3.9], [1.0, .5, .65], 'eye')
    for z, r in ((3.6, .62), (.2, .72), (-3.2, .62), (-6.4, .5)): y = 5.9 if z > 2 else 5.4 if z > -1 else 4.2 if z > -5 else 3.0; b.horn([[0, y - .5, z + .4], [0, y + .7, z - .3], [0, y + 1.5, z - 1.6]], r, 'rayrim', n=8, m=9)
    c, s = np.cos(-pitch), np.sin(-pitch); R = np.array([[1, 0, 0], [0, c, s], [0, -s, c]])
    for v in b.v: v[:, :3] = v[:, :3] @ R + [0, fly, 0]; v[:, 3:6] = v[:, 3:6] @ R
    return b
KITH = {4: dict(make=skatelet, size=(84, 66, 46), own=True, face=((0, 12.5, 5), 2.0, 34), small=.72)}
