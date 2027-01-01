using System.Diagnostics; using System.Runtime.CompilerServices; using Kithlight.Core; using Kithlight.Core.Models; using Kithlight.Sculpting;
// Turns sculpts into the files that ship: dotnet run -c Release -- 2 8      (without numbers: all there are)
static string Here([CallerFilePath] string f = "") => Path.GetDirectoryName(f)!; var dir = Path.GetFullPath(Path.Combine(Here(), "../../src/Kithlight.Core/Models/Kith")); Directory.CreateDirectory(dir); var nos = args.Where(a => int.TryParse(a, out _)).Select(int.Parse).ToList(); if (nos.Count == 0) nos = Workshop.All.ToList(); int bad = 0;
static string Like(KithSkin s) { var (a, b) = Outline.Of(s.Levels[0], s.Levels[1], 230); var (c, d) = Outline.Of(s.Levels[0], s.Levels[2], 54); return $"outline differs {a:P0} ({b:P1} gone) and {c:P0} ({d:P1} gone)"; }
foreach (int no in nos)
{
    var sw = Stopwatch.StartNew(); try
    {
        var b = Workshop.Make(no, Care.Fine); var m = Sculpt.Ship(b); var file = KithSkin.Write(m); var rd = Stopwatch.StartNew(); var back = KithSkin.Read(file); var ms = rd.Elapsed.TotalMilliseconds; if (back.Skin!.Levels.Length != 3 || back.Parts.Length != m.Parts.Length || MathF.Abs(back.Height - GameData.GetSpecies(no).HeightYalms) > 1e-4f) throw new InvalidOperationException("What was written reads back differently"); File.WriteAllBytes(Path.Combine(dir, $"{no:000}.kith"), file);
        Console.WriteLine($"{no:000} {GameData.GetSpecies(no).Name}: {string.Join(" / ", m.Skin!.Levels.Select(l => l.I.Length / 3))} triangles, {m.Parts.Length} joints, {file.Length / 1024} KB, {Like(m.Skin!)}, read in {ms:0.0} ms, made in {sw.ElapsedMilliseconds} ms");
    }
    catch (Exception e) { bad++; Console.WriteLine($"{no:000} FAILED: {e.Message}"); }
}
Console.WriteLine($"{Directory.GetFiles(dir, "*.kith").Sum(f => new FileInfo(f).Length) / 1024} KB in all"); return bad;
