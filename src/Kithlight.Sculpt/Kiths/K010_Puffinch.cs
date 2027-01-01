using System.Numerics; using Kithlight.Core.Models; using static Kithlight.Sculpting.Sculpt;
namespace Kithlight.Sculpting;

/// <summary>A round young bird of the sea cliffs: teal above, cream below, a dark stripe through a pale blue eye, and a crest it hasn't grown into.</summary>
public static class Puffinch
{
    [Kith(10)] public static void Make(Sculpt s)
    {
        var teal = new Coat(Stuff.Feather, 0x33685F, 0x2A5E5E); var cream = new Coat(Stuff.Feather, 0xC4B494, 0xA0907A); var wing = new Coat(Stuff.Feather, 0x1E4448, 0x1A363C); var cover = new Coat(Stuff.Feather, 0x33685F, 0x255558); var bill = new Coat(Stuff.Horn, 0xB57429, 0x824E20, Gloss: 0);
        s.Joint("chest", "root", 0, 13.2f, 1.6f, Anim.Chest).Joint("neck1", "chest", 0, 16.6f, 3.2f, Anim.Neck).Joint("head", "neck1", 0, 19.2f, 4, Anim.Skull).Joint("jaw", "head", 0, 19.4f, 7.6f, Anim.Jaw, .35f).Joint("crest", "head", 0, 23.6f, 5, Anim.Ear, .5f).Chain("tail", "root", Anim.Link, [V(0, 10.6f, -6.4f), V(0, 9.8f, -9)], .7f);
        s.Use("bird", melt: 1.6f, fine: .17f);
        s.Loft([V(0, 9.9f, -8.4f), V(0, 10.6f, -5.4f), V(0, 11.6f, -.8f), V(0, 13.6f, 2.7f), V(0, 17.2f, 4), V(0, 19.6f, 4.2f)], [1.3f, 3.6f, 5.8f, 5.9f, 4.4f, 3.6f], [1.1f, 3.3f, 5.7f, 5.8f, 4.2f, 3.4f], teal, V(0, .8f, -.6f)).On("tail1", "root", "chest", "neck1", "head");
        s.Loft([V(0, 20.1f, 1.4f), V(0, 20.9f, 3.6f), V(0, 20.9f, 6.2f), V(0, 20.2f, 8.5f), V(0, 19.9f, 9.6f)], [2.7f, 4, 4.2f, 3, 1.9f], [2.6f, 3.9f, 4.1f, 2.9f, 1.6f], teal).On("head").Blend(1.8f); s.Ball(V(2.3f, 19, 6), V(1.9f, 1.8f, 2.4f), teal).On("head").Blend(1.4f).Pair();
        s.Loft([V(2.7f, 22.6f, 5.2f), V(3.75f, 22.2f, 7), V(2.5f, 21.1f, 9.2f)], [.5f, .55f, .3f], [.4f, .42f, .25f], teal).On("head").Blend(.7f).Pair();
        BirdParts.Wing(s, "bird", "chest", V(4.3f, 15.9f, 2.2f), V(7.3f, 15.6f, .2f), V(10.3f, 16, -.2f), V(13.1f, 16.4f, -2), .95f, teal, cover, wing, 7.6f, 5.6f, 8, 6, .95f, 1); BirdParts.Leg(s, "bird", V(2.3f, 8.6f, .9f), V(2.5f, 4.3f, -.9f), V(2.7f, 1.1f, .5f), .82f, 2.5f, cream);
        s.Use("bird"); s.Tint((ref Spot p) =>
        {
            var q = p.P; float n = Noise(q * .55f) * .5f + Noise(q * 1.5f) * .5f, ax = MathF.Abs(q.X); float line = q.Z - (1.2f * q.Y - 19.3f) + (n - .5f) * 1.6f - Smooth(3, 7, ax) * 1.2f; if (q.Y > 18.5f) line = MathF.Min(line, 2 * (20.8f - q.Y) + (n - .5f)); if (ax > 6.4f) line = -2;
            var back = Vector3.Lerp(Rgb(0x2A5A57), Rgb(0x427A70), n); back = Vector3.Lerp(back, Rgb(0x1F4A4E), .55f * Smooth(.4f, .9f, p.N.Y) * Smooth(.45f, .7f, Noise(q * .4f))); back = Vector3.Lerp(back, Rgb(0x245458), .5f * Smooth(17, 14, q.Y) * Smooth(3, -5, q.Z)); var front = Vector3.Lerp(Rgb(0xB3A184), Rgb(0xD3C6A8), n); front = Vector3.Lerp(front, Rgb(0x8C7B69), .55f * Smooth(11, 7.5f, q.Y)); front = Vector3.Lerp(front, Rgb(0xA98E6A), .35f * Smooth(.55f, .7f, Noise(q * .8f + V(3, 1, 8))) * Smooth(18, 15, q.Y));
            p.C = Vector3.Lerp(back, front, Smooth(-.5f, .5f, line)); float stripe = MathF.Abs(q.Y - (21.1f + (6.5f - q.Z) * .32f)); p.C = Vector3.Lerp(p.C, Rgb(0x14292F), (1 - Smooth(.7f, 1.25f, stripe + (n - .5f) * .5f)) * Smooth(.5f, 2, q.Z) * Smooth(1, 2, ax) * .95f); p.Flow = q.Y > 18.5f ? Vector3.Normalize(V(q.X * .05f, q.Y > 21 ? .1f : -.5f, -1)) : Vector3.Normalize(V(0, -1, -.75f));
        });
        s.Eye(V(3.28f, 20.55f, 7.1f), .98f, V(.84f, .04f, .54f), 0x4E9CBC, Pupil.Round, .88f, upper: 25, lower: 26, tilt: -8, joint: "head", glow: .1f, pit: 0x10181C);
        s.Use("bill", melt: .25f, fine: .1f, keep: 1.5f); s.Loft([V(0, 20.25f, 8.6f), V(0, 20.35f, 10.2f), V(0, 19.9f, 12), V(0, 19.1f, 13.4f)], [1.75f, 1.35f, .8f, .12f], [1.35f, 1.1f, .72f, .14f], bill, sq: 2.3f).On("head"); s.Ball(V(1.05f, 20.7f, 10.2f), V(.35f, .18f, .4f), BirdParts.Claw).Carve(.1f).Pair(); s.Use("bill2", melt: .2f, fine: .1f).Loft([V(0, 19.35f, 8.4f), V(0, 19.1f, 10), V(0, 18.95f, 11.5f), V(0, 18.85f, 12.5f)], [1.5f, 1.15f, .65f, .1f], [.75f, .55f, .32f, .1f], bill).On("jaw"); s.Use("bill").Tint(Bill); s.Use("bill2").Tint(Bill);
        // Crest, tail, and ruffled places where the coat meets the sky.
        foreach (var (x, y, z, tx, ty, tz, w) in new[] { (0f, 24.4f, 7.2f, .2f, 29.8f, 3.6f, 1.05f), (.9f, 24.1f, 6.6f, 1.5f, 29.4f, 2.1f, 1.05f), (-.9f, 24.1f, 6.6f, -1.4f, 28.9f, 2.6f, 1.05f), (1.7f, 23.6f, 5.8f, 2.9f, 27.7f, 1.4f, 1), (-1.7f, 23.6f, 5.8f, -2.8f, 27.9f, 1.7f, 1), (.1f, 24.4f, 5.6f, .3f, 29.5f, .4f, 1.1f), (.9f, 24, 4.9f, 1.4f, 28, -1, 1), (-.9f, 24, 4.9f, -1.5f, 28.3f, -.7f, 1), (0, 24.1f, 4, -.1f, 27.4f, -2, 1.05f), (2.3f, 22.9f, 4.8f, 3.5f, 25.6f, .7f, .9f), (-2.3f, 22.9f, 4.8f, -3.5f, 25.8f, .9f, .9f) }) s.Feather(V(x, y - .8f, z), V(tx, ty, tz), w * .8f, teal, V(x * .3f, .2f, 1), 1.1f, 6).On("crest").Tip(0x5C9C8C, .35f).Light(x * .03f).Tint((ref Spot q) => q.C *= .74f + .32f * MathF.Abs(q.V - .5f) * 2);
        foreach (var (x, a, l) in new[] { (0f, 0f, 7.6f), (.55f, 5, 7.9f), (-.55f, -5, 7.9f), (1.05f, 11, 8), (-1.05f, -11, 8), (1.5f, 18, 7.4f), (-1.5f, -18, 7.4f) }) { float r = a * MathF.PI / 180; BirdParts.Quill(s, V(x, 10.4f - MathF.Abs(x) * .12f, -7.2f), V(MathF.Sin(r), -.22f, -MathF.Cos(r)), l, 1, MathF.Abs(a) is > 8 and < 14 ? wing : cover, "tail2", .03f, null, -.05f); }
        BirdParts.Scapulars(s, V(4.05f, 16.2f, 2.5f), 5.2f, 1.15f, cover, "chest");
        s.Use("bird").Grow(60, q => q.P.Y < 11 && MathF.Abs(q.P.X) < 6 && q.P.Y > 6.2f ? 1 : 0, (q, c) => s.Lock(q.P - q.N * .2f, q.P + Vector3.Normalize(q.Flow + q.N * (.10f + .15f * c)) * (1.5f + .8f * c), .42f, teal, q.N, .12f, 3).Like("bird").Light(c * .06f - .03f), 4);
    }
    static void Bill(ref Spot p) { float n = Noise(p.P * V(2, 2, .7f)); p.C *= .78f + .4f * n; p.C = Vector3.Lerp(p.C, Rgb(0x6B3A1C), .6f * Smooth(10, 8.6f, p.P.Z)); p.C = Vector3.Lerp(p.C, Rgb(0xD9A050), .4f * Smooth(.5f, 1, p.N.Y)); }
}
