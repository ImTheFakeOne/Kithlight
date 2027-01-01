using System.Numerics; using Kithlight.Core.Models; using static Kithlight.Sculpting.Sculpt;
namespace Kithlight.Sculpting;

/// <summary>What the sun's loose thoughts (Glintlet, Halorbit) are made of: a husk of old gilded bronze in leaves, a fire inside it, rings like an astrolabe's, and light that hangs down in threads. c: the middle, r: how wide and high the husk is.</summary>
sealed class SunParts(Sculpt s, Vector3 c, Vector3 r, float k)
{
    public static readonly Coat Gilt = new(Stuff.Metal, 0xB07B3C, 0x6E4524, Gloss: -.25f), Bronze = new(Stuff.Metal, 0x7C4F2A, 0x4A2C1C, Gloss: -.35f), Fire = new(Stuff.Ember, 0xD68A30, Glow: .72f), Pit = new(Stuff.Clay, 0x1B1012), Stone = new(Stuff.Crystal, 0xC8701E, Glow: .28f);
    /// <summary>The way a place lies from the middle: round (radians, 0 is the front, over 0 its left) and down (0 the top, 1 the bottom).</summary>
    (float Round, float Down) Lie(Vector3 p) { var q = (p - c) / r; return (MathF.Atan2(q.X, q.Z), MathF.Acos(Math.Clamp(q.Y / MathF.Max(.01f, q.Length()), -1, 1)) / MathF.PI); }
    static float Turn(float a) => MathF.IEEERemainder(a, MathF.Tau);

