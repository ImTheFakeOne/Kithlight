"""The shared body: how it stands and strides in five facings, and the limbs drawn on it. f = forward, s = to its own left, h = up."""
from math import sqrt
from px import *
FACES = ["s", "se", "e", "ne", "n"]
FWD = dict(s=(0, .42), se=(.72, .3), e=(1, 0), ne=(.72, -.3), n=(0, -.42)); LEFT = dict(s=(1, 0), se=(.72, -.22), e=(.12, -.3), ne=(-.72, -.22), n=(-1, 0))
def at(face, f, s, h): a, b = FWD[face], LEFT[face]; return CX + f * a[0] + s * b[0], GY - h + f * a[1] + s * b[1]
def joint(a, b, l0, l1, way):
    """The knee or elbow between a and b (f, h), bent the given way."""
    dx, dy = b[0] - a[0], b[1] - a[1]; d = min(sqrt(dx * dx + dy * dy), l0 + l1 - .05); k = (l0 * l0 - l1 * l1 + d * d) / (2 * d); u = sqrt(max(0, l0 * l0 - k * k)); D = sqrt(dx * dx + dy * dy) or 1
    return a[0] + dx / D * k - way * dy / D * u, a[1] + dy / D * k + way * dx / D * u
#         ankle f, h, how the boot sits
STRIDE = [(8, 4, "heel"), (5, 3, "flat"), (0, 3, "flat"), (-6, 4.5, "toe"), (-5, 8, "toe"), (3, 6, "flat")]
SWING = [-6, -4, 0, 6, 4, 0]
class Pose:
    """legs[side] = (f, s, h, roll); arms[side] = (f, s, h); side 1 is its own left, -1 its right."""
    def __init__(p, anim, k, stance=1.):
        p.anim, p.k, p.walk = anim, k, anim == "walk"
        if p.walk:
            p.bob = [0, 1, 0, 0, 1, 0][k]; p.legs = {}; p.arms = {}
            for side, q in ((1, k), (-1, (k + 3) % 6)): f, h, r = STRIDE[q]; p.legs[side] = (f, side * 2.6, h, r); p.arms[side] = (SWING[q] + 1, side * 9.6, 19.5 + abs(SWING[q]) * .3)
            p.sway = [-2, -1, 1, 2, 1, -1][k]; p.trail = [2, 3, 3, 2, 3, 3][k]; p.breath = 0
        else:
            p.bob = 0; p.breath = [0, 0, 1, 1][k]; p.sway = [0, 0, 1, 1][k]; p.trail = [0, 1, 1, 0][k]
            p.legs = {1: (4.5, 4.6 * stance, 3, "flat"), -1: (-1.5, -4 * stance, 3, "flat")}; p.arms = {1: (2.5, 10.2, 19), -1: (1, -10.4, 18.5)}
FOOT = {
 "s": {"flat": (-3, 0, ".GHG.\n.GHGF\nGHIGF\nGHHGF\nEFFFE"), "heel": (-3, 0, ".GHG.\nGHIHF\nGIIGF\nGHHGF\nEEEEE"), "toe": (-2, 0, ".GG.\nFGGF\nEFFE")},
 "se": {"flat": (-3, 0, ".GHG...\n.FGHG..\n.FGHIHG\n.EFGHGF\n..EEEEE"), "heel": (-3, 0, ".GHG..G\n.FGHHIG\n.FFGHG.\n.EEFE.."), "toe": (-3, 0, ".GHG..\nFGHHG.\nEFGHHG\n.EEFGF")},
 "e": {"flat": (-3, 0, ".GHG....\n.FGHG...\n.FGGHIHG\n.FFFGGGF\n.EEEEEEE"), "heel": (-3, 0, "..GHG..G\n.FGHG.IG\n.FFGHHG.\n.EFFGE..\n..EE...."), "toe": (-4, 0, "...GHG.\nFGGHG..\nEFGGHG.\n.EFFGHG\n..EEFGF")},
 "ne": {"flat": (-3, -1, ".GHG...\n.GHGHG.\n.FGHGF.\n.FFGFE.\n.EEEE.."), "heel": (-3, -1, ".GHGHG.\n.FGGF..\n.EFFE.."), "toe": (-3, 0, ".GHG..\nFGHG..\nFGHHG.\nFFGGF.\nEEEE..")},
 "n": {"flat": (-2, -1, ".GHG\n.GHF\nGHGF\nFGGF\nEEEE"), "heel": (-2, -1, ".GHG\nFGGF\nEFFE"), "toe": (-2, 0, "GHHG\nGHHF\nGHGF\nFGGF\nEEEE")}}
def leg(b, face, p, side, slim=0.):
    """Thigh and shin in cloth, a tall boot with a turned cuff, and the foot."""
    f, s, h, roll = p.legs[side]; hip = (0, 22 - p.bob); kf, kh = joint(hip, (f, h), 10.4, 9.8, 1); far = face in ("e", "se", "ne") and side == (1 if face != "ne" else 1)
    H0, K, A = at(face, 0, side * 2.6, hip[1]), at(face, kf, (s + side * 2.6) / 2 + side * .5, kh), at(face, f, s, h); t, o = ("AAB", "EFG") if far else ("ABC", "FGH")
    l = Layer(); l.limb(t, (*H0, 3.3 - slim), (*K, 2.6 - slim / 2)); m = (K[0] + (A[0] - K[0]) * .12, K[1] + (A[1] - K[1]) * .12)
    x, y, rows = FOOT[face][roll]; rows = rows.translate(str.maketrans("GHI", "FGH")) if far else rows
    l.limb(o, (*m, 2.7 - slim / 2), (*A, 1.9)); l.map(A[0] + x, A[1] - 1 + y, rows); c = o[2] if not far else "G"
    l.line(c, (m[0] - 2.6, m[1]), (m[0] + 2, m[1])); l.line("E", (m[0] - 2.6, m[1] + 1), (m[0] + 2.6, m[1] + 1)); b.lay(l)
HAND = "vu\nuvt\ntus"
def arm(b, face, p, side, tones="bcd", cuff="hij", wide=2.7, hand=True, to=None, forearm=None, grip=8, reach=1.):
    f, s, h = to or p.arms[side]; s *= reach; sh = (0, 32 - p.bob); ef, eh = joint(sh, (f, h), 7.4, 7.4, -1)
    S, E_, Q = at(face, 0, side * grip, sh[1]), at(face, ef, (side * (grip + .6) + s) / 2 + side * 1.2, eh), at(face, f, s, h)
    l = Layer(); l.limb(tones, (*S, wide + .3), (*E_, wide - .4), ((E_[0] + Q[0]) / 2, (E_[1] + Q[1]) / 2, wide - .6))
    m = (E_[0] + (Q[0] - E_[0]) * .35, E_[1] + (Q[1] - E_[1]) * .35); l.limb(forearm or cuff, (*m, wide - .5), (*Q, wide - 1)); 
    if hand: l.map(Q[0] - 1, Q[1], HAND)
    b.lay(l); return Q
