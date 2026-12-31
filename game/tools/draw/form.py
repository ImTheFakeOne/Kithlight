"""Drawn forms for dense figures (48 px to a world unit). Every part is a shape drawn by hand in the plane, facing by facing: an outline curve,
how full it is, where its folds run. It is lit once, and each pixel takes one step of its material's hand-picked ramp. No scaling down, no blur, no dither.
Units: one unit = 2 pixels; x from the middle of the figure, y down the page with the ground at 60 (belt about 36, shoulders 28, chin 24)."""
import numpy as np
from PIL import Image, ImageDraw
from scipy import ndimage as nd
from numba import njit
S = 2; W, H = 136, 152; CX, GY = 68, 134; SS = 4      # the drawing board in pixels, and the spot between the feet
SUN = np.array([-.50, -.62, .60]); SUN /= np.linalg.norm(SUN)
MATS = []; ID = {}
ZONES = {}
def zone(name, line, *cols):
    """A colour zone: its fixed outline colour and its 8 exact colours, dark to light. The game swaps those 8, so no other zone may use them."""
    assert len(cols) == 8, name; ZONES[name] = [line, *cols]; mat(name, name)
def mat(name, zone, bias=0., cut=(.24, .93), gloss=0.):
    """A stuff made in a zone's colours: darker or lighter (bias), softer or harder light (cut), with a glint (gloss, about .985)."""
    r = np.array([[int(c[i:i + 2], 16) for i in (0, 2, 4)] for c in ZONES[zone]], np.uint8); d = dict(name=name, zone=zone, ramp=r, cuts=np.linspace(*cut, 7), bias=bias, gloss=gloss, n=8)
    if name in ID: MATS[ID[name]] = d
    else: ID[name] = len(MATS); MATS.append(d)
def curve(p, closed=True, n=10):
    """A smooth line through the points; a point with a third value is a sharp corner."""
    p = [tuple(q) for q in p]; k = len(p); c = [len(q) > 2 for q in p]; q = np.array([x[:2] for x in p], float); out = []
    for i in range(k if closed else k - 1):
        a, b = q[i], q[(i + 1) % k]; z = 2 * a - b if c[i] or (not closed and i == 0) else q[i - 1]; d = 2 * b - a if c[(i + 1) % k] or (not closed and i == k - 2) else q[(i + 2) % k]
        t = np.linspace(0, 1, n, endpoint=False)[:, None]; out.append(.5 * (2 * a + (b - z) * t + (2 * z - 5 * a + 4 * b - d) * t ** 2 + (3 * a - z - 3 * b + d) * t ** 3))
    return np.vstack(out + ([] if closed else [q[-1:]]))
YY, XX = np.mgrid[0:H, 0:W].astype(float)
px = lambda x, y: (CX + x * S, GY + (y - 60) * S)
def along(pts, pad=1e9):
    """For every pixel near a line: distance to it, and how far along it (0..1) the nearest point lies. Also the window of the board it looked at."""
    q = np.column_stack(px(pts[:, 0], pts[:, 1])); w = window(q, pad); X, Y = XX[w], YY[w]; d = np.full(X.shape, 1e9); u = np.zeros(X.shape); L = np.r_[0, np.cumsum(np.hypot(*np.diff(q, axis=0).T))]; T = max(L[-1], 1e-6)
    _line(q, L / T, X, Y, d, u); return d, u, w
def window(q, pad): lo, hi = q.min(0) - pad, q.max(0) + pad; return np.s_[int(max(0, min(H - 1, lo[1]))):int(max(1, min(H, hi[1] + 2))), int(max(0, min(W - 1, lo[0]))):int(max(1, min(W, hi[0] + 2)))]
@njit(cache=True)
def _line(q, L, X, Y, d, u):
    for y in range(X.shape[0]):
        for x in range(X.shape[1]):
            for i in range(len(q) - 1):
                vx, vy = q[i + 1, 0] - q[i, 0], q[i + 1, 1] - q[i, 1]; l = max(vx * vx + vy * vy, 1e-9); a, b = X[y, x] - q[i, 0], Y[y, x] - q[i, 1]; t = min(1., max(0., (a * vx + b * vy) / l)); e = ((a - t * vx) ** 2 + (b - t * vy) ** 2) ** .5
                if e < d[y, x]: d[y, x] = e; u[y, x] = L[i] + t * (L[i + 1] - L[i])
