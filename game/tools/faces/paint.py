"""A 128x128 face, painted in values. Each pixel holds a material and a value; at the end every value lands on a tone of that
material's ramp. So light runs over the form in long clean bands, and the in-between pixels on a curve are tones of the ramp:
no blur, no half-transparent edge, no noise, nothing scaled down."""
import numpy as np
from PIL import Image, ImageDraw
from scipy.ndimage import distance_transform_edt as edt
N, Q = 128, 4
YY, XX = np.mgrid[0:N, 0:N] + .5

def curve(pts, closed=False, n=14):
    out, m = [], len(pts)
    for i in range(m if closed else m - 1):
        g = (lambda k: pts[k % m]) if closed else (lambda k: pts[min(m - 1, max(0, k))])
        p0, p1, p2, p3 = (np.array(g(i + k), float) for k in (-1, 0, 1, 2))
        for s in range(n):
            t = s / n; out.append(.5 * (2 * p1 + (p2 - p0) * t + (2 * p0 - 5 * p1 + 4 * p2 - p3) * t * t + (3 * p1 - p0 - 3 * p2 + p3) * t ** 3))
    if not closed: out.append(np.array(pts[-1], float))
    return np.array(out)

smooth = lambda x: np.clip(x, 0, 1) ** 2 * (3 - 2 * np.clip(x, 0, 1))

def disc(x, y, rx, ry=None, n=10): return [(x + rx * np.cos(i * 2 * np.pi / n), y + (ry or rx) * np.sin(i * 2 * np.pi / n)) for i in range(n)]

