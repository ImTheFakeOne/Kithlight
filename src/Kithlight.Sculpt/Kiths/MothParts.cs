using System.Numerics; using Kithlight.Core.Models; using static Kithlight.Sculpting.Sculpt;
namespace Kithlight.Sculpting;

/// <summary>The body, wings and feelers the moths (Dimmoth, Umbrimoth) share. They hang in the air at a slant, head before and above, so that a beat of the wings is a beat and not a wave. k is the size: 1 is Dimmoth.</summary>
sealed class MothParts(Sculpt s, float k)
{
    public static readonly Vector3 Up = Vector3.Normalize(new(0, .70f, .714f)), Back = Vector3.Normalize(new(0, .714f, -.70f));
    public static readonly Coat Dusk = new(Stuff.LongFur, 0x493A5E, 0x2C2340, Hair: 1.1f), Pale = new(Stuff.LongFur, 0x93869A, 0x5E5268, Hair: 1f), Short = new(Stuff.ShortFur, 0x3A2F4E, 0x241D34, Hair: .45f), Dark = new(Stuff.Chitin, 0x2A2130, 0x191420, Gloss: -.3f);
    public Vector3 P(float x, float y, float z) => new(x * k, y * k, z * k);

    /// <summary>The plan of a wing: its axis rises by `deg` from straight out, it is `len` long, and front and back give how far it reaches to either side of the axis.</summary>
    public sealed record Plan(Vector3 Root, float Deg, float Len, Func<float, float> Front, Func<float, float> Hind, float Camber)
    {
        /// <summary>Place in the plan, from the root: x outwards, y towards the head.</summary>
        public Vector2 At(float u, float v) { float a = Deg * MathF.PI / 180; Vector2 ax = new(MathF.Cos(a), MathF.Sin(a)), pe = new(-ax.Y, ax.X); return (ax * u + pe * (Hind(u) * (v - 1) + Front(u) * v)) * Len; }
        public Vector3 Place(float u, float v) { var q = At(u, v); float lift = Camber * MathF.Sin(MathF.PI * MathF.Min(1, u * .9f + .05f)) - .10f * (v - .5f) * (v - .5f) * u + .010f * MathF.Sin(v * 22) * u; return Root + Vector3.UnitX * q.X + Up * q.Y + Back * (lift * Len); }
    }
    /// <summary>A wing with a lamp at u, v, r large in parts of its length. paint gets: how far from the middle of the lamp (1 is its rim), u, v, side, and the colour so far.</summary>
    public void Wing(string name, Plan w, int nu, int nv, Coat coat, float lu, float lv, float r, Func<Vector2, float, float, float, Vector3, Vector3> paint)
    {
        var gu = Crowd(nu, lu, r * 1.25f, 2.6f); var gv = Crowd(nv, lv, r * 1.25f / (w.Front(lu) + w.Hind(lu)), 2.2f); float U(float u) => gu[Math.Clamp((int)MathF.Round(u * nu), 0, nu)]; float W(float v) => gv[Math.Clamp((int)MathF.Round(v * nv), 0, nv)]; var mid = w.At(lu, lv);
        Vector3 J(float u) => w.Place(u, .55f); var a = J(0); var b = J(.40f); var c = J(.72f); s.Joint(name + "AL", "chest", a.X, a.Y, a.Z, Anim.WingA).Joint(name + "BL", name + "AL", b.X, b.Y, b.Z, Anim.WingB).Joint(name + "CL", name + "BL", c.X, c.Y, c.Z, Anim.WingC);
        foreach (float side in new[] { 1f, -1 })
        {
            string z = side > 0 ? "L" : "R"; var p = s.Sheet((u, v) => { var q = w.Place(U(u), W(v)); return q with { X = q.X * side }; }, nu, nv, coat).On(name + "A" + z, name + "B" + z, name + "C" + z); p.Keep = 1.2f;
            p.Tint((ref Spot q) =>
            {
                float u = U(q.U), v = W(q.V); var at = (w.At(u, v) - mid) / (w.Len * r); float dust = Noise(q.P * (1.1f / k)) * .5f + Noise(q.P * (3f / k)) * .5f; q.C *= .80f + .36f * dust; float vein = MathF.Abs(MathF.IEEERemainder(v * 8 + .25f * MathF.Sin(u * 5), 1)) * 2; q.C *= 1 + .24f * (1 - Smooth(0, .30f, vein)) * Smooth(.05f, .2f, u) - .10f * Smooth(.5f, 1, vein); q.C = paint(at, u, v, side, q.C); q.Gloss = -.2f + .3f * dust;
            });
            // The stiff front edge, and fur over the root.
            var rim = new List<Vector3>(); for (int i = 0; i <= 5; i++) { var q = w.Place(.02f + i * .17f, .985f); rim.Add(q with { X = q.X * side }); } s.Use("ribs", fine: .09f * k); s.Alone(s.Loft(rim, [.30f * k, .26f * k, .22f * k, .17f * k, .12f * k, .05f * k], null, Dark)).On(name + "A" + z, name + "B" + z, name + "C" + z);
        }
    }
    /// <summary>Steps from 0 to 1 that crowd round a place, so that the net of a wing is finest where its lamp is painted.</summary>
    static float[] Crowd(int n, float at, float wide, float much) { const int m = 400; var sum = new float[m + 1]; for (int i = 1; i <= m; i++) { float d = ((i - .5f) / m - at) / wide; sum[i] = sum[i - 1] + 1 + much * MathF.Exp(-d * d * d * d); } var o = new float[n + 1]; int j = 0; for (int i = 0; i <= n; i++) { float want = sum[m] * i / n; while (j < m && sum[j] < want) j++; o[i] = i == 0 ? 0 : i == n ? 1 : (j - (sum[j] - want) / MathF.Max(1e-6f, sum[j] - sum[j - 1])) / m; } return o; }
    /// <summary>A feeler like a fern.</summary>
    public void Feeler(Vector3[] at, float comb, int n)
    {
        s.Joint("antL", "head", at[0].X, at[0].Y, at[0].Z, Anim.Feeler, .8f); s.Use("ribs"); s.Alone(s.Loft(at, [.24f * k, .2f * k, .15f * k, .05f * k], null, Dark)).On("antL").Pair(); var soft = new Coat(Stuff.Feather, 0x8E829A);
        Row(at, n, (i, u, p, d) => { if (i < 2) return; var o = Vector3.Normalize(Vector3.Cross(d, V(0, .35f, 1))); float l = comb * MathF.Sin(MathF.PI * MathF.Pow(u * .94f + .03f, .8f)); foreach (float q in new[] { -1f, 1 }) s.Lock(p, p + Vector3.Normalize(o * q + d * .55f) * l, .13f * k, soft, V(0, 0, 1), .10f * l, 2).On("antL").Pair().Tip(0xB5AABB, .4f); });
    }
    public void Legs(float reach)
    {
        s.Use("legs", fine: .1f * k); for (int i = 0; i < 3; i++) { var a = P(1.5f, 13.7f - i * 1.0f, 3.5f - i * 1.25f); string j = $"leg{i + 1}L"; s.Joint(j, "chest", a.X, a.Y, a.Z, Anim.Hang, .35f); var b = a + P(1.5f, -1.3f * reach, 1.5f); var c = b + P(-.1f, -3.1f * reach, -1.3f - i * .3f); var d = c + P(-.3f, -1.3f * reach, .6f); s.Alone(s.Loft([a, b, c, d], [.36f * k, .30f * k, .17f * k, .06f * k], null, Dark)).On(j).Pair(); for (int q = 0; q < 4; q++) { var r = Vector3.Lerp(b, c, .15f + q * .2f); s.Lock(r, r + P(.1f, -.75f, -.7f), .16f * k, Short, V(1, 0, 0), .05f, 2).On(j).Pair(); } }
    }
    /// <summary>A lock-by-lock collar over the present skin.</summary>
    public void Collar(int n, Func<Spot, float> where, float len, uint tip, int seed) => s.Grow(n, where, (q, c) => s.Lock(q.P - q.N * .2f * k, q.P + Vector3.Normalize(q.Flow + q.N * (.30f + .25f * c)) * len * k * (.7f + .6f * c), (.42f + .2f * c) * k, Dusk, q.N, .14f * len * k, 3).Like("body").Light(c * .16f - .08f).Tip(tip, .55f, 1.3f), seed);
}
