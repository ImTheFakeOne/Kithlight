using System.Numerics;
using static Kithlight.Core.Models.MeshBuilder;
namespace Kithlight.Core.Models;

/// <summary>The people of the story. Each wears the colour in their StoryPerson.Look, and has one habit.</summary>
public static partial class KithModels
{
    /// <summary>Folk + 0 Etta, 1 Maud, 2 Pace, 3 Hodge.</summary>
    public const int Folk = 140;
    public static bool IsFolk(int id) => id is >= Folk and < Folk + 4;
    /// <summary>An old lamp of the Wickway, cold, and the very same lamp alight: swap one for the other to make it blink.</summary>
    public const int RoadLamp = 144, RoadLampLit = 145;
    public static bool IsRoadLamp(int id) => id is RoadLamp or RoadLampLit;
    /// <summary>Something lying about or thrown, that takes up no room: a pickup or a lantern. A road lamp is solid.</summary>
    public static bool IsThing(int id) => id >= Pickup && !IsFolk(id) && !IsRoadLamp(id);
    /// <summary>Tallow, a rival or somebody of the story: walks on two feet.</summary>
    public static bool IsPerson(int id) => id >= Guide && !IsThing(id) && !IsRoadLamp(id);
    static KithMesh Person(MeshBuilder b, int id)
    {
        uint look = Story.People.First(p => p.Model == id).Look; float face = (id - Folk) switch { 0 => Etta(b, look), 1 => Maud(b, look), 2 => Pace(b, look), _ => Hodge(b, look) };
        var m = b.Build(b.Top); m.Face = face; return m;
    }
    /// <summary>Where to sit somebody for a portrait: all of a kith, head and shoulders of a person.</summary>
    public static (Vector3 Camera, Vector3 Aim) Sitting(KithMesh m)
    {
        float h = m.Height + m.Hover; return m.Face > 0 ? (V(0, m.Face + .10f, 1.70f), V(0, m.Face - .03f, 0)) : (V(0, h * .72f, h * 2.6f), V(0, h * .47f, 0));
    }
    static uint Dark(uint c, float k = .62f) => (uint)((c >> 16 & 255) * k) << 16 | (uint)((c >> 8 & 255) * k) << 8 | (uint)((c & 255) * k);

    static uint Mix(uint a, uint z, float t) { uint C(int s) => (uint)((a >> s & 255) * (1 - t) + (z >> s & 255) * t) << s; return C(16) | C(8) | C(0); }

    /// <summary>Head, ears, eyes, brows, nose, mouth and cheeks around `c`. `tilt` lifts the inner ends of the brows, `smile` the corners of the mouth.</summary>
    static void Head(MeshBuilder b, Vector3 c, Vector3 r, uint skin, uint iris, uint brow, float eye, float nose, float tilt, float smile)
    {
        uint shade = Dark(skin, .86f); b.Ball(c, r, skin, shade, null, 0, 12, 7); Vector3 On(float x, float y, float o = 1) => c + V(x * r.X, y * r.Y, r.Z * o * MathF.Sqrt(MathF.Max(0, 1 - x * x - y * y)));
        Sides(q =>
        {
            b.Ball(c + V(q * r.X * .99f, -.02f, -.01f), V(.028f, .045f, .035f), shade, null, null, 0, 6, 4); b.Bias = .04f; b.Ball(On(q * .58f, -.32f, .97f), V(.036f, .024f, .014f), Mix(skin, 0xD8503C, .38f), null, Rot(0, q * 35), 0, 6, 3);
            b.Bias = .05f; b.Eye(On(q * .40f, .04f, .98f), eye, V(q * .25f, 0, 1), iris, 1.3f, .1f); b.Tube([On(q * .16f, .42f + tilt, 1.04f), On(q * .40f, .50f, 1.05f), On(q * .64f, .40f, 1.05f)], .016f, .010f, brow, brow, 0, 5); b.Bias = 0;
        });
        b.Bias = .07f; b.Ball(On(0, -.16f, 1.02f), V(nose * .8f, nose, nose), Dark(skin, .93f), null, null, 0, 6, 4); b.Bias = .05f; b.Tube([On(-.26f, -.50f + smile, 1.01f), On(0, -.55f, 1.02f), On(.26f, -.50f + smile, 1.01f)], .010f, .010f, 0x7A3A34, 0x7A3A34, 0, 5); b.Bias = 0;
    }
    static void Boot(MeshBuilder b, Vector3 ankle, float len, uint c) { b.Ball(V(ankle.X, .055f, ankle.Z + len * .42f), V(.075f, .055f, len), c, Dark(c), null, 0, 8, 4); }

