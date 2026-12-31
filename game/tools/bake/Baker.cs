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
    public static void Write(string art)
    {
        var opt = new JsonSerializerOptions { WriteIndented = false }; var lines = Atlas.Select(e => $" {JsonSerializer.Serialize(e.Key)}: {e.Value.ToJsonString(opt)}"); File.WriteAllText(Path.Combine(art, "atlas.json"), "{\n" + string.Join(",\n", lines) + "\n}\n");
    }
}
