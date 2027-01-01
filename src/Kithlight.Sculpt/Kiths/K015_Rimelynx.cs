using System.Numerics; using Kithlight.Core.Models; using static Kithlight.Sculpting.Sculpt;
namespace Kithlight.Sculpting;

/// <summary>A great lynx in a winter coat, with a mane of ice blades down its neck. The example of long fur: layers on the body, locks where it meets the sky.</summary>
public static class Rimelynx
{
    [Kith(15)] public static void Make(Sculpt s)
    {
        const uint grey = 0x7E95A8, pale = 0xCCD9DF, slate = 0x3B5672, deep = 0x24405F; s.Near = 11000;
        var fur = new Coat(Stuff.LongFur, grey, 0xB4C5CF, Hair: .95f); var shorter = new Coat(Stuff.ShortFur, grey, 0xB4C5CF, Hair: .5f); var ruff = new Coat(Stuff.LongFur, pale, null, 0, .5f); var dark = new Coat(Stuff.ShortFur, slate, Hair: .35f); var ice = new Coat(Stuff.Crystal, 0x86CDE2, null, .5f, 0, .10f); var nose = new Coat(Stuff.WetSkin, 0x1A2233, Gloss: .2f); var pad = new Coat(Stuff.Skin, 0x1E2A3E);

        // --- Joints ---
        s.Joint("spine1", "root", 0, 23.5f, -5, Anim.Spine).Joint("chest", "spine1", 0, 23, 3.5f, Anim.Chest).Joint("neck1", "chest", 0, 24.5f, 9.5f, Anim.Neck).Joint("head", "neck1", 0, 26.4f, 15, Anim.Skull).Joint("jaw", "head", 0, 25.3f, 18, Anim.Jaw, .45f).Joint("earL", "head", 2.9f, 30.2f, 17.3f, Anim.Ear, .7f);
        s.Joint("fore1L", "chest", 3.3f, 24, 8.6f, Anim.Hip).Joint("fore2L", "fore1L", 3.6f, 13.6f, 5.6f, Anim.Knee).Joint("fore3L", "fore2L", 3.3f, 3.6f, 8.2f, Anim.Foot).Joint("hind1L", "root", 2.9f, 22.6f, -11.5f, Anim.Hip).Joint("hind2L", "hind1L", 3.7f, 13, -6.6f, Anim.Knee).Joint("hind3L", "hind2L", 3.3f, 7.2f, -15, Anim.Foot).Joint("hind4L", "hind3L", 3.4f, 1.8f, -11.4f, Anim.Toe);
        Vector3[] tail = [V(0, 23.4f, -15), V(0, 21, -19.8f), V(0, 17, -23.2f), V(0, 15.8f, -27.4f), V(0, 18.6f, -30.8f)]; s.Chain("tail", "root", Anim.Link, tail[..4]);

        // --- One body: high shoulders, a long arched back, loose skin under the belly ---
        s.Use("trunk", melt: 1.5f);
        s.Loft([V(0, 21.6f, -15.4f), V(0, 22.9f, -12.2f), V(0, 22.3f, -5.4f), V(0, 21.4f, 1), V(0, 21.6f, 6.6f), V(0, 22.6f, 11)], [2.1f, 4.4f, 3.7f, 4.5f, 4.7f, 3.3f], [2.8f, 5.6f, 4.5f, 6.1f, 6.8f, 5], fur).On("root", "spine1", "chest");
        s.Loft([V(0, 23, 7.8f), V(0, 25.4f, 12), V(0, 26.8f, 16)], [4.3f, 4, 3.6f], [6.2f, 5.1f, 4], fur, V(0, .75f, -.6f)).On("chest", "neck1", "head"); s.Loft([V(1.9f, 28.4f, 6.4f), V(3.2f, 26.4f, 7.9f), V(3.9f, 22.4f, 8.9f)], [1.2f, 2, 1.9f], [1.5f, 2.6f, 2.6f], fur, V(0, 0, 1)).On("chest", "fore1L").Blend(1.3f).Comb(.1f, -1, -.45f).Pair();
        s.Loft([V(3.2f, 24.5f, 8.8f), V(3.6f, 18.8f, 7.6f), V(3.6f, 13, 5.7f)], [2.2f, 2.5f, 1.85f], [3, 3.3f, 2.3f], fur, V(0, 0, 1)).On("chest", "fore1L", "fore2L").Comb(0, -1, -.3f).Pair(); s.Loft([V(2.6f, 25.6f, -11.3f), V(3.2f, 19.8f, -10.8f), V(3.7f, 12.6f, -6.6f)], [2, 2.9f, 1.8f], [3.2f, 4.6f, 2.4f], fur, V(0, 0, 1)).On("root", "hind1L", "hind2L").Comb(0, -1, -.35f).Pair();
        s.Loft([V(3.6f, 14, 5.6f), V(3.5f, 8.6f, 7), V(3.3f, 3.2f, 8.1f)], [1.9f, 1.65f, 1.5f], [2.25f, 1.8f, 1.6f], shorter, V(0, 0, 1)).On("fore1L", "fore2L", "fore3L").Blend(1).Comb(0, -1, -.15f).Pair(); s.Loft([V(3.7f, 13.4f, -6.5f), V(3.5f, 10, -10.8f), V(3.3f, 7.3f, -14.7f)], [1.8f, 1.45f, 1.1f], [2.4f, 1.8f, 1.3f], shorter, V(0, 0, 1)).On("hind1L", "hind2L", "hind3L").Blend(1).Pair();
        s.Loft([V(3.3f, 7.6f, -15.1f), V(3.35f, 4.6f, -13.5f), V(3.4f, 1.8f, -11.2f)], [1.1f, 1.1f, 1.45f], [1.35f, 1.2f, 1.4f], shorter, V(0, 0, 1)).On("hind2L", "hind3L", "hind4L").Blend(.8f).Pair();
        s.Tint((ref Spot p) =>
        {   // dark saddle, pale belly and breast, smoky rosettes, legs that darken towards the paws
            float x = MathF.Abs(p.P.X), up = Smooth(.3f, .95f, p.N.Y) * Smooth(19, 25, p.P.Y); p.C = Vector3.Lerp(p.C, Rgb(0x566F87), .6f * up); float breast = Smooth(.1f, .8f, p.N.Z * .8f - p.N.Y * .5f) * Smooth(14, 20, p.P.Y) * (1 - Smooth(2, 4.6f, x)) * Smooth(4, 9, p.P.Z); p.C = Vector3.Lerp(p.C, Rgb(pale), .75f * breast); p.Hair += .55f * breast;
            if (p.P.Y > 12 && p.P.Z < 8) { var (e, id) = Cells(p.P * .34f); float n = Noise(p.P * .62f), ring = Smooth(.60f, .72f, n) * (1 - .55f * Smooth(.80f, .9f, n)); p.C = Vector3.Lerp(p.C, Rgb(0x41586F), .62f * ring * Smooth(1, 2.6f, x) * Smooth(12, 15, p.P.Y)); _ = (e, id); }
            float low = 1 - Smooth(2.5f, 9, p.P.Y + 1.2f * Noise(p.P * .7f)); p.C = Vector3.Lerp(p.C, Rgb(deep), .88f * low); p.Hair *= 1 - .35f * low; for (float y = 10.5f; y < 17; y += 2.6f) p.C = Vector3.Lerp(p.C, Rgb(0x4A6279), .45f * (1 - Smooth(.25f, .8f, MathF.Abs(p.P.Y - y - .4f * MathF.Sin(p.P.Z)))) * Smooth(0, .5f, p.N.X * MathF.Sign(p.P.X)));
            p.C *= .90f + .22f * Noise(p.P * .5f);
        });
        // locks along breast, belly, elbows and the backs of the thighs
        s.Grow(70, p => p.P.Y is > 13 and < 24 && p.N.Y < .15f && p.P.Z > -14 ? p.P.Z > 6 && MathF.Abs(p.P.X) < 4 && p.N.Z > .2f ? 1 : p.N.Y < -.55f && MathF.Abs(p.P.X) < 3.4f ? .55f : p.N.Z < -.5f && p.P.Y < 19 ? .6f : 0 : 0, (p, c) => s.Lock(p.P - p.N * .2f, p.P + p.Flow * (2.1f + 1.3f * c) + p.N * .55f, .62f + .25f * c, ruff with { Colour = 0xB9C9D2 }, p.N, .22f, 3).Like("trunk").Light(.05f + .08f * c), 3);

        // --- Paws: broad, like snowshoes, four toes and a claw of ice in each ---
        s.Use("paws", melt: .55f, fine: .24f); foreach (var (z, w, j) in new[] { (9.3f, 1.08f, "fore3L"), (-10.4f, 1, "hind4L") })
        {
            s.Ball(V(3.35f, 1.7f, z), V(2.15f * w, 1.55f, 2.3f * w), dark).On(j).Colour(deep).Pair(); s.Ball(V(3.35f, .35f, z + .2f), V(1.9f * w, .4f, 2.3f * w), pad).On(j).Blend(.2f).Pair();
            for (int i = 0; i < 4; i++) { float k = (i - 1.5f) / 1.5f, x = 3.35f + k * 1.55f * w, zz = z + 2.15f * w - .55f * k * k; s.Ball(V(x, 1.05f, zz), V(.72f * w, .92f, 1.12f * w), dark).On(j).Colour(0x2C4B6C).Blend(.28f).Pair(); s.Horn([V(x, 1.15f, zz + .7f), V(x + k * .12f, 1.0f, zz + 1.35f), V(x + k * .2f, .35f, zz + 1.85f)], .27f, ice).On(j).Colour(0xBFE9F2).Pair(); }
        }

        // --- Head: a broad skull, a short strong muzzle, ruff hanging from the cheeks ---
        s.Use("head", melt: .9f, fine: .2f, keep: 1.7f); var face = new Coat(Stuff.ShortFur, grey, 0xC2D0D8, Hair: .42f);
        s.Loft([V(0, 26.6f, 13.4f), V(0, 27.6f, 15.8f), V(0, 27.7f, 18.8f), V(0, 27, 21.2f), V(0, 26.2f, 23.2f)], [2.4f, 3.7f, 3.8f, 2.6f, 1.4f], [2.4f, 3.3f, 3.15f, 2.2f, 1.3f], face, sq: 2.15f).On("head").Comb(0, .25f, -1); s.Ball(V(2.35f, 26, 19.2f), V(1.7f, 1.7f, 1.9f), face).On("head").Blend(1).Pair();
        s.Ball(V(1.0f, 25.5f, 23), V(1.25f, 1.05f, 1.3f), face).On("head").Blend(.55f).Colour(0xDCE6EA).Hair(.22f).Pair(); s.Loft([V(0, 24.9f, 18.6f), V(0, 24.4f, 21.2f), V(0, 24.3f, 23.1f)], [1.9f, 1.35f, .8f], [1.1f, .8f, .55f], face).On("jaw").Blend(.25f).Colour(0xD3DEE4).Hair(.25f);
        s.Loft([V(0, 27.6f, 21.6f), V(0, 26.9f, 23.6f), V(0, 26.5f, 24.3f)], [.95f, .8f, .6f], [.6f, .55f, .4f], face).On("head").Blend(.5f).Hair(.15f); s.Ball(V(0, 26.45f, 24.3f), V(.85f, .5f, .45f), nose).On("head").Blend(.15f); s.Ball(V(.42f, 26.35f, 24.65f), V(.22f, .17f, .3f), new Coat(Stuff.WetSkin, 0x080A10)).Carve(.1f).Pair();
        s.Loft([V(.05f, 25.9f, 24.5f), V(.1f, 25, 24.3f), V(1.1f, 24.6f, 23.9f), V(2.1f, 24.75f, 22.2f)], [.08f, .12f, .14f, .06f], null, new Coat(Stuff.Skin, 0x16202F)).Carve(.1f).Pair();
        s.Loft([V(.9f, 28.9f, 21.6f), V(2.5f, 29.4f, 20.2f), V(3.9f, 29, 18.2f)], [.55f, .75f, .4f], [.45f, .58f, .35f], face).On("head").Blend(.5f).Light(.05f).Pair();
        s.Tint((ref Spot p) =>
        {
            if (p.Stuff is Stuff.WetSkin or Stuff.Skin) return; float x = MathF.Abs(p.P.X); p.C = Vector3.Lerp(p.C, Rgb(pale), .8f * Smooth(21.2f, 23, p.P.Z) * (1 - Smooth(26.3f, 27.2f, p.P.Y))); p.C = Vector3.Lerp(p.C, Rgb(0xD8E3E8), .7f * (1 - Smooth(24.8f, 26.8f, p.P.Y))); // muzzle and chin
            for (int i = 0; i < 2; i++) { float line = MathF.Abs(x - .55f - i * 1.15f - .22f * (p.P.Y - 29) * (i + 1) * .5f); p.C = Vector3.Lerp(p.C, Rgb(slate), .7f * (1 - Smooth(.14f, .42f, line)) * Smooth(28.9f, 29.8f, p.P.Y) * Smooth(14, 16, p.P.Z)); } // brow stripes
            float cheek = MathF.Abs(p.P.Y - 26.6f - (p.P.Z - 18) * .35f); p.C = Vector3.Lerp(p.C, Rgb(slate), .65f * (1 - Smooth(.16f, .5f, cheek)) * Smooth(2.8f, 3.4f, x) * (1 - Smooth(18.5f, 20, p.P.Z))); float ring = 1 - Smooth(1.5f, 2.5f, Vector3.Distance(V(x, p.P.Y, p.P.Z), V(2.3f, 27.7f, 21))); p.C = Vector3.Lerp(p.C, Rgb(0xDCE6EA), .7f * ring); p.Hair *= 1 - .6f * Smooth(20, 23, p.P.Z);
        });
        s.Eye(V(1.98f, 27.75f, 20.75f), 1.04f, V(.50f, .02f, .87f), 0x7FE0EE, Pupil.Slit, .94f, 32, 28, 13, "head", .30f, 0x0E1524);
        foreach (float q in new[] { 1f }) { s.Horn([V(q * .85f, 24.9f, 23.5f), V(q * .9f, 23.8f, 23.7f), V(q * .82f, 22.6f, 23.3f)], .32f, ice, .05f).On("head").Colour(0xE6F4F7).Pair(); for (int i = 0; i < 4; i++) s.Whisker([V(1.5f, 25.5f + i * .25f, 23.5f), V(4, 25.5f + i * .7f, 22.9f), V(6.4f - i * .4f, 24.7f + i * 1.15f, 21.6f)], .045f, new Coat(Stuff.Horn, 0xE8F2F5)).On("head").Pair(); }
        // ears with long dark tufts
        s.Use("ears", melt: .3f, fine: .2f, keep: 1.3f); s.Loft([V(2.5f, 29.6f, 17.6f), V(3.5f, 32, 16.9f), V(4.3f, 34.6f, 16)], [1.75f, 1.35f, .2f], [.95f, .7f, .15f], face, V(0, .2f, 1)).On("earL").Tip(deep, .35f, .95f).Pair(); s.Loft([V(2.7f, 30.3f, 18.5f), V(3.5f, 32, 17.7f), V(4.1f, 33.9f, 16.7f)], [1.05f, .8f, .1f], [.8f, .6f, .1f], dark, V(0, .2f, 1)).Carve(.25f).Pair();
        for (int i = 0; i < 3; i++) s.Lock(V(4.2f + .1f * i, 34, 16.2f - .2f * i), V(5.1f + .35f * i, 38.2f - .7f * i, 15 - .8f * i), .36f, new Coat(Stuff.LongFur, deep), V(.3f, 0, 1), .15f).On("earL").Pair(); foreach (var (x, y, l) in new[] { (2.9f, 30.3f, 2.1f), (3.3f, 31, 2), (2.4f, 30.5f, 1.8f) }) s.Lock(V(x, y, 18.2f), V(x - .2f, y + l, 18.7f), .36f, ruff, V(0, 0, 1), .2f, 3).On("earL").Pair();
        // the ruff: three tiers of hanging locks, longest in front
        foreach (float q in new[] { 1f }) for (int row = 0; row < 3; row++) for (int i = 0; i < 6; i++) { float t = i / 5f, y = 28.4f - 4.2f * t, z = 18.1f - row * 1.15f + .7f * t, x = 3.45f + .35f * MathF.Sin(t * 3.1f) + row * .18f, l = (3 + 2.5f * t) * (1 - .10f * row); var o = Vector3.Normalize(V(.85f, -.05f, .45f)); s.Lock(V(x - .5f, y, z), V(x + 1.9f - 1.1f * t + .15f * ((i * 7 + row * 3) % 5), y - l, z - 1.2f + .9f * t), 1.02f - .06f * row, ruff, o, .42f).On("head").Light(-.05f * row - .05f * ((i + row) % 2)).Tip(0xE9F0F2, .3f, 1).Pair(); }
        for (int i = -2; i <= 2; i++) s.Lock(V(i * .55f, 24.6f, 21.2f - MathF.Abs(i) * .5f), V(i * .75f, 21.6f + MathF.Abs(i) * .5f, 20.9f - MathF.Abs(i) * .4f), .62f, ruff, V(0, 0, 1), .25f, 3).On("jaw").Light(-.03f);

        // --- Tail, ringed, with a sickle of ice ---
        s.Use("tail", melt: .6f).Loft(tail, [1.7f, 1.9f, 2.05f, 2.1f, .9f], null, fur, V(1, 0, 0)).On("tail1", "tail2", "tail3", "tail4"); s.Tint((ref Spot p) => { float r = MathF.Abs(MathF.IEEERemainder(p.U * 6.3f, 1)); p.C = Vector3.Lerp(p.C, Rgb(0x465E77), .7f * (1 - Smooth(.16f, .30f, r)) * Smooth(.12f, .2f, p.U) * (p.N.Y > -.4f ? 1 : .4f)); p.C = Vector3.Lerp(p.C, Rgb(deep), .92f * Smooth(.76f, .84f, p.U)); });
        foreach (var (dx, dy, dz, l, w) in new[] { (0f, .72f, -.7f, 5.6f, .95f), (.42f, .55f, -.75f, 4.2f, .75f), (-.42f, .5f, -.75f, 4, .75f), (.15f, .95f, -.25f, 3.6f, .6f) }) { var d = Vector3.Normalize(V(dx, dy, dz)); s.Crystal(tail[4] - d * .9f, tail[4] + d * l, w, ice, 5, .28f).On("tail4").Tip(0xE8FAFF, .2f, 1); }

        // --- The mane: clusters of ice blades, longest over the shoulders, growing out of the fur ---
        Vector3[] ridge = [V(0, 30.6f, 14.6f), V(0, 30, 11), V(0, 29.2f, 7), V(0, 27.8f, 2.5f), V(0, 26.9f, -2.5f), V(0, 27.4f, -8)]; var rnd = new Random(7); Row(ridge, 11, (i, u, at, _) =>
        {
            float big = 3.1f + 4.9f * MathF.Exp(-MathF.Pow((u - .36f) / .30f, 2)); string j = at.Z > 12 ? "neck1" : at.Z > 1 ? "chest" : at.Z > -5 ? "spine1" : "root"; for (int k = 0; k < (u < .75f ? 3 : 2); k++) { float q = k == 0 ? (i % 2 == 0 ? .35f : -.35f) : k == 1 ? 1.25f : -1.25f, l = big * (k == 0 ? 1 : .62f) * (.85f + .3f * rnd.NextSingle()); var d = Vector3.Normalize(V(q * .30f, .74f, -.62f - .1f * rnd.NextSingle())); var b = at + V(q * .75f, -1.1f - MathF.Abs(q) * .25f, k * .5f); s.Crystal(b, b + d * (l + .8f), .50f + .07f * l, ice, 5, .34f, .62f, V(1, 0, 0)).On(j).Tip(k == 0 ? 0xF0FCFFu : 0xD3F1F8, .15f, 1).Light(-.06f * k); }
        });
    }
}
