using Kithlight.Core;
namespace Kithlight;

/// <summary>What the player is trying to do, as far as travelling goes. Everything else is Other and always goes through.</summary>
public enum Press { Other, Action, General, Mount, Item, Aetheryte, TakeOff }

/// <summary>FFXIV's own numbers for the few actions that matter, looked up in its tables. 0 means not found, and what isn't found is never refused.</summary>
public readonly record struct TravelIds(uint Teleport, uint Return, uint TeleportButton, uint ReturnButton, uint MountRoulette, uint FlyingRoulette)
{
    public bool Complete => Teleport != 0 && Return != 0 && TeleportButton != 0 && ReturnButton != 0 && MountRoulette != 0 && FlyingRoulette != 0;
}

/// <summary>How things stand at the moment of a press.</summary>
public readonly record struct TravelState
{
    /// <summary>Kithlight is switched on, and has said so within the last seconds.</summary>
    public bool Playing { get; init; }
    /// <summary>The setting "Travel on foot".</summary>
    public bool Setting { get; init; }
    /// <summary>A town, a field, an inn, a house: places with a door you can walk out of. Not a duty, an island or a story scene.</summary>
    public bool OrdinaryPlace { get; init; }
    /// <summary>Kithlight steps aside: loading, talking, crafting and so on.</summary>
    public bool Suspended { get; init; }
    public bool Duty { get; init; } public bool Combat { get; init; } public bool Cutscene { get; init; }
    /// <summary>Knocked out: Return and a raise must always work.</summary>
    public bool Down { get; init; }
    /// <summary>On a mount of your own. FFXIV's mount buttons then mean getting off.</summary>
    public bool Mounted { get; init; }
    /// <summary>Carried by somebody else: a friend's second seat or a chocobo porter.</summary>
    public bool Carried { get; init; }
    public bool Flying { get; init; }
}

/// <summary>The one decision behind travelling on foot. It has no side effects and knows nothing of Dalamud, so tests/TravelTest can go through all of it.</summary>
public static class TravelRules
{
    /// <summary>Whether travelling is Kithlight's business at all right now. When in doubt it isn't.</summary>
    public static bool Holds(in TravelState s) => s is { Playing: true, Setting: true, OrdinaryPlace: true, Suspended: false, Duty: false, Combat: false, Cutscene: false, Down: false, Carried: false };

    /// <summary>
    /// Which way of travelling this press is refused for, or None to let it through. `ticket` tells whether an item is an aetheryte ticket and is only asked about items.
    /// Getting off a mount, landing, and everything not named here always goes through.
    /// </summary>
    public static Travel Refuse(Press press, uint id, in TravelState s, Travel allowed, in TravelIds ids, Func<uint, bool>? ticket = null)
    {
        if (!Holds(s)) return Travel.None; var way = Way(press, id, ids, ticket);
        if (way == Travel.Mount && s.Mounted || way == Travel.Fly && (!s.Mounted || s.Flying)) return Travel.None;
        return way & ~allowed;
    }

    /// <summary>What kind of travelling a press is. A flying mount called by roulette is only a mount until it takes off.</summary>
    static Travel Way(Press press, uint id, in TravelIds ids, Func<uint, bool>? ticket) => press switch
    {
        Press.Mount => Travel.Mount, Press.Aetheryte => Travel.Teleport, Press.TakeOff => Travel.Fly,
        Press.Action when id != 0 && (id == ids.Teleport || id == ids.Return) => Travel.Teleport,
        Press.General when id != 0 && (id == ids.TeleportButton || id == ids.ReturnButton) => Travel.Teleport,
        Press.General when id != 0 && (id == ids.MountRoulette || id == ids.FlyingRoulette) => Travel.Mount,
        Press.Item when id != 0 && ticket?.Invoke(id) == true => Travel.Teleport,
        _ => Travel.None
    };

    /// <summary>Aetheryte tickets by their English name, such as those that take you to Vesper Bay. The plain Aetheryte Ticket pays for a teleport and can't be used by itself, so it does no harm here.</summary>
    public static bool IsTicket(string? englishName) => englishName is not null && englishName.EndsWith("Aetheryte Ticket", StringComparison.OrdinalIgnoreCase);

    /// <summary>FFXIV adds a million to an item's number for high quality and half a million for collectables.</summary>
    public static uint PlainItem(uint id) => id % 500_000;

    /// <summary>
    /// A press of jump in mid-air on a mount is how FFXIV takes off. True when that was tried just now and refused, which is worth telling the player.
    /// The first hop from the ground isn't.
    /// </summary>
    public static bool TriedToFly(bool mounted, bool airborneBefore, bool jumpPressed, long sinceRefusedMs) => mounted && airborneBefore && jumpPressed && sinceRefusedMs is >= 0 and < 1000;
}

/// <summary>Turning FFXIV's map tables into places in the world.</summary>
public static class MapRules
{
    /// <summary>Towns, fields, inns, housing, the Firmament, the Gold Saucer and the barracks: TerritoryIntendedUse where FFXIV's own travel rules are the ordinary ones.</summary>
    public static bool Ordinary(uint use) => use is 0 or 1 or 2 or 13 or 14 or 21 or 23 or 30;
    /// <summary>An open field, the only place where thickets stand and kith live wild.</summary>
    public static bool Field(uint use, bool duty) => use == 1 && !duty;
    /// <summary>A city is a town (use 0) that players can be searched for in. That leaves out an old housing test map, the only other town in the table.</summary>
    public static bool City(uint use, bool searchable) => use == 0 && searchable;
    /// <summary>From a marker on the 2048 wide map picture to world coordinates.</summary>
    public static float World(int marker, int sizeFactor, int offset) => (marker - 1024) / (sizeFactor / 100f) - offset;
    /// <summary>The markers' DataType: 1 leads to another map, 3 is an aetheryte, 4 an aethernet shard, anything else a plain name or symbol.</summary>
    public const byte Exit = 1, Aetheryte = 3;
    /// <summary>Only the main map or maps of a zone, never the pictures drawn for a quest.</summary>
    public static bool MainMap(int mapIndex) => mapIndex is 0 or 1;
    /// <summary>
    /// Which of FFXIV's two names for where you stand to use. It keeps a wide area and a spot within it.
    /// The spot wins if the map names it, then the area if the map names that, then whichever there is.
    /// </summary>
    public static uint Standing(uint area, uint spot, Func<uint, bool> onMap) => spot != 0 && onMap(spot) ? spot : area != 0 && onMap(area) ? area : spot != 0 ? spot : area;
}
