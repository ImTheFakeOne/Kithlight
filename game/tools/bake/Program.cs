using System.Numerics; using Bake; using Kithlight.Core; using Kithlight.Core.Models;
var here = AppContext.BaseDirectory; var game = here; while (!File.Exists(Path.Combine(game, "art", "palette.json"))) game = Path.GetDirectoryName(game)!; var art = Path.Combine(game, "art"); Pal.Load(Path.Combine(art, "palette.json"));
Swaps.Prepare(); var cmd = args.FirstOrDefault() ?? "all";
if (cmd == "look")
{
    // look <out.png> <ids...>: five faces standing, and three moments of each other movement
    var outp = args[1]; var ids = args[2..]; var rows = new List<Pix>(); foreach (var id in ids) { var g = Cast.Get(id); (string, int, int, float)[] shots = [.. g.K.Yaw.Select(y => ("idle", 0, 4, y)), ("walk", 1, 6, 0f), ("walk", 4, 6, 0f), ("walk", 1, 6, 84f), ("walk", 4, 6, 84f), ("attack", 0, 4, 42f), ("attack", 1, 4, 42f), ("hurt", 0, 2, 0f), ("faint", 3, 4, 0f)]; int c = Math.Max(48, (int)(g.Height * g.K.Px * 1.6f)); var row = new Pix(c * shots.Length, c + 8); for (int i = 0; i < shots.Length; i++) row.Blit(Painter.Draw(g, Motion.At(g, shots[i].Item1, shots[i].Item2, shots[i].Item3), shots[i].Item4, c, c + 8, c / 2, c - 6), i * c, 0); rows.Add(row); }
    var all = new Pix(rows.Max(r => r.W), rows.Sum(r => r.H)); int yy = 0; foreach (var r in rows) { all.Blit(r, 0, yy); yy += r.H; } all.Save(outp); return;
}

if (cmd == "poster")
{
    // poster <out.png> <width> <row height> <id:anim:frame/frames:yaw or / for a new row>...: things standing side by side
    int w = int.Parse(args[2]), rh = int.Parse(args[3]); var rows = string.Join(' ', args[4..]).Split('/', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries); var p = new Pix(w, rh * rows.Length + 6);
    for (int r = 0; r < rows.Length; r++) { var items = rows[r].Split(' ', StringSplitOptions.RemoveEmptyEntries); for (int i = 0; i < items.Length; i++) { var q = items[i].Split(':'); var g = Cast.Get(q[0]); string a = q.Length > 1 ? q[1] : "idle"; int f = q.Length > 2 ? int.Parse(q[2]) : 0, n = a is "walk" or "run" ? 6 : a == "hurt" ? 2 : 4; p.Blit(Painter.Draw(g, Motion.At(g, a, f, n), q.Length > 3 ? float.Parse(q[3]) : 0, 160, 140, 80, 110), (int)((i + .5f) * w / items.Length) - 80, (r + 1) * rh - 110); } }
    p.Save(args[1]); return;
}