    // Etta: always half way out of the door
    static float Etta(MeshBuilder b, uint look)
    {
        const uint skin = 0xE8B48C, hair = 0xA6492B, jacket = 0x2F5563, trousers = 0x5A4238, boot = 0x7B4A2C, brass = 0xC99A4B; int body = b.Part(0, V(0, .78f, -.08f), Anim.Body, 1.5f);
        b.Limb(V(0, .74f, -.12f), V(0, 1.16f, .08f), .175f, .15f, Dark(jacket), jacket, 0, 11); b.Limb(V(0, .80f, -.09f), V(0, .64f, -.13f), .17f, .235f, jacket, Dark(jacket), 0, 11); b.Limb(V(0, 1.14f, .07f), V(0, 1.28f, .14f), .06f, .055f, skin); b.Bias = .04f; b.Ring(V(0, .83f, -.08f), .178f, .022f, boot, Rot(24), 0, 12, 3); b.Bias = 0;
        // Legs: one planted in front and tapping, one already leaving
        int front = b.Part(body, V(.09f, .70f, -.09f), Anim.Leg); b.Limb(V(.09f, .70f, -.09f), V(.11f, .40f, .10f), .085f, .068f, trousers); b.Limb(V(.11f, .40f, .10f), V(.11f, .22f, .08f), .066f, .06f, trousers); b.Part(front, V(.11f, .07f, .06f), Anim.Tap); b.Limb(V(.11f, .28f, .08f), V(.11f, .08f, .08f), .082f, .068f, boot); b.Ring(V(.11f, .27f, .08f), .08f, .018f, look, null, 0, 10, 3); Boot(b, V(.11f, 0, .08f), .14f, boot);
        b.Part(body, V(-.09f, .70f, -.12f), Anim.Leg, 1, 3.14f); b.Limb(V(-.09f, .70f, -.12f), V(-.11f, .42f, -.16f), .085f, .068f, trousers); b.Limb(V(-.11f, .42f, -.16f), V(-.11f, .18f, -.32f), .066f, .055f, trousers);
        // The boot she never did up: a gaping top, its tongue out and laces everywhere
        b.Limb(V(-.11f, .30f, -.30f), V(-.11f, .09f, -.33f), .125f, .07f, Dark(boot, .8f), boot, 0, 9); Boot(b, V(-.11f, 0, -.33f), .14f, boot); b.Leaf(V(-.11f, .19f, -.23f), V(-.12f, .37f, -.08f), V(1, 0, 0), .055f, boot, 0xE2C08E); Sides(q => b.Tube([V(-.11f + q * .03f, .14f, -.20f), V(-.11f + q * .12f, .10f, -.13f), V(-.11f + q * .15f, .012f, -.05f), V(-.11f + q * .24f, .012f, -.02f)], .011f, .009f, 0xF5F0E6, 0xF5F0E6, 0, 4));
        // Arms: one thrown back, one out in front with the lantern
        b.Part(body, V(.17f, 1.12f, .06f), Anim.Leg, .5f, 3.14f); b.Limb(V(.16f, 1.12f, .06f), V(.28f, .94f, -.14f), .068f, .058f, jacket); b.Limb(V(.28f, .94f, -.14f), V(.32f, .90f, -.36f), .058f, .05f, jacket, Dark(jacket)); b.Ball(V(.325f, .895f, -.41f), .05f, skin, null, 0, 7, 4);
        int arm = b.Part(body, V(-.17f, 1.12f, .06f), Anim.Leg, .35f); b.Limb(V(-.16f, 1.12f, .06f), V(-.30f, .98f, .16f), .068f, .058f, jacket); b.Limb(V(-.30f, .98f, .16f), V(-.36f, 1.06f, .38f), .058f, .05f, jacket, Dark(jacket)); b.Ball(V(-.365f, 1.07f, .43f), .05f, skin, null, 0, 7, 4);
        b.Part(arm, V(-.365f, 1.05f, .43f), Anim.Swing, 2); b.Tube([V(-.365f, 1.05f, .43f), V(-.365f, .80f, .44f)], .013f, .013f, boot, boot, 0, 5); b.Limb(V(-.365f, .73f, .44f), V(-.365f, .79f, .44f), .085f, .03f, brass, brass, 0, 9); b.Ball(V(-.365f, .63f, .44f), V(.085f, .105f, .085f), 0xFFF0C0, 0xFFC65A, null, 1, 9, 5); b.Limb(V(-.365f, .51f, .44f), V(-.365f, .54f, .44f), .07f, .08f, Dark(brass), brass, 0, 9);
        // Scarf: a fat turn round the neck, and two ends the wind has
        b.Use(body); b.Bias = .03f; b.Ring(V(0, 1.22f, .11f), .115f, .06f, look, Rot(18), 0, 13, 4); b.Bias = 0;
        // They go back and out to her right, so that they show from in front and in the talk window too.
        int s1 = b.Part(body, V(-.06f, 1.24f, .02f), Anim.Wave, 1); b.Cloth((u, v) => V(-.06f - .22f * v, 1.18f + u * (.13f + v * .04f) + .09f * v, .04f - v * .34f), 2, 4, look, look); b.Part(s1, V(-.28f, 1.33f, -.30f), Anim.Wave, 1.8f, 1); b.Cloth((u, v) => V(-.28f - .28f * v, 1.27f + u * (.17f + v * .05f) + .10f * MathF.Sin(v * 3.6f), -.30f - v * .42f + .05f * MathF.Sin(v * 5)), 2, 5, look, 0xE58A3A);
        b.Part(body, V(-.04f, 1.18f, .02f), Anim.Wave, 1.5f, 2); b.Cloth((u, v) => V(-.05f - .24f * v, 1.10f + u * .13f - .05f * MathF.Sin(v * 4), .02f - v * .46f), 2, 5, look, 0xE58A3A);
        int neck = b.Part(body, V(0, 1.28f, .14f), Anim.Lookout, .9f); int head = b.Part(neck, V(0, 1.28f, .14f), Anim.Head); var c = V(0, 1.42f, .19f); Head(b, c, V(.165f, .185f, .17f), skin, 0x4E9A78, Dark(hair), .040f, .026f, .07f, .12f);
        // Hair blown straight back
        b.Ball(c + V(0, .045f, -.035f), V(.185f, .175f, .18f), hair, Dark(hair, .8f), null, 0, 11, 6); b.Bias = .03f; foreach (var (x, y) in new[] { (-.10f, .13f), (-.02f, .16f), (.07f, .15f) }) b.Limb(c + V(x, y, .10f), c + V(x * 1.5f + .05f, y - .035f, .155f), .05f, .014f, hair); b.Bias = 0;
        b.Part(head, c + V(0, .06f, -.18f), Anim.Tail, .8f); foreach (var (x, y, z) in new[] { (0f, .16f, -.46f), (.10f, .05f, -.42f), (-.10f, .07f, -.44f), (0f, -.05f, -.36f) }) b.Limb(c + V(x * .5f, y * .4f + .03f, -.12f), c + V(x, y, z), .095f, .012f, hair, 0xC9683C);
        return 1.42f;
    }

