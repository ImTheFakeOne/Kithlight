using System.Numerics;
using static Kithlight.Core.Models.MeshBuilder;
namespace Kithlight.Core.Models;

/// <summary>The lanterns: folded paper, glass, straw and silver, each with its own outline and its own light. Order follows Lanterns.All.</summary>
public static partial class KithModels
{
    /// <summary>Lantern + index in Lanterns.All.</summary>
    public const int Lantern = 150;
    /// <summary>The model for a lantern key; anything unknown is a paper lantern.</summary>
    public static int LanternModel(string key) { for (int i = 0; i < Lanterns.All.Count; i++) if (Lanterns.All[i].Key == key) return Lantern + i; return Lantern; }
    static float LanternHeight(int kind) => kind switch { 0 => .36f, 3 => .40f, 5 => .44f, 7 => .37f, 8 => .42f, _ => .40f };

    static void LanternItem(MeshBuilder b, int kind, int parent = 0)
    {
        b.Use(parent); b.Cap = .05f;
        switch (kind) { case 1: Glass(b, parent); break; case 2: Silver(b, parent); break; case 3: Moonlit(b, parent); break; case 4: Dawn(b, parent); break; case 5: Patient(b, parent); break; case 6: Kindred(b, parent); break; case 7: Cradle(b, parent); break; case 8: Everlight(b, parent); break; default: Paper(b, parent); break; }
        b.Cap = .7f; b.Bias = 0;
    }
    /// <summary>A living flame. `over` lifts it in front of the pane it shines through.</summary>
    static void Flame(MeshBuilder b, int parent, Vector3 p, float s, float over, uint outer = 0xFF9A3A, uint inner = 0xFFF6D2)
    {
        float cap = b.Cap; b.Cap = .9f; b.Bias = over; b.Part(parent, p, Anim.Tail, 1.1f, p.X * 9); b.Ball(p + V(0, .10f, 0) * s, V(.105f, .10f, .105f) * s, outer, null, null, 1, 9, 6); b.Limb(p + V(0, .13f, 0) * s, p + V(0, .36f, 0) * s, .103f * s, .006f, outer, outer, 1, 9);
        b.Bias = over + .10f * s; b.Part(parent, p, Anim.Wave, 1.4f, 1 + p.X * 9); b.Ball(p + V(0, .08f, 0) * s, V(.06f, .06f, .06f) * s, inner, null, null, 1, 8, 5); b.Limb(p + V(0, .10f, 0) * s, p + V(0, .23f, 0) * s, .058f * s, .005f, inner, inner, 1, 8); b.Cap = cap; b.Bias = 0; b.Use(parent);
    }
    static void Handle(MeshBuilder b, float y, float w, float h, float r, uint c, uint c2) => b.Tube([V(-w, y, 0), V(-w * .86f, y + h * .6f, 0), V(-w * .42f, y + h * .94f, 0), V(0, y + h, 0), V(w * .42f, y + h * .94f, 0), V(w * .86f, y + h * .6f, 0), V(w, y, 0)], r, r, c, c2, 0, 6);
    /// <summary>A round paper body folded like a concertina: light on every ridge, a warm line in every fold.</summary>
    static void Folds(MeshBuilder b, Vector3 at, float r, float h, int folds, uint ridge, uint fold, uint heart, int sides = 12, float glow = .8f)
    {
        var p = new (float, float, uint, float)[folds * 2 + 1]; for (int i = 0; i < p.Length; i++) { float t = i / (p.Length - 1f), q = t * 2 - 1, wide = MathF.Sqrt(MathF.Max(0, 1 - q * q * .72f)); bool dip = i % 2 == 0; p[i] = (t * h, r * wide * (dip ? .84f : 1.02f), dip ? fold : MathF.Abs(q) < .5f ? heart : ridge, glow); } b.Lathe(p, sides, 0, .1f, at);
    }

