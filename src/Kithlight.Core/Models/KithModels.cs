using System.Numerics;
using static Kithlight.Core.Models.MeshBuilder;
namespace Kithlight.Core.Models;

/// <summary>Every sculpt in the game. Add a case here for each new species.</summary>
public static partial class KithModels
{
    public const int Guide = 100, Rival = 110, Pickup = 130; // Rival + element, Pickup + kind
    static readonly Dictionary<int, KithMesh> cache = new();
    public static KithMesh Get(int id) { lock (cache) if (cache.TryGetValue(id, out var have)) return have; Warm(); var m = Make(id); lock (cache) return cache.TryGetValue(id, out var first) ? first : cache[id] = m; }
    static int warm;
    /// <summary>Has the sculpted kith read from their files on a thread of its own, once, so that nobody waits for one that walks into view.</summary>
    public static void Warm()
    {
        if (Interlocked.Exchange(ref warm, 1) != 0) return; new Thread(() => { foreach (var s in GameData.AllSpecies) { try { lock (cache) if (cache.ContainsKey(s.No)) continue; var m = Sculpted(s.No); if (m is null) continue; lock (cache) cache.TryAdd(s.No, m); } catch { } } }) { IsBackground = true, Priority = ThreadPriority.BelowNormal, Name = "Kith from their files" }.Start();
    }
    /// <summary>What went wrong with the files, for the log.</summary>
    public static readonly System.Collections.Concurrent.ConcurrentQueue<string> Troubles = new();
    /// <summary>The body baked from src/Kithlight.Sculpt, or null while nobody has sculpted this one, or its file can't be read.</summary>
    static KithMesh? Sculpted(int id)
    {
        try { using var f = typeof(KithModels).Assembly.GetManifestResourceStream($"kith.{id:000}"); if (f is null) return null; var b = new byte[f.Length]; f.ReadExactly(b); return KithSkin.Read(b); } catch (Exception e) { Troubles.Enqueue($"Kith {id} is drawn the old way: {e.Message}"); return null; }
    }
    static KithMesh Make(int id)
    {
        var b = new MeshBuilder(); if (id == Guide) { Tallow(b); return b.Build(1.25f); }
        if (id is > Rival and <= Rival + 12) { Keeper(b, ElementColor((Element)(id - Rival)), ElementDark((Element)(id - Rival))); return b.Build(1.75f); }
        if (IsFolk(id)) return Person(b, id);
        if (IsRoadLamp(id)) { RoadLampPost(b, id == RoadLampLit); var lamp = b.Build(b.Top); lamp.Still = true; return lamp; }
        if (id >= Lantern) { LanternItem(b, id - Lantern); return b.Build(LanternHeight(id - Lantern)); }
        if (id >= Pickup) { PickupItem(b, id - Pickup); return b.Build(.42f); }
        if (Sculpted(id) is { } body) return body;
        switch (id)
        {
            case <= 3: Kiln(b, id - 1); break; case <= 6: Ray(b, id - 4); break; case <= 9: Stag(b, id - 7); break; case 10: Puffinch(b); break; case 11: Squallard(b); break; case 12: Cobblet(b); break; case 13: Menhirn(b); break;
            case 14: Cat(b, 0); break; case 15: Cat(b, 1); break; case 16: Moth(b, 0); break; case 17: Moth(b, 1); break; case 18: Halo(b, 0); break; case 19: Halo(b, 1); break; case 20: Bitterush(b); break; case 21: Crageram(b); break; case 22: Ashwyrm(b); break; case 23: Auroreel(b); break; case 24: Vesperine(b); break; case <= 26: Snail(b, id - 25); break; case <= 28: Cricket(b, id - 27); break; case <= 30: Quill(b, id - 29); break; case <= 32: Pangolin(b, id - 31); break; case <= 34: Fungus(b, id - 33); break; case <= 36: Owl(b, id - 35); break; default: Far(b, id); break;
        }
        return b.Build(GameData.GetSpecies(id).HeightYalms);
    }
    public static uint ElementColor(Element e) => e switch { Element.Fire => 0xF0803C, Element.Water => 0x3FA9D8, Element.Plant => 0x7DB04A, Element.Wind => 0x8FD6C4, Element.Earth => 0xB59A78, Element.Ice => 0xA9D6F2, Element.Shadow => 0x8468C0, Element.Light => 0xF2CF63, Element.Storm => 0xF5E04A, Element.Metal => 0xB4BECB, Element.Venom => 0xB66BC4, Element.Mind => 0xF08FB4, _ => 0xC9C2B4 };
    public static uint ElementDark(Element e) => e switch { Element.Fire => 0x7A2E1E, Element.Water => 0x1D4A73, Element.Plant => 0x35552B, Element.Wind => 0x2F6F70, Element.Earth => 0x5C4A3A, Element.Ice => 0x46749E, Element.Shadow => 0x392C63, Element.Light => 0x9A7430, Element.Storm => 0x7A6A12, Element.Metal => 0x515C6C, Element.Venom => 0x552A66, Element.Mind => 0x8A3A60, _ => 0x5B564E };

