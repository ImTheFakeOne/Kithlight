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

if (cmd == "fine")
{
    // fine <out.png> <who>: five faces, then the walk from the side and the front, at double detail
    var g = Persons.Keeper(); const int w = 96, h = 124; var sheet = new Pix(w * 6, h * 3); var clk = System.Diagnostics.Stopwatch.StartNew(); Parallel.For(0, 17, new() { MaxDegreeOfParallelism = 2 }, i => { var (a, f, k, n) = i < 5 ? ("idle", i, 0, 4) : i < 11 ? ("walk", 2, i - 5, 6) : ("walk", 0, i - 11, 6); var p = Brush.Draw(g, g.Pose(a, k, n, f), f, w, h, w / 2, h - 12); lock (sheet) sheet.Blit(p, (i < 5 ? i : (i - 5) % 6) * w, (i < 5 ? 0 : i < 11 ? 1 : 2) * h); }); sheet.Save(args[1]); Console.WriteLine($"{g.P.Count} points, {clk.Elapsed.TotalSeconds:0.0}s"); return;
}
if (cmd == "trial")
{
    // The three trial people as real sheets, in art/trial with an atlas of their own
    var dir = Directory.CreateDirectory(Path.Combine(art, "trial")).FullName; Bake.Move[] moves = [new("idle", 4, 4, true), new("walk", 6, 9, true)]; var o = new System.Text.Json.Nodes.JsonObject(); const int w = 72, h = 80, fx = 36, fy = 70;
    foreach (var id in new[] { "keeper", "corin", "wenna" })
    {
        var g = Wardens.Get(id); var shots = moves.SelectMany((m, r) => Enumerable.Range(0, 5).SelectMany(f => Enumerable.Range(0, m.Frames).Select(i => (P: Hand.Draw(g, Stride.At(g, m.Name, i, m.Frames, f), f, w, h, fx, fy), Row: r * 5 + f, Col: i)))).ToArray();
        int half = 0, top = h, low = 0; foreach (var s in shots) { var (x0, y0, x1, y1) = s.P.Ink(); half = Math.Max(half, Math.Max(fx - x0, x1 + 1 - fx)); top = Math.Min(top, y0); low = Math.Max(low, y1 + 1); } int cw = half * 2, ch = low - top; var sheet = new Pix(cw * 6, ch * 10); foreach (var s in shots) sheet.Blit(s.P.Cut(fx - half, top, cw, ch), s.Col * cw, s.Row * ch); sheet.Save(Path.Combine(dir, $"rig-{id}.png"));
        var e = Baker.Entry($"trial/rig-{id}.png", cw, ch, 0, 4, [half, fy - top], 4); e["faces"] = 5; e["anims"]!["walk"] = new System.Text.Json.Nodes.JsonObject { ["row"] = 5, ["frames"] = 6, ["fps"] = 9, ["loop"] = true }; o[$"rig/{id}"] = e; Console.WriteLine($"{id} {cw}x{ch}, {sheet.P.Distinct().Count() - 1} colours, idle height {shots[0].P.Ink().Y1 - shots[0].P.Ink().Y0 + 1}");
    }
    File.WriteAllText(Path.Combine(dir, "rig.json"), o.ToJsonString()); return;
}
if (cmd == "hero")
{
    // hero <out.png>: the new people, five faces and one walk seen from the side and the front
    string[] who = args.Length > 2 ? args[2..] : ["keeper", "corin", "wenna"]; const int w = 64, h = 74; var sheet = new Pix(w * 11, h * who.Length); for (int r = 0; r < who.Length; r++) { var g = Wardens.Get(who[r]); for (int f = 0; f < 5; f++) sheet.Blit(Hand.Draw(g, Stride.At(g, "idle", 0, 4, f), f, w, h, w / 2, h - 7), f * w, r * h); for (int i = 0; i < 6; i++) sheet.Blit(Hand.Draw(g, Stride.At(g, "walk", i, 6, i < 3 ? 2 : 0), i < 3 ? 2 : 0, w, h, w / 2, h - 7), (5 + i) * w, r * h); }
    sheet.Save(args[1]); return;
}
// all [kith|folk|keeper|numbers...]: bake; the atlas keeps what is not baked again
var only = args.Skip(1).ToHashSet(); bool Do(string what) => only.Count == 0 || only.Contains(what); var clock = System.Diagnostics.Stopwatch.StartNew(); var file = Path.Combine(art, "atlas.json");
if (File.Exists(file)) foreach (var (k, v) in System.Text.Json.Nodes.JsonNode.Parse(File.ReadAllText(file))!.AsObject()) Baker.Atlas[k] = v!.AsObject().DeepClone().AsObject();
if (Do("kith")) { for (int n = 1; n <= GameData.AllSpecies.Count; n++) { if (only.Any(x => int.TryParse(x, out _)) && !only.Contains(n.ToString())) continue; Baker.Sheet(art, $"kith/{n}", $"kith-{n:000}.png", n.ToString(), Baker.Kith); } Console.WriteLine($"kith {clock.Elapsed.TotalSeconds:0}s"); }
if (Do("folk")) { foreach (var id in new[] { "tallow", "etta", "maud", "pace", "hodge" }.Concat(People.Town.Keys)) Baker.Sheet(art, "folk/" + id, $"folk-{id}.png", id, id == "dot" ? [.. Baker.Folk, new("run", 6, 12, true)] : Baker.Folk);
    Baker.Sheet(art, "folk/cat", "folk-cat.png", "cat", [new("idle", 4, 2.5f, true, _ => "cat.sit"), new("walk", 6, 9, true), new("sleep", 4, 1.5f, true, _ => "cat.sleep", "idle"), new("stand", 4, 3, true, null, "idle")]); Baker.Sheet(art, "folk/dog", "folk-dog.png", "dog", [new("idle", 4, 5, true), new("walk", 6, 9, true), new("run", 6, 13, true)]); Console.WriteLine($"folk {clock.Elapsed.TotalSeconds:0}s"); }