    // Maud: wide as a doorway, and as easy to move
    static float Maud(MeshBuilder b, uint look)
    {
        const uint skin = 0xD9A27E, hair = 0xD8D3CC, apron = 0xF1EADB, wood = 0xC9965A, shoe = 0x4A372C; int body = b.Part(0, V(0, .85f, 0), Anim.Body);
        b.Cap = .02f; b.Limb(V(0, .09f, 0), V(0, .90f, 0), .43f, .27f, Dark(look, .72f), look, 0, 16); b.Cap = .7f; b.Bias = .03f; b.Ring(V(0, .10f, 0), .43f, .03f, Dark(look, .55f), null, 0, 16, 3); b.Bias = 0; b.Ball(V(0, 1.08f, .01f), V(.33f, .27f, .255f), look, Dark(look, .85f), null, 0, 13, 7);
        b.Bias = .05f; b.Cloth((u, v) => { float a = (u - .5f) * 1.9f, r = .470f - v * .165f; return V(MathF.Sin(a) * r, .20f + v * .70f, MathF.Cos(a) * r); }, 6, 3, Dark(apron, .88f), apron); b.Cloth((u, v) => { float a = (u - .5f) * (1.5f - v * .5f), y = .90f + v * .30f, k = MathF.Sqrt(MathF.Max(0, 1 - MathF.Pow((y - 1.08f) / .27f, 2))); return V(MathF.Sin(a) * (.33f * k + .02f), y, .01f + MathF.Cos(a) * (.255f * k + .025f)); }, 5, 3, apron, apron); b.Ring(V(0, .92f, 0), .285f, .024f, Dark(apron, .8f), null, 0, 14, 3); b.Bias = 0; b.Limb(V(0, 1.26f, .02f), V(0, 1.36f, .03f), .09f, .08f, skin);
        Sides(q => { b.Part(body, V(q * .16f, .3f, 0), Anim.Leg, .5f, q > 0 ? 0 : 3.14f); b.Ball(V(q * .17f, .055f, .12f), V(.10f, .055f, .17f), shoe, null, null, 0, 7, 4); });
        // One fist on her hip, holding up the peg bag
        b.Part(body, V(.30f, 1.17f, 0), Anim.Tail, .15f); b.Ball(V(.33f, 1.15f, 0), V(.13f, .12f, .12f), look, Dark(look, .85f), null, 0, 9, 5); b.Limb(V(.36f, 1.12f, 0), V(.54f, .97f, -.02f), .09f, .075f, look); b.Ring(V(.52f, .985f, -.02f), .078f, .026f, apron, Rot(0, 0, 50), 0, 9, 4); b.Limb(V(.53f, .97f, -.02f), V(.36f, .84f, .14f), .07f, .058f, skin); b.Ball(V(.35f, .83f, .16f), .062f, skin, null, 0, 7, 4);
        b.Part(body, V(.40f, .82f, .16f), Anim.Swing, .7f); b.Ball(V(.42f, .60f, .17f), V(.125f, .15f, .10f), 0xC4674E, 0x8E4030, null, 0, 9, 6); b.Limb(V(.42f, .72f, .17f), V(.40f, .80f, .165f), .085f, .055f, 0xC4674E, 0xD98068, 0, 9); for (int i = 0; i < 4; i++) { float a = i * 1.7f; b.Limb(V(.41f + MathF.Sin(a) * .04f, .76f, .17f + MathF.Cos(a) * .04f), V(.41f + MathF.Sin(a) * .085f, .87f, .17f + MathF.Cos(a) * .08f), .016f, .013f, wood, 0xE5BF88, 0, 5); }
        // The other one goes up at dusk by itself
        int arm = b.Part(body, V(-.32f, 1.16f, 0), Anim.Reach, 1.95f); b.Ball(V(-.33f, 1.15f, 0), V(.13f, .12f, .12f), look, Dark(look, .85f), null, 0, 9, 5); b.Limb(V(-.35f, 1.12f, 0), V(-.44f, .92f, .02f), .09f, .078f, look); b.Ring(V(-.435f, .935f, .02f), .08f, .026f, apron, Rot(0, 0, -20), 0, 9, 4); b.Part(arm, V(-.44f, .90f, .02f), Anim.Reach, .55f); b.Limb(V(-.44f, .91f, .02f), V(-.45f, .69f, .10f), .07f, .056f, skin); b.Ball(V(-.45f, .64f, .12f), V(.05f, .065f, .055f), skin, null, null, 0, 7, 4); b.Limb(V(-.45f, .61f, .13f), V(-.445f, .55f, .15f), .022f, .017f, skin, null, 0, 5); b.Limb(V(-.42f, .64f, .15f), V(-.40f, .59f, .17f), .02f, .016f, skin, null, 0, 5);
        b.Part(body, V(0, 1.32f, .02f), Anim.Head, .8f); var c = V(0, 1.47f, .04f); Head(b, c, V(.195f, .185f, .18f), skin, 0x4E7FA0, 0xA9A39C, .037f, .036f, -.12f, -.01f);
        b.Ball(c + V(0, .045f, -.04f), V(.212f, .18f, .185f), hair, Dark(hair, .8f), null, 0, 11, 6); b.Bias = .02f; Sides(q => b.Limb(c + V(q * .02f, .165f, .10f), c + V(q * .17f, .06f, .09f), .045f, .035f, hair)); b.Bias = 0; b.Ball(c + V(0, .25f, -.05f), V(.115f, .095f, .11f), hair, Dark(hair, .75f), null, 0, 10, 6); b.Ring(c + V(0, .19f, -.05f), .085f, .022f, Dark(hair, .7f), null, 0, 10, 3);
        // The peg: a round head, a neck, and two legs astride the knot
        b.Bias = .05f; Vector3 At(float t, float off) => c + V(-.02f + t * .94f - off * .34f, .275f + t * .34f + off * .94f, .055f); b.Ball(At(.17f, 0), .046f, wood, null, 0, 8, 5); b.Limb(At(.14f, 0), At(.07f, 0), .027f, .042f, wood); Sides(q => b.Limb(At(.08f, q * .024f), At(-.13f, q * .040f), .030f, .022f, wood, 0xE5BF88, 0, 6)); b.Bias = 0;
        return 1.50f;
    }

