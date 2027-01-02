using System.Numerics; using Kithlight.Core;
namespace Kithlight.Render;

/// <summary>
/// What the graphics card runs for the meadow. Lit as thickets and kith are. Everything is relative to the eye.
/// tests/MeadowTest compiles Body as C++ to draw pictures without a graphics card, so Body keeps to what both languages know: no double-sided swizzles on the left, OUT(t) for what a function gives back, and resources only through the small functions in Ask.
/// </summary>
static class MeadowShaders
{
    /// <summary>Rows at the start of Notes: eight for each kind of ground, then six about everything.</summary>
    public const int LookRows = 8, Common = 8 * LookRows, TilesAt = Common + 6, SpotsAt = TilesAt + MeadowField.Slots * 3, MostSpots = 128, SpotRows = 3, ListsAt = SpotsAt + MostSpots * SpotRows, MostLists = 1024, Rows = ListsAt + MostLists;
    /// <summary>The map of who walks where: so many places to a side, and how large one is.</summary>
    public const int PressSide = 160; public const float PressCell = .4f;
    /// <summary>The picture in which every plant has a spot of its own, where it remembers how bright the ground below it is.</summary>
    public const int LightW = 1024, LightH = MeadowField.Plants / LightW; /// <summary>The same for all together, at so many distances.</summary>
    public const int Means = 12;
    /// <summary>What the plants of a place have learned together: a map of the world round the eye with NearSide cells to a side, once in cells of 8 yalms and beside it in cells of 64. Places go round in it, so nothing moves when somebody walks. Its last row holds the Means.</summary>
    public const int NearSide = 64, NearW = NearSide * 2, NearH = NearSide + 1; /// <summary>After so many seconds without a look a plant, and a place, is only a third as sure of what it knew. LightComes: how fast a plant learns what it has never seen, a second.</summary>
    public const float LightLasts = 3, NearLasts = 12, LightComes = 5, FootLasts = 3;
    static string Numbers => FormattableString.Invariant($"#define COMMON {Common}\n#define TILES {TilesAt}\n#define SPOTS {SpotsAt}\n#define FIRSTFINE {MeadowField.First(1)}\n#define FIRSTTHICK {MeadowField.First(2)}\n#define FIRSTWIDE {MeadowField.First(3)}\n#define BASE {MeadowGarden.Base}\n#define FINE {MeadowGarden.Fine}\n#define THICK {MeadowGarden.Thick}\n#define WIDE {MeadowGarden.Wide}\n#define FINESLOT {MeadowField.FirstSlot(1)}\n#define THICKSLOT {MeadowField.FirstSlot(2)}\n#define WIDESLOT {MeadowField.FirstSlot(3)}\n#define PTOP {MeadowTread.Top}\n#define PSIDE {PressSide}\n#define PCELL {PressCell}\n#define MEANS {Means}\n#define NEARS {NearSide}\n#define SPECKS {MeadowField.Specks}\n#define SHRINK {MeadowField.Shrink}\n#define DENSE {MeadowField.Dense}\n#define FINEST {MeadowField.Finest}\n#define LIGHTW {LightW}\n#define LIGHTH {LightH}\n#define LIGHTCOMES {LightComes}\n#define LIGHTLASTS {LightLasts}\n#define NEARLASTS {NearLasts}\n#define FOOTLASTS {FootLasts}\n");
    const string Ask = """
    #define OUT(t) out t
    #define EARLY [earlydepthstencil]
    #define TARGET : SV_Target
    struct MeadowStand { uint X, Y, Z, W; };
    StructuredBuffer<float4> NotesB : register(t1); StructuredBuffer<MeadowStand> StandsB : register(t2); StructuredBuffer<uint> PressB : register(t3); Texture2D<float4> LightB : register(t4); Texture2D<float4> NearB : register(t5); Texture2D<float4> PictureB : register(t5); Texture2D<float4> FootB : register(t6);
    float4 Note(uint i) { return NotesB[i]; } MeadowStand Stand(uint i) { return StandsB[i]; } uint Press(uint i) { return PressB[i]; } float4 Light(uint x, uint y) { return LightB.Load(int3(x, y, 0)); } float4 Near(uint x, uint y) { return NearB.Load(int3(x, y, 0)); } float4 Foot(uint x, uint y) { return FootB.Load(int3(x, y, 0)); } float4 Picture(int2 p) { return PictureB.Load(int3(p, 0)); }
    float4 Screen(float3 p) { return mul(float4(p, 1), VP); }
    struct In { float3 P : P; float4 N : N; float4 C : C; float4 U : U; float4 W : W; float4 D : D; float4 R : R; uint A : A; };
    struct Mid { float4 Pos : SV_Position; centroid float4 P : P; centroid float3 N : N; centroid float3 C : C; centroid float4 U : U; nointerpolation float4 R : R; };
    """;
    public static string Plant => Numbers + Ask + Body + Look; public static string Learn => Numbers + Ask + Body + Learning + See + Dots;
    public static string Shared => Numbers; public const string Body = """
    float Rnd(float n) { return frac(sin(n * 91.345 + 12.7) * 4758.5453); }
    // The clock starts again after an hour: every speed has to fit into that a whole number of times.
    float Beat(float speed) { return round(speed * 572.957795) / 572.957795; }
    // The same wind as in ThicketShaders, so that a gust runs on from the meadow into a thicket.
    float Gust(float2 w)
    {
        float t = FogD.z, a = w.x * .82 + w.y * .57, b = w.y * .82 - w.x * .57; float big = .5 + .5 * sin(a * .40 - t * Beat(2.0) + 1.6 * sin(b * .19 + t * Beat(.17)) + .8 * sin(a * .09 - t * Beat(.37))), small = .5 + .5 * sin(a * 1.25 - t * Beat(4.9) + 1.4 * sin(b * .62 - t * Beat(.5)));
        float swell = .62 + .38 * sin(t * Beat(.21) + a * .012 + sin(t * Beat(.083) + b * .02)); return saturate((big * big * (.70 + .40 * small) + .14 * small) * swell);
    }
    // MeadowField.Keep, WideKeep and Level say the same.
    float Keep(float px) { return min(3.6, pow(px / DENSE, Note(uint(COMMON) + 4u).x)); }
    float WideKeep(float px) { float a = px / Note(uint(COMMON) + 4u).y; return min(1.35, a * a); }
    // How much of a plant is there, 0 to 1, by its rank among the share that is left. Spread over so many ranks that it takes many steps of a walker for one plant to come or go.
    float Grows(float keep, float rank) { return saturate((keep * SHRINK - rank) / (keep * .66)); }
    // From where the meadow is looked at, as far as its detail goes: MeadowField.Away says the same. Not the eye, which swings about as the camera turns, but the place of whoever it turns round.
    float3 From(float3 at) { return at - Note(6u).xyz; }
    float Away(float3 at) { float3 q = From(at); q.y = q.y * Note(14u).x; return max(min(length(q) - Note(6u).w, length(at)), .1); } // right before the eye by the eye, or its blades would be as coarse as round the player
    float Level(float px) { return clamp(log2(FINEST / px) * .74, 0, 3.99); }

    struct Plant { float3 At; float2 World; float High, Yaw, Dry, Rank, Room, Seed; float2 Tilt; float3 Tint; float Up, Most; uint SpotAt, SpotN, Id; };
    float Byte(uint v, uint at) { return float((v >> at) & 255u) / 255.0; }
    float Sbyte(uint v, uint at) { int q = int((v >> at) & 255u); return float(q > 127 ? q - 256 : q) / 127.0; }
    Plant Read(uint id)
    {
        Plant o; MeadowStand s = Stand(id); uint slot = id < uint(FIRSTFINE) ? id / uint(BASE) : id < uint(FIRSTTHICK) ? uint(FINESLOT) + (id - uint(FIRSTFINE)) / uint(FINE) : id < uint(FIRSTWIDE) ? uint(THICKSLOT) + (id - uint(FIRSTTHICK)) / uint(THICK) : uint(WIDESLOT) + (id - uint(FIRSTWIDE)) / uint(WIDE); float4 a = Note(uint(TILES) + slot * 3u), b = Note(uint(TILES) + slot * 3u + 1u), c = Note(uint(TILES) + slot * 3u + 2u);
        float unit = id < uint(FIRSTWIDE) ? 2048.0 : 512.0, x = float(s.X & 65535u) / unit, z = float(s.X >> 16) / unit; o.At = float3(a.x + x, a.y + float(s.Y & 65535u) / 65535.0 * a.w, a.z + z); o.World = float2(b.x + x, b.y + z); o.High = Byte(s.Y, 16u); o.Yaw = Byte(s.Y, 24u) * 6.28318; o.Tint = float3(Byte(s.Z, 0u), Byte(s.Z, 8u), Byte(s.Z, 16u)); o.Dry = Byte(s.Z, 24u) * 2 - 1;
        o.Tilt = float2(Sbyte(s.W, 0u), Sbyte(s.W, 8u)) * 2; o.Rank = float((s.W >> 16) & 4095u) / 4095.0 + (id >= uint(FIRSTTHICK) && id < uint(FIRSTWIDE) ? 1.0 : 0.0); o.Room = float(s.W >> 28) / 15.0; o.Up = b.z; o.Most = b.w; o.SpotAt = uint(c.x); o.SpotN = uint(c.y); o.Id = id; o.Seed = Rnd(x * 1.7 + z * 3.1 + .11); return o;
    }

    // Light on something that faces n, as a share of what open level ground gets. The same for the ground (Learn) and for what grows there.
    float3 Lit(float3 n) { return Amb.rgb * (.68 + .24 * n.y) + SunC.rgb * .62 * saturate(dot(n, Sun.xyz) * .55 + .45); }
    // Which of the means speaks for a distance: they lie closer together near the eye.
    float Ring(float far) { return clamp(log2(max(far, 1)) * 1.1 - 1.5, 0, float(MEANS) - 1); }
    // How high a root hangs over the land the scene shows there: 0 where it stands, very high where there is no land behind it at all. Below 0 where nobody can tell, because something is in front of it or it is outside the picture.
    float Above(float3 root, float slack)
    {
        float4 r = Screen(root), l = Screen(root - float3(0, slack, 0)); if (Lin.z == 0 || r.w < .2) return -1; float2 s = r.xy / r.w; float2 t = (s * float2(.5, -.5) + .5) * Scene.xy; if (max(abs(s.x), abs(s.y)) >= .995) return s.y >= .995 && abs(s.x) < .995 && Inv(int2(int(t.x), 0)) * (r.w * 1.5 + 30) < 1 ? 1000.0 : -1.0; float up = -1e6, near = .985 / r.w; bool below = l.w > .2 && Inv(int2(int(t.x), int((.5 - l.y / l.w * .5) * Scene.y))) > near; /* there is land, but lower */
        for (int i = 0; i < 2; i++) { int2 q = int2(int(t.x), int(t.y) + i * 2); float at = Inv(q); if (at > near) return at * r.w > 1.03 ? -1.0 : 0.0; if (at * (r.w * 1.5 + 30) < 1) continue; float2 e = (float2(float(q.x), float(q.y)) + .5) / Scene.xy * float2(2, -2) + float2(-1, 1); up = max(up, ((Ray0.xyz + RayX.xyz * e.x + RayY.xyz * e.y) / at + RayO.xyz).y); }
        return below ? min(max(0, root.y - up), slack * .7) : max(0, root.y - up);
    }
    // What the scene says about the ground a plant stands on, x: for tufts and herbs 1 when something stands here to grow from and 0 when the land behind the root is lower, and just below it as well, so that the plant would hang in the air; for the clumps far off how far down the land lies there, in thirds of what they can follow. y: 0 when nobody can tell in this frame.
    // Every plant remembers it (Foot), like its light. Asked anew for each picture it would change with every step: whatever is only seen in some frames would make plants rise and sink.
    float Slack(float far, bool clump) { return clump ? .8 + far * .002 : .35 + far * .004; }
    float2 Stands(Plant p)
    {
        float far = length(p.At); bool clump = p.Id >= uint(FIRSTWIDE); float slack = Slack(far, clump), off = Above(p.At, slack); if (off < 0) return float2(0, 0); return float2(clump ? saturate(off / (slack * 3)) : 1 - smoothstep(slack, .30 + slack * 2, off), 1);
    }
    // Whether this whole plant stands behind something, so that no corner of it has to be worked out further. It asks a little round the plant, or the tips would vanish while they can still be seen.
    bool Hidden(float3 root, float high, float wide)
    {
        if (Lin.z == 0) return false; float4 a = Screen(root), b = Screen(root + float3(0, high, 0)); if (a.w < 3 || b.w < 3) return false; float2 p = (a.xy / a.w * float2(.5, -.5) + .5) * Scene.xy, q = (b.xy / b.w * float2(.5, -.5) + .5) * Scene.xy; float side = wide * FogD.w / a.w * Scene.x * Size.z, near = 1 / (a.w - .6 - wide - a.w * .01);
        return Inv(int2(int(p.x - side), int(p.y))) > near && Inv(int2(int(p.x + side), int(p.y))) > near && Inv(int2(int(q.x - side), int(q.y - 1))) > near && Inv(int2(int(q.x + side), int(q.y - 1))) > near && Inv(int2(int(p.x), int(p.y))) > near && Inv(int2(int(q.x), int(q.y - 1))) > near;
    }
    // How deep inside a thicket, how far its growth has come up there, and whether its own plants stand here: Thicket.Deep, Growth and Drift say the same. d: from its middle. e: its two turns.
    float Deep_(float2 d, float r, float2 e) { float a = atan2(d.y, d.x); return r * (.85 + .09 * sin(a * 3 + e.x) + .06 * sin(a * 5 + e.y)) - length(d) + .8 * sin(d.x * .83 + e.x) * sin(d.y * .71 + e.y) + .45 * sin(d.x * 1.9 - d.y * 1.3 + e.x + e.y); }
    float Drift_(float2 d, float2 e) { return smoothstep(-.12, .42, sin(d.x * 1.15 + e.x + 1.5 * sin(d.y * .47 + e.y)) * sin(d.y * 1.02 + e.y * 1.7 + 1.2 * sin(d.x * .55 + e.x * .6))); }
    // What is there besides the meadow. thin: 1 as ever, 0 no room. wild: 0 as ever, 1 in a thicket, where the meadow grows tall; part: how much lower it stays among the plants of that kind. low: 1 upright, less where there is a battle. away: which way it leans then.
    void Around_(Plant p, OUT(float) thin, OUT(float) low, OUT(float2) away, OUT(float2) wild)
    {
        thin = 1; low = 1; away = float2(0, 0); wild = float2(0, 0); for (uint i = 0u; i < p.SpotN; i++)
        {
            uint k = uint(SPOTS) + uint(Note(p.SpotAt + i).x) * 3u; float4 a = Note(k), b = Note(k + 1u), c = Note(k + 2u); float2 d = p.At.xz - a.xy; float r = length(d), level = saturate(2.5 - abs(p.At.y - c.w) * .4);
            if (b.z > 0) { if (c.z > .5) { float edge = a.z + .7; thin = min(thin, 1 - b.z * level * (1 - smoothstep(-.45, a.w * .7, r - edge + (Rnd(p.Seed * 3.3) - .5) * .5))); } else { float2 e = float2(b.x, b.y); float g = smoothstep(-1.9, 1.8, Deep_(d, a.z, e)) * b.z * level; if (g > wild.x) wild = float2(g, a.w * Drift_(d, e) * smoothstep(.2, .9, g)); } }
            if (b.w < 1) { float k2 = (1 - smoothstep(a.z + (c.z < .5 ? .5 : 0.0), a.z + (c.z < .5 ? 5.0 : 4.0), r)) * level, h = lerp(1, b.w, k2); if (h < low) { low = h; float2 o = p.At.xz - c.xy; away = o / max(length(o), .8) * (1 - h); } }
        }
    }
    float4 Pressed(uint v) { return float4(Sbyte(v, 0u), Sbyte(v, 8u), Byte(v, 16u), Byte(v, 24u)); }
    // Who stands there: xy which way the grass is pushed, z how flat it lies, w how much lower than a yalm it has to be.
    float4 Trodden(float2 at)
    {
        float4 m = Note(uint(COMMON)); if (m.w < .5) return float4(0, 0, 0, 0); float2 g = at / PCELL + m.xy; if (min(g.x, g.y) < 1 || max(g.x, g.y) > float(PSIDE) - 2) return float4(0, 0, 0, 0); float2 f = frac(g); uint x = uint(g.x), y = uint(g.y), i = y * uint(PSIDE) + x, a = Press(i), b = Press(i + 1u), c = Press(i + uint(PSIDE)), d = Press(i + uint(PSIDE) + 1u); if ((a | b | c | d) == 0u) return float4(0, 0, 0, 0);
        float4 p = (Pressed(a) * (1 - f.x) + Pressed(b) * f.x) * (1 - f.y), q = (Pressed(c) * (1 - f.x) + Pressed(d) * f.x) * f.y; return (p + q) * (1 - smoothstep(float(PSIDE) * PCELL * .38, float(PSIDE) * PCELL * .47, max(abs(at.x), abs(at.y)))); /* it ends softly, or plants would jump where the map does */
    }
    // Bends without stretching: what is high swings far and comes down.
    float3 Bent(float3 p, float2 l) { float a = length(l); if (a < 1e-4) return p; float h = p.y, b = min(a, 1.35); return float3(p.x + l.x / a * h * sin(b), h * cos(b), p.z + l.y / a * h * sin(b)); }

    // The colours of a plant: MeadowStyle says how they come about.
    float3 Ground_(float3 tint) { float v = max(max(tint.r, tint.g), max(tint.b, .002)); return tint * (clamp(v, Note(uint(COMMON) + 1u).x, Note(uint(COMMON) + 1u).y) / v); }
    float3 Colour(float3 tint, float4 own, float4 foot, float4 mid, float4 tip, float along, float mat, float straw)
    {
        float3 b = Ground_(lerp(tint, own.rgb, own.a)); float grey = dot(b, float3(.30, .59, .11)); b = lerp(float3(grey, grey, grey), b, foot.a); if (mat == 1) { float3 d = Note(uint(COMMON) + 2u).rgb * grey; b = lerp(b, d * min(1, .50 / max(d.r, .01)), straw); }
        return b * (along < .5 ? lerp(foot.rgb, mid.rgb, along * 2) : lerp(mid.rgb, tip.rgb, along * 2 - 1));
    }
    """;

