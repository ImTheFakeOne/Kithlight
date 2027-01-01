using System.Numerics; using Kithlight.Core;
namespace Kithlight.Game;

/// <summary>Where a meadow may stand at all.</summary>
public static class MeadowRules
{
    /// <summary>Open fields and towns, by TerritoryIntendedUse. Not housing wards (13): private yards stand on the same terrain as the greens, and nothing in the files we read tells one from the other. Nor inns, duties, PvP, islands or the Gold Saucer.</summary>
    public static bool Land(uint use, bool duty) => use is 0 or 1 && !duty;
}

/// <summary>Looks after the meadow while Kithlight is switched on: which land it is asked of, what the server has put in its way, who battles in it, and a line for the log.</summary>
public sealed class Greens(KithGame g)
{
    /// <summary>Rays in one frame, on top of everybody else's.</summary>
    public const int RaysPerFrame = 3; const float LieTime = 1, Lowest = .3f, Ring = 9;
    IGameHost Host => g.Host; MeadowGround? ground; IMeadowSource? of; float down; Vector3 centre; double entered; uint zone; bool told = true, given;
    /// <summary>There is a meadow here now. It stays while FFXIV has you fight, talk or gather, when everything else of ours steps aside.</summary>
    public bool Standing { get; private set; } public MeadowGround? Ground => ground;

    public void Tick(float dt)
    {
        if (!(g.Active && g.Cfg.Meadow && g.Cfg.InWorld && Host.MeadowLand && Host.Meadow is { } from)) { Stop(); return; }
        Standing = true; if (ground is null || !ReferenceEquals(of, from)) { of = from; ground = new(from); given = false; } if (!given || zone != Host.Territory) { if (zone != Host.Territory) { entered = g.Clock; told = false; down = 0; } zone = ground.Territory = Host.Territory; }
        bool fight = g.Battle is not null; if (g.Battle is { } b) centre = b.Centre; float was = down; down = Math.Clamp(down + (fight ? 1 : -1) * dt / LieTime, 0, 1);
        if (!given || was != down) { given = true; float e = down * down * (3 - 2 * down); Host.Grow(ground, down > 0 ? (centre, Ring, 1 - (1 - Lowest) * e, centre) : null); }
        ground.Look(Host.PlayerPos, g.Clock, RaysPerFrame, Host.Ground); // not through Stage: those rays are for feet and eyes, and are counted
    }
    /// <summary>Zone stays as it is, so that coming out of a cutscene is no new arrival.</summary>
    public void Stop() { Standing = false; if (!given) return; given = false; down = 0; Host.Grow(null, null); }
    /// <summary>The log line comes soon: time to ask the graphics card as well.</summary>
    public bool Soon => !told && Standing && g.Clock > entered + 55;
    /// <summary>Once in each zone, a minute after you came: how it runs on this PC.</summary>
    public string? News() { if (told || !Standing || g.Clock < entered + 60) return null; told = true; return $"Meadow, zone {zone}: {Host.MeadowNote} Asked the ground with {ground!.Rays} rays in {ground.Looked} squares, something stands on {ground.Found}."; }
}
