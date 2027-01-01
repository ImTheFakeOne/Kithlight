namespace Kithlight.Core;

public sealed record ElementWeight(Element Element, int Weight);
/// <summary>Which part of the world a zone belongs to. Some kith live in one of the far lands only.</summary>
public enum Expansion { Realm, Heavensward, Stormblood, Shadowbringers, Endwalker, Dawntrail }
public sealed record ZoneInfo(uint Territory, string Name, ElementWeight[] Elements, int MinLevel, int MaxLevel, Expansion Expansion = Expansion.Realm);
public sealed record ElderInfo(int Index, string Name, string SigilName, uint Territory, string ZoneName, int Species, int Level, string Greeting);
public sealed class WildSpawn { public string Id = ""; public float X, Z, Facing; public required Kith Kith;
    /// <summary>The second of a pair, or null when it is alone.</summary>
    public Kith? Partner;
    /// <summary>Everyone who stands together shares a Band. Place 0 of `Of` is the head of the group.</summary>
    public long Band; public int Place, Of = 1; /// <summary>A little bigger or smaller than most of its kind. Only for show.</summary>
    public float Size = 1; /// <summary>Something special: the zone's rare find, the mythic or anything prismatic. It is shown whatever the setting, as soon as you are near enough (see Spawner.SpecialFrom).</summary>
    public bool Notable; /// <summary>0 is always shown, 1 with the usual number of wild kith or more, 2 only with many.</summary>
    public int Tier; }
/// <summary>One line of a zone's encounter table: how much of what lives there is this species, and at what levels.</summary>
public readonly record struct SpawnEntry(int Species, int Percent, int MinLevel, int MaxLevel);
public enum SightKind { Rival, Pickup }
/// <summary>A rival Keeper to battle, or something lying on the ground.</summary>
public sealed class Sight { public string Id = ""; public SightKind Kind; public float X, Z, Facing; public string Name = "", Line = "", Defeat = "", Item = ""; /* how many of the item */ public int Amount = 1; public Element Element; public List<Kith> Team = new(); }

