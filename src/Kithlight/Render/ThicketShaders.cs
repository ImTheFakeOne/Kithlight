namespace Kithlight.Render;

/// <summary>What the graphics card runs for thickets. Lit like kith are, so both stand in the same air. Everything is relative to the eye.</summary>
static class ThicketShaders
{
    const string Shared = """
    struct Clump
    {
        float3 At; float Alpha; float3 StirAt; float Stir; uint WalkAt, WalkN; float Sway, Fine;
        float4 Halo; float HaloY, HaloK, Rise, Drift; float4 Spore; float SporeA, SporeChance, SporeAdds, Phase;
        float4 Rect; float3 Soil; float SoilA; float3 Mean; float Dense; float2 World; float Far, Tall; float R, EdgeA, EdgeB, Side; float3 Dry; float Rime; float3 From; float Height; float Instead, Grow, Stretch, Body;
    };
    struct Foot { float3 At; float R, Push, Dark, Press, Small; };
    StructuredBuffer<Clump> Clumps : register(t1);
    float Rnd(float n) { return frac(sin(n * 91.345 + 12.7) * 4758.5453); }
    // The clock starts again after an hour: every speed has to fit into that a whole number of times. KithRenderer.Beat does the same.
    float Beat(float speed) { return round(speed * 572.957795) / 572.957795; }
    float Dark() { return 1 - saturate((Amb.w - .58) / .42); }
    float Grain(float2 c) { int2 i = int2(c); uint n = (uint)(i.x * 374761393 + i.y * 668265263); n = (n ^ n >> 13) * 1274126177u; return ((n ^ n >> 16) & 0xFFFF) / 65535.0; }
    float Lump(float2 p) { float2 i = floor(p), f = p - i; f = f * f * (3 - 2 * f); return lerp(lerp(Grain(i), Grain(i + float2(1, 0)), f.x), lerp(Grain(i + float2(0, 1)), Grain(i + 1), f.x), f.y); }
    // Gusts run over the land in long uneven fronts, some five yalms a second, with smaller ones riding on them. 0 is calm, 1 the strongest.
    static const float2 Wind = float2(.82, .57);
    float Gust(float2 w)
    {
        float t = FogD.z, a = dot(w, Wind), b = dot(w, float2(-Wind.y, Wind.x)); float big = .5 + .5 * sin(a * .40 - t * Beat(2.0) + 1.6 * sin(b * .19 + t * Beat(.17)) + .8 * sin(a * .09 - t * Beat(.37))), small = .5 + .5 * sin(a * 1.25 - t * Beat(4.9) + 1.4 * sin(b * .62 - t * Beat(.5)));
        float swell = .62 + .38 * sin(t * Beat(.21) + a * .012 + sin(t * Beat(.083) + b * .02)); return saturate((big * big * (.70 + .40 * small) + .14 * small) * swell);
    }
    """;

