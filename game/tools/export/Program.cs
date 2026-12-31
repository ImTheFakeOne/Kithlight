// Writes game/data/*.json from the real C# rules, so the two never drift.
//   dotnet run --project game/tools/export -m:1            writes the files
//   dotnet run --project game/tools/export -m:1 -- --check only says whether they are up to date
using System.Reflection;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;
using Kithlight.Core;
using Kithlight.Core.Models;

bool check = args.Contains("--check"); string root = AppContext.BaseDirectory; while (!File.Exists(Path.Combine(root, "game", "tools", "export", "overrides.json"))) root = Path.GetDirectoryName(root) ?? throw new("Run this from inside the repository.");
string data = Path.Combine(root, "game", "data"); Directory.CreateDirectory(data); var opt = new JsonSerializerOptions { Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping };
var over = JsonNode.Parse(File.ReadAllText(Path.Combine(root, "game", "tools", "export", "overrides.json")))!; var texts = over["texts"]!.AsObject(); var used = new HashSet<string>(); int stale = 0, seen = 0; var bad = new List<string>();

// --- Words that must stay behind: every zone and named place Kithlight knew, and the terms of the game it ran in ---
var places = Zones.All.Select(z => z.Name).Concat(Zones.All.SelectMany(z => Areas.In(z.Territory)).Select(a => a.Key)).Concat(Lamps.All.Select(l => l.Place)).Where(n => n.Length > 3).Select(n => n.StartsWith("The ") ? n[4..] : n).Distinct().Except(over["ordinary"]!.AsArray().Select(x => (string)x!)).ToList();
var terms = new Regex(@"\b(ffxiv|final fantasy|square enix|eorzea\w*|aether\w*|yalms?|malms?|ilms?|gil|limsa|lominsa|gridania\w*|ul'?dah\w*|ishgard\w*|thanalan|noscea|shroud|coerthas|dravania\w*|dhona|garlean\w*|garlemald|ala mhig\w*|doma\w*|hydaelyn|zodiark|ascians?|allagan?|chocobos?|moogles?|mandragoras?|primals?|beast tribes?|warrior of light|scions?|adventurers?|grand compan\w+|free compan\w+|linkshells?|materia|calamity|loporrits?|lalafell\w*|miqo'?te|elezen|hyur|roegadyn|au ra|viera|hrothgar|heavensward|stormblood|shadowbringers|endwalker|dawntrail|realm reborn|dalamud|plugin)\b", RegexOptions.IgnoreCase);
string Say(string key, string was)
{
    seen++; string now = was; if (texts[key] is { } o) { used.Add(key); if ((string)o["was"]! != was) throw new($"{key} is now '{was}'. Look at overrides.json again."); now = (string)o["now"]!; }
    if (terms.Match(now) is { Success: true } m) bad.Add($"{key}: '{m.Value}' in \"{now}\""); foreach (var p in places) if (Regex.IsMatch(now, $@"\b{Regex.Escape(p)}\b")) bad.Add($"{key}: place '{p}' in \"{now}\""); return now;
}
static string Hex(uint c) => $"#{c:X6}"; static double Num(float f) => double.Parse(f.ToString("R", System.Globalization.CultureInfo.InvariantCulture), System.Globalization.CultureInfo.InvariantCulture); // as it was written, so 1.57 and not 1.5700000524520874
JsonArray Fx(Effect[] fx) => new(fx.Select(e => (JsonNode)(e.Kind switch { EffectKind.Afflict => new JsonObject { ["kind"] = "Afflict", ["on"] = $"{e.On}", ["value"] = e.Value, ["status"] = $"{e.Status}" }, EffectKind.Shift => new JsonObject { ["kind"] = "Shift", ["on"] = $"{e.On}", ["value"] = e.Value, ["stat"] = $"{e.Stat}" }, _ => new JsonObject { ["kind"] = $"{e.Kind}", ["on"] = $"{e.On}", ["value"] = e.Value } })).ToArray());
void Put(string name, string text) { string p = Path.Combine(data, name); if (File.Exists(p) && File.ReadAllText(p) == text) { Console.WriteLine($"  {name}: up to date"); return; } stale++; if (!check) File.WriteAllText(p, text); Console.WriteLine($"  {name}: {(check ? "OUT OF DATE" : $"written, {text.Length / 1024.0:0.0} KB")}"); }
string Lines(IEnumerable<JsonNode> l) => "[\n" + string.Join(",\n", l.Select(x => x.ToJsonString(opt))) + "\n]\n";
string Keyed(params (string Key, JsonNode Value)[] l) => "{\n" + string.Join(",\n", l.Select(x => $"{JsonSerializer.Serialize(x.Key, opt)}: {x.Value.ToJsonString(opt)}")) + "\n}\n";

