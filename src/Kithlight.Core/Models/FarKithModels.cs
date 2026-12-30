using System.Numerics;
using static Kithlight.Core.Models.MeshBuilder;
namespace Kithlight.Core.Models;

/// <summary>Sculpts 37-51: the kith of the far lands, each found in one expansion's zones only.</summary>
public static partial class KithModels
{
    static void Far(MeshBuilder b, int no)
    {
        switch (no)
        {
            case 37: Snowpip(b); break; case 38: Edelhare(b); break; case 39: Orielight(b); break; case 40: Tussle(b); break; case 41: Haybellow(b); break; case 42: Bathyscamp(b); break; case 43: Peerling(b); break; case 44: Parallizard(b); break;
            case 45: Verdigrove(b); break; case 46: Footnote(b); break; case 47: Arachnotate(b); break; case 48: Moonlumber(b); break; case 49: Wellsprig(b); break; case 50: Lilypaddle(b); break; default: Hailfellow(b); break;
        }
    }
    static Vector3 Turn(float a, float r, float y = 0) => V(MathF.Sin(a) * r, y, MathF.Cos(a) * r);
    static Vector3 Side(float a) => V(MathF.Cos(a), 0, -MathF.Sin(a));
    static void Smile(MeshBuilder b, float y, float z, float w, uint c, float r = .011f) { float was = b.Bias; b.Bias = was + .05f; b.Tube([V(-w, y + w * .45f, z - w * .25f), V(0, y, z), V(w, y + w * .45f, z - w * .25f)], r, r, c, c, 0, 5); b.Bias = was; }