    /// <summary>How a plant stands: grown out or not, leaning with the wind and away from legs.</summary>
    const string Standing = """
    StructuredBuffer<Foot> Feet : register(t2);
    // ThicketPainter.Keep and ThicketPainter.Level say the same.
    float Keep(float px) { return clamp(sqrt(saturate(px / 230)), .16, 1); }
    float Level(float px) { return clamp(log2(820 / px) * .69, 0, 3.99); }
    // 0 is not there, 1 fully grown. Whoever is next to be thinned out is already smaller than the rest, so nobody vanishes. Nothing grows into the camera, and the last stretch before Far sinks away.
    float Grown(Clump k, float3 root, float rank, out float keep, out float px)
    {
        float far = length(root); px = FogD.w * k.Fine / max(far, .1); keep = Keep(px); float here = keep * k.Dense, up = saturate((k.Alpha * 1.3 - rank) / .3), g = saturate((here * 1.16 - rank) / (here * .32)) * up * up * (3 - 2 * up);
        return g * smoothstep(.7, 1.9, far) * (1 - smoothstep(k.Far * .74, k.Far, far));
    }
    float2 Lean(Clump k, float3 at, float seed, float var, float2 tilt, out float gust, out float trodden, out float press, out float small)
    {
        float t = FogD.z; float2 xz = (k.At + at).xz; gust = Gust(k.World + at.xz); float stiff = .8 + .4 * Rnd(seed * 5.1 + 2), a = .04 + .60 * gust, side = sin(t * Beat(2.3) + seed * 6.3 + var * 4) * (.03 + .07 * gust);
        float2 l = (Wind * a + Wind.yx * float2(-1, 1) * side) * (k.Sway * stiff), push = 0; float most = 0; trodden = press = small = 0;
        float lie = 1 - k.Height; if (lie > .001) { float2 o = xz - k.From.xz; l = l * (1 - .5 * lie) + o / max(length(o), .8) * (lie * 1.2 * lerp(.25, 1, smoothstep(.35, .60, k.Sway)) * (1 - smoothstep(.45, .95, length(tilt)))); } // the whole field lies down, away from those who battle in it. What is stiff rather shrinks, and nothing hangs over an edge
        [loop] for (uint i = 0; i < k.WalkN; i++) { Foot w = Feet[k.WalkAt + i]; float2 d = xz - w.At.xz; float r = length(d), level = saturate(1.5 - abs(k.At.y + at.y - w.At.y)), p = saturate(1 - r / (w.R + .15)) * level; p *= 2 - p; push += d / max(r, .02) * (p * w.Push); most = max(most, p * w.Push); press = max(press, saturate(1.5 - r / (w.R + .10)) * level * w.Press); small = max(small, saturate(1.5 - r / (w.R + .10)) * level * w.Small); trodden = max(trodden, saturate(1.25 - r / (w.R + .30)) * level * w.Dark); }
        if (most > .001) l = l * (1 - .7 * most) + push / max(length(push), .001) * most * .36;
        float2 q = xz - k.StirAt.xz; float near = k.Stir * exp(-dot(q, q) / 3.2); if (near > .004) l += near * (.42 * float2(sin(t * Beat(17) + seed * 6), sin(t * Beat(14.3) + seed * 4 + 1)) + .22 * q / max(length(q), .1));
        return l;
    }
    // How much of its height a plant keeps in a field that lies low, besides what its leaning takes.
    float Flat(Clump k) { return k.Height * (1.25 - .25 * k.Height); }
    // Bends without stretching: what is high swings far and comes down.
    float3 Bent(float3 p, float2 l) { float a = length(l); if (a < 1e-4) return p; float h = p.y, b = min(a, 1.35) * saturate(h * 1.3 + .04); return float3(p.x + l.x / a * h * sin(b), h * cos(b), p.z + l.y / a * h * sin(b)); }
    """;