public static class Zones
{
    static readonly Dictionary<uint, ZoneInfo> map = Build(); public static IReadOnlyList<ZoneInfo> All { get; } = map.Values.ToList();
    static Dictionary<uint, ZoneInfo> Build()
    {
        var d = new Dictionary<uint, ZoneInfo>(); const Element E = Element.Fire, T = Element.Water, M = Element.Plant, G = Element.Wind, F = Element.Earth, I = Element.Ice, D = Element.Shadow, L = Element.Light, Z = Element.Storm, K = Element.Metal, V = Element.Venom, Y = Element.Mind;
        var part = Expansion.Realm; void Zn(uint id, string n, int lo, int hi, params Element[] e) => d[id] = new ZoneInfo(id, n, e.Select((x, i) => new ElementWeight(x, i switch { 0 => 6, 1 => 5, 2 => 4, _ => 2 })).ToArray(), lo, hi, part);
        // Levels follow FFXIV's own zones: A Realm Reborn to 50, then ten levels for each expansion.
        // First steps
        Zn(134, "Middle La Noscea", 2, 6, G, T, E); Zn(148, "Central Shroud", 2, 6, V, G, D, M); Zn(140, "Western Thanalan", 2, 6, F, E, Z);
        Zn(141, "Central Thanalan", 5, 10, E, F, K); Zn(135, "Lower La Noscea", 6, 12, T, G, Z); Zn(154, "North Shroud", 6, 13, V, I, T, Y);
        Zn(152, "East Shroud", 10, 16, D, L, V); Zn(145, "Eastern Thanalan", 15, 21, F, Z, K); Zn(138, "Western La Noscea", 11, 17, T, D, G);
        // The middle road: grown and two-element kith begin to appear
        Zn(153, "South Shroud", 20, 27, D, V, M, T); Zn(137, "Eastern La Noscea", 29, 35, T, L, M, Z); Zn(139, "Upper La Noscea", 31, 37, G, F, L, Y); Zn(146, "Southern Thanalan", 25, 31, F, E, K); Zn(155, "Coerthas Central Highlands", 35, 42, I, G, K); Zn(147, "Northern Thanalan", 44, 49, E, D, V);
        Zn(180, "Outer La Noscea", 40, 46, F, Z, G); Zn(156, "Mor Dhona", 45, 50, D, Y, I, L);
        // The far lands, each with kith of its own
        part = Expansion.Heavensward;
        Zn(397, "Coerthas Western Highlands", 50, 53, I, F, D); Zn(398, "The Dravanian Forelands", 52, 55, M, G, E); Zn(399, "The Dravanian Hinterlands", 57, 59, Y, T, M); Zn(400, "The Churning Mists", 54, 57, G, L, Z); Zn(401, "The Sea of Clouds", 50, 53, G, Z, I); Zn(402, "Azys Lla", 58, 60, K, Z, D);
        part = Expansion.Stormblood;
        Zn(612, "The Fringes", 60, 62, M, G, F); Zn(613, "The Ruby Sea", 61, 63, T, E, Z); Zn(614, "Yanxia", 63, 66, M, T, V); Zn(620, "The Peaks", 61, 64, F, G, K); Zn(621, "The Lochs", 67, 70, F, T, L); Zn(622, "The Azim Steppe", 65, 67, G, Z, F);
        part = Expansion.Shadowbringers;
        Zn(813, "Lakeland", 70, 72, Y, M, L); Zn(814, "Kholusia", 70, 73, K, F, T); Zn(815, "Amh Araeng", 71, 75, F, L, E); Zn(816, "Il Mheg", 72, 75, M, Y, L); Zn(817, "The Rak'tika Greatwood", 74, 77, V, M, D); Zn(818, "The Tempest", 77, 80, T, D, Y);
        part = Expansion.Endwalker;
        Zn(956, "Labyrinthos", 80, 83, K, Y, M); Zn(957, "Thavnair", 80, 83, E, V, T); Zn(958, "Garlemald", 82, 84, I, K, D); Zn(959, "Mare Lamentorum", 83, 85, D, L, F); Zn(961, "Elpis", 85, 88, L, G, Y); Zn(960, "Ultima Thule", 88, 90, D, Y, I);
        part = Expansion.Dawntrail;
        Zn(1187, "Urqopacha", 90, 92, F, G, I); Zn(1188, "Kozama'uka", 90, 92, T, V, G); Zn(1189, "Yak T'el", 93, 95, V, D, M); Zn(1190, "Shaaloani", 95, 97, F, E, Z); Zn(1191, "Heritage Found", 97, 99, Z, K, D); Zn(1192, "Living Memory", 98, 100, L, Y, T);
        return d;
    }
    /// <summary>Open fields FFXIV has and we have no line for: what the host told us is one. Kept apart, because lands are laid out on workers.</summary>
    static readonly System.Collections.Concurrent.ConcurrentDictionary<uint, ZoneInfo> others = new();
    /// <summary>The land, or null where nothing lives: cities, housing, inns and duties are hubs or none of our business. Only the host knows an open field (TerritoryIntendedUse 1) it can't find here; once it has said so, that land stays known.</summary>
    public static ZoneInfo? Get(uint t, bool isField)
    {
        if (map.TryGetValue(t, out var z) || others.TryGetValue(t, out z)) return z; if (!isField || Journey.Cities.ContainsKey(t)) return null;
        return others.GetOrAdd(t, static t => { var r = new Rng(t * 7919L); var e = Enumerable.Range(1, 12).Select(i => (Element)i).OrderBy(_ => r.Int(1000)).Take(3).ToArray(); return new ZoneInfo(t, "", e.Select((x, i) => new ElementWeight(x, 6 - 2 * i)).ToArray(), 95, 100); });
    }
    static readonly Lazy<Dictionary<int, List<ZoneInfo>>> found = new(() =>
    {
        var d = new Dictionary<int, List<(ZoneInfo Z, int P)>>(); foreach (var z in All) foreach (var g in Spawner.Table(z, false).Concat(Spawner.Table(z, true)).GroupBy(e => e.Species)) { if (!d.TryGetValue(g.Key, out var l)) d[g.Key] = l = new(); l.Add((z, g.Max(e => e.Percent))); }
        return d.ToDictionary(x => x.Key, x => x.Value.OrderByDescending(v => v.P).ThenBy(v => v.Z.MinLevel).Select(v => v.Z).ToList());
    });
    /// <summary>Every zone whose encounter table has this kith, by day or night, most likely first. The one mythic isn't in any table; it may walk in any zone that reaches level 40.</summary>
    public static IEnumerable<ZoneInfo> WhereFound(Species s) => s.Rarity == Rarity.Mythic ? All.Where(z => z.MaxLevel >= Spawner.MythicFrom) : found.Value.TryGetValue(s.No, out var l) ? l : [];
    public static readonly IReadOnlyList<ElderInfo> Elders =
    [
        new(0, "Oldmother Bramble", "Leaf Sigil", 148, "Central Shroud", 9, 14, "Small light, small Keeper. Show me you know how to walk softly."),
        new(1, "Hearthkeep", "Kiln Sigil", 141, "Central Thanalan", 3, 20, "The desert forgets its fires. I do not. Warm your hands, then raise them."),
        new(2, "The Standing Judge", "Menhir Sigil", 146, "Southern Thanalan", 13, 29, "I have been standing here a very long time, waiting for a good argument."),
        new(3, "Long Tide", "Wave Sigil", 137, "Eastern La Noscea", 6, 34, "I have carried ships on my back. Let us see what you carry."),
        new(4, "First Morning", "Dawn Sigil", 139, "Upper La Noscea", 19, 37, "Every road you walked was lit from here. Now, shine back."),
        new(5, "Whitewhisker", "Rime Sigil", 155, "Coerthas Central Highlands", 15, 42, "The snow took this land quietly. I taught it how."),
        new(6, "Stormwarden Keth", "Squall Sigil", 180, "Outer La Noscea", 11, 46, "You are late! Or early. The wind will not say."),
        new(7, "Moonhusk", "Dusk Sigil", 156, "Mor Dhona", 17, 50, "Your lantern is very bright. May I have some?"),
    ];
    /// <summary>What each Elder says on giving up its sigil, in the same order.</summary>
    public static readonly IReadOnlyList<string> Yields =
    [
        "There. You walked softly and hit hard. My thorns are quite impressed.", "Ah, that warmed me right through. I may not need the winter blanket.",
        "The ruling is in your favour. I may sit down now. I won't, but I may.", "You carry each other. That is better than any cargo I have had.",
        "Oh, well shone! I shall rise a little early tomorrow, just to tell someone.", "Beaten, and in my own snow. Please don't mention it to the snow.",
        "Right on time after all! The wind owes me a fish.", "You kept your light, and I am not even hungry. How strange. How nice.",
    ];
    /// <summary>What each Elder says to a Keeper it has just beaten, in the same order. It will hold back a little next time, and says so.</summary>
    public static readonly IReadOnlyList<string> Comforts =
    [
        "You're wearing more of my leaves than I am. Rest, and I'll keep my thorns in a little.", "Sit, get warm, and rest your kith. I shall bank my fire a little for next time.",
        "The case is adjourned, not closed. Rest, and I shall argue more gently.", "The tide goes out as well as in. Rest, and come back when I am lower.",
        "Every morning gets another go. Rest, and I'll shine a little softer.", "You're cold. Go and get warm, and I shall put a claw away.",
        "Too early! Or too late. Rest, and I'll ask the wind to blow a little less.", "You dropped some light. I saved it for you. Rest, and I'll take smaller bites.",
    ];
    public static ElderInfo? ElderIn(uint territory) => Elders.FirstOrDefault(e => e.Territory == territory);
}

