"""Pieces of animals that several of them share: hair, eyes, a cat's or a badger's leg. All in pen.py's units."""
import numpy as np
from pen import *
V = lambda *a: np.array(a, float)
def fur(across, along, a=.045): return lambda q: q['L'] + a * np.sin(q['v'] * across * 1.9 + 2.2 * np.sin(q['u'] * along * .7)) * np.sin(q['u'] * along * 1.3 + q['v'] * 5)
def lock(b, base, tip, w, mat, group=None, bias=0., sag=.6, thick=.45, out=(0, 0, 1), n=9):
    """A flat pointed lock of hair (or a feather, a leaf): lies along base..tip, bulging towards out."""
    base, tip, o = V(*base), V(*tip), unit(V(*out)); b.loft([base, base * .55 + tip * .45 + o * sag, tip], [w * .8, w, .12], [w * thick, w * thick, .1], mat, n=n, m=10, up=o + [.01, .02, 0], bias=bias, group=group)
def eye(b, c, r, out, iris, pit, pupil=None, lid=None, tilt=0., shut=0.):   # lid: the skin that closes over it
    """A small eye set in its socket: c its middle, out where it looks, r its half width. shut 0..1."""
    c, o = V(*c), unit(V(*out)); sd = np.sign(c[0]) or 1; side = unit(np.cross([0, 1, 0], o)); up = np.cross(o, side); side, up = side * np.cos(tilt) + up * np.sin(tilt), up * np.cos(tilt) - side * np.sin(tilt)
    disc = lambda q, a, d, m, **k: b.loft([q - side * a * x for x in np.linspace(-1, 1, 7)], np.sqrt(np.maximum(0, 1 - np.linspace(-1, 1, 7)**2)) * a * .42, np.sqrt(np.maximum(0, 1 - np.linspace(-1, 1, 7)**2)) * a * d, m, n=8, m=12, up=tuple(up), **k)
    disc(c + up * r * .22, r * 1.42, .86, pit, group=f'eye{sd}{c[2]:.2f}')
    if shut >= .7 and lid:
        disc(c + o * r * .30 + up * r * .22, r * 1.30, .84, lid, group=f'lid{sd}'); b.loft([c + o * r * .92 + side * r * x - up * r * (.52 - .34 * x * x) for x in (-1.1, -.5, 0, .5, 1.1)], [.06, r * .2, r * .24, r * .2, .06], None, pit, n=12, m=8)
    if shut < .7:
        disc(c + o * r * .42, r * 1.0, .74 * (1 - shut), iris)
        if pupil: b.loft([c + o * r * .72 + up * r * x * (1 - shut) for x in (-.62, 0, .62)], [.05, r * pupil, .05], None, pit, n=7, m=8, up=tuple(side))
def paw(b, foot, ahead, r, mat, claw=None, group=None, toes=4, wide=1., bias=0.):
    """A broad paw with toes; foot is the middle of the sole."""
    f, a = V(*foot), unit(V(*ahead)); s = np.cross([0, 1, 0], a); b.ball(f + [0, r * .62, 0] - a * r * .15, [r * .92 * wide, r * .72, r * 1.0], mat, group=group, bias=bias)
    for i in range(toes):
        k = (i - (toes - 1) / 2) / max((toes - 1) / 2, 1); q = f + s * k * r * .72 * wide + a * r * (.86 - .26 * abs(k)) + [0, r * .44, 0]; b.ball(q, [r * .33 * wide, r * .42, r * .50], mat, group=f'{group}t{i}', bias=bias + .04)
        if claw: b.horn([q + a * r * .34 - [0, r * .08, 0], q + a * r * .66 - [0, r * .18, 0], q + a * r * .84 - [0, r * .40, 0]], r * .16, claw, n=6, m=7, tip=.1)
