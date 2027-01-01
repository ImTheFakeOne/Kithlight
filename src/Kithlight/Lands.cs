using Dalamud.Game; using FFXIVClientStructs.FFXIV.Client.Game.UI; using Lumina.Excel.Sheets; using Kithlight.Game; using Map = Lumina.Excel.Sheets.Map;
namespace Kithlight;

/// <summary>What FFXIV's own tables and map say about the zone you are in. Read once per zone. Anything that can't be read is simply left out.</summary>
sealed unsafe class Lands(Action<string, Exception?> warn)
{
    uint territory, area, spot; bool warned; (string, string) standing = ("", ""); /* read on a worker, and only ever replaced as a whole */ sealed record Read_(uint Of, IReadOnlyList<MapPlace> Places, HashSet<uint> OnMap); volatile Read_? known; uint reading;
    public bool City { get; private set; } public bool Ordinary { get; private set; } public bool Duty { get; private set; }

    /// <summary>A new zone. Its places are read on a worker: the first time FFXIV's tables are opened takes 10 to 80 ms, and that used to happen on the game's own thread, when the first line about thickets was written.</summary>
    public void Enter(uint to)
    {
        territory = to; area = spot = 0; standing = ("", ""); City = Ordinary = Duty = false;
        try { if (Svc.Data.GetExcelSheet<TerritoryType>().GetRowOrDefault(to) is { } t) { uint use = t.TerritoryIntendedUse.RowId; City = MapRules.City(use, t.PCSearch); Ordinary = MapRules.Ordinary(use); Duty = t.ContentFinderCondition.RowId != 0; } } catch (Exception e) { Trouble(e); }
    }

    /// <summary>The named places on this zone's main maps, exits to other zones left out. A village and its aetheryte can share a name and then are both here.</summary>
    public IReadOnlyList<MapPlace> Places => Here?.Places ?? [];
    /// <summary>What is known of this zone, or null while a worker is still reading.</summary>
    Read_? Here
    {
        get
        {
            if (known is { } k && k.Of == territory) return k; if (reading == territory) return null; uint of = reading = territory; Task.Run(() => { var on = new HashSet<uint>(); IReadOnlyList<MapPlace> l; try { l = Read(of, on); } catch (Exception e) { l = []; on.Clear(); Trouble(e); } if (of == reading) known = new(of, l, on); }); return null;
        }
    }
    /// <summary>Opens the tables we shall need on a worker, when the plugin is loaded. Opening one takes up to 50 ms, and after that a look costs nothing.</summary>
    public static void Open() => Task.Run(() =>
    {
        void Try(System.Action a) { try { a(); } catch { /* whoever needs it will say so */ } }
        Try(() => Svc.Data.GetExcelSheet<TerritoryType>().GetRowOrDefault(1)); Try(() => Svc.Data.GetExcelSheet<PlaceName>().GetRowOrDefault(1)?.Name.ExtractText()); Try(() => Svc.Data.GetExcelSheet<PlaceName>(ClientLanguage.English).GetRowOrDefault(1)?.Name.ExtractText()); Try(() => Svc.Data.GetExcelSheet<Weather>(ClientLanguage.English).GetRowOrDefault(1)?.Name.ExtractText());
        Try(() => Svc.Data.GetExcelSheet<Item>(ClientLanguage.English).GetRowOrDefault(1)?.Name.ExtractText()); Try(() => Svc.Data.GetExcelSheet<Map>().GetRowOrDefault(1)); Try(() => Svc.Data.GetSubrowExcelSheet<MapMarker>().TryGetRow(1, out _)); Try(() => Svc.Data.GetExcelSheet<Aetheryte>().GetRowOrDefault(1)); Try(() => Svc.Data.GetExcelSheet<World>().GetRowOrDefault(1)?.Name.ExtractText());
    });
    static List<MapPlace> Read(uint territory, HashSet<uint> onMap)
    {
        var found = new List<MapPlace>(); if (territory == 0) return found; var seen = new HashSet<(string, int, int, bool)>(); var markers = Svc.Data.GetSubrowExcelSheet<MapMarker>(); var aetherytes = Svc.Data.GetExcelSheet<Aetheryte>();
        foreach (var m in Svc.Data.GetExcelSheet<Map>())
        {
            if (m.TerritoryType.RowId != territory || !MapRules.MainMap(m.MapIndex) || m.MapMarkerRange == 0 || m.SizeFactor == 0 || !markers.TryGetRow(m.MapMarkerRange, out var row)) continue;
            foreach (var k in row)
            {
                if (k.DataType == MapRules.Exit) continue; bool crystal = k.DataType == MapRules.Aetheryte; uint name = k.PlaceNameSubtext.RowId; var n = Name(name);
                if (crystal && n.Key == "") n = Name(name = aetherytes.GetRowOrDefault(k.DataKey.RowId)?.PlaceName.RowId ?? 0); if (n.Key == "") continue; onMap.Add(name);
                float x = MapRules.World(k.X, m.SizeFactor, m.OffsetX), z = MapRules.World(k.Y, m.SizeFactor, m.OffsetY); if (seen.Add((n.Key, (int)MathF.Round(x), (int)MathF.Round(z), crystal))) found.Add(new(n.Key, n.Name, x, z, crystal));
            }
        }
        return found;
    }

