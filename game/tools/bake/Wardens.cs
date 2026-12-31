using System.Numerics; using Kithlight.Core.Models; using static Bake.Mats;
namespace Bake;
/// <summary>The people themselves.</summary>
static class Wardens
{
    static Vector3 P(float x, float y, float z) => Body.P(x, y, z); static Quaternion Rot(float x, float y = 0, float z = 0) => MeshBuilder.Rot(x, y, z);
    static readonly Dictionary<string, HeroRig> made = new(); public static HeroRig Get(string id) => made.TryGetValue(id, out var r) ? r : made[id] = id switch { "keeper" => Keeper(), "corin" => Corin(), _ => Wenna() };
    static HeroRig Finish(Body b, uint skin, uint hair, string[] face) { var g = b.Done(face); Hand.FaceSkin[g] = skin; Hand.FaceHair[g] = hair; return g; }
    static void Lamp(Body b, float x, float y, float z, float k = 1)
    {
        b.Over(.2f).Ring(P(x, y + 4.4f * k, z), .9f * k, .35f, Iron, Rot(90)); b.Over(.3f).Limb(P(x, y + 2.5f * k, z), P(x, y + 3.9f * k, z), 2.7f * k, .7f, Iron, .1f, 6); b.Over(.9f).Limb(P(x, y - 2.2f * k, z), P(x, y + 2.4f * k, z), 2.15f * k, 2.35f * k, Flame, .1f, 10); b.Over(.3f).Limb(P(x, y - 3.4f * k, z), P(x, y - 2.0f * k, z), 1.9f * k, 2.5f * k, Iron, .1f, 6); b.Over(0);
    }
    /// <summary>The hand on the staff goes where it leaves the body in plain sight: out to the side, or well in front when seen from the side.</summary>
    static readonly Dictionary<int, (float, float, float)> Grip = new() { [0] = (-.42f, -.20f, -.95f), [1] = (-.72f, .10f, -.85f), [2] = (-.10f, -.85f, -.75f), [3] = (-.45f, -.25f, -.95f), [4] = (-.42f, -.20f, -.95f) };
    /// <summary>A warden of the roads: a long worn coat split for walking, one steel shoulder, a lamp on a hook-staff.</summary>
    static HeroRig Keeper()
    {
        var b = new Body { Staff = "R", Hold = Grip }; b.Bones(7.6f); b.Legs(Dun, Leather, Dark); b.Arms(Navy, Navy, Leather, 2.55f, Leather, Brass); b.Head(Skin);
        b.Use("pelvis"); b.Wrap(Dun, 0, 360, [(25.5f, 4.6f, 3.4f, 0), (22, 5.2f, 3.8f, -.2f), (19.5f, 4.8f, 3.3f, -.2f)]);
        // Jerkin under the coat
        b.Use("chest"); b.Wrap(Leather, -70, 70, [(36.5f, 4.2f, 2.8f, .3f), (33, 6.2f, 4.4f, .5f), (29, 5.6f, 4.2f, .5f), (24, 4.9f, 3.8f, .3f)]);
        // Coat: two fronts that hang open, one broad back
        b.Over(.35f).Wrap(Navy, 24, 336, [(37, 3.6f, 2.8f, -.1f), (35, 7.0f, 4.0f, 0), (31.5f, 7.3f, 4.7f, 0), (27, 6.0f, 4.4f, 0), (24.4f, 5.6f, 4.1f, 0)]);
        b.Use("skirtL"); b.Over(.3f).Wrap(Navy, 26, 186, [(25.4f, 5.6f, 4.2f, 0), (20, 6.5f, 5.0f, -.4f), (13, 7.4f, 6.0f, -.8f), (7.5f, 8.1f, 6.8f, -1.2f)], 6, 1.0f, 0, .4f, .6f);
        b.Use("skirtR"); b.Wrap(Navy, -186, -26, [(25.4f, 5.6f, 4.2f, 0), (20, 6.5f, 5.0f, -.4f), (13, 7.4f, 6.0f, -.8f), (7.5f, 8.1f, 6.8f, -1.2f)], 6, 1.0f, 0, 1.1f, .6f); b.Over(.8f).Wrap(Leather, -37, -26, [(25.4f, 5.7f, 4.3f, 0), (20, 6.8f, 5.3f, -.4f), (13, 8.0f, 6.6f, -.8f), (7.8f, 8.7f, 7.4f, -1.2f)]); b.Use("skirtL"); b.Wrap(Leather, 26, 36, [(25.4f, 5.7f, 4.3f, 0), (20, 6.8f, 5.3f, -.4f), (13, 8.0f, 6.6f, -.8f), (7.8f, 8.7f, 7.4f, -1.2f)]);
        // Collar, turned up; a strap across; belt, buckle, pouches
        b.Use("chest"); b.Over(.6f).Wrap(Navy, 38, 322, [(35, 4.3f, 3.6f, .1f), (37.6f, 4.4f, 3.9f, .1f), (39.2f, 5.1f, 4.5f, -.2f)]); b.Over(1.0f).Tube(.75f, .75f, Dark, P(-5.6f, 35.8f, 2.2f), P(-2, 32, 5.2f), P(2.6f, 28, 5.0f), P(5.4f, 25.2f, 2.4f)); b.Over(1.5f).Ball(P(-1.0f, 31, 5.7f), .95f, .95f, .5f, Brass);
        b.Use("pelvis"); b.Over(.9f).Wrap(Leather, 0, 360, [(25.9f, 5.9f, 4.5f, 0), (23.5f, 6.0f, 4.6f, 0)]); b.Over(1.5f).Ball(P(.3f, 24.7f, 4.8f), 1.3f, 1.2f, .5f, Brass); b.Over(1.1f).Ball(P(5.4f, 22.2f, 2.6f), 1.6f, 2.0f, 1.5f, Leather).Ball(P(-5.6f, 22.4f, 1.6f), 1.4f, 1.7f, 1.6f, Leather).Ball(P(5.9f, 23.0f, -1.2f), 1.4f, 1.9f, 1.7f, Dark);
        // The one steel shoulder, three plates, on the side without the staff
        b.Use("armL"); b.Over(.9f).Ball(P(8.0f, 35.6f, 0), 3.9f, 2.9f, 3.9f, Steel, Rot(0, 0, -20)); b.Over(.6f).Ball(P(9.0f, 33.8f, 0), 3.5f, 2.5f, 3.6f, Steel, Rot(0, 0, -28)).Ball(P(9.5f, 32.0f, 0), 3.0f, 2.2f, 3.2f, Steel, Rot(0, 0, -30)); b.Over(1.5f).Tube(.42f, .42f, Iron, P(6.6f, 34.0f, 3.6f), P(10.4f, 33.6f, 2.5f), P(11.7f, 33.4f, 0), P(10.4f, 33.6f, -2.5f), P(6.6f, 34.0f, -3.6f)).Tube(.42f, .42f, Iron, P(7.2f, 32.0f, 3.2f), P(10.8f, 31.6f, 2.3f), P(12.0f, 31.4f, 0), P(10.8f, 31.6f, -2.3f), P(7.2f, 32.0f, -3.2f)); b.Over(1.2f).Tube(.5f, .5f, Brass, P(5.2f, 36.6f, 3.0f), P(5.6f, 38.2f, 1.4f), P(5.6f, 38.4f, -1.4f), P(5.2f, 36.8f, -3.0f)); b.Over(0);
        // Short dark hair, longer on top and pushed back
        b.Use("head"); b.Ball(P(0, 42.8f, -.7f), 4.75f, 4.3f, 4.9f, Brown); b.Ball(P(0, 40.4f, -2.0f), 4.4f, 3.6f, 3.4f, Brown); foreach (var (x, z, x2, y2, z2, r) in new[] { (-2.8f, 3.4f, -4.4f, 45.9f, -3.0f, 1.7f), (-1.0f, 4.1f, -1.6f, 47.6f, -3.6f, 2.0f), (1.1f, 4.0f, 1.4f, 47.4f, -4.2f, 2.0f), (3.0f, 3.0f, 4.7f, 45.4f, -3.4f, 1.6f) }) b.Tube(r, .7f, Brown, P(x, 44.9f, z), P(x * 1.15f, 47.2f - MathF.Abs(x) * .35f, z - 2.2f), P(x2, y2, z2)); MeshBuilder.Sides(q => b.Over(.3f).Limb(P(q * 4.2f, 43, 1.6f), P(q * 4.1f, 39.2f, 1.7f), .8f, .5f, Brown)); b.Over(0);
        Staffed(b, 53); b.Use("swing"); b.Over(0).Tube(.55f, .5f, Iron, P(0, 52.5f, 0), P(-.2f, 55.4f, .2f), P(-2.4f, 56.6f, .6f), P(-4.4f, 55.2f, .8f), P(-4.5f, 53.8f, .8f)); Lamp(b, -4.5f, 48.6f, .8f, .92f);
        b.Stand = new() { ["pelvis"] = new(0, .10f, .02f), ["chest"] = new(.0f, .10f, -.02f), ["head"] = new(.02f, -.16f, 0), ["thighL"] = new(-.12f, .20f, .17f), ["shinL"] = new(.14f, 0, 0), ["thighR"] = new(.06f, -.14f, -.10f), ["shinR"] = new(.05f, 0, 0), ["footL"] = new(-.02f, .1f, -.1f), ["footR"] = new(-.08f, -.2f, .08f), ["armL"] = new(.10f, 0, .20f), ["foreL"] = new(-.50f, 0, -.10f), ["armR"] = new(-.25f, 0, -.30f), ["foreR"] = new(-1.15f, 0, 0), ["skirtL"] = new(-.02f, 0, .03f), ["skirtR"] = new(.04f, 0, -.03f) };
        return Finish(b, Skin, Brown, FaceA);
    }
    static void Staffed(Body b, float top) { b.Use("staff"); b.Over(0).Limb(P(0, 1.2f, 0), P(0, top, 0), .75f, .7f, Dark, .2f, 7); b.Over(.3f).Limb(P(0, .4f, 0), P(0, 3.4f, 0), .8f, .95f, Iron, .3f, 7); foreach (float y in new[] { 18.4f, 22.6f, 40f }) b.Over(.3f).Limb(P(0, y, 0), P(0, y + .9f, 0), 1.0f, 1.0f, Brass, .1f, 7); b.Over(0); }
    /// <summary>The lamplighter: a mantled storm coat, a broad hat burnt at the brim, and a pole with a wick and a snuffing blade.</summary>
    static HeroRig Corin()
    {
        var b = new Body { Staff = "R", Hold = Grip }; b.Bones(7.4f); b.Legs(Coal, Dark, Dark, 2.9f, 10.5f); b.Arms(Coal, Coal, Dark, 2.5f, Dark, Iron); b.Head(DeepSkin, 1.04f);
        b.Use("pelvis"); b.Wrap(Coal, 0, 360, [(25.5f, 4.6f, 3.4f, 0), (22, 5.0f, 3.7f, -.2f), (19.5f, 4.6f, 3.3f, -.2f)]); b.Use("chest"); b.Wrap(Dun, -60, 60, [(36.5f, 4.0f, 2.8f, .3f), (33, 6.0f, 4.3f, .5f), (24, 4.8f, 3.8f, .3f)]);
        b.Over(.35f).Wrap(Coal, 14, 346, [(37, 3.6f, 2.8f, -.1f), (35, 6.8f, 3.9f, 0), (31.5f, 7.0f, 4.6f, 0), (27, 5.8f, 4.3f, 0), (24.4f, 5.5f, 4.1f, 0)]);
        b.Use("skirtL"); b.Over(.3f).Wrap(Coal, 15, 184, [(25.4f, 5.5f, 4.2f, 0), (18, 6.8f, 5.7f, -.1f), (10, 7.9f, 7.0f, -.2f), (4.6f, 8.4f, 7.6f, -.4f)], 5, 1.0f, 0, .2f, .8f); b.Use("skirtR"); b.Wrap(Coal, -184, -15, [(25.4f, 5.5f, 4.2f, 0), (18, 6.8f, 5.7f, -.1f), (10, 7.9f, 7.0f, -.2f), (4.6f, 8.4f, 7.6f, -.4f)], 5, 1.0f, 0, 1.6f, .8f);
        b.Use("pelvis"); b.Over(.9f).Wrap(Dark, 0, 360, [(25.7f, 5.8f, 4.5f, 0), (23.8f, 5.9f, 4.6f, 0)]); b.Over(1.5f).Ball(P(0, 24.7f, 4.8f), 1.1f, 1.1f, .5f, Brass); b.Over(1.2f).Limb(P(5.6f, 23.4f, 2.0f), P(5.9f, 18.8f, 2.4f), 1.6f, 1.8f, Brass, .3f).Limb(P(5.6f, 23.6f, 2.0f), P(5.6f, 24.8f, 2.0f), .7f, .7f, Iron); b.Over(1.1f).Ring(P(-5.7f, 21.4f, 2.0f), 1.7f, .65f, Linen, Rot(80, 30));
        // Mantle: a second short coat over the shoulders, longer at one side
        b.Use("chest"); b.Over(1.1f).Wrap(Coal, 12, 200, [(38, 3.5f, 3.0f, .1f), (35.8f, 8.2f, 4.8f, .1f), (32, 10.4f, 6.0f, 0), (27.6f, 11.0f, 6.6f, -.2f)], 6, .9f, 0, .5f, .7f); b.Wrap(Coal, -160, -12, [(38, 3.5f, 3.0f, .1f), (35.8f, 8.2f, 4.8f, .1f), (33, 9.8f, 5.8f, 0), (30.6f, 10.2f, 6.0f, -.1f)], 6, .8f, 0, 2f, .6f);
        b.Over(1.6f).Wrap(Wine, 0, 360, [(38.4f, 3.7f, 3.6f, .7f), (36.8f, 4.5f, 4.2f, .8f), (35.6f, 4.2f, 3.9f, .7f)]); b.Over(1.8f).Limb(P(1.2f, 36.0f, 4.6f), P(2.4f, 31.4f, 5.6f), 1.2f, 1.5f, Wine, .4f); b.Over(0);
        // Grey hair tied low, a short beard, the hat
        b.Use("head"); b.Ball(P(0, 41.6f, -1.2f), 4.75f, 4.2f, 4.4f, Grey); b.Over(.3f).Ball(P(0, 37.6f, 3.0f), 3.3f, 1.9f, 2.6f, Grey); MeshBuilder.Sides(q => b.Limb(P(q * 4.1f, 42, 1.4f), P(q * 3.3f, 38, 2.6f), .85f, 1.0f, Grey)); b.Use("hair"); b.Over(0).Limb(P(0, 38.8f, -4.4f), P(0, 33.6f, -5.8f), 1.5f, .6f, Grey);
        b.Use("head"); b.Over(.7f).Wrap(Dark, 0, 360, [(45.6f, 4.6f, 4.7f, 0), (45.7f, 7.4f, 6.8f, .0f), (45.0f, 9.2f, 7.6f, -.2f)], 2, .9f, 0, 1.57f); b.Over(.8f).Wrap(Dark, 0, 360, [(50.4f, 2.6f, 2.8f, -.6f), (50.2f, 3.8f, 3.9f, -.6f), (47.6f, 4.3f, 4.5f, -.2f), (45.5f, 4.8f, 4.9f, 0)]); b.Ball(P(0, 49.8f, -.6f), 3.6f, .9f, 3.8f, Dark); b.Over(1.3f).Wrap(Wine, 0, 360, [(47.2f, 4.7f, 4.9f, -.1f), (45.8f, 4.95f, 5.1f, 0)]); b.Over(0);
        Staffed(b, 54); b.Use("swing"); b.Over(0).Spike(P(.6f, 50.6f, 0), P(5.6f, 47.6f, 0), 1.7f, Steel, .5f, .35f); b.Limb(P(0, 53, 0), P(0, 55, 0), 1.3f, 1.5f, Iron, .1f, 8); b.Over(.5f).Limb(P(0, 55, 0), P(.2f, 59, 0), 1.35f, .3f, Flame, .6f, 7);
        b.Stand = new() { ["pelvis"] = new(0, -.06f, -.02f), ["chest"] = new(.05f, -.06f, .02f), ["head"] = new(.03f, .10f, 0), ["thighL"] = new(.05f, .16f, .10f), ["shinL"] = new(.05f, 0, 0), ["thighR"] = new(-.16f, -.16f, -.15f), ["shinR"] = new(.18f, 0, 0), ["footR"] = new(-.02f, -.1f, .1f), ["footL"] = new(-.08f, .2f, -.08f), ["armL"] = new(.05f, 0, .16f), ["foreL"] = new(-.75f, 0, -.35f), ["armR"] = new(-.30f, 0, -.24f), ["foreR"] = new(-1.05f, 0, 0), ["skirtR"] = new(-.10f, 0, -.06f), ["skirtL"] = new(.02f, 0, .04f) };
        return Finish(b, DeepSkin, Grey, FaceB);
    }
    /// <summary>Keeper and pedlar: lean, hooded shawl, a framed pack higher than her head on one side, a hatchet at her hip.</summary>
    static HeroRig Wenna()
    {
        var b = new Body { HeadY = 41.4f }; b.Bones(6.2f, 22, 34.4f, 2.9f); b.Legs(Dun, Dark, Leather, 2.9f, 12.2f); b.Arms(Linen, Linen, OliveSkin, 2.2f, Leather, Dark); b.Head(OliveSkin, .90f, .95f);
        b.Use("pelvis"); b.Wrap(Dun, 0, 360, [(25, 4.3f, 3.2f, 0), (22, 5.1f, 3.8f, -.2f), (19.5f, 4.6f, 3.2f, -.2f)]); b.Use("chest"); b.Wrap(Linen, 0, 360, [(36, 3.6f, 2.8f, .2f), (33.4f, 5.8f, 3.9f, .2f), (30, 5.6f, 4.3f, .3f), (25, 4.4f, 3.4f, 0)]);
        // Laced jerkin with a skirt of straps
        b.Over(.4f).Wrap(Leather, 9, 351, [(34.4f, 5.4f, 3.7f, .2f), (31, 5.9f, 4.6f, .3f), (27, 4.8f, 3.8f, .1f), (24.6f, 4.9f, 3.8f, 0)]); b.Use("skirtL"); b.Over(.35f).Wrap(Leather, 20, 176, [(24.6f, 5.0f, 3.9f, 0), (20, 6.3f, 5.2f, 0), (15.4f, 7.0f, 6.0f, 0)], 6, .7f, 0, 0, .7f); b.Use("skirtR"); b.Wrap(Leather, -176, -20, [(24.6f, 5.0f, 3.9f, 0), (20, 6.3f, 5.2f, 0), (16.2f, 6.9f, 5.9f, 0)], 6, .7f, 0, 1f, .7f);
        b.Use("pelvis"); b.Over(.95f).Wrap(Dark, 0, 360, [(25.2f, 5.2f, 4.1f, 0), (23.2f, 5.4f, 4.3f, 0)]); b.Over(1.5f).Ball(P(0, 24.2f, 4.5f), 1.1f, 1.1f, .5f, Brass); b.Over(1.1f).Ball(P(-5.0f, 21.6f, 2.2f), 1.6f, 2.0f, 1.4f, Leather); b.Over(1.2f).Limb(P(5.4f, 26.4f, 2.8f), P(7.0f, 14.6f, 2.2f), .7f, .65f, Dun).Spike(P(3.6f, 25.0f, 3.4f), P(8.6f, 26.4f, 2.4f), 1.9f, Steel, .3f, .4f);
        // Shawl: high on the left, falling to a point on the right
        b.Use("chest"); b.Over(1.0f).Wrap(Teal, 24, 215, [(37.4f, 3.6f, 3.2f, .2f), (35.6f, 6.6f, 4.5f, .1f), (33.6f, 7.7f, 5.1f, 0), (32.0f, 7.9f, 5.2f, 0)], 5, .55f, 0, .4f, .6f); b.Over(1.2f).Wrap(Teal, -150, -8, [(37.4f, 3.6f, 3.2f, .2f), (35.4f, 6.8f, 4.7f, .1f), (31.6f, 8.3f, 5.6f, 0), (27.0f, 8.7f, 5.9f, -.2f)], 5, .9f, -.2f, 1.4f, 1.6f);
         b.Over(1.8f).Wrap(Ochre, 0, 360, [(38.8f, 3.5f, 3.4f, .7f), (37.2f, 4.6f, 4.2f, .8f), (35.8f, 4.3f, 3.9f, .7f)]); b.Over(2.2f).Ball(P(1.6f, 35.0f, 5.4f), 1.1f, 1.1f, .6f, Brass);
        // The pack: a tarred bag on a frame, one tall rolled rug strapped to the side, a pan, a small lamp
        b.Use("back"); b.Over(0).Ball(P(.8f, 29.6f, -7.2f), 5.4f, 7.2f, 3.7f, Dark); b.Over(.3f).Wrap(Leather, 100, 260, [(36.4f, 4.6f, 3.2f, -7.2f), (34.0f, 5.8f, 4.0f, -7.2f), (30.4f, 6.0f, 4.2f, -7.2f)], 0, 0, .8f); b.Over(.6f).Tube(.5f, .5f, Brass, P(-1.4f, 31.6f, -11.4f), P(-1.4f, 28.8f, -11.2f)).Tube(.5f, .5f, Brass, P(3.0f, 31.6f, -11.4f), P(3.0f, 28.8f, -11.2f)); b.Over(0).Limb(P(5.4f, 21, -4.6f), P(5.4f, 38.4f, -5.0f), .75f, .7f, Dun);
        b.Over(.3f).Limb(P(-5.2f, 20.0f, -7.0f), P(-9.4f, 48.6f, -7.6f), 2.5f, 2.5f, Wine, .12f, 12); foreach (var (t, c, w) in new[] { (.08f, Ochre, 1.0f), (.26f, Leather, .9f), (.42f, Teal, 2.0f), (.66f, Leather, .9f), (.84f, Ochre, 1.0f) }) { var lo = P(-5.2f - 4.2f * t, 20 + 28.6f * t, -7 - .6f * t); var hi = P(-5.2f - 4.2f * (t + w * .05f), 20 + 28.6f * (t + w * .05f), -7 - .6f * t); b.Over(.7f).Limb(lo, hi, 2.8f, 2.8f, c, .1f, 12); } b.Over(.9f).Limb(P(-9.3f, 48.2f, -7.6f), P(-9.42f, 48.9f, -7.6f), 1.5f, 1.4f, Ochre, .1f, 10);
        b.Over(.4f).Ball(P(7.4f, 29.0f, -6.4f), 1.0f, 3.0f, 3.0f, Iron).Limb(P(7.4f, 31.6f, -6.4f), P(7.0f, 35.6f, -6.0f), .6f, .5f, Iron); foreach (float q in new[] { -1f, 1f }) { b.Use("chest"); b.Over(1.4f).Tube(.75f, .75f, Leather, P(q * 4.4f, 36.4f, -1.0f), P(q * 4.6f, 35.2f, 3.6f), P(q * 5.0f, 31.0f, 4.4f), P(q * 5.4f, 28.0f, 1.0f)); } b.Over(0);
        // Dark hair drawn back into one long braid that hangs in front
        b.Use("head"); b.Over(0).Ball(P(0, 43.4f, -.7f), 4.45f, 4.1f, 4.7f, Black).Ball(P(0, 41, -2.2f), 4.2f, 3.8f, 3.3f, Black); MeshBuilder.Sides(q => { b.Over(.4f).Limb(P(q * .5f, 46.4f, 3.2f), P(q * 4.1f, 43.6f, 1.8f), 1.2f, 1.0f, Black); b.Limb(P(q * 4.1f, 43.6f, 1.8f), P(q * 3.9f, 40.4f, 1.0f), .9f, .5f, Black); }); b.Over(0).Ball(P(.2f, 45.2f, -4.4f), 2.5f, 2.3f, 2.3f, Black); b.Over(.3f).Ring(P(.2f, 44.6f, -3.2f), 1.7f, .5f, Ochre, Rot(70)); b.Use("hair"); b.Over(0).Tube(1.3f, .4f, Black, P(.4f, 45, -6.0f), P(1.4f, 42.6f, -7.6f), P(2.2f, 38.6f, -7.4f)); b.Over(2.4f); for (int i = 0; i < 6; i++) b.Ball(P(-3.6f + i * .12f, 38.0f - i * 2.1f, 1.8f + MathF.Min(i, 2) * 2.4f), 1.6f - i * .08f, 1.3f, 1.5f, Black); b.Ball(P(-2.9f, 25.4f, 6.6f), 1.0f, .8f, 1.0f, Ochre); b.Over(0);
        b.Stand = new() { ["skirtR"] = new(-.12f, 0, -.05f), ["pelvis"] = new(.02f, .08f, -.04f), ["chest"] = new(.08f, .06f, .05f), ["head"] = new(-.05f, -.12f, 0), ["thighL"] = new(.04f, .14f, .09f), ["shinL"] = new(.05f, 0, 0), ["thighR"] = new(-.18f, -.20f, -.17f), ["shinR"] = new(.20f, 0, 0), ["footR"] = new(-.02f, -.1f, .1f), ["footL"] = new(-.08f, .2f, -.06f), ["armL"] = new(.02f, 0, .34f), ["foreL"] = new(-.9f, 0, -.75f), ["armR"] = new(-.05f, 0, -.16f), ["foreR"] = new(-.35f, 0, .05f) };
        return Finish(b, OliveSkin, Black, FaceC);
    }
    // Faces, drawn by hand: seen from the front, three quarters, and the side. "x,y|" is where the first letter goes from the middle of the head.
    static readonly string[] FaceA = ["""
        -4,-3|
        44554443
        4bb44bb3
        32k54k23
        44354332
        44353232
        43422332
        33411132
        .333332.
        ..2332..
        """, """
        -3,-3|
        44455543
        44bbb4bb
        3442k4k3
        34434552
        33444542
        23432222
        22341113
        .223333.
        """, """
        0,-3|
        44554
        44bbb
        344k3
        344455
        334443
        334211
        23343.
        .2333.
        """], FaceB = ["""
        -4,-2|
        22222222
        3LL33HH2
        32k43k22
        33343222
        H3353223
        HHLLHHhh
        HHHiihhh
        .HHHhhi.
        ..Hhhi..
        """, """
        -3,-2|
        22222222
        33LLL3HH
        3322k3k2
        33334442
        H3334332
        HHHLLHHh
        hHHHiihh
        .hhHHhh.
        ..hhhh..
        """, """
        0,-2|
        22222
        33LLL
        332k2
        333344
        H33332
        HHLHHh
        hHHiih
        .hHHhh
        """], FaceC = ["""
        -4,-3|
        .455443.
        4bb44bb3
        32k54k23
        44454332
        .4453232
        .4442233
        .341132.
        ..3332..
        """, """
        -3,-3|
        44455543
        44bbb4bb
        3442k4k3
        34444552
        .3444432
        .3443223
        ..34113.
        ...333..
        """, """
        0,-3|
        44554
        44bbb
        344k3
        344455
        .34443
        .3421.
        ..343.
        """];
}
