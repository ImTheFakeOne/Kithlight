using System.Numerics; using Kithlight.Core.Models; using static Kithlight.Sculpting.Sculpt;
namespace Kithlight.Sculpting;

/// <summary>The body the rays (Skatelet, Skerray, Thalassar) share: one disc of muscle from wing tip to wing tip, a back that rises into the head, a whip of a tail. Built in Skerray's units, then multiplied by k and lifted to y.</summary>
sealed class RayParts(Sculpt s, float k, float y)
{
    // Front and back edge of the disc, from the middle to the tip, at every quarter of the span.
    public float[] Lead = [24.6f, 17, 11, 1.5f, -9.4f], Trail = [-10.5f, -9.4f, -9.6f, -11, -10.6f], Lift = [0, .1f, .2f, .9f, 2.9f], Thick = [3.3f, 2.7f, 1.95f, 1.3f, .5f]; public float Span = 36;
    public Vector3 P(float x, float h, float z) => new(x * k, y + h * k, z * k); public float K => k;
    static float At(float[] f, float u) { u = Math.Clamp(u, 0, 1) * (f.Length - 1); int i = Math.Min((int)u, f.Length - 2); return f[i] + (f[i + 1] - f[i]) * (u - i); }
    /// <summary>How far a place is from the edge of the disc, and how far out along the wing (0 to 1).</summary>
    public (float Edge, float Out) Where(Vector3 p) { float u = MathF.Abs(p.X) / (Span * k), z = p.Z / k; return hemZ is null ? (MathF.Min(At(Lead, u) - z, z - At(Trail, u)), u) : (Along(hemW, u) - MathF.Abs(z - Along(hemZ, u)), u); }
    float[]? hemZ, hemW; static float Along(float[] f, float u) { int n = f.Length - 1; float x = (1 + Math.Clamp(u, 0, 1) * 4) / 5 * n; int i = Math.Clamp((int)x, 0, n - 1); return f[i] + (f[i + 1] - f[i]) * (x - i); }

    public void Joints(Vector3[] tail, float head = .3f)
    {
        s.Joint("chest", "root", 0, y, 2 * k, Anim.Chest); var h = P(0, 2, 10); s.Joint("head", "chest", h.X, h.Y, h.Z, Anim.Skull, head); foreach (var (n, on, u, a) in new[] { ("wingAL", "chest", .17f, Anim.WingA), ("wingBL", "wingAL", .44f, Anim.WingB), ("wingCL", "wingBL", .74f, Anim.WingC) }) { var p = P(u * Span, At(Lift, u), (At(Lead, u) + At(Trail, u)) / 2); s.Joint(n, on, p.X, p.Y, p.Z, a, .62f); }
        s.Chain("tail", "root", Anim.Link, tail, .8f);
    }
    public void Disc(Coat back)
    {
        // A wing starts a little beyond the middle, in a straight line with itself: its slices must never cross one another, or the skin tears.
        int n = Lead.Length; var at = new Vector3[n + 1]; var w = new float[n + 1]; var h = new float[n + 1]; for (int i = 0; i < n; i++) { float u = i / (n - 1f), lead = i == 0 ? Lead[1] + .8f : Lead[i], trail = i == 0 ? Trail[1] + 1.5f : Trail[i]; at[i + 1] = P(u * Span, Lift[i], (lead + trail) / 2); w[i + 1] = (lead - trail) / 2 * k; h[i + 1] = Thick[i] * k; } at[0] = at[1] - (at[2] - at[1]) * .36f; w[0] = w[1] * .55f; h[0] = h[1] * .7f;
        hemZ = Array.ConvertAll(Shape.Spline(at.Select(a => a.Z).ToList(), 61), a => a / k); hemW = Array.ConvertAll(Shape.Spline(w, 61), a => a / k);
        s.Loft(at, w, h, back, Vector3.UnitY, 2).Ends(.8f).On("chest", "wingAL", "wingBL", "wingCL").Blend(1.6f * k).Bend(3 * k).Pair();
    }
    /// <summary>A thin fin that stands on a curve: rays of gristle, a torn hem.</summary>
    public Piece Fin(Vector3 a, Vector3 b, Vector3 tip, Coat c, string on, float torn = .1f, int nu = 4, int nv = 5) { var side = Vector3.Normalize(Vector3.Cross(b - a, tip - a)); return s.Sheet((u, v) => { var root = Vector3.Lerp(a, b, v); float len = (1 - .80f * MathF.Pow(1 - v, 1.3f)) * (1 - .30f * MathF.Pow(v, 5)); var end = root + (tip - b) * len; var p = Vector3.Lerp(root, end, u); float wave = MathF.Sin(v * 19) * torn * u * u; return p + (b - a) * wave * .25f + side * (u * u * .05f * (tip - b).Length() * MathF.Sin(v * 5)); }, nu, nv, c).On(on).Tint(Ribs); }
    public static void Ribs(ref Spot p) { float rib = MathF.Abs(MathF.IEEERemainder(p.V * 7, 1)) * 2; p.C *= .74f + .30f * Smooth(0, .5f, rib) + .12f * p.U; }
    /// <summary>Two long lobes at the end of the tail.</summary>
    public void Fluke(Vector3 root, Vector3 back, float len, float w, Coat c, string on) { back = Vector3.Normalize(back); foreach (float q in new[] { -1f, 1 }) { var o = Vector3.Normalize(back + new Vector3(q * .75f, .12f, 0)); s.Sheet((u, v) => { float x = v * 2 - 1, wide = w * MathF.Pow(MathF.Sin(MathF.PI * MathF.Pow(u * .96f + .02f, .62f)), .8f) + .02f; var sd = Vector3.Normalize(Vector3.Cross(o, Vector3.UnitY)); return root + o * (u * len) + Vector3.UnitY * (len * .10f * u * u) + sd * (x * wide - q * len * .22f * u * (1 - u) * 1.6f); }, 7, 3, c).On(on).Tint((ref Spot p) => { p.C *= .78f + .3f * Smooth(.0f, .35f, MathF.Abs(p.V - .5f)) ; p.C = Vector3.Lerp(p.C, Rgb(0x7E4420), .6f * (1 - Smooth(0, .3f, p.U))); }); } }

