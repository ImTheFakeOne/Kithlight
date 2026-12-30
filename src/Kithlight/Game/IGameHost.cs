using System.Numerics;
using Kithlight.Core.Models;
namespace Kithlight.Game;

public enum GameKey { Interact, Satchel, Back, D1, D2, D3, D4, D5, D6, D7, D8, D9 }
public enum Sfx { Click, Open, Hit, WeakSpot, Soft, Cast, Guard, Kindle, Bond, Faint, LevelUp, Evolve, Pickup, Rest, Alert, Win, Lose, Step, LanternThrow, LanternBright, LanternOpen, Flicker1, Flicker2, Flicker3, BreakFree, Stay }
public enum Track { None, Road, Battle, Elder }
public readonly record struct Passerby(string Name, string World, Vector3 Pos, float Rot);

/// <summary>Everything Kithlight needs to know about FFXIV. The plugin implements it for the real game, the tests with a pretend one.</summary>
public interface IGameHost
{
    /// <summary>Draws inside the game's own frame, tested against its depth. Null where there is none.</summary>
    Kithlight.Render.IWorldLayer? World => null;
    /// <summary>The zone's light and air right now.</summary>
    Kithlight.Render.SceneLight Light => Kithlight.Render.Daylight.At(EorzeaHour);
    /// <summary>In a few words, how kith are being drawn. Empty where there is only one way.</summary>
    string Drawing => "";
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
    void Play(Sfx s); void Music(Track t); void Volume(float sfx, float music, bool muteGameMusic);
}
