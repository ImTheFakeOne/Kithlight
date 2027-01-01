using System.Diagnostics; using System.Numerics; using Kithlight.Core; using Kithlight.Core.Models;
/// <summary>Film strips of sculpted kith, moved by the real rules and drawn with the real shader. dotnet run -c Release -- strip 14 21 [rows=walk,run] [view=side|quarter|front] [level=1] [n=10] [cell=200] [out=folder]</summary>
static class Strip
{
    static readonly (string Name, float From, float Long)[] scenes = [("idle", 37, 7), ("walk", 1.8f, .9f), ("run", 4.8f, .55f), ("turn", 6.9f, .9f), ("attack", 11, .56f), ("hurt", 12.47f, .55f), ("faint", 14, .9f), ("sleep", 19, 4), ("graze", 26, 1.9f), ("fly", 31, 1.2f)];
    public static float SpeedOf(KithMesh m) { var r = Rig.Of_(m); return r.Snake ? 1.6f : m.Hover > 0 ? 3 : r.Ranks >= 3 ? 2 : r.Legs.Length == 0 ? 1.5f : 2.4f * MathF.Sqrt(9.8f * r.Length) * (r.Ranks == 2 ? 1 : .7f); }
    public static void Run(string[] a)
    {
        string Arg(string k, string d) => a.FirstOrDefault(x => x.StartsWith(k + "="))?[(k.Length + 1)..] ?? d; string dir = Arg("out", "../out"); Directory.CreateDirectory(dir); var want = Arg("rows", "").Split(',', StringSplitOptions.RemoveEmptyEntries); int level = int.Parse(Arg("level", "1")), N = int.Parse(Arg("n", "10")), C = int.Parse(Arg("cell", "200")); string view = Arg("view", "side"); float yaw = view switch { "quarter" => 42, "front" => 8, "back" => 150, "high" => 60, _ => 90 };
        foreach (int no in a.Where(x => int.TryParse(x, out _)).Select(int.Parse))
        {
            var sw = Stopwatch.StartNew(); var m = KithModels.Get(no); if (m.Skin is not { } skin) { Console.WriteLine($"{no}: no sculpt; {string.Join(" ", KithModels.Troubles)}"); continue; } var l = skin.Levels[Math.Min(level, skin.Levels.Length - 1)]; var raw = new Kithlight.Sculpting.RawLevel { V = l.V, I = Array.ConvertAll(l.I, i => (int)i) }; var rig = Rig.Of_(m); bool wings = m.Parts.Any(p => p.Anim == Anim.WingA);
            var rows = scenes.Where(s => want.Length == 0 ? s.Name != "fly" || wings && m.Hover <= 0 : want.Contains(s.Name)).ToArray(); var r = new Raster(N * C, rows.Length * C); var lo = new Vector3(1e9f); var hi = -lo; foreach (var v in l.V) { lo = Vector3.Min(lo, v.P); hi = Vector3.Max(hi, v.P); } float side = MathF.Max(-lo.X, hi.X), span = MathF.Max(hi.Y * 1.1f, MathF.Max(-lo.Z, hi.Z) * 1.9f + side * .2f); if (yaw < 80) span = MathF.Max(span, side * 1.6f);
            var mid = new Vector3(0, span * .36f, 0); const float fov = .42f; float far = span * .60f / MathF.Tan(fov / 2); var eye = mid + new Vector3(0, MathF.Sin(view == "high" ? .7f : .22f), MathF.Cos(view == "high" ? .7f : .22f)) * far * float.Parse(Arg("far", "1"), System.Globalization.CultureInfo.InvariantCulture); var b = new Motion(); b.Wear(m); var d = new Doings { Scale = 1 }; var done = new HashSet<int>(); Puppets.now = Puppets.spin = 0; const float dt = 1 / 60f; var parts = new Matrix4x4[m.Parts.Length]; float seed = float.Parse(Arg("seed", "3.3"), System.Globalization.CultureInfo.InvariantCulture);
            for (int i = 0; i * dt < 45; i++)
            {
                float t = i * dt; Puppets.Play(m, t, dt, ref d, SpeedOf(m)); b.Step(rig, d, dt, seed); for (int y = 0; y < rows.Length; y++) for (int x = 0; x < N; x++) if (!done.Contains(y * N + x) && t >= rows[y].From + x * rows[y].Long / (N - 1))
                {
                    done.Add(y * N + x); var pose = new KithPose { Time = t, Seed = seed, WalkSpeed = Puppets.now, Attack = d.Attack, Hurt = d.Hurt, Faint = d.Faint, Body = b }; var world = Matrix4x4.CreateRotationY(d.Yaw) * Matrix4x4.CreateTranslation(d.At); KithRenderer.Pose(m, pose, world, parts); bool wide = rows[y].Name is "attack" or "faint"; Matrix4x4.Invert(Matrix4x4.CreateRotationY(d.Yaw) * Matrix4x4.CreateTranslation(d.At with { Y = d.Flying && m.Hover <= 0 ? d.At.Y * .8f : 0 }), out var back); back *= Matrix4x4.CreateRotationY(yaw * MathF.PI / 180); for (int p = 0; p < parts.Length; p++) parts[p] *= back;
                    var see = mid; var stand = mid + (eye - mid) * (wide ? 1.3f : 1); int skull = Array.FindIndex(m.Parts, q => q.Anim is Anim.Skull); if (view == "face" && skull >= 0)
                    {   // Close by, a little to one side of wherever the head looks
                        var ball = skin.Balls.Length > skull ? skin.Balls[skull] : new(m.Parts[skull].Pivot, m.Height * .2f); see = Vector3.Transform(new Vector3(ball.X, ball.Y, ball.Z), parts[skull]); var way = Vector3.Normalize(Vector3.TransformNormal(Vector3.Normalize(new(.75f, .1f, .66f)), parts[skull])); stand = see + way * ball.W * 1.25f / MathF.Tan(fov / 2); stand.Y = MathF.Max(stand.Y, .03f); }
                    var px = Look.Shoot(raw, m, pose, 0, Look.Day, C, C, stand, see, fov, 2, level == 0 ? 10 : 4, true, parts); for (int q = 0; q < px.Length; q++) r.Px[(y * C + q / C) * r.W + x * C + q % C] = px[q];
                }
            }
            r.Save(Path.Combine(dir, $"strip_{no:000}_{view}.png")); Console.WriteLine($"{no} {GameData.GetSpecies(no).Name}: {m.Parts.Length} joints, {rig.Legs.Length} legs, {string.Join(",", rows.Select(q => q.Name))}; {sw.ElapsedMilliseconds} ms");
        }
    }
}
