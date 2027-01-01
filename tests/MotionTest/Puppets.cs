using System.Numerics; using Kithlight.Core.Models; using static Kithlight.Core.Models.MeshBuilder;
/// <summary>Plain wooden puppets with the joints real kith have, to try out how bodies move.</summary>
static class Puppets
{
    const uint A = 0xC8A06A, B = 0x8A5A3C, C = 0x5A7FA0, D = 0xE8DCC0;
    public static readonly (string Name, KithMesh M)[] All = [("hound", Hound(1)), ("ox", Hound(2.2f)), ("beetle", Beetle(3)), ("spider", Beetle(4)), ("bird", Bird(true)), ("moth", Bird(false)), ("snake", Snake()), ("walker", Walker(false)), ("hopper", Walker(true))];
    static int J(MeshBuilder b, int up, Vector3 at, Anim a, float amp = 1, float phase = 0) => b.Part(up, at, a, amp, phase);
    static void Leg(MeshBuilder b, int up, Vector3 hip, Vector3 knee, Vector3 foot, float r, uint col, float phase = 0)
    {
        int h = J(b, up, hip, Anim.Hip, 1, phase); b.Limb(hip, knee, r * 1.3f, r, col); int k = J(b, h, knee, Anim.Knee); b.Limb(knee, foot, r, r * .7f, col); int f = J(b, k, foot, Anim.Foot); var toe = foot + V(0, -foot.Y * .5f, r * 1.2f); b.Limb(foot, toe, r * .8f, r * .6f, D); J(b, f, toe, Anim.Toe, .6f); b.Limb(toe, toe + V(0, 0, r), r * .6f, r * .5f, D);
    }
    static int Tail(MeshBuilder b, int up, Vector3 at, Vector3 step, int n, float r, Anim a = Anim.Link) { for (int i = 0; i < n; i++) { up = J(b, up, at, a); b.Limb(at, at + step, r * (1 - .8f * i / n), r * (1 - .8f * (i + 1) / n), i % 2 == 0 ? A : B); at += step; } return up; }
    static int Head(MeshBuilder b, int up, Vector3 at, float r) { int h = J(b, up, at, Anim.Skull); b.Ball(at + V(0, r * .3f, r * .6f), V(r, r * .9f, r * 1.3f), A); int j = J(b, h, at + V(0, 0, r * .4f), Anim.Jaw, .6f); b.Ball(at + V(0, -r * .35f, r * 1.2f), V(r * .6f, r * .25f, r * .9f), B); Sides(q => { b.Use(h); b.Ball(at + V(q * r * .75f, r * .55f, r * 1.1f), r * .25f, 0x101010); J(b, h, at + V(q * r * .75f, r * .62f, r * 1.05f), Anim.Lid, 1.2f); b.Ball(at + V(q * r * .78f, r * .85f, r * 1.1f), V(r * .28f, r * .1f, r * .28f), C); }); return h; }
    static KithMesh Hound(float size)
    {
        var b = new MeshBuilder(); b.Ball(V(0, .62f, -.25f), V(.17f, .17f, .26f), A, D); int s = J(b, 0, V(0, .64f, -.05f), Anim.Spine); b.Ball(V(0, .63f, .05f), V(.16f, .17f, .22f), A, D); int c = J(b, s, V(0, .64f, .2f), Anim.Chest); b.Ball(V(0, .62f, .3f), V(.18f, .21f, .22f), A, D); int n = J(b, c, V(0, .72f, .42f), Anim.Neck); b.Limb(V(0, .72f, .42f), V(0, .86f, .52f), .10f, .09f, A); n = J(b, n, V(0, .86f, .52f), Anim.Neck); b.Limb(V(0, .86f, .52f), V(0, .98f, .6f), .09f, .08f, A); int h = Head(b, n, V(0, .98f, .6f), .12f);
        Sides(q => { int e = J(b, h, V(q * .08f, 1.1f, .6f), Anim.Ear); b.Limb(V(q * .08f, 1.1f, .6f), V(q * .12f, 1.2f, .56f), .04f, .03f, B); J(b, e, V(q * .12f, 1.2f, .56f), Anim.Ear); b.Limb(V(q * .12f, 1.2f, .56f), V(q * .15f, 1.28f, .53f), .03f, .01f, B); Leg(b, c, V(q * .13f, .55f, .32f), V(q * .14f, .30f, .25f), V(q * .14f, .07f, .31f), .05f, q > 0 ? C : B); Leg(b, 0, V(q * .12f, .55f, -.36f), V(q * .14f, .33f, -.24f), V(q * .14f, .09f, -.40f), .055f, q > 0 ? C : B); });
        Tail(b, 0, V(0, .70f, -.5f), V(0, .03f, -.13f), 5, .05f); J(b, n, V(0, .84f, .56f), Anim.Hang); b.Limb(V(0, .80f, .58f), V(0, .66f, .60f), .03f, .015f, C); return b.Build(1.28f * size);
    }
    static KithMesh Beetle(int pairs)
    {
        var b = new MeshBuilder(); b.Ball(V(0, .32f, -.2f), V(.26f, .17f, .34f), B); int c = J(b, 0, V(0, .3f, .1f), Anim.Chest); b.Ball(V(0, .30f, .2f), V(.2f, .14f, .18f), A); int h = Head(b, c, V(0, .30f, .36f), .1f);
        Sides(q => { int f = J(b, h, V(q * .05f, .38f, .46f), Anim.Feeler); b.Limb(V(q * .05f, .38f, .46f), V(q * .12f, .5f, .6f), .015f, .012f, B); J(b, f, V(q * .12f, .5f, .6f), Anim.Feeler); b.Limb(V(q * .12f, .5f, .6f), V(q * .2f, .52f, .76f), .012f, .01f, B); J(b, 0, V(q * .04f, .48f, .0f), Anim.Case, q * .7f); for (int i = 0; i < pairs; i++) { float z = .25f - i * .46f / (pairs - 1); Leg(b, 0, V(q * .18f, .26f, z), V(q * .42f, .42f, z * 1.5f), V(q * .58f, .04f, z * 2f), .03f, q > 0 == (i % 2 == 0) ? C : B); } }); return b.Build(.55f);
    }
    static KithMesh Bird(bool legs)
    {
        var b = new MeshBuilder(); float y = legs ? 0 : .5f; b.Ball(V(0, .5f + y, -.05f), V(.16f, .18f, .28f), A, D); int c = J(b, 0, V(0, .55f + y, .08f), Anim.Chest); b.Ball(V(0, .55f + y, .12f), V(.15f, .17f, .17f), A, D); int n = J(b, c, V(0, .65f + y, .22f), Anim.Neck); b.Limb(V(0, .65f + y, .22f), V(0, .82f + y, .28f), .08f, .06f, A); Head(b, n, V(0, .82f + y, .28f), .085f);
        Sides(q => { Vector3 p = V(q * .13f, .64f + y, .08f); int w = J(b, c, p, Anim.WingA, 1, legs ? 1 : 0); b.Sheet(p, [p + V(0, 0, .1f), p + V(q * .25f, .02f, .12f), p + V(q * .25f, 0, -.2f), p + V(0, 0, -.22f)], C, C); p += V(q * .25f, 0, 0); w = J(b, w, p, Anim.WingB, 1, legs ? 1 : 0); b.Sheet(p, [p + V(0, 0, .12f), p + V(q * .22f, .02f, .08f), p + V(q * .22f, 0, -.2f), p + V(0, 0, -.2f)], B, B); p += V(q * .22f, 0, 0); J(b, w, p, Anim.WingC, 1, legs ? 1 : 0); b.Sheet(p, [p + V(0, 0, .08f), p + V(q * .25f, .0f, -.14f), p + V(0, 0, -.2f)], C, C); if (legs) Leg(b, 0, V(q * .08f, .42f, -.02f), V(q * .09f, .26f, .06f), V(q * .09f, .07f, -.03f), .028f, q > 0 ? C : B); });
        Tail(b, 0, V(0, .52f + y, -.3f), V(0, .0f, -.12f), 3, .05f); if (!legs) b.Hover = .5f; return b.Build(.95f + y);
    }
    static KithMesh Snake() { var b = new MeshBuilder(); b.Ball(V(0, .1f, 0), V(.1f, .09f, .14f), A); int n = J(b, 0, V(0, .12f, .1f), Anim.Neck); b.Limb(V(0, .12f, .1f), V(0, .28f, .18f), .08f, .07f, A); n = J(b, n, V(0, .28f, .18f), Anim.Neck); b.Limb(V(0, .28f, .18f), V(0, .42f, .2f), .07f, .065f, A); Head(b, n, V(0, .42f, .2f), .08f); Tail(b, 0, V(0, .1f, -.1f), V(0, -.006f, -.2f), 9, .09f, Anim.Coil); return b.Build(.5f); }
    static KithMesh Walker(bool hop)
    {
        var b = new MeshBuilder(); b.Ball(V(0, .62f, 0), V(.16f, .14f, .13f), A); int c = J(b, 0, V(0, .72f, 0), Anim.Chest); b.Ball(V(0, .86f, 0), V(.18f, .2f, .14f), A, D); int n = J(b, c, V(0, 1.02f, 0), Anim.Neck); b.Limb(V(0, 1.02f, 0), V(0, 1.1f, .01f), .07f, .07f, A); Head(b, n, V(0, 1.1f, .01f), .12f);
        Sides(q => { int a = J(b, c, V(q * .2f, .98f, 0), Anim.Arm); b.Limb(V(q * .2f, .98f, 0), V(q * .25f, .76f, -.02f), .05f, .04f, q > 0 ? C : B); a = J(b, a, V(q * .25f, .76f, -.02f), Anim.Elbow); b.Limb(V(q * .25f, .76f, -.02f), V(q * .25f, .56f, .04f), .04f, .035f, q > 0 ? C : B); J(b, a, V(q * .25f, .56f, .04f), Anim.Hand); b.Ball(V(q * .25f, .52f, .05f), .045f, D); Leg(b, 0, V(q * .1f, .58f, 0), V(q * .11f, .33f, .07f), V(q * .11f, .08f, -.02f), .05f, q > 0 ? C : B, hop && q < 0 ? MathF.PI : 0); });
        Tail(b, 0, V(0, .6f, -.12f), V(0, -.02f, -.12f), 4, .05f); return b.Build(1.3f);
    }
    /// <summary>Everything a puppet may be asked to do, `t` seconds into its play.</summary>
    public static Doings Play(KithMesh m, float t, float dt, ref Doings d, float speed)
    {
        bool can = m.Hover > 0; float want = t is > 1 and < 3 ? speed * .3f : t is >= 3 and < 6 ? speed : t is >= 6 and < 8 ? speed * .6f : 0, v = now += (want - now) * (1 - MathF.Exp(-dt * 5)); float turn = t is > 6 and < 8 ? 1.3f : t is > 9 and < 10 ? 2.5f : 0; spin += (turn - spin) * (1 - MathF.Exp(-dt * 8)); d.Yaw = Actor(d.Yaw + spin * dt); d.Want = spin * .3f; d.At += new Vector3(MathF.Sin(d.Yaw), 0, MathF.Cos(d.Yaw)) * v * dt; d.Scale = 1; d.At.Y = d.Ground = 0;
        static float Actor(float a) => a > MathF.PI ? a - MathF.Tau : a; d.Attack = t is > 11 and < 11.5f ? (t - 11) * 2 : 0; d.Hurt = t is > 12.5f and < 12.9f ? MathF.Min((t - 12.5f) * 18, 1 - (t - 12.5f) / .4f) : 0; float f = t is > 14 and < 17 ? MathF.Min(1, (t - 14) * 1.8f) : t is >= 17 and < 17.4f ? 1 - (t - 17) * 2.5f : 0; d.Faint = f * f * (3 - 2 * f); d.Asleep = t is > 19 and < 24; d.Grazing = t is > 26 and < 29; d.Flying = can || m.Parts.Any(p => p.Anim == Anim.WingA) && t is > 31 and < 35; if (d.Flying && !can) d.At.Y = MathF.Min(1, (t - 31) * .8f) * MathF.Min(1, (35 - t) * .8f) * 1.5f; return d;
    }
    public static float now, spin;
}
