namespace Kithlight.Render;

/// <summary>What the graphics card runs for thickets. Lit like kith are, so both stand in the same air. Everything is relative to the eye.</summary>
static class ThicketShaders
{
    const string Shared = """
    struct Clump
    {
        float3 At; float Alpha; float3 StirAt; float Stir; uint WalkAt, WalkN; float Sway, Night;
        float4 Halo; float HaloY, HaloK, Rise, Drift; float4 Spore; float SporeA, SporeChance, SporeAdds, Phase;
        float4 Rect; float3 Soil; float SoilA; float R, EdgeA, EdgeB, Side; float Tall, Rime, Pad0, Pad1;
    };
    StructuredBuffer<Clump> Clumps : register(t1);
    float Rnd(float n) { return frac(sin(n * 91.345 + 12.7) * 4758.5453); }
    float Dark() { return 1 - saturate((Amb.w - .58) / .42); }
    """;

    /// <summary>How a plant stands: grown out or not, leaning with the wind and away from legs.</summary>
    const string Standing = """
    StructuredBuffer<float4> Walkers : register(t2);
    // How many of the plants are left at this size on screen. ThicketPainter.Keep says the same.
    float Keep(float far) { return clamp(pow(saturate(FogD.w / max(far, .1) / 100), .55), .25, 1); }
    // 0 is not there, 1 fully grown. The last ones to be thinned out, or to come up, are small for a moment, so nothing pops. Nothing grows into the camera.
    float Grown(Clump k, float3 root, float rank, out float keep)
    {
        float far = length(root); keep = Keep(far); float up = saturate((k.Alpha * 1.3 - rank) / .3), g = saturate((keep * 1.1 - rank) * 10) * up * up * (3 - 2 * up);
        return g * smoothstep(.7, 1.9, far);
    }
    float2 Lean(Clump k, float3 at, float seed, float var)
    {
        const float2 W = float2(.82, .57); float t = FogD.z, s = dot(at.xz, W), gust = .5 + .5 * sin(s * .35 - t * .9 + 2 * sin(t * .31) + k.Phase), wave = sin(s * 1.1 - t * 2.1 + seed * 1.6 + k.Phase);
        float2 l = (W * (.07 + .20 * gust + .08 * wave * (.4 + gust)) + W.yx * float2(-1, 1) * sin(t * 2.7 + seed * 6.3 + var * 9) * (.03 + .04 * gust)) * k.Sway, xz = (k.At + at).xz;
        [loop] for (uint i = 0; i < k.WalkN; i++) { float4 w = Walkers[k.WalkAt + i]; float2 d = xz - w.xz; float r = length(d), p = saturate(1 - r / (w.w + .55)) * saturate(1.5 - abs(k.At.y + at.y - w.y)); l += d / max(r, .02) * p * (2 - p) * .95; }
        float2 q = xz - k.StirAt.xz; float near = k.Stir * exp(-dot(q, q) / 3.2); if (near > .004) l += near * (.42 * float2(sin(t * 17 + seed * 6), sin(t * 14.3 + seed * 4 + 1)) + .22 * q / max(length(q), .1));
        return l;
    }
    // Bends without stretching: what is high swings far and comes down.
    float3 Bent(float3 p, float2 l) { float a = length(l); if (a < 1e-4) return p; float b = min(a, 1.3) * saturate(p.y * 1.15 + .05), h = p.y; return float3(p.x + l.x / a * h * sin(b), h * cos(b), p.z + l.y / a * h * sin(b)); }
    """;

