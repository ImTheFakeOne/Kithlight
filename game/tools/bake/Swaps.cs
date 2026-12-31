namespace Bake;
/// <summary>The Keeper's own colours. Each is one shade off the master palette so that a page can find it and put another ramp in its place.</summary>
static class Swaps
{
    public static readonly Dictionary<string, int[]> Base = new();
    static int[] Off(string names) => names.Split(' ').Select(n => { uint c = Pal.Rgb[Pal.Name[n]]; return Pal.Add((c & 255) > 0 ? c - 1 : c + 1); }).ToArray();
    static int[] N(string names) => names.Split(' ').Select(n => Pal.Name[n]).ToArray();
    public static readonly Dictionary<string, (string Name, string Ramp)[]> Choices = new()
    {
        ["skin"] = [("porcelain", "skin2 skin3 skin5 skin6 light"), ("fair", "skin2 skin3 skin4 skin5 skin6"), ("tan", "skin1 skin2 skin3 skin4 skin5"), ("brown", "ink3 skin1 skin2 skin3 skin4"), ("deep", "ink2 earth1 skin1 skin2 skin3"), ("dusk", "ink2 ink3 earth1 skin1 skin2")],
        ["hair"] = [("chestnut", "earth1 wood1 wood2 wood3 skin4"), ("ink", "ink1 ink1 ink2 ink3 stone1"), ("straw", "earth2 gold1 gold2 fire3 fire4"), ("copper", "ink2 roof1 roof2 roof3 roof4"), ("ash", "ink3 stone1 stone2 stone3 stone4"), ("snow", "stone2 stone3 stone4 stone6 light"), ("sea", "ink2 pine2 mint1 mint2 mint3"), ("violet", "ink2 violet1 violet2 violet3 violet4"), ("rose", "rose1 rose1 rose2 rose3 rose4")],
        ["coat"] = [("lake", "ink2 water1 water2 water3 water4"), ("brick", "ink2 roof1 roof2 roof3 roof4"), ("moss", "ink2 grass1 grass2 grass3 grass4"), ("plum", "ink2 violet1 violet2 violet3 violet4"), ("mustard", "earth1 gold1 gold2 fire3 fire4"), ("pine", "ink1 pine1 pine2 pine3 mint2"), ("slate", "ink2 slate1 slate2 slate3 slate4"), ("rose", "ink2 rose1 rose2 rose3 rose4"), ("oat", "earth2 earth3 earth4 earth5 earth6"), ("soot", "ink1 ink2 ink3 stone1 stone2")],
    };
    public static void Prepare()
    {
        foreach (var (k, n) in new[] { ("skin", 1), ("hair", 0), ("coat", 0) }) { var o = Off(Choices[k][n].Ramp); Base[k] = o; Pal.AddRamp("k" + k, [Pal.Name["ink1"], .. o]); }
        // Skin and hair keep a dark line around them that belongs to them too
        Pal.Ramps[Pal.Ramp("kskin")] = [Pal.Name["ink1"], Base["skin"][0], Base["skin"][0], Base["skin"][1], Base["skin"][2], Base["skin"][3], Base["skin"][4]]; Pal.Ramps[Pal.Ramp("khair")] = [Base["hair"][0], Base["hair"][0], Base["hair"][1], Base["hair"][2], Base["hair"][3], Base["hair"][4]]; Pal.Ramps[Pal.Ramp("kcoat")] = [Pal.Name["ink1"], Base["coat"][0], Base["coat"][1], Base["coat"][2], Base["coat"][3], Base["coat"][4]];
    }
}
