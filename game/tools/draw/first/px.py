"""Pixel layers for hand-drawn people. A picture is a grid of palette letters; a layer is laid over it with its own inner line.
Letters run dark to light inside a material, so a map can be read and changed by eye. Nothing here blurs, scales or dithers."""
import numpy as np
from PIL import Image, ImageDraw
W, H, CX, GY = 64, 74, 32, 68          # the drawing board; CX,GY is the spot on the ground between the feet
# material -> letters, dark to light. The first colour of each ramp in people.py is its outline and has no letter.
TOP = GY - 60                          # the drawings below were laid out with the ground at 60
MATS = dict(coat="abcdef", leather="ghijkl", metal="mnopqr", skin="stuvw", hair="12345", brass="6789", cloth="ABCD", boot="EFGHI", scarf="RSTU", glow="XYZ", lining="JKLQV", linen="MNOP", wood="xyz", rug="@%&*")
CODE, LINE, MAT = {}, {}, {}; n = 1
for m, s in MATS.items():
    LINE[m] = n; MAT[n] = m; n += 1
    for c in s: CODE[c] = n; MAT[n] = m; n += 1
CODE["."] = CODE[" "] = 0
OUT = np.zeros(n, int)
for c, m in MAT.items(): OUT[c] = LINE[m]
def colours(pal):
    t = np.zeros((n, 4), np.uint8)
    for m, s in MATS.items():
        r = pal[m].split(); assert len(r) == len(s) + 1, m
        for i, h in enumerate(r): t[LINE[m] + i] = [int(h[k:k + 2], 16) for k in (0, 2, 4)] + [255]
    return t
class Layer:
    def __init__(s): s.g = np.zeros((H, W), int)
    def poly(s, c, *pts, inside=False):
        i = Image.new("L", (W, H)); ImageDraw.Draw(i).polygon([(round(x), round(y)) for x, y in pts], fill=1); k = np.array(i) > 0
        if inside: k &= s.g > 0
        s.g[k] = CODE[c]; return s
    def fold(s, c, *pts): return s.poly(c, *pts, inside=True)
    def line(s, c, *pts, inside=True):
        i = Image.new("L", (W, H)); ImageDraw.Draw(i).line([(round(x), round(y)) for x, y in pts], fill=1); k = np.array(i) > 0
        if inside: k &= s.g > 0
        s.g[k] = CODE[c]; return s
    def map(s, x, y, rows):
        x, y = round(x), round(y)
        for j, r in enumerate(rows.strip("\n").split("\n")):
            for i, c in enumerate(r):
                if c not in ". " and 0 <= y + j < H and 0 <= x + i < W: s.g[y + j, x + i] = CODE[c]
        return s
    def limb(s, tones, *pts, cut=(.45, -.25)):
        """A tapering sleeve or leg through (x, y, half width); tones = dark, middle, light laid in three hard bands from the upper left."""
        yy, xx = np.mgrid[0:H, 0:W]; best = np.full((H, W), -9.); lit = np.zeros((H, W))
        for (x0, y0, r0), (x1, y1, r1) in zip(pts, pts[1:]):
            dx, dy = x1 - x0, y1 - y0; L = max(1e-6, dx * dx + dy * dy); t = np.clip(((xx - x0) * dx + (yy - y0) * dy) / L, 0, 1)
            ox, oy = xx - x0 - t * dx, yy - y0 - t * dy; r = r0 + (r1 - r0) * t; d = r - np.hypot(ox, oy); v = -(ox * .86 + oy * .5) / np.maximum(r, .5)
            k = d > best; best = np.where(k, d, best); lit = np.where(k, v, lit)
        k = best >= 0; g = np.where(lit > cut[0], CODE[tones[2]], np.where(lit > cut[1], CODE[tones[1]], CODE[tones[0]])); s.g[k] = g[k]; return s
def spread(k):
    o = k.copy(); o[1:] |= k[:-1]; o[:-1] |= k[1:]; o[:, 1:] |= k[:, :-1]; o[:, :-1] |= k[:, 1:]; return o
def around(g):
    """The outline colour each empty neighbour would get: taken from the pixel it touches."""
    o = np.zeros_like(g)
    for a, b in (((slice(1, None), slice(None)), (slice(None, -1), slice(None))), ((slice(None, -1), slice(None)), (slice(1, None), slice(None))), ((slice(None), slice(1, None)), (slice(None), slice(None, -1))), ((slice(None), slice(None, -1)), (slice(None), slice(1, None)))):
        q = np.zeros_like(g); q[a] = g[b]; o = np.where((o == 0) & (q > 0), OUT[q], o)
    return np.where(g > 0, 0, o)
class Board:
    def __init__(s): s.g = np.zeros((H, W), int)
    def lay(s, l, dx=0, dy=0, line=True):
        q = np.roll(l.g, (round(dy), round(dx)), (0, 1))
        if line: a = around(q); k = (a > 0) & (s.g > 0); s.g[k] = a[k]
        s.g[q > 0] = q[q > 0]; return s
    def done(s):
        a = around(s.g); s.g[a > 0] = a[a > 0]; return s.g