/// <summary>Decides where everything stands from the zone and the clock alone, so every player sees the same world without a server.</summary>
public static partial class Spawner
{
    public const float Cell = 26f; public const int SlotSeconds = 900;
    static long Floor(float v) => (long)MathF.Floor(v / Cell);
    /// <summary>How well a kith's elements suit a zone: 0 for not at all, up to 36 at the right hour.</summary>
    public static int Suits(Species s, ZoneInfo z, bool night)
    {
        int e = 0; foreach (var x in z.Elements) { int v = x.Weight * (x.Element == Element.Shadow ? night ? 3 : 1 : x.Element == Element.Light ? night ? 1 : 2 : 2); if (s.Primary == x.Element) e += v * 2; else if (s.Secondary == x.Element) e += v; } return e;
    }
    /// <summary>Whether this kith can ever be met in this zone: those of the far lands never leave home.</summary>
    static bool LivesIn(Species s, ZoneInfo z) => GameData.HomeOf(s.No) is var h && (h == Expansion.Realm || h == z.Expansion);
    static readonly HashSet<int> grown = GameData.AllSpecies.Where(s => s.EvolvesTo != 0).Select(s => s.EvolvesTo).ToHashSet(); static readonly Species[] young = GameData.AllSpecies.Where(s => !grown.Contains(s.No) && s.Rarity != Rarity.Mythic).ToArray();