    public const string Plant = Shared + "\n" + Standing + "\n" + """
    struct In { float3 P : P; float4 N : N; float4 C : C; float4 U : U; float3 At : A; float4 X : X; float4 Y : Y; };
    struct Mid { float4 Pos : SV_Position; centroid float4 P : P; centroid float3 N : N; centroid float4 C : C; centroid float3 U : U; nointerpolation float2 M : M; };
    Mid VS(In i)
    {
        Clump k = Clumps[(uint)i.Y.w]; Mid o = (Mid)0; float seed = i.X.w, mat = floor(i.U.w), var = i.U.w - mat, keep, g = Grown(k, k.At + i.At, i.X.z, keep); if (g <= 0) return o;
        float s, c; sincos(i.X.x, s, c); float own = Rnd(seed * 17 + var * 31), size = i.X.y * g * (.86 + .28 * own); float3 q = i.P * size; q.xz *= lerp(1, rsqrt(keep), .8);
        float3 p = float3(q.x * c - q.z * s, q.y, q.x * s + q.z * c), n = float3(i.N.x * c - i.N.z * s, i.N.y, i.N.x * s + i.N.z * c);
        float2 l = Lean(k, i.At, seed, var) + (float2(Rnd(seed * 7 + var * 13), Rnd(seed * 5 + var * 23 + 3)) - .5) * .34 * min(1, k.Sway * 1.5);
        float lift = dot(p.xz, i.Y.yz); p = Bent(p, l); p.y += lift; p += i.At + k.At; n.xz += l * .35;
        o.Pos = mul(float4(p, 1), VP); o.P = float4(p, o.Pos.w); o.Pos.z = .05; // our own depth, as kith have it
        o.N = n; float shade = .86 + .28 * Rnd(seed * 3.1); o.C = float4(i.C.rgb * lerp(float3(.93, 1, 1.06), float3(1.08, 1, .92), Rnd(seed * 9.7)) * shade, i.C.a);
        // Down among the stems little light arrives. At the rim more of it does.
        float low = smoothstep(-.02, .62 * k.Tall, q.y); o.U = float3(i.U.xy, lerp(lerp(.46, .62, 1 - i.Y.x), 1, low)); o.M = float2(mat, own); return o;
    }
    // Asks only the four texels around: there are many more leaves than kith.
    float Clear(float2 px, float w) { if (Lin.z == 0) return 1; float near = 1 / max(w - .02 - .0015 * w, .01); float4 k; float2 f; float4 s = Around(px, k, f); float a = dot(k, s < near ? 1.0 : 0.0); return a > .999 ? 1 : a < .001 ? 0 : a; }
    // What is hidden by the scene still counts as near: whatever is behind it is hidden as well. That lets the card skip covered leaves.
    [earlydepthstencil] float4 PS(Mid i) : SV_Target
    {
        float seen = Clear(i.Pos.xy, i.P.w); if (seen <= 0) discard;
        float3 b = i.C.rgb, d = normalize(i.P.xyz), N = normalize(i.N), S = Sun.xyz; float glow = i.C.a, low = i.U.z, dark = Dark(), mat = i.M.x; float3 c;
        if (mat == 2) // crystal: flat faces, bright edges, light caught inside
        {
            if (dot(N, d) > 0) N = -N; float facing = saturate(-dot(N, d)), rim = pow(1 - facing, 2.5); float3 r = reflect(d, N); float glint = pow(saturate(dot(r, S)), 18) * 1.1 + pow(saturate(dot(r, normalize(S + float3(.5, .2, -.6)))), 30) * .35;
            float lit = smoothstep(-.35, .7, dot(N, S)); c = b * (Amb.rgb * (.62 + .38 * r.y) * low + SunC.rgb * lit * .60) + b * (.25 + i.U.y * .35) * pow(saturate(dot(d, S) * .5 + .5), 2) * SunC.rgb * .5 + (SunC.rgb * glint + (Amb.rgb + .1) * rim * .45) * lerp(b, 1, .5) * low;
            glow *= .35 + .65 * dark;
        }
        else
        {
            // Leaves are lit from both sides and let some light through, most of all against the sun.
            float up = N.y * .5 + .5, lit = smoothstep(-.30, .75, dot(N, S)), through = pow(saturate(dot(d, S) * .6 + .4), 2) * (mat == 4 ? 0 : .42);
            b *= mat == 0 ? 1 + .20 * smoothstep(.22, .0, abs(i.U.x)) - .10 * abs(i.U.x) : 1; c = b * (Amb.rgb * (.74 + .30 * up) * low + SunC.rgb * lit * .66 * low * low) + b * float3(1.05, 1.08, .8) * SunC.rgb * through * low;
            if (mat == 3) { float tw = sin(dot(N, d) * 34 + i.M.y * 40 + i.U.y * 21 + i.U.x * 9); c += pow(saturate(tw), 14) * (.35 * SunC.rgb + .12) * (1 - smoothstep(9, 22, i.P.w)) * low; } // rime
            glow *= .42 + .58 * dark;
        }
        float knee = .74 * Amb.w; c = c < knee ? c : knee + .28 * Amb.w * (1 - exp((knee - c) / (.28 * Amb.w)));
        float beat = 1 + .10 * sin(FogD.z * 1.7 + i.M.y * 40); c = lerp(c, i.C.rgb * (1.04 + .10 * dark) * beat, glow);
        c = saturate(Fogged(c, i.P.w)); return float4(c * seen, seen);
    }
    """;