def gait(t, phase, step, lift, stance=.60):
    """Where a foot is in its stride: (forward, up, how far the joint folds)."""
    p = (t + phase) % 1
    if p < stance: return step * (1 - 2 * p / stance), 0., 0.
    q = (p - stance) / (1 - stance); return step * (-1 + 2 * smooth(q, 0, 1)), np.sin(q * np.pi) * lift, np.sin(q * np.pi)
PHASE = {(True, 1): 0., (False, -1): .25, (True, -1): .5, (False, 1): .75}
def foreleg(b, sh, foot, r, mat, low, fold=0., group='trunk', tex=None, out=1., bias=.02):
    """Shoulder blade, upper arm back to the elbow, forearm, wrist. Returns the wrist."""
    sh, foot = V(*sh), V(*foot); h = sh[1] - foot[1]; sd = np.sign(sh[0]); el = V(sh[0] * 1.06 * out, foot[1] * .35 + sh[1] * .65 - h * .16, sh[2] * .8 + foot[2] * .2 - h * .16); wr = V(foot[0], foot[1] + h * .20, foot[2] - h * .05 - fold * h * .12) ; el[2] += fold * h * .10
    b.loft([sh + [0, h * .22, -.2], sh, el], [r * 1.25, r * 1.55, r * 1.15], [r * 1.5, r * 2.0, r * 1.35], mat, n=14, m=16, up=(0, 0, 1), group=group, tex=tex, bias=bias)
    b.loft([el + [0, h * .06, 0], el * .5 + wr * .5 + [0, 0, h * .02], wr, foot + [0, r * .5, 0]], [r * 1.12, r * 1.02, r * .86, r * .9], [r * 1.3, r * 1.1, r * .9, r * .95], low, n=14, m=14, up=(0, 0, 1), group=f'fore{sd}', bias=bias); return wr
def hindleg(b, hip, foot, r, mat, low, fold=0., group='trunk', tex=None, out=1.12, bias=.02):
    """Haunch, stifle forward, hock back, the long foot."""
    hip, foot = V(*hip), V(*foot); h = hip[1] - foot[1]; sd = np.sign(hip[0]); st = V(hip[0] * out, foot[1] + h * .50, hip[2] + h * .26 + fold * h * .08); hk = V(foot[0] * .5 + hip[0] * .5 * out, foot[1] + h * .30, foot[2] - h * .22 - fold * h * .10)
    b.loft([hip + [0, h * .20, 0], hip - [0, h * .10, 0], st], [r * 1.35, r * 1.8, r * 1.15], [r * 2.0, r * 2.6, r * 1.5], mat, n=16, m=18, up=(0, 0, 1), group=group, tex=tex, bias=bias)
    b.loft([st + [0, h * .06, 0], st * .45 + hk * .55, hk], [r * 1.15, r * .95, r * .72], [r * 1.5, r * 1.1, r * .8], low, n=12, m=14, up=(0, 0, 1), group=f'hind{sd}', bias=bias)
    b.loft([hk + [0, .2, -.2], hk * .5 + foot * .5 + [0, 0, -h * .02], foot + [0, r * .5, 0]], [r * .74, r * .70, r * .88], [r * .85, r * .76, r * .9], low, n=10, m=12, up=(0, 0, 1), group=f'hind{sd}', bias=bias - .04); return hk
def turned(piv, nod=0., yaw=0., roll=0.):
    """A frame for a head: a point given at rest, turned about the pivot."""
    c, s = np.cos(nod), np.sin(nod); X = np.array([[1, 0, 0], [0, c, -s], [0, s, c]]); c, s = np.cos(yaw), np.sin(yaw); Y = np.array([[c, 0, s], [0, 1, 0], [-s, 0, c]]); c, s = np.cos(roll), np.sin(roll); Z = np.array([[c, -s, 0], [s, c, 0], [0, 0, 1]]); M, p = Y @ X @ Z, V(*piv)
    return lambda *v: p + M @ (V(*v) - p)
