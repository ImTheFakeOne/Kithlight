"""Puffinch: a small finch, mostly feathers and opinions."""
import numpy as np
from pen import *; from parts import *
Mat('teal', ['#0c1a22', '#12303a', '#1a464e', '#256264', '#377f78', '#5b9f8c', '#93c4a4', '#cfe5c0'], lo=.22, hi=1.16)
Mat('gale', ['#08141d', '#0e2431', '#143743', '#1d4f5a', '#2c6b72', '#478c8b', '#7db3a6', '#c4dfca'], lo=.24, hi=1.24)
Mat('night', ['#070d17', '#0d1826', '#152636', '#1f394b', '#325566', '#5c8390'], lo=.28, hi=1.15)
Mat('squall', ['#2a4a6c', '#4f86a8', '#82b8cc', '#b9dfe2', '#e9f8f2'], n=6, lo=.2, hi=.95)
Mat('down', ['#3a3234', '#7a6c66', '#ab9a87', '#d2c4a8', '#eee3c6', '#fbf6e2'], lo=.24, hi=1.02)
Mat('bill', ['#33180f', '#6b3418', '#a85c22', '#d98c34', '#f5bd62', '#ffe6a6'], gloss=.3, hi=1.05)
Mat('mask', ['#0a1219', '#101f28', '#182f39', '#23454c', '#3a666a'], lo=.3, hi=1.1)
DOWN, MASK, BILL = NAMES['down'], NAMES['mask'], NAMES['bill']
def feather(b, root, tip, w, mat, up, group=None, bias=0, tex=None, thick=.28): root, tip = np.asarray(root, float), np.asarray(tip, float); b.loft([root, mix(root, tip, .3), mix(root, tip, .72), tip], [w * .5, w * .95, w, w * .25], [w * thick, w * thick, w * thick * .8, .08], mat, n=16, m=12, up=up, group=group, bias=bias, tex=tex)
def puffinch(pose='idle', t=0., old=False):
    """old: Squallard, grown long in the wing and leg, with a hooked bill and a crest like torn cloud."""
    b = Body(); O_ = 1. if old else 0.; TEAL, DARK = ('gale', 'night') if old else ('teal', 'mask'); w2 = 2 * np.pi * t; i = int(t * {'attack': 4, 'faint': 4, 'hurt': 2, 'sleep': 2}.get(pose, 1) + .01); fly = pose == 'walk'; idle = pose == 'idle'; br = np.sin(w2) * idle
    op = {'walk': 1., 'attack': [.5, 1, 1, .4][i % 4], 'hurt': [.8, .3][i % 2], 'faint': [.5, .7, .55, .5][i % 4]}.get(pose, 0.); flap = np.sin(w2) if fly else {'attack': [.9, 1, -.8, 0][i % 4], 'hurt': [.7, .2][i % 2], 'faint': [.6, .2, -.35, -.45][i % 4]}.get(pose, 0)
    Y = 6.0 - 1.1 * np.sin(w2 - .7) if fly else {'attack': [1, 6, 5, 0][i % 4], 'hurt': [1.4, 0][i % 2], 'faint': [2, 0, -2.6, -3.4][i % 4], 'sleep': -2.9 - .15 * i}.get(pose, 0) + br * .22; Z = {'attack': [-3, -1, 9, 2][i % 4], 'hurt': [-3, -1.4][i % 2]}.get(pose, 0)
    pitch = {'walk': .42, 'attack': [-.2, .1, .62, .2][i % 4], 'hurt': [-.4, -.15][i % 2], 'faint': [-.1, .35, .9, 1.02][i % 4], 'sleep': .12}.get(pose, 0); fluff = 1 + .02 * br + .06 * (pose == 'sleep')
    c, s = np.cos(pitch), np.sin(pitch); C = np.array([0, 11.5, 0]); up_ = 5.5 * O_ * (1 - (pose in ('sleep', 'faint'))) - (4.2 * O_ if pose == 'faint' and i > 0 else 0) + (1.0 * O_ if pose == 'sleep' else 0); B = lambda *v: np.array([0, 11.5 + Y + up_, Z]) + np.array([v[0], (v[1] - 11.5) * c - v[2] * s, v[2] * c + (v[1] - 11.5) * s]); D = lambda *v: np.array([v[0], v[1] * c - v[2] * s, v[2] * c + v[1] * s])
    # body: a full breast carried forward, back running straight down into the tail
    b.loft([B(0, 9.6, -9.0), B(0, 10.4, -5.6), B(0, 12.0, -.6), B(0, 14.6, 3.4), B(0, 18.4, 4.2)] if not old else [B(0, 9.6, -11.5), B(0, 10.6, -7), B(0, 12.6, -.8), B(0, 15.8, 3.6), B(0, 20.4, 5.2)], np.array([1.6, 4.3, 6.5, 6.2, 4.1] if not old else [1.2, 3.5, 5.3, 5.2, 3.1]) * fluff, np.array([1.5, 4.0, 6.3, 6.0, 4.0] if not old else [1.2, 3.4, 5.4, 5.3, 3.2]) * fluff, TEAL, n=34, m=34, up=(0, .8, -.6), group='bird', tex=lambda q: (q['L'], np.where(np.abs(q['v'] - .5) > .235 + .035 * np.sin(q['u'] * 9), DOWN, -1)))
    turn_ = (.0, .32, .32, 0)[i] if False else (.22 * np.sin(w2) if idle else 0); tilt = .16 * (np.sin(w2) > .5) * idle; hp = {'walk': -.36, 'attack': [.0, -.1, -.5, 0][i % 4], 'hurt': .25, 'sleep': .42, 'faint': [0, -.2, -.5, -.45][i % 4]}.get(pose, 0) + pitch; h = turned(B(0, 20.4 - .9 * (pose == 'sleep') + 3.6 * O_ * (pose != 'sleep'), 5.4 + 1.4 * O_), hp, turn_ + (.75 if pose == 'sleep' else 0), tilt, size=1 - .10 * O_)
    def head(q): a = np.abs(q['v'] - .5); cheek = (a > .20) & (q['u'] > .30); m = np.where(cheek, DOWN, -1); return q['L'], np.where((np.abs(a - .175 - .03 * (q['u'] - .6)) < .034) & (q['u'] > .34), MASK, m)
    b.loft([h(0, -1.6, -4.4), h(0, .2, -3.0), h(0, .7, .2), h(0, .1, 3.2), h(0, -.5, 4.8)], [2.8, 4.5, 5.1, 3.8, 1.9], [2.6, 4.3, 4.9, 3.6, 1.8], TEAL, n=30, m=36, group='bird', tex=head)
    gape = .55 if pose in ('attack', 'hurt') or (idle and i == 0 and .2 < t < .6) else 0
    b.loft([h(0, -.05, 4.0), h(0, .0, 5.6), h(0, -.75, 8.4)] if not old else [h(0, .1, 3.8), h(0, .5, 6.4), h(0, .1, 9.4), h(0, -2.3, 10.9)], [2.0, 1.45, .12] if not old else [2.0, 1.5, 1.0, .1], [1.55, 1.15, .1] if not old else [1.7, 1.3, 1.0, .1], 'bill', n=14, m=16, sq=2.3, group='bill'); b.loft([h(0, -1.15, 4.0), h(0, -1.35 - gape * .7, 5.5), h(0, -1.45 - gape * 2.2, 7.4 + 1.2 * O_)], [1.6, 1.15, .12], [.9, .65, .1], 'bill', n=12, m=14, bias=-.14, group='bill2')
    for sd in (-1, 1):
        eye(b, h(sd * 3.95, .55, 2.45), h.d(sd * .84, .1, .5), 1.05, 'ice-eye', look=h.d(0, 0, 1), shut=1 if pose in ('sleep', 'faint') else 0); b.loft([h(sd * 3.0, 2.15, .8), h(sd * 4.05, 1.95, 2.3), h(sd * 2.9, 1.15, 4.1)], [.35, .5, .15], [.3, .35, .1], TEAL, n=10, m=10, bias=.10, group='bird')
    # crest: long plumes laid back by the wind
    gust = .9 * np.sin(w2 * (2 if fly else 1) + .5)
    for k, (x, ln, lift, w) in enumerate(((0, 8.2, 4.8, 1.25), (-1.3, 6.6, 3.7, 1.15), (1.3, 6.8, 3.9, 1.15), (-.5, 5.0, 5.6, 1.0), (2.2, 4.6, 2.4, 1.0), (-2.2, 4.4, 2.3, 1.0)) if not old else ((0, 15, 7.0, 1.15), (-1.4, 12.5, 4.8, 1.1), (1.4, 12.8, 5.2, 1.1), (-.6, 10.0, 8.6, 1.0), (.8, 7.0, 9.0, .9))): r = h(x, 4.6 - abs(x) * .35, 1.2 - .5 * (k == 3) - .3 * abs(x)); e = h(x * 1.8 + gust * .25, 4.6 + lift + .35 * gust * (1 if k % 2 else -.6) - (2.0 if op > .9 else 0) - (1.8 if pose == 'hurt' else 0), 1.2 - ln * .85); m = mix(r, e, .5) + h.d(0, 1.1, .6); b.loft([r, m, e], [w * .8, w, .1], [w * .55, w * .45, .08], TEAL, n=14, m=12, up=h.d(0, 1, .4), group='crest' if k % 2 else 'crest2', bias=.05 + .05 * (k % 3), tex=(lambda q: (q['L'], np.where(q['u'] > .58, NAMES['squall'], -1))) if old else None)
    # breast down in a few big soft locks
    for r, (u, n, ln) in enumerate(((0, 3, 5.4), (1, 2, 4.8))):
        for j in range(-n, n + 1): a = j / max(n, 1) * .85; y = 9.6 + r * 4.6 + O_ * (1.0 + .8 * r); o = np.array([np.sin(a), 0, np.cos(a)]); R = (5.6, 5.9)[r] * (1 - .16 * O_); p = B(o[0] * R, y + 1.6, o[2] * R * .92 + (.2, 2.4)[r]); q = B(o[0] * R * 1.02, y + 1.6 - ln, o[2] * R * .74 + (-.8, 1.4)[r]); b.loft([p, mix(p, q, .5) + D(*(o * .9)), q], [1.5, 1.9, .2], [.8, .7, .1], 'down', n=10, m=12, up=D(*o) + [.01, .01, 0], group=f'down{r}', bias=-.02 + .03 * (j % 2))
    # wings: each a hand of long feathers under short ones
    for sd in (-1, 1):
        S = np.array([sd * (5.4 - .9 * O_), 15.4 + 1.4 * O_, 2.6]); fold = np.array([sd * (6.4 - 1.0 * O_), 13.2 + 1.2 * O_, 1.6]); wide = np.array([sd * (12.5 + 6 * O_), 15.6 + 6.0 * flap, 2.2]); W_ = mix(fold, wide, op); upw = D(*mix((sd * .92, .38, 0), (sd * -.32 * flap, 1, .1), op))
        for k in range(8):
            f = k / 7; root = mix(S + [0, -.6, -.4 * k * (1 - op) * .3], W_, f ** .8); ang = np.radians(4 + 74 * f); d = np.array([sd * np.sin(ang), .55 * flap * np.sin(ang) * f + .12 * flap, -np.cos(ang)]); L = (7.6 + 3.8 * np.sin(np.pi * min(1, f * .75 + .12))) * (1 + O_ * (.18 + .42 * f)); tip_open = root + d * L; tip_fold = np.array([sd * (5.7 - f * 1.5 - .8 * O_), 13.6 - 3.4 * f - 1.6 * (1 - f) + .6 * O_, -3.6 - 7.4 * f - O_ * (1.5 + 6.5 * f)]); tip = mix(tip_fold, tip_open, op); feather(b, B(*root), B(*tip), 1.75 - .25 * f, DARK, upw, group=f'wing{sd}{k % 2}', bias=.05 + .03 * (k % 2), tex=lambda q: (q['L'], np.where((np.abs(q['v'] - .5) < .5) & (q['u'] > (.90 if not old else .78)), (NAMES['squall'] if old else NAMES['teal']), -1)))
        for k in range(5): f = k / 4; root = mix(S + [0, .7, .6], W_ + [0, .7, .7], f); ang = np.radians(0 + 66 * f); d = np.array([sd * np.sin(ang), .4 * flap * np.sin(ang) * f, -np.cos(ang)]); tip = mix(np.array([sd * (6.3 - .5 * f - .8 * O_), 13.9 - 3.2 * f + .9 * O_, -2.6 - 2.0 * f + .6 * k * 0]), root + d * (5.2 + 2.2 * O_), op); feather(b, B(*root) + upw * .5, B(*tip) + upw * .7, 1.9, TEAL, upw, group=f'cov{sd}', bias=.05, thick=.4)
        b.loft([B(*(S + [-sd * .6, .4, 1.0])), B(*mix(S, W_, .5) + [0, .6, .9]), B(*(W_ + [0, .2, .5]))], [1.5, 1.4, .8], [1.4, 1.2, .7], TEAL, n=12, m=14, group=f'cov{sd}', bias=.08)
    spread = {'walk': 1.5, 'attack': 1.8, 'hurt': 1.6}.get(pose, 1.)
    for k in (-2, -1, 0, 1, 2): e = B(k * 1.05 * spread, 7.8 + br * .3 - abs(k) * .1, -16.8 + abs(2 - abs(k)) * .7) if not old else B(k * 1.5 * spread, 7.4 + br * .5 - abs(k) * .3, -18.5 - 4.6 * abs(k)); feather(b, B(k * .45, 10.0, -7.6), e, 1.35, DARK if k % 2 else TEAL, D(0, 1, .2), group=f'tail{abs(k) % 2}', bias=.04, tex=(lambda q: (q['L'], np.where(q['u'] > .82, NAMES['squall'], -1))) if old else None)
    # thin scaly legs
    for sd in (-1, 1):
        A = B(sd * 2.4, 7.0, .8); tuck = op > .9 or pose in ('faint', 'sleep')
        if pose == 'sleep': continue
        F = B(sd * 2.2, 3.6, -5.6) if tuck else np.array([sd * 2.9, .5 + max(0, Y) * .9, 1.4 + Z * .7]); K = mix(A, F, .5) + ([0, 0, -1.1 - 1.0 * O_] if not tuck else [0, -.4, 0]); b.loft([A, mix(A, K, .6)], np.array([1.7, .8]) * (1 + .2 * O_), np.array([1.9, .9]) * (1 + .3 * O_), 'down', n=8, m=12, up=(0, 0, 1), bias=-.12); b.loft([mix(A, K, .55 * O_), K, F], [.72, .6, .55], None, 'bill', n=12, m=10, up=(0, 0, 1), bias=-.10, group=f'leg{sd}')
        for a in (-.55, 0, .55, np.pi): e = F + (np.array([np.sin(a) * 2.5, -.1, np.cos(a) * (2.6 if a < 3 else 1.6)]) * (1 + .25 * O_) if not tuck else D(np.sin(a) * .9, -.8, -1.6 * np.cos(a))); b.horn([F, mix(F, e, .6) + [0, .35, 0], e], .5, 'bill', tip=.3, n=7, m=8, bias=-.12, group=f'leg{sd}')
    if pose != 'walk':
        for v in b.v: v[:, 1] = np.maximum(v[:, 1], .1)
    return b
KITH = {10: dict(make=puffinch, size=(66, 60, 42), own=True, face=((0, 18.5, 4.5), 2.2, 34)), 11: dict(make=lambda p, t: puffinch(p, t, True), size=(112, 96, 70), own=True, grow=1.3, face=((0, 30, 7), 1.45, 34))}
