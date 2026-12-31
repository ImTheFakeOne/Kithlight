"""A 64x64 cell drawn by hand in planes. Every pixel holds a material and a tone, never a blended colour: no blur, no gradients, no scaling."""
from PIL import Image

N = 64

def spline(pts, closed=True, n=8):
    """Catmull-Rom through the points, so a jaw or a fold can be given with few of them."""
    out, m = [], len(pts)
    for i in range(m if closed else m - 1):
        g = (lambda k: pts[k % m]) if closed else (lambda k: pts[min(m - 1, max(0, k))])
        p0, p1, p2, p3 = g(i - 1), g(i), g(i + 1), g(i + 2)
        for s in range(n):
            t = s / n
            out.append(tuple(.5 * (2 * p1[a] + (p2[a] - p0[a]) * t + (2 * p0[a] - 5 * p1[a] + 4 * p2[a] - p3[a]) * t * t + (3 * p1[a] - p0[a] - 3 * p2[a] + p3[a]) * t ** 3) for a in (0, 1)))
    return out if closed else out + [pts[-1]]

def inside(pts):
    """Pixels whose middle lies in the shape."""
    got = set()
    for y in range(N):
        yy, xs = y + .5, []
        for (x1, y1), (x2, y2) in zip(pts, pts[1:] + pts[:1]):
            if (y1 <= yy) != (y2 <= yy): xs.append(x1 + (yy - y1) * (x2 - x1) / (y2 - y1))
        xs.sort()
        for a, b in zip(xs[::2], xs[1::2]):
            for x in range(N):
                if a <= x + .5 < b: got.add((x, y))
    return got

class Cel:
    def __init__(self, ramps): self.r, self.p = ramps, {}
    def copy(self): c = Cel(self.r); c.p = dict(self.p); return c
    def put(self, mat, tone, px, on=None):
        """Paint pixels; `on` keeps the paint to materials already there."""
        on = on and (on.split() if isinstance(on, str) else on)
        for q in px:
            if 0 <= q[0] < N and 0 <= q[1] < N and (not on or (self.p.get(q) or ('',))[0] in on): self.p[q] = (mat, tone)
    def fill(self, mat, tone, pts, soft=True, on=None): self.put(mat, tone, inside(spline(pts) if soft else pts), on)
    def shade(self, mat, tone, pts, soft=False): self.fill(mat, tone, pts, soft, on=mat)
    def line(self, mat, tone, pts, on=None, soft=False):
        pts = spline(pts, False) if soft else pts; px = []
        for (x1, y1), (x2, y2) in zip(pts, pts[1:]):
            n = max(1, round(max(abs(x2 - x1), abs(y2 - y1))))
            px += [(int(x1 + (x2 - x1) * i / n), int(y1 + (y2 - y1) * i / n)) for i in range(n + 1)]
        self.put(mat, tone, px, on)
    def stamp(self, x, y, rows, key):
        """Pixels typed by hand: a letter is a (material, tone), a space or dot leaves what is there."""
        for j, row in enumerate(rows.strip('\n').split('\n')):
            for i, ch in enumerate(row):
                if ch in key: self.put(*key[ch], [(x + i, y + j)])
    def edge(self, mats, tone=0, against=None):
        """An outline in the material's own darkest tone, inside its border."""
        mats = mats.split(); hit = []
        for (x, y), (m, t) in self.p.items():
            if m not in mats: continue
            for q in ((x + 1, y), (x - 1, y), (x, y + 1), (x, y - 1)):
                o = self.p.get(q)
                if 0 <= q[0] < N and 0 <= q[1] < N and (o is None or o[0] != m) and (against is None or (o or ('bg',))[0] in against.split()): hit.append((m, x, y)); break
        for m, x, y in hit: self.p[x, y] = (m, tone)
    def lone(self):
        """Pixels with no neighbour of their own colour: each must be meant."""
        return [q for q, v in self.p.items() if not any(self.p.get((q[0] + i, q[1] + j)) == v for i in (-1, 0, 1) for j in (-1, 0, 1) if i or j)]
    def image(self):
        im = Image.new('RGBA', (N, N)); o = im.load()
        for (x, y), (m, t) in self.p.items():
            h = self.r[m][t]; o[x, y] = tuple(int(h[i:i + 2], 16) for i in (1, 3, 5)) + (255,)
        return im