var elements = Enum.GetValues<Element>(); var stats = Enum.GetValues<Stat>();
static int Base(Species s, Stat t) => t switch { Stat.Vigor => s.Vigor, Stat.Might => s.Might, Stat.Ward => s.Ward, Stat.Spirit => s.Spirit, Stat.Swift => s.Swift, Stat.Stamina => s.Stamina, _ => s.Poise };
Put("species.json", Lines(GameData.AllSpecies.Select(s =>
{
    var h = Habits.Of(s.No); var st = new JsonObject(); foreach (var t in stats) st[$"{t}"] = Base(s, t);
    return (JsonNode)new JsonObject { ["no"] = s.No, ["name"] = Say($"species.{s.No}.name", s.Name), ["primary"] = $"{s.Primary}", ["secondary"] = $"{s.Secondary}", ["stage"] = s.Stage, ["evolvesTo"] = s.EvolvesTo, ["evolveLevel"] = s.EvolveLevel, ["stats"] = st, ["rarity"] = $"{s.Rarity}", ["wildFrom"] = s.WildFrom, ["catchRate"] = s.CatchRate, ["xpYield"] = s.XpYield, ["growth"] = $"{s.Growth}", ["height"] = Num(s.HeightYalms), ["trait"] = s.Trait, ["home"] = (string)over["homes"]![$"{GameData.HomeOf(s.No)}"]!["key"]!, ["company"] = $"{h.Company}", ["manner"] = $"{h.Manner}", ["flies"] = h.Flies, ["rhythm"] = h.Rhythm, ["description"] = Say($"species.{s.No}.description", s.Lore), ["learnset"] = new JsonArray(s.Learnset.Select(m => (JsonNode)new JsonArray(m.Level, m.MoveKey)).ToArray()) };
})));
Put("moves.json", Lines(GameData.Moves.Values.Select(m => (JsonNode)new JsonObject { ["key"] = m.Key, ["name"] = Say($"moves.{m.Key}.name", m.Name), ["element"] = $"{m.Element}", ["kind"] = $"{m.Kind}", ["power"] = m.Power, ["stamina"] = m.Stamina, ["hold"] = m.Hold, ["pace"] = $"{m.Pace}", ["aim"] = $"{m.Aim}", ["description"] = Say($"moves.{m.Key}.description", m.Description), ["effects"] = Fx(m.Effects), ["teamUp"] = m.TeamUp is { } t ? new JsonObject { ["with"] = $"{t.With}", ["power"] = t.Power, ["extra"] = Fx(t.Extra), ["text"] = Say($"moves.{m.Key}.teamUp", t.Text) } : null })));
static float Against(Element a, Element d) => GameData.Multiplier(a, GameData.AllSpecies[0] with { Primary = d, Secondary = Element.None });
Put("elements.json", Keyed([("elements", new JsonArray(elements.Select(e => (JsonNode)new JsonObject { ["name"] = Say($"elements.{e}", $"{e}"), ["colour"] = Hex(KithModels.ElementColor(e)), ["dark"] = Hex(KithModels.ElementDark(e)), ["strong"] = new JsonArray(GameData.StrongAgainst(e).Select(x => (JsonNode)$"{x}").ToArray()) }).ToArray())), ("matchup", new JsonObject(elements.Select(a => KeyValuePair.Create($"{a}", (JsonNode?)new JsonObject(elements.Select(d => KeyValuePair.Create($"{d}", (JsonNode?)Num(Against(a, d))))))))) ]));
Put("traits.json", Keyed(GameData.Traits.Select(t => (t.Key, (JsonNode)new JsonObject { ["name"] = Say($"traits.{t.Key}.name", t.Value.Name), ["text"] = Say($"traits.{t.Key}.text", t.Value.Text) })).ToArray()));
Put("lanterns.json", Lines(Lanterns.All.Select(l => (JsonNode)new JsonObject { ["key"] = l.Key, ["name"] = Say($"lanterns.{l.Key}.name", l.Name), ["price"] = l.Price, ["sigils"] = l.Sigils, ["colour"] = Hex(l.Colour), ["description"] = Say($"lanterns.{l.Key}.description", l.Description) })));
Put("items.json", Lines(Shop.Items.Select(i => (JsonNode)new JsonObject { ["key"] = i.Key, ["name"] = Say($"items.{i.Key}.name", i.Name), ["price"] = i.Price, ["amount"] = i.Amount, ["description"] = Say($"items.{i.Key}.description", i.Description) })));
Put("temperaments.json", Lines(GameData.Temperaments.Select((n, i) => { var (u, d) = GameData.TemperamentStats(i); return (JsonNode)new JsonObject { ["name"] = Say($"temperaments.{i}", n), ["up"] = $"{u}", ["down"] = $"{d}" }; })));
var boost = (Dictionary<int, (float Vigor, float Strike, float Others)>)typeof(KithFactory).GetField("elders", BindingFlags.NonPublic | BindingFlags.Static)!.GetValue(null)!;
Put("elders.json", Lines(Zones.Elders.Select(e => { var b = boost[e.Species]; return (JsonNode)new JsonObject { ["index"] = e.Index, ["name"] = Say($"elders.{e.Index}.name", e.Name), ["sigil"] = Say($"elders.{e.Index}.sigil", e.SigilName), ["place"] = Say($"elders.{e.Index}.place", e.ZoneName), ["species"] = e.Species, ["level"] = e.Level, ["seed"] = 4242 + e.Index, ["boost"] = new JsonObject { ["vigor"] = Num(b.Vigor), ["strike"] = Num(b.Strike), ["others"] = Num(b.Others) }, ["greeting"] = Say($"elders.{e.Index}.greeting", e.Greeting), ["yields"] = Say($"elders.{e.Index}.yields", Zones.Yields[e.Index]), ["comfort"] = Say($"elders.{e.Index}.comfort", Zones.Comforts[e.Index]) }; })));

