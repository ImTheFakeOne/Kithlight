"""The pen: solid anatomy in, drawn pixels out.

HOW TO USE IT (figures of any kind, people too)
  Mat('coat', ['#110d16', dark .. light])   a material: first the outline, then key colours dark to light; they are spread over TONES steps.
        lo, hi: how much light the first and the last step need. gloss 0..1: a soft glint. glow=True: keeps its own light (eyes, embers).
  b = Body()                                units are the OLD game pixel, 24 to a world unit; +y up, +z the way it faces, +x its left; feet at y = 0.
  b.loft(points, widths, heights, 'coat')   cross sections along a curved spine: trunks, limbs, heads, plates (arc=(.2,.8) draws only the upper shell).
  b.horn(points, radius, 'horn')            tapers to a point.   b.ball(centre, radii, 'x')   an ellipsoid.
        group='trunk'  parts with one group flow into each other without a line.   bias=.05  a little lighter or darker.
        tex=lambda q: q['L'] + ...  paints on the light; may return (light, material numbers or -1). q has u (along), v (round, .5 is the ridge), p (place), n, L, z (-1 far from us, 1 near).
  img = draw(b, yaw, w, h, foot, dense=2)   RGBA array, dense * w wide. Yaws of the five faces are in YAW. foot is in units, from the top left.
  python3 look.py out.png 3 2 40,76         shows kith 2 in two facings three times enlarged; bake.py writes the sheets.

HOW IT DRAWS  Light from the upper left, soft shadows, sky light that fades in hollows. Each pixel takes the one form that fills most of it;
the light is evened out inside a form and cut into steps, so tones run in long bands. Then lines (a form in front darkens the one behind it),
an edge light, an outline in the material's hue, stairs softened with in-between tones, and no cluster smaller than a few pixels."""
import numpy as np
from numba import njit
from scipy import ndimage
from PIL import Image
SS, TONES = 3, 8
UP, LEAN = .93, .37
YAW = [0, 40, 76, 138, 180]
rgb = lambda h: np.array([int(h[i:i+2], 16) for i in (1, 3, 5)], float) / 255
M1 = np.array([[.4122214708, .5363325363, .0514459929], [.2119034982, .6806995451, .1073969566], [.0883024619, .2817188376, .6299787005]]); M2 = np.array([[.2104542553, .7936177850, -.0040720468], [1.9779984951, -2.4285922050, .4505937099], [.0259040371, .7827717662, -.8086757660]])
def to_lab(c): c = np.where(c <= .04045, c / 12.92, ((c + .055) / 1.055)**2.4); return np.cbrt(c @ M1.T) @ M2.T
def from_lab(l): c = ((l @ np.linalg.inv(M2).T)**3) @ np.linalg.inv(M1).T; c = np.clip(c, 0, 1); c = np.where(c <= .0031308, c * 12.92, 1.055 * c**(1 / 2.4) - .055); return np.round(c * 255).astype(np.uint8)
MATS, NAMES = [], {}
class Mat:
    def __init__(s, name, ramp, lo=.20, hi=1.02, gloss=0, glow=False, n=None, tight=.955):
        n = n or TONES; k = np.stack([to_lab(rgb(h)) for h in ramp]); s.name, s.gloss, s.glow, s.tight = name, gloss, glow, tight
        s.ramp = np.vstack([from_lab(k[:1]), from_lab(spline(k[1:], n))]); s.cuts = np.linspace(lo, hi, n - 1); NAMES[name] = len(MATS); MATS.append(s)
def spline(p, n):
    p = np.asarray(p, float); p = p[:, None] if p.ndim == 1 else p; k = len(p)
    if k == 2: t = np.linspace(0, 1, n)[:, None]; return p[0] * (1 - t) + p[1] * t
    q = np.vstack([2 * p[0] - p[1], p, 2 * p[-1] - p[-2]]); t = np.linspace(0, k - 1, n); i = np.minimum(t.astype(int), k - 2); f = (t - i)[:, None]; a, b, c, d = q[i], q[i+1], q[i+2], q[i+3]
    return .5 * (2 * b + (c - a) * f + (2 * a - 5 * b + 4 * c - d) * f**2 + (3 * b - a - 3 * c + d) * f**3)
