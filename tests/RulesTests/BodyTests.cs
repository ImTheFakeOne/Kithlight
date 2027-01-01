using System.Numerics; using Kithlight.Core; using Kithlight.Core.Models;
/// <summary>Every kith that ships as a file: it loads, it is sound, and it is as tall as its species.</summary>
static class BodyTests
{
    public static void Run(Action<string, bool, string> check)
    {
        var asm = typeof(KithModels).Assembly; var files = asm.GetManifestResourceNames().Where(n => n.StartsWith("kith.")).OrderBy(n => n).ToList(); var bad = new List<string>(); long size = 0; double slow = 0;
        foreach (var n in files)
        {
            int no = int.Parse(n[5..]); using var f = asm.GetManifestResourceStream(n)!; var b = new byte[f.Length]; f.ReadExactly(b); size += b.Length; KithMesh m; var t = System.Diagnostics.Stopwatch.GetTimestamp(); try { m = KithSkin.Read(b); } catch (Exception e) { bad.Add($"{no}: {e.Message}"); continue; } slow = Math.Max(slow, System.Diagnostics.Stopwatch.GetElapsedTime(t).TotalMilliseconds); var s = m.Skin!; if (KithModels.Get(no).Skin is null) bad.Add($"{no}: the game does not use it");
            if (s.Levels.Length != 3 || s.Balls.Length != m.Parts.Length || m.Parts.Length is 0 or > 250 || m.Parts[0].Parent != -1) bad.Add($"{no}: {s.Levels.Length} levels, {m.Parts.Length} joints"); for (int i = 1; i < m.Parts.Length; i++) if (m.Parts[i].Parent < 0 || m.Parts[i].Parent >= i) bad.Add($"{no}: joint {i} comes before what it hangs on");
            if (MathF.Abs(m.Height - GameData.GetSpecies(no).HeightYalms) > 1e-4f) bad.Add($"{no}: {m.Height} yalms tall");
            foreach (var l in s.Levels) { float lo = 1e9f, hi = -1e9f; bool odd = l.I.Length % 3 != 0 || l.V.Length == 0; foreach (var v in l.V) { lo = MathF.Min(lo, v.P.Y); hi = MathF.Max(hi, v.P.Y); odd |= !float.IsFinite(v.P.LengthSquared()) || v.P.Length() > m.Height * 6 || (v.W & 255) + (v.W >> 8 & 255) + (v.W >> 16 & 255) + (v.W >> 24) != 255 || MathF.Abs(v.N.V.Length() - 1) > .05f || (v.M & 127) > (uint)Enum.GetValues<Stuff>().Max(); } foreach (var i in l.I) odd |= i >= l.V.Length; if (odd) bad.Add($"{no}: a level of {l.I.Length / 3} triangles is broken"); if (l == s.Levels[0] && (MathF.Abs(hi - m.Height) > .03f * m.Height || m.Hover <= 0 && MathF.Abs(lo) > .03f * m.Height)) bad.Add($"{no}: reaches from {lo:0.00} to {hi:0.00}, should be 0 to {m.Height}"); }
            // Standing and walking, nothing may fly apart.
            var parts = new Matrix4x4[m.Parts.Length]; foreach (var p in new[] { new KithPose { Time = 1 }, new() { Time = 2, WalkSpeed = 4, Stride = 2 }, new() { Time = 3, Attack = .5f }, new() { Time = 4, Faint = 1 } }) { KithRenderer.Pose(m, p, Matrix4x4.Identity, parts); float far = 0; foreach (var v in s.Levels[2].V) { KithSkin.Bend(v, parts, out var q, out _); far = MathF.Max(far, float.IsFinite(q.LengthSquared()) ? q.Length() : 1e9f); } if (far > m.Height * 7) bad.Add($"{no}: flies apart when it moves ({far:0.0} yalms)"); }
        }
        foreach (var b in bad) Console.WriteLine("  " + b); check("sculpted kith load", bad.Count == 0, $"{files.Count} files, {size / 1024} KB, slowest {slow:0.0} ms"); check("sculpted kith fit", size < 8 << 20, $"{size / 1024} of 8192 KB");
        bool no2 = true; try { KithSkin.Read([1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13]); no2 = false; } catch (InvalidDataException) { } if (files.Count > 0) { using var f = asm.GetManifestResourceStream(files[0])!; var b = new byte[f.Length]; f.ReadExactly(b); b[4]++; try { KithSkin.Read(b); no2 = false; } catch (InvalidDataException) { } } check("old or foreign files are refused", no2, "");
    }
}
