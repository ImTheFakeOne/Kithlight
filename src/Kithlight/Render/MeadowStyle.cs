using System.Numerics; using Kithlight.Core;
namespace Kithlight.Render;

/// <summary>How the meadow looks on one kind of ground. Colours are as they look on screen (sRGB, 0 to 1), lengths in yalms.
/// Own: the colour of these plants, of which Mix is stirred into the ground's own. Foot, Mid, Tip: how many times that bright at the root, half way and at the point. Cap: no brighter than this.
/// Low to High: how tall. Width: a blade at its widest. Blades: in a tuft, close by. Tufts: to a square yalm close by, where Cover is full (32 at most). Dead: the share of straw. Stiff: 1 bends with the wind like grass, less hardly moves.
/// Herb: how many of its herb to a square yalm, in a group. Flower: the same for its flower. Petal, Heart: that one's colours. Seeds: stalks in seed to a square yalm, where they stand.</summary>
readonly record struct MeadowLook(Vector3 Own, float Mix, float Sat, Vector3 Foot, Vector3 Mid, Vector3 Tip, float Cap, float Low, float High, float Width, int Blades, float Tufts, float Dead, float Stiff, float Herb, float Flower, Vector3 Petal, Vector3 Heart, float Seeds);

/// <summary>THE table of the meadow's looks. The art director's: nothing about colour, height or shine stands anywhere else. First values: measured from FFXIV's own plants, 1 Jan 2027.
/// Blades, Tufts, Low, High, Herb, Flower and Seeds count when a square is planted, the rest in the very next frame.</summary>
static class MeadowStyle
{
    static Vector3 C(float r, float g, float b) => new(r, g, b);
    /// <summary>One row for each MeadowKind, in its order.</summary>
    public static readonly MeadowLook[] Of =
    [
        default, // None: nothing grows
        new(C(.248f, .284f, .106f), .55f, .92f, C(.78f, .82f, .80f), C(1.16f, 1.17f, 1.14f), C(1.66f, 1.60f, 1.72f), .60f, .55f, 1.15f, .0118f, 20, 31, .12f, 1.0f, 1.2f, 5, C(.76f, .72f, .55f), C(.62f, .48f, .20f), .5f), // Lush: palmleaf, creamcup
        new(C(.340f, .300f, .165f), .35f, .90f, C(.78f, .76f, .74f), C(1.20f, 1.15f, 1.05f), C(1.68f, 1.58f, 1.50f), .60f, .55f, 1.15f, .0108f, 20, 30, .35f, 1.1f, .5f, 4, C(.62f, .40f, .34f), C(.50f, .34f, .26f), 1.2f), // Dry: rattlestalk, duskthread
        new(C(.285f, .255f, .155f), .40f, .85f, C(.76f, .76f, .78f), C(1.12f, 1.08f, 1.02f), C(1.52f, 1.42f, 1.28f), .60f, .35f, .80f, .0112f, 19, 30, .28f, .7f, 1.5f, 5, C(.52f, .36f, .48f), C(.36f, .26f, .32f), .5f), // Moor: cushionwort, hookbell
        new(C(.205f, .245f, .110f), .40f, .92f, C(.74f, .76f, .74f), C(1.10f, 1.14f, 1.04f), C(1.48f, 1.52f, 1.30f), .60f, .40f, .90f, .0145f, 17, 30, .12f, .6f, 1.4f, 3, C(.74f, .74f, .68f), C(.58f, .54f, .30f), .3f), // Forest: ribleaf, palestar
        new(C(.300f, .305f, .190f), .40f, .80f, C(.84f, .84f, .84f), C(1.20f, 1.20f, 1.14f), C(1.62f, 1.60f, 1.45f), .60f, .50f, 1.20f, .0118f, 18, 28, .22f, 1.0f, .8f, 3, C(.74f, .70f, .66f), C(.56f, .52f, .44f), .9f), // Shore: saltpaddle, foamhead
        new(C(.345f, .350f, .300f), .45f, .55f, C(.82f, .84f, .86f), C(1.25f, 1.27f, 1.28f), C(1.80f, 1.82f, 1.84f), .74f, .25f, .60f, .0115f, 17, 26, .22f, .5f, .8f, 0, default, default, .5f), // Snow: rimewort
        new(C(.240f, .270f, .190f), .25f, .90f, C(.78f, .80f, .84f), C(1.15f, 1.18f, 1.22f), C(1.58f, 1.60f, 1.66f), .60f, .45f, 1.0f, .0125f, 18, 30, .06f, .9f, .8f, 2, C(.72f, .72f, .72f), C(.40f, .40f, .40f), .4f), // Strange: twistleaf, hollowcap. Its flower takes the ground's colour
    ];
    /// <summary>The ground's colour as far as it counts for plants: never darker and never paler than this, or the grass would be black or white.</summary>
    public const float Darkest = .20f, Palest = .38f;
    /// <summary>A dead blade: this many times the grey of a living one, and no brighter than .50.</summary>
    public static Vector3 Straw = C(1.45f, 1.25f, .85f);
    /// <summary>From clump to clump and from blade to blade: how much brighter or darker, and how far the hue wanders.</summary>
    public static float ClumpTone = .16f, BladeTone = .13f, Hue = .09f;
    /// <summary>The lowest part of every blade that has the plain colour of the ground.</summary>
    public static float Root = .10f;
    /// <summary>Light. Sheen: how much brighter a whole gust is. Through: how much brighter against the sun, and in which colour. Own: how much of the direction is the blade's, the rest is the ground's. Deep and Open: how dark it is at the foot in the thick and at the edge.</summary>
    public static float Sheen = .18f, Through = .45f, Single = .30f, Deep = .62f, Open = .80f; public static Vector3 ThroughColour = C(1.08f, 1.06f, .72f);
    /// <summary>By day nothing is darker than this in its brightest channel.</summary>
    public static float Blackest = .06f;
    /// <summary>In a thicket: how tall the lowest and the highest plants stand, in yalms, though never more than Most times as high as anywhere else.</summary>
    public static float WildLow = 1.45f, WildHigh = 2.15f, WildMost = 2.5f;
}