unit = lambda v: v / np.maximum(np.linalg.norm(v, axis=-1, keepdims=True), 1e-9)
smooth = lambda x, a, b: (lambda t: t * t * (3 - 2 * t))(np.clip((x - a) / (b - a), 0, 1))
def cells(a, b, seed=0):
    """Broken stone: which piece a point lies on (0..1) and how far it is from the crack."""
    a, b = np.asarray(a, float), np.asarray(b, float); i, j = np.floor(a), np.floor(b); d = np.full((9,) + a.shape, 9.); c = np.zeros((9,) + a.shape); r = lambda x, y, k: np.modf(np.abs(np.sin(x * 127.1 + y * 311.7 + k * 74.7 + seed)) * 43758.5453)[0]
    for n in range(9): x, y = i + n % 3 - 1, j + n // 3 - 1; d[n] = np.hypot(x + .5 + (r(x, y, 1) - .5) * .8 - a, y + .5 + (r(x, y, 2) - .5) * .8 - b); c[n] = r(x, y, 3)
    o = np.argsort(d, 0); g = lambda q, k: np.take_along_axis(q, o[k:k+1], 0)[0]; return g(c, 0), g(d, 1) - g(d, 0)
def near(a, b, line, w0, w1):
    """How deep a point lies in a drawn stroke (over 0 is inside). line: points (a, b); the stroke goes from w0 to w1 wide."""
    L = spline(line, 28); best = np.full(np.shape(a), -9.)
    for i in range(27):
        p, q = L[i], L[i+1]; d = q - p; t = np.clip(((a - p[0]) * d[0] + (b - p[1]) * d[1]) / max(d @ d, 1e-9), 0, 1); best = np.maximum(best, w0 + (w1 - w0) * (i + t) / 27 - np.hypot(a - p[0] - d[0] * t, b - p[1] - d[1] * t))
    return best
class Body:
    def __init__(s): s.v, s.t, s.parts, s.count = [], [], [None], 0
    def grid(s, P, mat, wrap=False, tex=None, group=None, bias=0.):
        P = np.asarray(P, float); r, c = P.shape[:2]; du = np.gradient(P, axis=0)
        if wrap: Q = P[:, :-1]; d = np.roll(Q, -1, 1) - np.roll(Q, 1, 1); dv = np.concatenate([d, d[:, :1]], 1)
        else: dv = np.gradient(P, axis=1)
        n = np.cross(dv, du); ln = np.linalg.norm(n, axis=2)
        for e, k in ((0, 1), (-1, -2)): bad = ln[e] < 1e-3 * max(ln.max(), 1e-9); n[e][bad] = n[k][bad]
        n = unit(n); u, v = np.meshgrid(np.linspace(0, 1, r), np.linspace(0, 1, c), indexing='ij'); pid = len(s.parts); s.parts.append(dict(mat=NAMES[mat], tex=tex, group=group or pid, bias=bias))
        s.v.append(np.concatenate([P, n, u[..., None], v[..., None], P], 2).reshape(-1, 11)); i = np.arange((r - 1) * c).reshape(r - 1, c)[:, :-1].ravel()
        t = np.vstack([np.stack([i, i + 1, i + c], 1), np.stack([i + 1, i + c + 1, i + c], 1)]) + s.count; s.t.append(np.column_stack([t, np.full(len(t), pid)])); s.count += r * c; return pid
    def loft(s, spine, w, h=None, mat='x', n=26, m=24, sq=2., up=(0, 1, 0), arc=(0, 1), **k):
        """Cross sections w wide and h high (half sizes) along a spine. arc: part of the way round, 0 and 1 are underneath, .5 the ridge. sq: 2 round, more is boxy."""
        n, m = int(n * 1.4), int(m * 1.4); S = spline(spine, n); W = spline(w, n)[:, 0]; H = W if h is None else spline(h, n)[:, 0]; W = np.maximum(W, .02); H = np.maximum(H, .02)
        T = unit(np.gradient(S, axis=0)); U = np.asarray(up, float); side = np.cross(np.broadcast_to(U, T.shape), T); bad = np.linalg.norm(side, axis=1) < .05; side[bad] = [1, 0, 0]; side = unit(side); top = np.cross(T, side)
        a = (np.linspace(*arc, m) * 2 - .5) * np.pi; ca, sa = np.cos(a), np.sin(a); e = 2 / sq; ca, sa = np.sign(ca) * abs(ca)**e, np.sign(sa) * abs(sa)**e
        return s.grid(S[:, None] + side[:, None] * (W[:, None] * ca)[..., None] + top[:, None] * (H[:, None] * sa)[..., None], mat, wrap=tuple(arc) == (0, 1), **k)
    def ball(s, c, r, mat, **k): r = np.broadcast_to(r, 3); c = np.asarray(c, float); t = np.cos(np.linspace(np.pi, 0, 14)); q = np.sqrt(1 - t**2); return s.loft([c + [0, 0, r[2] * x] for x in t], q * r[0], q * r[1], mat, n=16, m=18, **k)
    def horn(s, pts, r, mat, tip=.15, n=18, m=12, **k): return s.loft(pts, np.linspace(1, tip, len(pts)) * r if np.isscalar(r) else r, None, mat, n=n, m=m, **k)