    // --- Encounter tables ---
    /// <summary>The mythic walks at night, where kith are at least this strong, once in so many.</summary>
    public const int MythicFrom = 40, MythicOdds = 700;
    /// <summary>One wild kith in so many is prismatic. Far kinder than one in several thousand, because everyone shares the same few special kith.</summary>
    public const int PrismaticOdds = 2048;
    static readonly System.Collections.Concurrent.ConcurrentDictionary<(uint, bool), IReadOnlyList<SpawnEntry>> tables = new();
    /// <summary>What lives in a zone by day or by night, most common first. The percentages add up to 100, and the last is the zone's rare find.</summary>
    public static IReadOnlyList<SpawnEntry> Table(ZoneInfo z, bool night) => tables.GetOrAdd((z.Territory, night), _ => Draw(z, night));

    /// <summary>1 likes the night, -1 the day.</summary>
    static int Lean(Species s) => s.Primary switch { Element.Shadow or Element.Mind or Element.Venom => 1, Element.Light or Element.Wind or Element.Fire or Element.Plant => -1, _ => 0 };
    /// <summary>The shape a line has in this zone, and the levels it is met at. Null if it is too strong to live here.</summary>
    static SpawnEntry? Form(Species s, ZoneInfo z) { int mid = (z.MinLevel + z.MaxLevel) / 2; return Fits(GameData.GetSpecies(Grow(s.No, mid)), z); }
    static SpawnEntry? Fits(Species s, ZoneInfo z) { int lo = Math.Max(z.MinLevel, s.WildFrom), hi = Math.Min(z.MaxLevel, s.EvolvesTo != 0 ? Math.Max(s.EvolveLevel + 1, GrownFrom - 1) : BattleRules.MaxLevel); return lo > hi ? null : new SpawnEntry(s.No, 0, lo, hi); }
    static List<SpawnEntry> Draw(ZoneInfo z, bool night)
    {
        var list = new List<SpawnEntry>(); void Put(SpawnEntry e, int percent) => list.Add(e with { Percent = percent });
        // How well a line fits: its elements, the hour, and a leaning of its own for each zone, so that no two zones feel alike.
        float own(Species s) => new Rng(Rng.Hash(z.Territory, s.No, 5)).Float();
        float score(Species s, bool night) => (Suits(s, z, night) * (s.Rarity == Rarity.Common ? 1f : .7f) * (s.Secondary == Element.None ? 1 : .65f) + 9 * own(s)) * (Lean(s) == 0 ? 1 : Lean(s) == 1 == night ? 1.35f : .65f);
        // Passers-by, whose elements aren't the zone's, are only ever ones that would be comfortable there.
        bool comfy(Species s) => Suits(s, z, night) > 0 || GameData.Multiplier(z.Elements[0].Element, s) <= 1;

        // Kith of the far lands take two places in every five in their own land.
        var natives = z.Expansion == Expansion.Realm ? [] : GameData.AllSpecies.Where(s => GameData.HomeOf(s.No) == z.Expansion).Select(s => Fits(s, z)).OfType<SpawnEntry>().ToList();
        if (natives.Count > 0)
        {
            var line = natives.Where(e => GameData.GetSpecies(e.Species) is var s && (s.EvolvesTo != 0 || grown.Contains(s.No))).ToList(); var lone = natives.Except(line).ToList(); bool more = lone.Count > 0 && (Suits(GameData.GetSpecies(lone[0].Species), z, night) + (night ? 4 : 0)) > Suits(GameData.GetSpecies(line[0].Species), z, night) + 4;
            if (line.Count > 1) { Put(line[0], more ? 16 : 20); Put(line[1], 10); Put(lone[0], more ? 14 : 10); } else { Put(line[0], more ? 20 : 26); Put(lone[0], more ? 20 : 14); }
        }

        var realm = young.Where(s => GameData.HomeOf(s.No) == Expansion.Realm).Select(s => (S: s, E: Form(s, z))).Where(x => x.E is not null).Select(x => (x.S, E: x.E!.Value)).ToList();
        // The rare find: a wary family that suits the land, or something with two elements, or failing that whoever else hardly comes here.
        var rare = realm.Where(x => x.S.Rarity != Rarity.Common).OrderByDescending(x => (Suits(x.S, z, night) > 0 ? 20 : 0) * (x.S.Rarity == Rarity.Rare ? 2 : x.S.Secondary != Element.None ? 1 : 0) + Suits(x.S, z, night) * .5f + 12 * new Rng(Rng.Hash(z.Territory, x.S.No, night ? 7 : 6)).Float()).First();
        var rest = realm.Where(x => x.S != rare.S && x.S.Rarity != Rarity.Rare && comfy(x.S)).ToList();
        int[] shares = natives.Count > 0 ? [20, 10, 10, 10, 8] : z.MaxLevel < 17 ? [30, 25, 15, 14, 14] : z.MaxLevel < 38 ? [25, 20, 15, 14, 14, 10] : [20, 20, 15, 14, 10, 10, 9];
        var pick = rest.OrderByDescending(x => score(x.S, night)).Take(shares.Length).ToList();
        // One place always goes to somebody who is only about at this hour.
        var others = rest.OrderByDescending(x => score(x.S, !night)).Take(shares.Length).Select(x => x.S).ToList(); if (pick.Take(pick.Count - 1).All(x => others.Contains(x.S))) { var only = rest.Where(x => !others.Contains(x.S) && !pick.Contains(x)).OrderByDescending(x => (Lean(x.S) == (night ? 1 : -1) ? 100 : 0) + score(x.S, night)).ToList(); if (only.Count > 0) pick[^2] = only[0]; }
        // Common kith take the common places.
        pick = pick.Where(x => x.S.Rarity == Rarity.Common).Take(2).Concat(pick.Except(pick.Where(x => x.S.Rarity == Rarity.Common).Take(2))).ToList();
        // Where a family is just growing up, some have gone ahead, or are taking their time.
        if (z.MaxLevel >= 17 && natives.Count == 0) for (int i = 0; i < pick.Count - 1; i++)
            {
                var now = GameData.GetSpecies(pick[i].E.Species); int mid = (z.MinLevel + z.MaxLevel) / 2; var other = now.EvolvesTo != 0 ? GameData.GetSpecies(now.EvolvesTo) : GameData.AllSpecies.FirstOrDefault(p => p.EvolvesTo == now.No); if (other is null || now.EvolvesTo == 0 && mid > other.EvolveLevel + 14) continue;
                var e = Fits(other, z) ?? (now.EvolvesTo == 0 ? new SpawnEntry(other.No, 0, z.MinLevel, Math.Min(z.MaxLevel, z.MinLevel + 2)) : null); if (e is { } f) { pick[^1] = (other, f); break; }
            }
        for (int i = 0; i < pick.Count; i++) Put(pick[i].E, shares[i]); int left = 98 - list.Sum(e => e.Percent); if (left > 0 && list.Count > 0) list[^1] = list[^1] with { Percent = list[^1].Percent + left };
        list = list.OrderByDescending(e => e.Percent).ToList(); Put(rare.E, 100 - list.Sum(e => e.Percent)); return list;
    }
    static SpawnEntry Roll(ref Rng r, IReadOnlyList<SpawnEntry> t) { int n = r.Int(100); foreach (var e in t) if ((n -= e.Percent) < 0) return e; return t[0]; }
    /// <summary>How many in a hundred wild meetings are with two at once: none until a zone starts at level 8, then slowly more, up to a third.</summary>
    public static int PairPercent(ZoneInfo z) => z.MinLevel < 8 ? 0 : Math.Min(33, 10 + (z.MinLevel - 8) / 2);
    /// <summary>No wild kith or rival's kith is a grown form below this level, even where yours could be.</summary>
    public const int GrownFrom = 20;
    public static int Grow(int no, int level) { for (var s = GameData.GetSpecies(no); s.EvolvesTo != 0 && level >= Math.Max(s.EvolveLevel + 2, GrownFrom); s = GameData.GetSpecies(no)) no = s.EvolvesTo; return no; }