    /// <summary>The plants themselves.</summary>
    public const string Look = """
    // What the ground round there has shown so far, whoever looked at it: first of all from the cells close by, then from wider ones, and where nobody has ever looked, what is usual at that distance, with the zone's own fog in it.
    float4 Cells(float2 g, uint at) { float2 f = frac(g); int x = int(floor(g.x)), y = int(floor(g.y)); uint m = uint(NEARS) - 1u, a = uint(x) & m, b = uint(x + 1) & m, c = uint(y) & m, d = uint(y + 1) & m; return (Near(at + a, c) * (1 - f.x) + Near(at + b, c) * f.x) * (1 - f.y) + (Near(at + a, d) * (1 - f.x) + Near(at + b, d) * f.x) * f.y; }
    float3 Usual(float2 world, float3 at)
    {
        float far = length(at), b = Ring(far); float4 sum = float4(1, 1, 1, 1) * .0000001; for (uint i = 0u; i < uint(MEANS); i++) { float4 m = Near(i, uint(NEARS)); if (m.a < .00002) continue; float w = pow(2.0, -2.5 * abs(b - float(i))) * .0001; sum = sum + float4(m.rgb / m.a * w, w); }
        sum = sum + Cells(world / 64 - .5, uint(NEARS)) * .03; if (max(abs(at.x), abs(at.z)) < 224) sum = sum + Cells(world / 8 - .5, 0u); return sum.rgb / sum.a;
    }
    // What the ground there looks like in the scene's own picture: how much brighter than we would have made it, and how bright all in all. Nothing that grows on it is darker.
    float4 Learned(Plant p, uint id, float far)
    {
        float4 seen = Light(id % uint(LIGHTW), id / uint(LIGHTW)); float3 by = seen.rgb / max(seen.a, .0001); if (seen.a < .5) by = lerp(Usual(p.World, p.At), by, seen.a * 2); /* who has never been seen starts in its neighbours' light and comes to its own over some frames */ float3 would = Fogged((p.Tint + .01) * Lit(normalize(float3(-p.Tilt.x, 1, -p.Tilt.y))), far) * by; return float4(by, dot(would, float3(.30, .59, .11)) * step(.001, p.Tint.g));
    }
    // Far off a clump stands for all the meadow on sixteen square yalms and more. It is never lower than a pixel and a half, and the further away, the more it has the colour of its ground and nothing else.
    Mid Clump(In i, Plant p, float far, float dist, float px)
    {
        Mid o = (Mid)0; float4 reach = Note(uint(COMMON) + 4u), all = Note(uint(COMMON) + 5u); float keep = WideKeep(px), g = Grows(keep, p.Rank) * p.Up * smoothstep(all.x, all.y, dist) * (1 - smoothstep(reach.w * .80, reach.w, dist)); if (g <= 0) return o; float thin, low; float2 away, wild; Around_(p, thin, low, away, wild); g *= thin; if (g <= 0) return o;
        uint k = uint(i.U.w) * 8u; float4 own = Note(k), foot = Note(k + 1u), mid = Note(k + 2u), tip = Note(k + 3u), more = Note(k + 4u); float few = rsqrt(clamp(keep, .03, 1)), one = far / FogD.w, high = max(p.High * more.x * .92 * (1 + .8 * wild.x * low), 2.1 * one) * g, wide = 5.6 * min(few, 3.4) * lerp(.75, 1, p.Room) / (1 + 1.3 * length(p.Tilt)), /* narrow on a steep slope, or it would reach out over a ridge */ slack = Slack(far, true); float4 foot1 = Foot(i.A % uint(LIGHTW), i.A / uint(LIGHTW)); if (foot1.a <= 0 && Lin.z != 0) return o; /* as long as nobody has seen its ground, as behind a ridge, it might hang in the air */ float off = foot1.r / max(foot1.a, .002) * slack * 3; g *= 1 - smoothstep(slack * 1.5, slack * 3, off); if (g <= 0) return o; if (Hidden(p.At, high * 1.15, wide * .75)) return o;
        float s, c; sincos(p.Yaw, s, c); float2 a = (i.R.xy + i.W.xz) * wide + i.P.xz * high; a = float2(a.x * c - a.y * s, a.x * s + a.y * c); float gust = Gust(p.World), y = i.P.y * high * g; if (i.U.y <= 0) y = y - .3 - far * .0012; a = a + float2(.82, .57) * (gust * .35 * max(i.P.y, 0) * high); float3 v = p.At + float3(a.x, y - min(off, slack) + dot(a, p.Tilt), a.y);
        o.Pos = Screen(v); o.P = float4(v, o.Pos.w); o.Pos.z = .05; float away1 = smoothstep(all.y, reach.w * .8, dist), along = i.U.y; o.N = normalize(float3(-p.Tilt.x, 1, -p.Tilt.y)); float3 tint = p.Tint.g > .001 ? p.Tint : own.rgb, b = Colour(tint, own, foot, mid, tip, along, 0, 0) * (1 + Note(uint(COMMON) + 2u).w * p.Dry); b = lerp(b, tint * lerp(.97, lerp(1.20, 1.05, away1), along), lerp(.80, .97, away1)); o.C = min(b, float3(more.w, more.w, more.w));
        o.U = float4(along * (1 - away1), 1, gust * (1 - away1) * .6, 0); o.R = Learned(p, i.A, far); return o;
    }
    Mid VS(In i)
    {
        Mid o = (Mid)0; Plant p = Read(i.A); float far = length(p.At), dist = Away(p.At), px = FogD.w * Note(uint(COMMON)).z / dist, shape = i.R.w, tuft = shape < 8 ? 1.0 : 0.0, stalk = shape >= 24 ? 1.0 : 0.0; if (shape >= 32) return Clump(i, p, far, dist, px);
        // Is this the level of detail this plant has right now? If not, another call draws it. By the time it changes over, both look alike.
        float lv = clamp(Level(px) + (p.Seed - .5) * .16, 0, 3.99), turn; if (tuft < .5) { lv = lv / 1.5; if ((lv < 1 ? 0.0 : 1.0) != i.W.w) return o; turn = i.W.w > .5 ? 0.0 : smoothstep(.55, 1, lv); } else { if (floor(lv) != i.W.w) return o; turn = lv >= 3 ? 0.0 : smoothstep(.35, 1, frac(lv)); }
        // Whoever is next to be thinned out is already smaller than the rest (g) and then gets thinner and thinner (lean), so nobody vanishes. Nothing grows into the camera, and the last stretch sinks into the land.
        float4 all = Note(uint(COMMON) + 1u); float keep = min(Keep(px), p.Most), there = Grows(keep, p.Rank), lean = saturate(there * 1.6), g = lerp(.4, 1, there) * p.Up * smoothstep(.6, 1.9, far) * (1 - smoothstep(all.z * .74, all.z, dist)); if (tuft < .5) g *= smoothstep(SPECKS, SPECKS * 1.8, px); if (g * lean <= 0) return o;
        float thin, low; float2 away, wild; Around_(p, thin, low, away, wild); g *= saturate(thin * 1.4 - frac(p.Rank) * .4); if (g <= 0) return o;
        uint k = uint(i.U.w) * 8u; float4 own = Note(k), foot = Note(k + 1u), mid = Note(k + 2u), tip = Note(k + 3u), more = Note(k + 4u); float high = (tuft > .5 ? p.High * more.x * lerp(.86, 1, smoothstep(6, 60, px)) : stalk > .5 ? p.High * more.x * 1.4 : p.High * 2) * g; if (wild.x > 0 && tuft > .5) high = lerp(high, lerp(Note(7u + 16u).x, Note(7u + 16u).y, p.High) * min(1, more.x * Note(7u + 16u).z / 1.6) * (1 - wild.y) * lerp(.45, 1, saturate(p.Room * 1.5)) * g, wild.x * (1 - .8 * (1 - low))); /* a thicket is the same grass, grown tall */ float4 trod = Trodden(p.At.xz); if (trod.w > .01) { float top1 = PTOP * (tuft > .5 ? .86 : stalk > .5 ? .9 : 1.4); high = min(high, max(.05, 1 - trod.w) * top1 + max(0, high - top1) * (1 - smoothstep(0, .25, trod.w))); } // round a small kith it is low. A herb is made in its real size
        float few = rsqrt(clamp(keep * .5, .008, 1)); if (Hidden(p.At, high * (tuft > .5 ? 1.25 : 1.05), .25 * min(few, 5) + .8 * high)) return o; float4 foot1 = Foot(i.A % uint(LIGHTW), i.A / uint(LIGHTW)); g = foot1.a > 0 ? saturate(foot1.r / foot1.a) : 1.0; if (g < .999) { high *= g; if (high < .01) return o; }
        float mat = floor(i.U.z), var = i.U.z - mat, along = lerp(i.U.y, i.R.z, turn), s, c; sincos(p.Yaw, s, c); float leaf = Rnd(p.Seed * 17 + var * 31), t = FogD.z;
        // The fewer there are, the wider apart their blades stand and the broader they are. Nothing is thinner than a pixel: it gives up its contrast instead.
        float3 q = (i.P + i.D.xyz * turn) * high; float2 root = i.R.xy * (tuft > .5 ? lerp(1, min(few, 5), p.Room) * lerp(.8, 1, g) : 1.0); float3 hub = From(p.At); float over = max(length(hub), .1), top = saturate(-hub.y / over); top = top * top * smoothstep(4, 16, over) * (1.9 + 2.2 * saturate(.85 / max(high, .1) - 1)); /* seen from above it spreads, low plants the most, so that no soil shows */ float w0 = length(i.W.xyz), w1 = w0 * (1 + top * tuft) * lerp(1, i.D.w, turn) * (mat == 2 ? .01 * min(1.8, few) : more.y * (1 + .4 * wild.x) * (tuft > .5 ? pow(few, 1.15) * (1.9 - .9 * low) : min(2.2, few))) * lerp(.55, 1, saturate(g * 1.5)) * lean, thin1 = 1, least = .68 * far / FogD.w * saturate(lean * 4) * lerp(1, saturate(i.D.w * 4), turn);
        if (w0 > 1e-6 && w1 < least) { thin1 = w1 / least; w1 = least; } float3 w = w0 > 1e-6 ? i.W.xyz / w0 * w1 : float3(0, 0, 0);
        float2 r2 = float2(root.x * c - root.y * s, root.x * s + root.y * c); float3 v = float3(q.x * c - q.z * s, q.y, q.x * s + q.z * c), n = float3(i.N.x * c - i.N.z * s, i.N.y, i.N.x * s + i.N.z * c); w = float3(w.x * c - w.z * s, w.y, w.x * s + w.z * c);
        // A blade seen edge on turns a little towards the eye, or it would come and go.
        if (w0 > 1e-6 && mat < 2) { float2 e = p.At.xz / max(length(p.At.xz), .01), across = float2(-e.y, e.x); float on = dot(w.xz, across); float2 m = across * ((on < 0 ? -1.0 : 1.0) * w1 * .70 * saturate(1 - abs(on) / max(w1, 1e-6))); w = w + float3(m.x, 0, m.y); }
        // Wind: whole fronts run over the land, each plant and each blade a little in its own way. Then whoever walks there, and a battle.
        float gust = Gust(p.World), stiff = more.z * (.75 + .5 * leaf); float a0 = .04 + .52 * gust + .035 * sin(t * Beat(3.1) + p.Seed * 40), b0 = .05 * sin(t * Beat(1.7) + p.Seed * 23); float2 l = float2(.82 * a0 - .57 * b0, .57 * a0 + .82 * b0) * stiff; l = l * (1 - .5 * (1 - low)) + away * .9;  l = l * (1 - .8 * trod.z) + trod.xy * 1.25;
        if (tuft > .5) l = l + (float2(Rnd(p.Seed * 7 + var * 13), Rnd(p.Seed * 5 + var * 23 + 3)) - .5) * .34; float flit = sin(t * Beat(6 + 5 * leaf) + p.Seed * 50 + var * 30) * along * along * (.004 + .018 * gust) * more.z * smoothstep(8, 45, px); v = v + w + float3(-.57 * flit, 0, .82 * flit); v = Bent(v, l); v.y *= (1 - .78 * trod.z) * (low * (1.25 - .25 * low)); if (mat == 1) v.y *= .96;
        v = v + float3(r2.x, dot(r2 + v.xz * .85, p.Tilt), r2.y); if (i.U.y <= .0001) v.y -= .03 + .05 * saturate(length(p.Tilt)); v = v + p.At; o.Pos = Screen(v); o.P = float4(v, o.Pos.w); o.Pos.z = .05; // our own depth, as kith have it
        // Most of the direction is the ground's and the bow of the wind: light belongs to the field and not to the blade.
        float3 land = normalize(float3(-p.Tilt.x, 1, -p.Tilt.y)); float4 light = Note(uint(COMMON) + 3u); float calm = thin1 * smoothstep(8, 90, px); o.N = lerp(normalize(land + float3(l.x, 0, l.y) * .45), n, light.z * (tuft > .5 ? calm : .8));
        float3 b; if (mat == 2) { b = i.C.rgb; if (i.U.w > 6.5) b = min(Ground_(p.Tint) * (i.C.r * 3.05), float3(.72, .72, .72)); b = lerp(Colour(p.Tint, own, foot, mid, tip, .7, 0, 0), b, saturate(px / 45)); }
        else { b = Colour(p.Tint, own, foot, mid, tip, along, mat == 5 ? 1.0 : mat, mat == 5 ? .72 : saturate(p.Dry * 2.2 - .5 + Note(k + 5u).x * 3.6)); float tone = 1 + (Note(uint(COMMON) + 2u).w * p.Dry + tip.a * (leaf * 2 - 1) * calm); float hue = p.Dry * mid.a; b = b * float3(1 + hue * .5, 1, 1 - hue * .8) * tone * (mat >= 3 ? i.C.r * 2 : 1); }
        float cap = more.w, melt = tuft * (1 - smoothstep(6, 60, px)); b = min(b, float3(cap, cap, cap)); if (mat != 2) b = lerp(b, p.Tint * lerp(.96, 1.33, along), .74 * melt * step(.001, p.Tint.g)); float sole = saturate((Note(uint(COMMON) + 1u).w - along) / Note(uint(COMMON) + 1u).w); if (mat != 2) b = lerp(b, p.Tint, sole * step(.001, p.Tint.g));
        // Little light comes down among the stems. Where the blade leaves the soil it is as bright as that, or there would be a dark line round every plant.
        float deep = lerp(light.w, lerp(light.w, Note(uint(COMMON) + 3u).x, .9), p.Room) * lerp(1, .84, trod.z), up = smoothstep(.0, .66, along); deep = lerp(lerp(deep, 1, .45 * (1 - low)), 1, .70 * melt); o.C = b; /* high patches catch the light, low ones lie between them */ float stand = tuft > .5 ? lerp(1, lerp(.76, 1.14, smoothstep(.40, 1, p.High)), up * (1 - melt)) : 1.06; o.U = float4(along, lerp(lerp(deep, 1, sole * .55 * (1 - p.Room * .8)), 1, up) * stand, gust * thin1 * smoothstep(2, 12, px), i.U.x * calm);
        o.R = Learned(p, i.A, far); return o;
    }
    // Asks only the four texels around: there are many more leaves than kith.
    float Clear(float2 px, float w) { if (Lin.z == 0) return 1; float near = 1 / max(w - .02 - .0015 * w, .01); float4 k; float2 f; float4 s = Around(px, k, f); float a = dot(k, float4(s.x < near ? 1.0 : 0.0, s.y < near ? 1.0 : 0.0, s.z < near ? 1.0 : 0.0, s.w < near ? 1.0 : 0.0)); return a > .999 ? 1.0 : a < .001 ? 0.0 : a; }
    EARLY float4 PS(Mid i) TARGET
    {
        float seen = Clear(i.Pos.xy, i.P.w); if (seen <= 0) discard;
        float4 light = Note(uint(COMMON) + 3u), straw = Note(uint(COMMON) + 2u); float3 d = normalize(i.P.xyz), N = normalize(i.N); float along = i.U.x; float3 b = i.C * (1 + .10 * i.U.w * i.U.w - .03);
        // Against the sun light comes through the leaves, most of all towards their tips. A gust bows the grass and shows the sky in it.
        float against = pow(saturate(dot(d, Sun.xyz) * .5 + .5), 2.5) * (.1 + .9 * along); float3 c = b * Lit(N) * i.U.y; c = c * (1 + light.y * Note(7u).rgb * against) * (1 + Note(15u).x * i.U.z * (.3 + .7 * along));
        float most = max(c.r, max(c.g, c.b)), least = Note(15u).y * Amb.w * Amb.w; c = c * max(1, least / max(most, .004)); c = Fogged(c, i.P.w) * i.R.rgb;
        // In the dark a meadow is as dark as its ground: its foot is not black, and its tips only a little brighter than that. By day the depths may be deep.
        float floor1 = max(i.R.a, .022) * lerp(lerp(.90, .56, smoothstep(.05, .24, i.R.a)), lerp(1.12, 1.30, smoothstep(.05, .24, i.R.a)) * lerp(1, .78, smoothstep(50, 300, i.P.w)), along); c = c * lerp(.84, 1, smoothstep(.06, .22, i.R.a)); float grey = dot(c, float3(.30, .59, .11)); c = saturate(c * max(1, floor1 / max(grey, .002))); return float4(c * seen, seen);
    }
    """;

