// Plays the whole story, again and again, and checks every line of its data. JourneyTest [path to places.csv]
using Kithlight.Core; using static T;
string csv = args.Length > 0 ? args[0] : "/home/claude/data/places.csv"; Places.Read(csv); Console.WriteLine($"{Journey.Book.Chapters.Length} chapters, {Journey.Book.Quests.Count} quests, {Journey.Book.Quests.Sum(q => q.Steps.Length)} steps, {Places.All.Count} places");
DataTests.Run(); RuleTests.Run(); OldSaves.Run(); LiveTests.Run(); Console.WriteLine(Failed == 0 ? "ALL PASS" : $"{Failed} FAILED"); return Failed == 0 ? 0 : 1;

static class T { public static int Failed; public static void Check(string n, bool ok, string i = "") { Console.WriteLine($"{(ok ? "PASS" : "FAIL")} {n} {i}"); if (!ok) Failed++; } public static void All(string n, List<string> bad, string i = "") => Check(n, bad.Count == 0, bad.Count == 0 ? i : "\n     " + string.Join("\n     ", bad.Take(25))); }
/// <summary>FFXIV's own named places, as the plugin will read them.</summary>
static class Places
{
    public static readonly List<(uint Territory, string Zone, bool City, string Name, float X, float Z, bool Aetheryte)> All = new();
    public static void Read(string path)
    {
        if (!File.Exists(path)) { Console.WriteLine($"No {path}: places can't be checked."); Failed++; return; } string s = File.ReadAllText(path); var row = new List<string>(); var cell = new System.Text.StringBuilder(); bool quoted = false, first = true;
        for (int i = 0; i <= s.Length; i++) { char c = i < s.Length ? s[i] : '\n'; if (quoted) { if (c == '"') { if (i + 1 < s.Length && s[i + 1] == '"') { cell.Append('"'); i++; } else quoted = false; } else cell.Append(c); } else if (c == '"') quoted = true; else if (c == ',') { row.Add(cell.ToString()); cell.Clear(); } else if (c == '\n') { row.Add(cell.ToString().TrimEnd('\r')); cell.Clear(); if (row.Count >= 7 && !first) { float F(string v) => float.Parse(v, System.Globalization.CultureInfo.InvariantCulture); All.Add((uint.Parse(row[0]), row[1], row[2] == "0", row[3], F(row[4]), F(row[5]), row[6] == "3")); } first = false; row.Clear(); } else cell.Append(c); }
    }
    public static bool Has(uint t, string place) => All.Any(p => p.Territory == t && Journey.Plain(p.Name) == Journey.Plain(place));
}
