using System.Diagnostics; using System.Numerics; using Kithlight.Core.Models; using Kithlight.Render; using TerraFX.Interop.DirectX;
/// <summary>Kith in one piece, as they stand in the world: close by, at walking distance and far away, by day, at dusk and at night.</summary>
static unsafe partial class Program
{
    static int[] Made => Enumerable.Range(1, 51).Where(i => KithModels.Get(i).Skin is not null).ToArray();
    static SceneLight Hour(Scene s, int hour) => hour switch { 1 => new() { SunDir = Vector3.Normalize(new(.9f, .42f, .3f)), SunColour = new(1, .72f, .48f), Ambient = new(.50f, .47f, .58f), FogColour = s.FogC, FogStart = 18, FogEnd = 88, FogMost = .8f }, _ => Frame(s).Light };
    static void Sculpts(WorldRenderer r)
    {
        Ok(r.Skins is not null, $"sculpted kith can be drawn here {r.SkinTrouble}"); if (r.Skins is null) return; var made = Made; Console.WriteLine($"Sculpted so far: {string.Join(' ', made)}"); if (made.Length == 0) return; var sw = Stopwatch.StartNew();
        // Stand-ins for a fuller field while few are made
        int Who(int i) => made[i % made.Length];
        void Shoot(string name, Scene s, int hour, Vector3 eye, Vector3 at, float fov, Action<WorldFrame> fill, int zoom = 1, int w = W, int h = H) { var shot = new Shot(s, eye, at, w, h, fov: fov); var f = Frame(s); f.Light = Hour(s, hour); fill(f); var pic = shot.Picture(); var z = shot.Depth(); bool ok = Paint(r, shot, pic, z, 1, f); Ok(ok && r.Problem is null && r.Skins is not null, $"{name}: {r.Shown} kith, {r.Skins?.Triangles} triangles {r.Problem}{r.SkinTrouble}"); Save(name + ".png", rig.Read(pic), w, zoom); Free((nint)pic, (nint)z); }
        foreach (int id in made.Take(12)) { var m = KithModels.Get(id); float tall = m.Height + m.Hover, far = tall * 2.1f + .5f; foreach (var (s, hour, tag) in new[] { (day, 0, "day"), (day, 1, "dusk"), (night, 0, "night") }) { if (tag != "day" && id != made[0] && id % 7 != 1) continue; Shoot($"kith_{id:000}_{tag}", s, hour, new(-1 + far * .25f, tall * .95f, 2 + far), new(-1, tall * .46f, 2), .55f, f => Add(f, s, id, -1, 2, .75f)); } }
        Shoot("kith_walk", day, 0, new(1.6f, 2.5f, 8.6f), new(.7f, .75f, -1.2f), .78f, f => { for (int i = 0; i < 14; i++) Add(f, day, Who(i), -5.5f + i % 7 * 1.8f, 1.5f - i / 7 * 4.5f, .5f + i, walk: i % 3 == 0 ? 2 : 0); });
        Shoot("kith_far", day, 0, new(1.6f, 3.5f, 12), new(.7f, 1, -14), .6f, f => { for (int i = 0; i < 30; i++) Add(f, day, Who(i), -9 + i % 10 * 2.2f, -4 - i / 10 * 9, i); });
        {   // The same kith just before and just after a change of level has to look the same.
            int id = Who(0); var m = KithModels.Get(id);
            foreach (float size in new[] { 230f, 68 }) { Vector4[] One(float k) { var shot = new Shot(day, new(1, 1.4f, 9), new(1, m.Height * .5f, 2), 320, 320, ss: 1, fov: 2 * MathF.Atan(m.Height * 2.2f / 2 / 7)); var f = Frame(day); f.Light.FogMost = 0; Add(f, day, id, 1, 2, .7f, shadow: false); r.Skins!.Detail = k; var pic = shot.Picture(); rig.Draw(r, pic, null, default, true, shot.Cam.VP, shot.Cam.Eye, f); var px = rig.Read(pic); Free((nint)pic); r.Skins.Detail = 1; return px; } float mid = size / 145; var a = One(mid * .8f); var b = One(mid * 1.25f); double sum = 0; int n = 0; for (int i = 0; i < a.Length; i++) { float q = Vector4.Distance(a[i], b[i]); if (a[i] == b[i]) continue; n++; sum += q; } Ok(sum / Math.Max(n, 1) < .09, $"level change at {size} pixels: {n} pixels differ by {sum / Math.Max(n, 1):F3} on average"); }
        }
        {   // Half behind a wall, nothing shows through. In front of it, half faded looks like half of it.
            var shot = new Shot(day, new(1, 1.5f, 6), new(1, 1.1f, -4), ss: 1); var z = shot.Depth(); var pic = shot.Picture(); var before = rig.Bytes(pic, out _); var f = Frame(day); for (int i = 0; i < 3; i++) Add(f, day, Who(i), .2f + i * .9f, -6.5f, shadow: false); Paint(r, shot, pic, z, 1, f); int n = Changed(before, rig.Bytes(pic, out _)); Ok(n == 0, $"three sculpted kith right behind a wall change {n} pixels"); Free((nint)pic, (nint)z);
        }
        Console.WriteLine($"Sculpted pictures in {sw.ElapsedMilliseconds} ms");
    }
    static void SculptSpeed(WorldRenderer r)
    {
        var made = Made; if (made.Length == 0 || r.Skins is null) return; var shot = new Shot(day, new(1.6f, 3.5f, 12), new(.7f, 1, -14), ss: 1); var z = shot.Depth(); var pic = shot.Picture(); var f = Frame(day); for (int i = 0; i < 64; i++) Add(f, day, made[i % made.Length], -9 + i % 8 * 2.3f, 6 - i / 8 * 5f, i); r.Ready(f); double cpu = 0; for (int i = 0; i < 30; i++) { var t = Stopwatch.GetTimestamp(); rig.Draw(r, pic, z, shot.Size(1), true, shot.Cam.VP, shot.Cam.Eye, f); if (i >= 10) cpu += Stopwatch.GetElapsedTime(t).TotalMilliseconds; } rig.Read(pic); Console.WriteLine($"64 sculpted kith at mixed distances: {r.Skins.Triangles} triangles, {cpu / 20:F2} ms of processor time a frame to hand them over (software drawing may hide in that)"); Free((nint)pic, (nint)z);
    }
}