    /// <summary>
    /// Every plant looks at the ground FFXIV drew round its root and remembers how bright it is against what we would have made of it: the zone's exposure, the shade of a tree, wet soil. One pixel for each plant: colour times how well it is known, and how well (alpha). What is new only fills up what is missing to 1 (blend state `under`), and all of it fades with time (`fade`, ALL).
    /// So a plant that comes into view has its right brightness in that very frame, one that was hidden starts with its neighbours' and has its own after a fifth of a second, one that stays in view follows so slowly that neither somebody walking by nor moving grass shows, and one out of view remembers for half a minute.
    /// With MEAN one plant in so many tells the map of cells, for plants whose own ground cannot be seen.
    /// </summary>
    public const string Learning = """
    float3 Plain(float3 c) { c = clamp(Lin.w == 0 ? c : c * Lin.w, 0, 4); return Lin.w == 0 ? c : c <= .0031308 ? c * 12.92 : 1.055 * pow(max(c, .0001), 1 / 2.4) - .055; }
    """;
    public const string See = """

    float4 Seen_(Plant p)
    {
        if (Lin.z == 0) return float4(0, 0, 0, 0); float far = length(p.At), reach = .30 + far * .004, sure = 0; float3 sum = float3(0, 0, 0);
        for (int i = 0; i < 5; i++)
        {
            float a = float(i) * 1.5708 + p.Yaw; float2 o = i == 4 ? float2(0, 0) : float2(cos(a), sin(a)) * reach; float3 at = p.At + float3(o.x, dot(o, p.Tilt), o.y); float4 r = Screen(at); if (r.w < .3) continue; float2 s = r.xy / r.w; if (max(abs(s.x), abs(s.y)) >= .998) continue; float2 uv = s * float2(.5, -.5) + .5; int2 q = int2(int(uv.x * Scene.x), int(uv.y * Scene.y)); float w = 1 / Inv(q);
            float slack = .22 + .006 * far + min(1.6 * far * far / (FogD.w * Scene.y * Size.w * max(.4, -p.At.y)), .05 * far), k = saturate(2 - 2 * abs(w - r.w) / slack); if (k <= 0) continue; sum = sum + Plain(Picture(int2(int(uv.x * Size.x), int(uv.y * Size.y))).rgb) * k; sure = sure + k;
        }
        if (sure < .2) return float4(0, 0, 0, 0); float3 tint = p.Tint.g > .001 ? p.Tint : Ground_(Note(8u).rgb); float3 would = Fogged((tint + .01) * Lit(normalize(float3(-p.Tilt.x, 1, -p.Tilt.y))), far); return float4(clamp(sum / sure / (would + .004), .15, 8), saturate(sure * .6));
    }
    // How much of what it sees a plant takes in at once. All of it where plants come into the picture, along its rim: spread over some frames a whole patch would be seen to change. Further in it was hidden and its tips may have been in view: there it changes over ten frames or so.
    float Soon(Plant p, float comes) { float4 r = Screen(p.At); float rim = max(abs(r.x), abs(r.y)) / max(r.w, .01); return lerp(comes, 1, smoothstep(.55, .75, rim)); }
    // Where in the map of cells a plant tells what it has seen (x, y), and how much that counts (z). what: 0 the cells close by, 1 the wide ones, 2 the means.
    float4 Cell(Plant p, uint what)
    {
        int m = NEARS - 1; if (what == 2u) return float4(floor(Ring(length(p.At)) + .5), float(NEARS), .003, 0); if (what == 1u || max(abs(p.At.x), abs(p.At.z)) > 232) return float4(float(int(floor(p.World.x / 64)) & m) + float(NEARS), float(int(floor(p.World.y / 64)) & m), .01, 0); return float4(float(int(floor(p.World.x / 8)) & m), float(int(floor(p.World.y / 8)) & m), .03, 0);
    }
    """;
    const string Dots = """

    struct Dot { float4 Pos : SV_Position; nointerpolation float4 C : C; nointerpolation float4 D : D; }; struct Two { float4 A : SV_Target0; float4 B : SV_Target1; };
    Dot Put(float x, float y, float w, float h, float4 c, float4 d) { Dot o; o.Pos = float4((x + .5) / w * 2 - 1, 1 - (y + .5) / h * 2, .5, 1); o.C = c; o.D = d; return o; }
    #ifdef ALL
    Dot VS(uint v : SV_VertexID) { Dot o; o.Pos = float4(v == 1u ? 3 : -1, v == 2u ? 3 : -1, .5, 1); o.C = o.D = float4(0, 0, 0, 0); return o; }
    #else
    Dot VS(uint a : A, uint v : SV_VertexID)
    {
        Plant p = Read(a); float4 s = Seen_(p);
    #ifdef MEAN
        float2 t = float2(0, 0);
    #else
        float2 t = Stands(p);
    #endif
        if (s.a + t.y <= 0) { Dot o = (Dot)0; o.Pos = float4(2, 2, 2, 1); return o; }
    #ifdef MEAN
        float4 to = Cell(p, v % 3u); return Put(to.x, to.y, float(NEARS) * 2, float(NEARS) + 1, float4(s.rgb * s.a, s.a) * to.z, float4(0, 0, 0, 0));
    #else
        return Put(float(a % uint(LIGHTW)), float(a / uint(LIGHTW)), float(LIGHTW), float(LIGHTH), float4(s.rgb * s.a, s.a) * Soon(p, Note(7u).w), float4(t.x * t.y, 0, 0, t.y));
    #endif
    }
    #endif
    #ifdef ONE
    float4 PS(Dot i) : SV_Target { return i.C; }
    #else
    Two PS(Dot i) { Two o; o.A = i.C; o.B = i.D; return o; }
    #endif
    """;

