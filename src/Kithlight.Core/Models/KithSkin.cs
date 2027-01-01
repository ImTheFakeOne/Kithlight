using System.IO.Compression; using System.Numerics; using System.Runtime.InteropServices; using System.Text;
namespace Kithlight.Core.Models;

/// <summary>What a surface is made of. The numbers are known to the shader (Render/SkinShaders.cs) and to the baked files: add at the end, never in between.</summary>
public enum Stuff : byte { Plain, Skin, WetSkin, ShortFur, LongFur, Feather, Chitin, Scale, Stone, Bark, Moss, Horn, Metal, Crystal, Cloth, Fungus, Ember, Leaf, Eye, Petal, Clay }

/// <summary>A corner of a sculpted body, exactly as the graphics card reads it (40 bytes). At rest, in yalms, feet at 0, facing +Z.</summary>
[StructLayout(LayoutKind.Sequential)]
public struct SkinVertex
{
    public Vector3 P; /// <summary>Which way it faces; W is a little more or less gloss. On an eye W is how far to the side of the pupil it lies.</summary>
    public Short4 N; /// <summary>Which way the hair lies; W is how long it is: its square is 1 for a quarter of a yalm. On an eye W is how far above the pupil it lies.</summary>
    public uint T; /// <summary>Colour as on screen; the last byte is how much it glows.</summary>
    public uint C; /// <summary>Two stuffs, how much of the second, and how open to the sky it is.</summary>
    public uint M; public uint J, W;
}
[StructLayout(LayoutKind.Sequential)]
public struct Short4
{
    public short X, Y, Z, W; public Short4(Vector3 v, float w) { X = S(v.X); Y = S(v.Y); Z = S(v.Z); W = S(w); } static short S(float f) => (short)MathF.Round(Math.Clamp(f, -1, 1) * 32767); public readonly Vector3 V => new Vector3(X, Y, Z) / 32767f; public readonly float A => W / 32767f;
}
public sealed class SkinLevel { public SkinVertex[] V = []; public ushort[] I = []; }

/// <summary>A body in one piece that bends at its joints, in three levels of detail: near, walking distance, far.</summary>
public sealed class KithSkin
{
    public required SkinLevel[] Levels; /// <summary>A ball round everything that hangs on a joint, at rest: middle and radius. Radius 0 where nothing does.</summary>
    public Vector4[] Balls = [];
    public static uint Pack(Vector4 c) { c = Vector4.Clamp(c, Vector4.Zero, Vector4.One) * 255; return (uint)MathF.Round(c.X) | (uint)MathF.Round(c.Y) << 8 | (uint)MathF.Round(c.Z) << 16 | (uint)MathF.Round(c.W) << 24; }
    public static uint PackS(Vector3 v, float w) { static uint S(float f) => (uint)(byte)(sbyte)MathF.Round(Math.Clamp(f, -1, 1) * 127); return S(v.X) | S(v.Y) << 8 | S(v.Z) << 16 | S(w) << 24; }
    public static Vector4 Unpack(uint c) => new Vector4(c & 255, c >> 8 & 255, c >> 16 & 255, c >> 24) / 255f;
    public static Vector4 UnpackS(uint c) => new Vector4((sbyte)c, (sbyte)(c >> 8), (sbyte)(c >> 16), (sbyte)(c >> 24)) / 127f;
    /// <summary>Where the joints carry a corner.</summary>
    public static void Bend(in SkinVertex v, ReadOnlySpan<Matrix4x4> m, out Vector3 p, out Vector3 n)
    {
        p = n = default; var r = v.N.V; for (int i = 0; i < 32; i += 8) { float w = (v.W >> i & 255) / 255f; if (w <= 0) continue; ref readonly var q = ref m[(int)(v.J >> i & 255)]; p += Vector3.Transform(v.P, q) * w; n += Vector3.TransformNormal(r, q) * w; }
        float l = n.Length(); n = l > 1e-9f ? n / l : Vector3.UnitY;
    }