if (Do("keeper")) { for (int b = 0; b < 2; b++) foreach (var hair in People.HairStyles) { string id = $"keeper.{b}.{hair}"; Baker.Sheet(art, $"keeper/{b}-{hair}", $"keeper-{b}-{hair}.png", id, [new("idle", 4, 3.5f, true), new("walk", 6, 10, true), new("run", 6, 13, true), new("hold", 4, 4, true, _ => id + ".hold"), new("throw", 4, 9, false, i => id + ".throw" + i), new("sit", 4, 3, true, _ => id + ".sit"), new("talk", 2, 5, true)]); } Baker.Atlas["folk/keeper"] = Baker.Atlas["keeper/0-tousled"].DeepClone().AsObject(); Console.WriteLine($"keeper {clock.Elapsed.TotalSeconds:0}s"); }
if (Do("faces"))
{
    int count = GameData.AllSpecies.Count; Pix big = new(64, 64 * count), small = new(24, 24 * count); for (int n = 1; n <= count; n++) { big.Blit(Baker.Still(n.ToString(), 64, 1, 30, 9, 1.9f, true), 0, (n - 1) * 64); small.Blit(Baker.Still(n.ToString(), 24, 0, 30, 3.2f, 1.45f, false), 0, (n - 1) * 24); Baker.Atlas[$"portrait/kith-{n}"] = Baker.Entry("portraits-kith.png", 64, 64, n - 1); Baker.Atlas[$"icon/kith-{n}"] = Baker.Entry("icons-kith.png", 24, 24, n - 1); }
    big.Save(Path.Combine(art, "portraits-kith.png")); small.Save(Path.Combine(art, "icons-kith.png"));
    string[] moods = ["plain", "glad", "sad", "cross"]; var who = new[] { "tallow", "etta", "maud", "pace", "hodge" }.Concat(People.Town.Keys).Concat(["cat", "dog"]).ToArray(); var folk = new Pix(256, 64 * who.Length);
    void Moods(Pix to, string id, string from, int row, string file, float px, float eyeY) { for (int m = 0; m < 4; m++) to.Blit(Baker.Bust(from + "!" + moods[m], px, 16, eyeY), m * 64, row * 64); var e = Baker.Entry(file, 64, 64, row, 4); e["moods"] = new System.Text.Json.Nodes.JsonObject { ["plain"] = 0, ["glad"] = 1, ["sad"] = 2, ["cross"] = 3 }; Baker.Atlas["portrait/" + id] = e; }
    for (int i = 0; i < who.Length; i++) { string w = who[i]; Moods(folk, w, w == "cat" ? "cat.sit" : w, i, "portraits-folk.png", w == "tallow" ? 62 : w is "cat" or "dog" ? 88 : w == "hodge" ? 56 : i < 5 ? 68 : 62, w == "tallow" ? 40 : 34); } folk.Save(Path.Combine(art, "portraits-folk.png"));
    var keep = new Pix(256, 64 * 12); for (int b = 0; b < 2; b++) for (int h = 0; h < 6; h++) Moods(keep, $"keeper-{b}-{People.HairStyles[h]}", $"keeper.{b}.{People.HairStyles[h]}", b * 6 + h, "portraits-keeper.png", 62, 34); keep.Save(Path.Combine(art, "portraits-keeper.png")); Baker.Atlas["portrait/keeper"] = Baker.Atlas["portrait/keeper-0-tousled"].DeepClone().AsObject(); Console.WriteLine($"faces {clock.Elapsed.TotalSeconds:0}s");
}
if (Do("things"))
{
    // Large pictures of lanterns and things for the satchel; the small ones are drawn by hand in icons.py
    var keys = Lanterns.All.Select(l => l.Key).ToArray(); var icons = new Pix(24, 24 * (keys.Length + 4)); int at = 0;
    void Icon(string key, Rig g, float yaw) { icons.Blit(Baker.Small(g, 24, yaw), 0, at * 24); Baker.Atlas["icon24/" + key] = Baker.Entry("icons-items.png", 24, 24, at++); }
    for (int i = 0; i < keys.Length; i++)
    {
        var m = KithModels.Get(150 + i); var g = new Rig(m, new Look { Px = 15 / m.Height, Up = 1, Lean = .2f, Fat = .012f, Line = .03f }); Icon(keys[i], g, 20);
    }
    foreach (var (key, id) in new[] { ("glimmer", 131), ("salve", 132), ("tonic", 133), ("starbell", 134) }) { var m = KithModels.Get(id); Icon(key, new Rig(m, new Look { Up = 1, Lean = .25f, Fat = .008f, Line = .03f }), 15); } icons.Save(Path.Combine(art, "icons-items.png"));
    var lamps = new Pix(0, 0); for (int on = 0; on < 2; on++) { var g = new Rig(People.RoadLamp(on == 1), new Look { Px = 24, Lean = .3f, Fat = .004f, Line = .05f }); if (on == 0) lamps = new Pix(44, 68 * 2); var p = Motion.At(g, "idle", 0, 4); Array.Clear(p.Dy); lamps.Blit(Painter.Draw(g, p, 18, 44, 68, 20, 60), 0, on * 68); } lamps.Save(Path.Combine(art, "road-lamp.png")); var l = Baker.Entry("road-lamp.png", 44, 68, 0, 1, [20, 60]); l["anims"]!["dark"] = l["anims"]!["idle"]!.DeepClone(); l["anims"]!["lit"] = new System.Text.Json.Nodes.JsonObject { ["row"] = 1, ["frames"] = 1, ["fps"] = 1, ["loop"] = true }; Baker.Atlas["thing/road-lamp"] = l; Console.WriteLine($"things {clock.Elapsed.TotalSeconds:0}s");
}
Swaps.Write(Path.Combine(art, "keeper.json")); Baker.Write(art);