    /// <summary>The numbers of MeadowStyle, as the shader reads them.</summary>
    public static void Looks(Span<Vector4> to, Vector4 press, in MeadowReach how, Vector4 from, float flat, float learn)
    {
        for (int k = 0; k < 8; k++) { ref var l = ref MeadowStyle.Of[k]; var r = to.Slice(k * LookRows, LookRows); r[0] = new(l.Own, l.Mix); r[1] = new(l.Foot, l.Sat); r[2] = new(l.Mid, MeadowStyle.Hue); r[3] = new(l.Tip, MeadowStyle.BladeTone); r[4] = new(l.High, l.Width, l.Stiff, l.Cap); r[5] = new(l.Dead, 0, 0, 0); r[6] = r[7] = default; }
        to[6] = from; to[14] = new(flat, 0, 0, 0); to[7] = new(MeadowStyle.ThroughColour, learn); to[15] = new(MeadowStyle.Sheen, MeadowStyle.Blackest, 0, 0); to[23] = new(MeadowStyle.WildLow, MeadowStyle.WildHigh, MeadowStyle.WildMost, 0); to[Common] = new(press.X, press.Y, how.Fine, press.W); to[Common + 4] = new(how.Thins, how.Spread, how.Far, how.Horizon); to[Common + 5] = new(how.Far * .62f, how.Far * .92f, 0, 0); to[Common + 1] = new(MeadowStyle.Darkest, MeadowStyle.Palest, how.Far, MeadowStyle.Root); to[Common + 2] = new(MeadowStyle.Straw, MeadowStyle.ClumpTone); to[Common + 3] = new(MeadowStyle.Deep, MeadowStyle.Through, MeadowStyle.Single, MeadowStyle.Open);
    }
    /// <summary>A spot, as the shader reads it.</summary>
    public static void Spot(Span<Vector4> to, in MeadowSpot s) { to[0] = new(s.At.X, s.At.Z, s.R, s.Round ? .5f : s.Part); to[1] = new(s.EdgeA, s.EdgeB, s.Round ? s.Thin : s.Wild, s.Height); to[2] = new(s.From.X, s.From.Z, s.Round ? 1 : 0, s.At.Y); }
}
