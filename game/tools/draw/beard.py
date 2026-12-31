"""The ten beards, grown on the jaw: a point on the face is (a, y): a degrees round from the middle of the mouth to the ear (+ its left), y units up from the chin.
Mouth line y 2.3, nose 3.5, foot of the ear 4, sideburn 6. Stubble is the skin's own tones with a few of the beard's where it grows thickest."""
import numpy as np
from math import sin, cos, radians
from strands import Head, Hair, lay, MEMO, OFF, W as SW, H as SH
from hair import plait
from form import *
FW = dict(m=1., f=.9)
class Face:
    def __init__(s, sex): s.k = FW[sex]
    def at(s, a, y, out=0.):
        w = np.interp(y, [-.6, 0, .8, 1.6, 3.6, 6, 8], [.7, 1.5, 2.45, 3.0, 4.05, 4.5, 4.6]) * s.k; f = np.interp(y, [-.6, .3, 1.2, 2.3, 3.2, 4], [3.0, 3.7, 3.65, 3.85, 3.95, 4.0]); a = radians(a); z0 = -1.0
        p = np.array([sin(a) * w, y, z0 + (f - z0) * cos(a) ** .8 if cos(a) > 0 else z0 + 2 * cos(a)]); n = np.array([sin(a), -.25 if y < 1 else 0, cos(a)]); return p + n * out
    def solid(s):
        P = [s.at(a, y, -.55) for y in np.arange(-.2, 9, .45) for a in range(-110, 111, 11)]; q, r = Hair(Head()).solid(); k = (q[:, 1] > 5) | (q[:, 2] < .5); return np.vstack([P, q[k]]), np.r_[np.full(len(P), .5), r[k]]
class Beard(Hair):
    def __init__(s, sex, **k): super().__init__(Head(), **{**dict(mass=.25, shine=.10, dark=.26, seam=.14, fill=.30), **k}); s.f = Face(sex)
    def field(s, inside, out=.12, r=.34, k=-.05, ys=(-.6, 7)):
        """A close layer wherever inside(|a|, y)."""
        for y in np.arange(*ys, .22):
            for a in range(-104, 105, 4):
                if inside(abs(a), y): s.ball(s.f.at(a, y, out), r, k=k, gloss=0); s.I[-1] = [0]
        return s
    def tuft(s, pts, r, k=0., **q): return s.lock([s.f.at(*p) if len(p) == 3 else p[0] for p in pts], r, k=k, polar=False, root=.02, tip=q.pop("tip", .02), **q)
jaw = lambda low=-.5: (lambda a, y: low < y < np.interp(a, [0, 24, 34, 60, 78, 92], [1.35, 1.35, 3.0, 3.6, 6.6, 6.6]) and a < 92 and not (a > 78 and y < 2.0))
def lip(g, k=.04, w=30, r=.42, y1=1.9, out=.35, y0=3.0):
    for s in (1, -1): g.tuft([(s * 2, y0, out), (s * w * .55, y0 - .05, out + .1), (s * w, y1, out)], [r * .9, r, .2], k=k)
def moustache(g):
    for s in (1, -1):
        g.tuft([(s * 1, 3.25, .35), (s * 15, 3.05, .55), (s * 30, 2.2, .5), (s * 36, 1.2, .35)], [.5, .62, .52, .2], k=.05)
        g.tuft([(s * 1, 2.95, .35), (s * 12, 2.75, .5), (s * 24, 2.2, .4)], [.4, .45, .2], k=-.06)
def handlebar(g):
    for s in (1, -1): g.tuft([(s * 1, 3.15, .4), (s * 14, 2.95, .55), (s * 32, 2.2, .8), (s * 50, 2.3, 1.3), (s * 60, 3.4, 1.7), (s * 52, 4.4, 1.4)], [.52, .68, .62, .5, .42, .34], k=.05, )
def goatee(g):
    lip(g, w=33, y1=1.6)
    for s in (1, -1): g.tuft([(s * 33, 2.1, .3), (s * 34, 1.0, .35), (s * 20, .1, .4)], [.4, .45, .4], k=-.02)
    g.field(lambda a, y: a < 34 and y < 1.0, ys=(-.5, 1.2))
    for s, k in ((1, -.04), (-1, .04), (0, .06)): g.tuft([(s * 16, .9, .4), (s * 14, -.2, .5), ([s * .35, -1.7, 3.7],)], [.5, .7, .2], k=k)
def short(g):
    g.field(jaw(), out=.22, r=.42); lip(g, w=32, y1=1.8)
    for i, a in enumerate((-78, -62, -46, -30, -14, 0, 14, 30, 46, 62, 78)): y = np.interp(abs(a), [0, 30, 60, 80], [1.0, 1.7, 2.8, 4.2]); g.tuft([(a, y, .3), (a, y - .9, .45), (a * .93, y - 2.0, .35)], [.42, .55, .22], k=.05 * (-1) ** i)