    // Pace: a ruler with opinions
    static float Pace(MeshBuilder b, uint look)
    {
        const uint skin = 0x9A6A4C, hair = 0x2F2A2E, dark = 0x3C4654, brass = 0xC99A4B, paper = 0xF0E4C4, cord = 0xE0644A, strap = 0x6B4A2A; int body = b.Part(0, V(0, .95f, 0), Anim.Body, .4f);
        Sides(q => { b.Part(body, V(q * .08f, .85f, 0), Anim.Leg, .7f, q > 0 ? 0 : 3.14f); b.Limb(V(q * .08f, .85f, 0), V(q * .085f, .10f, 0), .07f, .055f, dark); Boot(b, V(q * .085f, 0, .02f), .14f, 0x2A2430); });
        b.Use(body); b.Cap = .02f; b.Limb(V(0, .24f, 0), V(0, .98f, 0), .235f, .145f, Dark(look, .8f), look, 0, 14); b.Limb(V(0, .98f, 0), V(0, 1.40f, 0), .145f, .17f, look, look, 0, 14); b.Cap = .7f; b.Ball(V(0, 1.40f, 0), V(.225f, .06f, .14f), look, null, null, 0, 11, 5); b.Bias = .03f; b.Ring(V(0, .245f, 0), .235f, .014f, dark, null, 0, 14, 3);
        b.Cloth((u, v) => { float a = (u - .5f) * .34f, r = .243f - v * .09f; return V(MathF.Sin(a) * r, .26f + v * .74f, MathF.Cos(a) * r); }, 2, 2, dark, dark); b.Bias = .05f; Sides(q => b.Leaf(V(q * .02f, 1.02f, .155f), V(q * .13f, 1.43f, .115f), V(1, 0, 0), .05f, Dark(look, .8f), 0xDDE3E8)); for (int i = 0; i < 4; i++) b.Ball(V(.045f, 1.0f - i * .13f, .155f + i * .016f), .017f, brass, null, 0, 6, 4); b.Bias = 0; b.Limb(V(0, 1.40f, 0), V(0, 1.52f, .01f), .075f, .07f, 0xF5F0E6, 0xF5F0E6, 0, 10); b.Bias = .04f; b.Ball(V(0, 1.44f, .10f), V(.05f, .025f, .025f), cord, null, null, 0, 7, 4); b.Bias = 0;
        // The road so far, rolled up
        b.Limb(V(-.24f, .92f, -.21f), V(.27f, 1.80f, -.21f), .068f, .068f, paper, paper, 0, 11); Sides(q => b.Ring(V(.015f, 1.36f, -.21f) + V(.155f, .268f, 0) * q, .072f, .016f, 0x5B7FA6, Rot(0, 0, -30), 0, 10, 3)); b.Tube([V(-.10f, 1.16f, -.15f), V(-.17f, 1.24f, .02f), V(-.06f, 1.38f, .165f), V(.15f, 1.465f, .05f), V(.14f, 1.50f, -.15f)], .016f, .016f, strap, strap, 0, 5);
        // Left hand: for the coat
        int l = b.Part(body, V(.215f, 1.39f, 0), Anim.Tug, .12f); b.Limb(V(.22f, 1.38f, 0), V(.245f, 1.10f, -.02f), .06f, .052f, look); b.Part(l, V(.245f, 1.10f, -.02f), Anim.Tug, 1.95f, -.75f); b.Limb(V(.245f, 1.10f, -.02f), V(.21f, .85f, .03f), .053f, .047f, look, Dark(look, .85f)); b.Ring(V(.213f, .87f, .026f), .05f, .012f, dark, Rot(-10), 0, 9, 3); b.Ball(V(.205f, .80f, .04f), V(.036f, .055f, .042f), skin, null, null, 0, 7, 4);
        // Right hand: for the string, which hangs dead straight to a brass weight
        int r = b.Part(body, V(-.215f, 1.39f, 0), Anim.Leg, .2f); b.Limb(V(-.22f, 1.38f, 0), V(-.26f, 1.10f, 0), .06f, .052f, look); b.Limb(V(-.26f, 1.10f, 0), V(-.27f, 1.04f, .25f), .053f, .047f, look, Dark(look, .85f)); b.Ball(V(-.27f, 1.035f, .30f), .046f, skin, null, 0, 7, 4); b.Limb(V(-.27f, 1.03f, .30f), V(-.40f, 1.03f, .30f), .02f, .02f, strap); b.Cap = .05f; b.Limb(V(-.36f, 1.03f, .30f), V(-.43f, 1.03f, .30f), .085f, .085f, cord, cord, 0, 12); foreach (float x in new[] { -.355f, -.437f }) b.Limb(V(x - .006f, 1.03f, .30f), V(x + .006f, 1.03f, .30f), .115f, .115f, brass, brass, 0, 14); b.Cap = .7f;
        b.Part(r, V(-.395f, 1.03f, .385f), Anim.Swing, .25f); b.Tube([V(-.395f, 1.03f, .385f), V(-.395f, .20f, .385f)], .009f, .009f, cord, cord, 0, 4); b.Crystal(V(-.395f, .24f, .385f), V(-.395f, .07f, .385f), .038f, brass, 0xFFE0A0, 0, 6, .3f);
        b.Part(body, V(0, 1.52f, .01f), Anim.Head, .5f); var c = V(0, 1.66f, .02f); Head(b, c, V(.135f, .19f, .155f), skin, 0x7C6A3A, hair, .032f, .028f, .02f, .0f); b.Bias = .07f; b.Limb(c + V(0, .02f, .155f), c + V(0, -.045f, .195f), .018f, .026f, Dark(skin, .95f)); b.Bias = 0;
        // Spectacles as round as wheels, and hair ruled down the side
        b.Bias = .14f; Sides(q => { b.Ring(c + V(q * .062f, .005f, .168f), .052f, .0085f, brass, Rot(90, q * 8), 0, 15, 3); b.Tube([c + V(q * .112f, .012f, .15f), c + V(q * .142f, .015f, .02f)], .006f, .006f, brass, brass, 0, 4); }); b.Limb(c + V(-.012f, .012f, .178f), c + V(.012f, .012f, .178f), .007f, .007f, brass, null, 0, 4); b.Bias = 0;
        b.Ball(c + V(0, .055f, -.03f), V(.148f, .165f, .155f), hair, null, null, 0, 11, 6); b.Bias = .02f; b.Limb(c + V(.06f, .165f, .09f), c + V(-.11f, .10f, .10f), .045f, .035f, hair); Sides(q => b.Limb(c + V(q * .13f, .06f, .04f), c + V(q * .128f, -.05f, .035f), .028f, .014f, 0x9A9AA2)); b.Bias = 0;
        return 1.66f;
    }

