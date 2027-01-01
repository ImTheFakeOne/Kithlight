using System.Diagnostics; using System.Numerics; using Kithlight.Core; using Kithlight.Core.Models;
if (args is ["strip", ..]) { Strip.Run(args[1..]); return; } if (args is ["everybody", ..]) { Look.Everybody(args[1..]); return; }
if (args is ["look", ..]) { Look.Run(args[1..]); return; }
var outDir = args.Length > 0 ? args[0] : "../out"; const int C = 360, SS = 2;
void Sheet(string name, int cols, List<(int id, float yaw, KithPose pose, bool pris, bool elder)> items, bool scale = false)
{
    int rows = (items.Count + cols - 1) / cols, cs = C * SS; var r = new Raster(cols * cs, rows * cs); r.Fill((x, y) => { float t = (y % cs) / (float)cs; return t < .52f ? new Vector3(.62f, .76f, .84f) * (1.05f - t * .3f) : new Vector3(.40f, .53f, .30f) * (.8f + t * .3f); }); var fr = new MeshFrame();
    for (int i = 0; i < items.Count; i++)
    {
        var (id, yaw, pose, pris, el) = items[i]; var m = KithModels.Get(id); float h = m.Height + m.Hover; var cam = new Vector3(0, h * .85f + .25f, h * 1.95f + 1.0f); var look = new Vector3(0, h * .5f, 0);
        var v = new RenderView { CameraPos = cam, Origin = new(i % cols * cs, i / cols * cs), Size = new(cs, cs), ViewProj = Matrix4x4.CreateLookAt(cam, look, Vector3.UnitY) * Matrix4x4.CreatePerspectiveFieldOfView(.75f, 1, .1f, 100) };
        var st = new RenderStyle { LightDir = new(.5f, 1, .6f), LightColor = new(1.02f, .96f, .86f), Ambient = new(.56f, .58f, .68f), Alpha = 1, Prismatic = pris, Elder = el };
        // shadow
        for (int k = 0; k < 24; k++) { Vector2 P(float a, float q) { var w = Vector4.Transform(new Vector4(MathF.Sin(a) * h * .34f * q, 0, MathF.Cos(a) * h * .34f * q, 1), v.ViewProj); return v.Origin + new Vector2(.5f * (w.X / w.W + 1), .5f * (1 - w.Y / w.W)) * v.Size; } r.Tri(P(0, 0), P(k * MathF.Tau / 24, 1), P((k + 1) * MathF.Tau / 24, 1), 0x80101010, 0x10101010, 0x10101010); }
        if (KithRenderer.Build(m, pose, Matrix4x4.CreateRotationY(yaw), v, st, fr)) for (int k = 0; k < fr.IndexCount; k += 3) { int a = fr.Indices[k], b = fr.Indices[k + 1], c = fr.Indices[k + 2]; r.Tri(fr.Pos[a], fr.Pos[b], fr.Pos[c], fr.Color[a], fr.Color[b], fr.Color[c], clip: new(v.Origin.X, v.Origin.Y, v.Origin.X + cs, v.Origin.Y + cs)); }
    }
    r.Save(Path.Combine(outDir, name), SS);
}
var rest = new KithPose { Time = 1.1f };
// paint 2 8 15: how the interface shows them, in the talk window's size and in a list's.
if (args.Contains("paint"))
{
    outDir = args.FirstOrDefault(a => a.StartsWith("out="))?[4..] ?? "../out"; var ids = args.Where(a => int.TryParse(a, out _)).Select(int.Parse).ToList(); var sw = new Stopwatch(); var r = new Raster(ids.Count * 480 * SS, 480 * SS); r.Fill((_, _) => new Vector3(.12f, .13f, .20f)); var fr = new MeshFrame();
    for (int i = 0; i < ids.Count; i++) foreach (var (x, y, w, big) in new[] { (0, 0, 360, true), (370, 10, 96, false), (370, 130, 60, false) })
    {
        var m = KithModels.Get(ids[i]); float h = m.Height + m.Hover; var (cam, aim) = big ? KithModels.Sitting(m) : (new Vector3(0, h * .72f, h * 2.6f), new Vector3(0, h * .47f, 0)); var v = new RenderView { CameraPos = cam, Origin = new Vector2(i * 480 + x, y) * SS, Size = new(w * SS, w * SS), ViewProj = Matrix4x4.CreateLookAt(cam, aim, Vector3.UnitY) * Matrix4x4.CreatePerspectiveFieldOfView(.60f, 1, .05f, 100) };
        var st = new RenderStyle { LightDir = new(.5f, 1, .8f), LightColor = new(1.02f, .96f, .88f), Ambient = new(.60f, .60f, .70f), Alpha = 1 }; KithRenderer.Build(m, rest, Matrix4x4.CreateRotationY(.55f), v, st, fr); sw.Restart(); for (int q = 0; q < 20; q++) KithRenderer.Build(m, rest, Matrix4x4.CreateRotationY(.55f), v, st, fr); Console.WriteLine($"{ids[i]} at {w}: {sw.Elapsed.TotalMilliseconds / 20:0.00} ms, {fr.IndexCount / 3} triangles");
        for (int k = 0; k < fr.IndexCount; k += 3) { int a = fr.Indices[k], b = fr.Indices[k + 1], c = fr.Indices[k + 2]; r.Tri(fr.Pos[a], fr.Pos[b], fr.Pos[c], fr.Color[a], fr.Color[b], fr.Color[c], clip: new(v.Origin.X, v.Origin.Y, v.Origin.X + w * SS, v.Origin.Y + w * SS)); }
    }
    r.Save(Path.Combine(outDir, "paint.png"), SS); return;
}
// The people of the story beside Tallow and a rival, all at one scale: front, turned, side, back, as a 60 pixel shape, and in the talk window.
void People(string name, (float Yaw, float Time)[] rows, bool extras, int[]? who = null)
{
    var cast = who ?? new[] { 100, 112, 140, 141, 142, 143 };
    const int W = 300, H = 380; int hs = rows.Length * H; var r = new Raster(cast.Length * W * SS, (hs + (extras ? 110 + 260 : 0)) * SS); r.Fill((x, y) => y < hs * SS ? new Vector3(.62f, .74f, .80f) * (1.05f - y % (H * SS) / (float)(H * SS) * .25f) : y < (hs + 110) * SS ? new Vector3(.75f, .78f, .72f) : new Vector3(.12f, .13f, .20f)); var fr = new MeshFrame();
    void Draw(int id, float x, float y, float w, float h, Vector3 cam, Vector3 aim, float fov, float yaw, float time, bool flat)
    {
        var v = new RenderView { CameraPos = cam, Origin = new Vector2(x, y) * SS, Size = new Vector2(w, h) * SS, ViewProj = Matrix4x4.CreateLookAt(cam, aim, Vector3.UnitY) * Matrix4x4.CreatePerspectiveFieldOfView(fov, w / h, .05f, 100) };
        var st = new RenderStyle { LightDir = new(.5f, 1, .7f), LightColor = new(1.02f, .96f, .87f), Ambient = new(.58f, .59f, .69f), Alpha = 1, Flash = flat ? 1 : 0, FlashColor = new(.08f, .10f, .14f) }; if (!KithRenderer.Build(KithModels.Get(id), new KithPose { Time = time }, Matrix4x4.CreateRotationY(yaw), v, st, fr)) return;
        for (int k = 0; k < fr.IndexCount; k += 3) { int a = fr.Indices[k], b = fr.Indices[k + 1], c = fr.Indices[k + 2]; r.Tri(fr.Pos[a], fr.Pos[b], fr.Pos[c], fr.Color[a], fr.Color[b], fr.Color[c], clip: new(x * SS, y * SS, (x + w) * SS, (y + h) * SS)); }
    }
    for (int i = 0; i < cast.Length; i++)
    {
        for (int j = 0; j < rows.Length; j++) Draw(cast[i], i * W, j * H, W, H, new(0, 1.35f, 6.2f), new(0, .95f, 0), .37f, rows[j].Yaw, rows[j].Time, false); if (!extras) continue;
        for (int j = 0; j < 3; j++) Draw(cast[i], i * W + j * 100, hs + 20, 100, 70, new(0, 2.2f, 30), new(0, .95f, 0), 1.75f * 70 / 60 / 30, j * 1.57f + .3f, 1.1f, true); var (cam, aim) = KithModels.Sitting(KithModels.Get(cast[i])); Draw(cast[i], i * W + 62, hs + 132, 176, 206, cam, aim, .60f, .32f, 1.1f, false);
    }
    r.Save(Path.Combine(outDir, name), SS);
}
People("models_story.png", [(0, 0), (.6f, 0), (1.57f, 0), (3.14f, 0)], true);
People("models_story_habits.png", [(.5f, 1.25f), (.3f, 2.35f), (.5f, 4.4f), (-1.57f, .1f)], false);
People("models_lamp.png", [(0, 0), (.6f, 1), (1.57f, 2), (3.14f, 3), (4.7f, 4)], true, [100, 144, 145, 142]);
Console.WriteLine(string.Join(", ", Enumerable.Range(140, 6).Prepend(112).Prepend(100).Select(i => $"{i}: {KithModels.Get(i).V.Length}v {KithModels.Get(i).I.Length / 3}t {KithModels.Get(i).Height:0.00}y")));
if (args.Contains("story")) return;
Sheet("models_all.png", 6, Enumerable.Range(1, 24).Select(i => (i, .55f, rest, false, false)).ToList());
Sheet("models_new.png", 6, Enumerable.Range(25, 12).Select(i => (i, .55f, rest, false, false)).ToList());
Sheet("models_back.png", 6, Enumerable.Range(25, 12).Select(i => (i, 2.6f, rest, false, false)).ToList());
Sheet("models_far.png", 5, Enumerable.Range(37, 15).Select(i => (i, .55f, rest, false, false)).ToList());
Sheet("models_far_front.png", 5, Enumerable.Range(37, 15).Select(i => (i, 0f, rest, false, false)).ToList());
Sheet("models_far_back.png", 5, Enumerable.Range(37, 15).Select(i => (i, 2.6f, rest, false, false)).ToList());
Sheet("models_far_side.png", 5, Enumerable.Range(37, 15).Select(i => (i, -1.5f, rest, false, false)).ToList());
Sheet("models_far_moving.png", 5, Enumerable.Range(37, 15).Select(i => (i, .9f, new KithPose { Time = .3f, WalkSpeed = 4 }, i % 3 == 0, false)).ToList());
Sheet("models_cast.png", 6, new[] { 100, 111, 112, 117, 113, 118, 130, 131, 132, 133, 134, 116 }.Select(i => (i, .45f, rest, false, false)).ToList());
Sheet("models_variants.png", 6, new[] { 1, 5, 9, 11, 15, 17 }.Select(i => (i, .55f, rest, true, false)).Concat(Zones.Elders.Take(6).Select(e => (e.Species, .55f, rest, false, true))).ToList());
Sheet("models_anim.png", 6, new[] { 2, 8 }.SelectMany(i => new[] { new KithPose { Time = .2f, WalkSpeed = 4 }, new() { Time = .5f, WalkSpeed = 4 }, new() { Time = 1, Attack = .5f }, new() { Time = 1, Hurt = 1 }, new() { Time = 1, Faint = .5f }, new() { Time = 1, Faint = 1 } }.Select(p => (i, .8f, p, false, false))).ToList());
var f2 = new MeshFrame(); var vv = new RenderView { CameraPos = new(0, 2, 6), Size = new(1920, 1080), ViewProj = Matrix4x4.CreateLookAt(new(0, 2, 6), new(0, 1, 0), Vector3.UnitY) * Matrix4x4.CreatePerspectiveFieldOfView(.8f, 1.77f, .1f, 100) }; var s2 = new RenderStyle { LightDir = Vector3.One, LightColor = Vector3.One, Ambient = new(.5f), Alpha = 1 };
for (int pass = 0; pass < 2; pass++) { var sw = Stopwatch.StartNew(); long mem = GC.GetAllocatedBytesForCurrentThread(); for (int k = 0; k < 40; k++) for (int i = 1; i <= 24; i++) KithRenderer.Build(KithModels.Get(i), rest, Matrix4x4.Identity, vv, s2, f2); if (pass == 1) Console.WriteLine($"{sw.Elapsed.TotalMilliseconds / 960:0.000} ms per creature, {(GC.GetAllocatedBytesForCurrentThread() - mem) / 960} bytes"); }
Console.WriteLine(string.Join(", ", Enumerable.Range(1, GameData.AllSpecies.Count).Select(i => $"{GameData.GetSpecies(i).Name} {KithModels.Get(i).V.Length}v")));