@njit(cache=True)
def raster(V, T, W, H, zb, out, pid):
    k = V.shape[1]
    for q in range(T.shape[0]):
        a, b, c = V[T[q, 0]], V[T[q, 1]], V[T[q, 2]]; d = (b[0]-a[0])*(c[1]-a[1])-(c[0]-a[0])*(b[1]-a[1])
        if abs(d) < 1e-9: continue
        x0 = max(0, int(np.ceil(min(a[0], b[0], c[0])))); x1 = min(W-1, int(np.floor(max(a[0], b[0], c[0])))); y0 = max(0, int(np.ceil(min(a[1], b[1], c[1])))); y1 = min(H-1, int(np.floor(max(a[1], b[1], c[1]))))
        for y in range(y0, y1+1):
            for x in range(x0, x1+1):
                l1 = ((x-a[0])*(c[1]-a[1])-(c[0]-a[0])*(y-a[1]))/d; l2 = ((b[0]-a[0])*(y-a[1])-(x-a[0])*(b[1]-a[1]))/d; l0 = 1-l1-l2
                if l0 < -1e-6 or l1 < -1e-6 or l2 < -1e-6: continue
                z = l0*a[2]+l1*b[2]+l2*c[2]
                if z > zb[y, x]:
                    zb[y, x] = z; pid[y, x] = T[q, 3]
                    for j in range(k): out[y, x, j] = l0*a[j]+l1*b[j]+l2*c[j]
@njit(cache=True)
def tidy(tone, grp, skip, least):
    """Clusters smaller than `least` inside one form take the tone round them."""
    h, w = tone.shape; seen = np.zeros((h, w), np.bool_); st = np.zeros((h * w, 2), np.int64)
    for y in range(h):
        for x in range(w):
            if grp[y, x] == 0 or skip[y, x] or seen[y, x]: continue
            g, t, n, i = grp[y, x], tone[y, x], 1, 0; st[0, 0] = y; st[0, 1] = x; seen[y, x] = True; cnt = np.zeros(32, np.int64)
            while i < n:
                a, b = st[i, 0], st[i, 1]; i += 1
                for dy, dx in ((0, 1), (1, 0), (0, -1), (-1, 0)):
                    p, q = a + dy, b + dx
                    if p < 0 or q < 0 or p >= h or q >= w or grp[p, q] != g or skip[p, q]: continue
                    if tone[p, q] == t:
                        if not seen[p, q]: seen[p, q] = True; st[n, 0] = p; st[n, 1] = q; n += 1
                    else: cnt[tone[p, q]] += 1
            if n < least and cnt.max() > 0:
                m = cnt.argmax()
                for j in range(n): tone[st[j, 0], st[j, 1]] = m
SUN = unit(np.array([-.55, .78, .50])); SKY = [unit(np.array(v, float)) for v in ((0, 1, .15), (-.9, .55, .3), (.9, .5, .3), (.1, .35, 1), (-.5, .9, -.4), (.55, .8, -.3), (-.6, .15, .8), (.6, .1, .8))]
def turn(V, yaw): a = np.radians(yaw); c, s = np.cos(a), np.sin(a); return V @ np.array([[c, 0, -s], [0, 1, 0], [s, 0, c]])
def shadow(P, T, Q, L, k, soft, give):
    """How much of the light from L reaches the points Q, 0..1."""
    x = unit(np.cross([0, 1, 0.01], L)); y = np.cross(L, x); M = np.stack([x, y, L], 1); a, b = P @ M, Q @ M; a[:, :2] *= k; b[:, :2] *= k; lo = a.min(0) - 3; a[:, :2] -= lo[:2]; b[:, :2] -= lo[:2]; w, h = int(a[:, 0].max()) + 5, int(a[:, 1].max()) + 5
    zb = np.full((h, w), -1e9); raster(a, T, w, h, zb, np.zeros((h, w, 3)), np.zeros((h, w), np.int64)); s = np.zeros(len(Q)); o = (-soft, 0, soft) if soft else (0,)
    for dy in o:
        for dx in o: s += zb[np.clip(np.round(b[:, 1] + dy).astype(int), 0, h - 1), np.clip(np.round(b[:, 0] + dx).astype(int), 0, w - 1)] <= b[:, 2] + give
    return s / len(o)**2