    /// <summary>The blue of the back: dark down the middle, mottled, paler at the edge, an amber hem, and a pale belly with gills.</summary>
    public void Hide(ref Spot p, Vector3 deep, Vector3 light, Vector3 rim, Vector3 belly, float hem)
    {
        var (edge, o) = Where(p.P); var q = p.P / k; float n = Noise(q * .16f) * .55f + Noise(q * .45f) * .45f, fine = Noise(q * 1.1f); float down = Smooth(.18f, -.22f, p.N.Y + (fine - .5f) * .25f); float speck = Smooth(.66f, .78f, Noise(q * .85f + V(4, 9, 2)));
        var up = Vector3.Lerp(deep, light, Smooth(.36f, .72f, n) * .5f + .3f * Smooth(12, 1, edge) * Smooth(.15f, .5f, o)); up = Vector3.Lerp(up, deep * .62f, .7f * (1 - Smooth(1, 6.5f, MathF.Abs(q.X))) * Smooth(.2f, .9f, p.N.Y)); up *= .84f + .32f * Noise(q * 2.3f); up = Vector3.Lerp(up, light * 1.25f, speck * .35f);
        float rays = MathF.Abs(MathF.IEEERemainder(MathF.Atan2(q.Z + 30, MathF.Abs(q.X) + 6) * 15, 1)) * 2; up *= 1 - .10f * (1 - Smooth(0, .5f, rays)) * Smooth(.25f, .5f, o); // gristle under the skin of the wing
        float amber = (1 - Smooth(hem * .45f, hem, edge + (fine - .5f) * hem * .9f)) * Smooth(.26f, .5f, o); amber = MathF.Max(amber, Smooth(.92f, .98f, o)); up = Vector3.Lerp(up, rim * (.8f + .4f * fine), amber);
        var low = belly * (.84f + .26f * n); low = Vector3.Lerp(low, deep * .9f, .55f * (1 - Smooth(1, 4, edge))); low = Vector3.Lerp(low, deep, .35f * speck); float gill = 9; for (int i = 0; i < 5; i++) gill = MathF.Min(gill, MathF.Max(MathF.Abs(q.Z - (7.5f - i * 1.7f) - .08f * (MathF.Abs(q.X) - 5)), MathF.Max(0, MathF.Abs(MathF.Abs(q.X) - 5.2f) - .9f))); low = Vector3.Lerp(low, Rgb(0x4A3A44), .8f * (1 - Smooth(.10f, .45f, gill))); p.C = Vector3.Lerp(up, low, down); p.Gloss += .35f * (n - .5f) + .25f * (fine - .5f) - .25f * down;
    }
    /// <summary>A ring on the wing, of any colours from the middle outwards.</summary>
    public void Ring(ref Spot p, float x, float z, float r, float wide, Vector3 c, float strength = 1, float round = 1) { if (p.N.Y < .05f) return; var q = p.P / k; float d = new Vector2((MathF.Abs(q.X) - x) * round, q.Z - z).Length() + (Noise(q * .7f) - .5f) * .5f, m = (1 - Smooth(wide * .5f, wide, MathF.Abs(d - r))) * strength * Smooth(.05f, .2f, p.N.Y); p.C = Vector3.Lerp(p.C, c * (.85f + .3f * Noise(q * 1.3f)), m); }
}
