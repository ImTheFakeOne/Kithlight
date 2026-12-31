"""Hair as solid locks on a skull. A lock is a tapered body running along a line in space; the head turns, the locks turn with it.
Every pixel belongs to one lock and takes one tone of one ramp: no blur, no mixing of zones.
Space: X to the figure's left, Y up from the chin, Z out through the nose; one unit is 2 pixels (form.py's unit)."""
import numpy as np
from math import sin, cos, pi, radians
from numba import njit
from scipy import ndimage as nd
from form import ID
YAW = dict(s=0, se=44, e=90, ne=136, n=180); PITCH = radians(9); SS = 5
SUN = np.array([-.50, -.62, .60]); SUN /= np.linalg.norm(SUN); HALF = SUN + [0, 0, 1]; HALF /= np.linalg.norm(HALF)
BAND = np.array([-.42, -.50, .76]); BAND /= np.linalg.norm(BAND)
W, H, CX, CY = 120, 130, 60.5, 61.1; HS = .83; OFF = (8, 3)     # the board in pixels, the chin at (CX, CY); a head's size on the body; from here to form.py's board
class Head:
    """Measures of a skull, in units. scale: width, height, depth against the man's."""
    def __init__(s, w=1., h=1., d=1., jaw=1.): s.c = np.array([0, 7.9 * h, -.6]); s.r = np.array([4.8 * w, 5.95 * h, 4.95 * d]); s.w, s.h, s.d, s.jaw = w, h, d, jaw
    def at(s, az, t, lift=1.):
        """A point over the scalp. az: 0 brow, 90 left ear, 180 nape. t: 0 crown, 1 widest line, above 1 straight down (1 = 5 units). lift: 1 on the skin."""
        a = radians(az); q = min(t, 1) * pi / 2; v = np.array([sin(a) * sin(q), cos(q), cos(a) * sin(q)]) * s.r * lift
        if t > 1: v[1] -= (t - 1) * 5
        return s.c + v
    def over(s, x, q, lift=1.):
        """A point on the line that runs from brow over the crown to the nape, x units beside the middle. q: -1 brow side, 0 crown, 1 back, above 1 straight down."""
        a = min(q, 1) * pi / 2; m = max(0., 1 - (x / s.r[0]) ** 2) ** .5; v = np.array([x / s.r[0], m * cos(a), -m * sin(a)]) * s.r * lift
        if q > 1: v[1] -= (q - 1) * 5
        return s.c + v
def spline(p, n=9):
    p = np.asarray(p, float); k = len(p)
    if k == 2: return p[0] + (p[1] - p[0]) * np.linspace(0, 1, n * 2)[:, None]
    q = np.vstack([2 * p[0] - p[1], p, 2 * p[-1] - p[-2]]); out = []; t = np.linspace(0, 1, n, endpoint=False)[:, None]
    for i in range(1, k): z, a, b, d = q[i - 1], q[i], q[i + 1], q[i + 2]; out.append(.5 * (2 * a + (b - z) * t + (2 * z - 5 * a + 4 * b - d) * t ** 2 + (3 * a - z - 3 * b + d) * t ** 3))
    return np.vstack(out + [p[-1:]])
@njit(cache=True)
def splat(P, R, T, M, K, I, zb, nb, tb, mb, kb, ib, ss, cx, cy):
    h, w = zb.shape
    for i in range(len(P)):
        r = R[i] * 2 * ss; x = (cx + P[i, 0] * 2) * ss; y = (cy + P[i, 1] * 2) * ss; z = P[i, 2] * 2 * ss
        for v in range(max(0, int(y - r)), min(h, int(y + r) + 2)):
            for u in range(max(0, int(x - r)), min(w, int(x + r) + 2)):
                a = (u - x) / r; b = (v - y) / r; d = a * a + b * b
                if d > 1: continue
                c = (1 - d) ** .5; q = z + c * r
                if q > zb[v, u]: zb[v, u] = q; nb[v, u, 0] = a; nb[v, u, 1] = b; nb[v, u, 2] = c; tb[v, u] = T[i]; mb[v, u] = M[i]; kb[v, u] = K[i]; ib[v, u] = I[i]
