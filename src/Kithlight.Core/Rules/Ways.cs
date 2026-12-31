namespace Kithlight.Core;

/// <summary>How a way between two lands is travelled. A ferry over the sea and an airship only take people whom FFXIV has already given a pass; the boats of the same shore take everybody.</summary>
public enum By { Road, Boat, Ferry, Airship }
/// <summary>One way out of a zone: where you leave it, in FFXIV's world coordinates, and where that leads. Place is the English name of the gate or landing, or "" where it has none.</summary>
public readonly record struct Way(uint From, uint To, float X, float Z, string Place = "", By By = By.Road) { public bool Pass => By >= By.Ferry; }

/// <summary>Every way between the lands and cities of the journey, and the shortest one from here to there. Positions are FFXIV's own map marks; airship landings were added by hand.</summary>
public static class Ways
{
    static readonly Dictionary<(uint To, bool Foot), Dictionary<uint, int>> known = new();
    /// <summary>How many borders lie between two lands, or -1 if no way is known. Foot: without airships and the ferries over the sea.</summary>
    public static int Left(uint from, uint to, bool foot = false) => Steps(to, foot).TryGetValue(from, out int n) ? n : -1;
    static Dictionary<uint, int> Steps(uint to, bool foot)
    {
        lock (known)
        {
            if (known.TryGetValue((to, foot), out var d)) return d; d = new() { [to] = 0 }; var line = new Queue<uint>(); line.Enqueue(to);
            while (line.TryDequeue(out uint z)) foreach (var w in All) if (w.To == z && !(foot && w.Pass) && d.TryAdd(w.From, d[z] + 1)) line.Enqueue(w.From); return known[(to, foot)] = d;
        }
    }
    /// <summary>The way to take next: over the fewest borders, and of those the least walking. Null when you are there, or nobody knows a way.</summary>
    public static Way? Next(uint from, float x, float z, uint to, bool foot = false)
    {
        var left = Steps(to, foot); if (from == to || !left.ContainsKey(from)) return null; Way? best = null; float least = float.MaxValue; var walk = new Dictionary<Way, float>();
        foreach (var w in All) if (w.From == from && Fits(w)) { float d = Apart(w.X, w.Z, x, z) + Rest(w); if (d < least) (best, least) = (w, d); } return best;
        bool Fits(Way w) => !(foot && w.Pass) && left.TryGetValue(w.To, out int n) && n == left[w.From] - 1;
        // Nobody tells where exactly you come out, but it is where the way back begins
        float Rest(Way w) { if (w.To == to) return 0; if (walk.TryGetValue(w, out float had)) return had; float few = float.MaxValue; foreach (var b in All) if (b.From == w.To && b.To == w.From) foreach (var o in All) if (o.From == w.To && Fits(o)) few = MathF.Min(few, Apart(b.X, b.Z, o.X, o.Z) + Rest(o)); return walk[w] = few == float.MaxValue ? 500 : few; }
    }
    static float Apart(float a, float b, float c, float d) => MathF.Sqrt((a - c) * (a - c) + (b - d) * (b - d));