    // Hodge: says good morning to a gatepost, in case
    static float Hodge(MeshBuilder b, uint look)
    {
        const uint skin = 0xE6A582, shirt = 0xEDE4CF, trousers = 0x4E5A4A, straw = 0xE0C076, band = 0x9C3F38, beard = 0x8E5735, wood = 0x6B4A2A, boot = 0x5B3A28; int body = b.Part(0, V(0, .80f, 0), Anim.Body);
        Sides(q => { b.Part(body, V(q * .17f, .46f, 0), Anim.Leg, .8f, q > 0 ? 0 : 3.14f); b.Limb(V(q * .17f, .48f, 0), V(q * .18f, .14f, .01f), .135f, .095f, trousers); b.Limb(V(q * .18f, .20f, .01f), V(q * .18f, .08f, .01f), .105f, .09f, boot, null, 0, 9); Boot(b, V(q * .18f, 0, .04f), .16f, boot); });
        b.Use(body); b.Ball(V(0, .58f, 0), V(.355f, .19f, .31f), trousers, null, null, 0, 13, 5); b.Ball(V(0, .84f, .01f), V(.40f, .385f, .365f), look, Dark(look, .8f), null, 0, 14, 8);
        // Shirt between the edges of a waistcoat that nearly closes
        b.Bias = .04f; b.Cloth((u, v) => { float y = .62f + v * .56f, k = MathF.Sqrt(MathF.Max(.02f, 1 - MathF.Pow((y - .84f) / .39f, 2))), a = (u - .5f) * (.16f + v * v * 1.1f); return V(MathF.Sin(a) * .405f * k, y, .01f + MathF.Cos(a) * .372f * k); }, 4, 5, shirt, shirt); b.Bias = .07f; for (int i = 0; i < 3; i++) { float y = .70f + i * .13f, k = MathF.Sqrt(1 - MathF.Pow((y - .84f) / .385f, 2)); b.Ball(V(0, y, .01f + .375f * k), .024f, 0xE9C46A, null, 0, 7, 5); }
        b.Bias = .03f; b.Ring(V(0, 1.18f, .02f), .15f, .05f, band, Rot(8), 0, 12, 4); b.Limb(V(.03f, 1.15f, .20f), V(.06f, 1.05f, .345f), .045f, .055f, band, 0xC96A58); b.Bias = 0;
        // Free arm, a little out, as if somebody might want helping down
        b.Part(body, V(.33f, 1.05f, 0), Anim.Tail, .35f); b.Ball(V(.34f, 1.03f, 0), .115f, shirt, null, 0, 8, 5); b.Limb(V(.35f, 1.02f, 0), V(.50f, .84f, .04f), .10f, .08f, shirt); b.Limb(V(.50f, .84f, .04f), V(.56f, .72f, .19f), .078f, .06f, shirt, Dark(shirt, .88f)); b.Ball(V(.57f, .70f, .23f), V(.06f, .045f, .07f), skin, null, null, 0, 7, 4);
        // The carrot
        int arm = b.Part(body, V(-.33f, 1.05f, 0), Anim.Tail, .3f, 1); b.Ball(V(-.34f, 1.03f, 0), .115f, shirt, null, 0, 8, 5); b.Limb(V(-.35f, 1.02f, 0), V(-.48f, .84f, .06f), .10f, .08f, shirt); b.Limb(V(-.48f, .84f, .06f), V(-.50f, .86f, .24f), .078f, .06f, shirt, Dark(shirt, .88f)); b.Ball(V(-.505f, .87f, .29f), .062f, skin, null, 0, 7, 4);
        b.Tube([V(-.46f, .66f, .24f), V(-.52f, .95f, .31f), V(-.64f, 1.30f, .40f), V(-.82f, 1.52f, .49f), V(-.96f, 1.58f, .55f)], .020f, .010f, wood, 0x9A7048, 0, 6); b.Part(arm, V(-.96f, 1.58f, .55f), Anim.Swing, 1.8f); b.Tube([V(-.96f, 1.58f, .55f), V(-.96f, 1.32f, .55f)], .007f, .007f, 0xF5F0E6, 0xF5F0E6, 0, 4); for (int i = 0; i < 4; i++) { float a = i * 1.57f; b.Leaf(V(-.96f, 1.27f, .55f), V(-.96f + MathF.Sin(a) * .09f, 1.40f, .55f + MathF.Cos(a) * .09f), V(MathF.Cos(a), 0, -MathF.Sin(a)), .03f, 0x4F8A3A, 0x8DB95F); } b.Limb(V(-.96f, 1.27f, .55f), V(-.96f, 1.03f, .55f), .055f, .012f, 0xF0803C, 0xE0642A, 0, 9);
        // He looks where he thinks they are, which is a bit to the left of it
        int aside = b.Part(body, V(0, 1.18f, .02f), Anim.Turn, .30f); int nod = b.Part(aside, V(0, 1.20f, 0), Anim.Nod, .42f); b.Part(nod, V(0, 1.20f, .02f), Anim.Head, .5f); var c = V(0, 1.35f, .03f); Head(b, c, V(.20f, .185f, .185f), skin, 0x6F4A2A, beard, .036f, .044f, .10f, .14f);
        b.Ball(c + V(0, .03f, -.045f), V(.21f, .16f, .175f), beard, null, null, 0, 10, 5); b.Bias = .03f; b.Ball(c + V(0, -.14f, .055f), V(.165f, .085f, .125f), beard, Dark(beard, .85f), null, 0, 10, 5); b.Bias = .08f; Sides(q => b.Limb(c + V(q * .015f, -.068f, .197f), c + V(q * .12f, -.085f, .155f), .030f, .012f, 0xA66C44, null, 0, 6)); b.Bias = 0;
        var top = c + V(0, .125f, -.01f); b.Ball(top, V(.43f, .030f, .43f), straw, Dark(straw, .75f), Rot(-5), 0, 18, 4); b.Limb(top, top + V(0, .17f, -.02f), .20f, .165f, straw, 0xF0D898, 0, 13); b.Bias = .03f; b.Ring(top + V(0, .045f, 0), .20f, .026f, band, Rot(-5), 0, 13, 3); b.Bias = 0;
        return 1.37f;
    }