    // 1-3: a round beetle with a working kiln for a belly
    static void Kiln(MeshBuilder b, int s)
    {
        const uint shell = 0x7A3B2C, dark = 0x3E211F, clay = 0xC97B4E, fire = 0xFFA23A, hot = 0xFFE08A;
        b.Part(0, V(0, .5f, 0), Anim.Body); b.Ball(V(0, .52f, -.12f), V(.50f, .40f, .56f), clay, 0x8A4A33, seg: 14, ring: 9);
        // glowing kiln mouth and seams
        b.Bias = .06f; b.Ball(V(0, .44f, -.12f), V(.525f, .065f, .585f), fire, hot, null, 1, 16, 4); b.Bias = .12f;
        foreach (var x in new[] { -.20f, .20f }) b.Ball(V(x, .62f, -.17f), V(.36f, .37f, .56f), shell, dark, Rot(0, 0, x > 0 ? -10 : 10), 0, 14, 8);
        b.Bias = .20f; b.Tube([V(0, .84f, .32f), V(0, .97f, .04f), V(0, .98f, -.24f), V(0, .86f, -.56f)], .032f, .026f, fire, hot, 1); b.Bias = .1f;
        int vents = s == 0 ? 1 : s == 1 ? 3 : 5; for (int i = 0; i < vents; i++) { float x = vents == 1 ? 0 : (i - (vents - 1) / 2f) * .20f, z = -.30f - .10f * MathF.Abs(x), h = (s == 0 ? .16f : .24f) + (s == 2 ? .12f : 0) - MathF.Abs(x) * .25f; b.Limb(V(x, .82f, z), V(x * 1.25f, .92f + h, z - .07f), .085f, .065f, dark, clay); b.Ball(V(x * 1.25f, .95f + h, z - .075f), V(.052f, .03f, .052f), hot, fire, null, 1, 7, 4); }
        b.Bias = 0; Sides(q => { for (int i = 0; i < 3; i++) { float z = .22f - i * .30f; b.Part(1, V(q * .34f, .36f, z), Anim.Leg, 1, i * 2.1f + (q > 0 ? 3.1f : 0)); b.Limb(V(q * .32f, .36f, z), V(q * .60f, .30f, z + .03f), .075f, .06f, dark); b.Limb(V(q * .60f, .30f, z + .03f), V(q * .66f, .05f, z + .08f), .06f, .045f, dark, clay); } }); b.Bias = 0;
        int head = b.Part(1, V(0, .50f, .36f), Anim.Head); b.Ball(V(0, .50f, .50f), V(.29f, .26f, .24f), shell, clay, seg: 12, ring: 8);
        Sides(q => { b.Use(head); b.Eye(V(q * .145f, .54f, .69f), .088f, V(q * .35f, .05f, 1), 0xFFB347); b.Limb(V(q * .10f, .38f, .66f), V(q * .05f, .34f, .76f), .035f, .015f, dark); });
        b.Use(head);
        if (s == 0) b.Limb(V(0, .70f, .56f), V(0, .84f, .66f), .06f, .025f, dark, clay);
        else { float k = s == 1 ? .55f : 1f; b.Tube([V(0, .66f, .58f), V(0, .84f + .06f * k, .76f), V(0, 1.02f + .30f * k, .84f + .1f * k)], .11f * (.7f + .3f * k), .06f, dark, shell); Sides(q => { b.Use(head); b.Tube([V(0, 1.0f + .27f * k, .84f + .1f * k), V(q * .16f * k, 1.12f + .34f * k, .88f + .1f * k), V(q * .30f * k, 1.20f + .46f * k, .80f + .1f * k)], .06f, .022f, shell, clay); }); b.Ball(V(0, 1.02f + .30f * k, .84f + .1f * k), .085f * (.6f + .4f * k), fire, hot, 1, 8, 5); }
        if (s == 2) Sides(q => { b.Use(1); for (int i = 0; i < 3; i++) b.Crystal(V(q * .40f, .66f, .10f - i * .24f), V(q * .74f, .92f - i * .06f, .02f - i * .28f), .085f, 0x6E6560, 0xA89888); });
    }
    // 4-6: a kite ray that swims through the air
    static void Ray(MeshBuilder b, int s)
    {
        uint top = s == 0 ? 0x4CB6D8u : s == 1 ? 0x2F8FC4u : 0x25629Bu, edge = s == 2 ? 0x9FE8E0u : 0x8FE3EAu; const uint belly = 0xF3EFE0, gold = 0xF6C667; b.Hover = .45f + s * .1f; float y = .55f, w = 1f + s * .18f;
        b.Part(0, V(0, y, 0), Anim.Body, 2); b.Ball(V(0, y, .02f), V(.30f, .17f, .46f), top, belly, seg: 14, ring: 8);
        b.Ball(V(0, y + .02f, .36f), V(.24f, .16f, .18f), top, belly, seg: 12, ring: 7);
        Sides(q => { b.Eye(V(q * .17f, y + .08f, .47f), .085f, V(q * .55f, .12f, 1), 0xFFD36B); b.Tube([V(q * .11f, y - .01f, .50f), V(q * .13f, y - .02f, .62f), V(q * .07f, y + .01f, .70f)], .04f, .015f, top, edge); });
        Sides(q =>
        {
            int wing = b.Part(1, V(q * .20f, y, 0), q < 0 ? Anim.WingL : Anim.WingR, .8f); b.Sheet(V(q * .16f, y + .03f, 0), [V(q * .14f, y + .02f, .40f), V(q * .48f * w, y + .05f, .30f), V(q * .86f * w, y + .10f, -.02f), V(q * .52f * w, y + .04f, -.22f), V(q * .30f, y + .02f, -.42f), V(q * .10f, y, -.46f)], top, edge);
            b.Tube([V(q * .14f, y + .02f, .40f), V(q * .48f * w, y + .05f, .30f), V(q * .86f * w, y + .10f, -.02f)], .045f, .02f, top, gold); b.Bias = .06f; b.Ball(V(q * .42f * w, y + .06f, .04f), V(.085f, .02f, .085f), gold, null, null, .5f, 10, 4);
            if (s > 0) b.Ball(V(q * .60f * w, y + .075f, .02f), V(.055f, .02f, .055f), gold, null, null, .5f, 8, 4); b.Bias = 0;
            if (s == 2) { b.Part(wing, V(q * .86f * w, y + .10f, -.02f), Anim.Wave, 1.6f, 1); b.Sheet(V(q * .86f * w, y + .10f, -.02f), [V(q * .80f * w, y + .10f, -.08f), V(q * 1.0f * w, y + .06f, -.50f), V(q * .92f * w, y + .12f, -.92f), V(q * .95f * w, y + .10f, -.02f)], edge, gold, .25f); }
        });
        int prev = 1; int tails = 4 + s; for (int i = 0; i < tails; i++) { float z = -.42f - i * .17f, r = .065f * (1 - i / (tails + 1f)); prev = b.Part(prev, V(0, y, z + .02f), Anim.Wave, 1.3f, i * .7f); b.Limb(V(0, y, z), V(0, y, z - .17f), r + .012f, r, top, i % 2 == 0 ? edge : top); }
        float e = -.42f - tails * .17f; b.Sheet(V(0, y, e), [V(-.02f, y, e), V(-.17f, y + .02f, e - .24f), V(0, y, e - .14f), V(.17f, y + .02f, e - .24f), V(.02f, y, e)], edge, gold, .2f);
        if (s > 0) { b.Use(1); b.Sheet(V(0, y + .10f, -.05f), [V(0, y + .14f, .24f), V(0, y + .32f + .12f * s, .02f), V(0, y + .24f + .06f * s, -.22f), V(0, y + .10f, -.36f)], top, edge); }
        if (s == 2) { b.Use(1); for (int i = -1; i <= 1; i++) b.Crystal(V(i * .10f, y + .13f, .36f), V(i * .20f, y + .40f - MathF.Abs(i) * .08f, .30f), .045f, gold, 0xFFF1C2, .4f); }
    }
    static void Quad(MeshBuilder b, int body, float x, float z0, float z1, float hip, float r0, float r1, uint c, uint foot, float knee = .04f)
        => Sides(q => { for (int i = 0; i < 2; i++) { float z = i == 0 ? z0 : z1; b.Part(body, V(q * x, hip, z), Anim.Leg, 1, (i == 0) == (q > 0) ? 0 : 3.14f); b.Limb(V(q * x, hip, z), V(q * x * 1.05f, hip * .48f, z + (i == 0 ? knee : -knee)), r0, r1, c); b.Limb(V(q * x * 1.05f, hip * .48f, z + (i == 0 ? knee : -knee)), V(q * x * 1.05f, .07f, z), r1, r1 * .95f, c, foot); b.Ball(V(q * x * 1.05f, .055f, z + .02f), V(r1 * 1.25f, .055f, r1 * 1.45f), foot, null, null, 0, 8, 5); } });
    // 7-9: a mossy fawn that grows into a walking wood
    static void Stag(MeshBuilder b, int s)
    {
        const uint bark = 0x8A6242, pale = 0xE2C79A, moss = 0x7FA848, deep = 0x4B7A35, hoof = 0x4A3426, berry = 0xE0584F; float g = s * .10f; float hip = .46f + g * 1.6f;
        int body = b.Part(0, V(0, hip, 0), Anim.Body); b.Ball(V(0, hip + .12f, -.04f), V(.25f + g * .5f, .23f + g * .4f, .42f + g * .5f), bark, pale, seg: 12, ring: 8);
        Quad(b, body, .15f + g * .4f, .24f + g * .4f, -.28f - g * .3f, hip + .04f, .085f + g * .15f, .055f + g * .12f, bark, hoof);
        // moss mantle
        b.Use(body); int tufts = 6 + s * 4; for (int i = 0; i < tufts; i++) { float a = i * 2.4f, z = .26f - i * (.56f + g) / tufts; b.Ball(V(MathF.Sin(a) * .14f, hip + .28f + g * .5f + MathF.Cos(a * 1.7f) * .03f, z), V(.14f + g * .3f, .10f + g * .2f, .13f + g * .2f), i % 3 == 0 ? deep : moss, deep, null, 0, 8, 5); }
        if (s > 0) Sides(q => { for (int i = 0; i < 3 + s; i++) b.Leaf(V(q * (.20f + g * .5f), hip + .24f + g * .4f, .24f - i * .16f), V(q * (.36f + g), hip - .02f - g * .3f, .18f - i * .19f), V(0, 0, 1), .085f + g * .1f, moss, i % 2 == 0 ? deep : 0xA6C75A); });
        b.Part(body, V(0, hip + .18f, -.42f - g * .5f), Anim.Tail, 1.3f); b.Ball(V(0, hip + .22f, -.47f - g * .5f), V(.08f, .11f, .10f), moss, pale, Rot(-30), 0, 8, 6);
        float hy = hip + .48f + g * 1.7f, hz = .44f + g * .8f; b.Use(body); b.Limb(V(0, hip + .18f, .24f + g * .4f), V(0, hy - .06f, hz - .06f), .15f + g * .3f, .11f + g * .15f, bark, bark, 0, 9); if (s > 0) for (int i = 0; i < 6; i++) b.Ball(V(MathF.Sin(i * 1.05f) * (.13f + g * .3f), hip + .24f + g * .6f, .28f + g * .5f + MathF.Cos(i * 1.05f) * .10f), .10f + g * .22f, i % 2 == 0 ? moss : deep, deep, 0, 7, 5);
        int head = b.Part(body, V(0, hy - .08f, hz - .08f), Anim.Head); float hs = s == 0 ? 1.12f : 1.0f + g * .35f; b.Ball(V(0, hy, hz), V(.18f, .17f, .18f) * hs, bark, pale, seg: 12, ring: 8); b.Ball(V(0, hy - .055f, hz + .16f * hs), V(.10f, .085f, .13f) * hs, pale, null, null, 0, 10, 6); b.Ball(V(0, hy - .015f, hz + .275f * hs), V(.045f, .032f, .03f) * hs, hoof, null, null, 0, 7, 4);
        Sides(q =>
        {
            b.Use(head); b.Eye(V(q * .135f * hs, hy + .035f, hz + .12f * hs), .066f * hs, V(q * .8f, .05f, 1), 0x9BCB58); b.Leaf(V(q * .14f, hy + .10f, hz - .04f), V(q * .40f, hy + .15f, hz - .10f), V(0, 1, .2f), .075f, bark, moss);
            if (s == 0) { b.Tube([V(q * .07f, hy + .15f, hz - .02f), V(q * .10f, hy + .24f, hz - .04f)], .03f, .018f, hoof, bark); b.Leaf(V(q * .10f, hy + .24f, hz - .04f), V(q * .17f, hy + .36f, hz - .02f), V(0, .2f, 1), .05f, moss, 0xB7D96B); }
            else
            {
                float k = s == 1 ? .62f : 1.15f; Vector3 A(float x, float y, float z) => V(q * (.08f + x * k), hy + .14f + y * k, hz - .04f + z * k); b.Tube([A(0, 0, 0), A(.16f, .20f, -.06f), A(.40f, .34f, -.04f), A(.52f, .62f, .04f), A(.46f, .84f, .10f)], .05f + g * .1f, .018f, hoof, bark);
                b.Tube([A(.16f, .20f, -.06f), A(.16f, .40f, .06f), A(.10f, .54f, .12f)], .035f + g * .05f, .014f, hoof, bark); b.Tube([A(.40f, .34f, -.04f), A(.64f, .42f, -.02f), A(.76f, .58f, .02f)], .032f + g * .05f, .014f, hoof, bark); if (s == 2) b.Tube([A(.50f, .56f, .02f), A(.36f, .72f, -.10f), A(.32f, .86f, -.10f)], .035f, .014f, hoof, bark);
                foreach (var p in new[] { A(.20f, .26f, -.05f), A(.48f, .50f, 0), A(.46f, .84f, .10f), A(.10f, .54f, .12f), A(.76f, .58f, .02f) }) { b.Leaf(p, p + V(q * .10f, .11f, .02f) * (k + .3f), V(0, .3f, 1), .05f * (k + .3f), moss, 0xB7D96B); b.Leaf(p, p + V(-q * .05f, .12f, .05f) * (k + .3f), V(0, .3f, 1), .045f * (k + .3f), deep, moss); }
                b.Ball(A(.62f, .40f, -.02f), .035f * (k + .4f), berry, null, .15f, 7, 5); b.Ball(A(.30f, .27f, .02f), .035f * (k + .4f), berry, null, .15f, 7, 5);
            }
        });
    }
    static void Puffinch(MeshBuilder b)
    {
        const uint a = 0x6FC7BE, c = 0xF7F2E4, d = 0x2D6B78, beak = 0xF4A940; int body = b.Part(0, V(0, .3f, 0), Anim.Body, 2); b.Ball(V(0, .50f, 0), V(.42f, .40f, .40f), a, c, seg: 14, ring: 10); b.Ball(V(0, .46f, .14f), V(.32f, .30f, .28f), c, c, seg: 12, ring: 8);
        Sides(q => { b.Use(body); b.Eye(V(q * .17f, .62f, .355f), .085f, V(q * .4f, .1f, 1), 0x4AA3C9); b.Ball(V(q * .27f, .50f, .335f), V(.055f, .035f, .02f), 0xF5A0A0, null, Rot(0, q * 35), .2f, 7, 4); b.Tube([V(q * .08f, .76f, .27f), V(q * .20f, .78f, .33f), V(q * .27f, .74f, .30f)], .025f, .018f, d, d); });
        b.Use(body); b.Limb(V(0, .54f, .38f), V(0, .50f, .52f), .062f, .012f, beak, 0xD9822B); for (int i = -1; i <= 1; i++) b.Tube([V(i * .05f, .86f, .02f), V(i * .12f, 1.02f, -.02f), V(i * .20f, 1.08f + (i == 0 ? .06f : 0), .06f)], .04f, .014f, d, a);
        Sides(q => { b.Part(body, V(q * .38f, .56f, 0), q < 0 ? Anim.WingL : Anim.WingR, .8f); b.Ball(V(q * .44f, .48f, -.02f), V(.075f, .20f, .19f), d, a, Rot(0, 0, q * 18), 0, 9, 6); b.Part(body, V(q * .14f, .14f, .02f), Anim.Leg, 1, q > 0 ? 0 : 3.14f); b.Limb(V(q * .14f, .16f, .02f), V(q * .15f, .05f, .03f), .03f, .025f, beak); foreach (var f in new[] { -.07f, 0, .07f }) b.Limb(V(q * .15f, .03f, .03f), V(q * .15f + f, .025f, .14f), .024f, .014f, beak); });
        b.Part(body, V(0, .45f, -.36f), Anim.Tail, 1.5f); for (int i = -1; i <= 1; i++) b.Leaf(V(i * .05f, .44f, -.34f), V(i * .16f, .56f, -.62f), V(1, 0, 0), .06f, d, a);
    }
    static void Squallard(MeshBuilder b)
    {
        const uint a = 0x2F6F86, c = 0xF2EEDF, d = 0x1C3B52, m = 0x7FD8CF, beak = 0xF4A940, bolt = 0xFFE27A; int body = b.Part(0, V(0, .8f, 0), Anim.Body); b.Ball(V(0, .92f, -.02f), V(.32f, .46f, .34f), a, c, Rot(12), 0, 14, 10); b.Ball(V(0, .92f, .12f), V(.23f, .36f, .24f), c, m, Rot(12), 0, 12, 8);
        Sides(q => { b.Part(body, V(q * .15f, .58f, 0), Anim.Leg, 1, q > 0 ? 0 : 3.14f); b.Ball(V(q * .15f, .56f, -.02f), V(.11f, .16f, .13f), d, a, null, 0, 9, 6); b.Limb(V(q * .15f, .46f, .0f), V(q * .16f, .06f, .02f), .042f, .034f, beak); foreach (var f in new[] { -.10f, 0, .10f }) b.Limb(V(q * .16f, .035f, .02f), V(q * .16f + f, .03f, .20f), .034f, .015f, beak, d); b.Limb(V(q * .16f, .035f, .02f), V(q * .16f, .03f, -.10f), .03f, .012f, beak, d); });
        for (int i = 0; i < 7; i++) { b.Use(body); float t = i * MathF.Tau / 7; b.Leaf(V(MathF.Sin(t) * .15f, 1.32f, .04f + MathF.Cos(t) * .14f), V(MathF.Sin(t) * .34f, 1.10f, .06f + MathF.Cos(t) * .32f), Vector3.Normalize(V(MathF.Cos(t), 0, -MathF.Sin(t))), .085f, m, i % 2 == 0 ? c : a); }
        int head = b.Part(body, V(0, 1.32f, .06f), Anim.Head); b.Ball(V(0, 1.48f, .10f), V(.20f, .21f, .21f), a, c, seg: 12, ring: 8); b.Tube([V(0, 1.47f, .27f), V(0, 1.47f, .42f), V(0, 1.38f, .50f)], .075f, .015f, beak, 0xC8701F);
        Sides(q => { b.Use(head); b.Eye(V(q * .115f, 1.53f, .255f), .064f, V(q * .55f, 0, 1), bolt); b.Tube([V(q * .04f, 1.60f, .29f), V(q * .13f, 1.625f, .27f), V(q * .21f, 1.67f, .18f)], .028f, .014f, d, d); });
        b.Use(head); for (int i = 0; i < 4; i++) { float z = .10f - i * .07f, h = .42f - MathF.Abs(i - 1) * .07f; b.Leaf(V(0, 1.62f, z), V(0, 1.66f + h, z - .22f - i * .05f), V(0, .2f, 1), .065f, i % 2 == 0 ? d : a, i % 2 == 0 ? bolt : m, i % 2 == 0 ? .3f : 0); }
        Sides(q => { b.Part(body, V(q * .27f, 1.14f, -.02f), q < 0 ? Anim.WingL : Anim.WingR, .55f); b.Ball(V(q * .36f, 1.02f, -.05f), V(.09f, .22f, .20f), a, d, Rot(8, 0, q * 14), 0, 9, 6); for (int i = 0; i < 5; i++) b.Leaf(V(q * .34f, 1.08f - i * .05f, -.08f - i * .02f), V(q * (.62f - i * .055f), .74f - i * .07f, -.36f - i * .07f), V(0, .5f, 1), .085f, i % 2 == 0 ? a : d, i == 0 ? bolt : m); });
        b.Part(body, V(0, .66f, -.28f), Anim.Tail); for (int i = -2; i <= 2; i++) b.Leaf(V(i * .04f, .70f, -.24f), V(i * .15f, .50f + MathF.Abs(i) * .05f, -.82f + MathF.Abs(i) * .06f), V(1, 0, 0), .075f, d, i == 0 ? bolt : m);
    }
    static void Cobblet(MeshBuilder b)
    {
        const uint r = 0xA39A8E, k = 0x6E665E, w = 0xC9BFAF, moss = 0x8DB04E, glow = 0xFFC46B; int body = b.Part(0, V(0, .3f, 0), Anim.Body); b.Ball(V(0, .30f, 0), V(.38f, .21f, .34f), r, k, Rot(0, 20, 3), 0, 9, 6); Sides(q => { b.Part(body, V(q * .20f, .14f, 0), Anim.Leg, 1, q > 0 ? 0 : 3.14f); b.Ball(V(q * .20f, .08f, .05f), V(.13f, .09f, .16f), k, null, null, 0, 8, 5); b.Part(body, V(q * .44f, .38f, 0), Anim.Hover, 1, q * 1.2f); b.Ball(V(q * .54f, .34f, .06f), V(.11f, .10f, .12f), w, k, Rot(0, 0, q * 20), 0, 8, 5); });
        int mid = b.Part(body, V(0, .52f, 0), Anim.Head, .8f); b.Ball(V(0, .66f, .02f), V(.32f, .235f, .30f), w, r, Rot(0, -10, -2), 0, 12, 8); Sides(q => { b.Use(mid); b.Eye(V(q * .125f, .68f, .285f), .082f, V(q * .3f, .05f, 1), glow, 1.15f, .5f); }); b.Use(mid); b.Limb(V(-.045f, .565f, .30f), V(.045f, .565f, .30f), .012f, .012f, k);
        int top = b.Part(mid, V(0, .9f, 0), Anim.Hover, .6f, 1); b.Ball(V(.03f, .985f, -.01f), V(.20f, .12f, .19f), r, k, Rot(0, 40, 6), 0, 9, 6); b.Ball(V(.03f, 1.05f, -.01f), V(.19f, .075f, .18f), moss, 0x5F8436, Rot(0, 0, 6), 0, 9, 5); b.Leaf(V(.05f, 1.10f, 0), V(.18f, 1.28f, .04f), V(0, .2f, 1), .06f, moss, 0xC5DD75); b.Leaf(V(.02f, 1.10f, 0), V(-.10f, 1.24f, .02f), V(0, .2f, 1), .05f, moss, 0xC5DD75);
    }
    static void Menhirn(MeshBuilder b)
    {
        const uint r = 0x8F877C, k = 0x5A544E, w = 0xBDB4A6, moss = 0x86A84B, glow = 0xFFB454; int body = b.Part(0, V(0, .9f, 0), Anim.Body);
        b.Crystal(V(0, .40f, 0), V(0, 2.05f, -.04f), .50f, r, w, 0, 6, .50f, .72f); b.Ball(V(0, 1.12f, .02f), V(.44f, .52f, .31f), w, k, null, 0, 8, 6);
        b.Ball(V(0, 1.93f, -.04f), V(.25f, .17f, .20f), moss, 0x5F8436, null, 0, 10, 6); b.Ball(V(-.16f, 1.78f, .02f), V(.15f, .11f, .15f), moss, 0x5F8436, null, 0, 8, 5); b.Ball(V(.20f, 1.72f, -.02f), V(.13f, .17f, .13f), moss, 0x5F8436, null, 0, 8, 5); b.Leaf(V(.05f, 2.05f, 0), V(.20f, 2.30f, .06f), V(0, .2f, 1), .08f, moss, 0xC5DD75); b.Leaf(V(0, 2.05f, 0), V(-.13f, 2.26f, .04f), V(0, .2f, 1), .07f, moss, 0xC5DD75);
        // brow, eyes and chest runes
        b.Ball(V(0, 1.62f, .24f), V(.29f, .075f, .12f), k, null, null, 0, 9, 5); Sides(q => { b.Eye(V(q * .125f, 1.50f, .30f), .078f, V(q * .15f, 0, 1), glow, .95f, .9f); b.Limb(V(q * .10f, 1.24f, .335f), V(q * .20f, 1.12f, .32f), .018f, .018f, glow, null, 1, 5); b.Limb(V(q * .20f, 1.12f, .32f), V(q * .10f, 1.00f, .335f), .018f, .018f, glow, null, 1, 5); }); b.Limb(V(0, 1.28f, .34f), V(0, .92f, .335f), .02f, .02f, glow, null, 1, 5);
        Sides(q => { b.Part(body, V(q * .25f, .48f, 0), Anim.Leg, .7f, q > 0 ? 0 : 3.14f); b.Ball(V(q * .27f, .24f, .03f), V(.22f, .25f, .25f), r, k, Rot(0, q * 20), 0, 8, 6); int arm = b.Part(body, V(q * .56f, 1.42f, 0), Anim.Hover, .5f, q); b.Ball(V(q * .68f, 1.40f, 0), V(.21f, .20f, .22f), r, k, Rot(0, 0, q * 25), 0, 8, 6); b.Ball(V(q * .67f, 1.55f, -.01f), V(.15f, .07f, .15f), moss, null, null, 0, 8, 4); b.Part(arm, V(q * .74f, 1.2f, 0), Anim.Leg, .5f, q > 0 ? 3.14f : 0); b.Ball(V(q * .76f, 1.05f, .04f), V(.14f, .17f, .15f), w, k, null, 0, 7, 5); b.Ball(V(q * .79f, .70f, .10f), V(.21f, .22f, .22f), r, k, Rot(20, 0, 0), 0, 8, 6); b.Limb(V(q * .69f, .72f, .30f), V(q * .87f, .72f, .29f), .02f, .02f, glow, null, 1, 5); });
    }
    // 14-15: frost cat with a crystal ruff
    static void Cat(MeshBuilder b, int s)
    {
        const uint fur = 0xDCEBF5, shade = 0x9DBFDD, deep = 0x4B78A8, ice = 0x8FD3F4, tip = 0xF2FCFF; float hip = s == 0 ? .30f : .58f, L = s == 0 ? .30f : .46f; int body = b.Part(0, V(0, hip, 0), Anim.Body); b.Ball(V(0, hip + .10f, -.06f), V(s == 0 ? .20f : .22f, s == 0 ? .19f : .22f, L), fur, shade, seg: 12, ring: 8);
        Quad(b, body, .12f, L * .62f, -L * .78f, hip + .06f, s == 0 ? .075f : .10f, s == 0 ? .055f : .062f, fur, deep); if (s == 1) { b.Use(body); for (int i = 0; i < 4; i++) b.Crystal(V(0, hip + .27f, .14f - i * .15f), V(0, hip + .44f - i * .03f, .06f - i * .17f), .05f, ice, tip, .2f); }
        int tail = b.Part(body, V(0, hip + .16f, -L * .95f), Anim.Tail, 1.4f); float tl = s == 0 ? .7f : 1f; Vector3[] tp = [V(0, hip + .14f, -L), V(0, hip + .20f, -L - .20f * tl), V(0, hip + .42f * tl, -L - .32f * tl), V(0, hip + .66f * tl, -L - .22f * tl)]; b.Tube(tp, .055f, .085f, fur, shade); b.Crystal(tp[3], tp[3] + V(0, .26f * tl, .08f), .10f * tl + .02f, ice, tip, .3f); b.Crystal(tp[3], tp[3] + V(0, .14f * tl, -.14f), .06f, ice, tip, .3f);
        float hy = hip + (s == 0 ? .38f : .50f), hz = L + (s == 0 ? .02f : .06f), r = s == 0 ? .25f : .22f; b.Use(body); b.Limb(V(0, hip + .14f, L * .6f), V(0, hy - .10f, hz - .05f), .16f, .13f, fur, fur);
        int n = s == 0 ? 7 : 11; for (int i = 0; i < n; i++) { float a = -2.1f + 4.2f * i / (n - 1) + MathF.PI; float x = MathF.Sin(a), y = MathF.Cos(a); float len = (s == 0 ? .20f : .34f) * (i % 2 == 0 ? 1 : .75f); var c0 = V(x * .12f, hy - .10f + y * .10f, hz - .10f); b.Crystal(c0, c0 + V(x * len, y * len, -.10f), s == 0 ? .05f : .065f, i % 2 == 0 ? ice : fur, tip, .15f); }
        int head = b.Part(body, V(0, hy - .06f, hz - .04f), Anim.Head); b.Ball(V(0, hy, hz + .04f), V(r, r * .90f, r * .88f), fur, tip, seg: 13, ring: 9); b.Ball(V(0, hy - r * .30f, hz + .04f + r * .72f), V(r * .40f, r * .28f, r * .30f), tip, null, null, 0, 9, 6); b.Ball(V(0, hy - r * .16f, hz + .04f + r * 1.0f), V(r * .11f, r * .08f, r * .07f), deep, null, null, 0, 6, 4);
        Sides(q => { b.Use(head); b.Eye(V(q * r * .46f, hy + r * .10f, hz + .04f + r * .74f), r * (s == 0 ? .30f : .25f), V(q * .4f, .05f, 1), 0x54C6E8); var e0 = V(q * r * .60f, hy + r * .58f, hz + .02f); b.Limb(e0, e0 + V(q * r * .28f, r * (s == 0 ? .62f : .72f), -.01f), r * .30f, r * .05f, shade, deep, 0, 6); if (s == 1) { b.Crystal(e0 + V(q * r * .26f, r * .68f, 0), e0 + V(q * r * .38f, r * 1.25f, -.02f), .028f, ice, tip, .4f); b.Crystal(V(q * r * .80f, hy - r * .25f, hz + .06f), V(q * r * 1.35f, hy - r * .75f, hz), .055f, ice, tip, .2f); } b.Tube([V(q * r * .30f, hy + r * .52f, hz + .04f + r * .70f), V(q * r * .55f, hy + r * .60f, hz + .04f + r * .55f)], .014f, .010f, deep, deep); });
        b.Use(head); b.Crystal(V(0, hy + r * .52f, hz + .04f + r * .64f), V(0, hy + r * 1.0f, hz + .04f + r * .55f), r * .15f, ice, tip, .5f);
    }
    // 16-17: a plush moth with moon-phase wings
    static void Moth(MeshBuilder b, int s)
    {
        const uint fur = 0xB9A6DC, dark = 0x4A3A78, ink = 0x2B2350, moon = 0xF7E7B0, rose = 0xD889B5; b.Hover = s == 0 ? .22f : .42f; float y = s == 0 ? .42f : .80f, k = s == 0 ? .72f : 1.15f; int body = b.Part(0, V(0, y, 0), Anim.Body, 2);
        b.Ball(V(0, y, 0), V(.17f, .20f, .17f) * (s == 0 ? 1.05f : 1.1f), fur, dark, seg: 12, ring: 8); for (int i = 0; i < 8; i++) { float a = i * MathF.Tau / 8; b.Ball(V(MathF.Sin(a) * .13f, y + .13f, MathF.Cos(a) * .13f), .09f, 0xE9DFF5, fur, 0, 7, 5); }
        int ab = b.Part(body, V(0, y - .10f, -.05f), Anim.Tail, .7f); for (int i = 0; i < (s == 0 ? 2 : 4); i++) b.Ball(V(0, y - .20f - i * .13f, -.06f - i * .05f), V(.13f, .10f, .13f) * (1 - i * .14f), i % 2 == 0 ? dark : fur, ink, null, 0, 9, 6);
        Sides(q =>
        {
            int w = b.Part(body, V(q * .10f, y + .08f, -.06f), q < 0 ? Anim.WingL : Anim.WingR, .9f); Vector3 W(float x, float yy, float z = 0) => V(q * (.10f + x * k), y + .08f + yy * k, -.08f - x * .16f * k + z);
            b.Sheet(W(.05f, .02f), [W(0, .06f), W(.22f, .46f), W(.52f, .68f), W(.82f, .62f), W(.84f, .36f), W(.66f, .10f), W(.40f, -.04f), W(0, -.04f)], dark, fur); b.Sheet(W(.05f, -.04f, -.02f), [W(0, 0, -.02f), W(.36f, 0, -.02f), W(.60f, -.16f, -.02f), W(.56f, -.40f, -.02f), W(.38f, s == 0 ? -.50f : -.74f, -.02f), W(.22f, -.40f, -.02f), W(.04f, -.12f, -.02f)], ink, rose);
            b.Tube([W(0, .05f), W(.22f, .46f), W(.52f, .68f), W(.82f, .62f)], .024f * k + .008f, .012f, ink, fur, 0, 5);
            // crescents: full moon on the outer wing, waning on the inner
            foreach (var (mx, my, mr, bite) in new[] { (.56f, .38f, .15f, .06f), (.36f, -.20f, .10f, .05f) }) for (int side = -1; side <= 1; side += 2) { var c = W(mx, my, side * .018f); b.Bias = .03f; b.Ball(c, V(mr, mr, .010f) * k, moon, null, Rot(0, q * 9), .75f, 12, 4); b.Bias = .07f; b.Ball(c + V(q * bite * .9f * k, bite * .5f * k, side * .008f), V(mr * .74f, mr * .74f, .010f) * k, my > 0 ? 0x5A4990u : ink, null, Rot(0, q * 9), 0, 12, 4); b.Bias = 0; }
        });
        float hy = y + (s == 0 ? .28f : .33f); int head = b.Part(body, V(0, y + .16f, .03f), Anim.Head); b.Ball(V(0, hy, .06f), V(.185f, .165f, .165f), fur, 0xE9DFF5, seg: 12, ring: 8);
        Sides(q => { b.Use(head); b.Eye(V(q * .092f, hy + .01f, .185f), .078f, V(q * .45f, .05f, 1), 0xE8B7FF, 1.2f, .3f); b.Tube([V(q * .06f, hy + .14f, .08f), V(q * .13f, hy + .30f, .12f), V(q * .26f, hy + .40f, .10f)], .018f, .012f, ink, moon); for (int i = 0; i < 4; i++) b.Leaf(V(q * (.09f + i * .045f), hy + .22f + i * .045f, .11f), V(q * (.17f + i * .055f), hy + .20f + i * .05f, .15f), V(0, 1, 0), .022f, fur, moon); b.Part(body, V(q * .08f, y - .06f, .12f), Anim.Hover, .3f); b.Limb(V(q * .08f, y - .04f, .13f), V(q * .06f, y - .13f, .20f), .025f, .018f, ink); });
        if (s == 1) { b.Use(head); b.Crystal(V(0, hy + .13f, .14f), V(0, hy + .34f, .12f), .04f, moon, 0xFFFFFF, .8f); }
    }
    // 18-19: a small sun-thought circled by golden rings
    static void Halo(MeshBuilder b, int s)
    {
        const uint gold = 0xF2C14E, deep = 0xB67B2A, core = 0xFFF0B8, blush = 0xF7B28A; b.Hover = s == 0 ? .25f : .40f; float y = s == 0 ? .5f : .9f, r = s == 0 ? .27f : .32f; int body = b.Part(0, V(0, y, 0), Anim.Head, 1.2f); b.Ball(V(0, y, 0), V(r, r, r), core, blush, null, .30f, 15, 11);
        Sides(q => { b.Use(body); b.Eye(V(q * r * .40f, y + r * .08f, r * .84f), r * .26f, V(q * .4f, .05f, 1), 0xE09030, 1.35f, .3f); b.Ball(V(q * r * .66f, y - r * .26f, r * .70f), V(r * .15f, r * .09f, r * .05f), 0xF08A78, null, Rot(0, q * 42), .3f, 7, 4); }); b.Use(body); b.Tube([V(-r * .12f, y - r * .24f, r * .95f), V(0, y - r * .31f, r * .94f), V(r * .12f, y - r * .24f, r * .95f)], .011f, .011f, deep, deep);
        for (int i = 0; i < (s == 0 ? 3 : 5); i++) { float a = (i - (s == 0 ? 1 : 2)) * .38f; b.Crystal(V(MathF.Sin(a) * r * .86f, y + MathF.Cos(a) * r * .86f, 0), V(MathF.Sin(a) * r * 1.6f, y + MathF.Cos(a) * r * (1.7f - MathF.Abs(a) * .4f), -.02f), .045f, gold, 0xFFF6D0, .4f); }
        int o1 = b.Part(body, V(0, y, 0), Anim.Orbit, .9f); b.Ring(V(0, y, 0), r * 1.55f, .026f, gold, Rot(18, 0, 8), .15f, 26); foreach (var a in new[] { .4f, 2.5f, 4.6f }) b.Ball(V(0, y, 0) + Vector3.Transform(V(MathF.Cos(a) * r * 1.55f, 0, MathF.Sin(a) * r * 1.55f), Rot(18, 0, 8)), .055f, core, gold, .6f, 8, 6);
        if (s == 1)
        {
            b.Part(body, V(0, y, 0), Anim.Orbit, -.6f); b.Ring(V(0, y, 0), r * 2.05f, .032f, deep, Rot(-24, 0, 16), .1f, 30); for (int i = 0; i < 6; i++) { float a = i * MathF.Tau / 6; var p = V(0, y, 0) + Vector3.Transform(V(MathF.Cos(a) * r * 2.05f, 0, MathF.Sin(a) * r * 2.05f), Rot(-24, 0, 16)); var d = Vector3.Normalize(p - V(0, y, 0)); b.Crystal(p - d * .05f, p + d * .16f, .05f, gold, core, .4f); }
            b.Use(body); for (int i = -1; i <= 1; i++) { b.Part(body, V(i * .12f, y - r * .8f, -.02f), Anim.Wave, 1.2f, i); b.Sheet(V(i * .12f, y - r * .82f, -.02f), [V(i * .12f - .07f, y - r * .80f, -.02f), V(i * .20f - .05f, y - r * 1.7f, -.05f), V(i * .24f, y - r * (i == 0 ? 2.6f : 2.2f), -.08f), V(i * .20f + .05f, y - r * 1.7f, -.05f), V(i * .12f + .07f, y - r * .80f, -.02f)], gold, core, .3f); }
        }
        else Sides(q => { b.Part(body, V(q * r * .9f, y - .05f, 0), Anim.Hover, .8f, q); b.Ball(V(q * r * 1.12f, y - r * .42f, .05f), V(.055f, .075f, .055f), core, blush, null, .2f, 8, 5); });
    }
    /// <summary>A stout marsh bird that hides by pointing its beak at the sky, with a stand of bulrushes for a tail.</summary>
    static void Bitterush(MeshBuilder b)
    {
        const uint tan = 0xC39A58, dk = 0x6E4A2B, pale = 0xF0E3BE, water = 0x3E9BB5, deep = 0x24647E, reed = 0x7E9E46, rd = 0x4E6B2E, rush = 0x7A4526, beak = 0x9DB25A;
        int body = b.Part(0, V(0, .46f, 0), Anim.Body); b.Ball(V(0, .68f, -.06f), V(.34f, .36f, .42f), tan, water, Rot(-14), 0, 14, 10); b.Ball(V(0, .62f, .14f), V(.25f, .31f, .25f), pale, 0x9CD0D6, null, 0, 12, 8);
        for (int i = 0; i < 9; i++) b.Leaf(V((i % 3 - 1) * .13f, .97f - i / 3 * .05f, -.08f - i / 3 * .13f), V((i % 3 - 1) * .19f, .90f - i / 3 * .10f, -.28f - i / 3 * .12f), V(1, 0, 0), .06f, dk, tan);
        int neck = b.Part(body, V(0, .86f, .14f), Anim.Head, .5f); b.Limb(V(0, .74f, .12f), V(0, 1.12f, .22f), .215f, .135f, pale); b.Limb(V(0, .80f, .04f), V(0, 1.16f, .15f), .19f, .125f, tan);
        foreach (var x in new[] { -.085f, 0, .085f }) b.Tube([V(x * 1.35f, .70f, .355f), V(x * 1.15f, .92f, .355f), V(x * .8f, 1.10f, .345f)], .022f, .012f, dk, tan);
        b.Ball(V(0, 1.22f, .20f), V(.145f, .15f, .16f), tan, pale, Rot(-35), 0, 12, 8); b.Ball(V(0, 1.30f, .13f), V(.105f, .07f, .13f), dk, dk, Rot(-35), 0, 9, 6); b.Limb(V(0, 1.27f, .29f), V(0, 1.56f, .46f), .058f, .010f, beak, dk);
        Sides(q => { b.Use(neck); b.Eye(V(q * .098f, 1.235f, .295f), .058f, V(q * .55f, .15f, 1), 0xF2C23C, 1.05f); b.Part(body, V(q * .30f, .84f, -.02f), q < 0 ? Anim.WingL : Anim.WingR, .6f); b.Ball(V(q * .345f, .68f, -.10f), V(.075f, .22f, .30f), dk, deep, Rot(-24, 0, q * 8), 0, 10, 7); b.Leaf(V(q * .36f, .72f, -.22f), V(q * .35f, .46f, -.60f), V(0, .8f, -.6f), .08f, deep, water); });
        Sides(q => { b.Part(body, V(q * .15f, .42f, .02f), Anim.Leg, .9f, q > 0 ? 0 : 3.14f); b.Ball(V(q * .15f, .42f, .0f), V(.095f, .13f, .11f), water, deep, null, 0, 9, 6); b.Limb(V(q * .15f, .34f, .01f), V(q * .16f, .05f, .03f), .036f, .030f, reed, rd); foreach (var f in new[] { -.10f, 0, .10f }) b.Limb(V(q * .16f, .035f, .03f), V(q * .16f + f, .025f, .22f), .028f, .012f, reed, rd); b.Limb(V(q * .16f, .035f, .03f), V(q * .16f, .025f, -.11f), .026f, .012f, reed, rd); });
        int tail = b.Part(body, V(0, .66f, -.42f), Anim.Tail, .8f); var tips = new[] { V(-.24f, 1.18f, -.72f), V(0, 1.36f, -.70f), V(.25f, 1.10f, -.78f) };
        for (int i = 0; i < 3; i++) { var t = tips[i]; var a = V((i - 1) * .06f, .66f, -.42f); var m = Vector3.Lerp(a, t, .5f) + V(0, -.02f, -.06f); b.Tube([a, m, t], .024f, .016f, rd, reed); var up = Vector3.Normalize(t - m); b.Limb(t - up * .04f, t + up * .20f, .052f, .046f, rush, 0x8F5732); b.Limb(t + up * .22f, t + up * .34f, .014f, .005f, reed); }
        for (int i = 0; i < 4; i++) { float x = (i - 1.5f) * .13f; b.Leaf(V(x * .4f, .64f, -.42f), V(x * 2.2f, .98f - MathF.Abs(x) * .8f, -.92f), V(1, 0, .2f), .045f, rd, reed); }
    }
    static void Crageram(MeshBuilder b)
    {
        const uint wool = 0xEDE4CF, ws = 0xBDB4A2, face = 0x5D5148, stone = 0x9C8F80, band = 0x6C6055, teal = 0x77CDBD; float hip = .52f; int body = b.Part(0, V(0, hip, 0), Anim.Body); b.Ball(V(0, .82f, -.08f), V(.36f, .33f, .50f), wool, ws, seg: 12, ring: 8);
        for (int i = 0; i < 16; i++) { float a = i * 2.4f, z = .34f - i * .055f; b.Ball(V(MathF.Sin(a) * .28f, .86f + MathF.Cos(a) * .24f, z), .155f, wool, ws, 0, 8, 6); }
        Quad(b, body, .20f, .24f, -.36f, hip + .06f, .10f, .068f, face, 0x2E2824); b.Part(body, V(0, .90f, -.54f), Anim.Tail, 1.5f); b.Ball(V(0, .88f, -.62f), V(.09f, .13f, .11f), wool, ws, Rot(-25), 0, 8, 6);
        float hy = 1.12f, hz = .50f; b.Use(body); b.Limb(V(0, .92f, .24f), V(0, hy - .04f, hz - .08f), .22f, .17f, wool); int head = b.Part(body, V(0, hy - .08f, hz - .08f), Anim.Head, .8f); b.Ball(V(0, hy, hz), V(.18f, .20f, .19f), face, face, seg: 12, ring: 8); b.Ball(V(0, hy - .10f, hz + .16f), V(.115f, .115f, .15f), 0x7C6D60, 0x8F7F70, Rot(15), 0, 10, 7); b.Ball(V(0, hy - .06f, hz + .305f), V(.05f, .03f, .025f), 0x2E2824, null, null, 0, 7, 4); b.Ball(V(0, hy + .19f, hz - .03f), V(.15f, .10f, .13f), wool, ws, null, 0, 9, 6);
        Sides(q =>
        {
            b.Use(head); b.Eye(V(q * .125f, hy + .03f, hz + .135f), .064f, V(q * .7f, .05f, 1), 0x8FE3D2); b.Limb(V(q * .17f, hy - .04f, hz - .05f), V(q * .34f, hy - .13f, hz - .04f), .045f, .02f, face);
            var p = new Vector3[14]; for (int i = 0; i < 14; i++) { float a = 1.2f + i * .50f, r = .30f * (1 - i * .052f); p[i] = V(q * (.14f + i * .024f), hy + .06f + MathF.Sin(a) * r, hz - .12f + MathF.Cos(a) * r * .95f); } b.Tube(p, .125f, .025f, stone, band, 0, 8); for (int i = 1; i < 10; i += 2) { var d = Vector3.Normalize(p[i + 1] - p[i - 1]); b.Limb(p[i] - d * .016f, p[i] + d * .016f, .137f - i * .0075f, .137f - i * .0075f, i % 4 == 1 ? teal : band, null, i % 4 == 1 ? .4f : 0, 8); }
        });
        b.Use(body); for (int i = 0; i < 3; i++) b.Crystal(V(0, 1.10f, .06f - i * .20f), V(0, 1.38f - i * .05f, -.02f - i * .22f), .08f, stone, teal, .1f);
    }
    static void Ashwyrm(MeshBuilder b)
    {
        const uint coal = 0x3A3338, ash = 0x837A7C, seam = 0xFF8A3A, hot = 0xFFD98A, vio = 0x7A5AA6; Vector3[] p = [V(0, 1.05f, .30f), V(0, .82f, .20f), V(0, .56f, .20f), V(0, .30f, .28f), V(.22f, .17f, .34f), V(.46f, .16f, .14f), V(.44f, .15f, -.18f), V(.16f, .14f, -.40f), V(-.20f, .13f, -.40f), V(-.44f, .12f, -.18f), V(-.46f, .10f, .10f), V(-.34f, .10f, .34f), V(-.14f, .13f, .50f)];
        int root = b.Part(0, V(0, .2f, 0), Anim.Body, .6f), prev = root; float R(int i) => i < 8 ? .165f - i * .004f : .165f - .032f - (i - 8) * .022f;
        for (int i = p.Length - 1; i >= 0; i--) { b.Use(root); var d = Vector3.Normalize(p[Math.Min(i + 1, p.Length - 1)] - p[Math.Max(i - 1, 0)]); if (i < 4) prev = b.Part(prev, V(0, p[i].Y - .1f, p[i].Z), Anim.Wave, .45f, (4 - i) * .6f); b.Ball(p[i], V(R(i), R(i), R(i)) * 1.04f, coal, i % 2 == 0 ? ash : coal, null, 0, 10, 7); if (i < p.Length - 1) { var m = (p[i] + p[i + 1]) / 2; b.Limb(m - d * .03f, m + d * .03f, R(i) * .90f, R(i) * .90f, seam, hot, 1, 10); } if (i is > 0 and < 11) { var up = i < 4 ? V(0, .15f, -1) : V(0, 1, 0); b.Crystal(p[i] + up * R(i) * .7f, p[i] + up * (R(i) + .16f) + V(0, .05f, 0), .05f, coal, i % 2 == 0 ? vio : seam, .3f, 4); } }
        b.Use(root); b.Crystal(p[^1], p[^1] + V(.20f, .16f, .05f), .055f, seam, hot, 1);
        int head = b.Part(prev, V(0, 1.06f, .30f), Anim.Head); b.Ball(V(0, 1.18f, .38f), V(.20f, .16f, .25f), coal, ash, Rot(8), 0, 12, 8); b.Ball(V(0, 1.11f, .55f), V(.13f, .085f, .13f), ash, coal, null, 0, 10, 6); b.Limb(V(-.10f, 1.075f, .60f), V(.10f, 1.075f, .60f), .013f, .013f, seam, null, 1, 5);
        Sides(q => { b.Use(head); b.Eye(V(q * .135f, 1.22f, .52f), .074f, V(q * .7f, .1f, 1), 0xFFB04A, 1, .8f); b.Tube([V(q * .11f, 1.30f, .28f), V(q * .20f, 1.44f, .16f), V(q * .24f, 1.62f, .14f)], .05f, .012f, coal, vio); b.Tube([V(q * .17f, 1.18f, .24f), V(q * .30f, 1.24f, .12f), V(q * .37f, 1.34f, .06f)], .038f, .010f, coal, vio); b.Ball(V(q * .045f, 1.155f, .665f), .017f, seam, null, 1, 5, 4); });
    }
    static void Auroreel(MeshBuilder b)
    {
        const uint a = 0xCFE9F2, dp = 0x4F7FB0, g = 0x7BF0BE, v = 0xB58CF0, gold = 0xF8E08E; b.Hover = .35f; int prev = b.Part(0, V(0, .62f, .3f), Anim.Body), first = prev; const int N = 11; Vector3 P(int i) => V(MathF.Sin(i * .62f) * .16f, .74f + MathF.Cos(i * .62f) * .13f, .30f - i * .155f);
        for (int i = 0; i < N; i++) { if (i > 0) prev = b.Part(prev, P(i), Anim.Wave, 1.0f, i * .55f); float r = .15f * (1 - i * .070f) + .012f; b.Limb(P(i), P(i + 1), r, r * .92f, i % 3 == 0 ? dp : a, a, 0, 9); if (i is > 0 and < N) { float h = .34f * MathF.Sin(MathF.PI * (i + .6f) / N) + .10f; uint c0 = i % 2 == 0 ? g : v, c1 = i % 2 == 0 ? v : g; var q0 = P(i); var q1 = P(i + 1); b.Sheet((q0 + q1) / 2 + V(0, r * .6f, 0), [q0 + V(0, r * .6f, .02f), q0 + V(0, r + h, -.03f), q1 + V(0, r + h * .92f, -.05f), q1 + V(0, r * .6f, 0)], c0, c1, .55f); if (i < N - 2) b.Sheet((q0 + q1) / 2 - V(0, r * .6f, 0), [q0 - V(0, r * .6f, -.02f), q0 - V(0, r + h * .55f, .04f), q1 - V(0, r + h * .5f, .06f), q1 - V(0, r * .6f, 0)], c1, c0, .55f); } }
        var t = P(N); b.Sheet(t, [t + V(0, .02f, 0), t + V(0, .24f, -.22f), t + V(0, .05f, -.18f), t + V(0, -.18f, -.28f), t - V(0, .02f, 0)], g, v, .6f);
        int head = b.Part(first, V(0, .85f, .28f), Anim.Head, .8f); b.Ball(V(0, .88f, .42f), V(.205f, .175f, .24f), a, 0xFFFFFF, null, 0, 13, 9); Sides(q => { b.Use(head); b.Eye(V(q * .125f, .915f, .575f), .083f, V(q * .6f, .08f, 1), 0x6FE8C0, 1.15f, .3f); b.Part(head, V(q * .17f, .86f, .32f), q < 0 ? Anim.WingL : Anim.WingR, .5f); b.Sheet(V(q * .16f, .86f, .34f), [V(q * .15f, .92f, .40f), V(q * .42f, 1.10f, .24f), V(q * .50f, .92f, .12f), V(q * .36f, .80f, .14f), V(q * .16f, .80f, .28f)], g, v, .5f); b.Use(head); b.Tube([V(q * .08f, .80f, .60f), V(q * .15f, .70f, .66f), V(q * .18f, .58f, .60f)], .015f, .007f, a, gold); }); b.Use(head); b.Crystal(V(0, 1.02f, .46f), V(0, 1.24f, .40f), .055f, gold, 0xFFFFFF, .7f); b.Tube([V(-.05f, .795f, .625f), V(0, .775f, .645f), V(.05f, .795f, .625f)], .009f, .009f, dp, dp, 0, 5);
    }
    // 24: half day, half night
    static void Vesperine(MeshBuilder b)
    {
        const uint gold = 0xF4CB6A, cream = 0xFFF3D2, ind = 0x3B3272, vio = 0x8E78D0, hoof = 0x2A2347; float hip = 1.02f; int body = b.Part(0, V(0, hip, 0), Anim.Body); b.Ball(V(0, hip + .16f, -.02f), V(.27f, .27f, .58f), ind, vio, seg: 14, ring: 9); b.Ball(V(0, hip + .20f, .30f), V(.25f, .29f, .30f), gold, cream, seg: 13, ring: 9); Quad(b, body, .18f, .36f, -.42f, hip + .08f, .105f, .055f, ind, gold, .06f);
        for (int i = 0; i < 6; i++) { b.Use(body); b.Crystal(V(0, hip + .40f, .26f - i * .13f), V(0, hip + .54f - i * .015f, .16f - i * .15f), .035f, i < 3 ? gold : vio, cream, .5f); }
        float hy = hip + .88f, hz = .66f; b.Use(body); b.Tube([V(0, hip + .24f, .42f), V(0, hip + .56f, .56f), V(0, hy - .04f, hz - .04f)], .20f, .11f, gold, cream, 0, 9); for (int i = 0; i < 7; i++) { float t = i / 6f; b.Leaf(V(0, hip + .40f + t * .48f, .36f + t * .22f), V((i % 2 * 2 - 1) * .10f, hip + .26f + t * .48f, .02f + t * .20f), V(0, 1, .4f), .08f, ind, vio); }
        int head = b.Part(body, V(0, hy - .06f, hz - .06f), Anim.Head, .8f); b.Ball(V(0, hy, hz), V(.155f, .155f, .18f), cream, gold, seg: 12, ring: 8); b.Ball(V(0, hy - .065f, hz + .18f), V(.085f, .08f, .15f), cream, null, Rot(12), 0, 10, 7); b.Ball(V(0, hy - .06f, hz + .32f), V(.035f, .025f, .02f), hoof, null, null, 0, 6, 4); b.Crystal(V(0, hy + .08f, hz + .15f), V(0, hy + .24f, hz + .14f), .032f, vio, cream, .8f);
        Sides(q =>
        {
            uint day = q > 0 ? gold : ind, nt = q > 0 ? cream : vio; b.Use(head); b.Eye(V(q * .115f, hy + .03f, hz + .115f), .060f, V(q * .85f, .05f, 1), q > 0 ? 0xFFC94Fu : 0xB59CFFu, 1.2f, .7f); b.Leaf(V(q * .11f, hy + .10f, hz - .05f), V(q * .33f, hy + .19f, hz - .14f), V(0, 1, .2f), .06f, cream, day);
            Vector3 A(float x, float y, float z) => V(q * (.07f + x), hy + .13f + y, hz - .03f + z); b.Tube([A(0, 0, 0), A(.20f, .20f, -.10f), A(.42f, .46f, -.10f), A(.42f, .78f, .02f), A(.26f, .98f, .10f)], .046f, .014f, day, nt, .25f); b.Tube([A(.20f, .20f, -.10f), A(.18f, .42f, .04f), A(.08f, .56f, .10f)], .032f, .010f, day, nt, .25f); b.Tube([A(.40f, .42f, -.10f), A(.60f, .56f, -.12f), A(.64f, .74f, -.06f)], .030f, .010f, day, nt, .25f); foreach (var c in new[] { A(.26f, .98f, .10f), A(.08f, .56f, .10f), A(.64f, .74f, -.06f) }) b.Ball(c, .045f, cream, nt, 1, 7, 5);
            int w = b.Part(body, V(q * .20f, hip + .34f, .10f), q < 0 ? Anim.WingL : Anim.WingR, .6f); b.Tube([V(q * .18f, hip + .32f, .12f), V(q * .58f, hip + .74f, -.02f), V(q * 1.16f, hip + .90f, -.24f)], .07f, .025f, day, nt); for (int i = 0; i < 7; i++) { float t = i / 6f; var r0 = Vector3.Lerp(V(q * .26f, hip + .40f, .08f), V(q * 1.14f, hip + .90f, -.22f), t); b.Leaf(r0, r0 + V(q * (.10f + .26f * t), -.50f + .22f * t, -.34f - .10f * t), V(q * .7f, .3f, .3f), .115f, day, nt, .08f); }
        });
        b.Part(body, V(0, hip + .18f, -.56f), Anim.Tail, 1.1f); for (int i = -2; i <= 2; i++) b.Leaf(V(i * .03f, hip + .20f, -.54f), V(i * .16f, hip - .22f + MathF.Abs(i) * .07f, -1.12f + MathF.Abs(i) * .10f), V(1, 0, 0), .085f, i < 0 ? ind : gold, i < 0 ? vio : cream, .15f);
    }

