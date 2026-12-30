namespace Kithlight.Core;

/// <summary>How a kind of kith likes to live: by itself, two together, a family round its biggest, or a whole flock.</summary>
public enum Company { Loner, Pair, Family, Flock }
/// <summary>How it takes to people, before its own temperament has a say.</summary>
public enum Manner { Calm, Curious, Shy, Bold }
/// <summary>Flies: goes up and circles now and then. Rhythm: 1 is up at night and sleeps by day, -1 the other way round, 0 dozes whenever it likes.</summary>
public readonly record struct Habit(Company Company, Manner Manner, bool Flies = false, int Rhythm = 0);

/// <summary>What each species is like when nobody is fighting it. Only looks and manners: nothing here changes how often it is met.</summary>
public static class Habits
{
    const Company One = Company.Loner, Two = Company.Pair, Kin = Company.Family, Many = Company.Flock; const Manner Calm = Manner.Calm, Nosy = Manner.Curious, Shy = Manner.Shy, Bold = Manner.Bold;
    static readonly Dictionary<string, Habit> byName = new()
    {
        ["Kilnit"] = new(Two, Nosy), ["Kilnox"] = new(Two, Calm), ["Kilnarch"] = new(One, Bold), ["Skatelet"] = new(Two, Nosy), ["Skerray"] = new(Two, Calm), ["Thalassar"] = new(One, Calm), ["Burrling"] = new(Kin, Shy, false, -1), ["Brackenbuck"] = new(Two, Shy, false, -1), ["Thornwold"] = new(One, Calm),
        ["Puffinch"] = new(Many, Nosy, true, -1), ["Squallard"] = new(Two, Bold, true, -1), ["Cobblet"] = new(Kin, Calm), ["Menhirn"] = new(One, Calm), ["Rimekit"] = new(Two, Nosy), ["Rimelynx"] = new(One, Shy), ["Dimmoth"] = new(Many, Nosy, true, 1), ["Umbrimoth"] = new(Two, Calm, true, 1),
        ["Glintlet"] = new(Many, Nosy, false, -1), ["Halorbit"] = new(One, Calm, false, -1), ["Bitterush"] = new(One, Calm), ["Crageram"] = new(Two, Bold), ["Ashwyrm"] = new(One, Bold, false, 1), ["Auroreel"] = new(Two, Shy, false, 1), ["Vesperine"] = new(One, Calm, false, 1),
        ["Puddlop"] = new(Kin, Calm), ["Harbourne"] = new(One, Calm), ["Cindrick"] = new(Many, Shy), ["Emberjack"] = new(Two, Bold), ["Statling"] = new(Kin, Shy), ["Thunderquill"] = new(One, Bold), ["Latchling"] = new(Kin, Shy), ["Portcullin"] = new(One, Calm),
        ["Gillcap"] = new(Kin, Calm, false, 1), ["Mirecap"] = new(One, Bold, false, 1), ["Musette"] = new(Two, Nosy, true, 1), ["Reverowl"] = new(One, Calm, true, 1),
        ["Snowpip"] = new(Kin, Shy, false, -1), ["Edelhare"] = new(Two, Shy, false, -1), ["Orielight"] = new(Two, Calm, true, -1), ["Tussle"] = new(Many, Bold), ["Haybellow"] = new(Kin, Calm), ["Bathyscamp"] = new(One, Bold), ["Peerling"] = new(Kin, Nosy), ["Parallizard"] = new(One, Shy), ["Verdigrove"] = new(One, Calm),
        ["Footnote"] = new(Many, Nosy, false, 1), ["Arachnotate"] = new(One, Calm, false, 1), ["Moonlumber"] = new(Two, Calm), ["Wellsprig"] = new(Kin, Nosy), ["Lilypaddle"] = new(Two, Calm), ["Hailfellow"] = new(One, Nosy),
    };
    static readonly Habit[] all = GameData.AllSpecies.Select(s => byName.GetValueOrDefault(s.Name)).ToArray();
    public static Habit Of(int species) => species >= 1 && species <= all.Length ? all[species - 1] : default;
    /// <summary>Every species that has a line here, so a test can tell when a new one was forgotten.</summary>
    public static bool Knows(Species s) => byName.ContainsKey(s.Name);
}
