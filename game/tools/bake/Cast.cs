using System.Numerics; using Kithlight.Core; using Kithlight.Core.Models;
namespace Bake;
/// <summary>Everybody's settings. Ids: a number is a kith, a name is a person.</summary>
static class Cast
{
    static readonly Dictionary<string, Rig> made = new();
    public static Rig Get(string id) => made.TryGetValue(id, out var r) ? r : made[id] = Make(id);
    /// <summary>Small ones are drawn a little larger and giants a little smaller than life.</summary>
    public static float KithPixels(float yalms) => yalms * 24 is var p && p < 30 ? 18 + p * .45f : p < 46 ? p + 1.5f : 47.5f + (p - 46) * .62f;
    static Rig Make(string id)
    {
        if (id.Contains('!')) { var p = id.Split('!'); var g = Get(p[0]); return new Rig(g.M, g.K with { Mood = p[1], Lean = .12f, Up = 1 }); }
        if (int.TryParse(id, out int n) && n < 100) { var m = KithModels.Get(n); var k = Kith(n); return new Rig(m, k with { Px = Math.Clamp(KithPixels(m.Height), 22, 92) * k.Grow / m.Height }); }
        return id switch { "tallow" => new Rig(KithModels.Get(100), new Look { Px = 25, Eye = 1.25f, Fat = .012f }), "etta" => new Rig(KithModels.Get(140), Person), "maud" => new Rig(KithModels.Get(141), Person), "pace" => new Rig(KithModels.Get(142), Person), "hodge" => new Rig(KithModels.Get(143), Person with { Lean = .26f, Up = .97f, Eye = 1.3f }), "cat" => new Rig(People.Cat("stand"), Folk), "cat.sit" => new Rig(People.Cat("sit"), Folk), "cat.sleep" => new Rig(People.Cat("sleep"), Folk), "dog" => new Rig(People.Dog(), Folk), _ when id.StartsWith("keeper") => KeeperOf(id), _ when People.Town.TryGetValue(id, out var w) => new Rig(People.Build(w), Folk), _ => throw new Exception("Nobody called " + id) };
    }
    /// <summary>keeper.shape.hair.pose</summary>
    static Rig KeeperOf(string id) { var p = id.Split('.'); return new Rig(People.Build(People.Keeper(int.Parse(p[1]), p[2], p.Length > 3 ? p[3] : "stand")), Folk with { Own = new() { [People.KSkin] = "kskin:5", [People.KHair] = "khair:3", [People.KHair + 1] = "khair:4", [People.KCoat] = "kcoat:4" } }); }
    static readonly Look Folk = new() { Plain = true, Fat = .004f, Up = .97f, Lean = .29f };
    static readonly Look Person = new() { Head = 1.42f, Tall = .84f, Eye = 1.15f, Fat = .014f, Plain = true, OneTone = true };
    static Look Kith(int n) => n switch
    {
        <= 3 => new Look { Head = 1.16f, Eye = 1.12f, Own = new() { [0x7A3B2C] = "roof:4", [0x3E211F] = "roof:2", [0xC97B4E] = "earth:5", [0x8A4A33] = "wood:3" } },
        12 => new Look { Eye = 1.2f, EyeOut = 1.25f, Own = new() { [0xA39A8E] = "stone:4", [0x6E665E] = "stone:2", [0xC9BFAF] = "stone:5" } }, 13 => new Look { Eye = 1.2f, Own = new() { [0x8F877C] = "stone:4", [0x5A544E] = "stone:2", [0xBDB4A6] = "stone:6" } },
        16 or 17 => new Look { Head = 1.3f, Eye = n == 16 ? .95f : 1.1f, EyeOut = 1.22f, SkipPair = [(0xB9A6DC, 0xF7E7B0)] },
        7 => new Look { Head = 1.42f, Eye = 1.05f, Grow = 1.2f, Solid = [(0x8A6242, 0x7FA848)] }, 15 => new Look { Head = 1.25f, Eye = 1.45f }, 24 => new Look { Head = 1.3f, Eye = 1.35f }, 8 => new Look { Head = 1.32f, Eye = 1.2f, Grow = 1.08f, Solid = [(0x8A6242, 0x7FA848)] }, 9 => new Look { Head = 1.25f, Eye = 1.2f, Solid = [(0x8A6242, 0x7FA848)] }, _ => new Look { Head = 1.14f, Eye = 1.12f } };
}