    // 25-26: a snail that keeps a harbour on its back
    static void Snail(MeshBuilder b, int s)
    {
        const uint body = 0x8CCFD6, pale = 0xF2F0E0, shell = 0x3C6FA5, band = 0xF2B65A, dk = 0x27496E; int bd = b.Part(0, V(0, .2f, 0), Anim.Body, 1.5f); b.Ball(V(0, .15f, 0), V(.24f, .16f, .56f), body, pale, seg: 12, ring: 7); b.Ball(V(0, .06f, .02f), V(.30f, .06f, .62f), pale, null, null, 0, 12, 4); b.Limb(V(0, .18f, .36f), V(0, .46f, .52f), .16f, .13f, body, body, 0, 9);
        int sh = b.Part(bd, V(0, .45f, -.1f), Anim.Tail, .2f); b.Bias = .03f; for (int i = 0; i < 4; i++) { float t = i / 3f, r = .40f - .10f * i; b.Ball(V(0, .46f + .17f * i, -.14f - .05f * i), V(r, .17f, r), i % 2 == 0 ? shell : band, i % 2 == 0 ? dk : 0xC97F2C, Rot(-14), 0, 14, 7); } b.Bias = 0;
        if (s == 1) { for (int i = 0; i < 6; i++) { float a = i * MathF.Tau / 6; b.Limb(V(MathF.Sin(a) * .42f, .42f, -.14f + MathF.Cos(a) * .42f), V(MathF.Sin(a) * .44f, .62f, -.14f + MathF.Cos(a) * .44f), .045f, .035f, 0x7A5A3A); } b.Ring(V(0, .60f, -.14f), .44f, .022f, 0xE8D9B0, null, 0, 24); b.Limb(V(0, 1.02f, -.3f), V(0, 1.30f, -.32f), .05f, .04f, pale); b.Ball(V(0, 1.34f, -.32f), .075f, 0xFFE59A, 0xFFB84A, 1, 9, 6); }
        int hd = b.Part(bd, V(0, .42f, .50f), Anim.Head); b.Ball(V(0, .52f, .56f), V(.19f, .17f, .17f), body, pale, seg: 12, ring: 8); Sides(q => { b.Use(hd); b.Limb(V(q * .08f, .62f, .56f), V(q * .15f, .80f, .60f), .035f, .03f, body); b.Eye(V(q * .15f, .84f, .625f), .082f, V(q * .2f, 0, 1), band); b.Ball(V(q * .12f, .49f, .70f), V(.035f, .022f, .015f), 0xF5A0A0, null, null, .1f, 6, 4); }); b.Use(hd); b.Tube([V(-.05f, .48f, .725f), V(0, .46f, .735f), V(.05f, .48f, .725f)], .010f, .010f, dk, dk, 0, 5);
    }
    // 27-28: a cricket with match-head feelers
    static void Cricket(MeshBuilder b, int s)
    {
        const uint shell = 0xE8653A, pale = 0xFFD9A0, dk = 0x5A2420, hot = 0xFFD257; float up = s * .22f; int bd = b.Part(0, V(0, .4f, 0), Anim.Body); b.Ball(V(0, .40f + up, -.10f), V(.18f, .18f, .40f), shell, pale, Rot(s == 1 ? -28 : -10), 0, 12, 8); b.Bias = .05f; b.Leaf(V(.05f, .54f + up * 1.3f, .14f), V(.13f, .42f + up * .4f, -.62f), V(1, 0, 0), .10f, dk, hot, .25f); b.Leaf(V(-.05f, .54f + up * 1.3f, .14f), V(-.13f, .42f + up * .4f, -.62f), V(1, 0, 0), .10f, dk, hot, .25f); b.Bias = 0;
        Sides(q => { b.Part(bd, V(q * .16f, .40f + up * .4f, -.16f), Anim.Leg, .8f, q > 0 ? 0 : 3.14f); b.Limb(V(q * .15f, .38f + up * .5f, -.12f), V(q * .34f, .74f + up * 1.2f, -.36f), .075f, .05f, shell, dk); b.Limb(V(q * .34f, .74f + up * 1.2f, -.36f), V(q * .32f, .06f, -.20f), .045f, .028f, dk); b.Ball(V(q * .32f, .03f, -.13f), V(.05f, .03f, .10f), dk, null, null, 0, 7, 4); for (int i = 0; i < 2; i++) { float z = .16f - i * .16f; b.Part(bd, V(q * .13f, .36f + up, z), Anim.Leg, .7f, i * 2 + (q > 0 ? 3.1f : 0)); if (s == 1 && i == 0) { b.Limb(V(q * .14f, .56f + up * .4f, .16f), V(q * .30f, .42f + up * .6f, .30f), .045f, .04f, shell); b.Ball(V(q * .31f, .42f + up * .6f, .34f), .085f, hot, shell, .7f, 9, 6); } else { b.Limb(V(q * .13f, .36f + up * .5f, z), V(q * .28f, .24f, z + .05f), .035f, .03f, dk); b.Limb(V(q * .28f, .24f, z + .05f), V(q * .30f, .02f, z + .08f), .03f, .02f, dk); } } });
        float hy = .52f + up * 1.7f, hz = .30f + s * .02f; int hd = b.Part(bd, V(0, hy - .06f, hz - .08f), Anim.Head); b.Ball(V(0, hy, hz), V(.20f, .19f, .18f), shell, pale, seg: 12, ring: 8); Sides(q => { b.Use(hd); b.Eye(V(q * .115f, hy + .03f, hz + .13f), .080f, V(q * .5f, .1f, 1), hot); b.Tube([V(q * .06f, hy + .16f, hz + .04f), V(q * .12f, hy + .36f, hz + .06f), V(q * .24f, hy + .46f + s * .08f, hz + .16f)], .018f, .014f, dk, dk); b.Ball(V(q * .25f, hy + .48f + s * .08f, hz + .18f), .05f + s * .015f, hot, 0xFF7A2A, 1, 8, 6); }); b.Use(hd); b.Tube([V(-.05f, hy - .08f, hz + .17f), V(0, hy - .10f, hz + .18f), V(.05f, hy - .08f, hz + .17f)], .010f, .010f, dk, dk, 0, 5);
    }
    // 29-30: a hedgehog of static needles
    static void Quill(MeshBuilder b, int s)
    {
        const uint fur = 0x4A5478, pale = 0xE9E4F2, bolt = 0xFFE24A, blue = 0x7FD4FF; float hip = s == 0 ? .26f : .46f, L = s == 0 ? .30f : .42f; int bd = b.Part(0, V(0, hip, 0), Anim.Body, 1.4f); b.Ball(V(0, hip + .10f, -.06f), V(.27f, .25f, L), fur, pale, seg: 12, ring: 8); Quad(b, bd, .15f, L * .5f, -L * .7f, hip + .04f, .07f + s * .025f, .055f + s * .01f, fur, blue);
        int n = s == 0 ? 20 : 34; for (int i = 0; i < n; i++) { float t = i * 2.399f, r = MathF.Sqrt((i + .5f) / n) * 1.25f, x = MathF.Sin(r) * MathF.Cos(t), z = MathF.Sin(r) * MathF.Sin(t), y = MathF.Cos(r); if (z > .55f) continue; b.Use(bd); var c = V(x * .23f, hip + .12f + y * .20f, -.08f + z * L * .85f); b.Crystal(c, c + V(x * .24f, y * .26f + .03f, z * .20f - .15f) * (1 + s * .45f), .042f, i % 3 == 0 ? bolt : fur, i % 3 == 0 ? 0xFFFFFF : blue, i % 3 == 0 ? .8f : .35f, 4); }
        float hy = hip + (s == 0 ? .14f : .30f), hz = L + .06f; b.Use(bd); if (s == 1) b.Limb(V(0, hip + .14f, L * .6f), V(0, hy - .02f, hz - .06f), .15f, .12f, fur); int hd = b.Part(bd, V(0, hy - .04f, hz - .08f), Anim.Head); b.Ball(V(0, hy, hz), V(.19f, .18f, .18f), pale, pale, seg: 12, ring: 8); b.Limb(V(0, hy - .03f, hz + .12f), V(0, hy - .02f, hz + .28f), .075f, .03f, pale, 0x3A3048); b.Ball(V(0, hy, hz + .31f), .032f, 0x2A2238, null, 0, 7, 5); Sides(q => { b.Use(hd); b.Eye(V(q * .11f, hy + .045f, hz + .135f), .064f, V(q * .55f, .05f, 1), blue, 1.2f, .4f); b.Ball(V(q * .15f, hy + .15f, hz - .02f), V(.06f, .07f, .03f), fur, 0xF5B8C4, Rot(0, 0, -q * 20), 0, 8, 5); }); b.Use(hd); b.Crystal(V(0, hy + .14f, hz + .04f), V(0, hy + .34f + s * .08f, hz - .06f), .05f, bolt, 0xFFFFFF, .9f, 4);
    }
    // 31-32: a pangolin armoured in door plates
    static void Pangolin(MeshBuilder b, int s)
    {
        const uint iron = 0x8E9BAC, dk = 0x4A5566, brass = 0xD9A84E, skin = 0xD8C2A8; float hip = s == 0 ? .26f : .50f, L = s == 0 ? .34f : .50f, w = s == 0 ? .25f : .32f; int bd = b.Part(0, V(0, hip, 0), Anim.Body); b.Ball(V(0, hip + .10f, -.04f), V(w, w * .92f, L), dk, skin, seg: 12, ring: 8); Quad(b, bd, w * .62f, L * .52f, -L * .55f, hip + .05f, .085f + s * .03f, .07f + s * .015f, dk, brass);
        for (int r = 0; r < 6; r++) for (int c = -2; c <= 2; c++) { b.Use(bd); float z = L * .82f - r * L * .33f, a = c * .52f + (r % 2) * .13f, fall = MathF.Sqrt(MathF.Max(.12f, 1 - z * z / (L * L * 1.1f))); var p = V(MathF.Sin(a) * w * 1.04f * fall, hip + .10f + MathF.Cos(a) * w * .98f * fall, z); b.Bias = .02f + r * .006f; b.Leaf(p + V(0, .02f, .07f), p + V(MathF.Sin(a) * .06f, .035f, -L * .42f), Vector3.Normalize(V(MathF.Cos(a), -MathF.Sin(a), 0)), .085f + s * .03f, (r + c) % 3 == 0 ? brass : iron, dk); } b.Bias = 0;
        int prev = bd; for (int i = 0; i < 4; i++) { float z = -L - .02f - i * (.13f + s * .05f), r0 = (.15f + s * .03f) * (1 - i * .19f); prev = b.Part(prev, V(0, hip + .04f, z), Anim.Wave, .9f, i * .6f); b.Limb(V(0, hip + .05f - i * .03f, z + .06f), V(0, hip + .02f - i * .03f, z - .08f), r0, r0 * .82f, i % 2 == 0 ? iron : dk); }
        float hy = hip + (s == 0 ? .16f : .26f), hz = L + .08f; int hd = b.Part(bd, V(0, hy - .04f, hz - .08f), Anim.Head); b.Ball(V(0, hy, hz), V(.17f, .16f, .19f), iron, skin, seg: 12, ring: 8); b.Limb(V(0, hy - .05f, hz + .12f), V(0, hy - .07f, hz + .30f), .09f, .055f, skin, skin); b.Ball(V(0, hy - .055f, hz + .345f), V(.035f, .025f, .02f), dk, null, null, 0, 6, 4); Sides(q => { b.Use(hd); b.Eye(V(q * .12f, hy + .02f, hz + .125f), .06f, V(q * .75f, .05f, 1), brass); b.Limb(V(q * .13f, hy + .10f, hz - .04f), V(q * .20f, hy + .17f, hz - .08f), .045f, .03f, dk); }); b.Use(hd); b.Bias = .1f; b.Ball(V(0, hy + .125f, hz + .09f), V(.055f, .05f, .03f), brass, null, Rot(-30), 0, 10, 6); b.Bias = .16f; b.Ball(V(0, hy + .135f, hz + .125f), V(.014f, .024f, .01f), 0x2A2A30, null, null, 0, 6, 4); b.Bias = 0;
        if (s == 1) Sides(q => { b.Use(bd); for (int i = 0; i < 3; i++) b.Crystal(V(q * w * .72f, hip + .34f, .20f - i * .26f), V(q * w * 1.05f, hip + .66f, .12f - i * .28f), .055f, dk, brass, 0, 4); });
    }
    // 33-34: a mushroom that went for a walk
    static void Fungus(MeshBuilder b, int s)
    {
        const uint stem = 0xEFE4D0, cap = 0x9A4FB0, capd = 0x5B2A72, spot = 0xD9F07A, gill = 0xC9A0C4; float k = s == 0 ? 1 : 1.2f; int bd = b.Part(0, V(0, .25f, 0), Anim.Body, 2); b.Ball(V(0, .30f, 0), V(.24f, .27f, .23f), stem, 0xCDBBA0, seg: 12, ring: 8); if (s == 1) { b.Ball(V(0, .62f, .0f), V(.21f, .30f, .20f), stem, stem, seg: 12, ring: 8); for (int i = 0; i < 9; i++) { float a = i * MathF.Tau / 9; b.Leaf(V(MathF.Sin(a) * .17f, .56f, MathF.Cos(a) * .17f), V(MathF.Sin(a) * .36f, .36f, MathF.Cos(a) * .36f), Vector3.Normalize(V(MathF.Cos(a), 0, -MathF.Sin(a))), .10f, gill, capd); } }
        float fy = s == 0 ? .34f : .70f, cy = s == 0 ? .54f : .95f; Sides(q => { b.Use(bd); b.Eye(V(q * .095f, fy, .205f - s * .02f), .070f, V(q * .35f, 0, 1), spot, 1.15f, .5f); b.Part(bd, V(q * .13f, .12f, 0), Anim.Leg, 1, q > 0 ? 0 : 3.14f); b.Ball(V(q * .13f, .07f, .03f), V(.10f, .075f, .14f), stem, 0xA8927A, null, 0, 9, 5); b.Part(bd, V(q * .21f, s == 0 ? .30f : .62f, .02f), Anim.Tail, 1, q); b.Limb(V(q * .20f, s == 0 ? .30f : .62f, .03f), V(q * (.32f + s * .10f), s == 0 ? .20f : .40f, .12f), .045f, .035f, stem); if (s == 1) b.Ball(V(q * .43f, .37f, .14f), .065f, spot, 0x8FB03A, .5f, 8, 6); }); b.Use(bd); b.Tube([V(-.05f, fy - .10f, .215f), V(0, fy - .12f, .222f), V(.05f, fy - .10f, .215f)], .010f, .010f, capd, capd, 0, 5);
        int hat = b.Part(bd, V(0, cy - .1f, 0), Anim.Tail, .3f); b.Ball(V(0, cy - .03f, 0), V(.42f * k, .05f, .42f * k), gill, capd, Rot(4), 0, 16, 5); b.Bias = .03f; b.Ball(V(0, cy + .06f, -.01f), V(.45f * k, .23f * k, .45f * k), cap, capd, Rot(4), 0, 16, 9); b.Bias = .09f; for (int i = 0; i < 9; i++) { float a = i * 2.4f, r = .16f + (i % 3) * .10f; float x = MathF.Sin(a) * r * k, z = MathF.Cos(a) * r * k, y = MathF.Sqrt(MathF.Max(0, 1 - (r / .45f) * (r / .45f))) * .23f * k; b.Ball(V(x, cy + .065f + y, z), V(.055f, .025f, .055f) * (1 + (i % 2) * .5f), spot, null, null, .55f, 8, 4); } b.Bias = 0; if (s == 1) for (int i = 0; i < 3; i++) { float a = i * 2.1f + .4f; b.Use(bd); b.Limb(V(MathF.Sin(a) * .26f, .06f, MathF.Cos(a) * .26f), V(MathF.Sin(a) * .34f, .24f, MathF.Cos(a) * .34f), .035f, .03f, stem); b.Ball(V(MathF.Sin(a) * .345f, .27f, MathF.Cos(a) * .345f), V(.085f, .055f, .085f), cap, capd, null, 0, 9, 5); }
    }
    // 35-36: an owl with a listening halo of feathers
    static void Owl(MeshBuilder b, int s)
    {
        const uint a = 0xD98FAE, c = 0xFBEFE6, d = 0x7A3E66, gold = 0xF2CE7A; float k = s == 0 ? 1 : 1.5f; int bd = b.Part(0, V(0, .3f, 0), Anim.Body); b.Ball(V(0, .34f * k, 0), V(.25f + s * .06f, .30f * k, .24f + s * .05f), a, c, seg: 13, ring: 9); b.Bias = .02f; b.Ball(V(0, .30f * k, .10f), V(.17f + s * .04f, .22f * k, .16f + s * .03f), c, c, seg: 11, ring: 7); for (int r = 0; r < 2 + s; r++) for (int i = -1; i <= 1; i++) { b.Bias = .07f; b.Ball(V(i * .08f, (.40f - r * .10f) * k, .255f + s * .03f - MathF.Abs(i) * .02f), V(.028f, .02f, .012f), d, null, null, 0, 6, 4); } b.Bias = 0;
        float hy = .66f * k + s * .10f; int hd = b.Part(bd, V(0, hy - .12f, 0), Anim.Head, 1.7f); b.Ball(V(0, hy, .02f), V(.27f, .23f, .23f), a, a, seg: 14, ring: 9); b.Bias = .03f; Sides(q => { b.Ball(V(q * .10f, hy + .01f, .20f), V(.125f, .14f, .06f), c, null, Rot(0, q * 18), 0, 12, 6); }); b.Bias = .06f; Sides(q => b.Eye(V(q * .10f, hy + .015f, .245f), .090f, V(q * .25f, 0, 1), gold, 1.05f, .5f)); b.Limb(V(0, hy - .045f, .26f), V(0, hy - .10f, .30f), .030f, .008f, gold, 0xB88A3A); b.Bias = 0; Sides(q => { b.Use(hd); b.Leaf(V(q * .15f, hy + .14f, .04f), V(q * (.30f + s * .06f), hy + .36f + s * .06f, -.02f), V(0, .3f, 1), .065f, d, a); });
        if (s == 1) for (int i = 0; i < 9; i++) { float t = -1.5f + i * .375f; b.Use(hd); b.Leaf(V(MathF.Sin(t) * .20f, hy + MathF.Cos(t) * .18f, -.08f), V(MathF.Sin(t) * .50f, hy + .02f + MathF.Cos(t) * .46f, -.14f), Vector3.Normalize(V(MathF.Cos(t), -MathF.Sin(t), 0)), .06f, i % 2 == 0 ? gold : d, c, i % 2 == 0 ? .35f : 0); }
        Sides(q => { b.Part(bd, V(q * (.22f + s * .06f), .46f * k, 0), q < 0 ? Anim.WingL : Anim.WingR, .55f); b.Ball(V(q * (.28f + s * .07f), .34f * k, -.02f), V(.065f, .21f * k, .16f + s * .05f), d, a, Rot(0, 0, q * 10), 0, 9, 6); for (int i = 0; i < 2 + s; i++) b.Leaf(V(q * (.28f + s * .07f), (.28f - i * .04f) * k, -.08f), V(q * (.31f + s * .08f), (.08f - i * .02f) * k, -.24f - i * .07f), V(0, 0, 1), .06f, d, gold); b.Part(bd, V(q * .10f, .08f, .04f), Anim.Leg, .7f, q > 0 ? 0 : 3.14f); foreach (var f in new[] { -.05f, 0, .05f }) b.Limb(V(q * .11f, .05f, .05f), V(q * .11f + f, .02f, .17f), .026f, .014f, gold); }); b.Part(bd, V(0, .16f, -.2f), Anim.Tail); for (int i = -1; i <= 1; i++) b.Leaf(V(i * .05f, .22f * k, -.18f), V(i * .11f, .06f, -.42f - s * .12f), V(1, 0, 0), .06f, d, a);
    }