@njit(cache=True)
def _calm(t, part, free, small):
    """Groups of fewer than `small` pixels take the tone most of their neighbours in the same part have."""
    h, w = t.shape; seen = np.zeros((h, w), np.bool_); st = np.zeros((h * w, 2), np.int64); D = ((0, 1), (1, 0), (0, -1), (-1, 0))
    for y in range(h):
        for x in range(w):
            if seen[y, x] or not free[y, x]: continue
            n = 1; st[0, 0], st[0, 1] = y, x; seen[y, x] = True; i = 0; votes = np.zeros(16, np.int64)
            while i < n:
                a, b = st[i, 0], st[i, 1]; i += 1
                for dy, dx in D:
                    c, e = a + dy, b + dx
                    if c < 0 or e < 0 or c >= h or e >= w or not free[c, e] or part[c, e] != part[y, x]: continue
                    if t[c, e] != t[y, x]: votes[t[c, e]] += 1
                    elif not seen[c, e]: seen[c, e] = True; st[n, 0], st[n, 1] = c, e; n += 1
            if n < small and votes.sum() > 0:
                v = votes.argmax()
                for k in range(n): t[st[k, 0], st[k, 1]] = v
def grow(a): o = a.copy(); o[1:] |= a[:-1]; o[:-1] |= a[1:]; o[:, 1:] |= a[:, :-1]; o[:, :-1] |= a[:, 1:]; return o
class Form:
    def __init__(s, mat, line=.34, shade=.17, bias=0.): s.mat, s.line, s.shade, s.bias = mat, line, shade, bias; s.on = np.zeros((H, W), bool); s.h = np.zeros((H, W)); s.add = np.zeros((H, W)); s.spec = np.zeros((H, W)); s.past = None
    def shape(s, pts, full=3., puff=.85, soft=1.2):
        """A closed outline, rounded over from its edge for `full` units."""
        c = curve(pts); x, y = px(c[:, 0], c[:, 1]); w = window(np.column_stack([x, y]), 6); hh, ww = s.on[w].shape; y0, x0 = w[0].start, w[1].start
        i = Image.new("1", (ww * SS, hh * SS)); ImageDraw.Draw(i).polygon(list(zip((x - x0 + .5) * SS, (y - y0 + .5) * SS)), fill=1); m = np.array(i)
        b = lambda a: a.reshape(hh, SS, ww, SS).mean((1, 3)); on = b(m.astype(float)) >= .5; R = full * S; d = np.minimum(nd.distance_transform_edt(np.pad(m, 1))[1:-1, 1:-1] / SS, R)
        h = b(R * np.sqrt(np.maximum(0, 1 - (1 - d / R) ** 2))) * puff; k = nd.gaussian_filter(on.astype(float), soft) + 1e-6; h = nd.gaussian_filter(h * on, soft) / k; s.h[w] = np.where(on, np.maximum(h, np.where(s.on[w], s.h[w], 0)), s.h[w]); s.on[w] |= on; return s
    def tube(s, pts, r, puff=.95, n=8):
        """A sleeve, leg, lock or strap: a line with a half width at each point."""
        c = curve([p[:2] for p in pts], False, n); r = np.interp(np.linspace(0, len(pts) - 1, len(c)), range(len(pts)), r) * S; d, u, w = along(c, r.max() + 3); L = np.r_[0, np.cumsum(np.hypot(*np.diff(c, axis=0).T))]; rr = np.interp(u, L / max(1e-6, L[-1]), r)
        on = d <= rr; h = np.sqrt(np.maximum(0, (rr + .5) ** 2 - d ** 2)) * puff; s.h[w] = np.where(on & (~s.on[w] | (h > s.h[w])), h, s.h[w]); s.on[w] |= on; return s
    def band(s, a, b, r0, r1=None, puff=.95):
        """A cuff or a strap round a limb: straight ends, round across. From a to b, half widths r0 and r1."""
        a, b = np.array(a[:2], float), np.array(b[:2], float); r1 = r0 if r1 is None else r1; v = (b - a) / max(np.hypot(*(b - a)), .01); n = np.array([-v[1], v[0]])
        t = Form(s.mat).tube([tuple(a - v * 3), tuple(a), tuple(b), tuple(b + v * 3)], [r0, r0, r1, r1], puff); k = Form(s.mat).shape([(*(a - n * r0), 1), (*(b - n * r1), 1), (*(b + n * r1), 1), (*(a + n * r0), 1)], 1); on = t.on & k.on; s.h = np.where(on, t.h, s.h); s.on |= on; s.past = np.where(t.on, t.h, 0 if s.past is None else s.past); return s      # past its straight ends the round goes on, so they do not darken
    def fold(s, pts, w, d, taper=1):
        """A fold: a ridge (d > 0) or a valley (d < 0), w units wide, dying away towards both ends (taper 1), only its end (2) or not at all (0)."""
        e, u, k = along(curve(pts, False), w * S * 3.2 + 1); t = np.sin(np.pi * np.clip(u, 0, 1)) ** .6 if taper == 1 else (1 - u) ** .7 if taper == 2 else 1.; s.h[k] += d * S * t * np.exp(-(e / (w * S)) ** 2); return s
    def tone(s, d, pts=None, full=None):
        """Lighter or darker over a whole region."""
        if pts is None: s.add += d; return s
        t = Form(s.mat).shape(pts); s.add[t.on] += d; return s
    def slope(s, x=0., y=0., at=(0, 40)): x0, y0 = px(*at); s.add += ((XX - x0) * x + (YY - y0) * y) / S / 10; return s
    def cut(s, other): s.on &= ~other.on; return s
    def inside(s, other): s.on &= other.on; return s
    def box(s, pad=5):
        y, x = np.where(s.on.any(1))[0], np.where(s.on.any(0))[0]
        return None if not len(y) else np.s_[max(0, y[0] - pad):y[-1] + pad + 1, max(0, x[0] - pad):x[-1] + pad + 1]
    def light(s, w):
        on = s.on[w]; h = np.where(on, s.h[w], 0); ho = np.where(on, h, nd.uniform_filter(h, 3) / np.maximum(nd.uniform_filter(on.astype(float), 3), 1e-6) * .6)
        if s.past is not None: ho = np.where(~on & (s.past[w] > 0), s.past[w], ho)
        gx = nd.convolve(ho, [[1, 0, -1], [2, 0, -2], [1, 0, -1]]) / 8; gy = nd.convolve(ho, [[1, 2, 1], [0, 0, 0], [-1, -2, -1]]) / 8
        n = np.stack([-gx, -gy, np.ones_like(gx)], -1); n /= np.linalg.norm(n, axis=-1, keepdims=True); lam = np.maximum(n @ SUN, 0); half = SUN + [0, 0, 1]; half /= np.linalg.norm(half); s.spec = np.maximum(n @ half, 0)
        return .20 + .78 * lam + .10 * np.clip(n @ np.array([.70, .45, .3]), 0, 1) + s.add[w] + s.bias + MATS[ID[s.mat]]["bias"]
