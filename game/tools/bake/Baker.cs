using System.Text.Json; using System.Text.Json.Nodes;
namespace Bake;
record Move(string Name, int Frames, float Fps, bool Loop, Func<int, string>? Who = null, string? Motion = null);
/// <summary>Draws every frame of a sheet, trims all to one size around the foot, and notes it down for the atlas.</summary>
static class Baker
{
    public static readonly SortedDictionary<string, JsonObject> Atlas = new(StringComparer.Ordinal);
    public static readonly Move[] Kith = [new("idle", 4, 4, true), new("walk", 6, 9, true), new("attack", 4, 10, false), new("hurt", 2, 7, false), new("faint", 4, 7, false), new("sleep", 2, 1.2f, true)];
    public static readonly Move[] Folk = [new("idle", 4, 3.5f, true), new("walk", 6, 9, true), new("talk", 2, 5, true)];
    public static void Sheet(string art, string key, string file, string who, Move[] moves)
    {
        var shots = new List<(Rig G, Pose P, float Yaw, int Row, int Col)>(); int row = 0; var anims = new JsonObject();
        foreach (var m in moves) { for (int f = 0; f < 5; f++) for (int i = 0; i < m.Frames; i++) { var g = Cast.Get(m.Who?.Invoke(i) ?? who); shots.Add((g, Motion.At(g, m.Motion ?? m.Name, i, m.Frames), g.K.Yaw[f], row + f, i)); } anims[m.Name] = new JsonObject { ["row"] = row, ["frames"] = m.Frames, ["fps"] = m.Fps, ["loop"] = m.Loop }; row += 5; }
        int side = 0, up = 0, down = 0; foreach (var s in shots) { var (l, r, u, d) = Painter.Reach(s.G, s.P, s.Yaw); side = Math.Max(side, Math.Max(l, r)); up = Math.Max(up, u); down = Math.Max(down, d); }
        var pix = new Pix[shots.Count]; Parallel.For(0, shots.Count, new() { MaxDegreeOfParallelism = 2 }, i => pix[i] = Painter.Draw(shots[i].G, shots[i].P, shots[i].Yaw, side * 2, up + down, side, up));
        int half = 0, top = up + down, low = 0; foreach (var p in pix) { var (x0, y0, x1, y1) = p.Ink(); if (x1 < 0) continue; half = Math.Max(half, Math.Max(side - x0, x1 + 1 - side)); top = Math.Min(top, y0); low = Math.Max(low, y1 + 1); }
        int w = half * 2, h = low - top, cols = moves.Max(m => m.Frames); var sheet = new Pix(w * cols, h * row); for (int i = 0; i < pix.Length; i++) sheet.Blit(pix[i].Cut(side - half, top, w, h), shots[i].Col * w, shots[i].Row * h);
        sheet.Save(Path.Combine(art, file)); Atlas[key] = new JsonObject { ["image"] = "art/" + file, ["w"] = w, ["h"] = h, ["foot"] = new JsonArray(half, up - top), ["faces"] = 5, ["anims"] = anims };
    }
    static (float X, float Y) Where(Rig g, Pose p, float yaw, System.Numerics.Vector3 c, int part, float px) { var q = System.Numerics.Vector3.Transform(System.Numerics.Vector3.Transform(c, p.M[part]), p.Root * System.Numerics.Matrix4x4.CreateRotationY(yaw * MathF.PI / 180)); return (q.X * px, -(q.Y * g.K.Up - q.Z * g.K.Lean) * px); }
    /// <summary>A still, size by size. face 0 shows all of it; nearer 1 it closes in on the eyes, which should then be `eye` pixels wide.</summary>
    public static Pix Still(string who, int size, int margin, float yaw, float eye, float most, bool detail)
    {
        var g = Cast.Get(who); var p = Motion.At(g, "idle", 0, 4); var (l, r, u, d) = Painter.Reach(g, p, yaw, 100); float L = l - 2, R = r - 2, U = u - 3, D = d - 2, fit = 100 * (size - margin * 2 - 2) / MathF.Max(L + R, U + D), px = fit; if (eye > 0 && g.Eyes.Count > 0) px = MathF.Max(fit, MathF.Min(fit * most, eye / (2 * g.Eyes.Max(e => e.R))));
        float cx = (R - L) / 2 * px / 100, cy = (D - U) / 2 * px / 100; if (px > fit * 1.02f && g.Eyes.Count > 0) { var at = g.Eyes.Select(e => Where(g, p, yaw, e.C, e.Part, px)).ToArray(); float t = MathF.Min(1, (px / fit - 1) / .7f), ex = at.Average(a => a.X), ey = at.Average(a => a.Y); cx += (ex - cx) * t; cy += (ey - cy) * t; float hw = size / 2f - margin - 1, x0 = -L * px / 100, x1 = R * px / 100, y0 = -U * px / 100, y1 = D * px / 100; if (x1 - x0 > 2 * hw) cx = Math.Clamp(cx, x0 + hw, x1 - hw); else cx = (x0 + x1) / 2; if (y1 - y0 > 2 * hw) cy = Math.Clamp(cy, y0 + hw, y1 - hw); else cy = (y0 + y1) / 2; }
        const int pad = 40; return Painter.Draw(g, p, yaw, size + pad * 2, size + pad * 2, pad + size / 2 - (int)MathF.Round(cx), pad + size / 2 - (int)MathF.Round(cy), 1, px, portrait: detail).Cut(pad, pad, size, size);
    }
    /// <summary>A thing fitted into a small square.</summary>
    public static Pix Small(Rig g, int size, float yaw) { var p = Motion.At(g, "idle", 0, 4); Array.Clear(p.Dy); var (l, r, u, d) = Painter.Reach(g, p, yaw, 100); float L = l - 2, R = r - 2, U = u - 3, D = d - 2, px = 100 * (size - 2.6f) / MathF.Max(L + R, U + D); return Painter.Draw(g, p, yaw, size, size, size / 2 - (int)MathF.Round((R - L) / 2 * px / 100), size / 2 - (int)MathF.Round((D - U) / 2 * px / 100), 1, px); }
    /// <summary>Head and shoulders of a person.</summary>
    public static Pix Bust(string who, float px, float yaw, float eyeY)
    {
        var g = Cast.Get(who); var p = Motion.At(g, "idle", 0, 4); var at = g.Eyes.Select(e => Where(g, p, yaw, e.C, e.Part, px)).ToArray(); const int pad = 60; return Painter.Draw(g, p, yaw, 64 + pad * 2, 64 + pad * 2, pad + 32 - (int)MathF.Round(at.Average(a => a.X) * .75f), pad + (int)eyeY - (int)MathF.Round(at.Average(a => a.Y)), 1, px, portrait: true).Cut(pad, pad, 64, 64);
    }
    public static JsonObject Entry(string file, int w, int h, int row, int frames = 1, int[]? foot = null, float fps = 1, bool loop = true) => new() { ["image"] = "art/" + file, ["w"] = w, ["h"] = h, ["foot"] = new JsonArray((foot ?? [w / 2, h])[0], (foot ?? [w / 2, h])[1]), ["faces"] = 1, ["anims"] = new JsonObject { ["idle"] = new JsonObject { ["row"] = row, ["frames"] = frames, ["fps"] = fps, ["loop"] = loop } } };
    public static void Write(string art)
    {
        var opt = new JsonSerializerOptions { WriteIndented = false }; var lines = Atlas.Select(e => $" {JsonSerializer.Serialize(e.Key)}: {e.Value.ToJsonString(opt)}"); File.WriteAllText(Path.Combine(art, "atlas.json"), "{\n" + string.Join(",\n", lines) + "\n}\n");
    }
}