    public static readonly IReadOnlyList<Way> All =
    [
        // Limsa Lominsa Upper Decks
        new(128, 129, -99, 100), new(128, 129, -72, -122), new(128, 129, -6, -28, "Crow's Lift"), new(128, 129, 57, 24), new(128, 130, 61, 32, "Airship Landing", By.Airship), new(128, 132, 61, 32, "Airship Landing", By.Airship), new(128, 135, 25, 180),
        // Limsa Lominsa Lower Decks
        new(129, 128, -89, 110), new(129, 128, -84, -31), new(129, 128, -6, 28, "Crow's Lift"), new(129, 128, 58, 26), new(129, 130, 62, 33, "Airship Landing", By.Airship), new(129, 132, 62, 33, "Airship Landing", By.Airship), new(129, 134, 62, 0), new(129, 137, -189, 234, "Lominsan Ferry Docks", By.Boat), new(129, 138, -189, 244, "Lominsan Ferry Docks", By.Boat), new(129, 140, -408, 43, "Ferry Docks", By.Ferry), new(129, 628, -408, 48, "Ferry Docks", By.Ferry), new(129, 962, -408, 38, "Ferry Docks", By.Ferry),
        // Ul'dah - Steps of Nald
        new(130, 128, -39, -36, "Airship Landing", By.Airship), new(130, 131, -118, -9), new(130, 131, -118, 9), new(130, 131, -12, -42, "Wellhead Lift"), new(130, 131, 61, -86), new(130, 131, 94, -110), new(130, 132, -39, -36, "Airship Landing", By.Airship), new(130, 140, -181, -13, "Gate of the Sultana"), new(130, 141, 44, -164, "Gate of Nald"),
        // Ul'dah - Steps of Thal
        new(131, 130, -114, -9), new(131, 130, -114, 10), new(131, 130, -8, -34), new(131, 130, 60, -84), new(131, 130, 92, -115), new(131, 141, 164, 44, "Gate of Thal"),
        // New Gridania
        new(132, 128, 6, 128, "Airship Landing", By.Airship), new(132, 130, 6, 128, "Airship Landing", By.Airship), new(132, 133, -104, 10), new(132, 133, 11, -13), new(132, 133, 100, 15), new(132, 148, -144, 104, "White Wolf Gate"), new(132, 148, 170, 162, "Blue Badger Gate"),
        // Old Gridania
        new(133, 132, -128, -36), new(133, 132, 14, -88), new(133, 132, 140, -22), new(133, 152, 202, -228, "Westshore Pier", By.Boat), new(133, 154, -217, -96, "Yellow Serpent Gate"),
        // Foundation
        new(418, 155, 0, 155), new(418, 397, -202, -70), new(418, 419, -154, -130), new(418, 419, -68, -85), new(418, 419, 57, -66), new(418, 419, 158, 52),
        // The Pillars
        new(419, 401, 149, -12), new(419, 401, 149, -8), new(419, 401, 150, 50), new(419, 401, 174, 43), new(419, 402, 168, 48), new(419, 418, -315, -66), new(419, 418, -44, -64), new(419, 418, 42, -64), new(419, 418, 256, -104),
        // Idyllshire
        new(478, 399, 68, 152), new(478, 399, 156, 123),
        // Kugane
        new(628, 129, -101, -91, "Ferry Docks", By.Ferry), new(628, 613, -162, -62, "Pier #2", By.Boat),
        // Rhalgr's Reach
        new(635, 612, -13, 164), new(635, 620, 131, -5),
        // The Crystarium
        new(819, 813, -243, 0),
        // Old Sharlayan
        new(962, 129, 160, 179, "", By.Ferry), new(962, 956, -54, -324), new(962, 957, -84, -40, "", By.Ferry), new(962, 1185, 136, 221, "", By.Ferry),
        // Radz-at-Han
        new(963, 957, 118, 243),
        // Tuliyollal
        new(1185, 962, 124, 141, "", By.Ferry), new(1185, 1187, -279, 86), new(1185, 1188, -311, 130), new(1185, 1188, 167, 163), new(1185, 1189, -429, -14), new(1185, 1190, 51, -444),
        // Solution Nine
        new(1186, 1191, -1, 302),
        // Wolves' Den Pier
        new(250, 135, 82, 42, "Moraby Drydocks Landing", By.Boat),
        // Middle La Noscea
        new(134, 129, -44, 162, "Zephyr Gate"), new(134, 135, 208, 288, "La Thagran Checkpoint"), new(134, 137, -165, -734), new(134, 138, -374, -602),
        // Central Shroud
        new(148, 132, -239, -306, "White Wolf Gate"), new(148, 132, 127, -299, "Blue Badger Gate"), new(148, 152, 416, -233), new(148, 153, 161, 551), new(148, 154, -503, -363),
        // Western Thanalan
        new(140, 129, -572, -304, "Ferry Docks", By.Ferry), new(140, 130, 481, 163, "Gate of the Sultana"), new(140, 141, 265, -16),
        // Central Thanalan
        new(141, 130, -118, 344, "Gate of Nald"), new(141, 131, 0, 560, "Gate of Thal"), new(141, 140, -414, 100), new(141, 145, 455, -189), new(141, 146, 230, 664, "Sagolii Gate"), new(141, 147, -28, -504),
        // Lower La Noscea
        new(135, 128, -51, 116, "Tempest Gate"), new(135, 134, 226, -346), new(135, 137, 570, -527), new(135, 137, 695, -390), new(135, 138, -84, 850, "Candlekeep Quay", By.Boat), new(135, 250, 416, 696, "Moraby Drydocks Landing", By.Boat),
        // North Shroud
        new(154, 133, 456, 196, "Yellow Serpent Gate"), new(154, 148, 7, 519), new(154, 155, -396, 158),
        // East Shroud
        new(152, 133, -652, 91, "Sweetbloom Pier", By.Boat), new(152, 148, -513, 290), new(152, 153, -162, 450), new(152, 612, 33, 401),
        // Eastern Thanalan
        new(145, 141, -564, 342), new(145, 146, -178, 491), new(145, 153, 370, -296),
        // Western La Noscea
        new(138, 129, 305, 380, "Aleport Docks", By.Boat), new(138, 134, 812, 390), new(138, 135, 305, 400, "Aleport Docks", By.Boat), new(138, 139, 411, -12),
        // South Shroud
        new(153, 145, -267, 679), new(153, 148, -368, -244), new(153, 152, 276, -260),
        // Eastern La Noscea
        new(137, 129, 698, 392, "Ferry Docks", By.Boat), new(137, 134, -113, 47), new(137, 135, -132, 740), new(137, 135, 247, 844), new(137, 139, 79, -115),
        // Upper La Noscea
        new(139, 137, 724, 212), new(139, 138, -478, 287), new(139, 180, -344, -18), new(139, 180, 285, -203),
        // Southern Thanalan
        new(146, 141, -431, -430), new(146, 145, -29, -766),
        // Coerthas Central Highlands
        new(155, 154, 10, 582), new(155, 156, -224, 708), new(155, 418, -166, -327),
        // Northern Thanalan
        new(147, 141, 34, 517), new(147, 156, -94, -408),
        // Outer La Noscea
        new(180, 139, -326, -84), new(180, 139, 253, -249),
        // Mor Dhona
        new(156, 147, -413, -100), new(156, 155, 119, -760),
        // Coerthas Western Highlands
        new(397, 398, -844, -653), new(397, 399, -158, 728), new(397, 401, 457, -912), new(397, 418, 465, 895),
        // The Dravanian Forelands
        new(398, 397, 876, 349), new(398, 399, -811, 579), new(398, 400, -693, -840),
        // The Dravanian Hinterlands
        new(399, 397, 768, 514), new(399, 398, 909, 192), new(399, 478, -543, -522), new(399, 478, -232, -638),
        // The Churning Mists
        new(400, 398, 198, 703),
        // The Sea of Clouds
        new(401, 397, -888, -891), new(401, 419, -945, -293), new(401, 419, -809, 164), new(401, 419, -736, 461), new(401, 419, -636, 859),
        // Azys Lla
        new(402, 419, -875, -667),
        // The Fringes
        new(612, 152, -669, -529), new(612, 620, 851, 361), new(612, 635, 483, -551),
        // The Ruby Sea
        new(613, 614, -858, -250), new(613, 622, -730, -858), new(613, 628, 894, 896, "", By.Boat),
        // Yanxia
        new(614, 613, 838, -429), new(614, 622, 514, -870),
        // The Peaks
        new(620, 612, -839, 241), new(620, 621, 591, 426), new(620, 635, -684, -794),
        // The Lochs
        new(621, 620, -779, -19), new(621, 958, 745, 543),
        // The Azim Steppe
        new(622, 613, 544, 700), new(622, 614, -158, 868),
        // Lakeland
        new(813, 815, 531, 866), new(813, 816, -334, -879), new(813, 817, 881, -289), new(813, 819, 831, 406),
        // Kholusia
        new(814, 818, -496, 586), new(814, 819, 806, 276),
        // Amh Araeng
        new(815, 813, -654, -684), new(815, 819, 691, -659),
        // Il Mheg
        new(816, 813, -696, 839),
        // The Rak'tika Greatwood
        new(817, 813, -819, 751),
        // The Tempest
        new(818, 814, 264, -883),
        // Labyrinthos
        new(956, 960, -335, 312), new(956, 962, -30, -827),
        // Thavnair
        new(957, 963, 574, -680),
        // Garlemald
        new(958, 621, -499, 637),
        // Ultima Thule
        new(960, 956, -375, 615),
        // Urqopacha
        new(1187, 1185, 659, -453), new(1187, 1188, 727, 636),
        // Kozama'uka
        new(1188, 1185, -284, -850), new(1188, 1185, 759, 565), new(1188, 1187, -895, 474),
        // Yak T'el
        new(1189, 1185, 28, -667, "Dirigible Landing"),
        // Shaaloani
        new(1190, 1185, 284, 799), new(1190, 1191, -649, -699),
        // Heritage Found
        new(1191, 1186, -293, -861), new(1191, 1190, 650, 747),
    ];
}
