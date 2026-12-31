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
        if (int.TryParse(id, out int n) && n < 100) { var m = KithModels.Get(n); return new Rig(m, Kith(n) with { Px = Math.Clamp(KithPixels(m.Height), 22, 92) / m.Height }); }
        return id switch { "tallow" => new Rig(KithModels.Get(100), new Look { Px = 25, Eye = 1.25f, Fat = .012f }), "etta" => new Rig(KithModels.Get(140), Person), "maud" => new Rig(KithModels.Get(141), Person), "pace" => new Rig(KithModels.Get(142), Person), "hodge" => new Rig(KithModels.Get(143), Person with { Lean = .26f, Up = .97f, Eye = 1.3f }), _ when id.StartsWith("keeper") => KeeperOf(id), _ when People.Town.TryGetValue(id, out var w) => new Rig(People.Build(w), Folk), _ => throw new Exception("Nobody called " + id) };
    }
    /// <summary>keeper.shape.hair.pose</summary>
    static Rig KeeperOf(string id) { var p = id.Split('.'); return new Rig(People.Build(People.Keeper(int.Parse(p[1]), p[2], p.Length > 3 ? p[3] : "stand")), Folk with { Own = new() { [People.KSkin] = "kskin:5", [People.KHair] = "khair:3", [People.KHair + 1] = "khair:4", [People.KCoat] = "kcoat:4" } }); }
    static readonly Look Folk = new() { Plain = true, Fat = .004f, Up = .95f, Lean = .40f };
    static readonly Look Person = new() { Head = 1.42f, Tall = .84f, Eye = 1.15f, Fat = .014f, Plain = true };
    static Look Kith(int n) => n switch
    {
        <= 3 => new Look { Head = 1.16f, Eye = 1.12f, Own = new() { [0x7A3B2C] = "roof:3", [0x3E211F] = "roof:1", [0xC97B4E] = "wood:4", [0x8A4A33] = "wood:3" } },
        7 => new Look { Head = 1.42f, Eye = 1.05f }, 8 or 9 => new Look { Head = 1.25f, Eye = 1.2f }, _ => new Look { Head = 1.14f, Eye = 1.12f } };
}