class Hair:
    def __init__(s, head, mass=.42, shine=.28, band=.075, dark=.34, seam=.15, fill=.12): s.fill = fill; s.head = head; s.P, s.R, s.K, s.I, s.G, s.F, s.V = [], [], [], [], [], [], []; s.n = 0; s.mass, s.shine, s.band, s.dark, s.seam = mass, shine, band, dark, seam
    def lock(s, pts, r, k=0., root=.10, tip=.06, polar=True, id=None, n=9, gloss=1., free=0., weave=0.):
        """pts: places over the scalp (az, t, lift) or, with polar=False, points in space. r: half width at each point. k: lighter or darker. free: 1 if it hangs clear of the head and is lit by itself. weave: a plait, with this much of its length to a crossing."""
        p = [s.head.at(*q) if polar else np.array(q, float) for q in pts]; c = spline(p, n); L = np.r_[0, np.cumsum(np.linalg.norm(np.diff(c, axis=0), axis=1))]; m = max(int(L[-1] / .11), 3); g = np.linspace(0, L[-1], m); c = np.column_stack([np.interp(g, L, c[:, i]) for i in range(3)]); u = g / max(L[-1], 1e-6)
        rr = np.interp(u, np.linspace(0, 1, len(r)), r); s.n += 1; s.P.append(c); s.R.append(rr); s.K.append(k - root * np.clip(1 - u * 5, 0, 1) + tip * u); s.I.append(np.full(m, s.n if id is None else id)); s.G.append(np.full(m, gloss)); s.F.append(np.full(m, free)); s.V.append(g / weave + 1 if weave else np.zeros(m)); return s
    def scalp(s, line, k=-.16, lift=1.03, r=.42, gloss=.4):
        """The hair close to the skin, down to the hairline: line(az) gives t."""
        for az in np.arange(0, 360, 5):
            t1 = line(az); ts = np.arange(0, t1 + .001, .05)
            for t in ts: s.P.append(s.head.at(az, t, lift)[None]); s.R.append([r]); s.K.append([k]); s.I.append([0]); s.G.append([gloss]); s.F.append([0.]); s.V.append([0.])
        return s
    def ball(s, c, r, k=0., gloss=1.): s.n += 1; s.P.append(np.array(c, float)[None]); s.R.append([r]); s.K.append([k]); s.I.append([s.n]); s.G.append([gloss]); s.F.append([0.]); s.V.append([0.]); return s
    def draw(s, face, solid=True, thr=-1.2, zone=None):
        """-> tone maps (0 none, 1..8) for the whole hair and for the part in front, and the front part's lock numbers."""
        th = radians(YAW[face]); c, q = cos(th), sin(th); cp, sp = cos(PITCH), sin(PITCH)
        def turn(v): x = v[:, 0] * c + v[:, 2] * q; d = v[:, 2] * c - v[:, 0] * q; return np.column_stack([x, -v[:, 1] * cp + d * sp, d * cp + v[:, 1] * sp])
        P = np.vstack(s.P); R = np.concatenate(s.R).astype(float); K = np.concatenate(s.K).astype(float); I = np.concatenate(s.I).astype(np.int64); G = np.concatenate(s.G).astype(float); Q = turn(P)
        T = np.zeros_like(P); same = I[1:] == I[:-1]; T[:-1][same] = (Q[1:] - Q[:-1])[same]; T[1:][same & (np.linalg.norm(T[1:], axis=1) == 0)] = (Q[1:] - Q[:-1])[same & (np.linalg.norm(T[1:], axis=1) == 0)]; T /= np.maximum(np.linalg.norm(T, axis=1), 1e-6)[:, None]
        M = turn((P - s.head.c) / s.head.r * [1, 1, 1]); low = np.clip((s.head.c[1] - P[:, 1]) / 3, 0, 1); Mh = turn(np.column_stack([P[:, 0] / s.head.r[0], np.zeros(len(P)), (P[:, 2] - s.head.c[2]) / s.head.r[2]])); M = M * (1 - low)[:, None] + Mh * low[:, None]; M /= np.maximum(np.linalg.norm(M, axis=1), 1e-6)[:, None]; F = np.concatenate(s.F); J = (I * 7919 % 13) / 13 - .5
        def run(occ):
            z = np.full((H * SS, W * SS), -1e9); n, t, m = (np.zeros((H * SS, W * SS, 3)) for _ in range(3)); k = np.zeros((H * SS, W * SS, 5)); i = np.full((H * SS, W * SS), -1)
            if occ is not None: O, Ro = occ; splat(turn(O) * HS, Ro * HS, np.zeros_like(O), np.zeros_like(O), np.zeros((len(O), 5)), np.full(len(O), -2), z, n, t, m, k, i, SS, CX, CY)
            splat(Q * HS, R * HS, T, M, np.column_stack([K, G, F, J, np.concatenate(s.V)]), I, z, n, t, m, k, i, SS, CX, CY); return z, n, t, m, k, i
        def tones(z, n, t, m, k, i, cut):
            on = i >= 0; ms = (s.mass * (1 - k[..., 2]))[..., None]; nn = n * (1 - ms) + m * ms; nn /= np.maximum(np.linalg.norm(nn, axis=-1, keepdims=True), 1e-6); lam = np.maximum(nn @ SUN, 0); back = np.clip(nn @ np.array([.75, .3, .45]), 0, 1)
            e = m @ BAND - .93 + k[..., 3] * .10; hi = np.exp(-(e / s.band) ** 2) * (1 - k[..., 2]) + k[..., 2] * .5 * (n @ HALF > .93)     # the shine runs round the head in one broken band
            zz = np.where(on, z, 0); w = nd.gaussian_filter(on.astype(float), 2.2 * SS) + 1e-6; ao = np.clip((nd.gaussian_filter(zz, 2.2 * SS) / w - z) / (2 * SS), 0, 2.2); zz1 = nd.maximum_filter(np.where(on, z, -1e9), 2 * SS - 3) - z; gap = np.clip(zz1 / (2 * SS) - .22, 0, .8)
            L = .20 + .56 * lam + .0 + s.fill * back + s.shine * hi * k[..., 1] * (.3 + .7 * n[..., 2] ** 2) + k[..., 0] - .14 * ao - s.dark * gap
            wv = k[..., 4]; c_ = (n[..., 1] * t[..., 0] - n[..., 0] * t[..., 1]) / np.maximum(np.hypot(t[..., 0], t[..., 1]), .2); f = (wv + .5 * (c_ > 0) + .42 * np.abs(c_)) % 1      # a plait: strands lean in from both sides by turns
            L = np.where(wv > 0, .52 + .20 * lam - .05 * (c_ * np.sign(t[..., 1] + 1e-9) < 0) + k[..., 0] + np.where(f < .40, -.44, np.where(f > .70, .20, .04)), L)
            use = on if cut is None else on & (z > cut * 2 * SS); b = lambda a: a.reshape(H, SS, W, SS).swapaxes(1, 2).reshape(H, W, -1)
            U, Ib, Lb = b(use), b(i), b(L); cov = U.mean(-1); own = np.full((H, W), -1); Lp = np.zeros((H, W)); Zb = b(z); Zp = np.zeros((H, W))
            for y, x in zip(*np.where(cov >= .5)):
                v = Ib[y, x][U[y, x]]; j = np.bincount(v).argmax(); own[y, x] = j; Lp[y, x] = Lb[y, x][U[y, x]][v == j].mean(); Zp[y, x] = Zb[y, x][U[y, x]][v == j].mean()
            seam = np.zeros((H, W), bool)                      # where one lock lies over another, the lower one keeps a dark line
            for dy, dx in ((0, 1), (0, -1), (1, 0), (-1, 0)): o2, z2 = np.roll(own, (dy, dx), (0, 1)), np.roll(Zp, (dy, dx), (0, 1)); seam |= (own >= 0) & (o2 > 0) & (o2 != own) & (z2 > Zp + .3)
            Fp = np.zeros((H, W)); Fb = b(k[..., 2]); Fp[own >= 0] = Fb[own >= 0].max(-1); Lp[seam] -= s.seam * (1 + Fp[seam])
            return own, Lp
        full = tones(*run(None), None); front = tones(*run(solid if isinstance(solid, tuple) else s.solid() if solid else None), thr)
        return s.clean(*full), s.clean(*front), front[0]
    def solid(s):
        """The skull, face and neck that hide what is behind them."""
        h = s.head; out, rad = [], []
        for y in np.linspace(-1, 1, 9):
            for a in np.linspace(0, 2 * pi, 17): e = (1 - y * y) ** .5; out.append(h.c + np.array([e * sin(a), y, e * cos(a)]) * (h.r - .6)); rad.append(.6)
        for y, x, z0, z1 in ((6.2, 3.8, -2.4, 3.3), (4.6, 3.5, -1.6, 3.3), (3.0, 2.8, -.8, 3.2), (1.7, 2.0, .2, 3.1), (.8, 1.2, 1.2, 2.9)):
            for u in np.linspace(-1, 1, 7):
                for v in np.linspace(0, 1, 6): out.append([u * x * h.jaw * (1 - .45 * v * v), y * h.h, z0 + (z1 - z0) * v]); rad.append(.75)
        for y in np.linspace(-3, 4, 9): out.append([0, y, -.9]); rad.append(2.1)
        return np.array(out, float), np.array(rad, float)
    def clean(s, own, L, cuts=np.linspace(.20, .92, 7)):
        t = np.where(own >= 0, np.digitize(L, cuts) + 1, 0); on = own >= 0
        for _ in range(2):
            for v in range(1, 9):
                lab, c = nd.label(t == v)
                if not c: continue
                z = np.bincount(lab.ravel())
                for j in np.where(z[1:] < 3)[0]:
                    k = lab == j + 1; r = nd.binary_dilation(k) & on & ~k
                    if r.any(): b = np.bincount(t[r]); near = np.where(b == b.max())[0]; t[k] = near[np.abs(near - v).argmin()]
        lab, c = nd.label(t > 0, np.ones((3, 3)))              # no crumbs beside the hair
        for j in range(1, c + 1):
            if (lab == j).sum() < 6: t[lab == j] = 0
        return t
