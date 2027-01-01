using System.Diagnostics; using System.Numerics; using Kithlight.Core; using Kithlight.Core.Models; using Kithlight.Game; using Kithlight.Render;
static class P
{
    static double Ms(long t) => Stopwatch.GetElapsedTime(t).TotalMilliseconds;
    static int Main(string[] a)
    {
        string what = a.Length > 0 ? a[0] : "all"; if (what is "all" or "load") Load(); if (what is "all" or "fuzz") Fuzz(); if (what is "all" or "top") Top(); if (what is "all" or "fps") Fps(); if (what is "all" or "thick") Thick(); if (what == "zones") Play.Zones(); if (what == "fields") Play.Fields(); if (what == "plates") Play.Plates(); if (what == "save") foreach (var f in a[1..]) Play.Old(f); if (what == "lods") Lods.Run(); if (what == "long") Play.Long(); if (what == "old") Play.Old(); return 0;
    }
    static void Load()
    {
        // What one species costs the thread that first meets it. Read directly (not through the cache), then the rig, then Body and the hair list.
        var asm = typeof(KithModels).Assembly; double read = 0, rigs = 0, body = 0, hair = 0, worstR = 0, worstG = 0, worstH = 0; long bytes = 0; int n = 0; var old = new List<string>(); var w = Stopwatch.GetTimestamp();
        foreach (var s in GameData.AllSpecies)
        {
            using var f = asm.GetManifestResourceStream($"kith.{s.No:000}"); if (f is null) { old.Add($"{s.No} {s.Name}"); continue; } var b = new byte[f.Length]; f.ReadExactly(b);
            var t = Stopwatch.GetTimestamp(); var m = KithSkin.Read(b); double r = Ms(t); t = Stopwatch.GetTimestamp(); Rig.Of_(m); double g = Ms(t); t = Stopwatch.GetTimestamp(); Body.Of(m); double bo = Ms(t); t = Stopwatch.GetTimestamp(); int h = Hair(m.Skin!); double ha = Ms(t);
            foreach (var l in m.Skin!.Levels) bytes += l.V.Length * 40L + l.I.Length * 2; bytes += h * 2; read += r; rigs += g; body += bo; hair += ha; n++; if (n > 2) { worstR = Math.Max(worstR, r); worstG = Math.Max(worstG, g); worstH = Math.Max(worstH, ha); }
            Console.WriteLine($"{s.No,3} {s.Name,-14} parts {m.Parts.Length,3} levels {string.Join("/", m.Skin.Levels.Select(l => $"{l.V.Length}v{l.I.Length / 3}t"))} hair {h / 3}t  read {r:0.0} rig {g:0.0} body {bo:0.0} hair {ha:0.0} ms  height {m.Height:0.00} hover {m.Hover:0.00}");
        }
        Console.WriteLine($"{n} sculpted; not: {string.Join(", ", old)}\nmean read {read / n:0.0} (worst {worstR:0.0}), rig {rigs / n:0.0} (worst {worstG:0.0}), body {body / n:0.0}, hair list {hair / n:0.0} (worst {worstH:0.0}) ms; on the card {bytes / 1e6:0.0} MB in all");
    }
    static int Hair(KithSkin m)
    {
        var v = m.Levels[0].V; var ix = m.Levels[0].I; var hair = new List<ushort>(); static bool Furry(uint a) => (a & 127) is (uint)Stuff.ShortFur or (uint)Stuff.LongFur; for (int t = 0; t < ix.Length; t += 3) { ref var q = ref v[ix[t]]; if ((q.M & 128) != 0 || (q.M & 127) == (uint)Stuff.Eye || !Furry(q.M) && !Furry(q.M >> 8)) continue; float most = 0; for (int j = 0; j < 3; j++) { float w = KithSkin.UnpackS(v[ix[t + j]].T).W; most = MathF.Max(most, w * w * .25f); } if (most < .0015f) continue; hair.Add(ix[t]); hair.Add(ix[t + 1]); hair.Add(ix[t + 2]); } return hair.Count;
    }
    static void Fuzz()
    {
        // A .kith with one byte changed or its end cut off: refused, or still sound enough to be posed and painted?
        var asm = typeof(KithModels).Assembly; var rnd = new Random(5); int refused = 0, fine = 0, harm = 0; var why = new Dictionary<string, int>(); var odd = new List<string>();
        foreach (int id in new[] { 2, 9, 23 })
        {
            using var f = asm.GetManifestResourceStream($"kith.{id:000}")!; var b = new byte[f.Length]; f.ReadExactly(b);
            // Also damage behind the packing: unpack, change, pack again (a bad bake).
            for (int i = 0; i < 60; i++)
            {
                var c = (byte[])b.Clone(); string how; if (i % 3 == 0) { c = c[..rnd.Next(1, c.Length)]; how = "cut"; } else if (i % 3 == 1) { c[rnd.Next(c.Length)] ^= (byte)(1 << rnd.Next(8)); how = "bit"; } else { var raw = Unpack(c); int at = i < 30 ? rnd.Next(1500) : rnd.Next(raw.Length); raw[at] = (byte)rnd.Next(256); c = Pack(raw); how = $"raw@{at}"; }
                KithMesh m; try { m = KithSkin.Read(c); } catch (Exception e) { refused++; string k = e.GetType().Name; why[k] = why.GetValueOrDefault(k) + 1; continue; }
                try { var into = new Matrix4x4[m.Parts.Length]; var mo = new Motion(); mo.Wear(m); mo.Step(Rig.Of_(m), new Doings { Scale = 1 }, .016f, 1); KithRenderer.Pose(m, new KithPose { Time = 1, Body = mo }, Matrix4x4.Identity, into); Hair(m.Skin!); bool ok = into.All(x => float.IsFinite(x.M11 + x.M22 + x.M33 + x.M41 + x.M42 + x.M43)) && m.Skin!.Levels.All(l => l.V.Length > 0 && l.I.Length > 0 && l.I.Length % 3 == 0) && float.IsFinite(m.Height) && m.Height is > 0 and < 50; if (ok) fine++; else { harm++; odd.Add($"{id} {how}: accepted but unsound"); } }
                catch (Exception e) { harm++; odd.Add($"{id} {how}: {e.GetType().Name} on use, at {e.StackTrace?.Split('\n')[0].Trim()}"); }
            }
        }
        Console.WriteLine($"fuzz: {refused} refused ({string.Join(", ", why.Select(x => x.Key + " " + x.Value))}), {fine} accepted and sound, {harm} accepted and harmful"); foreach (var o in odd.Take(12)) Console.WriteLine("  " + o);
    }
    static byte[] Unpack(byte[] f) { var raw = new byte[BitConverter.ToInt32(f, 8)]; using var z = new System.IO.Compression.BrotliStream(new MemoryStream(f, 12, f.Length - 12), System.IO.Compression.CompressionMode.Decompress); z.ReadExactly(raw); return raw; }
    static byte[] Pack(byte[] raw) { using var o = new MemoryStream(); o.Write(BitConverter.GetBytes(0x4854494B)); o.Write(BitConverter.GetBytes(KithSkin.Version)); o.Write(BitConverter.GetBytes(raw.Length)); using (var z = new System.IO.Compression.BrotliStream(o, System.IO.Compression.CompressionLevel.Fastest, true)) z.Write(raw); return o.ToArray(); }

