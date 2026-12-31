using System.Numerics; using System.Text.Json;
namespace Bake;
/// <summary>The master palette, and how a model's own colour becomes a place on a ramp.</summary>
static class Pal
{
    public static readonly Dictionary<string, int> Name = new(); public static readonly List<uint> Rgb = new() { 0 }; // 0 is nothing
    public static readonly List<int[]> Ramps = new(); static readonly List<string> rampNames = new();
    static Vector3[] lab = [];
    // Long ramps to shade along. Neighbours are one step of light apart.
    static readonly string[] shade = [
        "stone: ink1 ink2 stone1 stone2 stone3 stone4 stone5 stone6 light", "slate: ink1 ink2 slate1 slate2 slate3 slate4 snow light", "earth: ink1 ink2 earth1 earth2 earth3 earth4 earth5 earth6 light",
        "wood: ink1 ink2 wood1 wood2 wood3 skin4 skin5 skin6", "grass: ink1 pine1 grass1 grass2 grass3 grass4 grass5 grass6 light", "pine: ink1 pine1 pine2 pine3 mint2 mint3 water6 snow", "teal: ink1 pine1 pine2 mint1 mint2 mint3 water6 snow",
        "water: ink1 ink2 water1 water2 water3 water4 water5 water6 snow", "roof: ink1 ink2 roof1 roof2 roof3 roof4 skin5 skin6", "fire: ink2 roof1 roof2 fire1 fire2 fire3 fire4 light", "gold: ink1 ink2 earth1 gold1 gold2 fire3 fire4 light",
        "violet: ink1 ink2 violet1 violet2 violet3 violet4 snow light", "rose: ink1 ink2 rose1 rose2 rose3 rose4 light", "skin: ink1 ink2 skin1 skin2 skin3 skin4 skin5 skin6 light", "ink: ink1 ink1 ink2 ink3 stone1 stone2 stone3", "night: ink1 ink1 violet1 slate1 slate2 slate3 slate4" ];
    public static void Load(string file)
    {
        using var d = JsonDocument.Parse(File.ReadAllText(file)); foreach (var c in d.RootElement.GetProperty("colors").EnumerateObject()) { Name[c.Name] = Rgb.Count; Rgb.Add(Convert.ToUInt32(c.Value.GetString()![1..], 16)); }
        foreach (var s in shade) { var p = s.Split(':'); rampNames.Add(p[0]); Ramps.Add(p[1].Split(' ', StringSplitOptions.RemoveEmptyEntries).Select(n => Name[n]).ToArray()); } lab = Rgb.Select(c => Lab(MeshColor(c))).ToArray();
    }
    public static int Add(uint rgb) { int i = Rgb.IndexOf(rgb); if (i > 0) return i; Rgb.Add(rgb); return Rgb.Count - 1; }
    /// <summary>A new ramp of its own colours, for parts the player may recolour.</summary>
    public static int AddRamp(string name, int[] ix) { int o = rampNames.IndexOf(name); if (o >= 0) return o; rampNames.Add(name); Ramps.Add(ix); return Ramps.Count - 1; }
    public static int Ramp(string name) => rampNames.IndexOf(name);
    public static Vector3 MeshColor(uint h) => new((h >> 16 & 255) / 255f, (h >> 8 & 255) / 255f, (h & 255) / 255f);
    public static uint Hex(Vector3 c) => (uint)MathF.Round(c.X * 255) << 16 | (uint)MathF.Round(c.Y * 255) << 8 | (uint)MathF.Round(c.Z * 255);
    public static Vector3 Lab(Vector3 c)
    {
        float F(float x) => x <= .04045f ? x / 12.92f : MathF.Pow((x + .055f) / 1.055f, 2.4f); float r = F(c.X), g = F(c.Y), b = F(c.Z);
        float l = MathF.Cbrt(.4122214708f * r + .5363325363f * g + .0514459929f * b), m = MathF.Cbrt(.2119034982f * r + .6806995451f * g + .1073969566f * b), s = MathF.Cbrt(.0883024619f * r + .2817188376f * g + .6299787005f * b);
        return new(.2104542553f * l + .7936177850f * m - .0040720468f * s, 1.9779984951f * l - 2.4285922050f * m + .4505937099f * s, .0259040371f * l + .7827717662f * m - .8086757660f * s);
    }
    static readonly Dictionary<uint, (int, int)> known = new();
    /// <summary>The ramp and step nearest to a colour: hue counts more than lightness.</summary>
    public static (int Ramp, int Step) Place(Vector3 c, Dictionary<uint, string>? own)
    {
        lock (known) { uint h = Hex(c); if (own is not null && own.TryGetValue(h, out var o)) { var p = o.Split(':'); return (Ramp(p[0]), int.Parse(p[1])); } if (known.TryGetValue(h, out var k)) return k;
        var a = Lab(c); float best = 1e9f; (int, int) at = default; for (int r = 0; r < shade.Length; r++) for (int s = 0; s < Ramps[r].Length; s++) { var d = lab[Ramps[r][s]] - a; float q = d.X * d.X + 3.2f * (d.Y * d.Y + d.Z * d.Z) + (s < 2 ? .0008f : 0) + (s == Ramps[r].Length - 1 ? .0006f : 0); if (q < best - 1e-7f) { best = q; at = (r, s); } }
        return known[h] = at; }
    }
    public static string RampName(int r) => rampNames[r];
}