    // Tallow, the guide: an old lantern that grew legs, a scarf and a hat
    static void Tallow(MeshBuilder b)
    {
        const uint brass = 0xC99A4B, dk = 0x6B4A2A, wax = 0xFFF1CF, flame = 0xFFC04D, scarf = 0xB8433F, felt = 0x35506B; int body = b.Part(0, V(0, .3f, 0), Anim.Body, 2);
        b.Limb(V(0, .26f, 0), V(0, .34f, 0), .36f, .33f, dk, brass, 0, 12); b.Ball(V(0, .62f, 0), V(.30f, .33f, .30f), wax, flame, null, .55f, 14, 10); for (int i = 0; i < 6; i++) { float a = i * MathF.Tau / 6 + .52f; b.Tube([V(MathF.Sin(a) * .32f, .33f, MathF.Cos(a) * .32f), V(MathF.Sin(a) * .355f, .62f, MathF.Cos(a) * .355f), V(MathF.Sin(a) * .28f, .92f, MathF.Cos(a) * .28f)], .022f, .022f, brass, brass, 0, 6); } b.Limb(V(0, .90f, 0), V(0, .97f, 0), .31f, .24f, brass, dk, 0, 12);
        Sides(q => { b.Use(body); b.Eye(V(q * .12f, .66f, .275f), .072f, V(q * .35f, 0, 1), 0x9A5A20, 1.25f, .1f); b.Tube([V(q * .06f, .795f, .27f), V(q * .13f, .82f, .255f), V(q * .20f, .79f, .22f)], .024f, .016f, 0xF5F0E6, 0xF5F0E6); b.Tube([V(q * .015f, .565f, .295f), V(q * .09f, .53f, .30f), V(q * .18f, .56f, .27f)], .034f, .012f, 0xF5F0E6, 0xF5F0E6); b.Part(body, V(q * .15f, .24f, 0), Anim.Leg, 1, q > 0 ? 0 : 3.14f); b.Limb(V(q * .15f, .26f, 0), V(q * .16f, .08f, .01f), .04f, .035f, dk); b.Ball(V(q * .16f, .05f, .05f), V(.075f, .05f, .12f), felt, null, null, 0, 9, 5); });
        b.Use(body); b.Ring(V(0, .40f, 0), .33f, .055f, scarf, Rot(4), 0, 18, 6); b.Part(body, V(.18f, .40f, -.28f), Anim.Wave, 2); b.Sheet(V(.18f, .40f, -.30f), [V(.12f, .44f, -.30f), V(.20f, .34f, -.52f), V(.26f, .30f, -.74f), V(.36f, .24f, -.70f), V(.30f, .32f, -.48f), V(.24f, .40f, -.28f)], scarf, 0xD96A55);
        int hat = b.Part(body, V(0, .97f, 0), Anim.Tail, .3f); b.Ball(V(0, .99f, 0), V(.40f, .035f, .40f), felt, null, Rot(4, 0, -5), 0, 16, 5); b.Limb(V(0, .99f, 0), V(.02f, 1.17f, -.01f), .23f, .19f, felt, felt, 0, 12); b.Ring(V(.003f, 1.03f, 0), .228f, .022f, brass, Rot(2, 0, -4)); b.Leaf(V(.20f, 1.03f, .10f), V(.34f, 1.32f, .02f), V(0, .2f, 1), .05f, 0xE8E0C8, scarf);
    }
    static void Keeper(MeshBuilder b, uint col, uint dark)
    {
        const uint skin = 0x2A2430, trim = 0xE9D9A8, flame = 0xFFC65A; int body = b.Part(0, V(0, .9f, 0), Anim.Body); b.Cap = .02f; b.Limb(V(0, .10f, 0), V(0, 1.18f, 0), .40f, .19f, col, dark, 0, 14); b.Cap = .7f; b.Bias = .05f; b.Ring(V(0, .10f, 0), .40f, .03f, trim, null, 0, 20); b.Bias = .06f; b.Limb(V(0, .98f, 0), V(0, 1.24f, .01f), .31f, .17f, dark, col, 0, 12); b.Ring(V(0, .99f, 0), .31f, .02f, trim, null, 0, 18); b.Bias = .14f; b.Ball(V(0, 1.12f, .20f), .042f, trim, null, .2f, 8, 6); b.Bias = 0;
        Sides(q => { b.Part(body, V(q * .14f, .2f, 0), Anim.Leg, .6f, q > 0 ? 0 : 3.14f); b.Ball(V(q * .14f, .06f, .10f), V(.085f, .06f, .15f), 0x4A372C, null, null, 0, 8, 5); });
        int head = b.Part(body, V(0, 1.28f, 0), Anim.Head); b.Ball(V(0, 1.45f, -.02f), V(.235f, .27f, .25f), dark, col, null, 0, 13, 9); b.Tube([V(0, 1.62f, -.10f), V(0, 1.72f, -.24f), V(0, 1.66f, -.38f)], .13f, .02f, dark, col); b.Bias = .10f; b.Ball(V(0, 1.43f, .13f), V(.18f, .205f, .13f), skin, null, null, 0, 14, 8); b.Bias = .16f; b.Ring(V(0, 1.44f, .15f), .185f, .026f, trim, Rot(90), 0, 20); b.Bias = .22f; Sides(q => { b.Use(head); b.Ball(V(q * .072f, 1.45f, .255f), V(.034f, .05f, .02f), 0xFFE9A8, null, null, 1, 8, 5); }); b.Bias = 0;
        b.Part(body, V(-.24f, 1.12f, 0), Anim.Leg, .4f); b.Limb(V(-.22f, 1.10f, .02f), V(-.38f, .80f, .14f), .085f, .07f, col, dark); b.Ball(V(-.385f, .76f, .16f), .055f, trim, null, 0, 8, 5);
        int arm = b.Part(body, V(.24f, 1.12f, 0), Anim.Tail, .4f); b.Limb(V(.22f, 1.10f, .02f), V(.42f, .98f, .30f), .085f, .07f, col, dark); b.Ball(V(.43f, .97f, .34f), .055f, trim, null, 0, 8, 5); b.Limb(V(.43f, .30f, .36f), V(.43f, 1.52f, .32f), .022f, .02f, 0x5B4330); b.Tube([V(.43f, 1.52f, .32f), V(.43f, 1.62f, .42f), V(.43f, 1.52f, .52f)], .018f, .014f, 0x5B4330, trim); int lan = b.Part(arm, V(.43f, 1.52f, .52f), Anim.Wave, 2); b.Ball(V(.43f, 1.36f, .52f), V(.075f, .095f, .075f), 0xFFF0C0, flame, null, 1, 10, 7); b.Limb(V(.43f, 1.45f, .52f), V(.43f, 1.49f, .52f), .075f, .03f, 0x5B4330, trim); b.Limb(V(.43f, 1.25f, .52f), V(.43f, 1.275f, .52f), .06f, .07f, 0x5B4330, trim);
    }
    static void PickupItem(MeshBuilder b, int kind)
    {
        b.Hover = .12f; b.Part(0, V(0, .3f, 0), Anim.Orbit, .8f);
        switch (kind)
        {
            case 0: LanternItem(b, 0, 1); break;
            case 1: for (int i = 0; i < 4; i++) { float a = i * 1.57f; b.Crystal(V(MathF.Sin(a) * .06f, .08f, MathF.Cos(a) * .06f), V(MathF.Sin(a) * .20f, .44f + i * .05f, MathF.Cos(a) * .20f), .075f, 0xF2C14E, 0xFFF6D0, .5f); } break;
            case 2: b.Cap = .15f; b.Limb(V(0, .10f, 0), V(0, .34f, 0), .20f, .20f, 0xE8E0CE, 0xF7F2E4, 0, 12); b.Limb(V(0, .36f, 0), V(0, .43f, 0), .215f, .19f, 0x6E9A4B, 0x8DB95F, 0, 12); b.Leaf(V(0, .45f, 0), V(.15f, .60f, 0), V(0, 0, 1), .06f, 0x8DB95F, 0xC5DD75); b.Cap = .7f; break;
            case 3: b.Ball(V(0, .24f, 0), V(.15f, .17f, .15f), 0x8FE3EA, 0x3F9FC8, null, .3f, 11, 8); b.Limb(V(0, .38f, 0), V(0, .56f, 0), .05f, .045f, 0xD8F5F8); b.Ball(V(0, .60f, 0), .06f, 0xB58CF0, null, .2f, 8, 6); break;
            default: b.Limb(V(0, .14f, 0), V(0, .42f, 0), .22f, .11f, 0xF2C14E, 0xFFE9A8, .2f, 12); b.Ring(V(0, .14f, 0), .225f, .03f, 0xB67B2A); b.Ball(V(0, .09f, 0), .055f, 0xB67B2A, null, 0, 8, 6); b.Ring(V(0, .54f, 0), .06f, .02f, 0xB67B2A, Rot(90)); break;
        }
    }
}