MEMO = {}
def lay(b, g, make, key, stuff, layer, thr=-1.2, line=.34, shade=.2, solid=True, bare=None):
    """Put a hair or beard on hero's board: its tones as they are, its line and its shadow on the skin.
    bare: this many pixels in from its edge the clipped hair is only a shade on the skin (99: all of it, but for a row beside the locks)."""
    k = (*key, g.sex, g.face)
    if k not in MEMO: MEMO[k] = make().draw(g.face, thr=thr, solid=solid)
    t = MEMO[k][0 if layer == "under" else 1].copy()
    if stuff == "beard" and g.face in ("ne", "n"): t[int(CY) - (4 if g.face == "ne" else 9):] = 0      # what hangs below the jaw is hidden by the body
    big = np.zeros(b.mat.shape, int); dx, dy = OFF[0] + round(g.head_at[0] * 2), OFF[1] + round(g.head_at[1] * 2); y0, x0 = max(0, dy), max(0, dx); q = t[y0 - dy:, x0 - dx:][:big.shape[0] - y0, :big.shape[1] - x0]; big[y0:y0 + q.shape[0], x0:x0 + q.shape[1]] = q
    on = big > 0; skin = (b.mat >= 0) & ~on
    if bare and layer == "over":
        own = np.zeros_like(big); q = MEMO[k][2][y0 - dy:, x0 - dx:][:big.shape[0] - y0, :big.shape[1] - x0]; own[y0:y0 + q.shape[0], x0:x0 + q.shape[1]] = q; clip = on & (own == 0); locks = on & ~clip
        thin = clip & ~nd.binary_dilation(locks, iterations=1 if bare < 50 else 2) & (nd.binary_dilation(skin, iterations=bare) if bare < 50 else True); on &= ~thin; k_ = thin & (b.mat == ID["skin"]); b.fix[k_] = -1; b.L[k_] -= .20 if bare < 50 else .30; big[clip & on] = 2 + (bare < 50); b.part[k_] = b.n + 1; b.n += 1
        line *= .5; shade *= .3
    if g.face == "e": line, shade = line * .6, shade * .5
    if layer == "over": e = nd.binary_dilation(on) & skin; b.L[(nd.shift(on, (2, 1), order=0) | nd.shift(on, (1, 1), order=0)) & skin & ~e] -= shade * .55; b.L[e] -= line * .75
    b.n += 1; b.mat[on] = ID[stuff]; b.fix[on] = big[on]; b.part[on] = b.n; return on