def bulk(g, drop, wide=1., out=.9):
    """Cheek to cheek, combed down; drop(a) is how far under the jaw it hangs."""
    g.field(jaw(), out=.35, r=.5, k=-.10); lip(g, w=36, r=.55, y1=1.3, out=.65)
    for i, a in enumerate((-84, -68, -52, -36, -20, -6, 8, 22, 38, 54, 70, 84)):
        y = np.interp(abs(a), [0, 24, 60, 84], [1.2, 1.5, 3.2, 5.2]); p = g.f.at(a, y - 1.6, out); e = g.f.at(a * .8, 0, .6); e = np.array([e[0] * wide, -drop(abs(a)), e[2] * .9 + .2]); g.tuft([(a, y, .3), (p,), ((p + e) / 2 + [0, -.3, .25],), (e,)], [.5, .85, .85, .2], k=.055 * (-1) ** i)
def full(g): bulk(g, lambda a: np.interp(a, [0, 40, 84], [2.0, 1.2, -1.4]))
def long(g): bulk(g, lambda a: np.interp(a, [0, 20, 50, 84], [8.0, 6.9, 3.6, -.6]), .62)
def braided(g):
    bulk(g, lambda a: np.interp(a, [0, 40, 84], [1.1, .8, -1.4])); plait(g, [[.3, -1.5, 3.9], [.3, -4, 4.1], [.3, -8.2, 3.8]], 1.45, k=.10, tuft=2.0, step=2.4); g.lock([[0, -1.3, 4.1], [0, -1.8, 4.2]], [1.15, 1.15], k=-.36, polar=False, gloss=0)
def whiskers(g):
    g.field(lambda a, y: 46 < a < 94 and 1.1 + max(0, a - 70) * .06 < y < np.interp(a, [46, 62, 78, 94], [2.6, 3.8, 6.8, 6.8]), out=.3, r=.45, k=-.06)
    for s in (1, -1):
        for i, (a, y) in enumerate(((84, 5.6), (74, 5.0), (76, 3.6), (64, 3.4), (56, 2.6))): g.tuft([(s * a, y, .35), (s * (a - 3), y - 1.0, .8), (s * (a - 8), y - 2.1, .95)], [.5, .7, .22], k=.05 * (-1) ** i)
def tuft(g):
    for s in (1, -1): g.tuft([(s * 1, 3.15, .4), (s * 14, 3.0, .55), (s * 30, 2.75, .8), (s * 38, 3.2, 1.0)], [.45, .52, .38, .18], k=.05)
    g.tuft([(0, 1.45, .3), (0, .4, .55), ([0, -1.5, 3.9],)], [.45, .8, .2], k=.04)
MAKE = {2: moustache, 3: handlebar, 4: goatee, 5: short, 6: full, 7: long, 8: braided, 9: whiskers, 10: tuft}
def _grow(n, sex, face): g = Beard(sex); MAKE[n](g); g.P = [p + [0, 0, .55 * (face == "e")] for p in g.P]; g.K = [np.asarray(k) - {2: .19, 3: .27, 10: .20, 9: .15}.get(n, .05) for k in g.K]; return g
def _style(n):
    def draw(b, g, layer):
        if layer == "under": return
        lay(b, g, lambda: _grow(n, g.sex, g.face), ("beard", n), "beard", "over", thr=-9, shade=.12, line=.22, solid=Face(g.sex).solid())
    return draw
def beard_1(b, g, layer):
    """Stubble: the skin a step and a half darker where a beard would be, with the beard's own tone under the nose, below the lip and along the jaw."""
    if layer == "under": return
    skin = b.mat == ID["skin"]
    for key, f in (("area", jaw(-.9)), ("lip", lambda a, y: 2.55 < y < 3.3 and a < 30)):
        k = ("stubble", key, g.sex, g.face)
        if k not in MEMO: q = Beard(g.sex); q.field(f, out=0., r=.32, ys=(-.8, 7)); MEMO[k] = q.draw(g.face, thr=-9, solid=Face(g.sex).solid())[1] > 0
        m = np.zeros_like(skin); dx, dy = OFF[0] + round(g.head_at[0] * 2), OFF[1] + round(g.head_at[1] * 2); m[max(dy, 0):dy + SH, dx:dx + SW] = MEMO[k][max(-dy, 0):, :m.shape[1] - dx][:m.shape[0] - max(dy, 0)]; m &= skin & (b.fix < 0); b.L[m] -= .17
        grow = m if key == "lip" else m & (~np.roll(skin, -1, 0) | ~np.roll(skin, -2, 0))          # thickest on the lip and the edge of the jaw
        if g.face in ("s", "se", "e"): b.fix[grow] = np.clip(np.digitize(b.L[grow], MATS[ID["beard"]]["cuts"]) + 1, 3, 6); b.mat[grow] = ID["beard"]
for _n in range(2, 11): globals()[f"beard_{_n}"] = _style(_n)
