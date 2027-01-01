using System.Numerics; using System.Text; using Kithlight.Core;

/// <summary>
/// A zone that doesn't exist, written in the formats FFXIV uses, so that the readers can be tested without a byte of its files. Two by two plates from (-128, -128) to (128, 128):
/// rolling grass, a stone road along x = 20, a trodden path along z = -40 whose texture is called grass too, brown earth with plants in the east, a lake, a cliff and a hole. On the grass stand a floor, a high bridge, a box, a crate inside a shared group, and there is a paved spot that only the footsteps tell of.
/// </summary>
sealed class MadeUp : IGameFiles
{
    public const string Root = "bg/made/up/fld/m1m1"; public readonly Dictionary<string, byte[]> Files = new(); public Func<string, byte[]?>? Instead;
    public string? Zone(uint t) => t is 1 or 2 ? Root : t == 4 ? TownRoot : t == 3 ? "bg/made/up/fld/none" : null;
    public byte[]? File(string path) => Instead is { } f ? f(path) : Files.GetValueOrDefault(path);

    public static float Height(float x, float z) => 10 + 3 * MathF.Sin(x * .05f) + 2 * MathF.Cos(z * .04f) + (x < -90 ? (-90 - x) * 2.5f : 0);
    public static bool Road(float x, float z) => MathF.Abs(x - 20) < 4; public static bool Path(float x, float z) => MathF.Abs(z + 40) < 3 && !Road(x, z); public static bool Earth(float x, float z) => x > 60; public static bool Hole(float x, float z) => x > -60 && x < -48 && z > 48 && z < 60; public static bool Lake(float x, float z) => x > -40 && x < -8 && z > 64 && z < 96;
    public readonly List<Vector3> Roots = new();