    public const string Plant = Shared + "\n" + Standing + "\n" + """
    struct In { float3 P : P; float4 N : N; float4 C : C; float4 U : U; float4 W : W; float4 D : D; float3 At : A; float4 X : X; float4 Y : Y; float4 Z : Z; float4 T : T; };
    Texture2D<float4> Air : register(t3);
    // How bright the scene is against what we would make of it, as the meadow has learned it: both stand in the same light.
    // Asked by place, from the map of cells (MeadowShaders.NearSide, 64 cells of 8 yalms and beside them 64 of 64), or thickets would grow lighter and darker as somebody turns.
    float4 Cells(float2 g, int at) { float2 f = frac(g); int2 a = int2(floor(g)) & 63, b = (int2(floor(g)) + 1) & 63; return lerp(lerp(Air.Load(int3(a.x + at, a.y, 0)), Air.Load(int3(b.x + at, a.y, 0)), f.x), lerp(Air.Load(int3(a.x + at, b.y, 0)), Air.Load(int3(b.x + at, b.y, 0)), f.x), f.y); }
    float3 Usual(float2 world) { float4 a = float4(1, 1, 1, 1) * .0000001 + Cells(world / 64 - .5, 64) * .03 + Cells(world / 8 - .5, 0); return clamp(a.rgb / a.a, .1, 8); }
    // U: across, along, how much light comes down to here, how much falls on it from what glows. K: gust, contrast, rime
    struct Mid { float4 Pos : SV_Position; centroid float4 P : P; centroid float3 N : N; centroid float4 C : C; centroid float4 U : U; centroid float3 K : K; nointerpolation float2 M : M; nointerpolation float3 H : H; nointerpolation float3 E : E; };
    // Where the ground was partly guessed, beside a wall or a drop: if the scene shows lower land behind the root, there is nothing to stand on.
    float Footing(float3 root)
    {
        float4 r = mul(float4(root, 1), VP); if (Lin.z == 0 || r.w < .2) return 1; float2 s = r.xy / r.w; if (max(abs(s.x), abs(s.y)) >= .999) return 1; float at = Inv(int2((s * float2(.5, -.5) + .5) * Scene.xy)); if (at > .98 / r.w) return 1;
        return 1 - smoothstep(.30, .60, root.y - ((Ray0.xyz + s.x * RayX.xyz + s.y * RayY.xyz) / at + RayO.xyz).y);
    }
    Mid VS(In i)
    {
        Clump k = Clumps[(uint)i.Y.w]; Mid o = (Mid)0; float seed = i.X.w, mat = floor(i.U.w), var = i.U.w - mat, keep, px, g = Grown(k, k.At + i.At, i.X.z, keep, px); if (frac(i.Y.w * 2) > .25) g *= k.Instead; /* the meadow is there itself */ if (g > 0 && frac(i.Y.w) >= .5) g *= Footing(k.At + i.At); if (g <= 0) return o;
        // Is this the level of detail this plant has right now? If not, another call draws it. By the time it changes over, both look alike.
        int tag = (int)round(i.N.w * 127 / 8), layer = tag / 4; float lv = clamp(Level(px) + (seed - .5) * .24, 0, 3.99); if ((int)lv != tag % 4) return o; float turn = tag % 4 == 3 ? 0 : smoothstep(.40, 1, frac(lv)); if (layer == 0) g *= smoothstep(36, 64, px); if (g <= 0) return o;
        float s, c; sincos(i.X.x, s, c); float own = Rnd(seed * 17 + var * 31), size = i.X.y * g * (layer == 2 ? (.88 + .24 * own) * k.Grow * (1 + .45 * k.Body * smoothstep(20, 130, length(k.At + i.At))) /* or nobody would find them from afar */ : layer == 1 ? (.74 + .50 * own) * 1.3 : .74 + .50 * own), wider = pow(keep, layer == 2 ? -.40 : -.58) * max(1, pow(.72 / k.Dense, layer == 2 ? .2 : .55)) * (layer == 2 ? 1 : 1.95 - .95 * k.Height); // broader too in a field that lies low, so that it stays closed
        // The fewer there are, the wider they stand and the broader their leaves.
        float3 q = (i.P + i.D.xyz * turn) * size; q.xz *= min(1.9, rsqrt(keep)); q.y *= layer == 2 ? k.Stretch : layer == 1 ? 1.3 : 1; float3 mean = lerp(k.Mean, i.T.rgb * 1.1, i.T.a); float3 w = i.W.xyz * (lerp(1, i.D.w, turn) * size * wider); float half0 = length(w), least = .60 * max(length(k.At + i.At), .1) / FogD.w * lerp(1, saturate(i.D.w * 4), turn), thin = 1;
        if (half0 > 1e-6 && mat != 2 && mat != 5) { float f = max(1, least / half0); thin = 1 / f; w *= f; }
        float3 p = float3(q.x * c - q.z * s, q.y, q.x * s + q.z * c), n = float3(i.N.x * c - i.N.z * s, i.N.y, i.N.x * s + i.N.z * c); w = float3(w.x * c - w.z * s, w.y, w.x * s + w.z * c);
        // A leaf seen edge on turns a little towards the eye, or it would come and go.
        if (half0 > 1e-6 && (mat == 0 || mat == 3 || mat == 4)) { float2 v = normalize((k.At + i.At).xz + .0001), across = float2(-v.y, v.x); float on = dot(w.xz, across), l0 = length(w); w.xz += across * ((on < 0 ? -1 : 1) * l0 * .75 * saturate(1 - abs(on) / max(l0, 1e-6))); }
        float gust, trodden, press, small; float2 l = Lean(k, i.At, seed, var, i.Y.yz, gust, trodden, press, small) + i.Z.zw * (layer == 0 ? .2 : 1) + (float2(Rnd(seed * 7 + var * 13), Rnd(seed * 5 + var * 23 + 3)) - .5) * .42 * min(1, k.Sway * 1.5); if (layer == 0) l *= .35;
        float along = i.U.y, high = q.y; if (mat != 2) { float flit = sin(FogD.z * Beat(7 + 5 * own) + seed * 50 + var * 30) * along * along * (.006 + .016 * gust) * min(1, k.Sway); p.xz += float2(-Wind.y, Wind.x) * flit; }
        if (mat == 1 || mat == 2) w *= .45 + .55 * k.Height; p += w; if (layer == 2) p *= 1 - .8 * small; /* before a small kith the kind's own plants stay small, heads and all */ float lift = dot(p.xz, i.Y.yz); p = Bent(p, l); if (p.y > 0) p.y *= (1 - .74 * press) * lerp(1, Flat(k), layer == 0 ? .4 : 1); p.y += lift; p += i.At + k.At; o.Pos = mul(float4(p, 1), VP); o.P = float4(p, o.Pos.w); o.Pos.z = .05; // our own depth, as kith have it
        // Light belongs to the field, not to the single blade: most of the direction is the ground's and the bow of the wind.
        float3 field = normalize(float3(-i.Y.y, 1, -i.Y.z) + float3(l.x, 0, l.y) * .45); float single = mat == 2 ? 1 : mat == 1 ? .80 : mat == 5 ? .80 : .34; single *= saturate(px / 90 + .25) * (layer == 2 ? 1 : thin); if (mat == 2) single = 1; o.N = lerp(field, n, single);
        // Fine differences of colour over metres and from leaf to leaf. What is thinner than a pixel gives up its contrast instead of glittering.
        float calm = layer == 2 ? lerp(.62, 1, smoothstep(6, 60, px)) : thin * smoothstep(4, 90, px); float3 b = i.C.rgb; float dry = i.Z.x, grey = dot(b, float3(.3, .59, .11));
        if (mat == 0 || mat == 5 || mat == 3) { b = lerp(b, k.Dry * (grey * 1.9 + .02), saturate(dry) * .42 * (layer == 2 ? .6 : 1)); b *= lerp(1, float3(.84, .98, .86), saturate(-dry) * .8); }
        b *= lerp(float3(.95, 1, 1.03), float3(1.05, 1, .95), Rnd(seed * 9.7)) * (.90 + .20 * own); { float tone = clamp(grey / max(dot(k.Mean, float3(.3, .59, .11)) * lerp(.62, 1.42, along), .01), .72, 1.35); b = lerp(b, i.T.rgb * lerp(.80, 1.60, along) * tone, i.T.a * (1 - i.C.a) * (layer == 2 ? mat == 0 || mat == 4 || mat == 5 ? .35 : 0 : .88)); } /* leaves have the hue of the land */ b = lerp(mean * lerp(.62, 1.42, along), b, max(calm, i.C.a)); o.C = float4(b, i.C.a);
        // Down among the stems little light arrives. At the rim more of it does, and none below somebody's feet.
        float coarse = saturate((lv - .6) / 2.2); if (layer < 2) o.C.rgb *= 1 + .58 * coarse * (1 - along); float open = layer == 0 ? .74 : lerp(lerp(.76, .46, i.Y.x), .80, coarse), tall = .80 * k.Tall * lerp(.45, 1, i.Y.x) * lerp(.4, 1, k.Alpha), low = lerp(lerp(open, 1, .5 * (1 - k.Height)), 1, smoothstep(0, tall, high)); /* small growth stands in the open and is not all foot */ low *= 1 - .50 * trodden * (1 - .7 * smoothstep(.2, .75, high)); { float foot = smoothstep(.10, .0, high); low = lerp(low, .74 - .2 * trodden, foot); if (layer < 2 || mat == 4) o.C.rgb = lerp(o.C.rgb, lerp(lerp(k.Soil * 1.35, k.Mean * .95, .5), i.T.rgb * .78, i.T.a), foot * .85); } /* where it comes out of the soil it has the soil's colour */ o.U = float4(i.U.x, along, low, i.Z.y * exp(-pow((high - k.HaloY * .8) / .34, 2)) * (1 - along * .15)); o.K = float3(gust, calm, k.Rime * saturate(px / 120 - .4)); o.M = float2(mat, own); o.H = k.Halo.rgb * (k.HaloK * 3); o.E = Usual(k.World + i.At.xz); if (layer == 2) o.C.rgb *= .6 + .4 * k.Height; return o;
    }
    // Asks only the four texels around: there are many more leaves than kith.
    float Clear(float2 px, float w) { if (Lin.z == 0) return 1; float near = 1 / max(w - .02 - .0015 * w, .01); float4 k; float2 f; float4 s = Around(px, k, f); float a = dot(k, s < near ? 1.0 : 0.0); return a > .999 ? 1 : a < .001 ? 0 : a; }
    // What is hidden by the scene still counts as near: whatever is behind it is hidden as well. That lets the card skip covered leaves.
    [earlydepthstencil] float4 PS(Mid i) : SV_Target
    {
        float seen = Clear(i.Pos.xy, i.P.w); if (seen <= 0) discard;
        float3 b = i.C.rgb, d = normalize(i.P.xyz), N = normalize(i.N), S = Sun.xyz; float glow = i.C.a, low = i.U.z, dark = Dark(), mat = i.M.x, along = i.U.y; float3 c;
        if (mat == 2) // crystal: flat faces, bright edges, light caught inside
        {
            if (dot(N, d) > 0) N = -N; float facing = saturate(-dot(N, d)), rim = pow(1 - facing, 2.5); float3 r = reflect(d, N); float glint = pow(saturate(dot(r, S)), 24) * .9 + pow(saturate(dot(r, normalize(S + float3(.5, .2, -.6)))), 30) * .22;
            float lit = smoothstep(-.35, .8, dot(N, S)); c = b * (Amb.rgb * (.55 + .35 * r.y) * low + SunC.rgb * lit * .62 * low) + b * (.15 + along * .55) * pow(saturate(dot(d, S) * .5 + .5), 3) * SunC.rgb * .8 + (SunC.rgb * glint + (Amb.rgb + .05) * rim * .28) * lerp(b, 1, .35) * low * i.K.y;
            glow *= .30 * dark;
        }
        else
        {
            b = lerp(b, dot(b, float3(.35, .55, .10)) * float3(1.16, 1.14, .96), .30 * i.K.x * along) * (1 + (.80 * i.K.x - .16) * (.25 + .75 * along)); // Leaves are lit from both sides and let light through, most of all against the sun and towards their tips.
            float sun = saturate(dot(N, S) * .62 + .38), against = pow(saturate(dot(d, S) * .5 + .5), 4), through = against * (.25 + .75 * along) * (mat == 4 ? 0 : mat == 1 ? .9 : .75); if (mat == 5) b *= 1 + (.26 * smoothstep(.22, 0, abs(i.U.x)) - .12 * abs(i.U.x)) * i.K.y; if (mat == 0 || mat == 3) b *= 1 + (.16 * smoothstep(.25, 0, abs(i.U.x)) - .07) * i.K.y;
            c = b * (Amb.rgb * (.66 + .30 * N.y) * low + SunC.rgb * sun * .80 * low * low) + b * float3(1.08, 1.06, .72) * SunC.rgb * (through * .82) * low;
            if (mat == 5) c += b * float3(1.25, 1.25, .55) * SunC.rgb * low * (.16 + .42 * saturate(-dot(normalize(i.N + float3(d.x, 0, d.z) * .35), S) * .5 + .5) * (.4 + .6 * along)); // thin leaves glow from the light on their other side
            // The bow of the grass under a gust catches the sky: that is what makes the wind visible from afar.
            float sheen = pow(saturate(dot(N, normalize(S - d))), 9); c += (Amb.rgb * .10 * i.K.x + SunC.rgb * sheen * (.022 + .065 * i.K.x)) * low * low * (.35 + along) * (b * 1.6 + .10) * (mat == 1 ? .5 : 1.25);
            if (i.K.z > 0 && mat == 3) c += (.10 * SunC.rgb + .07 * Amb.rgb) * i.K.z * low * smoothstep(.45, .95, max(abs(i.U.x), along)); // rime along the edges
            glow *= .34 * dark;
        }
        c += (b * 1.5 + .025) * i.H * (i.U.w * dark);
        float knee = .74 * Amb.w; c = c < knee ? c : knee + .28 * Amb.w * (1 - exp((knee - c) / (.28 * Amb.w)));
        c *= i.E; float beat = 1 + .08 * sin(FogD.z * Beat(1.3) + i.M.y * 40); c = lerp(c, sqrt(saturate(i.C.rgb)) * i.C.rgb * (1.0 + .75 * dark) * beat + i.C.rgb * .25 * dark, saturate(glow));
        c = saturate(Fogged(c, i.P.w)); return float4(c * seen, seen);
    }
    """;

