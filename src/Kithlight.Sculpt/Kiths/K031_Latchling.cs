using System.Numerics; using Kithlight.Core.Models; using static Kithlight.Sculpting.Sculpt; using static Kithlight.Sculpting.HandB;
namespace Kithlight.Sculpting;

/// <summary>Latchling and Portcullin: pangolins that lock. Every scale is a plate of its own, laid like slates over a hide with thin hair.</summary>
public static class Latchling
{
    static readonly Coat Iron = new(Stuff.Horn, 0x41464E, 0x2E3136, Gloss: -.4f), Hide = new(Stuff.ShortFur, 0x4B3D38, 0x62534C, Hair: .32f), Bare = new(Stuff.ShortFur, 0x756158, 0x62514A, Hair: .16f), Brass = new(Stuff.Metal, 0xA87A34, 0x6E4E28, Gloss: -.15f), Claw = new(Stuff.Horn, 0x8E6C3A, 0x5E4728, Gloss: .15f), Pit = new(Stuff.Skin, 0x15110F), Nose = new(Stuff.WetSkin, 0x1E1718), Steel = new(Stuff.Metal, 0x45484F, 0x2C2E33, Gloss: -.55f), Strap = new(Stuff.Skin, 0x4A2E20, 0x33211A, Gloss: .1f), Ear_ = new(Stuff.Skin, 0x5D4740);

