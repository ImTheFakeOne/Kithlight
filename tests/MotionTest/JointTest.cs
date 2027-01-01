using System.Numerics; using Kithlight.Core.Models; using Kithlight.Render;
/// <summary>Bodies with joints, in play: no jumps, feet that stay where they stand, and film strips to look at.</summary>
static class JointTest
{
    public static float SpeedOf(string name) => name switch { "ox" => 5, "hound" => 5.5f, "snake" => 1.8f, "beetle" or "spider" => 2, "hopper" => 3, _ => 3.5f };
    /// <summary>Plays one puppet and hands over every frame.</summary>
    public static Motion Run(KithMesh m, int fps, float until, float speed, Action<float, Matrix4x4[], Matrix4x4, Motion, Doings> each, float seed = 3.3f)
    {
        Puppets.now = Puppets.spin = 0; var b = new Motion(); b.Wear(m); var rig = Rig.Of_(m); var d = new Doings { Scale = 1 }; var at = new Matrix4x4[m.Parts.Length]; float dt = 1f / fps; for (int i = 0; i * dt < until; i++)
        {
            float t = i * dt; Puppets.Play(m, t, dt, ref d, speed); b.Step(rig, d, dt, seed); var w = Matrix4x4.CreateRotationY(d.Yaw) * Matrix4x4.CreateTranslation(d.At); KithRenderer.Pose(m, new KithPose { Time = 1800 + t, Seed = seed, WalkSpeed = Puppets.now, Attack = d.Attack, Hurt = d.Hurt, Faint = d.Faint, Body = b }, w, at); each(t, at, w, b, d);
        } return b;
    }
    public static void Smooth(Action<string, bool, string> check)
    {
        foreach (var (name, m) in Puppets.All)
        {
            var rig = Rig.Of_(m); string said = ""; bool ok = true; float[] turns = new float[3], ways = new float[3]; int k = 0; float slip = 0, off = 0; foreach (int fps in new[] { 30, 60, 144 })
            {
                var g = new Gauge(); var f = new WorldFrame(); var stood = new Vector3?[rig.Legs.Length]; Run(m, fps, 37, SpeedOf(name), (t, at, w, b, d) =>
                {
                    f.Clear(); at.CopyTo(f.Rent(at.Length, out int from)); f.Kith.Add(new KithDraw { Mesh = m, PartsAt = from }); foreach (var q in at) if (!float.IsFinite(q.M11 + q.M22 + q.M41 + q.M42 + q.M43)) ok = false; g.Take(f, 1f / fps, $"{t:0.00}");
                    // A foot that bears weight: where the posed mesh has its sole, against where it was a frame ago, and against where it should be
                    for (int i = 0; i < rig.Legs.Length; i++) { ref var l = ref rig.Legs[i]; if (l.Foot < 0) continue; bool on = b.FootAt(i).Stands && d.Attack == 0 && d.Hurt == 0 && d.Faint == 0 && !d.Asleep && b.Feet1(i) < .02f; var toe = Vector3.Transform(l.Sole, at[l.Foot]); if (on && stood[i] is { } was) { slip = MathF.Max(slip, Vector2.Distance(new(was.X, was.Z), new(toe.X, toe.Z)) * fps); off = MathF.Max(off, MathF.Abs(toe.Y)); } stood[i] = on ? toe : null; }
                }); turns[k] = g.Turn; ways[k++] = g.Way; said += $"\n       {fps}: {g}"; ok &= g.Same == 0 && g.Turn < 55 && g.Way < 20;
            }
            ok &= turns[2] < turns[1] * 1.5f + 3 && ways[2] < ways[1] * 1.5f + 1.5f; check($"{name} moves without a jump", ok, said); if (rig.Legs.Length > 0) check($"{name}'s feet stay where they stand", slip < .6f && off < .05f * m.Height, $"at most {slip:0.00} yalms a second of sliding at up to {SpeedOf(name)}, {off:0.000} off the ground");
        }
    }
    static Matrix4x4[] Lying(KithMesh m) { var at = new Matrix4x4[m.Parts.Length]; Run(m, 60, 17, 0, (t, now, w, b, d) => now.CopyTo(at)); return at; }
    /// <summary>Every kith that has been sculpted: does its mouth reach the grass, does it lie on the ground and not in it, does it move smoothly.</summary>
    public static void Sculpts(Action<string, bool, string> check)
    {
        foreach (int no in Environment.GetEnvironmentVariable("KITH") is { Length: > 0 } some ? some.Split(',').Select(int.Parse) : Enumerable.Range(1, Kithlight.Core.GameData.AllSpecies.Count))
        {
            var m = KithModels.Get(no); if (m.Skin is null) continue; long t0 = System.Diagnostics.Stopwatch.GetTimestamp(); var rig = Rig.Of_(m); double took = System.Diagnostics.Stopwatch.GetElapsedTime(t0).TotalMilliseconds; t0 = System.Diagnostics.Stopwatch.GetTimestamp(); Kithlight.Game.Body.Of(m); if (Environment.GetEnvironmentVariable("TOOK") is not null) Console.WriteLine($"  {no}: {m.V.Length} corners, its rig {took:0.0} ms, its size {System.Diagnostics.Stopwatch.GetElapsedTime(t0).TotalMilliseconds:0.0} ms"); string name = Kithlight.Core.GameData.GetSpecies(no).Name; var g = new Gauge(); var f = new WorldFrame(); float mouth = 9, slept = 9, lay = 9, sunk = 0, high = 0; int jaw = rig.Jaw(m); string deep = ""; float speed = rig.Snake ? 1.6f : m.Hover > 0 ? 3 : MathF.Min(5, 2.2f * MathF.Sqrt(9.8f * MathF.Max(.1f, rig.Length)));
            Run(m, 60, 37, speed, (t, at, w, b, d) =>
            {
                f.Clear(); at.CopyTo(f.Rent(at.Length, out int from)); f.Kith.Add(new KithDraw { Mesh = m, PartsAt = from }); g.Take(f, 1 / 60f, $"{t:0.00}"); int fr = (int)MathF.Round(t * 60); bool graze = t is > 28 and < 29, sleep = t is > 23 and < 24, faint = t is > 16 and < 17; if (!graze && !sleep && !faint || fr % 15 != 0) return;
                float low = 9, trunk = 9, lip = 9; foreach (var v in m.V) { float y = Vector3.Transform(v.P, at[v.Part]).Y; low = MathF.Min(low, y); if (y < sunk) { sunk = y; deep = $"{m.Parts[v.Part].Anim} of {v.Part}, {(faint ? "faint" : sleep ? "asleep" : "grazing")}"; } var a = m.Parts[v.Part].Anim; if (v.Part == 0 || a is Anim.Spine or Anim.Chest or Anim.Coil) trunk = MathF.Min(trunk, y); if (v.Part == jaw) lip = MathF.Min(lip, y); } if (trunk > 8) trunk = low; if (graze) mouth = MathF.Min(mouth, lip); if (sleep) { slept = MathF.Min(slept, trunk); } if (faint) lay = MathF.Min(lay, trunk); sunk = MathF.Min(sunk, low);
            });
            if (Environment.GetEnvironmentVariable("DEEP") == $"{no}") { var q = Lying(m); for (int z = -15; z < 15; z++) { float y0 = 9; string by = ""; foreach (var v in m.V) { var w = Vector3.Transform(v.P, q[v.Part]); if ((int)MathF.Floor((w.Z - q[0].M43) / m.Height * 10) == z && w.Y < y0) { y0 = w.Y; by = $"{m.Parts[v.Part].Anim} of {v.Part}"; } } if (y0 < 9) Console.WriteLine($"  z {z / 10f:0.0}: {y0 / m.Height:0.000} {by}"); } }
            float h = m.Height; check($"{no} {name}", g.Turn < 75 && g.Same == 0 && (mouth < .18f * h /* grass is that tall */ || m.Hover > 0 || rig.Bedding == 1 || rig.Bedding == 2 && rig.Bow > .6f || rig.Crawls || rig.Ringed /* its chin comes to rest on itself */) && slept < .1f * h && lay < .12f * h && sunk > (m.Hover > 0 ? -.3f : -.2f) * h, $"mouth {mouth / h * 100:0}% of its height off the ground when grazing, belly {slept / h * 100:0}% asleep and {lay / h * 100:0}% fallen, deepest {sunk / h * 100:0}% ({deep}), sleeps {(new[] { "on its belly", "curled", "hunched", "sitting" })[rig.Bedding]}{(rig.Hops ? ", hops" : "")}; {g}");
        }
    }
    public static void Look(string name, float a, float b, int fps)
    {
        var m = int.TryParse(name, out int no) ? KithModels.Get(no) : Puppets.All.First(q => q.Name == name).M; var rig = Rig.Of_(m); Quaternion[] was = new Quaternion[4]; Run(m, fps, b, Environment.GetEnvironmentVariable("SPEED") is { } sp ? float.Parse(sp) : SpeedOf(name), (t, at, w, mo, d) => { string s = $"{t:0.000} c{mo.At.Cycle:0.00} d{mo.At.Duty:0.00}"; for (int i = 0; i < 4 && i < rig.Legs.Length; i++) { var q = Quaternion.CreateFromRotationMatrix(at[rig.Legs[i].Knee]); float v = 2 * MathF.Acos(Math.Clamp(MathF.Abs(Quaternion.Dot(q, was[i])), 0, 1)) * fps; was[i] = q; var h = Vector3.Transform(rig.Legs[i].H, at[rig.Legs[i].Hip]); var f = Vector3.Transform(rig.Legs[i].A, at[rig.Legs[i].Foot]); s += $" | {(mo.FootAt(i).Stands ? "_" : "^")} {v,5:0.0} {Vector3.Distance(h, f) / (rig.Legs[i].La + rig.Legs[i].Lb):0.00} {f.Y:0.00}"; } if (t > a) Console.WriteLine(s); });
    }
    public static void Strips(string dir)
    {
        foreach (var (name, m) in Puppets.All)
        {
            (string, float, float)[] rows = [("walk", 1.8f, .9f), ("run", 4.8f, .5f), ("turn", 6.9f, .7f), ("attack", 11, .6f), ("hurt", 12.45f, .6f), ("faint", 14, .75f), ("sleep", 19, 3.2f), ("graze", 26, 1.6f), ("fly", 31, 2)]; const int N = 9, C = 190, SS = 2; int cs = C * SS; var r = new Raster(N * cs, rows.Length * cs); r.Fill((x, y) => { float t = y % cs / (float)cs; return t < .5f ? new(.70f, .78f, .84f) : new Vector3(.52f, .58f, .44f); }); var fr = new MeshFrame(); var done = new HashSet<int>();
            Run(m, 60, 36, SpeedOf(name), (t, at, w, b, d) =>
            {
                for (int y = 0; y < rows.Length; y++) for (int x = 0; x < N; x++) if (!done.Contains(y * N + x) && t >= rows[y].Item2 + x * rows[y].Item3 / (N - 1))
                {
                    done.Add(y * N + x); float h = m.Height + .2f; var side = Vector3.TransformNormal(Vector3.Normalize(new(1, .3f, .35f)), Matrix4x4.CreateRotationY(d.Yaw)); var look = d.At + new Vector3(0, h * .45f, 0); var v = new RenderView { CameraPos = look + side * h * 2.6f, Origin = new(x * cs, y * cs), Size = new(cs, cs) }; v.ViewProj = Matrix4x4.CreateLookAt(v.CameraPos, look, Vector3.UnitY) * Matrix4x4.CreatePerspectiveFieldOfView(.72f, 1, .1f, 100); Vector2 P(Vector3 p) { var q = Vector4.Transform(new Vector4(p, 1), v.ViewProj); return v.Origin + new Vector2(.5f * (q.X / q.W + 1), .5f * (1 - q.Y / q.W)) * v.Size; }
                    var clip = new Vector4(v.Origin.X, v.Origin.Y, v.Origin.X + cs, v.Origin.Y + cs); for (int i = -6; i < 7; i++) for (int j = -6; j < 7; j++) { float e = h * .4f; var o = new Vector3((MathF.Floor(d.At.X / e) + i) * e, 0, (MathF.Floor(d.At.Z / e) + j) * e); if (((int)MathF.Round(o.X / e) + (int)MathF.Round(o.Z / e)) % 2 != 0) continue; if (new[] { o, o + new Vector3(e, 0, 0), o + new Vector3(e, 0, e), o + new Vector3(0, 0, e) }.Any(q => Vector4.Transform(new Vector4(q, 1), v.ViewProj).W < .3f)) continue; uint col = 0xFF6A8A74; var a0 = P(o); var a1 = P(o + new Vector3(e, 0, 0)); var a2 = P(o + new Vector3(e, 0, e)); var a3 = P(o + new Vector3(0, 0, e)); r.Tri(a0, a1, a2, col, col, col, clip: clip); r.Tri(a0, a2, a3, col, col, col, clip: clip); }
                    var st = new RenderStyle { LightDir = new(.5f, 1, .3f), LightColor = new(1, .96f, .88f), Ambient = new(.55f, .57f, .65f), Alpha = 1 }; if (KithRenderer.Build(m, new KithPose { Time = 1800 + t, Seed = 3.3f, Attack = d.Attack, Hurt = d.Hurt, Faint = d.Faint, Body = b }, w, v, st, fr)) for (int k = 0; k < fr.IndexCount; k += 3) { int a = fr.Indices[k], q = fr.Indices[k + 1], c = fr.Indices[k + 2]; r.Tri(fr.Pos[a], fr.Pos[q], fr.Pos[c], fr.Color[a], fr.Color[q], fr.Color[c], clip: clip); }
                }
            }); r.Save(Path.Combine(dir, $"motion_{name}.png"), SS);
        }
    }
}
