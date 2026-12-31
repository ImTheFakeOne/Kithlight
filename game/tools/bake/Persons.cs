using System.Numerics;
namespace Bake;
/// <summary>The people, sculpted.</summary>
static class Persons
{
    static Vector3 V(float x, float y, float z) => new(x, y, z); static float Bump(float x, float c, float s) { float q = (x - c) / s; return MathF.Exp(-q * q); }
    sealed class Kit { public int Skin, Stubble, Lip, Hair, Coat, Lining, Leather, Dark, Linen, Trousers, Steel, Iron, Brass, Glass, Sole; }
    static Kit Paints(Figure g, string skin, string stubble, string hair, string coat, string lining) => new()
    {
        Skin = g.Ply(skin, p => { p.Wrap = .34f; p.Low = .14f; p.High = .80f; p.Soft = 1; }), Stubble = g.Ply(stubble, p => { p.Wrap = .34f; p.Low = .14f; p.High = .80f; p.Soft = 1; }), Lip = g.Ply("2a1217 5d2b2c 8e4a42 b86a58 d38a72", p => p.Wrap = .3f), Hair = g.Ply(hair, p => { p.Low = .16f; p.High = .92f; p.Shine = .90f; p.Soft = 1; }), Coat = g.Ply(coat, p => { p.Soft = 3; p.High = .90f; }), Lining = g.Ply(lining, p => p.Soft = 2),
        Leather = g.Ply("1c1013 341c1b 57302a 7f4a35 a66f49 c99763 e3bd87", p => { p.Shine = .95f; p.High = .90f; }), Dark = g.Ply("130d12 221619 39272a 543c3a 73574c 957764 b39781", p => { p.Shine = .95f; p.High = .92f; }), Linen = g.Ply("241b1b 4b3c37 766456 a28f78 c9b798 e8dcbd fbf3da"), Trousers = g.Ply("17120f 2c241f 473a30 655442 857158 a69273 c3b192", p => p.Soft = 3),
        Steel = g.Ply("11141c 1e2430 36414f 566578 8494a4 b9c6cc f6f9f2", p => { p.Metal = true; p.Soft = 1; p.Low = .12f; p.High = .95f; }), Iron = g.Ply("0f0e14 1b1b24 30313c 4b4d59 6e7078 9c9d9d d4d3c5", p => { p.Metal = true; p.Soft = 1; p.Low = .12f; p.High = .95f; }), Brass = g.Ply("1f120e 43241a 70421f a36c2a cf9a3f efcb70 fff0b4", p => { p.Metal = true; p.Soft = 1; p.Low = .12f; p.High = .95f; }),
        Glass = g.Ply("7c3517 d8701f f39a35 ffc258 ffe08a fff3bf fffdf0", p => { p.Glow = true; p.Low = .40f; p.High = 1.02f; p.Soft = 2; }), Sole = g.Ply("0f0a0d 1b1215 2a1d1f 3d2c2b 564039 6f5649 8a6f5c"),
    };
    static void Bones(Figure g, float sh = 13.2f, float hip = 5.3f)
    {
        g.Bone("pelvis", "root", 0, 47, 0); g.Bone("chest", "pelvis", 0, 57, 0); g.Bone("neck", "chest", 0, 72.5f, -.6f); g.Bone("head", "neck", 0, 76.5f, 0); g.Bone("hair", "head", 0, 92, -7); g.Bone("back", "chest", 0, 70, -6);
        foreach (var (n, q) in new[] { ("L", 1f), ("R", -1f) }) { g.Bone("thigh" + n, "pelvis", q * hip, 46, 0); g.Bone("shin" + n, "thigh" + n, q * (hip + .3f), 25, .6f); g.Bone("foot" + n, "shin" + n, q * (hip + .5f), 6, -1); g.Bone("skirt" + n, "pelvis", q * 4, 54, 0); g.Bone("arm" + n, "chest", q * sh, 69.5f, -.4f); g.Bone("fore" + n, "arm" + n, q * (sh + 1.2f), 55.5f, -.4f); g.Bone("hand" + n, "fore" + n, q * (sh + 1.6f), 43.5f, 0); }
    }
    static readonly (string, float)[] Sides = [("L", 1f), ("R", -1f)];
    static void Legs(Figure g, Kit k, float hip = 5.3f)
    {
        g.On("pelvis").Wrap(k.Trousers, 0, 360, [(57, 9.4f, 7, 0), (51, 10.2f, 7.6f, 0), (46, 10.2f, 7.4f, -.2f), (42, 6, 5, -.2f), (40.5f, 1, 1, -.2f)]);
        foreach (var (n, q) in Sides)
        {
            float x = hip * q; g.Along(4.2f, "thigh" + n, "shin" + n).Loft(k.Trousers, [V(x, 48, 0), V(x * 1.02f, 37, .7f), V(x * 1.06f, 27, 1.1f), V(x * 1.06f, 19, 0)], [5.4f, 5.5f, 4.4f, 4.2f], [6.2f, 6.2f, 4.9f, 4.6f]);
            g.Along(3, "shin" + n, "foot" + n).Loft(k.Leather, [V(x * 1.06f, 24.5f, .5f), V(x * 1.08f, 17, -.7f), V(x * 1.09f, 9.5f, -1.0f), V(x * 1.09f, 4.5f, -.7f)], [4.9f, 4.8f, 3.6f, 3.6f], [5.5f, 5.4f, 4.1f, 4.2f], 2, true, 28, 22);
            g.On("shin" + n).Wrap(k.Leather, 0, 360, [(26.4f, 5.5f, 6.0f, .7f), (24.5f, 5.9f, 6.4f, .6f), (20.4f, 5.6f, 6.2f, 0)], null, x * 1.06f, 2); g.Over = .4f; g.Wrap(k.Dark, 0, 360, [(12.6f, 4.35f, 4.9f, -1), (10.6f, 4.15f, 4.6f, -1)], null, x * 1.09f, 2); g.Ball(k.Brass, V(x * 1.09f + q * 4.3f, 11.6f, -.4f), .7f, 1.1f, 1.1f); g.Over = 0;
            g.On("foot" + n).Loft(k.Leather, [V(x * 1.10f, 4.2f, -3.6f), V(x * 1.12f, 4.6f, 0), V(x * 1.16f, 3.5f, 5), V(x * 1.20f, 2.6f, 9.2f)], [3.0f, 3.5f, 3.5f, 2.5f], [3.2f, 3.6f, 2.7f, 1.7f], 2.3f, false, 26, 18, 0, Vector3.UnitX); g.Loft(k.Sole, [V(x * 1.10f, .9f, -4.6f), V(x * 1.12f, .9f, 0), V(x * 1.17f, .9f, 5), V(x * 1.21f, 1.1f, 10)], [3.1f, 3.4f, 3.8f, 2.6f], [.95f, .8f, .8f, .8f], 3, false, 20, 16, 0, Vector3.UnitX);
        }
    }
    /// <summary>A hand hanging from a wrist: palm, four fingers, thumb. `grip` closes it round a handle.</summary>
    static void Hand(Figure g, Kit k, string n, float q, float x, bool grip)
    {
        g.On("hand" + n).Loft(k.Skin, [V(q * x, 45, -.1f), V(q * (x + .1f), 41.5f, .3f), V(q * (x + .1f), 37.6f, .7f)], [2.0f, 1.8f, 1.6f], [2.2f, 2.9f, 2.9f], 2.3f);
        for (int i = 0; i < 4; i++) { float z = 2.7f - i * 1.5f, l = i is 1 or 2 ? 1 : .86f; if (grip) g.Loft(k.Skin, [V(q * (x + .2f), 38, z), V(q * (x + .9f), 35.6f, z + .1f), V(q * (x - .1f), 33.9f, z + .1f), V(q * (x - 1.8f), 34.4f, z)], [1.05f, 1.05f, 1.0f, .8f]); else g.Loft(k.Skin, [V(q * (x + .1f), 38, z), V(q * (x + .2f), 38 - 2.7f * l, z + .3f), V(q * (x - .5f), 38 - 5.1f * l, z + .6f), V(q * (x - 1.5f), 38 - 6.4f * l, z + .7f)], [1.05f, 1.0f, .9f, .7f]); }
        g.Loft(k.Skin, grip ? [V(q * (x - .6f), 41, 2.4f), V(q * (x - 1.6f), 38, 3.6f), V(q * (x - 2.0f), 35.8f, 2.6f)] : [V(q * (x - .5f), 41.4f, 2.4f), V(q * (x - 1.0f), 38.6f, 4.0f), V(q * (x - 1.2f), 36.2f, 4.3f)], [1.3f, 1.15f, .8f]);
    }
    static void Sleeves(Figure g, int cloth, float sh = 13.2f) { foreach (var (n, q) in Sides) g.Along(3.6f, "arm" + n, "fore" + n).Loft(cloth, [V(q * (sh - 1.6f), 70.6f, -.6f), V(q * (sh + .2f), 65.5f, -.4f), V(q * (sh + 1.1f), 56, -.7f), V(q * (sh + 1.5f), 49, -.2f), V(q * (sh + 1.6f), 45, 0)], [4.0f, 4.7f, 3.8f, 3.5f, 3.1f], [4.6f, 5.1f, 4.2f, 3.8f, 3.3f]); }
    static void Bracers(Figure g, Kit k, float sh = 13.2f)
    {
        foreach (var (n, q) in Sides) { float x = q * (sh + 1.45f); g.On("fore" + n).Over = .3f; g.Loft(k.Leather, [V(x, 54, -.5f), V(x, 52.6f, -.4f), V(x * 1.005f, 48, -.1f), V(x * 1.01f, 44.4f, 0)], [4.5f, 4.35f, 3.95f, 3.7f], [4.9f, 4.7f, 4.2f, 3.9f], 2, true, 26, 14); g.Over = .7f; foreach (float y in new[] { 51.6f, 46.6f }) { g.Loft(k.Dark, [V(x, y + .8f, -.3f), V(x, y - .8f, -.2f)], [4.55f - (52 - y) * .1f], [4.95f - (52 - y) * .12f], 2, true, 26, 4); g.Ball(k.Brass, V(x + q * 1.2f, y, 4.6f - (52 - y) * .1f), .9f, 1.0f, .6f); } g.Over = 0; }
    }
    /// <summary>A living skull: brow, sockets, cheekbones, nose, lips and jaw are raised out of one surface, so light falls over them the same from every side.</summary>
    static void Head(Figure g, Kit k, Vector3 c, float wide = 1, float jaw = 1, float nose = 1)
    {
        g.Skull = c; g.Along(1.6f, "neck", "chest"); g.On("neck").Loft(k.Skin, [V(0, 69, -1.2f), V(0, 73, -1.0f), V(0, 77, -.6f), V(0, 80, -.6f)], [4.6f, 3.9f, 3.9f, 4.4f], [4.4f, 4.0f, 4.1f, 4.6f], 2, true); float[] mx = [.93f, 1.02f * jaw, .99f * jaw, .97f, 1.0f, .985f, .97f, .95f, .95f];
        float M(float t) => Figure.Along(mx, (t + 1) / 2); g.On("head").Surf(k.Skin, (u, v) =>
        {
            float ph = v * MathF.PI, th = (u - .5f) * MathF.Tau; var d = V(MathF.Sin(ph) * MathF.Sin(th), MathF.Cos(ph), MathF.Sin(ph) * MathF.Cos(th)); float t = d.Y, X = d.X, Z = d.Z; X = MathF.Sign(X) * MathF.Pow(MathF.Abs(X), .92f); float x = X * 7.9f * wide * M(t), y = t * 10.3f, front = Math.Clamp(Z * 2.2f, 0, 1); front = front * front * (3 - 2 * front); float back = t < -.15f ? 1 - .60f * Math.Clamp((-.15f - t) / .7f, 0, 1) : 1, z = Z > 0 ? MathF.Pow(Z, .86f) * 8.5f : Z * 9.4f * back; if (t < -.4f && Z > 0) z += 1.0f * (-.4f - t);
            float ax = MathF.Abs(x), f = 0; f += .75f * Bump(y, 2.3f, 1.0f) * Bump(ax, 3.2f, 2.6f) - 1.25f * Bump(y, .3f, 1.35f) * Bump(ax, 3.3f, 1.9f) + .55f * Bump(y, -2.1f, 1.7f) * Bump(ax, 4.9f, 1.7f) - .35f * Bump(y, -4.6f, 1.8f) * Bump(ax, 4.3f, 1.4f);
            float run = Math.Clamp((2.0f - y) / 5.0f, 0, 1); if (y < 2.2f) f += nose * (.6f + 2.5f * MathF.Pow(run, 1.25f)) * Bump(x, 0, .95f + .75f * run) * (y > -3.1f ? 1 : MathF.Max(0, 1 - (-3.1f - y) / 1.0f)) + nose * .55f * Bump(y, -2.8f, .8f) * Bump(ax, 1.55f, .65f);
            f += .85f * Bump(y, -5.8f, 2.0f) * Bump(x, 0, 2.6f) + .42f * Bump(y, -5.1f, .55f) * Bump(x, 0, 2.0f) - .45f * Bump(y, -5.85f, .4f) * Bump(x, 0, 2.6f) + .5f * Bump(y, -6.6f, .6f) * Bump(x, 0, 1.7f) - .45f * Bump(y, -7.6f, .6f) * Bump(x, 0, 2.0f) + .8f * Bump(y, -9.0f, 1.2f) * Bump(x, 0, 2.2f);
            return c + V(x + MathF.Sign(x) * .45f * jaw * Bump(y, -5.6f, 1.8f) * (1 - front) * Math.Clamp(Z + .6f, 0, 1), y, z + f * front);
        }, 96, 72, (p, u, v) => { var q = p - c; if (q.Z > 4 && MathF.Abs(q.X) < 2.3f && q.Y < -4.75f && q.Y > -7.0f) return k.Lip; return q.Y < -3.9f - .16f * MathF.Max(0, 5 - MathF.Abs(q.X)) + .9f * MathF.Max(0, MathF.Abs(q.X) - 5.4f) && q.Z > -3.4f ? k.Stubble : k.Skin; });
        foreach (var (_, q) in Sides) { g.Loft(k.Skin, [V(q * 7.6f, c.Y + 1.8f, c.Z - .9f), V(q * 8.3f, c.Y - .2f, c.Z - .9f), V(q * 7.7f, c.Y - 2.6f, c.Z - .3f)], [.7f, .95f, .6f], [1.5f, 1.7f, .9f]); }
    }
    static void Lantern(Figure g, Kit k, Vector3 grip)
    {
        g.On("lamp"); float x = grip.X, z = grip.Z, y = grip.Y; g.Loft(k.Iron, [V(x, y - 5.4f, z - 4.3f), V(x, y - 1.6f, z - 3.7f), V(x, y + .2f, z - 1.6f), V(x, y + .3f, z + 1.6f), V(x, y - 1.6f, z + 3.7f), V(x, y - 5.4f, z + 4.3f)], [.55f], null, 2, false, 8, 26);
        g.Ball(k.Iron, V(x, y - 3.6f, z), 1.0f, 1.2f, 1.0f); g.Loft(k.Iron, [V(x, y - 4.2f, z), V(x, y - 5.4f, z), V(x, y - 7.6f, z), V(x, y - 8.2f, z)], [1.2f, 2.0f, 4.7f, 5.0f], null, 2.6f, true, 28, 10); g.Loft(k.Iron, [V(x, y - 8.1f, z), V(x, y - 9.0f, z)], [5.0f], null, 2.6f, true, 28, 3);
        g.Loft(k.Glass, [V(x, y - 8.8f, z), V(x, y - 11.5f, z), V(x, y - 15, z), V(x, y - 17.4f, z)], [3.6f, 3.9f, 3.9f, 3.5f], null, 2.6f, true, 28, 12); g.Loft(k.Iron, [V(x, y - 17.2f, z), V(x, y - 18.2f, z), V(x, y - 19.8f, z), V(x, y - 20.2f, z)], [4.4f, 4.7f, 4.4f, 3.4f], null, 2.6f, false, 28, 10);
        g.Over = .5f; foreach (var (a, b) in new[] { (1f, 1f), (1f, -1f), (-1f, 1f), (-1f, -1f) }) g.Loft(k.Iron, [V(x + a * 3.35f, y - 8.8f, z + b * 3.35f), V(x + a * 3.45f, y - 17.4f, z + b * 3.45f)], [.55f], null, 2, true, 8, 6); g.Loft(k.Brass, [V(x, y - 17.3f, z), V(x, y - 18.0f, z)], [4.85f], null, 2.6f, true, 28, 3); g.Over = 0;
    }
    static Func<float, float, float> Folds(params (float At, float Wide, float Deep)[] f) => (an, v) => { float s = 0, k = MathF.Pow(Math.Clamp(v, 0, 1), 1.25f); foreach (var (at, w, d) in f) s += d * Bump(an, at, w); return s * k; };
    /// <summary>A warden of the roads.</summary>
    public static Figure Keeper()
    {
        var g = new Figure(); var k = Paints(g, "2b1518 5b302c 84503f aa7253 c99069 dfae83 efcba0 fbe4c0", "2b1518 50302e 734a3e 95674f b18564 c9a27c d9b991 e6cba6", "150c0e 291715 452a20 67432d 8c6040 b3855a dcb482", "0c0e18 151a2d 1e2945 2b3c60 3d5479 587395 7e99b2", "150c12 2c151c 48222a 683439 87504c a7735f"); Bones(g); Legs(g, k);
        // Shirt, then a leather jerkin
        g.On("chest").Wrap(k.Linen, -62, 62, [(75.2f, 4.9f, 4.4f, -.4f), (72, 6.6f, 5.8f, 0), (66, 8.2f, 7.4f, .4f)]); g.Over = .2f; g.Wrap(k.Leather, -78, 78, [(70.4f, 9.4f, 6.4f, .4f), (65, 11.4f, 8.2f, .5f), (59, 10.4f, 7.8f, .3f), (53, 10.2f, 7.8f, .1f)], null, 0, 2.3f, (a, v) => v < .35f ? -4.4f * Bump(a, 0, 26) * (1 - v / .35f) : 0); g.Over = 0;
        // The coat, body and skirts: heavy wool, few folds
        g.On("chest").Wrap(k.Coat, 27, 333, [(74, 6.4f, 5.4f, -1.2f), (72.4f, 10.2f, 6.6f, -.9f), (69.5f, 13.0f, 8.0f, -.6f), (64, 13.2f, 8.9f, -.2f), (58.5f, 11.2f, 8.4f, 0), (54, 11.0f, 8.4f, 0)], (a, v) => .5f * Bump(a, 150, 16) * v + .5f * Bump(a, 214, 18) * v, 0, 2.3f);
        (float, float, float, float)[] skirt = [(55.6f, 10.9f, 8.4f, 0), (50, 11.6f, 9.1f, -.2f), (38, 13.2f, 10.8f, -.8f), (25, 14.5f, 12.2f, -1.5f), (16.5f, 15.2f, 12.9f, -2.0f)];
        g.On("skirtL").Wrap(k.Coat, 24, 184, skirt, Folds((40, 12, 1.5f), (76, 15, 2.0f), (118, 15, 1.7f), (156, 13, 2.1f)), 0, 2.1f, (a, v) => v > .9f ? .8f * MathF.Sin(a * .09f) * (v - .9f) * 10 : 0); g.On("skirtR").Wrap(k.Coat, -184, -24, skirt, Folds((-44, 13, 1.7f), (-84, 15, 1.8f), (-124, 14, 2.0f), (-160, 12, 1.6f)), 0, 2.1f, (a, v) => v > .9f ? .7f * MathF.Sin(a * .11f) * (v - .9f) * 10 : 0);
        // Edges: leather binding down both fronts
        g.Over = .4f; foreach (var (n, q) in Sides) { var fold = n == "L" ? Folds((40, 12, 1.5f)) : Folds((-44, 13, 1.7f)); g.On("skirt" + n).Wrap(k.Dark, q * 22.5f, q * 27.5f, [.. skirt.Select(s => (s.Item1, s.Item2 + .3f, s.Item3 + .3f, s.Item4))], fold, 0, 2.1f); g.On("chest").Wrap(k.Dark, q * 25.5f, q * 31f, [(72.6f, 10.4f, 6.8f, -.9f), (69.5f, 13.3f, 8.3f, -.6f), (64, 13.5f, 9.2f, -.2f), (58.5f, 11.5f, 8.7f, 0), (56, 11.3f, 8.6f, 0)], null, 0, 2.3f); } g.Over = 0;
        Sleeves(g, k.Coat); Bracers(g, k); Hand(g, k, "L", 1, 14.8f, false); Hand(g, k, "R", -1, 14.8f, true);
        // Collar, standing and turned out
        g.On("chest"); g.Over = .3f; g.Wrap(k.Coat, 34, 326, [(71.6f, 8.6f, 6.4f, -1.0f), (74.6f, 7.0f, 6.2f, -1.2f), (77.6f, 7.8f, 7.2f, -1.8f), (79.2f, 9.0f, 8.6f, -2.4f)], null, 0, 2.1f, (a, v) => -1.8f * v * Bump(a, 34, 22) - 1.8f * v * Bump(a, 326, 22));
        // Belt and what hangs on it
        g.On("pelvis"); g.Over = .6f; g.Wrap(k.Leather, 0, 360, [(57.4f, 11.9f, 9.3f, 0), (56.6f, 12.2f, 9.6f, 0), (53.6f, 12.3f, 9.7f, 0), (52.8f, 12.0f, 9.4f, 0)], null, 0, 2.2f); g.Over = 1.0f; g.Loft(k.Brass, [V(-2.4f, 57.2f, 10), V(2.4f, 57.2f, 10), V(2.4f, 53, 10.1f), V(-2.4f, 53, 10.1f), V(-2.4f, 57.0f, 10)], [.6f], null, 2, false, 8, 40); g.Loft(k.Brass, [V(-.6f, 55.1f, 10.4f), V(2.6f, 55.1f, 10.4f)], [.45f]); g.Over = .4f;
        foreach (var (x, y, z, w, h, t) in new[] { (9.6f, 50.2f, 7.4f, 3.1f, 3.6f, .75f), (-10.2f, 50.6f, 6.4f, 2.7f, 3.2f, -.85f) }) { var turn = Matrix4x4.CreateRotationY(t); Vector3 O(float a, float b, float c) => V(x, y, z) + Vector3.Transform(V(a, b, c), turn); g.Surf(k.Leather, (u, v) => { float p = v * MathF.PI, an = u * MathF.Tau, r = MathF.Pow(MathF.Sin(p), .45f), ca = MathF.Cos(an), sa = MathF.Sin(an); return O(MathF.Sign(ca) * MathF.Pow(MathF.Abs(ca), .55f) * w * r, MathF.Cos(p) * h, MathF.Sign(sa) * MathF.Pow(MathF.Abs(sa), .55f) * 1.9f * r); }, 28, 18); g.Over = 1.0f; g.Surf(k.Dark, (u, v) => O((u - .5f) * 2 * (w + .2f), h * .95f - v * h * .95f - .5f * MathF.Pow(MathF.Abs(u - .5f) * 2, 3), 2.0f - 1.6f * MathF.Pow(1 - v, 4)), 10, 10); g.Ball(k.Brass, O(0, .2f, 2.4f), .8f, .8f, .5f); g.Over = .4f; } g.Over = 0;
        // One steel shoulder: three plates that slide over each other, and the strap that holds them
        int chest = g.Bones.IndexOf("chest"), arm = g.Bones.IndexOf("armL"); g.Bind = _ => (chest, arm, .5f); var o = V(12.9f, 67.6f, -.4f); for (int i = 2; i >= 0; i--)
        {
            float b0 = new[] { 122f, 52, 20 }[i], b1 = new[] { 40f, 8, -20 }[i], r0 = new[] { 7.0f, 6.9f, 6.6f }[i], z0 = new[] { 7.9f, 7.4f, 6.9f }[i]; int ii = i; Vector3 Plate(float a, float b, float grow) { float x = a * MathF.PI / 180, y = b * MathF.PI / 180; return o + V((r0 + grow) * MathF.Cos(y) * MathF.Pow(MathF.Cos(x), .7f), (r0 + grow + .6f) * MathF.Sin(y) * MathF.Pow(MathF.Cos(x), .7f), (z0 + grow) * MathF.Sin(x)); }
            g.Over = .5f + (2 - i) * .3f; g.Surf(k.Steel, (u, v) => Plate(-80 + 160 * u, b0 + (b1 - b0) * v, 1.1f * MathF.Pow(v, 3)), 40, 16); g.Over += .4f; var edge = Enumerable.Range(0, 13).Select(j => Plate(-76 + 152 * j / 12f, b1, 1.25f)).ToArray(); g.Loft(i == 0 ? k.Brass : k.Steel, edge, [.5f], null, 2, false, 8, 40);
        }
        g.On("chest"); g.Over = .7f; g.Strap(k.Dark, 1.25f, .5f, V(7.6f, 72.6f, 5.6f), V(3.4f, 68.8f, 8.3f), V(-2.4f, 63.6f, 9.7f), V(-8.4f, 58.6f, 7.8f)); g.Over = 1.1f; g.Ball(k.Brass, V(1.2f, 66.8f, 9.6f), 1.5f, 1.5f, .7f); g.Over = 0;
        var c = V(0, 84, .5f); Head(g, k, c); Crop(g, k, c);
        g.Bone("lamp", "handR", -14.1f, 34.4f, .7f); Lantern(g, k, V(-14.1f, 34.4f, .7f));
        g.Stand = new() { ["pelvis"] = V(0, .04f, .035f), ["chest"] = V(.015f, .05f, -.05f), ["neck"] = V(.06f, 0, .02f), ["head"] = V(-.05f, -.07f, .01f), ["thighL"] = V(-.14f, .16f, .12f), ["shinL"] = V(.18f, 0, 0), ["footL"] = V(-.04f, .10f, -.13f), ["thighR"] = V(.03f, -.12f, -.07f), ["shinR"] = V(.03f, 0, 0), ["footR"] = V(-.06f, -.14f, .04f), ["armL"] = V(.07f, 0, .13f), ["foreL"] = V(-.30f, 0, -.05f), ["armR"] = V(-.05f, 0, -.25f), ["foreR"] = V(-.30f, 0, .06f), ["skirtL"] = V(-.03f, 0, .03f), ["skirtR"] = V(.02f, 0, -.02f) };
        return g;
    }
    /// <summary>Short on the sides, longer on top and combed back by hand; one lock never stays.</summary>
    static void Crop(Figure g, Kit k, Vector3 c)
    {
        g.On("head").Surf(k.Hair, (u, v) => { float th = (u - .5f) * MathF.Tau, face = MathF.Max(0, MathF.Cos(th)), low = 1.18f + .92f * (1 - Bump(MathF.Abs(th), 0, 1.15f)) ; float ph = v * MathF.Min(low, 2.12f); var d = V(MathF.Sin(ph) * MathF.Sin(th), MathF.Cos(ph), MathF.Sin(ph) * MathF.Cos(th)); float back = d.Y < -.15f ? 1 - .5f * Math.Clamp((-.15f - d.Y) / .7f, 0, 1) : 1; return c + V(d.X * 8.35f, d.Y * 10.9f, d.Z > 0 ? MathF.Pow(d.Z, .86f) * 8.9f : d.Z * 9.9f * back); }, 56, 30);
        var locks = new (float X, float Y, float Z, float X2, float Y2, float Z2, float R)[] { (-5.2f, 6.4f, 5.6f, -7.4f, 7.2f, -5.5f, 1.9f), (-3.4f, 7.4f, 7.2f, -5.0f, 10.6f, -6.0f, 2.2f), (-1.4f, 7.8f, 7.9f, -2.2f, 12.0f, -6.6f, 2.4f), (.8f, 7.8f, 7.9f, .8f, 12.2f, -6.8f, 2.4f), (2.9f, 7.5f, 7.4f, 3.6f, 11.4f, -6.4f, 2.3f), (4.7f, 6.7f, 6.0f, 6.2f, 9.2f, -5.8f, 2.0f), (6.1f, 5.2f, 4.0f, 7.9f, 5.0f, -5.6f, 1.6f), (-6.4f, 5.0f, 3.8f, -8.0f, 4.6f, -5.4f, 1.6f) }; int i = 0; foreach (var l in locks) { float mid = MathF.Max(l.Y, l.Y2) + 1.4f - MathF.Abs(l.X) * .12f; g.Over = .15f * (i++ % 3); g.On(i % 2 == 0 ? "head" : "hair"); g.On("head").Loft(k.Hair, [c + V(l.X, l.Y, l.Z), c + V(l.X * 1.08f, mid, l.Z - 2.6f), c + V((l.X + l.X2) / 2 * 1.05f, MathF.Max(mid, l.Y2) + .3f, -.6f), c + V(l.X2, l.Y2 - .8f, l.Z2), c + V(l.X2 * .96f, l.Y2 - 4.2f, l.Z2 - 2.6f)], [l.R * .62f, l.R, l.R * 1.05f, l.R * .85f, .4f], [l.R * .5f, l.R * .72f, l.R * .7f, l.R * .6f, .3f], 2, false, 18, 26); }
        g.Over = .5f; g.Loft(k.Hair, [c + V(-1.6f, 8.6f, 7.4f), c + V(-3.0f, 7.6f, 8.9f), c + V(-4.3f, 5.2f, 8.6f), c + V(-4.7f, 3.4f, 7.9f)], [1.3f, 1.25f, .85f, .25f], [.7f, .7f, .5f, .2f]); g.Over = 0; foreach (var (_, q) in Sides) g.Loft(k.Hair, [c + V(q * 7.7f, 3.4f, 2.0f), c + V(q * 7.9f, .4f, 2.1f), c + V(q * 7.6f, -2.0f, 2.3f)], [.6f, .6f, .3f], [1.4f, 1.1f, .4f]);
    }
}