    /// <summary>Lays scales over a form like slates, each row half under the one before. The form is the loft of `at`, `w` and `h`, run the way the scales point. size: how long a scale is at u; reach: how far down from the ridge they go there, in radians.</summary>
    internal static void Scales(Sculpt s, Vector3[] at, float[] w, float[] h, Vector3 up, Func<float, float> size, Func<float, float> reach, Coat coat, bool pair, string? joint = null, int seed = 0, Func<float, Painter>? paint = null, float stretch = 1, float lift = 1)
    {
        const int N = 161; var (S, _, X, Y) = Shape.Frames(at, N, up); var W = Shape.Spline(w, N); var H = Shape.Spline(h, N); var far = new float[N]; for (int i = 1; i < N; i++) far[i] = far[i - 1] + Vector3.Distance(S[i], S[i - 1]); float all = far[^1];
        Vector3 On(float u, float a, float lift) { float k = Math.Clamp(u, 0, 1) * (N - 1); int i = Math.Min((int)k, N - 2); float f = k - i; var c = Vector3.Lerp(S[i], S[i + 1], f); var x = Vector3.Lerp(X[i], X[i + 1], f); var y = Vector3.Lerp(Y[i], Y[i + 1], f); float ww = Mix(W[i], W[i + 1], f), hh = Mix(H[i], H[i + 1], f), q = MathF.Sin(a), r = MathF.Cos(a); return c + x * q * ww + y * r * hh + Vector3.Normalize(x * q / ww + y * r / hh) * lift + (u > 1 ? (S[N - 1] - S[N - 4]) / 3 * (u - 1) * N : default); }
        int row = 0; for (float d = 0; d < all; row++)
        {
            int i = 0; while (i < N - 1 && far[i] < d) i++; float u = i / (N - 1f), z = size(u), r = MathF.Sqrt((W[i] * W[i] + H[i] * H[i]) / 2), step = z * .92f / r, most = reach(u);
            for (float a = row % 2 == 0 ? 0 : step / 2; a < most; a += step) foreach (float side in a == 0 ? new[] { 1f } : new[] { 1f, -1 })
            {
                float luck = Noise(V(row * 1.37f + seed, a * 5.1f, side + 3)), len = z * (.95f + .25f * luck) * 1.28f * stretch, tip = (.15f + .13f * luck) * lift, mid = a * side, low = MathF.Min(1, a / most), root = u - .18f * z / all; float tone = (luck - .5f) * .55f;
                var p = s.Sheet((k, v) => { float q = v * 2 - 1, wide = k < .42f ? Mix(.72f, 1, k / .42f) : MathF.Pow(MathF.Max(0, 1 - MathF.Pow((k - .42f) / .58f, 2.3f)), .62f) + .03f; return On(root + k * len / all, mid + q * wide * step * .60f, .04f * z + k * tip * z + (1 - MathF.Abs(q)) * .05f * z - (k > .9f ? .03f * z : 0)); }, 4, 2, coat);
                if (paint is not null) p.Tint(paint(luck)); else p.Tint((ref Spot t) => { t.C *= 1 + tone; To(ref t, 0x1E1D1F, .9f * Smooth(.55f, .15f, t.U)); To(ref t, 0x6A5646, .55f * Smooth(.35f, .8f, luck) * low); To(ref t, 0x8A8B88, .7f * Smooth(.70f, 1, t.U)); t.C *= .90f + .2f * MathF.Abs(MathF.Sin(t.U * 9 + luck * 6)); To(ref t, 0x6B6D4A, .35f * Smooth(.60f, .8f, Noise(t.P * .35f))); }); if (joint != null) p.On(joint); if (pair) p.Pair();
            }
            d += z * .74f;
        }
    }
    static void Head(Sculpt s, Vector3 o, float k, bool old)
    {
        Vector3 H(float x, float y, float z) => o + V(x, y, z) * k; float[] W(params float[] w) => Array.ConvertAll(w, x => x * k);
        s.Use("head", melt: .8f * k, fine: .14f * k, keep: 1.7f); s.Loft([H(0, -.4f, -2.6f), H(0, 0, 0), H(0, -.1f, 2.6f), H(0, -1, 5.4f), H(0, -1.85f, 8)], W(2.7f, 3, 2.35f, 1.45f, .78f), W(2.7f, 2.9f, 2.3f, 1.45f, .75f), Bare).On("head"); s.Ball(H(1.7f, -.9f, 1.6f), V(1.1f, 1.4f, 2.2f) * k, Bare).On("head").Pair();
        s.Loft([H(0, -2, 1), H(0, -2.4f, 4.2f), H(0, -2.55f, 7)], W(1.5f, .95f, .5f), W(.8f, .55f, .36f), Bare).On("jaw").Blend(.35f * k); s.Loft([H(0, -2.35f, 8.1f), H(.5f, -2.25f, 7), H(1, -1.95f, 4.2f)], W(.07f, .09f, .04f), null, Pit).Carve(.10f * k).Pair(); s.Ball(H(0, -1.72f, 8.35f), V(.72f, .58f, .5f) * k, Nose).On("head").Blend(.2f * k); s.Ball(H(.34f, -1.72f, 8.8f), V(.16f, .14f, .25f) * k, Pit).Carve(.06f * k).Pair();
        s.Loft([H(1, 1.35f, 3.2f), H(2, 1.25f, 2.2f), H(2.55f, .7f, .8f)], W(.35f, .55f, .35f), W(.28f, .42f, .3f), Bare).On("head").Blend(.5f * k).Pair(); Ear(s, [H(2.5f, .6f, -1), H(3.05f, .9f, -1.6f), H(3.3f, .9f, -2.2f)], W(.8f, .85f, .4f), .22f * k, Bare, Ear_, V(.8f, .1f, .6f), "earL");
        s.Tint((ref Spot p) => { if (p.Stuff != Stuff.ShortFur) return; var q = (p.P - o) / k; q.X = MathF.Abs(q.X); Life(ref p, .6f / k, 0x5B463E, .5f); To(ref p, 0xA08A78, .6f * Spotted(q, V(0, -.9f, 6), V(1.5f, 1.2f, 2.6f), .7f)); To(ref p, 0x2B201D, .85f * Spotted(q, V(1.75f, .45f, 2.9f), V(.95f, .7f, 1.2f), .6f)); To(ref p, 0x4A3831, .7f * Smooth(1.6f, -1, q.Z)); To(ref p, 0x4A3831, .6f * Smooth(.25f, .05f, MathF.Abs(MathF.Sin(q.Z * 3.1f + q.X))) * Smooth(3.4f, 4.4f, q.Z)); });
        s.Eye(H(1.72f, .42f, 2.85f), .52f * k, V(.82f, .05f, .55f), 0xB9822E, Pupil.Round, .92f, old ? 24 : 32, 27, -4, "head", .25f, 0x15100F);
        // --- the lock: an old brass plate grown into the brow, worn bright round the keyhole ---
        var n = Vector3.Normalize(V(0, .87f, .49f)); var c = H(0, 2.2f, 2.3f); s.Use("lock", melt: 0, fine: .09f * k, keep: 1.4f); s.Loft([c - n * .55f * k, c - n * .1f * k, c + n * .10f * k], W(1.75f, 1.72f, 1.6f), W(2.05f, 2.02f, 1.9f), Brass, V(0, .49f, -.87f)).Ends(.5f).On("head");
        var ax = Vector3.UnitX; var ay = Vector3.Cross(n, ax); var dn = V(0, -.49f, .87f); bool Hole(Vector3 p, float more) { var d = p - c; float x = MathF.Abs(Vector3.Dot(d, ax)) / k, y = Vector3.Dot(d, dn) / k; return new Vector2(x, y + .45f).Length() < .44f + more || y > -.4f && y < .95f + more && x < .17f + .17f * (y + .4f) + more; }
        s.Relief(.26f * k, p => { if (Hole(p, 0)) return .25f * k; var d = p - c; float x = Vector3.Dot(d, ax) / (1.55f * k), y = Vector3.Dot(d, ay) / (1.85f * k), r = MathF.Sqrt(x * x + y * y); return .09f * k * (1 - Smooth(.02f, .07f, MathF.Abs(r - .78f))); });
        s.Tint((ref Spot p) => { var d = p.P - c; float r = new Vector2(Vector3.Dot(d, ax) / 1.55f, Vector3.Dot(d, ay) / 1.85f).Length() / k; if (p.Stuff != Stuff.Metal) return; To(ref p, 0x5A3F22, .7f * Smooth(.45f, .7f, Noise(p.P * 1.2f / k))); To(ref p, 0x4F6B58, .45f * Smooth(.78f, .95f, r) * Smooth(.35f, .6f, Noise(p.P * 1.7f / k))); To(ref p, 0xD2A654, .6f * Smooth(.62f, .3f, r)); To(ref p, 0x38281A, .8f * (1 - Smooth(.02f, .07f, MathF.Abs(r - .78f)))); if (Hole(p.P, .05f)) { p.C = Rgb(0x0E0B0A); p.Stuff = Stuff.Skin; p.Gloss = -.5f; } });
        for (int i = 0; i < 6; i++) { float a = i * MathF.Tau / 6 + .5f; var b = c + (ax * MathF.Cos(a) * 1.33f + ay * MathF.Sin(a) * 1.6f) * k + n * .1f * k; s.Crystal(b - n * .1f * k, b + n * .2f * k, .17f * k, Brass, 6, .5f).On("head"); }
        Scales(s, [H(0, .9f, .6f), H(0, .4f, -1.8f), H(0, -.3f, -4.2f)], W(2.95f, 3, 3), W(2.35f, 2.55f, 2.9f), Vector3.UnitY, u => 1.35f * k, u => 1.35f, Iron, false, "head", 7);
    }
    static void Limb(Sculpt s, string a, string b, string c, Vector3[] at, float[] w, float[] h, Coat coat) => s.Loft(at, w, h, coat, V(0, 0, 1)).On(a, b, c).Pair();

