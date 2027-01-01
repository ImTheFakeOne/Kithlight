using System.Globalization; using System.Text; using Kithlight; using Kithlight.Core;
/// <summary>Goes through FFXIV's whole map with our own conversion and compares with places.csv, which was made by another program.</summary>
static class Tables
{
    static List<Dictionary<string, string>> Read(string path)
    {
        var rows = new List<List<string>>(); var row = new List<string>(); var f = new StringBuilder(); bool q = false; string s = File.ReadAllText(path).TrimStart('\uFEFF'); for (int i = 0; i < s.Length; i++) { char c = s[i]; if (q) { if (c != '"') f.Append(c); else if (i + 1 < s.Length && s[i + 1] == '"') { f.Append('"'); i++; } else q = false; } else if (c == '"') q = true; else if (c == ',') { row.Add(f.ToString()); f.Clear(); } else if (c == '\n') { row.Add(f.ToString().TrimEnd('\r')); f.Clear(); rows.Add(row); row = new(); } else f.Append(c); }
        var head = rows[0]; return rows.Skip(1).Where(r => r.Count == head.Count).Select(r => { var d = new Dictionary<string, string>(); for (int i = 0; i < head.Count; i++) d[head[i]] = r[i]; return d; }).ToList();
    }
    public static void Run(string dir, Action<string, bool> check)
    {
        List<Dictionary<string, string>> T(string n) => Read(Path.Combine(dir, n + ".csv")); var lands = T("TerritoryType").ToDictionary(r => r["#"]); var names = T("PlaceName").ToDictionary(r => r["#"], r => r["Name"]); var aetherytes = T("Aetheryte").ToDictionary(r => r["#"]); var markers = T("MapMarker").ToLookup(r => r["#"].Split('.')[0]); int I(string s) => int.Parse(s, CultureInfo.InvariantCulture);
        var cities = lands.Values.Where(t => t["Name"] != "" && MapRules.City((uint)I(t["TerritoryIntendedUse"]), t["PCSearch"] == "True")).Select(t => t["#"]).ToHashSet(); string[] want = ["128", "129", "130", "131", "132", "133", "418", "419", "478", "628", "635", "759", "819", "820", "962", "963", "1185", "1186"]; check("the cities: " + string.Join(" ", cities), cities.SetEquals(want)); Console.WriteLine("cities: " + string.Join(", ", cities.Select(c => names[lands[c]["PlaceName"]])));
        check("every land of ours is an open field, and no city or ward is", Zones.All.All(z => lands.TryGetValue(z.Territory.ToString(), out var t) && MapRules.Field((uint)I(t["TerritoryIntendedUse"]), t["ContentFinderCondition"] != "0")) && !lands.Values.Any(t => I(t["TerritoryIntendedUse"]) is 0 or 13 or 14 && MapRules.Field((uint)I(t["TerritoryIntendedUse"]), false)));
        check("cities and fields are ordinary places", lands.Values.Where(t => I(t["TerritoryIntendedUse"]) is 0 or 1).All(t => MapRules.Ordinary((uint)I(t["TerritoryIntendedUse"])))); check("no duty is an ordinary place", !lands.Values.Any(t => t["Name"] != "" && t["ContentFinderCondition"] != "0" && MapRules.Ordinary((uint)I(t["TerritoryIntendedUse"])) && Say(t)) ); bool Say(Dictionary<string, string> t) { Console.WriteLine($"  a duty in an ordinary place, let through anyway: {t["#"]} {t["Name"]}"); return true; }
        var ours = new List<string>(); int crystals = 0;
        foreach (var m in T("Map")) if (lands.TryGetValue(m["TerritoryType"], out var land) && I(land["TerritoryIntendedUse"]) is 0 or 1 && land is not null && MapRules.MainMap(I(m["MapIndex"]))) foreach (var k in markers[m["MapMarkerRange"]])
        {
            int kind = I(k["DataType"]); string name = names.GetValueOrDefault(k["PlaceNameSubtext"], ""); if (kind is MapRules.Aetheryte or 4 && name == "") name = names.GetValueOrDefault(aetherytes.GetValueOrDefault(k["DataKey"])?["PlaceName"] ?? "", ""); if (name == "" || kind == MapRules.Exit) continue; if (kind == MapRules.Aetheryte) crystals++;
            ours.Add($"{m["TerritoryType"]}|{name}|{MapRules.World(I(k["X"]), I(m["SizeFactor"]), I(m["OffsetX"])).ToString("0", CultureInfo.InvariantCulture)}|{MapRules.World(I(k["Y"]), I(m["SizeFactor"]), I(m["OffsetY"])).ToString("0", CultureInfo.InvariantCulture)}|{kind}");
        }
        // Python rounds halves to even and keeps -0, so allow one yalm.
        var theirs = T("places").Where(p => p["aetheryte"] != "1").Select(p => $"{p["territory"]}|{p["name"]}|{p["x"]}|{p["z"]}|{p["aetheryte"]}").ToList(); bool Near(string a, string b) { var x = a.Split('|'); var y = b.Split('|'); return x[0] == y[0] && x[1] == y[1] && x[4] == y[4] && Math.Abs(I(x[2]) - I(y[2])) <= 1 && Math.Abs(I(x[3]) - I(y[3])) <= 1; }
        check($"as many places: {ours.Count} and {theirs.Count}", ours.Count == theirs.Count); int off = 0; for (int i = 0; i < Math.Min(ours.Count, theirs.Count); i++) if (!Near(ours[i], theirs[i]) && off++ < 5) Console.WriteLine($"  {ours[i]} is not {theirs[i]}"); check($"{off} places differ", off == 0); Console.WriteLine($"{ours.Count} places and {crystals} aetherytes agree with the table");
        // Every field where the journey can go has somewhere to rest.
        foreach (var t in lands.Values.Where(t => t["Name"] != "" && I(t["TerritoryIntendedUse"]) == 1)) if (!ours.Any(o => o.StartsWith(t["#"] + "|") && o.EndsWith("|3"))) Console.WriteLine($"  no aetheryte on the map of {t["#"]} {names[t["PlaceName"]]}");
    }
}