def draw(body, yaw, w, h, foot, dense=2, least=None, even=1.4):
    V = np.vstack(body.v); T = np.vstack(body.t).astype(np.int64); P = turn(V[:, :3], yaw); N = turn(V[:, 3:6], yaw); w, h, k = w * dense, h * dense, SS * dense; eye = np.array([0, LEAN, UP]); least = least or 3 * dense
    A = np.column_stack([(P[:, 0] + foot[0]) * k - .5, (foot[1] - (P[:, 1] * UP - P[:, 2] * LEAN)) * k - .5, P[:, 2] * UP + P[:, 1] * LEAN, N, V[:, 6:11], P]); W, H = w * SS, h * SS; zb = np.full((H, W), -1e9); out = np.zeros((H, W, A.shape[1])); pid = np.zeros((H, W), np.int64); raster(A, T, W, H, zb, out, pid)
    on = pid > 0; o = out[on]; pi = pid[on]; n = unit(o[:, 3:6]); n[n @ eye < 0] *= -1; at = o[:, 11:14] + n * .6
    lam = n @ SUN; sun = shadow(P, T, at, SUN, 3, 2, 1.6); sky = np.zeros(len(at)); tot = np.zeros(len(at))
    for d in SKY: f = np.maximum(n @ d + .25, 0); tot += f; sky += f * shadow(P, T, at, d, 1, 1, 2.2)
    sky /= np.maximum(tot, 1e-6); wrap = np.maximum((lam + .22) / 1.22, 0); L = (.05 + .30 * (n[:, 1] * .5 + .5)) * (.25 + .75 * sky) + wrap * (.10 + .62 * sun) + .16 * smooth(n @ unit(np.array([.75, -.35, .45])), .70, 1)
    parts = body.parts[1:]; mat = np.array([0] + [p['mat'] for p in parts])[pi]; spec = np.maximum(n @ unit(SUN + eye), 0) * (sun > .5); g, tg = np.array([m.gloss for m in MATS])[mat], np.array([m.tight for m in MATS])[mat]
    L = L + np.array([0] + [p['bias'] for p in parts])[pi] + g * smooth(spec, tg, tg + (1 - tg) * .75)
    mid, half = (o[:, 2].max() + o[:, 2].min()) / 2, max((o[:, 2].max() - o[:, 2].min()) / 2, 1e-6)
    for q in np.unique(pi):
        t = body.parts[q]['tex']
        if t:
            i = np.where(pi == q)[0]; r = t(dict(u=o[i, 6], v=o[i, 7], p=o[i, 8:11], n=n[i], L=L[i], z=(o[i, 2] - mid) / half))
            if isinstance(r, tuple): L[i], m2 = r; mat[i] = np.where(m2 >= 0, m2, mat[i])
            else: L[i] = r
    # one form and one material for each pixel
    key = np.zeros((H, W), np.int64); key[on] = pi * 256 + mat + 1; f = np.zeros((H, W)); f[on] = L; blk = lambda a: a.reshape(h, SS, w, SS).transpose(0, 2, 1, 3).reshape(h, w, -1); K, F, Z = blk(key), blk(f), blk(zb); glow = np.zeros(256, bool); glow[:len(MATS)] = [m.glow for m in MATS]; best = np.zeros((h, w), np.int64); bc = np.zeros((h, w), int)
    for i in range(SS * SS): c = (K == K[..., i:i+1]).sum(2) * (K[..., i] > 0); c = c + glow[(K[..., i] - 1) % 256] * (c > 0); b = c > bc; best[b] = K[..., i][b]; bc[b] = c[b]
    cover = (K > 0).sum(2) >= SS * SS * .45; best[~cover] = 0; same = K == best[..., None]; cnt = np.maximum(same.sum(2), 1); F = (F * same).sum(2) / cnt; Z = np.where(cover, np.where(same, Z, 0).sum(2) / cnt, -1e9); solid = best > 0
    part, mt = np.where(solid, (best - 1) // 256, 0), np.where(solid, (best - 1) % 256, -1); ids = {}; gid = np.array([0] + [ids.setdefault(p['group'], len(ids) + 1) for p in parts]); grp = gid[part]; glowing = np.where(mt >= 0, glow[mt], False)
    # even the light out inside each form, then cut it into steps
    if even:
        one = grp * 256 + mt; box = ndimage.find_objects(grp); E = F.copy(); pad = 4
        for q in np.unique(one[solid & ~glowing]):
            s = box[q // 256 - 1]; s = (slice(max(0, s[0].start - pad), s[0].stop + pad), slice(max(0, s[1].start - pad), s[1].stop + pad)); m = one[s] == q; a = ndimage.gaussian_filter(np.where(m, F[s], 0.), even); b = ndimage.gaussian_filter(m.astype(float), even); E[s][m] = (a / np.maximum(b, 1e-6))[m]
        F = E
    tone = np.zeros((h, w), np.int64); top = np.zeros((h, w), np.int64)
    for i, m in enumerate(MATS): q = mt == i; tone[q] = np.digitize(F[q], m.cuts) + 1; top[q] = len(m.ramp) - 1
    tidy(tone, grp * 256 + mt * (grp > 0), glowing, least); tidy(tone, grp * 256 + mt * (grp > 0), glowing, least)
    # lines and edge light
    sh = lambda a, dy, dx, fill: np.pad(a, 1, constant_values=fill)[1+dy:1+dy+h, 1+dx:1+dx+w]; line = np.zeros((h, w), bool); t2 = tone.copy()
    for dy, dx in ((0, -1), (-1, 0), (0, 1), (1, 0)):
        g2, z2 = sh(grp, dy, dx, 0), sh(Z, dy, dx, -1e9); front = solid & (g2 > 0) & (g2 != grp) & (z2 > Z + .8) & ~glowing; hard = z2 > Z + 4.5; t2[front] = np.minimum(t2[front], np.where(hard[front], 1, np.maximum(1, tone[front] - 3))); line |= front
        if dx + dy < 0: lit = solid & ~glowing & ((g2 == 0) | ((g2 != grp) & (z2 < Z - .8))) & (F > .40); t2[lit] = np.minimum(np.maximum(t2[lit], tone[lit] + 1), top[lit])
    # stairs of a line or of the edge: the inner corner takes a tone between
    dark = line | ~solid; t3 = t2.copy(); D = [sh(dark, 0, -1, True), sh(dark, -1, 0, True), sh(dark, 0, 1, True), sh(dark, 1, 0, True)]
    for i in range(4): q = solid & ~line & ~glowing & D[i] & D[(i + 1) % 4]; t3[q] = np.maximum(1, np.minimum(t3[q], (tone[q] + 1) // 2 + (0 if i else 1)))
    # a jump of many steps inside one form gets one tone between
    for dy, dx in ((0, 1), (1, 0), (0, -1), (-1, 0)): q = solid & ~line & ~glowing & (sh(grp, dy, dx, 0) == grp) & (sh(mt, dy, dx, -1) == mt) & ~sh(line, dy, dx, True) & (sh(t2, dy, dx, 0) >= t2 + 3); t3[q] = t2[q] + 1
    tone = t3; img = np.zeros((h, w, 4), np.uint8)
    for i, m in enumerate(MATS): q = mt == i; img[q, :3] = m.ramp[np.minimum(tone[q], len(m.ramp) - 1)]; img[q, 3] = 255
    # the outline, in the hue of what it borders; coloured where the light falls
    by = np.full((h, w), -1); lz = np.full((h, w), -1e9); lit = np.zeros((h, w), int)
    for dy, dx in ((0, 1), (1, 0), (0, -1), (-1, 0)): m2, z2, t = sh(mt, dy, dx, -1), sh(Z, dy, dx, -1e9), sh(tone, dy, dx, 0); q = ~solid & (m2 >= 0) & (z2 > lz); by[q] = m2[q]; lz[q] = z2[q]; lit[q] = (dx + dy > 0) * (1 + (t[q] >= 5)) * (t[q] >= 3)
    for i, m in enumerate(MATS): q = by == i; img[q, :3] = m.ramp[lit[q]]; img[q, 3] = 255
    return img
def frame(body, yaw, w, h, foot, dense=2): return Image.fromarray(draw(body, yaw, w, h, foot, dense))