    /// <summary>Light around what glows, and what drifts up from it: seeds, sparks, mist. Two squares for each plant.</summary>
    public const string Glow = Shared + "\n" + Standing + "\n" + """
    struct In { float3 At : A; float4 X : X; float4 Y : Y; float4 Z : Z; };
    struct Mid { float4 Pos : SV_Position; float2 Q : Q; nointerpolation float4 C : C; nointerpolation float3 W : W; };
    Mid VS(In i, uint v : SV_VertexID)
    {
        static const float2 corner[6] = { float2(-1, -1), float2(1, -1), float2(-1, 1), float2(-1, 1), float2(1, -1), float2(1, 1) };
        Clump k = Clumps[(uint)i.Y.w]; Mid o = (Mid)0; float seed = i.X.w, keep, px, gust, trodden, press, small, g = Grown(k, k.At + i.At, i.X.z, keep, px); if (g <= 0) return o; float2 q = corner[v % 6]; float3 p; float r, a, adds = 1; float3 c; float dark = Dark();
        if (v < 6) { if (k.HaloK * dark < .004) return o; r = k.Halo.w * (.7 + .6 * Rnd(seed * 4)) * min(2.2, rsqrt(keep)); a = k.HaloK * dark * g * (.8 + .2 * sin(FogD.z * Beat(1.3) + seed * 40)); c = k.Halo.rgb; p = Bent(float3(0, k.HaloY * i.X.y * g, 0), Lean(k, i.At, seed, .5, i.Y.yz, gust, trodden, press, small) + i.Z.zw); p *= 1 - .8 * small; p.y *= Flat(k); p += i.At + k.At; }
        else
        {
            if (Rnd(seed * 23 + 5) >= k.SporeChance) return o; float lives = round(3600 / (5 + 4 * Rnd(seed * 2 + 1))), t = FogD.z * lives / 3600 + Rnd(seed * 11), n = floor(t), u = t - n; n = fmod(n, lives); float h = Rnd(seed * 3 + n * .37), w = Rnd(seed * 8 + n * .61) * 6.28;
            p = i.At + k.At + float3(sin(w + u * 2.4) * k.Drift, k.HaloY * k.Height * (k.Spore.w > .3 ? .2 : .55) + u * k.Rise * (.6 + .8 * h) + .05 * sin(u * 11 + w), cos(w * 1.7 + u * 1.9) * k.Drift); p.xz += Wind * (u * u * .9); r = k.Spore.w * (.6 + .8 * h) * (k.SporeAdds > .5 ? 1 : .7 + .6 * u); a = k.SporeA * (k.SporeAdds > .5 ? .4 * dark : 1) * smoothstep(0, .25, u) * smoothstep(1, .6, u) * g * smoothstep(12, 60, px); c = k.Spore.rgb; adds = k.SporeAdds;
            if (k.SporeAdds <= .5) c *= Amb.rgb + SunC.rgb * .45;
        }
        float w0 = mul(float4(p, 1), VP).w, least = .9 * w0 / FogD.w, big = max(r, least); a *= (r / big) * (r / big) * saturate((w0 - .8) * .8); if (a < .003 || w0 < .3) return o;
        o.Pos = mul(float4(p + (normalize(RayX.xyz) * q.x + normalize(RayY.xyz) * q.y) * big, 1), VP); o.Pos.z = .05; o.Q = q; o.C = float4(c, a); o.W = float3(w0, adds, r); return o;
    }
    float4 PS(Mid i) : SV_Target
    {
        float z = saturate(1 - dot(i.Q, i.Q)), a = i.C.a * z * z * (i.W.y > .5 && i.W.z < .06 ? 1.6 : z); if (Lin.z != 0) { float4 k; float2 f; float4 g = Around(i.Pos.xy, k, f); a *= dot(k, saturate((1 / g - i.W.x) / (i.W.z * .7 + .02) + .25)); }
        if (a < .002) discard; a = saturate(a); float fog = saturate((i.W.x - FogD.x) * FogD.y) * FogC.w; if (i.W.y > .5) return float4(i.C.rgb * a * (1 - fog), 0); return float4(lerp(saturate(i.C.rgb), FogC.rgb, fog) * a, a);
    }
    """;

