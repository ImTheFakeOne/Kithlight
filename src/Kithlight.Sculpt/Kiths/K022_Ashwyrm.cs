using System.Numerics; using Kithlight.Core.Models; using static Kithlight.Sculpting.Sculpt; using static Kithlight.Sculpting.HandB;
namespace Kithlight.Sculpting;

/// <summary>A wyrm like a lava flow that has crusted over: ash on top, fire where the crust has split.</summary>
public static class Ashwyrm
{
    static Vector3[] Way() { var l = new List<Vector3> { V(0, 29.8f, 3.4f), V(0, 27.4f, -.6f), V(0, 23.4f, -1.9f), V(.5f, 19.6f, -.4f), V(2.1f, 16.4f, 1.6f), V(4.5f, 13.9f, 2f) }; for (int i = 0; i <= 17; i++) { float t = i / 17f * 2.4f, a = MathF.PI / 2 + t * MathF.Tau, r = Thick(t), R = 5.1f + 4.8f * t; l.Add(V(MathF.Sin(a) * R, r + MathF.Max(0, (2 - t) * 4.75f), MathF.Cos(a) * R - .8f)); } return [.. l]; }
    static float Thick(float t) => t < 1 ? 3.15f : Mix(3.15f, .45f, MathF.Pow((t - 1) / 1.4f, 1.6f));
    [Kith(22)] public static void Make(Sculpt s)
    {
        var ash = new Coat(Stuff.Scale, 0x3D3431, 0x2A2322, Gloss: -.25f); var face = new Coat(Stuff.Scale, 0x443A36, 0x54433A, Gloss: -.2f); var pit = new Coat(Stuff.Skin, 0x120C0D); var fire = new Coat(Stuff.Ember, 0xF07A22, Glow: .95f); var horn = new Coat(Stuff.Horn, 0x2A2326, null, Gloss: .1f);
        s.Face = 30; var way = Way(); float[] w = [2.35f, 2.45f, 2.5f, 2.7f, 2.9f, 3.1f, .. Enumerable.Range(0, 18).Select(i => Thick(i / 17f * 2.4f))]; float U(int i) => i / (way.Length - 1f); Vector3 At(float u) { float k = u * (way.Length - 1); int i = Math.Min((int)k, way.Length - 2); return Vector3.Lerp(way[i], way[i + 1], k - i); }
        s.Joint("neck2b", "root", At(U(4)).X, At(U(4)).Y, At(U(4)).Z, Anim.Neck).Joint("neck1b", "neck2b", 0, 23.4f, -1.9f, Anim.Neck).Joint("head", "neck1b", 0, 29.4f, 2.8f, Anim.Skull).Joint("jaw", "head", 0, 29, 5.6f, Anim.Jaw, .4f);
        var js = new List<(string, float)> { ("head", 0), ("neck1b", U(1)), ("neck2b", U(2)), ("mid", U(4)) }; var turns = new List<Vector3>(); for (int i = 6; i < way.Length - 1; i++) { turns.Add(way[i]); js.Add(("coil" + turns.Count, U(i))); s.Joint("coil" + turns.Count, turns.Count == 1 ? "root" : "coil" + (turns.Count - 1), way[i].X, way[i].Y, way[i].Z, Anim.Coil, 1, turns.Count == 1 ? 1 : 0); }

        float Crack(Vector3 p, out float heat) { heat = Smooth(.50f, .68f, Noise(p * .15f + V(3, 7, 1))); var q = p * .30f + V(1, 1, 1) * .45f * Noise(p * .5f); return Cells(q).Edge; }
        void Skin_() => s.Relief(.5f, p => { float e = Crack(p, out float heat); return .46f * heat * (1 - Smooth(.03f, .16f, e)); }).Tint((ref Spot p) =>
        {
            var q = p.P; float e = Crack(q, out float heat); Life(ref p, .22f, 0x241D1E, .7f, .3f); float top = Smooth(.1f, .95f, p.N.Y); To(ref p, 0x7C726B, top * .7f * Smooth(.3f, .65f, Noise(q * .5f))); To(ref p, 0x5C4436, .7f * Smooth(-.1f, -.8f, p.N.Y));
            float ring = MathF.Abs(MathF.Sin(p.U * 40)); To(ref p, 0x1D1718, .35f * (1 - Smooth(.05f, .3f, ring))); if (q.Y > 15.5f) { float front = Smooth(.2f, .7f, p.N.Z); To(ref p, 0x7A5A44, front * .75f); To(ref p, 0x2A1F1C, front * .8f * (1 - Smooth(.1f, .35f, MathF.Abs(MathF.Sin(q.Y * 2.2f))))); }   // plates down the throat
            To(ref p, 0x1A1314, heat * .8f * (1 - Smooth(.15f, .42f, e))); float hot = heat * (1 - Smooth(.05f, .17f, e)); if (hot > .02f) { To(ref p, 0xE2581A, hot); To(ref p, 0xFFB648, heat * (1 - Smooth(.01f, .08f, e))); p.Glow = MathF.Max(p.Glow, hot); if (hot > .5f) p.Stuff = Stuff.Ember; }
        });
        int cut = 4; s.Joint("mid", "root", way[cut].X, way[cut].Y, way[cut].Z, Anim.Fin, 0); float V0(float u) => (u - U(cut)) / (1 - U(cut));
        Tube(s, "body", way[cut..], w[cut..], null, 5, ash, [("mid", 0), .. js.Where(j => j.Item1.StartsWith("coil")).Select(j => (j.Item1, V0(j.Item2)))], .27f, null, V(0, 1, .01f), .8f, true);
        s.Loft(way[..(cut + 2)].Reverse().ToArray(), w[..(cut + 2)].Reverse().ToArray(), null, ash, V(0, .3f, -1)).On("mid", "neck2b", "neck1b", "head").Ends(.9f).Blend(.05f).Bend(.2f); Skin_();

        // --- Spines: black glass, violet where they thin, hot at the tip ---
        Painter glass = (ref Spot p) => { To(ref p, 0x4B3566, Smooth(.15f, .7f, p.U)); To(ref p, 0xE8702A, Smooth(.86f, .97f, p.U)); p.Glow = MathF.Max(p.Glow, .8f * Smooth(.88f, .98f, p.U)); p.C *= .85f + .3f * MathF.Abs(MathF.Sin(p.U * 14)); };
        for (int i = 0; i < 17; i++)
        {
            float u = U(5) + (1 - U(5)) * (.02f + .90f * i / 16f); var c = At(u); var d = Vector3.Normalize(At(MathF.Min(1, u + .02f)) - At(u - .02f)); var o = Vector3.Normalize(V(c.X, 0, c.Z + .8f)); var n = Vector3.Normalize(Vector3.UnitY * (c.Y > 10 ? .9f : .55f) + o * .8f); float r = Mix(3.3f, .5f, MathF.Pow(i / 16f, 2.6f)), l = (2.9f + 1.5f * Noise(V(i * 1.9f, 0, 0))) * (r / 3.3f * .8f + .25f); var b = c + n * r * .86f;
            s.Horn([b, b + n * l * .5f + d * l * .15f, b + n * l * .9f + d * l * .62f], .95f * (r / 3.3f * .8f + .2f), horn).Tip(0x54396F, .15f, .8f).On(js.Last(j => j.Item2 <= u).Item1);
        }
        foreach (var (y, z, l) in new[] { (26.4f, -3.7f, 2f), (23.3f, -4.4f, 2.5f), (20, -3.4f, 2.7f), (17, -.9f, 2.6f) }) s.Horn([V(y < 20.5f ? .4f : 0, y, z + .5f), V(.2f, y + .3f, z - l * .5f), V(.1f, y - .7f, z - l)], .62f, horn).Tip(0x54396F, .15f, .8f).On(y > 23.2f ? "neck1b" : "neck2b");

        // --- Head: a long flat wedge under heavy brows; the fire inside shows along the lips ---
        s.Use("head", melt: .9f, fine: .17f, keep: 1.7f); s.Loft([V(0, 29.6f, 1.4f), V(0, 30.5f, 4), V(0, 30.3f, 6.8f), V(0, 29.5f, 10), V(0, 28.9f, 12.8f)], [2.1f, 3.3f, 3.1f, 2.05f, 1.35f], [1.9f, 2.4f, 2.15f, 1.5f, .95f], face, sq: 2.5f).On("head"); s.Loft([V(0, 28.3f, 3), V(0, 27.9f, 7), V(0, 27.9f, 11.8f)], [2.2f, 2.2f, 1], [1.1f, .85f, .5f], face, sq: 2.4f).On("jaw").Blend(.5f);
        s.Ball(V(2.5f, 29, 4.6f), V(1.3f, 1.5f, 2.3f), face).On("head").Pair(); s.Loft([V(0, 28.45f, 13.4f), V(1.15f, 28.5f, 12), V(2.25f, 28.7f, 9), V(2.9f, 28.9f, 5.8f)], [.3f, .32f, .34f, .1f], [.11f, .13f, .15f, .06f], fire).Carve(.12f).Pair(); s.Loft([V(.85f, 31.9f, 9), V(2.5f, 32.3f, 7), V(3.4f, 31.3f, 3.6f)], [.55f, .95f, .6f], [.5f, .7f, .5f], face).On("head").Blend(.7f).Pair(); s.Ball(V(.62f, 29.6f, 13.3f), V(.26f, .22f, .4f), fire).Carve(.12f).Pair(); s.Loft([V(0, 31.9f, 7.4f), V(0, 31, 10.2f), V(0, 30.1f, 12.2f)], [.35f, .4f, .2f], [.35f, .35f, .2f], face).On("head").Blend(.8f);
        s.Tint((ref Spot p) => { if (p.Stuff != Stuff.Scale) return; var q = V(MathF.Abs(p.P.X), p.P.Y, p.P.Z); Life(ref p, .4f, 0x271F20, .6f, .25f); To(ref p, 0x7C726B, .6f * Smooth(.45f, 1, p.N.Y) * Smooth(.3f, .6f, Noise(q * .7f))); To(ref p, 0x6B4E3C, .6f * Smooth(28.3f, 27.6f, q.Y)); To(ref p, 0x191112, .95f * Spotted(q, V(2.9f, 30.5f, 6.9f), V(1.3f, 1.05f, 1.7f), .6f)); float lip = MathF.Abs(q.Y - (28.45f + .05f * (13.4f - q.Z))); To(ref p, 0x1A1112, .8f * Smooth(.75f, .25f, lip) * Smooth(5, 6.5f, q.Z)); });
        s.Eye(V(2.55f, 30.75f, 7.35f), .95f, V(.80f, .05f, .60f), 0xD98A28, Pupil.Slit, .92f, 20, 25, -10, "head", .55f, 0x130C0C);
        foreach (float k in new[] { 0, .9f, 1.8f }) { s.Horn([V(1.0f + k * .5f, 28.8f - .05f * k, 11.9f - k * 1.4f), V(1.05f + k * .52f, 28.25f, 12 - k * 1.4f), V(1.0f + k * .5f, 27.8f, 11.9f - k * 1.4f)], .2f, new Coat(Stuff.Horn, 0x9C8466)).On("head").Pair(); }
        s.Use("horns", melt: .2f, fine: .2f); Vector3[] big = [V(2, 31.8f, 3), V(3.1f, 34.4f, .9f), V(4.3f, 37.6f, -.9f), V(5.0f, 41, -1.4f)], low = [V(3, 30.6f, 2.6f), V(5, 31, .6f), V(7.1f, 32, -1.2f), V(8.9f, 34, -1.9f)], back = [V(2.7f, 29.2f, 2.6f), V(4.2f, 28.6f, 1), V(5.8f, 28.5f, -.6f)];
        var u1 = Along(big); var u2 = Along(low); s.Loft(big, [1.25f, 1.05f, .72f, .1f], null, horn, V(0, 0, 1), 2.4f).On("head").Pair(); s.Loft(low, [.95f, .8f, .55f, .08f], null, horn, V(0, 0, 1), 2.4f).On("head").Pair(); s.Loft(back, [.7f, .5f, .08f], null, horn, V(0, 0, 1)).On("head").Pair();
        s.Relief(.14f, p => { float u = p.Y > 32.9f && MathF.Abs(p.X) < 5.6f || p.Y > 35 ? u1(p) : u2(p); return .12f * (1 - Smooth(.1f, .5f, MathF.Abs(MathF.Sin(u * 30)))) * (1 - u); }); s.Tint((ref Spot p) => { glass(ref p); To(ref p, 0x1C1719, .5f * (1 - Smooth(.1f, .5f, MathF.Abs(MathF.Sin(p.U * 30))))); });
    }
}