    // One of forty. Somebody meant this road to be walked at night, and then nobody did.
    static void RoadLampPost(MeshBuilder b, bool lit)
    {
        const uint wood = 0x5C5048, pale = 0x857A6E, iron = 0x4A4744, rust = 0x7A5440, moss = 0x5F7340, ivy = 0x486B38, leaf = 0x86A354, stone = 0x8A8C88; uint pane = lit ? 0xFFF3CCu : 0x8C9FA6u, deep = lit ? 0xFFB84Au : 0x35424Bu; float glow = lit ? 1 : 0;
        // Foot: a ring of stones the ground has half taken back
        for (int i = 0; i < 6; i++) { float a = i * 1.047f + .3f, r = .17f + .02f * (i % 3); b.Ball(V(MathF.Sin(a) * r, .035f, MathF.Cos(a) * r), V(.085f, .055f + .012f * (i % 2), .07f), i % 2 == 0 ? moss : stone, Dark(stone), Rot(0, i * 60), 0, 7, 4); }
        b.Tube([V(0, 0, 0), V(.02f, .36f, 0), V(.075f, .74f, .01f), V(.155f, 1.04f, .02f)], .075f, .050f, wood, pale, 0, 8); b.Bias = .02f; b.Ring(V(.045f, .55f, .005f), .066f, .014f, rust, Rot(0, 0, -8), 0, 9, 3); b.Bias = 0;
        // Head: tipped the way the post leans, under a hood too big for it
        var o = V(.155f, 1.03f, .02f); var q = Rot(4, 0, -15); Vector3 At(float x, float y, float z) => o + Vector3.Transform(V(x, y, z), q);
        b.Cap = .05f; b.Limb(At(0, 0, 0), At(0, .07f, 0), .05f, .125f, iron, rust, 0, 8); b.Ball(At(0, .195f, 0), V(.105f, .135f, .105f), pane, deep, q, glow, 10, 7); for (int i = 0; i < 4; i++) { float a = i * 1.571f + .785f, x = MathF.Sin(a), z = MathF.Cos(a); b.Tube([At(x * .115f, .06f, z * .115f), At(x * .130f, .19f, z * .130f), At(x * .110f, .33f, z * .110f)], .014f, .014f, iron, iron, 0, 4); }
        b.Limb(At(0, .295f, 0), At(0, .335f, 0), .225f, .205f, Dark(iron, .8f), iron, 0, 8); b.Limb(At(0, .335f, 0), At(-.02f, .455f, 0), .205f, .055f, iron, rust, 0, 8); b.Cap = .7f; b.Ball(At(-.02f, .485f, 0), .034f, rust, null, 0, 7, 4);
        // A crack across the front pane, and one strand of ivy that has got there first
        b.Bias = .03f; if (!lit) b.Tube([At(-.05f, .285f, .085f), At(-.012f, .22f, .110f), At(-.035f, .17f, .108f), At(.02f, .10f, .085f)], .006f, .003f, 0xD5E0E2, 0xD5E0E2, 0, 4); b.Bias = 0;
        Span<Vector3> vine = stackalloc Vector3[12]; for (int i = 0; i < 12; i++) { float t = i / 11f, a = t * 9.5f + .6f, y = t * 1.12f, lean = .155f * MathF.Pow(t, 1.7f), r = .092f - .022f * t + (t > .9f ? .07f : 0); vine[i] = V(lean + MathF.Sin(a) * r, y, .02f * t + MathF.Cos(a) * r); } b.Tube(vine, .018f, .008f, 0x4B4230, ivy, 0, 4);
        for (int i = 0; i < 13; i++) { float t = i / 13f; var p = Vector3.Lerp(vine[(int)(t * 11)], vine[Math.Min(11, (int)(t * 11) + 1)], t * 11 % 1); float a = t * 9.5f + .6f + (i % 2 == 0 ? .5f : -.5f), s = .15f - .06f * t; var d = V(MathF.Sin(a), .35f - .5f * (i % 3) * .5f, MathF.Cos(a)); b.Leaf(p, p + d * s, V(MathF.Cos(a), .15f, -MathF.Sin(a)), s * .42f, ivy, leaf); }
        b.Leaf(At(-.10f, .06f, .10f), At(-.03f, .20f, .135f), V(1, 0, 0), .045f, ivy, leaf); b.Leaf(At(.10f, .33f, .19f), At(.13f, .20f, .22f), V(1, 0, .2f), .045f, ivy, leaf);
        // Long grass, and two toadstools with no idea what it was for
        for (int i = 0; i < 9; i++) { float a = i * .698f + .2f, h = .20f + .07f * (i * 5 % 4); var p = V(MathF.Sin(a) * .20f, 0, MathF.Cos(a) * .20f); b.Leaf(p, p + V(MathF.Sin(a) * .13f, h, MathF.Cos(a) * .13f), V(MathF.Cos(a), 0, -MathF.Sin(a)), .024f, Dark(moss), 0x9DB062); }
        foreach (var (x, z, h) in new[] { (-.17f, .19f, .13f), (-.09f, .25f, .08f) }) { b.Limb(V(x, 0, z), V(x, h, z), .018f, .015f, 0xD9CFBA, null, 0, 5); b.Ball(V(x, h, z), V(.05f, .032f, .05f), 0xA8705A, 0xE6D8C0, null, 0, 7, 4); }
    }
}
