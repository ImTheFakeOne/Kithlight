"""Things several creatures share."""
import numpy as np
from pen import *
Mat('eye', ['#0b0910', '#100c14', '#1a141d', '#2e2430', '#54424c'], n=4, lo=.45, hi=1.1, glow=True)
Mat('glint', ['#cfe0e6', '#e8f3f2', '#ffffff'], n=2, lo=.5, hi=.5, glow=True)
def iris(name, dark, mid, light): Mat(name, [dark, dark, mid, light], n=3, lo=.32, hi=.62, glow=True)
iris('amber', '#a8551c', '#e79a2c', '#ffd56a'); iris('leaf-eye', '#3f6a2c', '#86b83c', '#d5ef7a'); iris('ice-eye', '#2c6f98', '#62bfe0', '#d3f7ff')
def eye(b, at, out, r, col, look=(0, 0, 1), shut=0):
    """A small wet eye: dark rim, a coloured ring, a dark pupil that looks ahead, one spark up on the lit side. shut 0..1."""
    at, out, look = np.asarray(at, float), unit(np.asarray(out, float)), unit(np.asarray(look, float)); d = unit(out + look * .2); 
    if shut > .5: b.ball(at + d * r * .45 - np.array([0, r * .3, 0]), [r * .95, r * .30, r * .95], 'eye', bias=-.5); return
    b.ball(at, r * 1.08, 'eye')
    b.ball(at + d * r * .30, [r * .92, r * .86 * (1 - shut), r * .92], col, bias=-.1); b.ball(at + d * r * .56 + look * r * .08, [r * .68, r * .74 * (1 - shut), r * .68], 'eye', bias=-.5)
    b.ball(at + d * r * .86 + np.array([0, .52, 0]) * r + look * r * .1, r * .30, 'glint')
def leaf(b, root, tip, w, mat, up=(0, 1, 0), bias=0, sag=.0, group=None):
    root, tip = np.asarray(root, float), np.asarray(tip, float); up = np.asarray(up, float); mid = (root + tip) / 2 + up * (.12 * np.linalg.norm(tip - root) - sag)
    b.loft([root, root * .65 + mid * .35, mid, tip], [.15, w * .72, w, .1], [.12, .25, .3, .1], mat, n=12, m=12, up=up + [.01, 0, .01], bias=bias, group=group, tex=lambda q: q['L'] - .16 * smooth(-np.abs(q['v'] - .5), -.05, -.01))
def spin(x=0, y=0, z=0):
    c, s = np.cos, np.sin; return np.array([[c(y), 0, s(y)], [0, 1, 0], [-s(y), 0, c(y)]]) @ np.array([[1, 0, 0], [0, c(x), -s(x)], [0, s(x), c(x)]]) @ np.array([[c(z), -s(z), 0], [s(z), c(z), 0], [0, 0, 1]])
def pebble(b, c, r, mat, seed=0, flat=.16, tex=None, rot=np.eye(3), **k):
    """A stone: a ball with a few worn faces cut off."""
    rng = np.random.default_rng(seed); r = np.broadcast_to(np.asarray(r, float), 3); u, v = np.meshgrid(np.linspace(0, np.pi, 26), np.linspace(0, 2 * np.pi, 41), indexing='ij'); D = np.stack([np.sin(u) * np.cos(v), np.cos(u), np.sin(u) * np.sin(v)], 2); R = np.ones(u.shape)
    for _ in range(14): n = unit(rng.normal(size=3)); d = D @ n; lim = 1 - flat * (.4 + .6 * rng.random()); R = np.minimum(R, np.where(d > .05, lim / np.maximum(d, .05), 9))
    return b.grid(np.asarray(c, float) + (D * R[..., None] * r) @ rot.T, mat, wrap=True, tex=tex, **k)
def bone(b, pts, w, h, mat, **k): return b.loft(pts, w, h, mat, n=k.pop('n', 16), m=k.pop('m', 14), up=k.pop('up', (0, .01, 1)), **k)
def mix(a, b, k): return np.asarray(a, float) * (1 - k) + np.asarray(b, float) * k
def turned(c, pitch=0., yaw=0., roll=0., size=1.):
    """A frame for a head: gives a function from the head's own places to the body's. pitch: nose down, yaw: to its left."""
    a, y, r = pitch, yaw, roll; P = np.array([[1, 0, 0], [0, np.cos(a), -np.sin(a)], [0, np.sin(a), np.cos(a)]]); Q = np.array([[np.cos(y), 0, np.sin(y)], [0, 1, 0], [-np.sin(y), 0, np.cos(y)]]); Z = np.array([[np.cos(r), -np.sin(r), 0], [np.sin(r), np.cos(r), 0], [0, 0, 1]]); M = Q @ P @ Z; c = np.asarray(c, float)
    f = lambda *v: c + M @ np.array(v, float) * size; f.d = lambda *v: M @ np.array(v, float); return f
def whole(b, M=np.eye(3), pivot=(0, 0, 0), off=(0, 0, 0), ground=False):
    """Turns and moves the whole figure; ground=True then sets it down so that its lowest point touches."""
    p = np.asarray(pivot, float)
    for v in b.v: v[:, :3] = (v[:, :3] - p) @ M.T + p + off; v[:, 3:6] = v[:, 3:6] @ M.T
    if ground:
        low = min(v[:, 1].min() for v in b.v)
        for v in b.v: v[:, 1] -= low - .1
    return b