    // --- The file: one for each kith, baked by tests/Bake from the sculpts in src/Kithlight.Sculpt ---
    /// <summary>Raise it whenever what is written changes: an older file is then refused, and its kith looks as it did before it was sculpted until it is baked again.</summary>
    public const int Version = 3; const int Magic = 0x4854494B; // "KITH"
    public static byte[] Write(KithMesh m)
    {
        var s = m.Skin ?? throw new ArgumentException("Nothing sculpted"); using var ms = new MemoryStream(); using var w = new BinaryWriter(ms, Encoding.UTF8); w.Write(m.Height); w.Write(m.Hover); w.Write(m.Face); w.Write((byte)m.Parts.Length);
        // Movements go by name, so that their order may change without baking everything again.
        for (int i = 0; i < m.Parts.Length; i++) { ref var p = ref m.Parts[i]; w.Write(m.Names.Length > i ? m.Names[i] : ""); w.Write((sbyte)p.Parent); w.Write(p.Pivot.X); w.Write(p.Pivot.Y); w.Write(p.Pivot.Z); w.Write(p.Anim.ToString()); w.Write(p.Amp); w.Write(p.Phase); w.Write(p.Axis.X); w.Write(p.Axis.Y); w.Write(p.Axis.Z); }
        foreach (var b in s.Balls) { w.Write(b.X); w.Write(b.Y); w.Write(b.Z); w.Write(b.W); } w.Write((byte)s.Levels.Length);
        foreach (var l in s.Levels)
        {
            var lo = new Vector3(1e9f); var hi = -lo; foreach (ref var v in l.V.AsSpan()) { lo = Vector3.Min(lo, v.P); hi = Vector3.Max(hi, v.P); } var size = Vector3.Max(hi - lo, new(1e-6f)); w.Write(l.V.Length); w.Write(l.I.Length); foreach (var q in new[] { lo, size }) { w.Write(q.X); w.Write(q.Y); w.Write(q.Z); }
            // Like goes beside like, and only what changes from one corner to the next is written: that is what packs well.
            int n = l.V.Length; for (int k = 0; k < 3; k++) { var a = new ushort[n]; for (int i = 0; i < n; i++) a[i] = (ushort)MathF.Round((l.V[i].P[k] - lo[k]) / size[k] * 8191); Deltas(w, a); }
            // Directions are folded flat onto a square, so that two numbers say what three did.
            { var x = new ushort[n]; var y = new ushort[n]; for (int i = 0; i < n; i++) { var q = Flat(l.V[i].N.V) * 511; x[i] = (ushort)MathF.Round(q.X); y[i] = (ushort)MathF.Round(q.Y); } Deltas(w, x); Deltas(w, y); var e = new byte[3][]; for (int k = 0; k < 3; k++) { e[k] = new byte[n]; for (int i = 0; i < n; i++) { var t = UnpackS(l.V[i].T); var q = Flat(new(t.X, t.Y, t.Z)) * 47; e[k][i] = k == 0 ? (byte)MathF.Round(q.X) : k == 1 ? (byte)MathF.Round(q.Y) : (byte)(l.V[i].N.W >> 8); } Steps(w, e[k]); } }
            // Nobody sees the last bits of these.
            foreach (var get in new Func<SkinVertex, uint>[] { v => v.T >> 24, v => v.C & 0xFEFEFEFE, v => v.M & 0xF8FFFFFF, v => v.J, v => Coarse(v.W) }) for (int b = 0; b < 32; b += 8) { var x = new byte[n]; for (int i = 0; i < n; i++) x[i] = (byte)(get(l.V[i]) >> b); Steps(w, x); }
            // Corners are numbered in the order they are first used, so most of these are small.
            var d = new ushort[l.I.Length]; int top = 0; for (int i = 0; i < d.Length; i++) { d[i] = (ushort)(top - l.I[i]); if (l.I[i] == top) top++; } for (int b = 0; b < 16; b += 8) foreach (var x in d) w.Write((byte)(x >> b));
        }
        w.Flush(); using var o = new MemoryStream(); o.Write(BitConverter.GetBytes(Magic)); o.Write(BitConverter.GetBytes(Version)); o.Write(BitConverter.GetBytes((int)ms.Length)); using (var z = new BrotliStream(o, CompressionLevel.SmallestSize, true)) { ms.Position = 0; ms.CopyTo(z); } return o.ToArray();
    }
    /// <summary>Weights in steps of an eighth of a hand, still adding up to 255.</summary>
    static uint Coarse(uint w) { uint o = 0, sum = 0; for (int i = 8; i < 32; i += 8) { uint q = ((w >> i & 255) + 4) / 9 * 9; q = Math.Min(q, 255 - sum); o |= q << i; sum += q; } return o | 255 - sum; }
    static void Steps(BinaryWriter w, byte[] a) { byte was = 0; foreach (var x in a) { w.Write((byte)(x - was)); was = x; } }
    static Vector2 Flat(Vector3 v) { v /= MathF.Max(MathF.Abs(v.X) + MathF.Abs(v.Y) + MathF.Abs(v.Z), 1e-6f); var q = new Vector2(v.X, v.Z); if (v.Y < 0) q = new((1 - MathF.Abs(v.Z)) * (v.X < 0 ? -1 : 1), (1 - MathF.Abs(v.X)) * (v.Z < 0 ? -1 : 1)); return q * .5f + new Vector2(.5f); }
    static Vector3 Unfold(float x, float z) { x = x * 2 - 1; z = z * 2 - 1; float y = 1 - MathF.Abs(x) - MathF.Abs(z); if (y < 0) (x, z) = ((1 - MathF.Abs(z)) * (x < 0 ? -1 : 1), (1 - MathF.Abs(x)) * (z < 0 ? -1 : 1)); return Vector3.Normalize(new(x, y, z)); }
    static void Deltas(BinaryWriter w, ushort[] a) { var d = new ushort[a.Length]; ushort was = 0; for (int i = 0; i < a.Length; i++) { short q = (short)(a[i] - was); d[i] = (ushort)(q << 1 ^ q >> 15); was = a[i]; } for (int b = 0; b < 16; b += 8) foreach (var x in d) w.Write((byte)(x >> b)); }
    /// <summary>Reads what Write wrote. A few milliseconds: not for the game's own thread, KithModels sees to that.</summary>
    public static KithMesh Read(byte[] file)
    {
        if (file.Length < 12 || BitConverter.ToInt32(file) != Magic) throw new InvalidDataException("not a kith, or baked before files had a version"); if (BitConverter.ToInt32(file, 4) is var v0 && v0 != Version) throw new InvalidDataException($"baked as version {v0}, this is version {Version}"); int big = BitConverter.ToInt32(file, 8); if (big is < 16 or > 64 << 20) throw new InvalidDataException("its file is damaged"); var raw = new byte[big]; using (var z = new BrotliStream(new MemoryStream(file, 12, file.Length - 12), CompressionMode.Decompress)) z.ReadExactly(raw);
        using var ms = new MemoryStream(raw); using var r = new BinaryReader(ms, Encoding.UTF8); Vector3 V3() => new(r.ReadSingle(), r.ReadSingle(), r.ReadSingle()); float height = r.ReadSingle(), hover = r.ReadSingle(), face = r.ReadSingle(); int np = r.ReadByte(); if (np == 0) throw new InvalidDataException("its file is damaged"); var parts = new Part[np]; var names = new string[np];
        for (int i = 0; i < np; i++) { names[i] = r.ReadString(); parts[i].Parent = r.ReadSByte(); parts[i].Pivot = V3(); parts[i].Anim = Enum.TryParse<Anim>(r.ReadString(), out var a) ? a : Anim.None; parts[i].Amp = r.ReadSingle(); parts[i].Phase = r.ReadSingle(); parts[i].Axis = V3(); if (i == 0 ? parts[i].Parent != -1 : parts[i].Parent < 0 || parts[i].Parent >= i) throw new InvalidDataException($"joint {i} hangs on {parts[i].Parent}"); if (!float.IsFinite(parts[i].Pivot.LengthSquared() + parts[i].Axis.LengthSquared() + parts[i].Amp + parts[i].Phase)) throw new InvalidDataException($"joint {i} is nowhere"); }
        if (!(height > 0 && height < 1000) || !float.IsFinite(hover + face)) throw new InvalidDataException("its size is damaged"); var balls = new Vector4[np]; for (int i = 0; i < np; i++) balls[i] = new(V3(), r.ReadSingle()); var levels = new SkinLevel[r.ReadByte()]; if (levels.Length == 0) throw new InvalidDataException("its file is damaged");
        for (int q = 0; q < levels.Length; q++)
        {
            int n = r.ReadInt32(), ni = r.ReadInt32(); if (n is < 3 or > 65535 || ni < 3 || ni % 3 != 0 || ni > raw.Length) throw new InvalidDataException("its file is damaged"); var lo = V3(); var size = V3(); var v = new SkinVertex[n]; int at = (int)ms.Position; ushort[] Und() { var a = new ushort[n]; ushort was = 0; for (int i = 0; i < n; i++) { int x = raw[at + i] | raw[at + n + i] << 8; was = a[i] = (ushort)(was + (short)(x >> 1 ^ -(x & 1))); } at += n * 2; return a; }
            byte[] Run() { var a = new byte[n]; byte was = 0; for (int i = 0; i < n; i++) a[i] = was += raw[at + i]; at += n; return a; }
            var px = Und(); var py = Und(); var pz = Und(); var nx = Und(); var ny = Und(); var tx = Run(); var ty = Run(); var nw = Run(); for (int i = 0; i < n; i++) { v[i].P = lo + new Vector3(px[i], py[i], pz[i]) / 8191f * size; v[i].N = new Short4(Unfold(nx[i] / 511f, ny[i] / 511f), (sbyte)nw[i] / 127f); }
            uint[] Four() { var a = new uint[n]; for (int b = 0; b < 32; b += 8) { byte was = 0; for (int i = 0; i < n; i++) { was += raw[at + i]; a[i] |= (uint)was << b; } at += n; } return a; } var t = Four(); var c = Four(); var m = Four(); var j = Four(); var w = Four(); for (int i = 0; i < n; i++) { v[i].T = PackS(Unfold(tx[i] / 47f, ty[i] / 47f), (sbyte)t[i] / 127f); v[i].C = c[i]; v[i].M = m[i]; v[i].J = j[i]; v[i].W = w[i]; }
            var ix = new ushort[ni]; int top = 0; for (int i = 0; i < ni; i++) { ushort d = (ushort)(raw[at + i] | raw[at + ni + i] << 8); ix[i] = (ushort)(top - d); if (d == 0) top++; if (ix[i] >= n) throw new InvalidDataException("A kith's file is damaged"); } ms.Position = at + ni * 2; levels[q] = new SkinLevel { V = v, I = ix };
            foreach (ref var x in v.AsSpan()) for (int b = 0; b < 32; b += 8) if ((x.J >> b & 255) >= np) throw new InvalidDataException("A kith's file is damaged");
        }
        return Of(levels, balls, parts, names, height, hover, face);
    }
    /// <summary>One level as corners that hang on one joint each, for whoever only knows stiff parts.</summary>
    public static Vtx[] Stiff(SkinLevel l)
    {
        var v = new Vtx[l.V.Length];
        for (int i = 0; i < v.Length; i++) { ref var s = ref l.V[i]; var c = Unpack(s.C); int k = 0; for (int j = 1; j < 4; j++) if ((s.W >> j * 8 & 255) > (s.W >> k * 8 & 255)) k = j; v[i] = new Vtx { P = s.P, N = s.N.V, C = new Vector3(c.X, c.Y, c.Z) * (.55f + .45f * (s.M >> 24) / 255f), Glow = c.W, Part = (int)(s.J >> k * 8 & 255) }; }
        return v;
    }
    /// <summary>Makes a model of it. What is measured (where the feet are, how wide it is, what its jaw reaches) is measured on the nearest level, which has all of it.</summary>
    public static KithMesh Of(SkinLevel[] levels, Vector4[] balls, Part[] parts, string[] names, float height, float hover, float face = 0)
    {
        return new KithMesh { V = Stiff(levels[0]), I = levels[0].I, Parts = parts, Names = names, Height = height, Hover = hover, Face = face, Skin = new KithSkin { Levels = levels, Balls = balls } };
    }
}