class Board:
    def __init__(s): s.mat = np.full((H, W), -1); s.L = np.zeros((H, W)); s.fix = np.full((H, W), -1); s.part = np.zeros((H, W), int); s.n = 0
    def lay(s, f, cast=(1, 2), keep=False):
        s.n += 1; w = f.box()
        if w is None: return s
        L = f.light(w); on = f.on[w]; q = s.mat[w] >= 0; sL = s.L[w]
        if f.shade:                                    # its shadow on what lies behind, then the line round it
            sh = np.zeros_like(on)
            for k in (1, 2): dy, dx = cast[1] * k, cast[0] * k; sh[dy:, dx:] |= on[:on.shape[0] - dy, :on.shape[1] - dx]
            sL[sh & q & ~on] -= f.shade
        if f.line:
            e = grow(on) & ~on & q; lit = np.zeros_like(on); lit[:-1] |= on[1:]; lit[:, :-1] |= on[:, 1:]; sL[e] -= np.where(lit[e], f.line * .75, f.line * 1.15)
        g = MATS[ID[f.mat]]["gloss"]
        if g: L = L + np.where(f.spec > g, .25, 0)
        sL[on] = L[on]; s.mat[w][on] = ID[f.mat]; s.fix[w][on] = -1; s.part[w][on] = s.n; return s
    def dab(s, x, y, rows, mats, centre=True, on=None):
        """Finishing by hand, pixel by pixel. '-' '=' '#' darker by 1, 2, 3 steps, '+' '*' lighter by 1, 2; a letter from mats gives a material and a step.
        on="skin": touch only pixels that show that stuff now."""
        rows = rows.strip("\n").split("\n"); x0, y0 = px(x, y); x0 = int(round(x0)); y0 = int(round(y0))
        if centre: x0 -= max(map(len, rows)) // 2
        ok = None if on is None else s.mat == ID[on]
        for j, r in enumerate(rows):
            for i, c in enumerate(r):
                X, Y = x0 + i, y0 + j
                if c in ". " or not (0 <= X < W and 0 <= Y < H) or ok is not None and not ok[Y, X]: continue
                if c in "-=#+*":
                    if s.mat[Y, X] >= 0: m = MATS[s.mat[Y, X]]; s.L[Y, X] += {"-": -1, "=": -2, "#": -3, "+": 1, "*": 2}[c] * (m["cuts"][1] - m["cuts"][0])
                else: m, t = mats[c]; s.mat[Y, X] = ID[m]; s.fix[Y, X] = t; s.part[Y, X] = s.part[Y, X] or s.n
        return s
    def done(s):
        t = np.zeros((H, W), int); on = s.mat >= 0
        for i, m in enumerate(MATS): q = s.mat == i; t[q] = np.digitize(s.L[q], m["cuts"]) + 1
        free = on & (s.fix < 0)
        for _ in range(2): _calm(t, s.part, free, 3)   # no lone or paired pixels inside one part
        t = np.where(s.fix >= 0, s.fix, t); img = np.zeros((H, W, 4), np.uint8)
        for i, m in enumerate(MATS): q = s.mat == i; img[q, :3] = m["ramp"][np.minimum(t[q], m["n"])]; img[q, 3] = 255
        near = np.full((H, W), -1); lit = np.zeros((H, W), bool)   # the outline: the material's own dark, a step softer where light falls
        for dy, dx in ((0, 1), (1, 0), (0, -1), (-1, 0)):
            mm = np.roll(s.mat, (-dy, -dx), (0, 1)); tt = np.roll(t, (-dy, -dx), (0, 1)); q = ~on & (mm >= 0) & (near < 0); near[q] = mm[q]; lit |= q & (dx + dy > 0) & (tt >= 5)
        for i, m in enumerate(MATS): q = near == i; img[q, :3] = m["ramp"][0]; img[q, 3] = 255; q &= lit; img[q, :3] = m["ramp"][1]
        return Image.fromarray(img, "RGBA")

