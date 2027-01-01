namespace Kithlight.Core;

/// <summary>What a texture on the ground shows, going by its name.</summary>
public enum GroundWord : byte { Unknown, Grass, Moss, Leaves, Soil, Ground, Hard, Sand, Snow, Water }

/// <summary>
/// FFXIV's artists name a texture after the zone, a letter and a digit, and then a word of two to five letters: a1b2_t1_xxx01_d.tex in newer zones, a1b2_t1_xxxx1_d.tex in the first ones.
/// Which words there are, and in how many zones, was found by asking the file index for names; what a word shows was only seen in two zones (docs/MEADOW.md says which).
/// A name is never enough by itself for bare earth: some of it carries FFXIV's own grass and some is a road, so that is for MeadowMap to find out from the plants.
/// </summary>
public static class MeadowWords
{
    static readonly (GroundWord Word, string[] Names)[] Table =
    [
        (GroundWord.Grass, ["grs", "gras", "gra", "kusa", "kus", "siba", "shib", "tur", "weed"]),
        (GroundWord.Moss, ["mos", "moss", "koke", "kok"]),
        (GroundWord.Leaves, ["lef", "leaf", "lea", "ochi", "otib", "ocb"]),
        (GroundWord.Soil, ["soi", "soil", "dirt", "drt", "mud", "doro", "tuti", "tuch", "tsut", "tsuc", "tut", "eart"]),
        (GroundWord.Ground, ["grd", "grnd", "gnd", "grou", "jime", "jim", "zim"]),
        (GroundWord.Hard, ["stn", "ston", "sto", "rck", "rock", "roc", "min", "wal", "wall", "iwa", "isi", "ishi", "yuka", "yuk", "kabe", "wod", "wood", "trk", "root", "tre", "ki", "til", "tile", "brk", "bric", "road", "roa", "miti", "mich", "jari", "jar", "grv", "grvl", "grav", "flr", "flor", "flo", "gake", "lav", "lava", "mtl", "met", "meta", "irn", "ice", "cry", "crys", "bon", "bone", "tmb", "asp", "con", "cliff", "clif"]),
        (GroundWord.Sand, ["san", "sand", "suna", "sun", "snd", "beac"]),
        (GroundWord.Snow, ["snw", "snow", "yuki", "yki"]),
        (GroundWord.Water, ["wat", "wate", "mizu", "miz", "sea", "rive", "umi"]),
    ];
    static readonly Dictionary<string, GroundWord> Words = Table.SelectMany(t => t.Names.Select(n => (n, t.Word))).ToDictionary(t => t.n, t => t.Word);

    /// <summary>Looks at each piece of the name between underscores, the last one first. A longer word is known by its first four letters.</summary>
    public static GroundWord Of(string path)
    {
        int cut = path.LastIndexOf('/') + 1, dot = path.LastIndexOf('.'); var name = (dot > cut ? path[cut..dot] : path[cut..]).ToLowerInvariant().Split('_');
        for (int i = name.Length - 1; i >= 0; i--)
        {
            var p = name[i]; int n = 0; while (n < p.Length && p[n] is >= 'a' and <= 'z') n++; if (n < 2) continue;
            if (Words.TryGetValue(p[..n], out var w) || n > 4 && Words.TryGetValue(p[..4], out w)) return w;
        }
        return GroundWord.Unknown;
    }

    static readonly HashSet<string> Plants = ["plt", "plnt", "tre", "tree", "bus", "bush", "flw", "flow", "lef", "leaf", "ivy", "hed", "kus", "wed"];
    /// <summary>A model that is itself a plant: a bush, a hedge, a tree. Grass has no business on top of it, whatever its leaves sound like.</summary>
    public static bool Plant(string path)
    {
        int cut = path.LastIndexOf('/') + 1, dot = path.LastIndexOf('.'); foreach (var p in (dot > cut ? path[cut..dot] : path[cut..]).ToLowerInvariant().Split('_')) { int n = 0; while (n < p.Length && p[n] is >= 'a' and <= 'z') n++; if (n >= 3 && Plants.Contains(p[..Math.Min(n, 4)])) return true; } return false;
    }
}