// --- Everything else a screen or a rule asks for. The words for conditions and stats were in the plugin's own screens (src/Kithlight/Game/Ui.cs), so they are copied here by hand. ---
(string Text, uint Colour) Word(Status s) => s switch
{
    Status.Scorched => ("Loses a sixteenth of its Vigor each turn, and hits 30% softer.", 0xE8743C), Status.Blighted => ("Loses an eighth of its Vigor each turn.", 0x8FA83E), Status.Chilled => ("Harmless alone, but a second chill freezes it.", 0x9BD3F0), Status.Dazed => ("Can't use moves. Losing any Vigor wakes it.", 0xA98BE8), Status.Frozen => ("Can't use moves until it thaws.", 0x5FB8F0),
    Status.Weary => ("Its moves cost half as much stamina again.", 0xB59A78), Status.Rooted => ("Can't swap out.", 0x7DB04A), Status.Fading => ("Worn out when the count runs down. Stepping out only pauses it.", 0xD0506A), Status.Alone => ("Gets no team-ups, and gives none.", 0xA98BE8), Status.Mending => ("Gains a tenth of its Vigor each turn.", 0x8CD08A), Status.Veiled => ("The next attack on it does nothing.", 0xC4BCAA), Status.Sheltered => ("Can't be given a bad condition.", 0xF2CF63), Status.Eager => ("Its moves cost half the stamina.", 0xF5E04A), _ => ("Nothing is strong or weak against it.", 0xA98BE8),
};
string Meaning(Stat s) => s switch { Stat.Vigor => "Health. With none left, it is worn out.", Stat.Stamina => "What moves are paid with.", Stat.Might => "How hard its physical moves hit.", Stat.Ward => "Softens physical moves that hit it.", Stat.Spirit => "How hard its mystic moves hit.", Stat.Poise => "Softens mystic moves that hit it.", _ => "Who acts sooner in a turn." };
Put("rules.json", Keyed(
    ("levelCaps", new JsonArray(Story.Chapters.Select(c => (JsonNode)c.LevelCap).ToArray())), ("openCap", Journey.OpenCap), ("maxLevel", BattleRules.MaxLevel), ("maxTeam", BattleRules.MaxTeam), ("maxStack", Shop.MaxStack),
    ("homes", new JsonObject(over["homes"]!.AsObject().Select(h => KeyValuePair.Create((string)h.Value!["key"]!, (JsonNode?)Say($"homes.{h.Key}", (string)h.Value!["name"]!))))),
    ("stats", new JsonObject(stats.Select(s => KeyValuePair.Create($"{s}", (JsonNode?)Say($"stats.{s}", Meaning(s)))))),
    ("conditions", new JsonObject(Enum.GetValues<Status>().Where(s => s is not (Status.None or Status.Slowed)).Select(s => KeyValuePair.Create($"{s}", (JsonNode?)new JsonObject { ["text"] = Say($"conditions.{s}", Word(s).Text), ["colour"] = Hex(Word(s).Colour), ["harmful"] = BattleEngine.Harmful(s) }))))));

foreach (var k in texts.Select(t => t.Key).Where(k => !used.Contains(k))) bad.Add($"overrides.json has a line nobody uses: {k}");
Console.WriteLine($"{seen} texts looked at against {places.Count} place names and the list of terms. {used.Count} rewritten, {over["homes"]!.AsObject().Count} far lands renamed."); foreach (var b in bad) Console.WriteLine("  MUST NOT COME ALONG " + b);
return bad.Count > 0 || check && stale > 0 ? 1 : 0;