    public MadeUp(bool plants = true)
    {
        var plates = new[] { (-1, -1), (0, -1), (-1, 0), (0, 0) }; Files[Root + "/bgplate/terrain.tera"] = Bytes(w => { w.Write(0x01000003); w.Write(4); w.Write(128); w.Write(0); w.Write(1f); w.Write(7); w.Write(new byte[28]); foreach (var (x, z) in plates) { w.Write((short)x); w.Write((short)z); } });
        int n = 0; foreach (var (x, z) in plates) Files[$"{Root}/bgplate/{n++:0000}.mdl"] = Plate(x, z);
        string M(string m) => $"{Root}/material/m1m1_t1_{m}.mtrl"; string T(string t) => $"{Root}/texture/m1m1_t1_{t}_d.tex";
        Files[M("grs01a")] = Material(T("grs01"), T("stn01")); Files[M("grs01a_bgs0")] = Material(T("grs01"), "bgcommon/texture/dummy_d.tex"); Files[M("grs01a_bgs1")] = Material(T("stn01"), null); Files[M("grs02a")] = Material(T("grs02"), null); Files[M("soi01a")] = Material(T("soi01"), null);
        Files[T("grs01")] = Texture(70, 90, 40); Files[T("stn01")] = Texture(140, 140, 140); Files[T("grs02")] = Texture(110, 95, 60); Files[T("soi01")] = Texture(90, 60, 40);
        string P(string name) => $"{Root}/bgparts/m1m1_{name}"; string C(string name) => $"{Root}/collision/m1m1_{name}.pcb"; Vector3 On(float x, float z, float up) => new(x, Height(x, z) + up, z);
        Files[Root + "/level/bg.lgb"] = Placed(false, (P("a0_bos01.mdl"), "", 0, On(0, 0, 0), 0, 1), (P("a0_wat01.mdl"), "", 0, new(-24, 16, 80), 0, 2), (P("a0_flo01.mdl"), C("flo01"), 1, On(-60, -80, .9f), MathF.PI / 2, 1), (P("a0_brg01.mdl"), C("brg01"), 1, On(-60, 0, 6), 0, 2), (P("a0_box01.mdl"), "", 2, On(-30, -80, 0), 0, 1), (Root + "/shared/m1m1_crate.sgb", "", -1, On(-30, 0, 0), 0, 1));
        Files[Root + "/shared/m1m1_crate.sgb"] = Placed(true, (P("a0_crt01.mdl"), C("crt01"), 1, new(5, 0, 0), 0, 1)); Files[P("a0_box01.mdl")] = Model([(M("none"), [new(-3, 0, -3), new(3, 1.5f, 3), new(3, 0, -3)], null, [0, 1, 2])]);
        Files[C("flo01")] = Body(Slab(6, 3, 0), 5); Files[C("brg01")] = Body(Slab(4, 4, 0), 5); Files[C("crt01")] = Body(Slab(2, 2, 1), 5); var paved = new List<Vector3>(); for (int z = -100; z < -90; z += 2) for (int x = -20; x < 0; x += 2) { Vector3 a = On(x, z, 0), b = On(x + 2, z, 0), c = On(x, z + 2, 0), d = On(x + 2, z + 2, 0); paved.AddRange([a, c, b, b, c, d]); }
        Files[Root + "/collision/tr0007.pcb"] = Body(paved, 0x7004); Files[Root + "/collision/list.pcb"] = Bytes(w => { w.Write(1); w.Write(new byte[28]); w.Write(7); foreach (float f in new float[] { -20, 0, -100, 0, 30, -90 }) w.Write(f); w.Write(0); });
        Files[Root + "/bgparts/m1m1_a0_wat01.mdl"] = Model([(M("none"), [new(-8, 0, -8), new(-8, 0, 8), new(8, 0, 8), new(8, 0, -8)], null, [0, 1, 2, 0, 2, 3])]);
        if (plants) Grass();
    }
    /// <summary>
    /// A town square, flat at height 5: paving, a round lawn with a lamp on it and brown earth beside it, a flower bed of four by four yalms, and the same earth once more where no grass is near.
    /// On the paving stand a raised bed of grass with a stone rim, built as a model, and a hedge; another bed hangs where there is no ground at all. Nobody planted anything.
    /// </summary>
    public static MadeUp Town()
    {
        const string root = "bg/made/up/twn/m1t1"; var t = new MadeUp(false); t.Files.Clear(); var f = t.Files; f[root + "/bgplate/terrain.tera"] = Bytes(w => { w.Write(0x01000003); w.Write(1); w.Write(128); w.Write(0); w.Write(1f); w.Write(7); w.Write(new byte[28]); w.Write((short)0); w.Write((short)0); });
        string M(string m) => $"{root}/material/m1t1_t1_{m}.mtrl"; string T(string x) => $"{root}/texture/m1t1_t1_{x}_d.tex"; foreach (var (n, r, g, b) in new[] { ("grs01", 70, 90, 40), ("stn01", 140, 140, 140), ("soi01", 90, 60, 40) }) { f[M(n + "a")] = Material(T(n), null); f[T(n)] = Texture(r, g, b); }
        var at = new Vector3[129 * 129]; var index = new[] { new List<ushort>(), new(), new() }; for (int z = 0; z < 129; z++) for (int x = 0; x < 129; x++) at[z * 129 + x] = new(x - 64, 5, z - 64);
        for (int z = 0; z < 128; z++) for (int x = 0; x < 128; x++) { float px = x + .5f, pz = z + .5f; int k = Lawn(px, pz) || Bed(px, pz) ? 0 : Soil(px, pz) ? 2 : 1; ushort a = (ushort)(z * 129 + x), b = (ushort)(a + 1), c = (ushort)(a + 129), d = (ushort)(c + 1); index[k].AddRange([a, c, b, b, c, d]); }
        f[root + "/bgplate/0000.mdl"] = Model([(M("grs01a"), at, null, index[0].ToArray()), (M("stn01a"), at, null, index[1].ToArray()), (M("soi01a"), at, null, index[2].ToArray())]);
        string P(string n) => $"{root}/bgparts/m1t1_a0_{n}.mdl"; string C(string n) => $"{root}/collision/m1t1_a0_{n}.pcb"; f[P("lmp01")] = Model([(M("stn01a"), [new(-1, 0, -1), new(1, 1.5f, 1), new(1, 0, -1)], null, [0, 1, 2])]); f[P("ter01")] = Model([(M("stn01a"), [new(-6, 0, -5), new(6, 1, 5), new(6, 0, -5)], null, [0, 1, 2]), (M("grs01a"), [new(-5, 1, -4), new(5, 1, 4), new(5, 1, -4)], null, [0, 1, 2])]);
        f[C("ter01")] = Body(Slab(5, 4, 1), 0x7002); f[C("rim01")] = Body(Slab(6, 5, .98f), 0x7004); f[C("plt01")] = Body(Slab(4, 3, 1.2f), 0x7002); f[root + "/level/bg.lgb"] = Placed(false, (P("lmp01"), "", 2, new(70, 5, 64), 0, 1), (P("ter01"), C("ter01"), 1, new(100, 5, 40), 0, 1), (P("rim01"), C("rim01"), 1, new(100, 5, 40), 0, 1), (P("plt01"), C("plt01"), 1, new(100, 5, 90), 0, 1), (P("ter01"), C("ter01"), 1, new(176, 20, 48), 0, 1)); return t;
    }
    public const string TownRoot = "bg/made/up/twn/m1t1"; public static bool Lawn(float x, float z) => (x - 64) * (x - 64) + (z - 64) * (z - 64) < 14 * 14; public static bool Bed(float x, float z) => x is > 30 and < 34 && z is > 30 and < 34; public static bool Soil(float x, float z) => !Lawn(x, z) && x is > 74 and < 86 && z is > 58 and < 70 || x is > 10 and < 22 && z is > 96 and < 110;
    void Grass()
    {
        var r = new Random(5); var cells = new List<(int X, int Z, Vector3 C)>(); for (int x = 0; x < 6; x++) for (int z = 0; z < 6; z++) cells.Add((x, z, new(-77.5f + 32 * x, 10, -77.5f + 32 * z)));
        Files[Root + "/grass/grass_zone_data.gzd"] = Bytes(w =>
        {
            w.Write("dzg\0"u8); w.Write((ushort)0x600); w.Write((ushort)0x200); for (int i = 0; i < 3; i++) w.Write((ushort)cells.Count); w.Write((byte)0x20); w.Write((byte)1); for (int i = 1; i < 4; i++) w.Write(Name($"_grass{i}", 32)); w.Write(1f); w.Write(1f); w.Write(1f); w.Write(Name(Root + "/bgparts/m1m1_a0_plt01.mdl", 256));
            for (byte l = 0; l < 3; l++) foreach (var (x, z, c) in cells) { w.Write(c.X); w.Write(c.Y); w.Write(c.Z); w.Write(28.28f); w.Write(l); w.Write((byte)z); w.Write((byte)4); w.Write((byte)x); }
        });
        foreach (var (cx, cz, c) in cells) foreach (char part in "hml")
            {
                var own = new List<(Vector3 P, float H, int Kind)>(); int many = part == 'h' ? 700 : part == 'm' ? 400 : 120;
                for (int i = 0; i < many; i++) { float x = c.X + r.NextSingle() * 32 - 16, z = c.Z + r.NextSingle() * 32 - 16; if (Road(x, z) || Path(x, z) || Hole(x, z) || Lake(x, z) || x < -92) continue; float h = .8f + r.NextSingle(); own.Add((new(x, Height(x, z), z), h, part == 'l' && i < 3 ? 3 : i % 9 == 0 ? 1 : 0)); }
                own = [.. own.OrderBy(o => o.Kind)]; Roots.AddRange(own.Select(o => o.P)); Files[$"{Root}/grass/{cx:000}_004_{cz:000}_{part}.ggd"] = Square(c, own);
            }
    }
    static byte[] Square(Vector3 c, List<(Vector3 P, float H, int Kind)> own) => Bytes(w =>
    {
        w.Write(" dgg"u8); w.Write((ushort)0x800); w.Write((ushort)0x200); w.Write((byte)1); w.Write((byte)0); w.Write((ushort)0x555); w.Write(0x60); w.Write(new byte[0x44 - 16]); w.Write(c.X); w.Write(c.Y); w.Write(c.Z); w.Write(new byte[16]);
        w.Write("dgs\0"u8); for (int i = 0; i < 6; i++) w.Write(0f); for (int k = 0; k < 36; k++) w.Write((ushort)own.Count(o => o.Kind == k));
        foreach (var (p, h, kind) in own) { var q = p - c - (kind < 3 ? new Vector3(0, h * .1f, 0) : default); foreach (float f in new[] { q.X, q.Y, q.Z, 0, 0, 0, 1, h, h * 2, .5f, .15f }) w.Write((Half)f); w.Write(0xFF00FE01u); }
    });
    byte[] Plate(int px, int pz)
    {
        // One corner every two yalms, cut into five materials by what lies at the middle of each square.
        string M(string m) => $"{Root}/material/m1m1_t1_{m}.mtrl"; var names = new[] { "grs01a_bgs0", "grs01a_bgs1", "grs02a", "soi01a", "grs01a" }; var at = new Vector3[65 * 65]; var colour = new Vector4[at.Length]; var index = names.Select(_ => new List<ushort>()).ToArray();
        for (int z = 0; z < 65; z++) for (int x = 0; x < 65; x++) { float wx = px * 128 + x * 2, wz = pz * 128 + z * 2; at[z * 65 + x] = new(x * 2 - 64, Height(wx, wz), z * 2 - 64); colour[z * 65 + x] = new(.5f, .5f, .5f, Road(wx, wz) ? 1 : 0); }
        for (int z = 0; z < 64; z++) for (int x = 0; x < 64; x++)
            {
                float wx = px * 128 + x * 2 + 1, wz = pz * 128 + z * 2 + 1; if (Hole(wx, wz)) continue; bool near = MathF.Abs(MathF.Abs(wx - 20) - 4) < 2.1f; int k = near ? 4 : Road(wx, wz) ? 1 : Path(wx, wz) ? 2 : Earth(wx, wz) ? 3 : 0; ushort a = (ushort)(z * 65 + x), b = (ushort)(a + 1), c = (ushort)(a + 65), d = (ushort)(c + 1); index[k].AddRange([a, c, b, b, c, d]);
            }
        return Model([.. names.Select((n, i) => (M(n), at, i == 4 ? colour : null, index[i].ToArray())).Where(q => q.Item4.Length > 0)]);
    }
    /// <summary>A model with one level: places as three floats in one stream, colours as four bytes in the next.</summary>
    public static byte[] Model(List<(string Material, Vector3[] At, Vector4[]? Colour, ushort[] Index)> meshes)
    {
        var text = new MemoryStream(); var nameAt = new List<int>(); foreach (var m in meshes) { nameAt.Add((int)text.Length); text.Write(Encoding.ASCII.GetBytes(m.Material + "\0")); } while (text.Length % 4 != 0) text.WriteByte(0);
        int head = 0x44 + 136 * meshes.Count + 8 + (int)text.Length + 56 + 180 + 36 * meshes.Count + 4 * meshes.Count; var vertex = new MemoryStream(); var index = new MemoryStream(); var starts = new List<(int A, int B, int I)>();
        foreach (var m in meshes) { int a = (int)vertex.Length; foreach (var p in m.At) foreach (float f in new[] { p.X, p.Y, p.Z }) vertex.Write(BitConverter.GetBytes(f)); int b = (int)vertex.Length; if (m.Colour is { } c) foreach (var q in c) vertex.Write([(byte)(q.X * 255), (byte)(q.Y * 255), (byte)(q.Z * 255), (byte)(q.W * 255)]); starts.Add((a, b, (int)index.Length / 2)); foreach (ushort i in m.Index) index.Write(BitConverter.GetBytes(i)); }
        return Bytes(w =>
        {
            w.Write(0x01000006); w.Write(0); w.Write(0); w.Write((ushort)meshes.Count); w.Write((ushort)meshes.Count); w.Write(head); w.Write(0); w.Write(0); w.Write(head + (int)vertex.Length); w.Write(0); w.Write(0); w.Write((int)vertex.Length); w.Write(0); w.Write(0); w.Write((int)index.Length); w.Write(0); w.Write(0); w.Write(0x00000001);
            foreach (var m in meshes) { int used = 0; void E(int stream, int off, int type, int use) { w.Write([(byte)stream, (byte)off, (byte)type, (byte)use, 0, 0, 0, 0]); used++; } E(0, 0, 2, 0); if (m.Colour is not null) E(1, 0, 8, 7); while (used < 17) { w.Write([255, 0, 0, 0, 0, 0, 0, 0]); used++; } }
            w.Write((ushort)meshes.Count); w.Write((ushort)0); w.Write((int)text.Length); w.Write(text.ToArray()); w.Write(100f); foreach (int v in new[] { meshes.Count, 0, 0, meshes.Count, 0, 0, 0, 0, 0 }) w.Write((ushort)v); w.Write([1, 0]); w.Write(new byte[56 - 24]);
            w.Write((ushort)0); w.Write((ushort)meshes.Count); w.Write(new byte[176]); for (int i = 0; i < meshes.Count; i++) { var (a, b, s) = starts[i]; w.Write((ushort)meshes[i].At.Length); w.Write((ushort)0); w.Write(meshes[i].Index.Length); w.Write((ushort)i); w.Write((ushort)0); w.Write((ushort)0); w.Write((ushort)255); w.Write(s); w.Write(a); w.Write(b); w.Write(0); w.Write([12, 4, 0, 2]); }
            foreach (int o in nameAt) w.Write(o); w.Write(vertex.ToArray()); w.Write(index.ToArray());
        });
    }
    static byte[] Material(string first, string? second)
    {
        var text = new MemoryStream(); var at = new List<int>(); foreach (var s in new[] { first, second }) if (s is not null) { at.Add((int)text.Length); text.Write(Encoding.ASCII.GetBytes(s + "\0")); } int shader = (int)text.Length; text.Write("bg.shpk\0"u8); while (text.Length % 4 != 0) text.WriteByte(0);
        return Bytes(w => { w.Write(0x01030000); w.Write((ushort)0); w.Write((ushort)0); w.Write((ushort)text.Length); w.Write((ushort)shader); w.Write([(byte)at.Count, 0, 0, 4]); foreach (int a in at) { w.Write((ushort)a); w.Write((ushort)0); } w.Write(text.ToArray()); w.Write(0); w.Write((ushort)0); w.Write((ushort)0); w.Write((ushort)0); w.Write((ushort)at.Count); w.Write(0); for (int i = 0; i < at.Count; i++) { w.Write(i == 0 ? 0x1E6FEF9C : 0x6968DF0A); w.Write(0); w.Write(i); } });
    }
    /// <summary>Eight by eight of one colour, in blocks of 8 bytes.</summary>
    static byte[] Texture(int r, int g, int b) => Bytes(w => { w.Write(0x800000); w.Write(0x3420); foreach (int v in new[] { 8, 8, 1, 1 }) w.Write((ushort)v); w.Write(new byte[12]); for (int i = 0; i < 13; i++) w.Write(i == 0 ? 80 : 0); int c = r * 31 / 255 << 11 | g * 63 / 255 << 5 | b * 31 / 255; for (int i = 0; i < 4; i++) { w.Write((ushort)c); w.Write((ushort)c); w.Write(0); } });
    /// <summary>A flat piece, so many yalms to each side of the middle.</summary>
    static List<Vector3> Slab(float x, float z, float y) => [new(-x, y, -z), new(-x, y, z), new(x, y, -z), new(x, y, -z), new(-x, y, z), new(x, y, z)];
    /// <summary>A collision file: a box that holds two more, the first half of the triangles in the one with plain places, the rest in the other, packed into its size.</summary>
    public static byte[] Body(List<Vector3> corners, uint step)
    {
        var low = corners.Aggregate(Vector3.Min); var high = corners.Aggregate(Vector3.Max); byte[] Box(List<Vector3> own, bool pack, int left, int right) => Bytes(w =>
        {
            w.Write(0); w.Write(0); w.Write(left); w.Write(right); foreach (float f in new[] { low.X, low.Y, low.Z, high.X, high.Y, high.Z }) w.Write(f); w.Write((ushort)(pack ? own.Count : 0)); w.Write((ushort)(own.Count / 3)); w.Write((ushort)(pack ? 0 : own.Count)); w.Write((ushort)0);
            foreach (var p in own) { var q = (p - low) / Vector3.Max(high - low, new(1e-6f)) * 65535; if (pack) { w.Write((ushort)q.X); w.Write((ushort)q.Y); w.Write((ushort)q.Z); } else { w.Write(p.X); w.Write(p.Y); w.Write(p.Z); } } for (int i = 0; i < own.Count; i += 3) { w.Write([(byte)i, (byte)(i + 1), (byte)(i + 2), 0]); w.Write(step); w.Write(0); }
        });
        // A box holds 255 corners at most, so long lists are cut into a chain.
        var parts = new List<byte[]>(); for (int i = 0; i < corners.Count; i += 120) { var own = corners.Skip(i).Take(120).ToList(); int cut = own.Count / 6 * 3; var a = Box(own[..cut], false, 0, 0); var b = Box(own[cut..], true, 0, 0); int next = i + 120 < corners.Count ? 48 + a.Length + b.Length : 0; parts.Add([.. Box([], false, 48, 48 + a.Length), .. a, .. b]); if (next != 0) { BitConverter.GetBytes(b.Length).CopyTo(parts[^1], 48 + a.Length + 8); } }
        return Bytes(w => { w.Write(0); w.Write(1); w.Write(0); w.Write(corners.Count / 3); foreach (var p in parts) w.Write(p); });
    }
    /// <summary>One layer: its header, the list of parts, the parts, then their names. Way: 0 without collision, 1 with a file for it, 2 a box round the model, -1 a shared group.</summary>
    static byte[] Placed(bool shared, params (string Model, string Solid, int Way, Vector3 At, float Turn, float Scale)[] parts) => Bytes(w =>
    {
        const int part = 92, list = 0x34; int first = 4 * parts.Length, names = first + part * parts.Length; if (shared) { w.Write("SGB1"u8); w.Write(0); w.Write(1); w.Write("SCN1"u8); w.Write(0x48); w.Write(0x40); w.Write(new byte[60]); } else { w.Write("LGB1"u8); w.Write(0); w.Write(1); w.Write("LGP1"u8); w.Write(0x18); }
        w.Write(0x100); w.Write(0); w.Write(16); w.Write(1); w.Write(4); w.Write(7); w.Write(0); w.Write(list); w.Write(parts.Length); w.Write(new byte[list - 16]); var all = new MemoryStream(); for (int i = 0; i < parts.Length; i++) w.Write(first + part * i);
        for (int i = 0; i < parts.Length; i++) { var p = parts[i]; int Say(string s) { int at = names + (int)all.Length - (first + part * i); all.Write(Encoding.ASCII.GetBytes(s + "\0")); return at; } w.Write(p.Way < 0 ? 6 : 1); w.Write(i); w.Write(0); foreach (float f in new[] { p.At.X, p.At.Y, p.At.Z, 0, p.Turn, 0, p.Scale, 1, p.Scale }) w.Write(f); w.Write(Say(p.Model)); w.Write(Say(p.Solid)); w.Write(Math.Max(0, p.Way)); w.Write(new byte[part - 60]); } w.Write(all.ToArray());
    });
    /// <summary>An archive with these files one behind the other, as FFXIV packs them: plain ones, models (with two more levels of rubbish that nobody should look at) and textures (with the largest levels in pieces of their own). Gives back where each begins.</summary>
    public static byte[] Archive(List<(string Name, byte[] File)> files, out List<long> at)
    {
        var all = new MemoryStream(); all.Write(new byte[2048]); at = new(); foreach (var (name, f) in files)
        {
            at.Add(all.Length); var body = new MemoryStream(); var sizes = new List<ushort>(); byte[] head; List<(int At, int First, int Count, int Packed)> parts = new();
            void Part(byte[] b) { int start = (int)body.Length, first = sizes.Count; for (int i = 0; i < b.Length; i += 16000) { var piece = b.AsSpan(i, Math.Min(16000, b.Length - i)); bool plain = (i / 16000 + parts.Count) % 3 == 1; var packed = new MemoryStream(); if (plain) packed.Write(piece); else using (var d = new System.IO.Compression.DeflateStream(packed, System.IO.Compression.CompressionLevel.Fastest, true)) d.Write(piece); int was = (int)body.Length; foreach (int v in new[] { 16, 0, plain ? 32000 : (int)packed.Length, piece.Length }) body.Write(BitConverter.GetBytes(v)); body.Write(packed.ToArray()); while (body.Length % 128 != 0) body.WriteByte(0); sizes.Add((ushort)(body.Length - was)); } parts.Add((start, first, sizes.Count - first, (int)body.Length - start)); }
            if (name.EndsWith(".mdl"))
            {
                int I(int o) => BitConverter.ToInt32(f, o); int decls = BitConverter.ToUInt16(f, 12), stack = 0x44 + 136 * decls, v = I(16), ix = I(28); var junk = new byte[5000]; byte[][] eleven = [f[0x44..stack], f[stack..v], f[v..ix], junk, junk, [], [], [], f[ix..(ix + I(52))], junk, junk]; var order = new[] { 0, 1, 2, 5, 8, 3, 6, 9, 4, 7, 10 }; var place = new (int At, int First, int Count, int Packed)[11]; foreach (int k in order) { Part(eleven[k]); place[k] = parts[^1]; }
                head = Bytes(w => { w.Write(0); w.Write(3); w.Write(f.Length); w.Write(0); w.Write(0); w.Write(I(0)); foreach (var e in eleven) w.Write(e.Length); foreach (var p in place) w.Write(p.Packed); foreach (var p in place) w.Write(p.At); foreach (var p in place) w.Write((ushort)p.First); foreach (var p in place) w.Write((ushort)p.Count); w.Write((ushort)decls); w.Write(BitConverter.ToUInt16(f, 14)); w.Write(3); foreach (ushort s in sizes) w.Write(s); });
            }
            else if (name.EndsWith(".tex"))
            {
                body.Write(f, 0, 80); var starts = new List<int>(); for (int i = 0; i < 13; i++) if (BitConverter.ToInt32(f, 28 + 4 * i) is > 0 and var o) starts.Add(o); starts.Add(f.Length); for (int i = 0; i + 1 < starts.Count; i++) Part(f[starts[i]..starts[i + 1]]);
                head = Bytes(w => { w.Write(0); w.Write(4); w.Write(f.Length); w.Write(0); w.Write(0); w.Write(parts.Count); for (int i = 0; i < parts.Count; i++) { var p = parts[i]; w.Write(p.At); w.Write(p.Packed); w.Write(starts[i + 1] - starts[i]); w.Write(p.First); w.Write(p.Count); } foreach (ushort s in sizes) w.Write(s); });
            }
            else { Part(f); head = Bytes(w => { w.Write(0); w.Write(2); w.Write(f.Length); w.Write(0); w.Write(0); w.Write(sizes.Count); int o = 0; for (int i = 0; i < sizes.Count; i++) { w.Write(o); w.Write(sizes[i]); w.Write((ushort)Math.Min(16000, f.Length - 16000 * i)); o += sizes[i]; } }); }
            while (head.Length % 128 != 0) head = [.. head, 0]; BitConverter.GetBytes(head.Length).CopyTo(head, 0); all.Write(head); all.Write(body.ToArray());
        }
        return all.ToArray();
    }
    /// <summary>A texture with all its levels, each of another colour, the largest so large that it takes several blocks.</summary>
    public static byte[] Levels(int side) => Bytes(w =>
    {
        int levels = System.Numerics.BitOperations.Log2((uint)side) + 1; int Size(int l) { int n = Math.Max(1, (side >> l) + 3 >> 2); return n * n * 8; } w.Write(0x800000); w.Write(0x3420); foreach (int v in new[] { side, side, 1, levels }) w.Write((ushort)v); w.Write(new byte[12]); int o = 80; for (int i = 0; i < 13; i++) { w.Write(i < levels ? o : 0); if (i < levels) o += Size(i); }
        for (int l = 0; l < levels; l++) for (int i = 0; i < Size(l) / 8; i++) { w.Write((ushort)(l * 1111 + 3)); w.Write((ushort)(l * 1111 + 3)); w.Write(0); }
    });
    static byte[] Name(string s, int n) { var b = new byte[n]; Encoding.ASCII.GetBytes(s, b); return b; }
    static byte[] Bytes(Action<BinaryWriter> f) { var m = new MemoryStream(); using var w = new BinaryWriter(m); f(w); w.Flush(); return m.ToArray(); }
}