# ---- the zones: eight exact colours each, reserved -----------------------------------------------------------------------------
zone("skin", "2f1620", "5a2c32", "7a4039", "985945", "b3714f", "cb8b62", "dea57a", "ecbd92", "f8dab2")
zone("hair", "190d15", "2c181d", "432628", "5b3830", "744b34", "8d5f3b", "a67645", "bf8f56", "d8ac70")
zone("beard", "190d16", "2d191f", "44272a", "5c3932", "754c36", "8e603d", "a77747", "c09058", "d9ad72")
zone("eyes", "0b0d14", "141b28", "22303f", "33495c", "476479", "5f8096", "7d9cae", "a0b9c6", "c8dae0")
zone("main", "0b1022", "131b38", "1b294f", "253a68", "324e80", "456796", "5f83ab", "7f9fbe", "a5bed2")
zone("trim", "15111b", "221d29", "322c3a", "443d4a", "585059", "6e6568", "867c79", "a0968e", "bcb2a6")
zone("leather", "190e16", "2b1a22", "42282a", "5a3830", "744b38", "906144", "ac7a52", "c79666", "e0b683")
zone("metal", "10131f", "1c2332", "2e3848", "445061", "5f6d7d", "7f8e9b", "a3b1ba", "c7d2d6", "eaf3f0")
zone("glow", "5a2018", "b8461c", "d4661f", "ee8a2c", "f9a83c", "ffc458", "ffda7a", "ffeca2", "fff8d0")   # fixed: lantern flame and glass
zone("white", "2f1620", "6d6a74", "85838c", "9c9ba2", "b2b2b6", "c6c7c8", "d8dad8", "e6e8e4", "f2f3ee")  # fixed: the white of the eye
# stuffs. Add your own in your own file: mat("name", "zone", bias, cut, gloss), name starting with your outfit, as "o3-quilt".
mat("skin", "skin", .02, (.22, .95)); mat("hair", "hair", -.02); mat("beard", "beard", -.02); mat("main", "main", -.075); mat("lining", "main", -.42, (.24, 1.1)); mat("trim", "trim", -.06); mat("leather", "leather", -.06)
mat("trousers", "trim", -.17); mat("boot", "leather", -.17); mat("jerkin", "leather", -.15); mat("metal", "metal", -.03, (.26, 1.04), .985); mat("iron", "metal", -.17, (.24, 1.0), .985)
