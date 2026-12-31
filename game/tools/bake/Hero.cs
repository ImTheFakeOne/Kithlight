using System.Numerics; using Kithlight.Core.Models; using static Kithlight.Core.Models.MeshBuilder;
namespace Bake;
enum Stuff { Cloth, Leather, Metal, Skin, Hair, Glow, Chain }
/// <summary>A material: an outline near black in its own hue, then five tones from shade to light.</summary>
sealed class Mat { public uint Key; public int[] Tone = []; public Stuff Kind; }
static class Mats
{
    public static readonly Dictionary<uint, Mat> All = new(); static uint next = 0x010101;
    static uint New(Stuff k, string tones) { uint key = next++; All[key] = new Mat { Key = key, Kind = k, Tone = tones.Split(' ').Select(h => Pal.Add(Convert.ToUInt32(h, 16))).ToArray() }; return key; }
    public static readonly uint
        Navy = New(Stuff.Cloth, "0d0f1a 141a2c 1d2742 293a5e 3e5779 6f8ba4"), Leather = New(Stuff.Leather, "1b1115 351f1e 563329 7b4e36 a57349 cfa06a"), Dark = New(Stuff.Leather, "140f16 241a22 3b2a30 574140 7a5f55 a38a74"),
        Steel = New(Stuff.Metal, "14161f 2a2f3f 4a5469 7a889c b3c0ca f4f7f0"), Brass = New(Stuff.Metal, "20130f 4a2b1a 7d4f22 b57f2e e0b048 fbe9a0"), Iron = New(Stuff.Metal, "101018 1f2029 34363f 53565e 7f8283 b9bab0"),
        Skin = New(Stuff.Skin, "2a1519 5e3532 8f5744 bd7f5b dfa87f f3cfa6"), DeepSkin = New(Stuff.Skin, "180d13 331d1e 542f28 794834 9f6848 c58f66"), OliveSkin = New(Stuff.Skin, "21121a 4a2a2a 74463a 9e694c c49068 e2b98c"),
        Brown = New(Stuff.Hair, "170e11 2d1b1b 4a2f27 6d4734 956848 bd9168"), Black = New(Stuff.Hair, "0f0a10 1d1319 33222a 50363c 755054 a3786f"), Grey = New(Stuff.Hair, "1a1820 383640 5a5861 85827f b0aca0 dad6c4"),
        Coal = New(Stuff.Cloth, "0d0e15 181924 262736 3a3c4c 575a69 868993"), Teal = New(Stuff.Cloth, "0e171c 162a2e 21423f 336056 53836e 86ab88"), Linen = New(Stuff.Cloth, "211a1c 463a37 706053 9c8b74 c6b797 e9dfc3"),
        Wine = New(Stuff.Cloth, "1a0d15 381722 5c2430 86373a b2584a d68c68"), Ochre = New(Stuff.Cloth, "23150f 4b2d1b 7a4d23 ab772f d3a146 efcf7c"), Dun = New(Stuff.Cloth, "1a1416 332926 524338 77634c 9f8866 c8b287"),
        Mail = New(Stuff.Chain, "12141c 262b38 414a5a 69778a 9fadb8 dbe3e2"), Flame = New(Stuff.Glow, "7a3418 c9622a f29a3a ffc65a ffe696 fffae0");
    public static int Ink => Pal.Add(0x120d16);
}
/// <summary>A jointed person. Sizes are in finished pixels: a grown one is 48 tall, 13 of them head.</summary>
sealed class Body
{
    public readonly MeshBuilder B = new(); public readonly List<string> Names = new() { "root" }; public readonly Dictionary<string, Vector3[]> Extra = new(); const float U = 1 / 24f; public static Vector3 P(float x, float y, float z) => new(x * U, y * U, z * U);
    public Dictionary<string, Vector3> Stand = new(); public Dictionary<int, (float Out, float Fore, float Bend)> Hold = new(); public string[] Face = ["", "", ""]; public float HeadX, HeadY = 41, HeadZ = 1.2f; public string Staff = ""; public uint SkinKey, HairKey;
    public int Part(string name, string parent, float x, float y, float z) { int i = B.Part(Names.IndexOf(parent), P(x, y, z), Anim.None); Names.Add(name); return i; }
    public void Use(string n) => B.Use(Names.IndexOf(n));
    public Body Over(float px) { B.Bias = px * U; return this; }
    public Body Limb(Vector3 a, Vector3 z, float ra, float rz, uint c, float cap = .7f, int seg = 10) { B.Cap = cap; B.Limb(a, z, ra * U, rz * U, c, null, 0, seg); B.Cap = .7f; return this; }
    public Body Ball(Vector3 c, float x, float y, float z, uint col, Quaternion? r = null, float glow = 0) { B.Ball(c, new Vector3(x, y, z) * U, col, null, r, glow, 14, 9); return this; }
    public Body Spike(Vector3 a, Vector3 z, float w, uint c, float belly = .3f, float flat = 1, int sides = 4) { B.Crystal(a, z, w * U, c, null, 0, sides, belly, flat); return this; }
    public Body Ring(Vector3 c, float R, float r, uint col, Quaternion? q = null, float glow = 0) { B.Ring(c, R * U, r * U, col, q, glow, 18, 5); return this; }
    public Body Tube(float r0, float r1, uint c, params Vector3[] p) { B.Tube(p, r0 * U, r1 * U, c, c, 0, 7); return this; }
    /// <summary>Cloth or plate wrapped round the body: at each height a half width, a half depth and a middle; from angle a0 to a1 (0 is the front, 90 the left hand side). `folds` waves deepen towards the last height.</summary>
    public Body Wrap(uint c, float a0, float a1, (float Y, float X, float Z, float Cz)[] s, int folds = 0, float deep = 0, float cx = 0, float phase = 0, float ragged = 0)
    {
        Vector3 F(float u, float v)
        {
            float q = Math.Clamp(v, 0, 1) * (s.Length - 1); int i = Math.Min(s.Length - 2, (int)q); float t = q - i; t = t * t * (3 - 2 * t) * .5f + t * .5f; var a = s[i]; var b = s[i + 1]; float an = (a0 + (a1 - a0) * u) * MathF.PI / 180, ph = folds * an + phase + v * .8f, w = folds == 0 ? 0 : deep * MathF.Pow(Math.Clamp(v, 0, 1), .8f) * (MathF.Sin(ph) + .38f * MathF.Sin(ph * 2 + .9f));
            float y = a.Y + (b.Y - a.Y) * t; if (ragged > 0 && v > .8f) y += ragged * MathF.Sin(an * 5.3f + phase) * (v - .8f) * 5; return P(cx + MathF.Sin(an) * (a.X + (b.X - a.X) * t + w), y, a.Cz + (b.Cz - a.Cz) * t + MathF.Cos(an) * (a.Z + (b.Z - a.Z) * t + w));
        }
        B.Cloth(F, Math.Max(4, (int)(MathF.Abs(a1 - a0) / (folds > 0 ? 7 : 14))), Math.Max(3, (s.Length - 1) * 3), c, c); return this;
    }
    /// <summary>The joints every grown body has. `wide` is half the breadth of the shoulders.</summary>
    public void Bones(float wide, float hip = 21, float sh = 34.5f, float hipX = 3.1f)
    {
        Part("pelvis", "root", 0, hip, 0); Part("chest", "pelvis", 0, hip + 4, 0); Part("neck", "chest", 0, sh + 2, .4f); Part("head", "neck", 0, sh + 3, .6f); Part("hair", "head", 0, HeadY + 1, -3);
        foreach (var (n, q) in new[] { ("L", 1f), ("R", -1f) }) { Part("thigh" + n, "pelvis", q * hipX, hip, 0); Part("shin" + n, "thigh" + n, q * hipX, 11.5f, .3f); Part("foot" + n, "shin" + n, q * hipX, 2.6f, -.4f); Part("skirt" + n, "pelvis", q * 2.5f, hip + 3, 0); Part("arm" + n, "chest", q * wide, sh, 0); Part("fore" + n, "arm" + n, q * (wide + .6f), 27, 0); Part("hand" + n, "fore" + n, q * (wide + .6f), 20.2f, 0); }
        Part("back", "chest", 0, sh, -3); Part("tail", "pelvis", 0, hip + 2, -3); Part("staff", "root", 0, 20, 0); Part("swing", "staff", 0, 50, 0); this.wide = wide; this.sh = sh; this.hip = hip; this.hipX = hipX;
    }
    float wide, sh, hip, hipX;
    public void Legs(uint cloth, uint boot, uint cuff, float thigh = 3.1f, float top = 11.5f, float foot = 1)
    {
        foreach (var (n, q) in new[] { ("L", 1f), ("R", -1f) })
        {
            float x = q * hipX; Use("thigh" + n); Over(0).Limb(P(x, hip + .5f, 0), P(x, 11.5f, .2f), thigh, thigh * .80f, cloth); Use("shin" + n); Limb(P(x, 12, .2f), P(x, 6, -.4f), thigh * .80f, thigh * .74f, cloth);
            // A tall boot: cuff, shaft that fits the calf, ankle strap
            Limb(P(x, top, .1f), P(x, 7, -.5f), 2.75f, 2.75f, boot, .1f); Limb(P(x, 7.2f, -.5f), P(x, 2.4f, -.3f), 2.7f, 2.05f, boot, .2f); Over(.4f).Limb(P(x, top + .5f, .1f), P(x, top - 1.6f, 0), 3.35f, 3.0f, cuff, .1f); Over(.3f).Ring(P(x, 3.6f, -.2f), 2.2f, .55f, cuff); Over(0);
            Use("foot" + n); Ball(P(x + q * .3f, 1.5f, .3f), 2.15f, 1.75f, 2.3f, boot); Ball(P(x + q * .5f, 1.15f, 2.6f), 2.1f, 1.3f, 2.6f, boot); 
        }
    }
    public void Arms(uint sleeve, uint fore, uint hand, float r = 2.5f, uint bracer = 0, uint strap = 0)
    {
        foreach (var (n, q) in new[] { ("L", 1f), ("R", -1f) })
        {
            float x = q * wide, x2 = q * (wide + .6f); Use("arm" + n); Over(0).Ball(P(x * .97f, sh - .2f, 0), r * 1.16f, r * 1.1f, r * 1.12f, sleeve); Limb(P(x, sh, 0), P(x2, 27, 0), r * 1.02f, r * .84f, sleeve);
            Use("fore" + n); Limb(P(x2, 27.4f, 0), P(x2, 21, 0), r * .86f, r * .68f, fore); if (bracer != 0) { Over(.3f).Limb(P(x2, 26, 0), P(x2, 21.4f, 0), r * .98f, r * .80f, bracer, .1f); if (strap != 0) Over(.6f).Ring(P(x2, 24.4f, 0), r * .95f, .35f, strap).Ring(P(x2, 22.4f, 0), r * .86f, .35f, strap); Over(0); }
            Use("hand" + n); Ball(P(x2, 19.4f, .3f), 1.45f, 1.9f, 1.7f, hand); Limb(P(x2 - q * .6f, 19.8f, 1.2f), P(x2 - q * 1.1f, 18.6f, 1.8f), .75f, .6f, hand);
        }
    }
    public void Head(uint skin, float jaw = 1, float wide = 1)
    {
        Use("neck"); Over(0).Limb(P(0, 34.5f, 0), P(0, HeadY - 3, .8f), 2.5f, 2.1f, skin); Use("head"); float y = HeadY, z = HeadZ; Ball(P(0, y + .6f, z - .5f), 4.35f * wide, 4.7f, 4.5f, skin); Ball(P(0, y - 2.2f, z + 1.0f), 3.35f * wide * jaw, 2.9f, 3.35f, skin);
        Sides(q => Ball(P(q * 4.4f * wide, y - .4f, z - .6f), .75f, 1.35f, 1.0f, skin)); Limb(P(0, y + .4f, z + 3.7f), P(0, y - 1.3f, z + 4.25f), .5f, .7f, skin);
    }
    public HeroRig Done(string[] face) { Face = face; float top = B.Top; return new HeroRig(B.Build(top), Names.ToArray(), this); }
}
sealed class HeroRig(KithMesh m, string[] names, Body b)
{
    public readonly KithMesh M = m; public readonly string[] Names = names; public readonly Body B = b; public readonly int[] Comp = Split(m, out _); public int Comps => Comp.Max() + 1;
    public readonly Dictionary<string, int> At = names.Select((n, i) => (n, i)).ToDictionary(t => t.n, t => t.i);
    static int[] Split(KithMesh m, out int count)
    {
        int n = m.V.Length; var up = Enumerable.Range(0, n).ToArray(); int Find(int a) { while (up[a] != a) a = up[a] = up[up[a]]; return a; } for (int i = 0; i < m.I.Length; i += 3) { int a = Find(m.I[i]); up[Find(m.I[i + 1])] = a; up[Find(m.I[i + 2])] = a; }
        var last = new Dictionary<(int, int, int, int), int>(); for (int i = 0; i < n; i++) { var q = m.V[i].P * 4000; var key = ((int)MathF.Round(q.X), (int)MathF.Round(q.Y), (int)MathF.Round(q.Z), m.V[i].Part); if (last.TryGetValue(key, out int j) && i - j < 90) up[Find(i)] = Find(j); last[key] = i; }
        var ids = new Dictionary<int, int>(); var o = new int[n]; for (int i = 0; i < n; i++) { int r = Find(i); if (!ids.TryGetValue(r, out int c)) ids[r] = c = ids.Count; o[i] = c; } count = ids.Count; return o;
    }
}
static class Stride
{
    static float S(float x) => MathF.Sin(x); static float C(float x) => MathF.Cos(x); static readonly Vector3 None = default;
    static Matrix4x4 Turn(Vector3 r) => Matrix4x4.CreateRotationZ(r.Z) * Matrix4x4.CreateRotationX(r.X) * Matrix4x4.CreateRotationY(r.Y);
    /// <summary>Where every part is in one drawing. A leg forward is a negative turn about X; a bent knee and a bent elbow follow the joints.</summary>
    public static Matrix4x4[] At(HeroRig g, string anim, int i, int n, int face = 0)
    {
        var a = new Dictionary<string, Vector3>(g.B.Stand); if (g.B.Hold.TryGetValue(face, out var hd)) { a["arm" + g.B.Staff] = new(hd.Fore, 0, hd.Out); a["fore" + g.B.Staff] = new(hd.Bend, 0, 0); } void Add(string k, float x, float y = 0, float z = 0) => a[k] = a.GetValueOrDefault(k) + new Vector3(x, y, z); void Set(string k, float x, float y = 0, float z = 0) => a[k] = new(x, y, z);
        float drop = 0; if (anim == "idle") { float t = i * MathF.Tau / n; Add("chest", .018f * S(t)); Add("back", .05f * S(t - .8f), .02f * S(t)); Add("tail", .05f * S(t - 1.4f)); Add("hair", .04f * S(t - 1)); Add("swing", 0, 0, .10f * S(t - .5f)); Add("skirtL", .03f * S(t - 1.2f)); Add("skirtR", -.03f * S(t - 1.2f)); drop = i is 1 or 2 ? 0 : 0; }
        if (anim == "walk")
        {
            float t = (i / (float)n + .25f) * MathF.Tau; Set("pelvis", .05f, -.10f * S(t)); Set("chest", .06f, .22f * S(t)); Set("head", -.06f, -.12f * S(t));
            foreach (var (k, p) in new[] { ("L", t), ("R", t + MathF.PI) }) { float f = S(p), v = C(p); Set("thigh" + k, -.43f * f - .10f * MathF.Max(0, v), 0, k == "L" ? .03f : -.03f); Set("shin" + k, .10f + .95f * MathF.Max(0, v * .8f + .1f) + .18f * MathF.Max(0, -f)); Set("foot" + k, f > .4f ? -.22f : f < -.4f ? .45f : .05f); Set("skirt" + k, -.26f * f + .10f); }
            foreach (var (k, p) in new[] { ("L", t + MathF.PI), ("R", t) }) { float f = S(p), hold = g.B.Staff == k ? .25f : 1; var st = a.GetValueOrDefault("arm" + k); if (hold < 1) Set("arm" + k, st.X - .10f * f, st.Y, st.Z); else { Set("arm" + k, -.46f * f, 0, k == "L" ? .14f : -.14f); Set("fore" + k, -.35f - .30f * MathF.Max(0, f)); } }
            Set("back", .20f + .06f * S(2 * t), .08f * S(t)); Set("tail", .22f + .10f * S(2 * t - .6f), .1f * S(t)); Add("hair", .12f + .06f * S(2 * t - .8f), .06f * S(t)); Set("swing", .10f * S(2 * t), 0, .10f * S(t));
        }
        var m = g.M; var o = new Matrix4x4[m.Parts.Length]; int staff = g.At["staff"];
        for (int j = 0; j < o.Length; j++)
        {
            var piv = m.Parts[j].Pivot; var r = Turn(a.GetValueOrDefault(g.Names[j])); var local = Matrix4x4.CreateTranslation(-piv) * r * Matrix4x4.CreateTranslation(piv); o[j] = j == 0 ? Matrix4x4.Identity : local * o[Math.Max(0, m.Parts[j].Parent)];
            if (j == staff && g.B.Staff != "") { int h = g.At["hand" + g.B.Staff]; var hp = m.Parts[h].Pivot - new Vector3(0, .8f / 24, -.8f / 24); var to = Vector3.Transform(hp, o[h]); o[j] = Matrix4x4.CreateTranslation(-piv) * r * Matrix4x4.CreateTranslation(new Vector3(to.X, piv.Y + (anim == "walk" ? MathF.Round(1.2f * MathF.Max(0, S((i / (float)n + .25f) * MathF.Tau))) / 24 : 0), to.Z)); }
        }
        // The lower foot carries the weight; everything else moves by whole pixels
        float low = 9; int fl = g.At["footL"], fr = g.At["footR"]; for (int v = 0; v < m.V.Length; v++) if (m.V[v].Part == fl || m.V[v].Part == fr) low = MathF.Min(low, Vector3.Transform(m.V[v].P, o[m.V[v].Part]).Y); float px = MathF.Round(-low * 24) / 24; for (int j = 0; j < o.Length; j++) if (j != staff && g.Names[j] != "swing") o[j] *= Matrix4x4.CreateTranslation(0, px, 0); return o;
    }
}