    static void Paper(MeshBuilder b, int parent)
    {
        const uint wood = 0x6B3F24, woodl = 0xA06A3C; Folds(b, V(0, .12f, 0), .43f, .72f, 4, 0xFFCF6B, 0xD97F2B, 0xFFE9A8); b.Lathe([(0, .16f, wood, 0), (.03f, .25f, woodl, 0), (.13f, .25f, wood, 0), (.15f, .2f, wood, 0)], 10); b.Lathe([(.82f, .22f, wood, 0), (.84f, .27f, woodl, 0), (.92f, .26f, wood, 0), (.96f, .12f, wood, 0), (.96f, 0, woodl, 0)], 10);
        Flame(b, parent, V(0, .26f, 0), 1.15f, .46f, 0xFF8A2E); Handle(b, .90f, .23f, .28f, .022f, wood, wood);
    }
    static void Glass(MeshBuilder b, int parent)
    {
        const uint iron = 0x24506E, light = 0x5FA9CC, pane = 0x8FDCF2, clear = 0xD8F7FF; b.Lathe([(.13f, .29f, pane, .55f), (.42f, .31f, clear, .7f), (.76f, .29f, pane, .55f)], 6); b.Lathe([(0, .22f, iron, 0), (.05f, .37f, light, 0), (.12f, .37f, iron, 0), (.14f, .30f, iron, 0)], 6); b.Lathe([(.75f, .30f, iron, 0), (.77f, .42f, light, 0), (.81f, .41f, iron, 0), (1.0f, .13f, light, 0), (1.02f, .10f, iron, 0), (1.08f, .10f, light, 0), (1.09f, 0, light, 0)], 6);
        b.Bias = .06f; for (int i = 0; i < 6; i++) { float a = i * MathF.Tau / 6; b.Limb(V(MathF.Sin(a) * .31f, .12f, MathF.Cos(a) * .31f), V(MathF.Sin(a) * .31f, .78f, MathF.Cos(a) * .31f), .026f, .026f, iron, light, 0, 5); } for (int i = 0; i < 6; i++) { float a = (i + .28f) * MathF.Tau / 6; b.Limb(V(MathF.Sin(a) * .30f, .58f, MathF.Cos(a) * .30f), V(MathF.Sin(a + .16f) * .30f, .70f, MathF.Cos(a + .16f) * .30f), .012f, .012f, 0xFFFFFF, 0xFFFFFF, 1, 4); }
        Flame(b, parent, V(0, .18f, 0), 1.35f, .34f, 0xFFA648); b.Bias = 0; b.Ring(V(0, 1.18f, 0), .095f, .022f, iron, Rot(90), 0, 12);
    }
    static void Silver(MeshBuilder b, int parent)
    {
        const uint s0 = 0x8396B2, s1 = 0xEDF3FB, g = 0xFFFFFF; b.Lathe([(.02f, .01f, s1, .3f), (.50f, .30f, g, .75f), (.62f, .33f, g, .85f), (.90f, .13f, 0xCFE0F6, .5f)], 8, 0, .2f); b.Lathe([(-.08f, 0, s0, 0), (0, .045f, s1, 0), (.12f, .085f, s0, 0)], 8, 0, .2f); b.Lathe([(.84f, .17f, s0, 0), (.88f, .22f, s1, 0), (.93f, .18f, s0, 0), (1.06f, .05f, s1, 0), (1.10f, 0, s1, 0)], 8, 0, .2f);
        b.Bias = .05f; for (int i = 0; i < 4; i++) { float a = i * MathF.Tau / 4 + .2f; Vector3 R(float r, float y) => V(MathF.Sin(a) * r, y, MathF.Cos(a) * r); b.Tube([R(.10f, .12f), R(.32f, .50f), R(.36f, .62f), R(.22f, .88f)], .02f, .02f, s0, s1, 0, 5); b.Tube([R(.35f, .58f), R(.50f, .62f), R(.56f, .74f), R(.50f, .84f)], .03f, .01f, s1, s0, 0, 5); }
        b.Bias = .03f; b.Ring(V(0, .59f, 0), .40f, .024f, s1, null, 0, 24); Flame(b, parent, V(0, .40f, 0), 1f, .38f, 0x8CC4FF, 0xFFFFFF); b.Bias = 0; b.Ring(V(0, 1.17f, 0), .08f, .02f, s0, Rot(90), 0, 12);
    }
    static void Moonlit(MeshBuilder b, int parent)
    {
        const uint deep = 0x34246E, mid = 0x7A5BD0, pale = 0xE3D4FF; Vector3 A(float deg, float r = .47f) => V(MathF.Cos(deg * MathF.PI / 180) * r - .02f, .52f + MathF.Sin(deg * MathF.PI / 180) * r, 0);
        foreach (var q in new[] { 1, -1 }) b.Tube([A(180), A(180 - q * 28, .465f), A(180 - q * 56, .45f), A(180 - q * 84, .43f), A(180 - q * 112, .41f), A(180 - q * 134, .40f)], .125f, .012f, mid, deep, .15f, 7); b.Bias = .14f; foreach (var d in new[] { 142f, 180, 218 }) b.Crystal(A(d) - V(0, .05f, 0), A(d) + V(0, .05f, 0), .035f, 0xFFF1C2, 0xFFFFFF, .9f, 4, .5f); b.Bias = 0;
        b.Limb(V(.07f, .72f, 0), V(.07f, .92f, 0), .014f, .014f, deep); int hang = b.Part(parent, V(.07f, .90f, 0), Anim.Wave, .8f); Folds(b, V(.07f, .26f, 0), .235f, .42f, 3, 0xB99BF5, 0x6A48C4, pale, 10, .85f); b.Lathe([(.66f, .12f, deep, 0), (.70f, .15f, mid, 0), (.76f, .05f, deep, 0), (.77f, 0, deep, 0)], 8, 0, 0, V(.07f, 0, 0)); b.Lathe([(.21f, 0, deep, 0), (.215f, .08f, deep, 0), (.27f, .13f, mid, 0)], 8, 0, 0, V(.07f, 0, 0));
        Flame(b, hang, V(.07f, .32f, 0), .72f, .26f, 0xF07CC8, 0xFFF0FF); b.Use(parent); b.Ring(V(-.02f, 1.10f, 0), .07f, .018f, deep, Rot(90), 0, 12);
    }
    static void Dawn(MeshBuilder b, int parent)
    {
        const uint coral = 0xFF7F66, rose = 0xD9486A, gold = 0xFFD66E, base0 = 0x7A2E45; b.Ball(V(0, .44f, 0), V(.31f, .30f, .31f), 0xFFF3B8, 0xFFB45A, null, .95f, 14, 9); b.Lathe([(0, .14f, base0, 0), (.05f, .20f, rose, 0), (.10f, .12f, base0, 0), (.22f, .28f, rose, .2f), (.42f, .40f, coral, .45f)], 16, .16f);
        for (int i = 0; i < 9; i++) { float a = i * MathF.Tau / 9; var o = V(MathF.Sin(a), 0, MathF.Cos(a)); b.Leaf(o * .34f + V(0, .36f, 0), o * .66f + V(0, .74f, 0), V(o.Z, 0, -o.X), .10f, coral, gold, .6f); } for (int i = 0; i < 9; i++) { float a = (i + .5f) * MathF.Tau / 9; var o = V(MathF.Sin(a), 0, MathF.Cos(a)); b.Leaf(o * .34f + V(0, .36f, 0), o * .50f + V(0, .72f, 0), V(o.Z, 0, -o.X), .075f, rose, coral, .35f); }
        Flame(b, parent, V(0, .30f, 0), 1.05f, .40f, 0xFF7A4A); b.Lathe([(.70f, .13f, rose, 0), (.73f, .17f, gold, .2f), (.80f, .06f, rose, 0), (.81f, 0, rose, 0)], 9); Handle(b, .36f, .36f, .64f, .02f, base0, base0); b.Limb(V(0, .80f, 0), V(0, 1.0f, 0), .012f, .012f, base0);
    }
    static void Patient(MeshBuilder b, int parent)
    {
        const uint dark = 0x275238, leaf = 0x5FA85C, paper = 0xBDEB9A, lit = 0xF0FFD0; float y = .06f; b.Lathe([(0, .30f, dark, 0), (.05f, .36f, leaf, 0), (.07f, .30f, dark, 0)], 8); float[] r = [.32f, .25f, .175f], h = [.32f, .27f, .22f];
        for (int i = 0; i < 3; i++)
        {
            b.Lathe([(y, r[i] * .90f, paper, .7f), (y + h[i] * .25f, r[i], lit, .85f), (y + h[i] * .5f, r[i] * .93f, 0x8ED27A, .7f), (y + h[i] * .75f, r[i], lit, .85f), (y + h[i], r[i] * .88f, paper, .7f)], 8); float e = y + h[i]; b.Lathe([(e - .035f, r[i] * 1.42f, leaf, 0), (e - .005f, r[i] * 1.30f, dark, 0), (e + .055f, r[i] * .62f, leaf, 0), (e + .06f, 0, leaf, 0)], 8);
            for (int k = 0; k < 4; k++) { float a = k * MathF.Tau / 4 + MathF.PI / 4; var o = V(MathF.Sin(a), 0, MathF.Cos(a)); b.Limb(o * r[i] * 1.3f + V(0, e - .02f, 0), o * r[i] * 1.62f + V(0, e + .05f, 0), .028f, .008f, leaf, dark, 0, 5); } Flame(b, parent, V(0, y + .01f, 0), h[i] * 2.3f, r[i] * 1.06f, 0xFFB04A); y = e + .035f;
        }
        b.Limb(V(0, y, 0), V(0, y + .12f, 0), .03f, .012f, dark, leaf); b.Ring(V(0, y + .17f, 0), .06f, .018f, dark, Rot(90), 0, 12);
    }
    static void Kindred(MeshBuilder b, int parent)
    {
        const uint wine = 0x7E2448, rose = 0xF08FB4, pale = 0xFFE3EC; b.Tube([V(-.46f, .84f, 0), V(-.40f, .93f, 0), V(-.2f, .93f, 0), V(0, .87f, 0), V(.2f, .93f, 0), V(.40f, .93f, 0), V(.46f, .84f, 0)], .028f, .028f, wine, wine, 0, 6); b.Tube([V(0, .88f, 0), V(0, 1.04f, 0)], .02f, .02f, wine, wine, 0, 6); b.Ring(V(0, 1.10f, 0), .07f, .02f, wine, Rot(90), 0, 12);
        Sides(q =>
        {
            float y = q < 0 ? .16f : .06f, x = q * .30f; int l = b.Part(parent, V(x, .92f, 0), Anim.Wave, .55f, q); b.Limb(V(x, y + .56f, 0), V(x, .93f, 0), .012f, .012f, wine); uint a = q < 0 ? 0xFF9CC0u : 0xF56E8Eu, f = q < 0 ? 0xD0527Eu : 0xB03058u; Folds(b, V(x, y + .07f, 0), .265f, .44f, 3, a, f, pale, 10, .85f); b.Lathe([(y + .49f, .13f, wine, 0), (y + .52f, .16f, rose, 0), (y + .58f, .05f, wine, 0), (y + .59f, 0, wine, 0)], 8, 0, 0, V(x, 0, 0)); b.Lathe([(y, 0, wine, 0), (y + .01f, .09f, wine, 0), (y + .08f, .15f, rose, 0)], 8, 0, 0, V(x, 0, 0));
            b.Limb(V(x, y, 0), V(x, y - .16f, 0), .02f, .05f, wine, rose, 0, 6); Flame(b, l, V(x, y + .13f, 0), .8f, .29f, 0xFF8A5A); b.Use(parent);
        });
        b.Bias = .05f; Sides(q => b.Leaf(V(0, .86f, .02f), V(q * .13f, .74f, .03f), V(q * .5f, .8f, 0), .05f, wine, rose)); b.Bias = 0;
    }
    static void Cradle(MeshBuilder b, int parent)
    {
        const uint straw = 0xD2A65E, dark = 0x7A5228, pale = 0xF0CF8C; b.Ball(V(0, .47f, 0), V(.27f, .33f, .27f), 0xFFF4D0, 0xFFC870, null, .85f, 13, 10); b.Lathe([(0, .20f, dark, 0), (.06f, .35f, straw, 0), (.10f, .34f, dark, 0), (.17f, .46f, pale, 0), (.21f, .44f, dark, 0), (.28f, .52f, straw, 0), (.34f, .50f, pale, 0), (.36f, .40f, dark, 0), (.30f, .25f, dark, 0)], 14, .05f);
        for (int i = 0; i < 16; i++) { float a = i * 2.4f, u = .20f + i % 4 * .045f; var o = V(MathF.Sin(a), 0, MathF.Cos(a)); var s = V(o.Z, 0, -o.X) * (i % 2 == 0 ? 1 : -1); b.Bias = .04f; b.Limb(o * .47f + V(0, u, 0) - s * .16f, o * (.52f + i % 3 * .05f) + V(0, u + .10f + i % 5 * .02f, 0) + s * .15f, .020f, .008f, i % 3 == 0 ? dark : straw, i % 3 == 1 ? pale : straw, 0, 4); }
        b.Bias = 0; Flame(b, parent, V(0, .36f, 0), .95f, .32f, 0xFF9E3C); b.Lathe([(.72f, .19f, dark, 0), (.75f, .22f, straw, 0), (.85f, .06f, pale, 0), (.88f, 0, straw, 0)], 9, .12f); Handle(b, .32f, .47f, .70f, .03f, dark, straw); b.Leaf(V(-.28f, .92f, .02f), V(-.46f, 1.10f, .06f), V(.7f, .7f, 0), .06f, 0x7DB04A, 0xB7D96B);
    }
    static void Everlight(MeshBuilder b, int parent)
    {
        const uint gold = 0xE7B048, cream = 0xFFFBEA, warm = 0xFFE29A; var c = V(0, .56f, 0); b.Ball(c, .20f, cream, warm, 1, 10, 7);
        foreach (var (d, l, w) in new[] { (V(0, 1, 0), .46f, .13f), (V(0, -1, 0), .54f, .13f), (V(1, 0, 0), .46f, .12f), (V(-1, 0, 0), .46f, .12f), (V(0, 0, 1), .46f, .12f), (V(0, 0, -1), .46f, .12f) }) b.Crystal(c + d * .06f, c + d * l, w, cream, warm, .85f, 4, .3f);
        for (int i = 0; i < 8; i++) { var d = Vector3.Normalize(V(i % 2 == 0 ? 1 : -1, i / 2 % 2 == 0 ? 1 : -1, i < 4 ? 1 : -1)); b.Crystal(c + d * .06f, c + d * .33f, .085f, 0xFFEFC0, gold, .6f, 4, .4f); }
        Flame(b, parent, V(0, .44f, 0), .95f, .30f, 0xFFB53E, 0xFFFFFF); b.Bias = 0; b.Part(parent, c, Anim.Orbit, .9f); b.Ring(c, .44f, .020f, gold, Rot(18, 0, 12), .35f, 26); b.Part(parent, c, Anim.Orbit, -.7f, 1); b.Ring(c, .36f, .015f, warm, Rot(-30, 0, -38), .5f, 24); b.Use(parent); b.Ring(V(0, 1.09f, 0), .07f, .02f, gold, Rot(90), 0, 12);
    }
}