    // 37: a round mountain leveret asleep under one snowdrop
    static void Snowpip(MeshBuilder b)
    {
        const uint fur = 0x9DB0E0, pale = 0xFBFCFF, leaf = 0x4F9A78, tip = 0xA8DDA0, bell = 0xFFFFFF; int bd = b.Part(0, V(0, .2f, 0), Anim.Body, 2); b.Ball(V(0, .30f, -.03f), V(.33f, .28f, .35f), fur, pale, seg: 14, ring: 10); b.Ball(V(0, .24f, .15f), V(.23f, .18f, .20f), pale, null, null, 0, 12, 7);
        Sides(q => { b.Use(bd); b.Eye(V(q * .135f, .35f, .275f), .078f, V(q * .4f, .08f, 1), 0x6FB6E8); b.Bias = .04f; b.Ball(V(q * .20f, .25f, .275f), V(.045f, .028f, .015f), 0xF5AFC0, null, Rot(0, q * 32), .15f, 7, 4); b.Bias = 0; b.Part(bd, V(q * .15f, .10f, .10f), Anim.Leg, 1, q > 0 ? 0 : 3.14f); b.Ball(V(q * .13f, .05f, .22f), V(.07f, .05f, .10f), pale, fur, null, 0, 8, 5); b.Part(bd, V(q * .22f, .10f, -.10f), Anim.Leg, 1, q > 0 ? 3.14f : 0); b.Ball(V(q * .23f, .06f, -.05f), V(.09f, .06f, .17f), pale, fur, null, 0, 8, 5); b.Part(bd, V(q * .12f, .50f, -.02f), Anim.Tail, .5f, q); b.Ball(V(q * .27f, .57f, -.10f), V(.075f, .20f, .035f), leaf, tip, Rot(-24, 0, -q * 52), 0, 9, 7); });
        b.Use(bd); b.Bias = .05f; b.Ball(V(0, .29f, .352f), V(.026f, .019f, .015f), 0x5C6A9A, null, null, 0, 6, 4); b.Bias = 0; Smile(b, .235f, .355f, .040f, 0x5C6A9A, .008f); b.Part(bd, V(0, .28f, -.34f), Anim.Tail, 1.4f); b.Ball(V(0, .30f, -.38f), .095f, pale, fur, 0, 8, 6);
        int st = b.Part(bd, V(0, .55f, -.04f), Anim.Tail, .5f); b.Tube([V(0, .54f, -.06f), V(.01f, .74f, -.10f), V(.02f, .90f, -.03f), V(.02f, .93f, .11f), V(.02f, .87f, .20f)], .024f, .015f, leaf, leaf); b.Leaf(V(.01f, .68f, -.09f), V(-.17f, .88f, -.12f), V(0, .4f, 1), .045f, leaf, tip);
        b.Part(st, V(.02f, .87f, .20f), Anim.Wave, 1.6f); b.Ball(V(.02f, .845f, .21f), V(.045f, .04f, .045f), tip, leaf, null, 0, 8, 5); for (int i = 0; i < 6; i++) { float a = i * MathF.Tau / 6; var c = V(.02f, .82f, .21f); b.Leaf(c + Turn(a, .03f, .01f), c + Turn(a, .140f, -.20f), Side(a), .072f, bell, i % 2 == 0 ? 0xDCF3C8u : bell, .12f); }
    }
    // 38: a sitting hare in a ruff of woolly petals
    static void Edelhare(MeshBuilder b)
    {
        const uint fur = 0x9DB0E0, deep = 0x5F75B4, pale = 0xFBFCFF, leaf = 0x3F8A6C, tip = 0xA8DDA0, wool = 0xFFFDF2, gold = 0xF2C64F; int bd = b.Part(0, V(0, .3f, -.1f), Anim.Body); b.Ball(V(0, .40f, -.16f), V(.29f, .33f, .36f), fur, deep, Rot(-12), 0, 13, 9); b.Ball(V(0, .74f, .02f), V(.215f, .34f, .20f), fur, pale, Rot(10), 0, 12, 9); b.Part(bd, V(0, .36f, -.48f), Anim.Tail, 1.3f); b.Ball(V(0, .36f, -.52f), .125f, wool, fur, 0, 9, 7);
        Sides(q => { b.Part(bd, V(q * .24f, .30f, -.12f), Anim.Leg, .7f, q > 0 ? 0 : 3.14f); b.Ball(V(q * .25f, .33f, -.13f), V(.135f, .24f, .25f), fur, deep, Rot(-20), 0, 10, 7); b.Ball(V(q * .27f, .055f, .06f), V(.085f, .055f, .27f), pale, fur, null, 0, 9, 5); b.Part(bd, V(q * .13f, .70f, .10f), Anim.Leg, .7f, q > 0 ? 3.14f : 0); b.Limb(V(q * .12f, .72f, .12f), V(q * .13f, .36f, .24f), .075f, .05f, fur, pale); b.Limb(V(q * .13f, .36f, .24f), V(q * .125f, .07f, .27f), .05f, .042f, pale); b.Ball(V(q * .125f, .05f, .30f), V(.06f, .05f, .09f), pale, null, null, 0, 8, 5); });
        // the ruff: two rings of petals and a heart of gold buds
        b.Use(bd); for (int ring = 0; ring < 2; ring++) for (int i = 0; i < 9; i++) { float a = (i + ring * .5f) * MathF.Tau / 9, l = ring == 0 ? .44f : .33f; b.Leaf(V(0, 1.02f, .06f) + Turn(a, .10f), V(0, (ring == 0 ? .84f : .94f) + (i % 2) * .03f, .10f) + Turn(a, l), Side(a), .095f, wool, ring == 0 ? 0xD5E3F2u : wool, .05f); }
        b.Bias = .06f; for (int i = 0; i < 7; i++) { float a = i * MathF.Tau / 7; var c = V(0, .80f, .245f); b.Leaf(c, c + V(MathF.Sin(a) * .155f, MathF.Cos(a) * .155f, .035f), V(MathF.Cos(a), -MathF.Sin(a), 0), .048f, wool, wool, .15f); } b.Bias = .10f; for (int i = 0; i < 6; i++) b.Ball(V(MathF.Sin(i * 1.257f) * (i == 5 ? 0 : .038f), .80f + MathF.Cos(i * 1.257f) * (i == 5 ? 0 : .038f), .285f), .026f, gold, 0xB9862C, .2f, 7, 4); b.Bias = 0;
        float hy = 1.27f, hz = .13f; int hd = b.Part(bd, V(0, 1.08f, .06f), Anim.Head); b.Ball(V(0, hy, hz), V(.250f, .230f, .240f), fur, pale, seg: 14, ring: 9); b.Bias = .02f; b.Ball(V(0, hy - .070f, hz + .19f), V(.125f, .095f, .085f), pale, null, null, 0, 10, 6); b.Bias = .07f; b.Ball(V(0, hy - .025f, hz + .275f), V(.032f, .022f, .016f), 0x3C4A80, null, null, 0, 6, 4); b.Bias = .02f; Smile(b, hy - .095f, hz + .275f, .040f, 0x3C4A80, .009f); b.Bias = 0;
        Sides(q => { b.Use(hd); b.Eye(V(q * .145f, hy + .035f, hz + .180f), .086f, V(q * .6f, .05f, 1), 0x8FD8F5); b.Part(hd, V(q * .09f, hy + .18f, hz - .04f), Anim.Tail, .45f, q); b.Ball(V(q * .155f, hy + .50f, hz - .09f), V(.090f, .35f, .038f), leaf, tip, Rot(-9, 0, -q * 11), 0, 10, 8); b.Bias = .04f; b.Leaf(V(q * .105f, hy + .24f, hz - .01f), V(q * .200f, hy + .77f, hz - .10f), V(1, 0, 0), .040f, tip, tip); b.Bias = 0; });
    }
    // 39: a dragonfly leaded like a chapel window, with a rose window for a tail
    static void Orielight(MeshBuilder b)
    {
        const uint lead = 0x3D4760, steel = 0x9AA7BD, rose = 0xE8506F, amber = 0xFFC247, sky = 0x4CC3E0; b.Hover = .40f; float y = .52f; int bd = b.Part(0, V(0, y, 0), Anim.Body, 1.5f); b.Ball(V(0, y, 0), V(.17f, .17f, .21f), steel, lead, seg: 12, ring: 8); b.Ball(V(0, y + .02f, -.20f), V(.13f, .13f, .16f), steel, lead, seg: 10, ring: 7);
        Vector3 T(int i) { float t = i / 8f; return V(0, y + .02f + .62f * t * t, -.30f - .62f * t + .16f * t * t); } int prev = bd; for (int i = 0; i < 8; i++) { prev = b.Part(prev, T(i), Anim.Wave, .5f, i * .4f); float r = .085f - i * .005f; b.Limb(T(i), T(i + 1), r, r * .9f, i % 2 == 0 ? lead : steel); }
        // rose window
        var c = T(8) + V(0, .22f, .06f); var tilt = Rot(82); Vector3 D(float a, float r, float o = 0) => c + Vector3.Transform(V(MathF.Sin(a) * r, o, MathF.Cos(a) * r), tilt); for (int i = 0; i < 8; i++) { float a = i * MathF.Tau / 8, w = MathF.Tau / 16; b.Sheet(D(a, .05f), [D(a - w, .06f), D(a - w, .215f), D(a, .235f), D(a + w, .215f), D(a + w, .06f)], i % 2 == 0 ? rose : sky, i % 2 == 0 ? amber : 0xBDEFF5, .5f); }
        b.Bias = .02f; for (int i = 0; i < 8; i++) { float a = (i + .5f) * MathF.Tau / 8; b.Limb(D(a, .04f), D(a, .22f), .011f, .011f, lead, null, 0, 4); } b.Ring(c, .235f, .024f, lead, tilt, 0, 20, 5); b.Bias = .05f; b.Ball(c, .052f, amber, null, .7f, 8, 6); b.Bias = 0;
        Sides(q =>
        {
            for (int k = 0; k < 2; k++)
            {
                float z0 = k == 0 ? .08f : -.16f, len = k == 0 ? .98f : .80f, up = k == 0 ? .42f : .12f, back = k == 0 ? -.02f : -.42f; int w = b.Part(bd, V(q * .10f, y + .10f, z0), q < 0 ? Anim.WingL : Anim.WingR, .55f, k * 1.2f); var span = V(q * MathF.Cos(up), MathF.Sin(up), back) * len; var chord = V(0, .16f, -.36f) * (k == 0 ? 1 : .95f); var root = V(q * .11f, y + .10f, z0); Vector3 W(float s, float t) => root + span * s + chord * t;
                uint[] pc = [rose, amber, sky, rose, amber]; (float s, float t0, float t1)[] cut = [(.04f, -.04f, .16f), (.30f, .00f, .62f), (.56f, .02f, .82f), (.80f, .05f, .78f), (1.0f, .22f, .52f)];
                for (int i = 0; i < 4; i++) { var (s0, a0, a1) = cut[i]; var (s1, b0, b1) = cut[i + 1]; float m = .5f; Vector3 A(float t) => W(s0, a0 + (a1 - a0) * t); Vector3 B(float t) => W(s1, b0 + (b1 - b0) * t); b.Sheet((A(0) + A(m) + B(0) + B(m)) / 4, [A(0), B(0), B(m), A(m), A(0)], pc[(i + k) % 5], pc[(i + k) % 5], .40f); b.Sheet((A(1) + A(m) + B(1) + B(m)) / 4, [A(m), B(m), B(1), A(1), A(m)], pc[(i + k + 1) % 5], pc[(i + k + 1) % 5], .40f); }
                b.Bias = .02f; b.Tube([W(0, 0), W(.30f, 0), W(.56f, .02f), W(.80f, .05f), W(1, .22f), W(1, .52f), W(.80f, .78f), W(.56f, .82f), W(.30f, .62f), W(.04f, .16f)], .020f, .012f, lead, lead, 0, 5); b.Tube([W(.04f, .06f), W(.30f, .31f), W(.56f, .42f), W(.80f, .415f), W(1, .37f)], .010f, .008f, lead, lead, 0, 4); foreach (int i in new[] { 1, 2, 3 }) b.Limb(W(cut[i].s, cut[i].t0), W(cut[i].s, cut[i].t1), .010f, .010f, lead, null, 0, 4); b.Bias = 0;
            }
            for (int i = 0; i < 3; i++) { b.Part(bd, V(q * .08f, y - .10f, .10f - i * .10f), Anim.Hover, .3f, i); b.Tube([V(q * .08f, y - .12f, .10f - i * .10f), V(q * .17f, y - .20f, .12f - i * .10f), V(q * .13f, y - .31f, .08f - i * .11f)], .020f, .012f, lead, lead, 0, 5); }
        });
        int hd = b.Part(bd, V(0, y, .20f), Anim.Head); b.Ball(V(0, y + .02f, .30f), V(.205f, .180f, .165f), steel, lead, seg: 12, ring: 8); Sides(q => { b.Use(hd); b.Eye(V(q * .140f, y + .06f, .375f), .128f, V(q * .55f, .15f, 1), sky, 1.1f, .4f); b.Tube([V(q * .05f, y + .18f, .36f), V(q * .11f, y + .32f, .44f)], .012f, .008f, lead, amber, 0, 5); }); b.Use(hd); Smile(b, y - .075f, .460f, .044f, lead, .010f);
    }
    // 40: a tumbleweed full of static
    static void Tussle(MeshBuilder b)
    {
        const uint hay = 0xD8BE62, dk = 0x8C6A34, green = 0x8FB24C, slate = 0x4A5175, bolt = 0xFFF07A; int bd = b.Part(0, V(0, .40f, 0), Anim.Body, 2.5f); b.Ball(V(0, .42f, 0), V(.30f, .30f, .29f), hay, dk, seg: 12, ring: 9);
        b.Bias = .02f; foreach (var r in new[] { Rot(58, 25), Rot(118, -30), Rot(96, 34), Rot(80, -36), Rot(90, 0) }) b.Ring(V(0, .42f, 0), .315f, .018f, dk, r, 0, 18, 4); b.Bias = 0;
        const int N = 46; for (int i = 0; i < N; i++) { float yy = 1 - 2 * (i + .5f) / N, t = i * 2.399f, r = MathF.Sqrt(1 - yy * yy); var d = V(r * MathF.Cos(t), yy, r * MathF.Sin(t)); if (d.Z > .60f && MathF.Abs(d.Y) < .72f || d.Y < -.86f) continue; var tan = Vector3.Normalize(Vector3.Cross(V(.3f, 1, .2f), d)); var p = V(0, .42f, 0) + d * .27f; b.Leaf(p, p + d * .20f + tan * .17f, Vector3.Normalize(Vector3.Cross(d, tan)), .040f, i % 5 == 0 ? green : hay, i % 5 == 0 ? 0xC9DD7Au : 0xF3E2A0u); }
        b.Bias = .02f; b.Ball(V(0, .43f, .13f), V(.23f, .19f, .20f), slate, 0x343A58, null, 0, 13, 8); b.Bias = .03f; Sides(q => { b.Eye(V(q * .100f, .455f, .295f), .078f, V(q * .35f, .05f, 1), bolt, 1.15f, .7f); }); Smile(b, .335f, .325f, .038f, 0xE9E2F0, .008f); b.Bias = 0;
        Sides(q => { b.Part(bd, V(q * .13f, .18f, .02f), Anim.Leg, 1.2f, q > 0 ? 0 : 3.14f); b.Limb(V(q * .13f, .18f, .02f), V(q * .15f, .07f, .03f), .045f, .035f, slate); b.Ball(V(q * .15f, .045f, .07f), V(.07f, .045f, .11f), slate, 0x343A58, null, 0, 8, 5); });
        int sp = b.Part(bd, V(0, .70f, 0), Anim.Tail, .8f); Sides(q => b.Tube([V(q * .03f, .68f, 0), V(q * .12f, .80f, .02f), V(q * .06f, .86f, .02f), V(q * .17f, 1.00f, .03f)], .026f, .008f, bolt, 0xFFFFFF, .9f, 5)); b.Use(sp); b.Leaf(V(0, .68f, -.02f), V(-.02f, .94f, -.10f), V(1, 0, 0), .045f, green, 0xC9DD7A);
    }
    // 41: a walking haystack with lightning for horns
    static void Haybellow(MeshBuilder b)
    {
        const uint hay = 0xD8BE62, lt = 0xF3E2A0, dk = 0x8C6A34, green = 0x8FB24C, slate = 0x4A5175, sd = 0x2F3450, bolt = 0xFFF07A; int bd = b.Part(0, V(0, .8f, 0), Anim.Body); Quad(b, bd, .27f, .30f, -.42f, .48f, .15f, .12f, slate, sd, .02f);
        b.Use(bd); b.Ball(V(0, .84f, -.10f), V(.47f, .42f, .66f), hay, dk, seg: 15, ring: 10); b.Ball(V(0, 1.12f, .06f), V(.36f, .28f, .40f), hay, dk, seg: 13, ring: 8);
        // three thatched skirts
        for (int row = 0; row < 3; row++) { int n = 19; for (int i = 0; i < n; i++) { float a = (i + row * .5f) * MathF.Tau / n, y0 = .66f + row * .20f, k = 1.02f - row * row * .055f; var p = V(MathF.Sin(a) * .46f * k, y0, -.10f + MathF.Cos(a) * .64f * k); var e = V(MathF.Sin(a) * .58f * k, y0 - .42f - (i * 7 % 3) * .04f, -.10f + MathF.Cos(a) * .76f * k); b.Bias = row * .02f; b.Leaf(p + V(0, .10f, 0), e, Side(a), .125f, i % 4 == 1 ? lt : hay, i % 3 == 0 ? dk : 0xB08A45); } } b.Bias = 0;
        for (int i = 0; i < 9; i++) { float a = i * 2.4f; var p = V(MathF.Sin(a) * .20f, 1.24f - i * .012f, .10f - i * .07f); b.Leaf(p, p + V(MathF.Sin(a) * .16f, .24f, -.12f), V(MathF.Cos(a), 0, .4f), .05f, i % 2 == 0 ? green : hay, i % 2 == 0 ? 0xC9DD7A : lt); } foreach (var p in new[] { V(-.16f, 1.38f, -.12f), V(.14f, 1.40f, .02f), V(.10f, 1.30f, -.36f) }) { b.Limb(p - V(0, .16f, 0), p, .012f, .010f, green, null, 0, 4); b.Ball(p, V(.065f, .045f, .065f), 0xF0644E, 0xB83A34, null, .1f, 8, 5); }
        b.Part(bd, V(0, .95f, -.72f), Anim.Tail, 1.3f); b.Tube([V(0, .95f, -.70f), V(0, .92f, -.86f), V(0, .70f, -.94f)], .045f, .03f, slate, sd); for (int i = 0; i < 5; i++) { float a = i * MathF.Tau / 5; b.Leaf(V(0, .72f, -.94f), V(0, .42f, -.96f) + Turn(a, .09f), Side(a), .05f, hay, lt); }
        int hd = b.Part(bd, V(0, .98f, .46f), Anim.Head, .8f); b.Ball(V(0, .92f, .64f), V(.27f, .27f, .26f), slate, sd, seg: 13, ring: 9); b.Bias = .02f; b.Ball(V(0, .80f, .82f), V(.185f, .135f, .13f), 0xF0E0C8, 0xC7A98A, null, 0, 12, 7); b.Bias = .08f; Sides(q => b.Ball(V(q * .070f, .825f, .935f), V(.026f, .020f, .014f), sd, null, null, 0, 6, 4)); b.Bias = 0; Smile(b, .735f, .945f, .055f, sd, .010f);
        Sides(q =>
        {
            b.Use(hd); b.Bias = .02f; b.Eye(V(q * .150f, .965f, .845f), .076f, V(q * .45f, .02f, 1), bolt, 1.1f, .8f); b.Bias = 0; b.Leaf(V(q * .22f, 1.02f, .58f), V(q * .52f, .90f, .52f), V(0, 1, .2f), .085f, slate, sd);
            b.Tube([V(q * .14f, 1.12f, .60f), V(q * .46f, 1.20f, .60f), V(q * .42f, 1.40f, .60f), V(q * .74f, 1.52f, .58f), V(q * .68f, 1.72f, .58f), V(q * .88f, 1.98f, .56f)], .092f, .014f, 0xFFDC3A, 0xFFF9B8, .7f, 6);
        });
        // fringe, parted so it can see
        b.Use(hd); b.Bias = .05f; for (int i = -4; i <= 4; i++) { float x = i * .062f, drop = MathF.Abs(i) is 1 or 2 or 3 ? .13f : .22f; b.Leaf(V(x * .8f, 1.21f, .60f), V(x * 1.35f, 1.17f - drop, .84f - MathF.Abs(x) * .3f), V(1, 0, 0), .058f, hay, i % 2 == 0 ? lt : dk); } b.Bias = 0;
    }
    // 42: an octopus who found a diving helmet and never gave it back
    static void Bathyscamp(MeshBuilder b)
    {
        const uint brass = 0xD9A04A, dk = 0x7A4F26, skin = 0xF0705E, pale = 0xFFC9AE, teal = 0x2F8F92; int bd = b.Part(0, V(0, .50f, 0), Anim.Body, 1.5f); b.Ball(V(0, .52f, 0), V(.27f, .17f, .27f), skin, 0xB8443F, null, 0, 12, 7);
        for (int i = 0; i < 8; i++)
        {
            float a = (i + .5f) * MathF.Tau / 8; var o = V(MathF.Sin(a), 0, MathF.Cos(a)); var s = Side(a); bool wave = i is 1 or 6; b.Part(bd, o * .20f + V(0, .48f, 0), wave ? Anim.Tail : Anim.Leg, wave ? .9f : .6f, i * 1.7f);
            Vector3[] p = wave ? [o * .18f + V(0, .48f, 0), o * .40f + V(0, .42f, 0), o * .60f + V(0, .56f, 0), o * .66f + V(0, .78f, 0), o * .56f + V(0, .92f, 0), o * .47f + V(0, .85f, 0)] : [o * .16f + V(0, .50f, 0), o * .36f + V(0, .34f, 0), o * .42f + V(0, .14f, 0), o * .54f + V(0, .06f, 0), o * .68f + s * .06f + V(0, .08f, 0), o * .72f + s * .15f + V(0, .17f, 0), o * .64f + s * .18f + V(0, .21f, 0)];
            b.Tube(p, .088f, .022f, skin, pale, 0, 6); b.Bias = .02f; for (int j = 1; j < 4; j++) { var u = wave ? p[j] - o * .05f + V(0, .035f, 0) : p[j] + o * (.075f - j * .01f) + V(0, j == 3 ? .045f : .01f, 0); b.Ball(u, .024f, pale, null, 0, 5, 3); } b.Bias = 0;
        }
        int hd = b.Part(bd, V(0, .62f, 0), Anim.Head, .7f); float y = .94f; b.Limb(V(0, .60f, 0), V(0, .68f, 0), .30f, .27f, dk, brass, 0, 14); b.Ring(V(0, .63f, 0), .30f, .040f, brass, null, 0, 18, 5); for (int i = 0; i < 8; i++) b.Ball(Turn((i + .5f) * MathF.Tau / 8, .335f, .645f), .026f, teal, null, 0, 5, 3);
        b.Ball(V(0, y, -.02f), V(.35f, .34f, .34f), brass, dk, seg: 15, ring: 10);
        // the open port, with its owner looking out
        b.Bias = .10f; b.Ball(V(0, y, .20f), V(.225f, .215f, .15f), skin, 0xD9584E, null, 0, 14, 8); b.Bias = .15f; b.Ring(V(0, y, .285f), .222f, .038f, dk, Rot(90), 0, 18, 5); b.Bias = .18f; for (int i = 0; i < 6; i++) { float a = (i + .5f) * MathF.Tau / 6; b.Ball(V(MathF.Sin(a) * .222f, y + MathF.Cos(a) * .222f, .325f), .022f, brass, null, .1f, 5, 3); } b.Bias = .12f; Sides(q => b.Eye(V(q * .092f, y + .025f, .325f), .080f, V(q * .2f, .02f, 1), 0x46C4C4)); Smile(b, y - .105f, .345f, .036f, 0x8A2F30, .009f); b.Bias = 0;
        Sides(q => { b.Use(hd); b.Bias = .03f; b.Ring(V(q * .335f, y + .02f, -.03f), .105f, .026f, dk, Rot(0, 0, 90), 0, 14, 5); b.Bias = .02f; b.Ball(V(q * .330f, y + .02f, -.03f), V(.030f, .095f, .095f), teal, null, null, .15f, 10, 6); b.Bias = 0; });
        b.Use(hd); b.Limb(V(0, y + .31f, -.02f), V(0, y + .42f, -.02f), .085f, .070f, dk, brass, 0, 10); b.Ring(V(0, y + .47f, -.02f), .082f, .022f, teal, Rot(90, 90), 0, 14, 5); b.Tube([V(.17f, y + .22f, -.20f), V(.26f, y + .40f, -.26f), V(.20f, y + .56f, -.30f), V(.30f, y + .66f, -.32f)], .034f, .030f, teal, teal, 0, 7);
    }
    static Vector3[] Curl(Vector3 from, float r, float turns, int n) { var p = new Vector3[n]; for (int i = 0; i < n; i++) { float t = i / (n - 1f), a = -MathF.PI * .5f - t * turns * MathF.Tau, k = r * (1 - .78f * t); p[i] = from + V(0, r + MathF.Sin(a) * k, MathF.Cos(a) * k); } return p; }
    static void Turret(MeshBuilder b, float q, Vector3 c, float r, uint skin, uint pale, uint iris) { b.Ball(c - V(q * r * .35f, 0, r * .25f), V(r * 1.15f, r * 1.15f, r * 1.1f), skin, pale, null, 0, 11, 8); b.Bias = .015f; b.Ring(c + V(q * .45f, .05f, .80f) * r * .55f, r * .84f, r * .15f, pale, Quaternion.CreateFromYawPitchRoll(q * .52f, MathF.PI / 2, 0), 0, 14, 5); b.Eye(c + V(q * .45f, .05f, .80f) * r * .62f, r * .74f, V(q * .55f, .06f, 1), iris, 1.05f, .4f); b.Bias = 0; }
    // 43: a hatchling lizard, mostly eyes
    static void Peerling(MeshBuilder b)
    {
        const uint skin = 0xB9A2EA, pale = 0xFFF1DC, teal = 0x57DCC6, gold = 0xFFCF6B; int bd = b.Part(0, V(0, .22f, 0), Anim.Body, 1.5f); b.Ball(V(0, .25f, -.06f), V(.155f, .155f, .27f), skin, pale, seg: 12, ring: 8);
        for (int i = 0; i < 4; i++) b.Crystal(V(0, .37f - i * i * .008f, .06f - i * .10f), V(0, .48f - i * i * .012f, .01f - i * .11f), .035f, teal, 0xFFFFFF, .5f, 4);
        b.Part(bd, V(0, .24f, -.30f), Anim.Tail, .9f); b.Limb(V(0, .25f, -.26f), V(0, .16f, -.42f), .085f, .062f, skin); b.Tube(Curl(V(0, .13f, -.42f), .13f, 1.15f, 14), .060f, .022f, skin, teal, 0, 7);
        Sides(q => { for (int i = 0; i < 2; i++) { float z = .10f - i * .26f; b.Part(bd, V(q * .11f, .20f, z), Anim.Leg, 1, (i == 0) == (q > 0) ? 0 : 3.14f); b.Limb(V(q * .10f, .21f, z), V(q * .22f, .17f, z + .02f), .050f, .038f, skin); b.Limb(V(q * .22f, .17f, z + .02f), V(q * .23f, .05f, z + .04f), .038f, .032f, skin, teal); b.Ball(V(q * .23f, .032f, z + .07f), V(.052f, .032f, .065f), teal, null, null, 0, 7, 4); } });
        int hd = b.Part(bd, V(0, .32f, .16f), Anim.Head, 1.3f); b.Ball(V(0, .40f, .24f), V(.185f, .150f, .190f), skin, pale, seg: 13, ring: 8); Sides(q => { b.Use(hd); Turret(b, q, V(q * .155f, .47f, .29f), .110f, skin, pale, gold); }); b.Use(hd); Smile(b, .325f, .420f, .060f, 0x5A3F8A, .010f); b.Crystal(V(0, .50f, .16f), V(0, .70f, .02f), .060f, teal, 0xFFFFFF, .5f, 5);
    }
    // 44: a tall chameleon with a glass crest that looks both ways
    static void Parallizard(MeshBuilder b)
    {
        const uint skin = 0xB9A2EA, deep = 0x6F56B4, pale = 0xFFF1DC, teal = 0x57DCC6, gold = 0xFFCF6B; int bd = b.Part(0, V(0, .62f, 0), Anim.Body); b.Ball(V(0, .70f, -.06f), V(.185f, .27f, .43f), skin, pale, Rot(-6), 0, 14, 10); b.Bias = .015f; Sides(q => { for (int i = 0; i < 3; i++) b.Tube([V(q * .10f, .92f - i * .02f, .10f - i * .17f), V(q * (.188f - i * .004f), .74f, .13f - i * .18f), V(q * .13f, .53f + i * .02f, .10f - i * .16f)], .022f, .012f, deep, deep, 0, 5); }); b.Bias = 0;
        for (int i = 0; i < 7; i++) { float t = i / 6f, z = .24f - t * .62f, y0 = .70f + .25f * MathF.Sqrt(MathF.Max(0, 1 - MathF.Pow((z + .06f) / .46f, 2))), h = .13f + .20f * MathF.Sin(MathF.PI * (t * .8f + .1f)); uint c = i % 3 == 0 ? teal : i % 3 == 1 ? gold : 0xF79AC6; b.Crystal(V(0, y0, z), V(0, y0 + h, z - .10f), .060f, c, 0xFFFFFF, .45f, 4, .3f, .5f); }
        int tl = b.Part(bd, V(0, .66f, -.42f), Anim.Tail, .6f); b.Tube([V(0, .70f, -.36f), V(0, .60f, -.52f), V(0, .42f, -.66f), V(0, .33f, -.80f)], .130f, .092f, skin, skin, 0, 9); b.Tube(Curl(V(0, .33f, -.80f), .27f, 1.55f, 24), .092f, .030f, skin, teal, 0, 8);
        Sides(q => { for (int i = 0; i < 2; i++) { float z = i == 0 ? .18f : -.28f, f = i == 0 ? .08f : -.06f; b.Part(bd, V(q * .13f, .62f, z), Anim.Leg, .9f, (i == 0) == (q > 0) ? 0 : 3.14f); b.Limb(V(q * .12f, .62f, z), V(q * .31f, .42f, z + f), .085f, .055f, skin, deep); b.Limb(V(q * .31f, .42f, z + f), V(q * .25f, .09f, z + f * .4f), .055f, .045f, deep, teal); foreach (var x in new[] { -.055f, .055f }) b.Limb(V(q * .25f, .06f, z + f * .4f), V(q * .25f + x, .035f, z + f * .4f + .11f), .045f, .034f, teal); } });
        float hy = 1.00f, hz = .44f; int hd = b.Part(bd, V(0, .86f, .26f), Anim.Head, 1.2f); b.Limb(V(0, .82f, .22f), V(0, hy - .03f, hz - .06f), .165f, .150f, skin, skin, 0, 9); b.Ball(V(0, hy, hz), V(.180f, .165f, .235f), skin, pale, Rot(8), 0, 13, 9);
        Sides(q => { b.Use(hd); Turret(b, q, V(q * .165f, hy + .06f, hz + .05f), .118f, skin, pale, gold); }); b.Use(hd); Smile(b, hy - .085f, hz + .222f, .085f, deep, .012f);
        b.Crystal(V(0, hy + .08f, hz - .02f), V(0, hy + .52f, hz - .34f), .125f, teal, 0xFFFFFF, .45f, 6, .35f, .55f); Sides(q => b.Crystal(V(q * .07f, hy + .09f, hz - .08f), V(q * .19f, hy + .35f, hz - .28f), .060f, 0xF79AC6, 0xFFFFFF, .4f, 5)); for (int i = 0; i < 2; i++) { int o = b.Part(hd, V(0, hy + .3f, hz - .2f), Anim.Hover, 1.2f, i * 2); float q = i * 2 - 1; b.Crystal(V(q * .34f, hy + .26f, hz - .20f), V(q * .38f, hy + .46f, hz - .22f), .040f, gold, 0xFFFFFF, .6f, 4, .5f); }
    }
    // 45: a greenhouse on iron paws
    static void Verdigrove(MeshBuilder b)
    {
        const uint ver = 0x5DB09A, vd = 0x2C6158, cop = 0xC4774A, leaf = 0x5E9E3E, lime = 0xB3D85E, bloom = 0xF58FB2; int bd = b.Part(0, V(0, .5f, 0), Anim.Body);
        for (int i = 0; i < 4; i++) { float a = (i + .5f) * MathF.Tau / 4; b.Part(bd, Turn(a, .28f, .42f), Anim.Leg, .8f, i % 2 * 3.14f); b.Tube([Turn(a, .26f, .46f), Turn(a, .44f, .34f), Turn(a, .40f, .16f), Turn(a, .44f, .07f)], .085f, .060f, cop, 0x7A4429); b.Ball(Turn(a, .46f, .055f), V(.105f, .055f, .115f), cop, 0x7A4429, null, 0, 8, 5); }
        b.Use(bd); b.Cap = .15f; b.Limb(V(0, .34f, 0), V(0, .84f, 0), .31f, .42f, vd, ver, 0, 14); b.Cap = .7f; b.Bias = .02f; b.Ring(V(0, .85f, 0), .405f, .040f, cop, null, 0, 22, 6); b.Bias = 0;
        b.Bias = .05f; Sides(q => { b.Eye(V(q * .150f, .650f, .350f), .112f, V(q * .3f, .04f, 1), lime, 1.1f, .3f); b.Ball(V(q * .275f, .535f, .255f), V(.05f, .028f, .015f), bloom, null, Rot(0, q * 42), .1f, 7, 4); }); Smile(b, .490f, .345f, .058f, 0x173E38, .014f); b.Bias = 0;
        // what it grows
        int g = b.Part(bd, V(0, .86f, 0), Anim.Tail, .15f); b.Ball(V(0, 1.02f, 0), V(.31f, .22f, .31f), leaf, 0x2F6B34, null, 0, 11, 7); b.Ball(V(.07f, 1.30f, -.03f), V(.20f, .20f, .20f), leaf, 0x3E7D36, null, 0, 10, 6); b.Ball(V(-.13f, 1.22f, .05f), V(.15f, .14f, .15f), lime, leaf, null, 0, 9, 6); b.Bias = .02f;
        for (int i = 0; i < 9; i++) { float a = i * 2.4f + .3f, r = .29f - (i % 3) * .05f; b.Ball(Turn(a, r, 1.02f + (i % 3) * .13f), .048f, i % 3 == 2 ? 0xFFF2B8u : bloom, i % 3 == 2 ? 0xF2C04Au : 0xC9557F, .15f, 7, 5); } b.Bias = 0;
        // the frame over it
        b.Use(bd); for (int i = 0; i < 8; i++) { float a = (i + .5f) * MathF.Tau / 8; b.Tube([Turn(a, .400f, .86f), Turn(a, .415f, 1.12f), Turn(a, .385f, 1.34f), Turn(a, .270f, 1.54f), Turn(a, .100f, 1.66f)], .022f, .018f, ver, ver, 0, 5); } b.Ring(V(0, 1.24f, 0), .405f, .018f, ver, null, 0, 24, 5); b.Ball(V(0, 1.68f, 0), V(.14f, .055f, .14f), cop, 0x7A4429, null, 0, 12, 6); b.Crystal(V(0, 1.70f, 0), V(0, 1.98f, 0), .055f, cop, 0xFFD9A0, 0, 6);
        // two vines for arms, let out through the panes
        Sides(q => { int arm = b.Part(bd, V(q * .38f, 1.02f, .06f), Anim.Tail, .5f, q); b.Tube([V(q * .30f, 1.02f, .06f), V(q * .54f, 1.08f, .12f), V(q * .70f, .92f, .20f), V(q * .66f, .72f, .30f)], .042f, .026f, 0x3E7D36, leaf, 0, 6); foreach (var (p, e) in new[] { (V(q * .54f, 1.08f, .12f), V(q * .62f, 1.28f, .10f)), (V(q * .69f, .93f, .20f), V(q * .90f, .98f, .18f)), (V(q * .66f, .74f, .30f), V(q * .54f, .56f, .36f)), (V(q * .66f, .74f, .30f), V(q * .70f, .52f, .40f)), (V(q * .66f, .74f, .30f), V(q * .84f, .60f, .34f)) }) { var d = Vector3.Normalize(e - p); b.Leaf(p, e, Vector3.Normalize(Vector3.Cross(d, V(q * .45f, .25f, 1))), .066f, leaf, lime); } });
    }
    static void SpiderLegs(MeshBuilder b, int bd, float y, float reach, float knee, float r, uint c, uint foot) => Sides(q => { for (int i = 0; i < 4; i++) { float a = .55f + i * .62f, sx = MathF.Sin(a) * q, sz = MathF.Cos(a); b.Part(bd, V(sx * .14f, y, sz * .10f), Anim.Leg, .7f, i * 1.6f + (q > 0 ? 3.1f : 0)); var h = V(sx * .15f, y, sz * .12f); var k = V(sx * reach * .62f, knee, sz * reach * .56f); var f = V(sx * reach, .03f, sz * reach * .95f); b.Limb(h, k, r, r * .9f, c); b.Limb(k, f, r * .9f, r * .55f, c, foot); b.Ball(f, V(r * .95f, .03f, r * 1.1f), foot, null, null, 0, 7, 4); } });
    // 46: a small jumping spider who reads
    static void Footnote(MeshBuilder b)
    {
        const uint ink = 0x5A4A9C, dk = 0x2E2558, page = 0xF7EBCB, acid = 0xB9EE5C, rib = 0xE2557A; int bd = b.Part(0, V(0, .24f, 0), Anim.Body, 1.6f); SpiderLegs(b, bd, .22f, .40f, .33f, .050f, ink, acid); b.Use(bd); b.Ball(V(0, .28f, .07f), V(.225f, .185f, .195f), ink, dk, seg: 13, ring: 9);
        int ab = b.Part(bd, V(0, .28f, -.10f), Anim.Tail, .7f); b.Ball(V(0, .33f, -.25f), V(.19f, .18f, .21f), ink, dk, Rot(14), 0, 12, 8); Sides(q => { Vector3 P(float x, float z) => V(q * x, .535f + MathF.Sin(x * 13) * .045f + x * .10f - (z + .25f) * .13f, z); b.Bias = .04f; b.Sheet(P(.12f, -.25f) - V(0, .02f, 0), [P(0, -.09f) - V(0, .02f, 0), P(.13f, -.08f) - V(0, .02f, 0), P(.255f, -.08f) - V(0, .02f, 0), P(.255f, -.42f) - V(0, .02f, 0), P(.13f, -.42f) - V(0, .02f, 0), P(0, -.41f) - V(0, .02f, 0), P(0, -.09f) - V(0, .02f, 0)], rib, rib); b.Bias = .06f; b.Sheet(P(.12f, -.25f), [P(0, -.11f), P(.12f, -.10f), P(.235f, -.10f), P(.235f, -.40f), P(.12f, -.40f), P(0, -.39f), P(0, -.11f)], page, page); b.Bias = .09f; for (int i = 0; i < 4; i++) { float z = -.155f - i * .062f; b.Tube([P(.035f, z) + V(0, .006f, 0), P(.12f, z) + V(0, .008f, 0), P(i == 3 ? .15f : .205f, z) + V(0, .006f, 0)], .005f, .005f, dk, dk, 0, 4); } b.Bias = 0; }); b.Sheet(V(0, .34f, -.44f), [V(-.035f, .36f, -.43f), V(-.045f, .20f, -.52f), V(0, .23f, -.52f), V(.045f, .20f, -.52f), V(.035f, .36f, -.43f)], rib, rib);
        b.Use(bd); Sides(q => { b.Bias = .02f; b.Eye(V(q * .088f, .305f, .235f), .090f, V(q * .22f, .06f, 1), acid, 1.1f, .4f); b.Ball(V(q * .185f, .355f, .175f), .036f, 0x17131F, null, 0, 8, 5); b.Bias = .06f; b.Ball(V(q * .190f, .368f, .203f), .012f, 0xFFFFFF, null, 1, 5, 4); b.Bias = .02f; b.Ball(V(q * .055f, .175f, .255f), V(.040f, .050f, .038f), page, acid, Rot(0, 0, q * 14), 0, 8, 5); b.Bias = 0; b.Leaf(V(q * .10f, .43f, .08f), V(q * .17f, .56f, .02f), V(0, .3f, 1), .035f, ink, acid); });
    }
    // 47: a jumping spider with an open book for a fan
    static void Arachnotate(MeshBuilder b)
    {
        const uint ink = 0x5A4A9C, dk = 0x2E2558, page = 0xFBF0D2, old = 0xE3C98E, acid = 0xB9EE5C, rib = 0xE2557A; int bd = b.Part(0, V(0, .46f, 0), Anim.Body); SpiderLegs(b, bd, .44f, .70f, .60f, .066f, ink, acid); b.Use(bd); b.Ball(V(0, .54f, .12f), V(.315f, .265f, .270f), ink, dk, seg: 14, ring: 9); b.Bias = .015f; for (int i = 0; i < 7; i++) { float a = -1.2f + i * .4f; b.Leaf(V(MathF.Sin(a) * .15f, .75f, .10f), V(MathF.Sin(a) * .33f, .91f - MathF.Abs(a) * .08f, .03f), Vector3.Normalize(V(MathF.Cos(a), -MathF.Sin(a), .3f)), .05f, ink, i % 2 == 0 ? acid : ink); } b.Bias = 0;
        int ab = b.Part(bd, V(0, .52f, -.10f), Anim.Tail, .5f); b.Ball(V(0, .62f, -.30f), V(.20f, .25f, .22f), ink, dk, Rot(30), 0, 12, 8);
        // nine pages, ruled in ink
        var c = V(0, .72f, -.38f); for (int i = 0; i < 9; i++)
        {
            float a = (i - 4) * .345f, w = .185f, z = -MathF.Abs(i - 4) * .012f; var d = V(MathF.Sin(a), MathF.Cos(a), -.22f); var s = V(MathF.Cos(a), -MathF.Sin(a), 0); Vector3 P(float r, float x) => c + d * r + s * x + V(0, 0, z - (i % 2) * .02f); float R = .74f + (i % 2) * .05f;
            b.Bias = 0; b.Sheet(P(.40f, 0), [P(.10f, -.03f), P(.40f, -.105f), P(R, -w * .78f), P(R + .035f, 0), P(R, w * .78f), P(.40f, .105f), P(.10f, .03f), P(.10f, -.03f)], page, i % 2 == 0 ? page : old); b.Bias = .03f; Vector3 F(float r, float x) => P(r, x) + V(0, 0, .014f); for (int k = 0; k < 4; k++) { float r = .40f + k * .085f, x = .058f + k * .013f; b.Limb(F(r, -x), F(r, k == 3 ? 0 : x), .0075f, .0075f, dk, null, 0, 3); } b.Ball(P(R - .035f, 0) + V(0, 0, .015f), V(.045f, .045f, .008f), i % 2 == 0 ? rib : acid, null, null, .3f, 8, 4);
        } b.Bias = 0;
        b.Use(bd); Sides(q => { b.Bias = .02f; b.Eye(V(q * .122f, .575f, .345f), .128f, V(q * .22f, .05f, 1), acid, 1.1f, .4f); b.Ball(V(q * .262f, .650f, .255f), .050f, 0x17131F, null, 0, 8, 5); b.Bias = .07f; b.Ball(V(q * .268f, .668f, .295f), .016f, 0xFFFFFF, null, 1, 5, 4); b.Bias = .02f; b.Part(bd, V(q * .07f, .40f, .32f), Anim.Hover, .3f, q); b.Ball(V(q * .070f, .385f, .345f), V(.050f, .070f, .046f), page, acid, Rot(0, 0, q * 14), 0, 9, 6); b.Bias = 0; b.Use(bd); });
    }
    // 48: a moss piglet that wandered as far as the moon
    static void Moonlumber(MeshBuilder b)
    {
        const uint moon = 0xF6EDC6, shade = 0x8F9CCB, sea = 0xCDC7B8, ice = 0x8FDDF8, glow = 0xFFF6C8; int bd = b.Part(0, V(0, .5f, 0), Anim.Body, 1.4f); (float z, float y, float r)[] seg = [(.36f, .56f, .33f), (.08f, .60f, .40f), (-.24f, .59f, .40f), (-.54f, .52f, .32f)];
        foreach (var (z, y, r) in seg) b.Ball(V(0, y, z), V(r * 1.02f, r * .96f, .25f), moon, shade, null, .06f, 14, 8);
        b.Bias = .05f; foreach (var (x, y, z, r) in new[] { (.22f, .86f, .10f, .085f), (-.25f, .82f, -.02f, .060f), (-.10f, .97f, -.22f, .095f), (.27f, .79f, -.30f, .070f), (.06f, .83f, -.56f, .065f), (-.27f, .68f, -.52f, .055f), (-.35f, .66f, .14f, .055f), (.37f, .60f, .02f, .050f) }) { var o = V(x, y - .58f, z + .1f); var n = Vector3.Normalize(V(x, y - .56f, 0)); var q = Quaternion.CreateFromAxisAngle(Vector3.Normalize(Vector3.Cross(Vector3.UnitY, n) + V(1e-4f, 0, 0)), MathF.Acos(n.Y)); b.Ball(V(x, y, z), V(r, .016f, r), sea, 0xB3AEB0, q, 0, 9, 3); } b.Bias = 0;
        // glowing crest, a new moon to a full one
        for (int i = 0; i < 5; i++) { float z = .20f - i * .18f, y = .945f - MathF.Abs(i - 1.6f) * .035f, r = .055f + i * .012f; b.Use(bd); b.Ball(V(0, y + r * .7f, z), V(r * .55f, r, r), glow, ice, null, .75f, 8, 5); }
        Sides(q => { for (int i = 0; i < 4; i++) { float z = .34f - i * .28f, x = i == 0 || i == 3 ? .22f : .28f; b.Part(bd, V(q * x, .36f, z), Anim.Leg, .8f, i * 1.6f + (q > 0 ? 3.14f : 0)); b.Limb(V(q * x, .38f, z), V(q * (x + .06f), .12f, z + .03f), .125f, .100f, moon, shade, .04f, 9); foreach (var t in new[] { -.055f, 0, .055f }) b.Crystal(V(q * (x + .06f) + t, .09f, z + .05f), V(q * (x + .07f) + t * 1.5f, .015f, z + .20f), .034f, ice, 0xFFFFFF, .25f, 3); } });
        int hd = b.Part(bd, V(0, .60f, .44f), Anim.Head, .9f); b.Ball(V(0, .63f, .58f), V(.265f, .245f, .215f), moon, shade, null, .06f, 14, 9); b.Bias = .03f; b.Limb(V(0, .56f, .72f), V(0, .54f, .86f), .110f, .092f, moon, sea, 0, 11); b.Bias = .07f; b.Ring(V(0, .538f, .885f), .070f, .026f, ice, Rot(80), .2f, 14, 5); b.Ball(V(0, .538f, .885f), V(.058f, .058f, .018f), 0x4A5488, null, null, 0, 9, 4); b.Bias = .02f; Sides(q => { b.Use(hd); b.Eye(V(q * .150f, .715f, .725f), .076f, V(q * .45f, .12f, 1), ice, 1.15f, .5f); b.Ball(V(q * .205f, .605f, .715f), V(.045f, .026f, .015f), 0xF4B6B0, null, Rot(0, q * 38), .15f, 7, 4); }); b.Bias = 0;
    }
    static void Pad(MeshBuilder b, Vector3 c, float r, uint green, uint rim, Quaternion? rot = null, float notch = 0)
    {
        var q = rot ?? Quaternion.Identity; const int N = 14; var p = new Vector3[N]; for (int i = 0; i < N; i++) { float a = notch + .22f + (MathF.Tau - .44f) * i / (N - 1); p[i] = c + Vector3.Transform(V(MathF.Sin(a) * r, .035f * r / .2f * (i % 2), MathF.Cos(a) * r), q); } b.Sheet(c, p, green, rim); b.Tube(p, .012f, .012f, rim, rim, 0, 3);
    }
    static void Lily(MeshBuilder b, Vector3 c, float r, uint petal, uint tip, uint heart) { for (int k = 0; k < 2; k++) for (int i = 0; i < 7; i++) { float a = (i + k * .5f) * MathF.Tau / 7; b.Leaf(c, c + Turn(a, r * (k == 0 ? 1 : .62f), r * (k == 0 ? .42f : .85f)), Side(a), r * .30f, petal, tip, .35f); } float was = b.Bias; b.Bias = was + .02f; b.Ball(c + V(0, r * .30f, 0), V(r * .24f, r * .20f, r * .24f), heart, null, null, .4f, 8, 5); b.Bias = was; }
    // 49: a sea calf who found the bottom of a well, and a hat
    static void Wellsprig(MeshBuilder b)
    {
        const uint skin = 0x6E93D6, pale = 0xE9F1F7, dk = 0x3A4F94, pad = 0x6DB04A, lime = 0xC6E36A, bud = 0xFF9CC4; b.Hover = .24f; float y = .36f; int bd = b.Part(0, V(0, y, 0), Anim.Body, 2.5f); b.Ball(V(0, y, -.02f), V(.235f, .215f, .37f), skin, pale, seg: 14, ring: 10);
        int t0 = b.Part(bd, V(0, y, -.30f), Anim.Wave, 1.2f); b.Limb(V(0, y, -.26f), V(0, y + .02f, -.48f), .150f, .075f, skin, skin, 0, 10); b.Part(t0, V(0, y + .02f, -.46f), Anim.Wave, 1.4f, .8f); b.Ball(V(0, y + .025f, -.58f), V(.190f, .032f, .155f), skin, dk, Rot(6), 0, 14, 6);
        Sides(q => { b.Part(bd, V(q * .19f, y - .06f, .10f), q < 0 ? Anim.WingL : Anim.WingR, .8f); b.Ball(V(q * .32f, y - .13f, .06f), V(.155f, .032f, .085f), skin, dk, Rot(0, q * 18, -q * 28), 0, 10, 6); });
        int hd = b.Part(bd, V(0, y + .04f, .20f), Anim.Head, .8f); b.Ball(V(0, y + .06f, .28f), V(.205f, .185f, .185f), skin, pale, seg: 13, ring: 9); b.Bias = .02f; b.Ball(V(0, y - .02f, .415f), V(.125f, .085f, .085f), pale, 0xC7D5EA, null, 0, 11, 7); b.Bias = .03f; Sides(q => { b.Eye(V(q * .128f, y + .10f, .415f), .068f, V(q * .5f, .08f, 1), lime, 1.15f, .3f); b.Bias = .07f; b.Ball(V(q * .045f, y + .020f, .492f), V(.016f, .011f, .008f), dk, null, null, 0, 6, 4); b.Bias = .03f; b.Ball(V(q * .168f, y + .01f, .385f), V(.036f, .022f, .012f), 0xF7A6B4, null, Rot(0, q * 45), .1f, 7, 4); }); Smile(b, y - .065f, .492f, .042f, dk, .008f); b.Bias = 0;
        b.Use(hd); b.Bias = .04f; Pad(b, V(0, y + .255f, .24f), .235f, pad, lime, Rot(12, 0, 5), 2.6f); int st = b.Part(hd, V(0, y + .26f, .24f), Anim.Tail, .9f); b.Bias = .06f; b.Tube([V(0, y + .25f, .24f), V(.015f, y + .36f, .22f), V(0, y + .44f, .24f)], .018f, .014f, pad, lime, 0, 5); for (int i = 0; i < 5; i++) { float a = i * MathF.Tau / 5; b.Leaf(V(0, y + .43f, .24f) + Turn(a, .02f), V(0, y + .60f, .24f) + Turn(a, .03f), Side(a), .046f, 0xF2659F, 0xFFB5D2, .3f); } b.Leaf(V(.01f, y + .35f, .22f), V(-.13f, y + .44f, .22f), V(0, .3f, 1), .035f, pad, lime); b.Bias = 0;
    }
    // 50: a great calm sea cow with a pond on her back
    static void Lilypaddle(MeshBuilder b)
    {
        const uint skin = 0x6E93D6, pale = 0xE9F1F7, dk = 0x3A4F94, pad = 0x6DB04A, deep = 0x3B7A3E, lime = 0xC6E36A, bloom = 0xFF9CC4; b.Hover = .34f; float y = .58f; int bd = b.Part(0, V(0, y, 0), Anim.Body, 1.5f); b.Ball(V(0, y, -.04f), V(.40f, .36f, .62f), skin, pale, seg: 15, ring: 10);
        int t0 = b.Part(bd, V(0, y, -.50f), Anim.Wave, .9f); b.Limb(V(0, y - .01f, -.44f), V(0, y + .02f, -.82f), .260f, .120f, skin, skin, 0, 11); b.Part(t0, V(0, y + .02f, -.80f), Anim.Wave, 1.1f, .8f); b.Ball(V(0, y + .03f, -1.02f), V(.360f, .050f, .270f), skin, dk, Rot(7), 0, 14, 5);
        Sides(q => { b.Part(bd, V(q * .30f, y - .12f, .20f), q < 0 ? Anim.WingL : Anim.WingR, .6f); b.Limb(V(q * .28f, y - .12f, .20f), V(q * .42f, y - .22f, .18f), .110f, .090f, skin, skin, 0, 8); b.Ball(V(q * .55f, y - .32f, .13f), V(.230f, .048f, .125f), skin, dk, Rot(0, q * 20, -q * 38), 0, 11, 6); });
        int hd = b.Part(bd, V(0, y + .04f, .44f), Anim.Head, .6f); b.Ball(V(0, y + .05f, .56f), V(.285f, .255f, .270f), skin, pale, seg: 14, ring: 10); b.Bias = .02f; b.Ball(V(0, y - .06f, .76f), V(.195f, .130f, .130f), pale, 0xC7D5EA, null, 0, 13, 8); b.Bias = .03f; Sides(q => { b.Eye(V(q * .185f, y + .10f, .765f), .080f, V(q * .55f, .06f, 1), lime, 1.1f, .3f); b.Bias = .08f; b.Ball(V(q * .065f, y - .005f, .880f), V(.024f, .015f, .010f), dk, null, null, 0, 6, 4); for (int i = 0; i < 2; i++) b.Ball(V(q * (.110f + i * .040f), y - .06f - i * .025f, .865f - i * .025f), .009f, dk, null, 0, 5, 4); b.Bias = .03f; }); Smile(b, y - .125f, .875f, .065f, dk, .011f); b.Bias = 0;
        // the pond
        b.Use(bd); b.Bias = .05f; b.Ball(V(0, y + .255f, -.10f), V(.300f, .125f, .43f), 0x49C6CE, dk, null, .1f, 14, 7); b.Bias = .08f; for (int i = 0; i < 11; i++) { float a = i * MathF.Tau / 11; b.Ball(V(MathF.Sin(a) * .315f, y + .250f, -.10f + MathF.Cos(a) * .455f), V(.082f, .060f, .082f), i % 2 == 0 ? pad : deep, deep, null, 0, 7, 4); }
        b.Bias = .11f; Pad(b, V(-.10f, y + .385f, .10f), .165f, pad, lime, Rot(4, 0, 4), 1.0f); Pad(b, V(.13f, y + .385f, -.32f), .150f, pad, lime, Rot(-6, 0, -5), 4f); b.Bias = .13f; Lily(b, V(.05f, y + .385f, -.08f), .260f, 0xF2659F, 0xFFC4DC, 0xFFD768); b.Bias = 0;
        Sides(q => { for (int i = 0; i < 4; i++) { float z = .18f - i * .20f, l = .34f + (i % 2) * .14f; b.Part(bd, V(q * .33f, y + .24f, z), Anim.Wave, 1.3f, i + q); b.Bias = .02f; b.Tube([V(q * .31f, y + .26f, z), V(q * .43f, y + .10f, z - .01f), V(q * .45f, y + .24f - l, z - .03f)], .018f, .010f, deep, pad, 0, 5); for (int k = 0; k < 3; k++) { var p = V(q * (.415f + k * .014f), y + .13f - k * l * .30f, z - .01f * k); b.Leaf(p, p + V(q * .05f, -.10f, (k % 2 * 2 - 1) * .10f), V(q * .3f, .5f, (k % 2 * 2 - 1) * .5f), .040f, pad, lime); } } b.Bias = 0; });
    }
    // 51: a thunderhead with an icicle beard, waving
    static void Hailfellow(MeshBuilder b)
    {
        const uint cloud = 0xF3F6FD, grey = 0x9AA6CC, storm = 0x4B557F, ice = 0x9FE3F8, bolt = 0xFFE24A; b.Hover = .30f; float y = 1.02f; int bd = b.Part(0, V(0, y, 0), Anim.Body, 1.3f);
        b.Ball(V(0, y, 0), V(.40f, .42f, .34f), cloud, grey, seg: 14, ring: 9); b.Ball(V(0, y - .36f, -.02f), V(.33f, .24f, .28f), grey, storm, null, 0, 12, 7); b.Ball(V(.02f, y - .60f, -.04f), V(.21f, .16f, .18f), storm, 0x323A5E, null, 0, 11, 7);
        foreach (var (x, yy, z, r) in new[] { (-.34f, -.02f, -.06f, .20f), (.34f, .02f, -.06f, .20f), (-.26f, -.34f, .02f, .16f), (.27f, -.32f, .02f, .17f), (0f, .02f, -.28f, .26f), (.12f, -.40f, -.20f, .18f) }) b.Ball(V(x, y + yy, z), r, yy < -.2f ? grey : cloud, yy < -.2f ? storm : grey, 0, 9, 6);
        // anvil top, like a flat cap
        int top = b.Part(bd, V(0, y + .36f, 0), Anim.Tail, .2f); b.Ball(V(0, y + .46f, -.04f), V(.62f, .16f, .42f), cloud, grey, Rot(0, 0, -4), 0, 16, 7); b.Ball(V(-.12f, y + .60f, -.06f), V(.32f, .16f, .26f), cloud, null, null, 0, 11, 7); b.Ball(V(.18f, y + .57f, -.06f), V(.24f, .13f, .22f), cloud, null, null, 0, 10, 6); b.Ball(V(.52f, y + .43f, -.04f), V(.25f, .14f, .21f), cloud, grey, null, 0, 10, 6); b.Ball(V(-.54f, y + .49f, -.04f), V(.23f, .14f, .21f), cloud, grey, null, 0, 10, 6);
        // face
        b.Use(bd); b.Bias = .04f; Sides(q => { b.Eye(V(q * .145f, y + .110f, .310f), .092f, V(q * .3f, .02f, 1), 0x6FC9F0, 1.15f, .5f); b.Bias = .09f; b.Ball(V(q * .165f, y + .262f, .315f), V(.095f, .038f, .045f), grey, storm, Rot(0, 0, -q * 16), 0, 9, 5); b.Bias = .10f; b.Ball(V(q * .105f, y - .050f, .345f), V(.125f, .052f, .060f), cloud, grey, Rot(0, 0, -q * 16), 0, 10, 6); b.Bias = .04f; }); b.Bias = .13f; b.Ball(V(0, y + .025f, .370f), V(.055f, .045f, .045f), 0xF3A9A4, null, null, .1f, 9, 6);
        b.Bias = .05f; for (int i = -3; i <= 3; i++) { float l = .46f - MathF.Abs(i) * .085f; b.Crystal(V(i * .080f, y - .06f, .300f - MathF.Abs(i) * .022f), V(i * .068f, y - .10f - l, .330f - MathF.Abs(i) * .020f), .056f, ice, 0xFFFFFF, .2f, 3, .2f); } b.Bias = 0;
        int tl = b.Part(bd, V(0, y - .66f, -.04f), Anim.Wave, 1.2f); b.Tube([V(.02f, y - .66f, -.04f), V(-.10f, y - .84f, -.04f), V(.10f, y - .88f, -.04f), V(-.04f, y - 1.10f, -.04f), V(.09f, y - 1.13f, -.04f), V(.02f, y - 1.34f, -.04f)], .060f, .008f, bolt, 0xFFFBD0, .85f, 6);
        // hands: one waving, one behind its back
        b.Part(bd, V(.52f, y + .02f, .06f), Anim.Tail, 1.1f, 1); b.Ball(V(.60f, y - .06f, .12f), V(.105f, .095f, .10f), grey, storm, null, 0, 9, 6); b.Ball(V(.72f, y + .14f, .18f), V(.125f, .135f, .10f), cloud, grey, null, 0, 10, 7); foreach (var x in new[] { -.07f, .02f, .11f }) b.Ball(V(.72f + x, y + .275f - MathF.Abs(x - .02f) * .3f, .19f), V(.045f, .070f, .045f), cloud, grey, Rot(0, 0, -x * 150), 0, 8, 5); b.Ball(V(.595f, y + .16f, .20f), V(.060f, .040f, .042f), cloud, grey, Rot(0, 0, -30), 0, 8, 5);
        b.Part(bd, V(-.52f, y - .10f, .06f), Anim.Tail, .5f, 2); b.Ball(V(-.55f, y - .16f, .08f), V(.105f, .095f, .10f), grey, storm, null, 0, 9, 6); b.Ball(V(-.62f, y - .34f, .14f), V(.125f, .120f, .115f), cloud, grey, null, 0, 10, 7);
        b.Part(bd, V(0, y - .30f, 0), Anim.Orbit, .7f); for (int i = 0; i < 5; i++) b.Ball(Turn(i * MathF.Tau / 5, .60f, y - .46f + (i % 2) * .10f), .042f + (i % 3) * .010f, ice, 0xFFFFFF, .25f, 6, 4);
    }
}
