"""Bones for animals on four legs, drawn with the same pen as the people. Places are (forward, to its own left, up) in units, the ground under the middle of the back at 0.
A front leg bends back at the elbow, a hind leg forward at the stifle and back again at the hock. Side 1 is its own left, -1 its right (the near one when it faces east)."""
from folk import *
from math import pi
class Beast:
    def __init__(q, face, size=1.): q.face, q.z, q.b = face, size, Board(); q.lift = 0.; q.pitch = 0.
    def at(q, p):
        f, s, h = p[:3]; a, l = FWD[q.face], LEFT[q.face]; return (f * a[0] + s * l[0]) * q.z, 60 - (h - f * a[1] - s * l[1]) * q.z
    def up(q, p): """A place on the trunk: it rises, sinks and tips with the stride."""; return p[0], p[1], p[2] + q.lift + q.pitch * p[0]
    def tube(q, stuff, pts, r, lay=True, into=None, **k):
        f = into or Form(stuff, **k); f.tube([q.at(p) for p in pts], [v * q.z for v in r])
        if lay and not into: q.b.lay(f)
        return f
    def flat(q, stuff, c, pts, full=1.6, puff=.85, lay=True, **k):
        """A shape in the plane of the picture round a place c."""
        x, y = c; f = Form(stuff, **k).shape([(x + p[0] * q.z, y + p[1] * q.z, *p[2:]) for p in pts], full * q.z, puff)
        if lay: q.b.lay(f)
        return f
    def far(q, side): return side == 1 and q.face in ("se", "e", "ne")
def step(t, reach, lift, stance=.62):
    """Where a paw is at time t of its round (0..1): on the ground going back, then through the air to the front. -> forward, up, how far it is tipped"""
    t %= 1
    if t < stance: u = t / stance; return reach * (1 - 2 * u), 0., -.5 * max(0, u - .8) / .2
    u = (t - stance) / (1 - stance); return -reach * cos(pi * u), lift * sin(pi * u), -.9 * (1 - u) ** .8 + .25 * u
def fore(q, side, S, P, tip, l, r, stuff, sock=None, toes=1.):
    """S: point of the shoulder, P: (f, s, h) of the paw. l: upper arm, forearm, pastern. r: half widths at shoulder, elbow, wrist."""
    d = -.13 if q.far(side) else 0.; f, s, h = P; W = (f - l[2] * sin(-tip * .9 + .25), h + l[2] * cos(tip)); e = joint((S[0], S[2]), W, l[0], l[1], -1); m = (S[1] + s) / 2
    pts = [S, (e[0], m, e[1]), (W[0], s, W[1]), (f, s, h + .7 * toes)]; q.tube(stuff, pts, [r[0], r[1], r[2], r[2] * .95], bias=d, line=.24, shade=.10); paw(q, f, s, h, tip, r[2], d, sock or stuff, toes); return e
def hind(q, side, H_, P, tip, l, r, stuff, sock=None, toes=1.):
    """H_: hip, l: thigh, shank, hock to paw. r: thigh, stifle, hock."""
    d = -.13 if q.far(side) else 0.; f, s, h = P; a = -tip + .18; K = (f - l[2] * sin(a), h + l[2] * cos(a)); e = joint((H_[0], H_[2]), K, l[0], l[1], 1); m = (H_[1] + s) / 2
    q.tube(stuff, [H_, ((H_[0] + e[0]) / 2 - .3, m, (H_[2] + e[1]) / 2), (e[0], m, e[1]), ((e[0] * .4 + K[0] * .6), s, e[1] * .4 + K[1] * .6), (K[0], s, K[1])], [r[0], r[0] * .95, r[1], (r[1] + r[2]) / 2 * .85, r[2]], bias=d, line=.24, shade=.10)
    q.tube(stuff, [(K[0], s, K[1]), (f, s, h + .7 * toes)], [r[2], r[2] * .95], bias=d, line=.1, shade=0); paw(q, f, s, h, tip, r[2], d, sock or stuff, toes); return e
def paw(q, f, s, h, tip, r, d, stuff, z):
    c, n = cos(tip), sin(tip); F = lambda u, v: (f + u * c - v * n, s, h + .75 * z + u * n + v * c); k = Form(stuff, bias=d + .03, line=.18, shade=.06)
    if q.face in "sn": x, y = q.at((f, s, h)); u = r * 1.18 * q.z; k.shape([(x - u * .9, y - 1.5 * z * q.z), (x + u * .9, y - 1.5 * z * q.z), (x + u, y - .3), (x + u * .7, y, 1), (x - u * .7, y, 1), (x - u, y - .3)], 1, .8)
    else: k.tube([q.at(F(-.3, 0)), q.at(F(1.5 * z, -.12))], [.85 * z * q.z * 1.05, .75 * z * q.z])
    q.b.lay(k)
WALK = {(-1, 1): 0., (1, 1): .25, (-1, -1): .5, (1, -1): .75}                  # (hind -1 / fore 1, side): left hind, left fore, right hind, right fore
GALLOP = {(-1, 1): .0, (-1, -1): .12, (1, 1): .46, (1, -1): .60}
