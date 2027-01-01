using System.Numerics; using Kithlight.Core;
namespace Kithlight.Game;

/// <summary>Where a meadow may stand at all.</summary>
public static class MeadowRules
{
    /// <summary>Open fields and towns, by TerritoryIntendedUse. Not housing wards (13): private yards stand on the same terrain as the greens, and nothing in the files we read tells one from the other. Nor inns, duties, PvP, islands or the Gold Saucer.</summary>
    public static bool Land(uint use, bool duty) => use is 0 or 1 && !duty;
}

/// <summary>Looks after the meadow while Kithlight is switched on: which land it is asked of, who battles in it, and a line for the log. What the server has put in its way goes into the frame, see WorldFrame.Bare.</summary>
public sealed class Greens(KithGame g)
{
    const float LieTime = 1, Lowest = .3f, Ring = 9;
    IGameHost Host => g.Host; IMeadowSource? of; float down; Vector3 centre; uint zone; int told = Lines; double next; bool given; /// <summary>So many lines in each zone, one a minute.</summary>
    const int Lines = 10;
    /// <summary>There is a meadow here now. It stays while FFXIV has you fight, talk or gather, when everything else of ours steps aside.</summary>
    public bool Standing { get; private set; }

    public void Tick(float dt)
    {
        if (!(g.Active && g.Cfg.Meadow && g.Cfg.InWorld && Host.MeadowLand && Host.Meadow is { } from)) { Stop(); return; }
        Standing = true; if (!ReferenceEquals(of, from)) { of = from; given = false; } if (zone != Host.Territory) { zone = Host.Territory; next = g.Clock + 60; told = 0; down = 0; } if (from.Territory != zone) from.Territory = zone;
        bool fight = g.Battle is not null; if (g.Battle is { } b) centre = b.Centre; float was = down; down = Math.Clamp(down + (fight ? 1 : -1) * dt / LieTime, 0, 1);
        if (!given || was != down) { given = true; float e = down * down * (3 - 2 * down); Host.Grow(from, down > 0 ? (centre, Ring, 1 - (1 - Lowest) * e, centre) : null); }
    }
    /// <summary>Zone stays as it is, so that coming out of a cutscene is no new arrival.</summary>
    public void Stop() { Standing = false; if (!given) return; given = false; down = 0; Host.Grow(null, null); }
    /// <summary>The log line comes soon: time to ask the graphics card as well.</summary>
    public bool Soon => told < Lines && Standing && g.Clock > next - 5;
    /// <summary>Once a minute for the first ten in each zone: how it runs on this PC.</summary>
    public string? News() { if (told >= Lines || !Standing || g.Clock < next) return null; told++; next = g.Clock + 60; return $"Meadow, zone {zone}: {Host.MeadowNote} Room is left for {Host.Obstacles.Count} things."; }
}