class Face:
    def __init__(s, ramps, soft=()): s.r, s.names, s.soft = ramps, list(ramps), soft; s.m = np.zeros((N, N), int); s.v = np.zeros((N, N)); s.M = None
    def turn(s, deg=0, size=1., at=(64, 60), move=(0, 0)):
        """From here on everything is drawn turned, larger or smaller, and moved: a head that leans, a child's smaller one. turn() ends it."""
        a = np.radians(deg); c, d = np.cos(a) * size, np.sin(a) * size; s.M = None if (deg, size, move) == (0, 1., (0, 0)) else (np.array([[c, d], [-d, c]]), np.array(at, float), np.array(move, float), size, deg)
    def to(s, pts): return pts if s.M is None else [tuple(q) for q in (np.array([x[:2] for x in pts], float) - s.M[1]) @ s.M[0] + s.M[1] + s.M[2]]
    def big(s, v): return v if s.M is None else v * s.M[3]
    def id(s, m): return s.names.index(m)
    def on(s, mats): return np.ones((N, N), bool) if mats is None else np.isin(s.m, [s.id(k) for k in mats.split()])
    def mask(s, pts, soft=True):
        """How much of each pixel the shape covers, and how deep inside it the pixel lies."""
        pts = s.to(pts); p = curve(pts, True) if soft else np.array(pts, float); R = 12
        x0, y0 = (np.clip(np.floor(p.min(0)) - R, -40, N).astype(int)); x1, y1 = (np.clip(np.ceil(p.max(0)) + R, 0, N + 40).astype(int)); C, D = np.zeros((N, N)), np.full((N, N), -99.)
        if x1 <= x0 or y1 <= y0: return C, D
        im = Image.new('1', (int(x1 - x0) * Q, int(y1 - y0) * Q)); ImageDraw.Draw(im).polygon([((x - x0) * Q, (y - y0) * Q) for x, y in p], fill=1); a = np.array(im); d = (edt(a) - edt(~a)) / Q
        box = lambda z: z.reshape(y1 - y0, Q, x1 - x0, Q).mean((1, 3)); a, b, c, e = max(x0, 0), max(y0, 0), min(x1, N), min(y1, N); k = (slice(b - y0, e - y0), slice(a - x0, c - x0)); C[b:e, a:c] = box(np.array(im).astype(float))[k]; D[b:e, a:c] = box(d)[k]
        return C, D
    def shape(s, mat, val, pts, soft=True, edge=0, rim=1.2, on=None):
        """A new piece in front. `edge` darkens (or lights) its border, softly, inside the piece."""
        c, d = s.mask(pts, soft); hit = (c >= .5) & s.on(on); s.m[hit] = s.id(mat); s.v[hit] = val
        if edge: s.v[hit] += (edge * (1 - smooth(d / rim)))[hit]
        return hit
    def add(s, amt, pts, feather=4, on=None, soft=True):
        """Lights or darkens an area; its border fades over `feather` pixels (0 is a hard plane)."""
        c, d = s.mask(pts, soft); feather = s.big(feather); w = smooth(d / feather * .5 + .5) if feather else c; h = s.on(on); s.v[h] += (amt * w)[h]
    def spot(s, amt, x, y, rx, ry, turn=0, on=None, hard=1.):
        if s.M is not None: (x, y), = s.to([(x, y)]); rx, ry, turn = s.big(rx), s.big(ry), turn + s.M[4]
        a = np.radians(turn); u, w = (XX - x) * np.cos(a) + (YY - y) * np.sin(a), -(XX - x) * np.sin(a) + (YY - y) * np.cos(a); h = s.on(on)
        s.v[h] += (amt * smooth((1 - np.hypot(u / rx, w / ry)) * hard))[h]
    def slope(s, amt, x0, y0, x1, y1, on=None):
        """From nothing at the first point to `amt` at the second."""
        (x0, y0), (x1, y1) = s.to([(x0, y0), (x1, y1)]); dx, dy = x1 - x0, y1 - y0; t = np.clip(((XX - x0) * dx + (YY - y0) * dy) / (dx * dx + dy * dy), 0, 1); h = s.on(on); s.v[h] += (amt * t)[h]
    def ribbon(s, pts, w):
        """Along (0 to 1), across (-1 to 1) and cover for a stroke whose half width runs through the list w."""
        pts = s.to(pts); w = [s.big(v) for v in w]; p = curve(pts, n=8); L = np.r_[0, np.cumsum(np.hypot(*np.diff(p, axis=0).T))]; t = L / L[-1]; R = max(w) + 2
        x0, y0 = np.clip(np.floor(p.min(0) - R), 0, N).astype(int); x1, y1 = np.clip(np.ceil(p.max(0) + R), 0, N).astype(int); al, ac, cv = np.zeros((N, N)), np.full((N, N), 9.), np.zeros((N, N))
        if x1 <= x0 or y1 <= y0: return al, ac, cv
        k = (slice(y0, y1), slice(x0, x1)); a, e = p[:-1, None, None], np.diff(p, axis=0)[:, None, None]; X, Y = XX[k][None] - a[..., 0], YY[k][None] - a[..., 1]; u = np.clip((X * e[..., 0] + Y * e[..., 1]) / ((e ** 2).sum(-1) + 1e-9), 0, 1)
        dx, dy = X - u * e[..., 0], Y - u * e[..., 1]; d = np.hypot(dx, dy); b = d.argmin(0)[None]; g = lambda z: np.take_along_axis(z, b, 0)[0]; best = g(d); q = g(t[:-1, None, None] + u * np.diff(t)[:, None, None]); side = g(np.sign(e[..., 0] * dy - e[..., 1] * dx))
        hw = np.interp(q, np.linspace(0, 1, len(w)), w); al[k] = q; ac[k] = side * best / np.maximum(hw, .01); cv[k] = np.clip(hw - best + .5, 0, 1); return al, ac, cv
    def line(s, amt, pts, w=(.5, .5), on=None, to=None):
        """A stroke that darkens or lights by its cover; with `to` it leads toward that value."""
        _, _, c = s.ribbon(pts, w); h = s.on(on); s.v[h] = (s.v + (amt * c if to is None else (to - s.v) * c))[h]
    def lock(s, mat, pts, w, val, ridge=1.5, side=0, shine=(), edge=0, on=None, cover=.5):
        """A lock of hair, a strap, a fold: round across, dark at its border, with shine at places (where, how long, how much)."""
        t, a, c = s.ribbon(pts, w); h = (c >= cover) & s.on(on); s.m[h] = s.id(mat); v = val + ridge * (1 - a * a) + side * a
        for at, ln, k in shine: v = v + k * smooth(1.2 - np.abs(t - at) / ln) * np.clip(1.15 - np.abs(a - .0), 0, 1)
        if edge: v = v + edge * smooth((np.abs(a) - .55) / .45)
        s.v[h] = v[h]
    def pixel(s, mat, val, pts):
        if s.M is not None: pts = [(int(x), int(y)) for x, y in s.to([(x + .5, y + .5) for x, y in pts])]
        for x, y in (q for q in pts if 0 <= q[0] < N and 0 <= q[1] < N): s.m[y, x] = s.id(mat); s.v[y, x] = val
    def tones(s):
        top = np.array([len(s.r[k]) - 1 for k in s.names])[s.m]; k = np.array([(len(s.r[n]) - 1) / 8 if n in s.soft else 1 for n in s.names])[s.m]; return np.clip(np.rint(s.v * k), 0, top).astype(int)
    def tidy(s, on=None, turns=2):
        """A pixel alone in its tone takes the tone round it."""
        t = s.tones()
        for _ in range(turns):
            for y in range(1, N - 1):
                for x in range(1, N - 1):
                    b = [(t[y + j, x + i], s.m[y + j, x + i]) for i, j in ((1, 0), (-1, 0), (0, 1), (0, -1), (1, 1), (-1, 1), (1, -1), (-1, -1))]; me = (t[y, x], s.m[y, x])
                    if me in b or getattr(s, 'keep', None) is not None and s.keep[y, x]: continue
                    o = [q[0] for q in b if q[1] == me[1]]
                    if o: t[y, x] = max(set(o), key=o.count)
        s.t = t; return s
    def image(s):
        t = getattr(s, 't', None); t = s.tones() if t is None else t; o = np.zeros((N, N, 3), np.uint8)
        for i, k in enumerate(s.names):
            pal = np.array([[int(h[j:j + 2], 16) for j in (1, 3, 5)] for h in s.r[k]], np.uint8); h = s.m == i; o[h] = pal[t[h]]
        im = Image.fromarray(o).convert('RGBA')
        if s.names[0] == 'none': im.putalpha(Image.fromarray(np.where(s.m == 0, 0, 255).astype(np.uint8)))
        return im
