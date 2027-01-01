using System.Numerics;
using Kithlight.Core; using Kithlight.Core.Models;
namespace Kithlight.Game;

public enum GameKey { Interact, Satchel, Back, D1, D2, D3, D4, D5, D6, D7, D8, D9 }
public enum Sfx { Click, Open, Hit, WeakSpot, Soft, Cast, Guard, Kindle, Bond, Faint, LevelUp, Evolve, Pickup, Rest, Alert, Win, Lose, Step, LanternThrow, LanternBright, LanternOpen, Flicker1, Flicker2, Flicker3, BreakFree, Stay }
public enum Track { None, Road, Battle, Elder }
/// <summary>A named place on FFXIV's map of this zone, in world coordinates. Key is its English name, whatever language FFXIV runs in: the story's Spots use that. Name is what the player reads.</summary>
public readonly record struct MapPlace(string Key, string Name, float X, float Z, bool Aetheryte);
public readonly record struct Passerby(string Name, string World, Vector3 Pos, float Rot);

/// <summary>Everything Kithlight needs to know about FFXIV. The plugin implements it for the real game, the tests with a pretend one.</summary>
public interface IGameHost
{
    /// <summary>Draws inside the game's own frame, tested against its depth. Null where there is none.</summary>
    Kithlight.Render.IWorldLayer? World => null;
    /// <summary>The zone's light and air right now.</summary>
    Kithlight.Render.SceneLight Light => Kithlight.Render.Daylight.At(EorzeaHour);
    /// <summary>Real time passes between frames, so long work is put on workers and waited for. Tests that play faster than that have it done at once.</summary>
    bool Live => false;
    /// <summary>The ground a meadow can grow on, from the player's own game files. Null where there is none.</summary>
    Kithlight.Core.IMeadowSource? Meadow => null;
    /// <summary>A meadow may stand here now: an open field or a town, drawn inside FFXIV's frame, and not a duty, PvP, a cutscene, a loading screen or group pose. Fighting and talking don't matter.</summary>
    bool MeadowLand => false;
    /// <summary>Hands the meadow to whoever draws, or takes it away with null. `battle`: where it lies low, how far round, how high it still stands, and what it leans away from.</summary>
    void Grow(Kithlight.Core.IMeadowSource? from, (Vector3 At, float Radius, float Height, Vector3 From)? battle) { }
    /// <summary>What FFXIV's server has put on the ground near you, and the files don't tell of: aetherytes, things to use, chests. Where, and how wide (W), the nearest first.</summary>
    IReadOnlyList<Vector4> Obstacles => [];
    /// <summary>FFXIV's own people and beasts near you: where, and how wide (W). The meadow parts round them.</summary>
    IReadOnlyList<Vector4> Standers => [];
    /// <summary>How the meadow runs, for the log.</summary>
    string MeadowNote => "";
    /// <summary>Milliseconds the graphics card needs for all of ours, or 0 while that isn't known. It is only measured while somebody asks.</summary>
    double CardTook => 0;
    /// <summary>In a few words, how kith are being drawn. Empty where there is only one way.</summary>
    string Drawing => "";
    /// <summary>Ways of travelling FFXIV may use right now. Anything missing is refused on this PC, at the button.</summary>
    Travel Allowed { get => Travel.All; set { } }
    /// <summary>Something was refused since this was last asked, or None.</summary>
    Travel Refused() => Travel.None;
    /// <summary>The named places of this zone, for areas and quests. Empty while unknown.</summary>
    IReadOnlyList<MapPlace> Places => [];
    /// <summary>The part of the zone you stand in, as FFXIV itself tells it: English key and shown name, or "".</summary>
    (string Key, string Name) Area => ("", "");
    /// <summary>A city: Kithlight's hubs.</summary>
    bool City => false;
    /// <summary>Whether the floor at this spot is water, or lies under it.</summary>
    bool Wet(Vector3 floor) => false;
    bool Ready { get; } string Name { get; } string HomeWorld { get; } string CurrentWorld { get; }
    uint Territory { get; } uint Instance { get; } bool FieldZone { get; } string ZoneName { get; }
    Vector3 PlayerPos { get; } float PlayerRot { get; } /// <summary>The limbs of characters near you, as they are posed this frame.</summary>
    IReadOnlyList<Limb> Bodies { get; }
    /// <summary>Real FFXIV business (combat, duties, cutscenes, loading) that Kithlight must step aside for.</summary>
    bool Suspended { get; } bool Mounted { get; } bool Typing { get; }
    RenderView View { get; } float EorzeaHour { get; } Vector3? Aetheryte { get; } Vector4 ChatRect { get; }
    bool Ground(Vector3 from, float down, out Vector3 point); bool Blocked(Vector3 from, Vector3 to);
    IReadOnlyList<Passerby> Others { get; }
    bool Pressed(GameKey k); /// <summary>Which extra keys Kithlight wants right now; the rest stay with FFXIV.</summary>
    void WantKeys(bool numbers, bool back); IDisposable Font(int size); void ShowNativeHud(bool show);
    /// <summary>FFXIV's own lettering at one of Theme's cuts, for as long as the answer is kept. The plain font stands in wherever there is none.</summary>
    IDisposable Font(Letter l, float px) => Font(px > 36 ? 54 : px > 22 ? 32 : 20);
    void Play(Sfx s); void Music(Track t); void Volume(float sfx, float music, bool muteGameMusic);
}