    /// <summary>What FFXIV itself says you're standing in. Cheap: names are only looked up when it changes.</summary>
    public (string Key, string Name) Area
    {
        get
        {
            try { var t = TerritoryInfo.Instance(); if (t == null) return ("", ""); if (t->AreaPlaceNameId == area && t->SubAreaPlaceNameId == spot) return standing; if (Here is not { } here) return ("", ""); area = t->AreaPlaceNameId; spot = t->SubAreaPlaceNameId; return standing = Name(MapRules.Standing(area, spot, here.OnMap.Contains)); } catch (Exception e) { Trouble(e); return ("", ""); }
        }
    }
    static (string Key, string Name) Name(uint id)
    {
        if (id == 0) return ("", ""); string name = Svc.Data.GetExcelSheet<PlaceName>().GetRowOrDefault(id)?.Name.ExtractText() ?? "", key = Svc.Data.GetExcelSheet<PlaceName>(ClientLanguage.English).GetRowOrDefault(id)?.Name.ExtractText() ?? ""; return (key == "" ? name : key, name == "" ? key : name);
    }

    /// <summary>For /kith travel.</summary>
    public string Report() { var t = TerritoryInfo.Instance(); return $"Zone {territory}: city {(City ? "yes" : "no")}, {Places.Count} places, {Places.Count(p => p.Aetheryte)} aetherytes. Standing in \"{Area.Name}\" ({Area.Key}); FFXIV says area {(t == null ? 0 : t->AreaPlaceNameId)} \"{Name(t == null ? 0 : t->AreaPlaceNameId).Name}\", spot {(t == null ? 0 : t->SubAreaPlaceNameId)} \"{Name(t == null ? 0 : t->SubAreaPlaceNameId).Name}\"."; }

    /// <summary>The travel actions, by their English names and by what the buttons lead to.</summary>
    public static TravelIds Travelling()
    {
        uint tele = 0, home = 0, teleButton = 0, homeButton = 0, any = 0, flying = 0;
        foreach (var g in Svc.Data.GetExcelSheet<GeneralAction>(ClientLanguage.English)) switch (g.Name.ExtractText().Trim().ToLowerInvariant()) { case "teleport": (teleButton, tele) = (g.RowId, g.Action.RowId); break; case "return": (homeButton, home) = (g.RowId, g.Action.RowId); break; case "mount roulette": any = g.RowId; break; case "flying mount roulette": flying = g.RowId; break; }
        // Nothing but the real spells: if a button leads somewhere else, leave that alone.
        uint Spell(uint id, string name) => id != 0 && Svc.Data.GetExcelSheet<Lumina.Excel.Sheets.Action>(ClientLanguage.English).GetRowOrDefault(id)?.Name.ExtractText().Trim().Equals(name, StringComparison.OrdinalIgnoreCase) == true ? id : 0; return new(Spell(tele, "Teleport"), Spell(home, "Return"), teleButton, homeButton, any, flying);
    }
    readonly Dictionary<uint, bool> tickets = new();
    public bool Ticket(uint item) { item = TravelRules.PlainItem(item); if (!tickets.TryGetValue(item, out bool is_)) tickets[item] = is_ = TravelRules.IsTicket(Svc.Data.GetExcelSheet<Item>(ClientLanguage.English).GetRowOrDefault(item)?.Name.ExtractText()); return is_; }
    void Trouble(Exception e) { if (warned) return; warned = true; warn("Places: some of FFXIV's map couldn't be read.", e); }
}