    /// <summary>The ground under a thicket: thatch, moss, rime, and the shade below the leaves. Laid onto what the scene's depth says is there, where that is close to the ground the thicket was planted on. The rim is the one of Thicket.Deep, torn.</summary>
    public const string Soil = Shared + "\n" + """
    StructuredBuffer<float> Ground : register(t2); // first which thicket it is, then its heights
    StructuredBuffer<Foot> Feet : register(t3);
    struct Mid { float4 Pos : SV_Position; nointerpolation uint K : K; };
    Mid VS(uint v : SV_VertexID) { Mid o; o.K = (uint)Ground[0]; float4 r = Clumps[o.K].Rect; o.Pos = float4(v & 1 ? r.z : r.x, v & 2 ? r.w : r.y, .5, 1); return o; }
    // Last year's blades, lying this way and that: long streaks in three directions.
    float Thatch(float2 p) { float2 a = float2(p.x * .87 + p.y * .5, p.y * .87 - p.x * .5), b = float2(p.x * .5 - p.y * .87, p.y * .5 + p.x * .87); float s = Lump(a * float2(42, 5)), t = Lump(b * float2(38, 4.5) + 7), u = Lump(p * float2(5, 40) + 3); return max(s * s, max(t * t, u * u)); }
    float3 Spot(int2 t) { float2 s = (float2(t) + .5) / Scene.xy * float2(2, -2) + float2(-1, 1); return (Ray0.xyz + s.x * RayX.xyz + s.y * RayY.xyz) / Inv(t) + RayO.xyz; }
    // How level the scene is at a texel, each way measured towards the side without a jump in it. Soil lies on the ground, never on legs, steps or walls.
    float Level(float2 px)
    {
        int2 t = int2(px * Size.zw * Scene.xy); float3 p = Spot(t), a = Spot(t + int2(1, 0)) - p, b = p - Spot(t - int2(1, 0)), u = Spot(t + int2(0, 1)) - p, v = p - Spot(t - int2(0, 1)); int2 last = int2(Scene.xy) - 1;
        float3 n = cross(t.x >= last.x || t.x > 0 && dot(b, b) < dot(a, a) ? b : a, t.y >= last.y || t.y > 0 && dot(v, v) < dot(u, u) ? v : u); if (dot(n, p) > 0) n = -n; return smoothstep(.35, .62, n.y / max(length(n), 1e-12));
    }
    float4 PS(Mid i) : SV_Target
    {
        if (Lin.z == 0) discard; Clump k = Clumps[i.K]; float2 s = i.Pos.xy * Size.zw * float2(2, -2) + float2(-1, 1); float3 ray = Ray0.xyz + s.x * RayX.xyz + s.y * RayY.xyz; float4 weight; float2 f; float4 z = Around(i.Pos.xy, weight, f);
        float hi = max(max(z.x, z.y), max(z.z, z.w)), lo = min(min(z.x, z.y), min(z.z, z.w)), at = hi - lo < hi * .12 ? dot(weight, z) : f.y < .5 ? (f.x < .5 ? z.x : z.y) : f.x < .5 ? z.z : z.w;
        float3 p = ray / at + RayO.xyz, d = p - k.At; float r = length(d.xz); if (r > k.R) discard; float turn = atan2(d.z, d.x), edge = k.R * (.85 + .09 * sin(turn * 3 + k.EdgeA) + .06 * sin(turn * 5 + k.EdgeB)), in_ = edge - r + .8 * sin(d.x * .83 + k.EdgeA) * sin(d.z * .71 + k.EdgeB) + .45 * sin(d.x * 1.9 - d.z * 1.3 + k.EdgeA + k.EdgeB); if (in_ < -1.2) discard;
        float2 g = clamp((d.xz / k.R * .5 + .5) * (k.Side - 1), 0, k.Side - 1.001), e = floor(g); g -= e; uint n = 1 + (uint)e.y * (uint)k.Side + (uint)e.x, w = (uint)k.Side; float4 hs = float4(Ground[n], Ground[n + 1], Ground[n + w], Ground[n + w + 1]), known = float4((1 - g.x) * (1 - g.y), g.x * (1 - g.y), (1 - g.x) * g.y, g.x * g.y) * (hs < 1e5 ? 1.0 : 0.0); float sure = dot(known, 1); if (sure < .05) discard; float h = dot(hs < 1e5 ? hs : 0, known) / sure, off = abs(d.y - h), far = 1 / at, slack = .3 + far * .002; if (off > slack) discard;
        float2 q = d.xz + k.EdgeA * 7; float texel = far * far / (FogD.w * max(.3, -p.y)), close = saturate(1.3 - texel * 9), lump = Lump(q * 1.3) * .5 + Lump(q * 3.7) * .32 + Lump(q * 9.1) * .18; // how much ground a pixel covers: fine things go before they can crawl
        // Near by: cushions of moss with a lit and a shaded side, and small dead leaves strewn over them.
        float bump = 0, leaf = 0, tint = 0; [branch] if (close > .02) { float2 to = normalize(Sun.xz + .001) * .022; bump = Lump(q * 8.7) + .6 * Lump(q * 21) + .4 * Lump(q * 47) - Lump((q + to) * 8.7) - .6 * Lump((q + to) * 21) - .4 * Lump((q + to) * 47); [unroll] for (uint m = 0; m < 2; m++) { float2 u = q * (11 + 6 * m) + m * 3.7, cell = floor(u); float way = Grain(cell + 5) * 6.28; u -= cell + .3 + .4 * float2(Grain(cell), Grain(cell + 31)); u = float2(u.x * cos(way) + u.y * sin(way), u.y * cos(way) - u.x * sin(way)); float l0 = saturate((1 - length(u * float2(3.0, 7.5))) * 5) * (Grain(cell + 17) < .55 ? 1 : 0); if (l0 > leaf) { leaf = l0; tint = Grain(cell + 23); } } }
        float a = smoothstep(-.6, 2.6, in_ + (lump - .5) * 1.7) * (1 - smoothstep(slack * .5, slack, off)) * k.SoilA * smoothstep(.45, .95, sure) * smoothstep(.5, 1, k.Alpha * 1.5) * (1 - smoothstep(k.Far * .74, k.Far * .96, far)); if (a < .004) discard; if (far < 90) a *= lerp(Level(i.Pos.xy), 1, smoothstep(50, 90, far)); if (a < .004) discard;
        float straw = lerp(.28, Thatch(q), close), moss = smoothstep(.35, .65, Lump(q * 1.9 + 11)); float3 c = lerp(k.Soil * 1.45, k.Dry * .70, straw * .55) * lerp(1, float3(.80, 1.06, .72), moss * .7); c = lerp(c, k.Mean * lerp(.84, 1.30, Gust(k.World + d.xz)), lerp(.55, .88, saturate(far / 50))) * lerp(1, .72 + .56 * lump, .4 + .6 * close);
        c *= 1 + clamp(-bump * 1.5, -.45, .5) * close; c = lerp(c, lerp(k.Dry * .75, k.Dry * float3(.62, .44, .34), tint) * (.75 + .5 * tint), leaf * .75 * close);
        // Shade: deep under the middle, lighter where the growth opens, and darkest round whoever stands in it.
        float shade = lerp(1, lerp(.60, .90, saturate(far / 60 + .6 * (1 - k.Height))), smoothstep(-.1, 1.5, in_)); float under = 0; [loop] for (uint j = 0; j < k.WalkN; j++) { Foot o = Feet[k.WalkAt + j]; under = max(under, o.Dark * saturate(1.35 - length(p.xz - o.At.xz) / (o.R + .25))); } shade *= 1 - .62 * under;
        c *= (Amb.rgb * .92 + SunC.rgb * .62) * shade; c += (c + .02) * k.Halo.rgb * (Dark() * k.HaloK * 2 * smoothstep(.35, .75, Lump(q * 1.1 + 31)) * smoothstep(0, 1.5, in_)); if (k.Rime > 0) c = lerp(c, (Amb.rgb + SunC.rgb * .4) * float3(.52, .57, .60), k.Rime * .30 * smoothstep(.45, .8, straw + lump * .4) * close);
        c = saturate(Fogged(c, far)); a = saturate(a); if (Lin.w != 0) a = 1 - pow(1 - a, 1.6); return Out(c * a, a);
    }
    """;
}