    [Kith(31)] public static void Make(Sculpt s)
    {
        s.Joint("spine", "root", 0, 11.4f, -3, Anim.Spine).Joint("chest", "spine", 0, 11.2f, 3.4f, Anim.Chest).Joint("neck", "chest", 0, 11, 7.4f, Anim.Neck).Joint("head", "neck", 0, 11.8f, 10.4f, Anim.Skull).Joint("jaw", "head", 0, 10, 12.4f, Anim.Jaw, .22f).Joint("earL", "head", 2.5f, 12.8f, 10.6f, Anim.Ear, .4f); s.Chain("tail", "root", Anim.Link, [V(0, 9, -10), V(0, 6.6f, -14.6f), V(0, 4, -19.2f), V(0, 2.4f, -23.4f)], .8f);
        s.Joint("fore1L", "chest", 3.8f, 10, 5, Anim.Hip).Joint("fore2L", "fore1L", 4.5f, 5.8f, 4, Anim.Knee).Joint("fore3L", "fore2L", 4.6f, 1.9f, 5.6f, Anim.Foot).Joint("hind1L", "root", 3.8f, 9.4f, -6.6f, Anim.Hip).Joint("hind2L", "hind1L", 4.7f, 5.8f, -4.4f, Anim.Knee).Joint("hind3L", "hind2L", 4.4f, 1.9f, -7.6f, Anim.Foot);
        Vector3[] back = [V(0, 11.3f, 9.6f), V(0, 11.3f, 6.4f), V(0, 11.5f, 1.6f), V(0, 11.3f, -3.6f), V(0, 9.8f, -8.8f), V(0, 7, -13.6f), V(0, 4.2f, -18.6f), V(0, 2.5f, -23.4f), V(0, 1.9f, -27.6f)]; float[] bw = [2.9f, 3.9f, 5.2f, 5.6f, 4.6f, 3.2f, 2.4f, 1.6f, .5f], bh = [2.9f, 3.8f, 5.0f, 5.6f, 4.5f, 2.9f, 2, 1.25f, .4f];
        s.Use("trunk", melt: 1.6f, fine: .24f, keep: .7f); s.Loft(back, bw, bh, Hide).On("head", "neck", "chest", "spine", "root", "tail1", "tail2", "tail3", "tail4");
        Vector3[] fl = [V(3, 11.4f, 4.6f), V(4, 8.4f, 5), V(4.5f, 5.6f, 4.3f), V(4.6f, 2.8f, 5.2f)], hl = [V(3, 10.6f, -6.8f), V(4.4f, 7.6f, -5.6f), V(4.8f, 5.4f, -4.9f), V(4.5f, 2.8f, -7.4f)]; float[] fw = [1.9f, 2.2f, 1.9f, 1.5f], fh = [2.6f, 2.8f, 2.1f, 1.6f], hw = [2, 2.4f, 2, 1.4f], hh = [3.2f, 3.6f, 2.4f, 1.5f]; Limb(s, "fore1L", "fore2L", "fore3L", fl, fw, fh, Hide); Limb(s, "hind1L", "hind2L", "hind3L", hl, hw, hh, Hide);
        s.Tint((ref Spot p) => { Life(ref p, .35f, 0x3E2E29, .6f); To(ref p, 0x7A6459, .5f * Smooth(-.1f, -.8f, p.N.Y)); To(ref p, 0x362924, .7f * Smooth(3.8f, 2, p.P.Y)); });
        Scales(s, back, bw, bh, Vector3.UnitY, u => u < .42f ? Mix(1.5f, 2.6f, Smooth(0, .3f, u)) : Mix(2.6f, 1.2f, Smooth(.42f, 1, u)), u => u < .12f ? 1.6f : u < .5f ? 1.78f : 2.3f, Iron, false);
        Scales(s, fl[..3], fw[..3], fh[..3], V(1, .1f, 0), u => 1.7f, u => 1.25f, Iron, true, "fore1L", 3); Scales(s, hl[..3], hw[..3], hh[..3], V(1, .1f, 0), u => 1.8f, u => 1.2f, Iron, true, "hind1L", 5);
        s.Use("feet", melt: .5f, fine: .17f); Paw(s, V(4.6f, 0, 5.8f), 1.7f, Hide, Claw, "fore3L", 3, 1.15f, .24f, .06f); s.Loft([V(4.6f, 3, 5.2f), V(4.6f, 1.5f, 5.6f)], [1.38f, 1.35f], null, Hide, V(0, 0, 1)).On("fore3L").Pair(); Paw(s, V(4.5f, 0, -7.1f), 1.6f, Hide, Claw, "hind3L", 4, .7f, .17f, .1f); s.Loft([V(4.5f, 3, -7.5f), V(4.5f, 1.5f, -7.3f)], [1.3f, 1.3f], null, Hide, V(0, 0, 1)).On("hind3L").Pair(); s.Tint((ref Spot p) => { Life(ref p, .7f, 0x2E231F, .7f); To(ref p, 0x362924, .6f); });
        Head(s, V(0, 12.3f, 11.8f), 1.05f, false);
    }
    [Kith(32)] public static void Grown(Sculpt s)
    {
        s.Joint("spine", "root", 0, 18.6f, -3.6f, Anim.Spine).Joint("chest", "spine", 0, 18.4f, 5, Anim.Chest).Joint("neck", "chest", 0, 17.4f, 11, Anim.Neck).Joint("head", "neck", 0, 17.4f, 15.4f, Anim.Skull).Joint("jaw", "head", 0, 15, 18.4f, Anim.Jaw, .22f).Joint("earL", "head", 3.6f, 18.8f, 16.4f, Anim.Ear, .4f); s.Chain("tail", "root", Anim.Link, [V(0, 14, -15), V(0, 10.4f, -21), V(0, 7.4f, -27), V(0, 5.6f, -32.6f)], .8f);
        s.Joint("fore1L", "chest", 5.4f, 16.6f, 8, Anim.Hip).Joint("fore2L", "fore1L", 6.3f, 9.6f, 6.4f, Anim.Knee).Joint("fore3L", "fore2L", 6.4f, 2.8f, 8.6f, Anim.Foot).Joint("hind1L", "root", 5.3f, 15.6f, -9, Anim.Hip).Joint("hind2L", "hind1L", 6.6f, 9.6f, -5.8f, Anim.Knee).Joint("hind3L", "hind2L", 6.2f, 2.8f, -10.4f, Anim.Foot);
        Vector3[] back = [V(0, 17, 14.6f), V(0, 17.2f, 10.4f), V(0, 18.3f, 3.6f), V(0, 18.2f, -4.4f), V(0, 15.6f, -12.6f), V(0, 11, -20), V(0, 7.6f, -26.6f), V(0, 5.6f, -32.8f), V(0, 5, -36)]; float[] bw = [4, 5.5f, 7.3f, 7.8f, 6.2f, 4.1f, 3.1f, 2.2f, 1.8f], bh = [4, 5.5f, 7.2f, 7.9f, 6.2f, 3.9f, 2.7f, 1.9f, 1.7f];
        s.Use("trunk", melt: 2.2f, fine: .32f, keep: .65f); s.Loft(back, bw, bh, Hide).On("head", "neck", "chest", "spine", "root", "tail1", "tail2", "tail3", "tail4");
        Vector3[] fl = [V(4.2f, 18.6f, 7.4f), V(5.7f, 13.6f, 8), V(6.3f, 9.4f, 6.8f), V(6.4f, 4, 8)], hl = [V(4.2f, 17.4f, -9.6f), V(6, 12.6f, -7.6f), V(6.7f, 9, -6.5f), V(6.3f, 4, -10)]; float[] fw = [2.6f, 3.1f, 2.6f, 2.1f], fh = [3.8f, 4, 2.9f, 2.2f], hw = [2.8f, 3.3f, 2.7f, 1.9f], hh = [4.6f, 5, 3.2f, 2.1f]; Limb(s, "fore1L", "fore2L", "fore3L", fl, fw, fh, Hide); Limb(s, "hind1L", "hind2L", "hind3L", hl, hw, hh, Hide);
        s.Tint((ref Spot p) => { Life(ref p, .25f, 0x3E2E29, .6f); To(ref p, 0x362924, .7f * Smooth(5.4f, 2.8f, p.P.Y)); });
        Scales(s, back, bw, bh, Vector3.UnitY, u => u < .42f ? Mix(2.4f, 4.3f, Smooth(0, .3f, u)) : Mix(4.3f, 2.1f, Smooth(.42f, 1, u)), u => u < .12f ? 1.6f : u < .5f ? 1.75f : 2.3f, Iron, false); Scales(s, fl[..3], fw[..3], fh[..3], V(1, .1f, 0), u => 2.5f, u => 1.25f, Iron, true, "fore1L", 3); Scales(s, hl[..3], hw[..3], hh[..3], V(1, .1f, 0), u => 2.7f, u => 1.2f, Iron, true, "hind1L", 5);
        s.Use("feet", melt: .7f, fine: .22f); Paw(s, V(6.4f, 0, 8.8f), 2.4f, Hide, Claw, "fore3L", 3, 1.15f, .25f, .06f); s.Loft([V(6.4f, 4.2f, 7.9f), V(6.4f, 2, 8.5f)], [1.95f, 1.9f], null, Hide, V(0, 0, 1)).On("fore3L").Pair(); Paw(s, V(6.3f, 0, -9.7f), 2.25f, Hide, Claw, "hind3L", 4, .75f, .18f, .1f); s.Loft([V(6.3f, 4.2f, -10.2f), V(6.3f, 2, -9.9f)], [1.8f, 1.8f], null, Hide, V(0, 0, 1)).On("hind3L").Pair(); s.Tint((ref Spot p) => { Life(ref p, .5f, 0x2E231F, .7f); To(ref p, 0x362924, .6f); });
        Head(s, V(0, 17.9f, 17.2f), 1.5f, true);

        // --- Two straps, studded with brass, and the gate they carry: bars that stand on the back and hang along the flanks ---
        foreach (var (z, y, w, h, tilt, j) in new[] { (5.2f, 18.2f, 8.1f, 8.2f, -.5f, "chest"), (-8.6f, 17, 8.2f, 8.4f, .7f, "root") })
        {
            s.Use("strap" + j, melt: 0, fine: .24f); var ax = Vector3.Normalize(V(0, tilt * .35f, 1)); var c = V(0, y, z); s.Loft([c - ax * 1.05f, c + ax * 1.05f], [w, w], [h, h], Strap).Ends(.06f).On(j); s.Tint((ref Spot p) => { Life(ref p, .8f, 0x2A1A13, .8f); float e = MathF.Abs(Vector3.Dot(p.P - c, ax)); To(ref p, 0x6A4630, .6f * Smooth(.8f, 1, e)); });
            for (int i = -5; i <= 5; i++) { float a = i * .31f; var o = V(MathF.Sin(a) * w, 0, 0) + Vector3.Normalize(Vector3.Cross(Vector3.UnitX, ax)) * -MathF.Cos(a) * h; if (o.Y < 0 && MathF.Abs(a) < 1) o = V(o.X, -o.Y, -o.Z); var n = Vector3.Normalize(o); s.Crystal(c + o - n * .2f, c + o + n * .55f, .55f, Brass, 8, .35f).On(j); }
        }
        s.Use("bars", melt: 0, fine: .18f); Painter rust = (ref Spot p) => { Life(ref p, .7f, 0x2F3136, .6f); To(ref p, 0x6E4427, .75f * Smooth(.56f, .74f, Noise(p.P * .55f))); };
        void Bar(Vector3 a, Vector3 d, float l, float r, string j) { var b = a + d * l * .7f; s.Loft([a, a + d * l * .35f, b], [r, r * .92f, r * .85f], null, Steel, V(0, 0, 1), 3.2f).On(j).Blend(0).Pair(); s.Ball(b, V(r * 1.45f, r * 1.45f, r * 1.45f), Steel).On(j).Blend(.1f).Pair(); s.Crystal(b, b + d * l * .42f, r * 1.75f, Steel, 4, .34f).On(j).Tint((ref Spot p) => { To(ref p, 0x6E4427, .6f * Smooth(.5f, .7f, Noise(p.P * .5f))); To(ref p, 0x90939A, .5f * Smooth(.7f, 1, p.U)); }).Pair(); }
        foreach (var (z, y, x, l, j) in new[] { (9.4f, 22.2f, 2.2f, 5.6f, "chest"), (3.4f, 24.6f, 2.7f, 8f, "chest"), (-2f, 25, 2.8f, 9.2f, "spine"), (-7f, 23.4f, 2.7f, 8.4f, "root"), (-12f, 20, 2.1f, 6.4f, "root") }) Bar(V(x, y - 1.2f, z), Vector3.Normalize(V(.30f, 1, -.38f)), l + 1.6f, .56f, j);
        foreach (var (z, j) in new[] { (2.4f, "spine"), (-.4f, "spine"), (-3.2f, "spine"), (-6f, "spine") }) Bar(V(7.75f - MathF.Abs(z + 2) * .05f, 14.6f, z), Vector3.Normalize(V(.06f, -1, 0)), 6.2f, .42f, j);
        s.Tint(rust); s.Use("rail", melt: 0, fine: .18f); s.Loft([V(7.2f, 14.6f, 5.6f), V(7.9f, 14.9f, 0), V(7.5f, 14, -8)], [.42f, .42f, .42f], [.62f, .62f, .62f], Steel).On("spine").Pair(); s.Tint(rust);
        // --- The tail ends in a mace ---
        s.Use("mace", melt: .3f, fine: .2f); s.Ball(V(0, 5, -37), V(2.5f, 2.4f, 2.7f), Steel).On("tail4"); s.Loft([V(0, 5.2f, -34.2f), V(0, 5.1f, -35.2f)], [2.4f, 2.5f], [2.2f, 2.3f], Brass).Ends(.2f).On("tail4").Blend(.1f); s.Tint((ref Spot p) => { Life(ref p, .6f, 0x3A2A22, .8f); To(ref p, 0x7A4A28, .5f * Smooth(.5f, .7f, Noise(p.P * .6f))); });
        foreach (var d in new[] { V(0, 1, -.1f), V(1, .15f, -.1f), V(-1, .15f, -.1f), V(0, -.9f, -.3f), V(.1f, .1f, -1) }) { var n = Vector3.Normalize(d); s.Horn([V(0, 5, -37) + n * 1.9f, V(0, 5, -37) + n * 3.4f, V(0, 5, -37) + n * 5], .95f, Steel).On("tail4"); }
    }
}
