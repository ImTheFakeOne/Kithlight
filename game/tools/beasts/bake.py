"""python3 bake.py [numbers]: draws whole sheets into game/art and notes them in atlas.json. The rows are the engine's: five faces for each movement.
w, h and foot count the sheet's own pixels; "dense": 2 says two of them make one pixel of the world."""
import sys, json, time, numpy as np; from pathlib import Path; from concurrent.futures import ProcessPoolExecutor; from pen import *; from look import make, SIZE
ART = Path(__file__).resolve().parents[2] / 'art'; DENSE = 2; MOVES = [('idle', 4, 4, True), ('walk', 6, 9, True), ('attack', 4, 10, False), ('hurt', 2, 7, False), ('faint', 4, 7, False), ('sleep', 2, 1.2, True)]
def posed(no, move, i, n):
    b = make(no, move if move in ('idle', 'walk', 'attack') else 'still', i / n); tall = {1: 9, 2: 14, 3: 23, 9: 34}[no]
    def bend(V):
        P, N = V[:, :3], V[:, 3:6]; ang, ax, off = 0, 0, np.zeros(3)
        if move == 'attack': off[2] = [-3, -4, 7, 3][i] * (1 + tall / 40); ang = [-.06, -.10, .10, .03][i]
        if move == 'hurt': off[2] = [-4, -2][i]; ang = [-.13, -.05][i]
        if move == 'faint': ang, ax = [.12, .55, 1.1, 1.38][i], 2
        if move == 'sleep': off[1] = -(tall * .52) - i * .6
        c, s = np.cos(ang), np.sin(ang); R = np.array([[1, 0, 0], [0, c, s], [0, -s, c]]) if ax == 0 else np.array([[c, s, 0], [-s, c, 0], [0, 0, 1]]); P[:] = P @ R + off; N[:] = N @ R
        if move == 'faint': P[:, 1] += np.sin(ang) * tall * .30
        P[:, 1] = np.maximum(P[:, 1], 0)
    for V in b.v: bend(V)
    return b
def one(a): no, move, i, n, f = a; w, h, y = SIZE[no]; pad = 24; return draw(posed(no, move, i, n), YAW[f], w + pad * 2, h + pad * 2, (w // 2 + pad, y + pad), DENSE)
def few(S):
    """The same picture with a small table of colours; nothing is changed."""
    flat = S.copy(); flat[flat[..., 3] == 0] = 0; u, i = np.unique(flat.reshape(-1, 4), axis=0, return_inverse=True)
    if len(u) > 256: return Image.fromarray(flat)
    im = Image.fromarray(i.reshape(S.shape[:2]).astype(np.uint8), 'P'); im.putpalette(u[:, :3].astype(np.uint8).tobytes()); im.info['transparency'] = bytes(u[:, 3].astype(np.uint8)); assert np.array_equal(np.array(im.convert('RGBA')), flat); return im
def sheet(no, pool):
    jobs = [(no, m, i, n, f) for m, n, _, _ in MOVES for f in range(5) for i in range(n)]; pics = list(pool.map(one, jobs, chunksize=4)); w, h, y = SIZE[no]; cx, cy = (w // 2 + 24) * DENSE, (y + 24) * DENSE; ink = np.any([p[..., 3] > 0 for p in pics], 0); ys, xs = np.where(ink); half = int(max(cx - xs.min(), xs.max() + 1 - cx)); half += half % DENSE; top, low = int(ys.min()) // DENSE * DENSE, -(-(int(ys.max()) + 1) // DENSE) * DENSE; W, H = half * 2, low - top
    S = np.zeros((H * 5 * len(MOVES), W * 6, 4), np.uint8)
    for (n_, m, i, n, f), p in zip(jobs, pics): r = [x[0] for x in MOVES].index(m) * 5 + f; S[r*H:(r+1)*H, i*W:(i+1)*W] = p[top:low, cx-half:cx+half]
    im = few(S); im.save(ART / f'kith-{no:03}.png', optimize=True); return dict(image=f'art/kith-{no:03}.png', w=W, h=H, foot=[half, cy - top], dense=DENSE, faces=5, anims={m: dict(row=k * 5, frames=n, fps=fps, loop=loop) for k, (m, n, fps, loop) in enumerate(MOVES)})
if __name__ == '__main__':
    atlas = json.loads((ART / 'atlas.json').read_text())
    with ProcessPoolExecutor(2) as pool:
        for no in [int(x) for x in sys.argv[1:]] or [1, 2, 3, 9]: c = time.time(); e = atlas[f'kith/{no}'] = sheet(no, pool); print(no, e['w'], e['h'], e['foot'], f'{time.time() - c:.0f}s')
    (ART / 'atlas.json').write_text('{\n' + ',\n'.join(f' {json.dumps(k)}: {json.dumps(v, separators=(",", ":"))}' for k, v in atlas.items()) + '\n}\n')