RAMPS = dict(
  steel=['#0a0c16', '#191d2e', '#2c3347', '#434c63', '#5f6a80', '#818c9e', '#a7b1bb', '#d2d7d4', '#fbf8e6'],
  hide=['#140a10', '#28151a', '#412220', '#5c3226', '#7a462d', '#995f38', '#b97e4a', '#d8a468', '#f2cf95'],
  brass=['#1d0f0d', '#42250f', '#6f4517', '#9c6a20', '#c8932f', '#e9bd52', '#fbe08e', '#fff8d4'],
  linen=['#1f1a26', '#3b323c', '#5c4f52', '#80706a', '#a59481', '#c8b799', '#e6d7b4', '#f8efd2'],
  iron=['#0a0910', '#17151f', '#272530', '#3b3843', '#555059', '#777071', '#9f978c', '#cfc7b0'],
  rim=['#1f3350', '#33527a', '#5479a3', '#83a8c6', '#b9d5e2'],
  fire=['#5e1f16', '#a83c1a', '#e0701f', '#f8a63a', '#ffd06a', '#fff0b0', '#fffdf0'],
  white=['#2a1c26', '#51424a', '#82727099'[:7], '#b0a096', '#d8c9b6', '#f3e8d2'],
  iris=['#0d0a12', '#1c2530', '#2f4452', '#4b6b77', '#7899a0', '#ffffff'])