    static void Top()
    {
        // Names and plates hang at Height + Hover. Where is the top really, and where the lowest point, standing easy?
        foreach (var s in GameData.AllSpecies)
        {
            var m = KithModels.Get(s.No); var b = Body.Of(m); float top = m.Height + m.Hover, gap = top - b.High; string note = gap > .25f * m.Height ? "  <-- floats high" : gap < -.05f * m.Height ? "  <-- inside it" : ""; if (m.Hover <= 0 && MathF.Abs(b.Low) > .06f * m.Height) note += "  <-- feet off"; if (MathF.Abs(m.Height - s.HeightYalms) > .03f * s.HeightYalms) note += $"  <-- species height {s.HeightYalms:0.00}";
            Console.WriteLine($"{s.No,3} {s.Name,-14}{(m.Skin is null ? " (old)" : "      ")} H {m.Height:0.00} hover {m.Hover:0.00} label {top:0.00} body {b.Low:0.00}..{b.High:0.00} side {b.Side:0.00} front {b.Front:0.00} back {b.Back:0.00}{note}");
        }
    }
    static void Fps()
    {
        // The same walk, turn, blow and sleep at several rates and with uneven frames; the fastest any part of anybody moves against its own body, and NaNs. Also late in a long evening.
        var bad = new List<string>(); foreach (var s in GameData.AllSpecies)
        {
            var m = KithModels.Get(s.No); var rig = Rig.Of_(m); if (!rig.Jointed) continue; var line = new List<string>(); double slow = 0; foreach (var (name, rate) in new[] { ("20", 20f), ("30", 30), ("60", 60), ("144", 144), ("240", 240), ("uneven", -1) })
            {
                var mo = new Motion(); mo.Wear(m); var d = new Doings { Scale = 1 }; var at = new Matrix4x4[m.Parts.Length]; var was = new Matrix4x4[m.Parts.Length]; var rnd = new Random(s.No); float t = 0, worst = 0, when = 0; bool nan = false, any = false; var inv = Matrix4x4.Identity;
                while (t < 16) { float dt = rate > 0 ? 1 / rate : rnd.Next(12) == 0 ? .12f : .004f + .03f * rnd.NextSingle(); t += dt; float v = t is > 2 and < 9 ? 3 : 0, turn = t is > 4 and < 6 ? 2 : 0; d.Yaw += turn * dt; d.At += new Vector3(MathF.Sin(d.Yaw), 0, MathF.Cos(d.Yaw)) * v * dt; d.Attack = t is > 10 and < 11 ? t - 10 : 0; d.Asleep = t > 13; mo.Step(rig, d, dt, 3.3f); var w = Matrix4x4.CreateRotationY(d.Yaw) * Matrix4x4.CreateTranslation(d.At); KithRenderer.Pose(m, new KithPose { Time = t, Seed = 3.3f, Attack = d.Attack, Body = mo, WalkSpeed = v }, w, at); Matrix4x4.Invert(w, out inv); for (int i = 0; i < at.Length; i++) { var l = at[i] * inv; if (!float.IsFinite(l.M11 + l.M22 + l.M41 + l.M42 + l.M43)) nan = true; if (any) { var piv = m.Parts[i].Pivot; float q = Vector3.Distance(Vector3.Transform(piv, l), Vector3.Transform(piv, was[i])) / dt / m.Height; if (q > worst) { worst = q; when = t; } } was[i] = l; } any = true; }
                line.Add($"{name}:{worst:0.0}@{when:0.0}{(nan ? " NaN!" : "")}"); if (nan) bad.Add($"{s.No} {name} NaN"); if (name == "60") slow = worst; if (rate > 60 && worst > slow * 2.2 + 3) bad.Add($"{s.No} {s.Name} jumps at {name}: {worst:0.0} heights a second at {when:0.00}s against {slow:0.0} at 60");
            }
            Console.WriteLine($"{s.No,3} {s.Name,-14} {string.Join("  ", line)}");
        }
        Console.WriteLine($"fps: {bad.Count} odd\n  " + string.Join("\n  ", bad));
    }
    static void Thick()
    {
        // More thickets in reach than the painter can keep (96)?
        int most = 0; string at = ""; foreach (var z in Zones.All) { var all = Thickets.In(z.Territory); foreach (var s in all) { int n = all.Count(o => MathF.Pow(o.Thicket.X - s.Thicket.X, 2) + MathF.Pow(o.Thicket.Z - s.Thicket.Z, 2) < 240 * 240 && o.Rank == 0); if (n > most) { most = n; at = $"{z.Name}"; } } } Console.WriteLine($"thickets of the first rank within 240 yalms of one another: {most} in {at}; the painter keeps {96}");
    }
}
