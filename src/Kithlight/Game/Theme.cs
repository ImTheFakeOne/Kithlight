using Kithlight.Core; using Kithlight.Core.Models;
namespace Kithlight.Game;

/// <summary>The four kinds of lettering. Text is for reading, Number for levels and gauges, Title for the head of a window, Grand for names of places and the numbers that fly off a hit.</summary>
public enum Letter { Text, Number, Title, Grand }

/// <summary>How every Kithlight screen is dressed: colours, corners, light, lettering and motion, all in one place. Where things stand is up to the screens themselves.
/// The idea: a room lit by one lantern. Warm charcoal, light falling from above onto the top edge of things, gold only on what you point at or have chosen.</summary>
public static class Theme
{
    // --- Panels ---
    public const uint PanelTop = 0x423E39, PanelLow = 0x25221F, KeyTop = 0x8B8172, KeyLow = 0x5B5348, WellTop = 0x2C2926, WellLow = 0x38342F, TileTop = 0x514B44, TileLow = 0x3B3732, BarTop = 0x5A534A, BarLow = 0x3F3A34, TipTop = 0x2B2825, TipLow = 0x1B1917, Curtain = 0x0F0D0B, Haze = 0x15120F, Night = 0x0A0908;
    /// <summary>The light on a top edge, and the line under a title.</summary>
    public const uint Edge = 0xE9DDC2, Rule = 0xB59A62;
    // --- Lettering ---
    public const uint Ink = 0x26221E, Ink2 = TileLow, Cream = 0xF1EADC, Dim = 0xBDB3A2, Shade = 0x0C0A08;
    // --- Accents. Gold is the one that means "this one"; the others each mean one thing only. ---
    public const uint Gold = 0xEBC67A, GoldDeep = 0x8A6A34, Red = 0xE88873, Green = 0xA0CB7C, Blue = 0x94BFDD, Violet = 0xB8A8DB, Amber = 0xE3B45C, Pale = 0xFBE7B4;
    // --- Gauges ---
    public const uint Life = 0x8FC766, LifeMid = 0xDFAE4C, LifeLow = 0xDB6F58, Stamina = 0x62A3D4, Experience = 0xE0B85E, Trough = 0x0E0C0B;
    // --- Whose it is ---
    public const uint Mine = 0x9CC4DC, Theirs = 0xDE8472, Kin = 0xB9DDF0;
    // --- Names over heads, by what somebody is ---
    public const uint NameWild = 0xF6E6B8, NameStrong = 0xF0BE72, NameFar = 0xEC9078, NameRival = 0xF0A58C, NameFolk = 0xCDE8B4, NameKeeper = 0xC3E2F4, NameRare = 0xFFF2CC, NameElder = 0xF5CF86;
    // --- Marks on the ground: a fifth darker than the light on a screen ---
    public const uint MarkTurn = 0xCCA95C, MarkFriend = 0x86B07C, MarkFoe = 0xC8705A;
    // --- Small pictures: flame, glimmer, aetheryte ---
    public const uint Flame = 0xE8934A, FlameHeart = 0xFBE7B4, Gem = 0xF3DCA0, GemLow = 0xC8963F, Crystal = 0x9CC9E2, CrystalLow = 0x5E9CC4;

    // --- Corners, in layout units ---
    public const float Round = 6, RoundTile = 5, RoundSmall = 4, RoundTiny = 3;
    // --- Light and shade ---
    /// <summary>How solid a panel is; what loose words over the world stand on; the curtain behind the satchel.</summary>
    public const float Solid = .97f, Loose = .76f, Veil = .72f;
    /// <summary>How far a panel's shadow reaches, how far its inner shade, and how far the gold light round a chosen thing.</summary>
    public const float Drop = 16, Inner = 12, Glow = 9;
    /// <summary>Gauges take this much of the height that the layout gives them.</summary>
    public const float Slim = .74f;
    /// <summary>The bar with a window's title on it.</summary>
    public const float TitleBar = 52;
    // --- Motion: everything simply comes up, in this many seconds ---
    public const float FadeIn = .12f;

    // --- Lettering sizes ---
    /// <summary>From these sizes on, words are a title, and then a grand one.</summary>
    public const float TitleFrom = 25.5f, GrandFrom = 44;
    /// <summary>Names and headings, from this size on, carry a little more weight than what is merely read; and how much, for their size.</summary>
    public const float StrongFrom = 17.5f, Weight = .028f;
    /// <summary>The sizes FFXIV's own lettering is drawn in, in pixels. We take the one nearest above what is needed, so that it stays crisp.</summary>
    public static readonly float[][] Cuts = [[12.8f, 16, 18.667f, 24, 48], [13.333f, 16, 18.667f, 24, 48], [24.533f, 30.667f, 45.333f, 90.667f], [30.667f, 61.333f]];
    public static int Cut(Letter l, float px) { var c = Cuts[(int)l]; for (int i = 0; i < c.Length; i++) if (px <= c[i] * 1.05f) return i; return c.Length - 1; }

    // --- Elements ---
    /// <summary>How much of its element a move card takes on. The bar at its side and the sign say the rest.</summary>
    public const float Breath = .07f;
    /// <summary>A colour a step nearer to grey of the same brightness.</summary>
    public static uint Calm(uint c, float by) { float r = c >> 16 & 255, g = c >> 8 & 255, b = c & 255, l = r * .3f + g * .59f + b * .11f; uint Q(float v) => (uint)Math.Clamp(v + (l - v) * by, 0, 255); return Q(r) << 16 | Q(g) << 8 | Q(b); }
    /// <summary>On screens the elements are a fifth calmer than on the kith themselves.</summary>
    public static uint Of(Element e) => Calm(KithModels.ElementColor(e), .2f); public static uint DarkOf(Element e) => Calm(KithModels.ElementDark(e), .2f);
    public static uint Of(Status s) => s switch { Status.Scorched => 0xDB7F52, Status.Blighted => 0x94A654, Status.Chilled => 0x9FCCE4, Status.Frozen => 0x71B2DC, Status.Weary => 0xB59D80, Status.Rooted => 0x84A95C, Status.Fading => 0xC8607A, Status.Mending => 0x95C892, Status.Eager => 0xE8D566, Status.Veiled => 0xC4BCAA, Status.Sheltered => 0xE4C873, _ => 0xAC96DC };
}