    /// <summary>Light around what glows, and what drifts up from it: seeds, sparks, mist. Two squares for each plant.</summary>
    public const string Glow = Shared + "\n" + Standing + "\n" + """
    struct In { float3 At : A; float4 X : X; float4 Y : Y; };
    struct Mid { float4 Pos : SV_Position; float2 Q : Q; nointerpolation float4 C : C; nointerpolation float3 W : W; };
    Mid VS(In i, uint v : SV_VertexID)
    {
        static const float2 corner[6] = { float2(-1, -1), float2(1, -1), float2(-1, 1), float2(-1, 1), float2(1, -1), float2(1, 1) };
        Clump k = Clumps[(uint)i.Y.w]; Mid o = (Mid)0; float seed = i.X.w, keep, g = Grown(k, k.At + i.At, i.X.z, keep); if (g <= 0) return o; float2 q = corner[v % 6]; float3 p; float r, a, adds = 1; float3 c; float dark = Dark();
        if (v < 6) { if (k.HaloK * dark < .004) return o; r = k.Halo.w * (.8 + .5 * Rnd(seed * 4)); a = k.HaloK * dark * g * (.8 + .2 * sin(FogD.z * 1.7 + seed * 40)); c = k.Halo.rgb; p = Bent(float3(0, k.HaloY * i.X.y * g, 0), Lean(k, i.At, seed, .5)) + i.At + k.At; }
        else
        {
            if (Rnd(seed * 23 + 5) >= k.SporeChance) return o; float life = 5 + 4 * Rnd(seed * 2 + 1), t = FogD.z / life + Rnd(seed * 11), n = floor(t), u = t - n, h = Rnd(seed * 3 + n * .37), w = Rnd(seed * 8 + n * .61) * 6.28;
            p = i.At + k.At + float3(sin(w + u * 2.4) * k.Drift, k.HaloY * (k.Spore.w > .3 ? .2 : .55) + u * k.Rise * (.6 + .8 * h) + .05 * sin(u * 11 + w), cos(w * 1.7 + u * 1.9) * k.Drift); r = k.Spore.w * (.6 + .8 * h) * (k.SporeAdds > .5 ? 1 : .7 + .6 * u); a = k.SporeA * (k.SporeAdds > .5 ? lerp(.45, 1, dark) : 1) * smoothstep(0, .25, u) * smoothstep(1, .6, u) * g; c = k.Spore.rgb; adds = k.SporeAdds;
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

    /// <summary>The ground under a thicket: moss, ash, rime. Laid onto what the scene's depth says is there, where that is close to the ground the thicket was planted on. The rim is the one of Thicket.Edge.</summary>
    public const string Soil = Shared + "\n" + """
    StructuredBuffer<float> Ground : register(t2); // first which thicket it is, then its heights
    struct Mid { float4 Pos : SV_Position; nointerpolation uint K : K; };
    Mid VS(uint v : SV_VertexID) { Mid o; o.K = (uint)Ground[0]; float4 r = Clumps[o.K].Rect; o.Pos = float4(v & 1 ? r.z : r.x, v & 2 ? r.w : r.y, .5, 1); return o; }
    float Grain(float2 c) { int2 i = int2(c); uint n = (uint)(i.x * 374761393 + i.y * 668265263); n = (n ^ n >> 13) * 1274126177u; return ((n ^ n >> 16) & 0xFFFF) / 65535.0; }
    float Lump(float2 p) { float2 i = floor(p), f = p - i; f = f * f * (3 - 2 * f); return lerp(lerp(Grain(i), Grain(i + float2(1, 0)), f.x), lerp(Grain(i + float2(0, 1)), Grain(i + 1), f.x), f.y); }
    float4 PS(Mid i) : SV_Target
    {
        if (Lin.z == 0) discard; Clump k = Clumps[i.K]; float2 s = i.Pos.xy * Size.zw * float2(2, -2) + float2(-1, 1); float3 ray = Ray0.xyz + s.x * RayX.xyz + s.y * RayY.xyz; float4 weight; float2 f; float4 z = Around(i.Pos.xy, weight, f);
        float hi = max(max(z.x, z.y), max(z.z, z.w)), lo = min(min(z.x, z.y), min(z.z, z.w)), at = hi - lo < hi * .12 ? dot(weight, z) : f.y < .5 ? (f.x < .5 ? z.x : z.y) : f.x < .5 ? z.z : z.w;
        float3 p = ray / at + RayO.xyz, d = p - k.At; float r = length(d.xz); if (r > k.R) discard; float turn = atan2(d.z, d.x), edge = k.R * (.85 + .09 * sin(turn * 3 + k.EdgeA) + .06 * sin(turn * 5 + k.EdgeB)), in_ = edge - r; if (in_ < -.25) discard;
        float2 g = clamp((d.xz / k.R * .5 + .5) * (k.Side - 1), 0, k.Side - 1.001), e = floor(g); g -= e; uint n = 1 + (uint)e.y * (uint)k.Side + (uint)e.x, w = (uint)k.Side; float h = lerp(lerp(Ground[n], Ground[n + 1], g.x), lerp(Ground[n + w], Ground[n + w + 1], g.x), g.y), off = abs(d.y - h); if (off > .3) discard;
        float lump = Lump(d.xz * 2.3 + k.EdgeA) * .6 + Lump(d.xz * 6.1) * .4, a = smoothstep(.0, 1.5, in_ + (lump - .5) * .5) * (1 - smoothstep(.14, .3, off)) * k.SoilA * lerp(.82, 1.1, lump) * k.Alpha; if (a < .003) discard;
        float fine = Lump(d.xz * 17); float3 c = k.Soil * (.75 + .5 * lump) * lerp(1, .8 + .4 * fine, .6) * (Amb.rgb + SunC.rgb * .45); if (k.Rime > 0) a *= lerp(1, smoothstep(.25, .75, fine * .5 + lump * .6), .55);
        c = saturate(Fogged(c, 1 / at)); a = saturate(a); if (Lin.w != 0) a = 1 - pow(1 - a, 1.6); return Out(c * a, a);
    }
    """;
}