    static readonly string[] First = ["Maren", "Odd", "Fenwick", "Ysolde", "Tamsin", "Corviner", "Bertrand", "Hesper", "Joss", "Linnet", "Orrin", "Petra", "Quill", "Rowan", "Sabine", "Tobin", "Una", "Wystan", "Isaura", "Dov"];
    static readonly string[] Title = ["Kiln-tender", "Tidewalker", "Moss-reader", "Kite-flyer", "Cairn-stacker", "Snow-sweeper", "Dusk-lister", "Lamplighter", "Storm-counter", "Kettle-mender", "Mushroom-taster", "Daydreamer"];
    // 37 greetings and 26 farewells, dealt out by place, so that nobody within five cells of a rival says the same thing. The numbers fit the pattern in Line: change them together.
    static readonly string[] Lines =
    [
        "I've been practising on this rock all week. The rock is winning.", "My kith like you. That won't stop them.", "Hold up! My team needs the exercise. So do I, but one thing at a time.",
        "I was about to go home, but one more won't hurt.", "Quiet out here. Let's fix that.", "Show me who you walk with.",
        "You look like someone who packs spare socks. I respect that. Shall we?", "I told my kith we'd only battle someone nice. You'll do.", "I've got a plan. It's my first one, so be gentle.",
        "Good timing. I've just finished my sandwich.", "My lot have been arguing all morning. Let them take it out on yours.", "I'm not lost. I'm waiting for a challenger. And directions.",
        "Fair warning: I slept well and I've had breakfast.", "We came second in the village contest. Two of us entered.", "Your team looks rested. We can help with that.",
        "If I win, I'm telling everyone. If I lose, this never happened.", "I've filled a whole notebook with tactics. It's at home.", "My grandmother taught me to battle. She still wins. You might not.",
        "Hear that? That's my kith stretching. They're very dramatic.", "I could do with a good battle. A good sit-down, too, but battle first.", "I've been standing here looking mysterious for an hour. Thank you for coming.",
        "Careful, mine hug after battles. Winners and losers.", "A friendly battle? I only know the friendly kind.", "We've walked a long way for this. Well, my kith walked. I complained.",
        "I promised my team an adventure. You look like one.", "Ready when you are. Actually, give me a moment. Right. Ready.", "I said I'd have a biscuit when I next won a battle. That was in spring.",
        "Don't let the yawning fool you. That's how mine warm up.", "I learned a new trick yesterday. Let's both find out if it works.", "You've got a good walk. You can tell a lot from a walk. Let's see the rest.",
        "My kith picked you out from over there. They're usually right.", "I can count my wins on one hand. Help me reach the thumb.", "Nobody's here to see it, so let's make it a good one.",
        "I've got nowhere to be until supper. Shall we?", "Are you the famous one? No? Never mind, neither am I.", "Everyone says patience wins battles. I can't wait to try it.",
        "I had something clever to say, and then you actually walked over.",
    ];
    static readonly string[] Losses =
    [
        "Well walked. Take this, you've earned it.", "Ha! I've lost to worse. Not often, but I have.", "I'll be thinking about that one all the way home.",
        "Good. Now I know what to practise.", "We lost, but did you see us? For a moment there we were magnificent.", "Right. New plan. Same as the old plan, but better.",
        "My kith want to know if yours are free tomorrow.", "That was going so well until it wasn't.", "Fair and square. I'd like it in writing that it was close.",
        "Look at them, they've made friends already. Here, for your trouble.", "Oh, well played. I'd clap, but I'm holding my hat.", "Nobody's hurt and everybody's tired. That's a good battle.",
        "I blame the weather. And my boots. And, a little bit, me.", "Note to self: rest them before they're worn out, not after.", "Take the glimmer. I'd only spend it on snacks.",
        "Second place again! I'm getting very good at it.", "Your lot move like they've known each other for years.", "I had you right where you wanted me.",
        "Don't look so pleased. All right, look a bit pleased.", "My kith say thank you. One of them says other things, but mostly thank you.", "That's the best I've ever lost.",
        "Go on ahead. I'm going to sit here and be proud of everyone.", "I learned three things today, and two of them were about falling over.", "If anyone asks, it took you ages.",
        "Worth getting up for, that. Here, it's yours.", "They'll sleep well tonight. So will I. Safe travels, Keeper.",
    ];
    static string Line(string[] all, int step, long cx, long cz, long day) => all[(int)(((cx * step + cz + day * 7) % all.Length + all.Length) % all.Length)];
    static int Root(int no) { while (GameData.AllSpecies.FirstOrDefault(p => p.EvolvesTo == no) is { } p) no = p.No; return no; }
    /// <summary>The fewest and most kith a rival brings.</summary>
    public static (int Few, int Many) TeamSize(ZoneInfo z) => z.MaxLevel switch { < 10 => (2, 2), < 22 => (2, 3), < 38 => (3, 3), < 55 => (3, 4), < 78 => (4, 5), _ => (4, 6) };
    // What lies in the fields, out of 100. Better lanterns turn up further along the road, a little before most Keepers can buy them.
    static readonly (string Key, int Weight)[][] lying =
    [
        [("paper", 42), ("glimmer", 25), ("salve", 20), ("tonic", 6), ("cradle", 3), ("glass", 2), ("starbell", 2)],
        [("paper", 28), ("glimmer", 25), ("salve", 17), ("glass", 13), ("tonic", 7), ("starbell", 4), ("moonlit", 2), ("dawn", 2), ("cradle", 2)],
        [("glimmer", 24), ("glass", 22), ("paper", 14), ("salve", 14), ("tonic", 8), ("silver", 7), ("starbell", 5), ("moonlit", 2), ("dawn", 2), ("patient", 2)],
        [("glimmer", 23), ("silver", 18), ("glass", 17), ("salve", 13), ("tonic", 9), ("starbell", 7), ("paper", 5), ("moonlit", 2), ("dawn", 2), ("patient", 2), ("kindred", 2)],
    ];
    static (string, int) Lying(ref Rng r, ZoneInfo z)
    {
        int n = r.Int(100); string key = "glimmer"; foreach (var (k, w) in lying[z.MaxLevel switch { < 17 => 0, < 38 => 1, <= 60 => 2, _ => 3 }]) if ((n -= w) < 0) { key = k; break; }
        return (key, key switch { "glimmer" => 20 + z.MinLevel + r.Int(20 + z.MinLevel), "paper" => r.Range(1, 3), "glass" => r.Range(1, 2), _ => 1 });
    }
    /// <summary>Rival Keepers (one battle each per day) and pickups (new ones every hour).</summary>
    public static void SightsNear(uint territory, uint instance, float x, float z, long unix, float radius, List<Sight> into)
    {
        into.Clear(); var zone = Zones.Get(territory, false); if (zone is null || !float.IsFinite(x + z)) return; long day = unix / 86400, hour = unix / 3600;
        for (long cx = Floor(x - radius); cx <= Floor(x + radius); cx++) for (long cz = Floor(z - radius); cz <= Floor(z + radius); cz++)
        {
            var r = new Rng(Rng.Hash(territory, cx, cz, day, 77)); bool near(float a, float b) => (a - x) * (a - x) + (b - z) * (b - z) <= radius * radius;
            if (r.Percent(7))
            {
                float px = (cx + .2f + r.Float() * .6f) * Cell, pz = (cz + .2f + r.Float() * .6f) * Cell; var el = zone.Elements[r.Int(zone.Elements.Length)].Element;
                var s = new Sight { Id = $"r{territory}.{cx}.{cz}.{day}", Kind = SightKind.Rival, X = px, Z = pz, Facing = r.Float() * MathF.Tau, Element = el, Name = $"{First[r.Int(First.Length)]} the {Title[(int)el - 1]}", Line = Line(Lines, 6, cx, cz, day), Defeat = Line(Losses, 5, cx, cz, day) }; r.Int(2); r.Int(2); // the two draws that used to pick the lines, kept so that teams stay as they were
                // Every kith on a team is a different family. The one saved for last is the strongest, and always of the rival's own element.
                var (few, many) = TeamSize(zone); int n = r.Range(few, many); var table = Table(zone, false); var used = new HashSet<int>(); var pool = young.Where(q => (q.Primary == el || q.Secondary == el) && LivesIn(q, zone) && Form(q, zone) is not null).ToList();
                for (int i = 0; i < n; i++)
                {
                    int lv = Math.Clamp(r.Range(zone.MinLevel, zone.MaxLevel) + (zone.MaxLevel < 38 ? -1 : -2), Math.Max(2, zone.MinLevel - 2), BattleRules.MaxLevel), no = 0; if (i == n - 1) lv = Math.Min(BattleRules.MaxLevel, Math.Max(lv, s.Team.Max(k => k.Level)) + (zone.MaxLevel < 10 ? 0 : 1)); // a shade under the zone, so that a team that belongs there usually wins
                    for (int t = 0; t < 40; t++) { no = pool.Count > 0 && (i == n - 1 || i == 0 && n > 2 || r.Percent(35)) && t < 6 ? pool[r.Int(pool.Count)].No : Roll(ref r, table).Species; if (used.Add(Root(no))) break; } int from = GameData.GetSpecies(Root(no)).WildFrom; if (from >= 20) lv = Math.Max(lv, from);
                    s.Team.Add(KithFactory.Create(Grow(Root(no), lv), lv, (int)Rng.Hash(cx, cz, day, i)));
                }
                if (near(px, pz)) into.Add(s);
            }
            var q2 = new Rng(Rng.Hash(territory, cx, cz, hour, 78));
            if (q2.Percent(9)) { float px = (cx + q2.Float()) * Cell, pz = (cz + q2.Float()) * Cell; var (item, amount) = Lying(ref q2, zone); if (near(px, pz)) into.Add(new Sight { Id = $"p{territory}.{cx}.{cz}.{hour}", Kind = SightKind.Pickup, X = px, Z = pz, Item = item, Amount = amount }); }
        }
    }
}
