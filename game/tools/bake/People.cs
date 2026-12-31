using System.Numerics; using Kithlight.Core.Models; using static Kithlight.Core.Models.MeshBuilder;
namespace Bake;
/// <summary>A person made for forty pixels: large head, plain shapes, one thing to remember them by.</summary>
sealed record Who
{
    public uint Skin = 0xF4C99B, Hair = 0x874A38, Coat = 0x3580B0, Shirt = 0xF6F0DC, Legs = 0x4B4657, Boot = 0x6E4739, Iris = 0x4C5F8F, Trim = 0xF6F0DC;
    public float Tall = 1, Wide = 1, HeadSize = 1, Hem = .30f, Flare = 1.15f, LegGap = .10f; public string Style = "tousled", Hat = "", Pose = "stand"; public string[] Has = [];
    public float Stoop = 0, EyeR = .056f, EyeTall = 1.55f, EyeGap = 1;
}
static class People
{
    static Vector3 D(float deg, float r, float y = 0) => V(MathF.Sin(deg * MathF.PI / 180) * r, y, MathF.Cos(deg * MathF.PI / 180) * r);
    static uint Mul(uint c, float k) => (uint)((c >> 16 & 255) * k) << 16 | (uint)((c >> 8 & 255) * k) << 8 | (uint)((c & 255) * k);
    public static KithMesh Build(Who w)
    {
        var b = new MeshBuilder(); float T = w.Tall, W = w.Wide; bool sit = w.Pose == "sit"; float drop = sit ? -.24f * T : 0; bool Has(string s) => w.Has.Contains(s);
        float hip = .44f * T + drop, neck = .94f * T + drop, sh = .87f * T + drop, hemY = MathF.Max(.06f, w.Hem * T + drop);
        int body = b.Part(0, V(0, hip, 0), Anim.Body);
        // Legs
        Sides(q =>
        {
            b.Part(body, V(q * w.LegGap * W, hip, 0), Anim.Leg, 1, q > 0 ? 0 : MathF.PI); float x = q * w.LegGap * W;
            if (sit) { b.Limb(V(x, hip, 0), V(x * 1.3f, .13f, .24f), .09f, .08f, w.Legs); b.Limb(V(x * 1.3f, .13f, .24f), V(x * 1.4f, .07f, .40f), .08f, .075f, w.Boot); b.Ball(V(x * 1.4f, .10f, .46f), V(.085f, .11f, .07f), w.Boot); return; }
            b.Limb(V(x, hip, 0), V(x, .16f, 0), .092f, .080f, w.Legs); if (Has("waders")) b.Limb(V(x, hip, 0), V(x, .08f, 0), .105f, .092f, w.Boot); else b.Limb(V(x, .19f, 0), V(x, .08f, 0), .092f, .085f, w.Boot);
            b.Ball(V(x, .062f, .045f), V(.092f, .062f, .135f), w.Boot); if (Has("chalk")) { b.Bias = .06f; b.Ball(V(x, .25f, .08f), V(.05f, .04f, .03f), 0xF6F0DC); b.Bias = 0; }
        });
        // Coat: one bell from shoulder to hem
        b.Use(body); b.Cap = .04f; float waist = .19f * W; b.Limb(V(0, hemY, 0), V(0, .60f * T + drop, 0), waist * w.Flare * 1.12f, waist, w.Coat, null, 0, 14); b.Limb(V(0, .60f * T + drop, 0), V(0, sh, 0), waist, .175f * MathF.Sqrt(W), w.Coat, null, 0, 14); b.Cap = .7f; b.Ball(V(0, sh, 0), V(.215f * MathF.Sqrt(W), .085f, .15f), w.Coat);
        if (W > 1.15f) b.Ball(V(0, .60f * T + drop, .02f), V(.24f * W, .22f * T, .215f * W), w.Coat, null, null, 0, 14, 8);
        float front = (W > 1.15f ? .24f * W : waist * 1.02f);
        if (Has("trim")) { b.Bias = .02f; b.Ring(V(0, hemY + .015f, 0), waist * w.Flare * 1.12f, .028f, w.Trim, null, 0, 16, 5); b.Bias = 0; }
        if (Has("belt")) { b.Bias = .03f; b.Ring(V(0, .56f * T + drop, 0), waist * 1.06f, .030f, w.Boot, null, 0, 16, 5); b.Ball(V(0, .56f * T + drop, waist * 1.12f), V(.045f, .04f, .03f), 0xFFBD4A); b.Bias = 0; }
        if (Has("apron"))
        {
            b.Bias = .05f; b.Cloth((u, v) => { float a = (u - .5f) * 2.1f, y = hemY + .03f + v * (.62f * T + drop - hemY - .03f), k = W > 1.15f ? 1 + .1f * MathF.Sin(v * 2.4f) : 1, r = (waist * w.Flare * 1.12f + (waist - waist * w.Flare * 1.12f) * v) * k + (W > 1.15f ? .035f * MathF.Sin(v * 3) + .02f : .02f); return V(MathF.Sin(a) * r, y, MathF.Cos(a) * r); }, 6, 4, w.Trim, w.Trim);
            b.Cloth((u, v) => { float a = (u - .5f) * 1.5f, y = .60f * T + drop + v * .22f * T, r = (W > 1.15f ? .235f * W : waist * 1.05f) * (1 - v * .12f) + .02f; return V(MathF.Sin(a) * r, y, MathF.Cos(a) * r); }, 5, 3, w.Trim, w.Trim); b.Bias = 0;
        }
        if (Has("open")) { b.Bias = .04f; b.Cloth((u, v) => { float a = (u - .5f) * .62f, y = hemY + .04f + v * (sh - hemY - .02f), r = waist * (w.Flare * 1.12f + (1 - w.Flare * 1.12f) * MathF.Min(1, v * 1.6f)) + .018f; return V(MathF.Sin(a) * r, y, MathF.Cos(a) * r); }, 3, 4, w.Shirt, w.Shirt); b.Bias = 0; }
        if (Has("buttons")) { b.Bias = .08f; for (int i = 0; i < 2; i++) b.Ball(V(0, (.55f + i * .15f) * T + drop, front + .01f), V(.028f, .028f, .02f), 0xFFBD4A); b.Bias = 0; }
        if (Has("cape"))
        {
            b.Bias = .06f; b.Cap = .04f; b.Limb(V(0, .665f * T + drop, 0), V(0, neck - .02f, 0), .285f * MathF.Sqrt(W), .115f, w.Coat, null, 0, 14); b.Cap = .7f; b.Bias = .08f; b.Ring(V(0, .675f * T + drop, 0), .285f * MathF.Sqrt(W), .030f, w.Trim, null, 0, 18, 5);
            b.Bias = .13f; b.Ball(V(0, .845f * T + drop, .205f), V(.045f, .048f, .03f), 0xFFBD4A, null, null, .7f); b.Bias = 0;
        }
        if (Has("scarf")) { b.Bias = .05f; b.Ring(V(0, neck - .02f, .01f), .14f, .062f, w.Trim, Rot(6), 0, 14, 5); b.Bias = 0; }
        if (Has("satchel")) { b.Bias = .07f; b.Tube([V(-.15f, sh, .10f), V(0, .70f * T, .23f), V(.20f, .50f * T, .17f)], .026f, .026f, 0x6E4739, 0x6E4739, 0, 5); b.Ball(V(.255f, .44f * T, .05f), V(.07f, .095f, .12f), 0x966544, null, null, 0, 8, 6); b.Bias = 0; }
        if (Has("keys")) { b.Part(body, V(.24f * W, .52f, .12f), Anim.Swing); b.Bias = .10f; b.Ring(V(.23f * W, .46f, .16f), .055f, .018f, 0xFFBD4A, Rot(80, 30), 0, 10, 4); b.Ball(V(.24f * W, .39f, .17f), V(.028f, .045f, .02f), 0xFFBD4A); b.Bias = 0; }
        if (Has("pack"))
        {
            b.Use(body); b.Ball(V(0, .80f, -.27f), V(.23f, .30f, .15f), 0x966544, 0x6E4739, null, 0, 12, 8); b.Limb(V(-.25f, 1.13f, -.27f), V(.25f, 1.13f, -.27f), .085f, .085f, 0x9C3A3C, null, 0, 9); b.Limb(V(-.21f, 1.27f, -.28f), V(.21f, 1.27f, -.28f), .07f, .07f, 0x5F4396, null, 0, 9);
            Sides(q => b.Ball(V(q * .26f, 1.13f, -.27f), V(.018f, .06f, .06f), 0xFFBD4A)); b.Part(body, V(.26f, .82f, -.22f), Anim.Swing, 2); b.Ball(V(.29f, .70f, -.20f), V(.05f, .10f, .10f), 0xA9C5DA, null, null, 0, 9, 6); b.Part(body, V(-.26f, .82f, -.22f), Anim.Swing, 2, 2); b.Ball(V(-.29f, .66f, -.20f), V(.05f, .085f, .085f), 0xC98F36, null, null, 0, 9, 6); b.Bias = .05f; b.Use(body); Sides(q => b.Tube([V(q * .13f, sh + .06f, -.05f), V(q * .15f, .84f, .17f), V(q * .17f, .66f, .14f)], .028f, .026f, 0x6E4739, 0x6E4739, 0, 5)); b.Bias = 0;
        }
        // Arms: (shoulder, elbow, hand) for each pose. -X is the right hand, which carries the light
        float ax = .205f * MathF.Sqrt(W) + (W > 1.15f ? .03f : 0); uint sleeve = Has("bare") ? w.Skin : w.Coat, hand = w.Skin; int rArm = 0; Vector3 rh = default;
        Sides(q =>
        {
            var s = V(q * ax, sh - .02f, 0); Vector3 e, h; bool right = q < 0; float sw = 1;
            (e, h, sw) = (w.Pose, right) switch
            {
                ("hold", true) => (V(q * (ax + .13f), sh + .13f, .10f), V(q * (ax + .10f), sh + .36f, .16f), .0f), ("throw0", true) => (V(q * (ax + .16f), sh + .05f, -.16f), V(q * (ax + .14f), sh + .28f, -.26f), 0), ("throw1", true) => (V(q * (ax + .15f), sh + .12f, -.12f), V(q * (ax + .08f), sh + .36f, -.16f), 0),
                ("throw2", true) => (V(q * (ax + .06f), sh + .04f, .20f), V(q * (ax - .02f), sh - .02f, .42f), 0), ("throw3", true) => (V(q * (ax + .06f), sh - .12f, .16f), V(q * ax, sh - .26f, .30f), 0), ("throw0" or "throw1", false) => (V(q * (ax + .10f), sh - .10f, .14f), V(q * (ax + .04f), sh - .06f, .34f), 0), ("throw2" or "throw3", false) => (V(q * (ax + .12f), sh - .12f, -.12f), V(q * (ax + .14f), sh - .22f, -.24f), 0),
                ("sit", _) => (V(q * (ax + .07f), sh - .18f, .05f), V(q * (ax - .04f), sh - .27f, .24f), 0), ("hug", _) => (V(q * (ax + .06f), sh - .15f, .12f), V(q * .13f, sh - .16f, .34f), 0),
                ("reach", false) => (V(q * (ax + .08f), sh - .10f, .14f), V(q * (ax + .09f), sh + .06f, .30f), .1f), ("stick", true) => (V(q * (ax + .09f), sh - .16f, .06f), V(q * (ax + .09f), sh - .24f, .25f), .15f), ("rod", true) => (V(q * (ax + .08f), sh - .17f, .05f), V(q * (ax + .01f), sh - .02f, .20f), 0), ("hips", _) => (V(q * (ax + .17f), sh - .19f, -.02f), V(q * (ax + .02f), sh - .33f, .10f), .1f),
                ("lamp", true) => (V(q * (ax + .07f), sh - .17f, .05f), V(q * (ax + .10f), sh - .22f, .24f), .2f), ("pockets", _) => (V(q * (ax + .10f), sh - .18f, -.02f), V(q * (ax + .02f), sh - .32f, .08f), .2f), _ => (V(q * (ax + .06f), sh - .18f, .0f), V(q * (ax + .075f), sh - .345f, .05f), right && Has("lantern") ? .38f : .8f)
            };
            int arm = b.Part(body, s, Anim.Leg, sw, q > 0 ? MathF.PI : 0); b.Limb(s, e, .082f, .074f, w.Coat); b.Limb(e, h, .072f, .064f, sleeve); if (Has("cuffs")) { var d = Vector3.Normalize(h - e); b.Bias = .02f; b.Limb(h - d * .06f, h - d * .02f, .078f, .078f, w.Trim); b.Bias = 0; }
            b.Ball(h + Vector3.Normalize(h - e) * .04f, .068f, hand, null, 0, 9, 6); if (right) { rArm = arm; rh = h + Vector3.Normalize(h - e) * .04f; }
            if (!right && Has("trowel")) { b.Limb(h + V(0, 0, .02f), h + V(.02f, -.04f, .16f), .03f, .03f, 0x874A38); b.Leaf(h + V(.02f, -.03f, .14f), h + V(.03f, -.10f, .36f), V(1, 0, 0), .06f, 0xA9C5DA, 0xE6F3FB); }
        });
        if (w.Pose is "stand" or "hold" or "throw0" or "throw1" or "lamp" && Has("lantern")) Lantern(b, rArm, rh, w.Pose is "stand" or "lamp" ? 1 : 1.12f); if (w.Pose == "sit" && Has("lantern")) Lantern(b, 0, V(-.44f, .30f, .22f), 1);
        if (Has("biglantern")) { Lantern(b, body, V(0, sh + .06f, .36f), 1.75f); }
        if (Has("stick")) { b.Use(rArm); b.Limb(V(rh.X, .02f, rh.Z + .03f), rh + V(0, .10f, .02f), .026f, .030f, 0x6E4739, 0x966544); b.Ball(rh + V(0, .12f, .02f), .045f, 0x966544); }
        if (Has("rod")) { b.Use(body); b.Tube([rh + V(0, -.16f, .10f), rh + V(-.02f, .30f, -.16f), rh + V(-.08f, .85f, -.52f), rh + V(-.18f, 1.05f, -.72f)], .026f, .014f, 0x874A38, 0xBD8B57, 0, 5); int fl = b.Part(body, rh + V(-.18f, 1.05f, -.72f), Anim.Swing, 2); b.Limb(rh + V(-.18f, 1.05f, -.72f), rh + V(-.18f, .80f, -.72f), .009f, .009f, 0xF6F0DC); b.Ball(rh + V(-.18f, .76f, -.72f), .045f, 0xD9482F); }
        if (Has("pole")) { b.Use(rArm); b.Limb(V(rh.X, .10f, rh.Z + .03f), V(rh.X, 1.62f, rh.Z + .03f), .024f, .022f, 0x6E4739); b.Ball(V(rh.X, 1.66f, rh.Z + .03f), V(.035f, .06f, .035f), 0xFFE88C, 0xF58432, null, 1); }
        // Head
        float R = .262f * w.HeadSize; int head = b.Part(body, V(0, neck, 0), Anim.Head); var c = V(0, neck + R * 1.06f, .02f + w.Stoop); Vector3 r = V(R, R * .95f, R * .93f); b.Ball(c, r, w.Skin, null, null, 0, 14, 10); Vector3 On(float x, float y, float o = 1) => c + V(x * r.X, y * r.Y, r.Z * o * MathF.Sqrt(MathF.Max(0, 1 - x * x - y * y)));
        Sides(q =>
        {
            b.Use(head); if (w.Style != "hood") b.Ball(c + V(q * r.X * .98f, -.05f * w.HeadSize, -.01f), V(.030f, .048f, .040f) * w.HeadSize, w.Skin, null, null, 0, 6, 4); b.Bias = .05f; b.Eye(On(q * .42f * w.EyeGap, -.10f), w.EyeR * w.HeadSize, V(q * .22f, 0, 1), w.Iris, w.EyeTall, .1f); b.Bias = .04f; b.Ball(On(q * .60f, -.46f, .98f), V(.042f, .028f, .014f) * w.HeadSize, 0xEE8BA8, null, Rot(0, q * 36), 0, 6, 3);
            uint brow = Has("whitebrows") ? 0xF6F0DCu : Mul(w.Hair, .6f); if (Has("whitebrows")) { b.Bias = .12f; b.Limb(On(q * .24f, .27f, 1.04f), On(q * .68f, .12f, 1.06f), .034f, .028f, brow); } else b.Tube([On(q * .24f, .24f, 1.03f), On(q * .44f, .30f, 1.03f), On(q * .64f, .22f, 1.03f)], .012f, .009f, brow, brow, 0, 5); b.Bias = 0;
        });
        b.Bias = .05f; b.Tube([On(-.16f, -.50f, 1.01f), On(0, -.54f, 1.02f), On(.16f, -.50f, 1.01f)], .010f, .010f, 0x8A5040, 0x8A5040, 0, 5); b.Bias = .06f; b.Ball(On(0, -.30f, 1.0f), V(.018f, .014f, .014f), Mul(w.Skin, .86f), null, null, 0, 6, 4); b.Bias = 0;
        if (Has("moustache")) { b.Bias = .10f; Sides(q => b.Limb(On(q * .06f, -.44f, 1.03f), On(q * .52f, -.52f, 1.02f), .046f, .022f, w.Hair)); b.Bias = 0; }
        Hair(b, head, c, r, w); Hat(b, head, c, r, w);
        var m = b.Build(b.Top); return m;
    }
    static uint Lift(uint c) { uint C(int i) => (uint)Math.Min(255, (c >> i & 255) * 1.12f + 22) << i; return C(16) | C(8) | C(0); }
    static void Lantern(MeshBuilder b, int part, Vector3 at, float k)
    {
        b.Part(part, at, Anim.Swing, 1.6f); var o = at - V(0, .20f * k, 0); b.Bias = .05f; b.Ring(at - V(0, .045f * k, 0), .055f * k, .016f * k, 0x8A5A2C, Rot(90), 0, 10, 4); b.Limb(o + V(0, .065f, 0) * k, o + V(0, .115f, 0) * k, .092f * k, .040f * k, 0xC98F36, null, 0, 8); b.Bias = .07f; b.Ball(o, V(.092f, .092f, .092f) * k, 0xFFF7D6, 0xFFE88C, null, 1, 10, 6); b.Bias = .05f; b.Limb(o - V(0, .105f, 0) * k, o - V(0, .075f, 0) * k, .085f * k, .088f * k, 0xC98F36, null, 0, 8);
        if (k > 1.5f) for (int i = 0; i < 6; i++) { b.Bias = .10f; b.Tube([o + D(i * 60 + 30, .085f * k, -.08f * k), o + D(i * 60 + 30, .100f * k), o + D(i * 60 + 30, .085f * k, .08f * k)], .013f * k, .013f * k, 0xC98F36, 0xC98F36, 0, 4); } b.Bias = 0;
    }
    static void Hair(MeshBuilder b, int head, Vector3 c, Vector3 r, Who w)
    {
        uint h = w.Hair, hi = w.Hair == KHair ? KHair + 1 : Lift(w.Hair); b.Use(head); if (w.Style == "none") return; float s = r.X / .262f;
        // The cap of hair sits back so that the face stays open
        void Skull(float low = -.045f, float big = 1.08f) => b.Ball(c + V(0, .045f, low) * s, V(r.X * big, r.Y * 1.04f, r.Z * big), h, null, null, 0, 14, 9);
        void Lock(float x0, float y0, float x1, float y1, float a = .06f, float z = .018f, float o = 1.0f) { Vector3 P(float x, float y, float q) => c + V(x * r.X, y * r.Y, r.Z * q * MathF.Sqrt(MathF.Max(.02f, 1 - MathF.Min(1, x * x + y * y)))); b.Bias = .04f; b.Tube([P(x0, y0, .92f * o), P((x0 + x1) / 2, (y0 + y1) / 2 + .06f, 1.06f * o), P(x1, y1, 1.06f * o)], a * s, z * s, hi, h, 0, 6); b.Bias = 0; }
        switch (w.Style)
        {
            case "tousled": Skull(); Lock(-.1f, .80f, -.72f, .22f, .085f); Lock(.0f, .80f, -.22f, .30f, .085f); Lock(.1f, .80f, .32f, .34f, .085f); Lock(.25f, .78f, .80f, .20f, .080f); foreach (var (x, y, z) in new[] { (-.24f, .20f, -.10f), (-.05f, .31f, -.08f), (.15f, .27f, -.12f), (.29f, .09f, -.12f), (-.12f, .16f, -.32f), (.12f, .10f, -.32f), (-.30f, .02f, -.14f) }) b.Limb(c + V(x * .55f, y * .5f, z * .6f) * s, c + V(x, y + .04f, z) * s, .12f * s, .014f, h); break;
            case "short": Skull(-.05f, 1.05f); Lock(-.55f, .62f, .20f, .52f, .075f, .05f); Lock(.10f, .60f, .70f, .40f, .06f, .03f); break;
            case "bald": b.Ball(c + V(0, -.02f, -.10f) * s, V(r.X * 1.06f, r.Y * .62f, r.Z * .80f), h, null, null, 0, 12, 7); break;
            case "bob": Skull(); b.Ball(c + V(0, -.07f, -.07f) * s, V(r.X * 1.17f, r.Y * .92f, r.Z * .92f), h, null, null, 0, 14, 8); Lock(-.05f, .78f, -.78f, .16f, .09f, .05f); Lock(0, .78f, -.30f, .30f, .085f, .05f); Lock(.05f, .78f, .20f, .32f, .085f, .05f); Lock(.1f, .78f, .72f, .20f, .09f, .05f); Sides(q => b.Limb(c + V(q * .235f, .05f, .08f) * s, c + V(q * .235f, -.16f, .11f) * s, .062f * s, .040f * s, h)); break;
            case "tail": Skull(); Lock(.25f, .75f, -.70f, .24f, .09f, .03f); Lock(.25f, .75f, .10f, .38f, .08f, .03f); Lock(.25f, .75f, .78f, .20f, .075f, .03f); { int t = b.Part(head, c + V(0, .13f, -.22f) * s, Anim.Tail, 1.2f); b.Ball(c + V(0, .15f, -.27f) * s, .055f * s, w.Trim); b.Tube([c + V(0, .15f, -.27f) * s, c + V(0, .16f, -.43f) * s, c + V(0, -.02f, -.50f) * s, c + V(0, -.24f, -.44f) * s], .085f * s, .020f * s, h, h, 0, 8); } break;
            case "braid": Skull(); Lock(0, .80f, -.80f, .16f, .09f, .05f); Lock(0, .80f, .80f, .16f, .09f, .05f); { b.Part(head, c + V(.13f, -.10f, -.12f) * s, Anim.Tail, .5f); var p = c + V(.17f, -.10f, -.08f) * s; for (int i = 0; i < 4; i++) b.Ball(p + V(.025f + i * .008f, -.10f * i, .05f + .045f * MathF.Min(i, 2)) * s, V(.070f - i * .006f, .066f, .066f) * s, h, null, null, 0, 8, 6); b.Ball(p + V(.05f, -.40f, .14f) * s, .040f * s, w.Trim); } break;
            case "bun": Skull(); Lock(0, .80f, -.80f, .18f, .085f, .05f); Lock(0, .80f, .80f, .18f, .085f, .05f); b.Ball(c + V(0, .29f, -.08f) * s, V(.13f, .115f, .125f) * s, h, null, null, 0, 10, 7); break;
            case "curls": Skull(-.05f, 1.05f); for (int i = 0; i < 15; i++) { float a = i * 2.4f, y = .30f - i * .030f, q = MathF.Sqrt(MathF.Max(.02f, 1 - MathF.Pow(y / .36f, 2))); var d = V(MathF.Sin(a) * q, 0, MathF.Cos(a) * q); if (d.Z > .35f && y < .13f) continue; b.Ball(c + V(d.X * r.X * 1.02f, y * .95f, d.Z * r.Z * .98f - .02f), .098f * s, h, null, 0, 8, 6); } foreach (float x in new[] { -.62f, -.2f, .24f, .64f }) b.Ball(c + V(x * r.X, .60f * r.Y - MathF.Abs(x) * .05f, r.Z * .72f), .080f * s, h, null, 0, 8, 6); break;
            case "bunches": Skull(); Lock(0, .80f, -.62f, .30f, .09f, .05f); Lock(0, .80f, -.1f, .36f, .08f, .05f); Lock(0, .80f, .62f, .30f, .09f, .05f); Sides(q => { b.Part(head, c + V(q * .20f, .12f, -.05f) * s, Anim.Tail, .9f, q); b.Ball(c + V(q * .265f, .15f, -.05f) * s, .045f * s, w.Trim); b.Limb(c + V(q * .30f, .16f, -.05f) * s, c + V(q * .40f, -.02f, -.03f) * s, .095f * s, .05f * s, h, null, 0, 8); }); break;
            case "crop": Skull(-.045f, 1.03f); Lock(-.5f, .60f, .55f, .60f, .05f, .05f); break;
        }
    }
    static void Hat(MeshBuilder b, int head, Vector3 c, Vector3 r, Who w)
    {
        b.Use(head); float s = r.X / .262f; var top = c + V(0, .12f, -.02f) * s;
        switch (w.Hat)
        {
            case "headscarf": b.Bias = .05f; b.Ball(c + V(0, .085f, -.065f) * s, V(r.X * 1.10f, r.Y * .96f, r.Z * 1.04f), w.Trim == 0xF6F0DC ? 0xCF5C42u : w.Trim, null, null, 0, 14, 9); b.Bias = 0; b.Ball(c + V(0, -.09f, -.27f) * s, V(.07f, .05f, .05f) * s, 0xCF5C42); Sides(q => b.Leaf(c + V(0, -.09f, -.27f) * s, c + V(q * .13f, -.26f, -.33f) * s, V(1, 0, 0), .05f, 0xCF5C42, 0x9C3A3C)); break;
            case "straw": b.Ball(top + V(0, .02f, 0), V(.42f, .035f, .40f) * s, 0xDCB578, 0xBD8B57, Rot(-9), 0, 18, 5); b.Cap = .4f; b.Limb(top + V(0, .02f, -.01f), top + V(0, .20f, -.04f) * s, .225f * s, .170f * s, 0xDCB578, null, 0, 13); b.Cap = .7f; b.Bias = .02f; b.Ring(top + V(0, .065f, -.015f) * s, .222f * s, .026f * s, w.Trim, Rot(-9), 0, 14, 4); b.Bias = 0; break;
            case "sunhat": b.Limb(top + V(0, -.035f, 0), top + V(0, .06f, -.01f), .40f * s, .24f * s, 0xFFBD4A, null, 0, 16); b.Ball(top + V(0, .06f, -.01f) * s, V(.245f, .165f, .235f) * s, 0xFFBD4A, null, null, 0, 13, 8); b.Bias = .03f; b.Ring(top + V(0, .055f, -.01f) * s, .245f * s, .032f * s, w.Trim, null, 0, 14, 4); b.Bias = 0; break;
            case "cap": b.Ball(top + V(0, .055f, -.03f) * s, V(.285f, .125f, .275f) * s, w.Trim, null, Rot(-6), 0, 13, 7); b.Ball(top + V(0, .00f, .20f) * s, V(.19f, .028f, .13f) * s, w.Trim, null, Rot(10), 0, 10, 5); break;
            case "tophat": b.Ball(top + V(0, .02f, 0), V(.33f, .03f, .32f) * s, 0x343A63, null, Rot(-5), 0, 16, 5); b.Limb(top, top + V(.01f, .27f, -.03f) * s, .215f * s, .235f * s, 0x343A63, null, 0, 13); b.Bias = .02f; b.Ring(top + V(0, .055f, 0) * s, .22f * s, .026f * s, 0xCF5C42, null, 0, 13, 4); b.Bias = 0; break;
            case "glasses": b.Bias = .10f; Sides(q => b.Ring(c + V(q * .10f, .185f, .175f) * s, .060f * s, .014f * s, 0xFFBD4A, Rot(60, q * 14), 0, 10, 4)); b.Bias = 0; break;
        }
    }
    /// <summary>One of forty: a leaning post with a lamp too big for it, a hood of old iron, and the ivy that got there first.</summary>
    public static KithMesh RoadLamp(bool lit)
    {
        const uint wood = 0x6E4739, pale = 0x966544, iron = 0x4B4657, edge = 0x6C6673, leaf = 0x6EA84E, dark = 0x2F6145, stone = 0x928B8C; var b = new MeshBuilder(); uint pane = lit ? 0xFFF7D6u : 0x4C5F8Fu, low = lit ? 0xFFBD4Au : 0x343A63u; float glow = lit ? 1 : 0;
        for (int i = 0; i < 6; i++) b.Ball(D(i * 60 + 20, .20f, .05f), V(.12f, .085f, .10f), i % 2 == 0 ? stone : edge); b.Tube([V(0, 0, 0), V(.02f, .6f, 0), V(.07f, 1.15f, 0), V(.12f, 1.42f, 0)], .092f, .070f, wood, pale, 0, 8); b.Bias = .02f; b.Ring(V(.03f, .62f, 0), .095f, .022f, iron, null, 0, 10, 4); b.Bias = 0; b.Cap = .05f;
        var o = V(.135f, 1.42f, 0); var q = Rot(0, 0, -9); Vector3 At(float x, float y, float z) => o + Vector3.Transform(V(x, y, z), q); b.Limb(At(0, 0, 0), At(0, .07f, 0), .10f, .19f, iron, null, 0, 8); b.Limb(At(0, .07f, 0), At(0, .22f, 0), .175f, .205f, low, lit ? 0xFFE88Cu : pane, glow, 8); b.Limb(At(0, .22f, 0), At(0, .40f, 0), .205f, .185f, pane, null, glow, 8);
        if (lit) { b.Bias = .05f; b.Ball(At(0, .23f, .16f), V(.055f, .10f, .05f), 0xFFF7D6, 0xFFE88C, null, 1); b.Bias = 0; } b.Bias = .04f; for (int i = 0; i < 4; i++) { var d = D(i * 90 + 45, .20f); b.Tube([At(d.X * .93f, .06f, d.Z * .93f), At(d.X * 1.08f, .23f, d.Z * 1.08f), At(d.X, .40f, d.Z)], .024f, .024f, iron, iron, 0, 4); } b.Bias = 0;
        b.Limb(At(0, .39f, 0), At(0, .45f, 0), .29f, .25f, edge, null, 0, 10); b.Limb(At(0, .45f, 0), At(0, .63f, 0), .25f, .07f, iron, null, 0, 10); b.Ball(At(0, .67f, 0), .055f, edge); b.Cap = .7f;
        foreach (var (a, y, s) in new[] { (35f, .30f, .12f), (-40f, .52f, .11f), (50f, .86f, .10f), (-60f, 1.16f, .09f), (170f, .5f, .12f), (200f, .9f, .11f) }) b.Ball(D(a, .10f, y) + V(.05f * y, 0, 0), V(s * .75f, s * .55f, s * .5f), y > .7f ? leaf : dark); foreach (float a in new[] { 40f, -60f, 130f, 215f }) for (int i = -1; i < 2; i++) b.Leaf(D(a, .22f, .02f), D(a + i * 14, .30f, .26f - .05f * MathF.Abs(i)), V(1, 0, 0), .035f, dark, 0xA2C95A);
        var m = b.Build(b.Top); return m;
    }
    /// <summary>Tuppence: stout, grey, and one ear that never got up again. `pose` is stand, sit or sleep.</summary>
    public static KithMesh Cat(string pose)
    {
        const uint fur = 0x928B8C, dark = 0x4B4657, bib = 0xF6F0DC, pink = 0xEE8BA8; var b = new MeshBuilder(); bool sit = pose == "sit", nap = pose == "sleep"; float hip = nap ? .13f : .24f; int body = b.Part(0, V(0, hip, 0), Anim.Body); Vector3 c;
        void Band(Vector3 at, Vector3 r, Quaternion q) { b.Bias = .012f; b.Ball(at, r, dark, null, q, 0, 12, 5); b.Bias = 0; }
        if (nap) { b.Ball(V(0, .15f, -.02f), V(.34f, .17f, .28f), fur, null, null, 0, 14, 8); foreach (float x in new[] { -.02f, .13f }) Band(V(x, .17f, -.05f), V(.030f, .165f, .25f), Rot(0, 0, -x * 60)); b.Tube([V(.28f, .07f, .02f), V(.24f, .07f, .24f), V(.02f, .07f, .32f), V(-.12f, .07f, .30f)], .07f, .06f, fur, dark); c = V(-.18f, .20f, .17f); }
        else if (sit) { b.Ball(V(0, .20f, -.06f), V(.21f, .20f, .22f), fur, null, null, 0, 13, 8); b.Limb(V(0, .26f, -.02f), V(0, .42f, .06f), .175f, .13f, fur, null, 0, 11); b.Bias = .03f; b.Ball(V(0, .34f, .13f), V(.105f, .15f, .085f), bib); b.Bias = 0; Band(V(0, .24f, -.10f), V(.215f, .026f, .20f), Rot(-20)); Sides(q => { b.Part(body, V(q * .07f, .2f, .12f), Anim.Leg); b.Limb(V(q * .075f, .28f, .12f), V(q * .075f, .05f, .15f), .055f, .05f, fur); b.Ball(V(q * .075f, .04f, .17f), V(.055f, .04f, .065f), bib); }); b.Part(body, V(.10f, .08f, -.2f), Anim.Tail, 1.2f); b.Tube([V(.10f, .07f, -.22f), V(.28f, .07f, -.16f), V(.34f, .08f, .02f), V(.27f, .10f, .13f)], .058f, .050f, fur, dark); c = V(0, .58f, .09f); }
        else { b.Ball(V(0, .27f, -.05f), V(.19f, .18f, .31f), fur, null, null, 0, 13, 9); foreach (float z in new[] { -.20f, -.05f, .09f }) Band(V(0, .285f, z), V(.195f - MathF.Abs(z + .05f) * .25f, .175f, .024f), Rot(8)); b.Bias = .03f; b.Ball(V(0, .27f, .22f), V(.11f, .12f, .08f), bib); b.Bias = 0; Sides(q => { for (int i = 0; i < 2; i++) { float z = i == 0 ? .14f : -.22f; b.Part(body, V(q * .11f, .20f, z), Anim.Leg, 1, (i == 0) == (q > 0) ? 0 : MathF.PI); b.Limb(V(q * .11f, .20f, z), V(q * .11f, .05f, z), .060f, .050f, fur); b.Ball(V(q * .11f, .04f, z + .02f), V(.055f, .04f, .068f), bib); } }); b.Part(body, V(0, .32f, -.32f), Anim.Tail, 1.1f); b.Tube([V(0, .32f, -.30f), V(0, .42f, -.44f), V(0, .60f, -.46f), V(.03f, .70f, -.40f)], .052f, .045f, fur, dark); c = V(0, .46f, .27f); }
        int head = b.Part(body, c - V(0, .12f, .04f), Anim.Head); b.Ball(c, V(.205f, .175f, .175f), fur, null, null, 0, 14, 9); b.Bias = .02f; b.Ball(c + V(0, -.075f, .10f), V(.115f, .080f, .085f), bib); b.Bias = .05f; b.Ball(c + V(0, -.03f, .185f), V(.026f, .020f, .02f), pink); b.Limb(c + V(0, .10f, .13f), c + V(0, .165f, .07f), .022f, .022f, dark, null, 0, 5); Sides(q => b.Limb(c + V(q * .075f, .10f, .125f), c + V(q * .085f, .155f, .075f), .018f, .018f, dark, null, 0, 5)); b.Bias = 0;
        b.Crystal(c + V(-.115f, .10f, .0f), c + V(-.165f, .285f, .0f), .085f, fur, dark, 0, 4, .15f, .6f); b.Crystal(c + V(.115f, .10f, .0f), c + V(.185f, .20f, .02f), .085f, fur, dark, 0, 4, .15f, .6f); b.Limb(c + V(.175f, .20f, .03f), c + V(.225f, .135f, .09f), .045f, .015f, dark, null, 0, 6);
        if (nap) Sides(q => { b.Use(head); b.Bias = .06f; b.Limb(c + V(q * .055f, .012f, .168f), c + V(q * .120f, .012f, .140f), .017f, .017f, 0x1D1626, null, 0, 5); b.Bias = 0; }); else Sides(q => { b.Use(head); b.Eye(c + V(q * .092f, .015f, .152f), .056f, V(q * .3f, 0, 1), 0xA2C95A, 1.35f); });
        return b.Build(b.Top);
    }
    /// <summary>Biscuit: a shaggy sandy dog with a neckerchief, all ears.</summary>
    public static KithMesh Dog()
    {
        const uint fur = 0xBD8B57, pale = 0xF1D9A2, ear = 0x6E4739, red = 0xCF5C42; var b = new MeshBuilder(); int body = b.Part(0, V(0, .36f, 0), Anim.Body); b.Ball(V(0, .40f, -.06f), V(.20f, .20f, .36f), fur, pale, null, 0, 13, 9); b.Ball(V(0, .40f, .20f), V(.17f, .20f, .15f), pale); foreach (var (x, z) in new[] { (-.1f, -.3f), (.1f, -.22f), (-.08f, -.1f), (.09f, .02f) }) b.Limb(V(x, .55f, z), V(x * 1.4f, .60f, z - .12f), .07f, .012f, fur);
        Sides(q => { for (int i = 0; i < 2; i++) { float z = i == 0 ? .17f : -.28f; b.Part(body, V(q * .12f, .30f, z), Anim.Leg, 1, (i == 0) == (q > 0) ? 0 : MathF.PI); b.Limb(V(q * .12f, .32f, z), V(q * .12f, .06f, z), .072f, .056f, fur); b.Ball(V(q * .12f, .045f, z + .025f), V(.065f, .045f, .08f), pale); } });
        b.Part(body, V(0, .50f, -.36f), Anim.Tail, 1.6f); b.Tube([V(0, .48f, -.36f), V(0, .62f, -.50f), V(0, .78f, -.50f), V(0, .86f, -.40f)], .065f, .040f, fur, pale); b.Use(body); b.Bias = .03f; b.Ring(V(0, .54f, .22f), .145f, .038f, red, Rot(28), 0, 13, 5); b.Leaf(V(0, .54f, .37f), V(0, .34f, .40f), V(1, 0, 0), .10f, red, red); b.Bias = 0;
        var c = V(0, .72f, .30f); int head = b.Part(body, V(0, .58f, .24f), Anim.Head); b.Ball(c, V(.195f, .175f, .18f), fur, null, null, 0, 13, 9); b.Limb(c + V(0, -.04f, .12f), c + V(0, -.065f, .27f), .095f, .070f, pale, null, 0, 10); b.Bias = .05f; b.Ball(c + V(0, -.03f, .335f), V(.040f, .032f, .03f), 0x2E2238); b.Bias = 0; foreach (float x in new[] { -.07f, .06f }) b.Limb(c + V(x, .13f, .04f), c + V(x * 1.2f, .20f, .12f), .06f, .012f, fur);
        Sides(q => { b.Use(head); b.Eye(c + V(q * .095f, .035f, .150f), .044f, V(q * .3f, 0, 1), 0x966544, 1.3f); b.Part(head, c + V(q * .15f, .10f, 0), Anim.Swing, 1.6f, q); b.Limb(c + V(q * .15f, .10f, 0), c + V(q * .235f, -.07f, .02f), .055f, .075f, ear, null, 0, 8); });
        return b.Build(b.Top);
    }
    public static readonly Dictionary<string, Who> Town = new()
    {
        ["posy"] = new() { Skin = 0xF4C99B, Hair = 0xB9B09F, Coat = 0x4C5F8F, Trim = 0x8A2F63, Boot = 0x4A2F33, Wide = 1.42f, Tall = .94f, Hem = .14f, Flare = 1.12f, Style = "bun", Has = ["apron", "bare", "keys"], Pose = "hips", Iris = 0x4C5F8F, EyeR = .046f, EyeTall = 1.4f },
        ["fitch"] = new() { Skin = 0xDDA277, Hair = 0x4A2F33, Coat = 0x33765A, Legs = 0x6C6673, Boot = 0x4A2F33, Wide = .82f, Tall = 1.17f, Hem = .36f, Style = "short", Hat = "glasses", Has = ["open", "buttons"], Iris = 0xC98F36, EyeTall = 1.9f, EyeR = .048f },
        ["olwen"] = new() { Skin = 0xDDA277, Hair = 0x4A2F33, Coat = 0xDCB578, Legs = 0x6E4739, Wide = 1.14f, Hem = .18f, Flare = 1.2f, Style = "none", Hat = "headscarf", Has = ["apron", "bare"], Iris = 0x5C3336 },
        ["silas"] = new() { Skin = 0xF4C99B, Hair = 0xF6F0DC, Coat = 0xDCD3B8, Shirt = 0x7391B8, Legs = 0x6C6673, Boot = 0x4A2F33, Tall = .98f, Hem = .16f, Flare = 1.1f, Style = "bald", Has = ["whitebrows", "stick", "open"], Pose = "reach", Stoop = .05f, EyeR = .036f, EyeTall = 1.6f, Iris = 0x4C5F8F },
        ["dot"] = new() { Skin = 0xF4C99B, Hair = 0x966544, Coat = 0xFFBD4A, Trim = 0xD9482F, Legs = 0xF4C99B, Boot = 0x9C3A3C, Tall = .62f, Wide = .80f, HeadSize = .92f, Hem = .40f, Flare = 1.35f, Style = "bunches", Has = ["chalk", "bare"], EyeR = .068f, EyeTall = 1.35f, Iris = 0x46844A },
        ["tam"] = new() { Skin = 0x8A5040, Hair = 0x2E2238, Coat = 0x5FB0A0, Legs = 0x966544, Boot = 0x6E4739, Trim = 0xCF5C42, Tall = 1.05f, Hem = .42f, Flare = 1.0f, Style = "short", Hat = "straw", Has = ["waders", "rod"], Pose = "rod", EyeTall = .95f, Iris = 0x5C3336 },
        ["marsh"] = new() { Skin = 0xF4C99B, Hair = 0x9C3A3C, Coat = 0x8F6CC4, Trim = 0x46844A, Legs = 0x4B4657, Boot = 0x33765A, Wide = 1.05f, Hem = .20f, Flare = 1.2f, Style = "short", Hat = "sunhat", Has = ["trowel", "waders", "belt"], EyeR = .056f, EyeTall = 1.0f, Iris = 0x33765A },
        ["pip"] = new() { Skin = 0xDDA277, Hair = 0x5B3032, Coat = 0xCF5C42, Trim = 0xF6F0DC, Legs = 0x343A63, Tall = .70f, Wide = .84f, HeadSize = .95f, Hem = .36f, Style = "tousled", Has = ["biglantern", "trim"], Pose = "hug", EyeR = .066f, EyeTall = 1.6f, Iris = 0x874A38 },
        ["wenna"] = new() { Skin = 0xB97A55, Hair = 0x2E2238, Coat = 0x2F6F72, Trim = 0xFFBD4A, Legs = 0x6E4739, Boot = 0x4A2F33, Tall = 1.04f, Hem = .32f, Style = "braid", Has = ["pack", "belt", "scarf"], EyeR = .060f, EyeTall = 1.2f, EyeGap = 1.08f, Iris = 0x874A38 },
        ["corin"] = new() { Skin = 0x8A5040, Hair = 0x2E2238, Coat = 0x4C5F8F, Trim = 0xFFBD4A, Legs = 0x343A63, Boot = 0x4A2F33, Tall = 1.12f, Hem = .22f, Flare = 1.1f, Style = "crop", Hat = "tophat", Has = ["pole", "trim", "buttons"], Pose = "stick", Iris = 0xBD8B57 },
    };
    // The Keeper: a short cape with a bright hem and a clasp that glows, and a lantern in the right hand
    public static readonly string[] HairStyles = ["tousled", "bob", "tail", "braid", "curls", "crop"];
    public const uint KSkin = 0xDDA276, KHair = 0x874A37, KCoat = 0x3580AF; // one off the master palette, so that they can be found and swapped
    public static Who Keeper(int shape, string hair, string pose) => new() { Skin = KSkin, Hair = KHair, Coat = KCoat, Trim = 0xF6F0DC, Legs = shape == 0 ? 0x4B4657u : 0x6C6673u, Boot = 0x6E4739, Iris = 0x33765A, Wide = shape == 0 ? 1.0f : .90f, Tall = shape == 0 ? 1.0f : .985f, Hem = shape == 0 ? .37f : .25f, Flare = shape == 0 ? 1.05f : 1.42f, LegGap = shape == 0 ? .105f : .092f, Style = hair, Pose = pose, Has = shape == 0 ? ["cape", "lantern", "belt"] : ["cape", "lantern", "belt", "trim"] };
}