    public void Core()
    {
        s.Joint("chest", "root", c.X, c.Y - r.Y * .3f, c.Z, Anim.Chest).Joint("head", "chest", c.X, c.Y, c.Z, Anim.Skull, .7f); s.Use("core", keep: .8f).Ball(c, r * .84f, Fire).On("head"); s.Tint((ref Spot p) => { float n = Noise(p.P * (.55f / k)) * .6f + Noise(p.P * (1.5f / k)) * .4f; p.C = Vector3.Lerp(p.C, Rgb(0x8A3216), .75f * Smooth(.48f, .66f, n)); p.C = Vector3.Lerp(p.C, Rgb(0xE8AC50), .4f * Smooth(.75f, 1, p.N.Y)); });
    }
    /// <summary>The hollow the eyes look out of.</summary>
    public void Face(Vector3 at, Vector3 size) { s.Use("pit", melt: .5f * k, fine: .16f * k).Ball(at, size, Pit).On("head"); s.Tint((ref Spot p) => { p.C *= .6f + .8f * Noise(p.P * (.9f / k)); p.C = Vector3.Lerp(p.C, Rgb(0x5A2414), .6f * Smooth(.3f, -.5f, p.N.Y)); }); }
    /// <summary>One leaf of the husk. round: where its middle lies (degrees), half: half its width, from, to: how far down it goes (0 to 1), point: 0 ends round, 1 in a tip. lift: how far it stands off.</summary>
    public void Husk(string name, float round, float half, float from, float to, float point, float lift, Coat coat, int no, float thick = .55f)
    {
        float a = round * MathF.PI / 180, h = half * MathF.PI / 180; var d = V(MathF.Sin(a), 0, MathF.Cos(a)); var hinge = c + V(d.X * r.X * .25f, r.Y * (from < .3f ? .95f : -.9f), d.Z * r.Z * .25f); s.Joint(name, "head", hinge.X, hinge.Y, hinge.Z, Anim.Fin, .16f, no * 1.1f); float t = thick * k; var big = r * (1 + lift);
        const int n = 9; var at = new Vector3[n]; var w = new float[n]; var z = new float[n]; for (int i = 0; i < n; i++) { float q = (from + (to - from) * i / (n - 1f)) * MathF.PI; at[i] = c + V(0, big.Y * MathF.Cos(q), 0); w[i] = MathF.Max(.35f * k, big.X * MathF.Sin(q)); z[i] = MathF.Max(.35f * k, big.Z * MathF.Sin(q)); }
        // The plate runs down, its ridge towards the front; where it lies round is told by the angle.
        s.Use(name, melt: .2f * k, fine: .17f * k); float mid = Turn(a) / MathF.Tau; mid = .5f - mid; float f = mid - h / MathF.Tau * 1.04f, g = mid + h / MathF.Tau * 1.04f; void One(float x, float y) => s.Plate(at, w, z, coat, x, y, t, V(0, 0, 1)).On(name).Blend(0).Ends(.1f); if (f < 0) { One(0, g); One(f + 1, 1); } else if (g > 1) { One(f, 1); One(0, g - 1); } else One(f, g);
        float Edge(Vector3 p) { var (ra, down) = Lie(p); float u = Math.Clamp((down - from) / (to - from), 0, 1), x = MathF.Abs(Turn(ra - Side(a))) / h; float width = point > .5f ? Smooth(0, .12f, u) * .15f + .85f * MathF.Pow(1 - MathF.Pow(u, 2.2f), .8f) + .0f : MathF.Sqrt(MathF.Max(0, 1 - MathF.Pow(u, 7))); return (width - x) * h * r.X * MathF.Sin(MathF.PI * Math.Clamp(down, .08f, .92f)); }
        s.Relief(t, p => { float e = Edge(p) / k; if (e < 0) return t * Math.Clamp(-e * 3, 0, 1); var (ra, down) = Lie(p); float line = 1 - Smooth(.06f, .20f, MathF.Abs(e - .62f)), rib = MathF.Abs(MathF.IEEERemainder(down * 17, 1)) * 2, rays = (1 - Smooth(0, .35f, rib)) * Smooth(.9f, 1.3f, e); return k * (.13f * line + .055f * rays * Smooth(.45f, .7f, Noise(p * (.5f / k))) + .06f * (Noise(p * (.8f / k)) - .5f)); });
        s.Tint((ref Spot p) => { float e = Edge(p.P) / k, n1 = Noise(p.P * (.45f / k)), n2 = Noise(p.P * (1.5f / k)); p.C *= .78f + .30f * n1 + .16f * n2; p.C = Vector3.Lerp(p.C, Rgb(0x4A2C1A), .75f * (1 - Smooth(.05f, .30f, MathF.Abs(e - .62f)))); p.C = Vector3.Lerp(p.C, Rgb(0x3E2A1E), .6f * Smooth(.56f, .74f, Noise(p.P * (.9f / k) + V(5, 2, 9)))); p.C = Vector3.Lerp(p.C, Rgb(0xD9A458), .5f * (1 - Smooth(.05f, .35f, e))); p.Gloss += .5f * (n2 - .55f); var (_, down) = Lie(p.P); p.C *= 1 - .35f * Smooth(.55f, .95f, down); });
    }
    static float Side(float a) => a;
    /// <summary>A ring round the middle, with stones set in it. tilt: two angles. Stones travel with it.</summary>
    public void Ring(string name, float radius, float tiltX, float tiltZ, int stones, float stone, float phase, float turn, float band = .62f)
    {
        var q = Quaternion.CreateFromYawPitchRoll(0, tiltX * MathF.PI / 180, tiltZ * MathF.PI / 180); var up = Vector3.Transform(Vector3.UnitY, q); s.Joint(name, "chest", c.X, c.Y, c.Z, Anim.Orbit, turn, phase, up); Vector3 On(float a) => c + Vector3.Transform(V(MathF.Cos(a), 0, MathF.Sin(a)) * radius, q);
        s.Use(name, melt: 0); for (int h = 0; h < stones; h++) { var pts = new List<Vector3>(); for (int i = 0; i <= 6; i++) pts.Add(On(phase + (h + i / 6f) * MathF.Tau / stones)); s.Alone(s.Loft(pts, [.26f * k, .26f * k], [band * k, band * k], Bronze, up, 3)).Ends(.02f).On(name); }
        for (int i = 0; i < stones; i++) { float a = phase + i * MathF.Tau / stones; var p = On(a); var o = Vector3.Normalize(p - c); var along = Vector3.Cross(up, o); s.Use("seat", melt: .15f * k, fine: .15f * k, keep: .9f); s.Loft([p - along * stone * 1.25f, p, p + along * stone * 1.25f], [stone * .45f, stone * 1.02f, stone * .45f], [stone * .6f, stone * 1.12f, stone * .6f], Gilt, up).On(name); s.Use("stones", fine: .15f * k); s.Ball(p + o * stone * .55f, stone * .82f, Stone).On(name); s.Ball(p - o * stone * .55f, stone * .82f, Stone).On(name); }
    }
    /// <summary>A tongue of fire, standing.</summary>
    public void Flame(Vector3 root, Vector3 bend, Vector3 tip, float w, string on) { s.Use("flames", melt: .5f * k, fine: .15f * k); s.Loft([root, Vector3.Lerp(root, bend, .55f), bend, Vector3.Lerp(bend, tip, .6f), tip], [w * .8f, w, w * .72f, w * .36f, .04f * k], [w * 1.15f, w * 1.4f, w, w * .45f, .04f * k], Fire, V(0, 0, 1)).On(on); }
    public void Burn(float low, float high) { s.Use("flames").Tint((ref Spot p) => { float u = Smooth(low, high, p.P.Y + 1.4f * k * (Noise(p.P * (.8f / k)) - .5f)); p.C = Vector3.Lerp(Rgb(0xE2A348), Rgb(0xD4762A), Smooth(0, .55f, u)); p.C = Vector3.Lerp(p.C, Rgb(0x9E3314), Smooth(.55f, 1, u)); p.Glow = .78f - .2f * u; }); s.Relief(.35f * k, p => .28f * k * (Noise(V(p.X * 1.3f, p.Y * .35f, p.Z * 1.3f) / k) - .4f)); }
    /// <summary>A thread of light hanging down.</summary>
    public void Thread(int no, Vector3[] at, float w) { string n = $"thread{(char)('a' + no)}"; s.Chain(n, "chest", Anim.Hang, [at[0], at[1], at[2]], .8f); s.Use("threads", fine: .12f * k); s.Alone(s.Loft(at, [w, w * .85f, w * .6f, .05f * k], null, Fire)).On(n + "1", n + "2", n + "3").Tip(0xC24A1A, .3f, 1); }
}
