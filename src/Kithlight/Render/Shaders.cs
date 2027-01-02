namespace Kithlight.Render;

/// <summary>What the graphics card runs. Every position here is relative to the eye, so nothing trembles far from the middle of a zone. Colours are as they look on screen.</summary>
static class Shaders
{
    /// <summary>Slot 13 for constants: hardly anything else uses it.</summary>
    public const string Common = """
    cbuffer Frame : register(b13)
    {
        row_major float4x4 VP;
        float4 Size;    // the picture: width, height, 1/width, 1/height
        float4 Scene;   // the part of the depth texture in use, in texels, and how many texels the nudge of this frame has moved what is in it
        float4 Lin;     // depth to 1/distance: subtract x, times y. z: there is depth. w: 0 for a picture of colours as they look, else it holds linear light, and that times w is as bright as it will look
        float4 RayX, RayY, Ray0, RayO; // from a place on screen and a distance back into the world
        float4 Sun, SunC, Amb, FogC, FogD; // Amb.w: how much of full daylight there is. FogC.w: most fog. FogD: start, 1/length, time, pixels a yalm covers at a distance of one
        row_major float4x4 Was; float4 Then, Motion; // only inside the scene: the last picture's camera, for places relative to the eye as it is now. Then: its time, whether the nudge counts as movement, this picture's nudge. Motion: how the game writes movement down
    };
    Texture2D<float> SceneDepth : register(t0);

    float Inv(int2 t) { return max((SceneDepth.Load(int3(clamp(t, 0, int2(Scene.xy) - 1), 0)) - Lin.x) * Lin.y, 1e-6); }
    // Where in the depth texture a pixel of the picture is. The scene is drawn nudged by part of a pixel, another part each frame, and the finished picture is not.
    float2 Texel(float2 px) { return px * Size.zw * Scene.xy + Scene.zw; }
    // The four texels around a spot on screen: 1/distance of each, and how much each counts.
    float4 Around(float2 px, out float4 weight, out float2 f)
    {
        float2 t = Texel(px) - .5, b = floor(t); int2 p = int2(b); f = t - b;
        weight = float4((1 - f.x) * (1 - f.y), f.x * (1 - f.y), (1 - f.x) * f.y, f.x * f.y);
        return float4(Inv(p), Inv(p + int2(1, 0)), Inv(p + int2(0, 1)), Inv(p + int2(1, 1)));
    }
    // 1 in plain view, 0 behind something. Each texel is asked on its own and the answers are blended, never the depths, so an edge stays an edge at any resolution.
    // The blend reaches about two pixels, or one texel where those are larger: that smooths the steps, and calms the wobble upscalers put into the depth.
    float Seen(float2 px, float w)
    {
        if (Lin.z == 0) return 1; float2 t = Texel(px) - .5, b = floor(t), f = t - b, reach = clamp(2 * Scene.xy * Size.zw, 1, 2); float near = 1 / max(w - .02 - .0015 * w, .01);
        float4 x = saturate(1 - abs(float4(-1, 0, 1, 2) - f.x) / reach.x), y = saturate(1 - abs(float4(-1, 0, 1, 2) - f.y) / reach.y); float sum = 0;
        [unroll] for (int j = 0; j < 4; j++) { int3 q = int3(b.x - 1, b.y - 1 + j, 0); sum += y[j] * dot(x, float4(Inv(q.xy), Inv(q.xy + int2(1, 0)), Inv(q.xy + int2(2, 0)), Inv(q.xy + int2(3, 0))) < near ? 1.0 : 0.0); }
        sum /= dot(x, 1) * dot(y, 1); return sum > .999 ? 1 : sum < .001 ? 0 : sum; // rounding must not leave a solid kith a hair see-through
    }
    float3 Fogged(float3 c, float w) { return lerp(c, FogC.rgb, saturate((w - FogD.x) * FogD.y) * FogC.w); }
    float3 ToLinear(float3 c) { return c <= .04045 ? c / 12.92 : pow(max(c + .055, 0) / 1.055, 2.4); }
    // Colour already multiplied by its alpha, in whatever the picture holds.
    float4 Out(float3 c, float a) { if (Lin.w == 0) return float4(c, a); return float4(ToLinear(c / max(a, .004)) * max(a, .004) / Lin.w, a); }
    """;

    public const string Kith = """
    struct Creature { float Alpha, Flash, Dim, Time; float3 FlashC; float InvH; float Prismatic, Elder, Push, Pad; uint Parts; uint3 Pad2; };
    struct Part { float4 X, Y, Z; };
    StructuredBuffer<Creature> Creatures : register(t1); StructuredBuffer<Part> Parts : register(t2);
    struct In { float3 P : P; float Bias : B; float3 N : N; uint Part : I; float4 C : C; float3 O : O; uint K : K; };
    struct Mid { float4 Pos : SV_Position; centroid float4 P : P; centroid float3 N : N; centroid float4 C : C; centroid float2 H : H; nointerpolation uint K : K; };

    Mid VS(In i)
    {
        Creature k = Creatures[i.K]; Part m = Parts[k.Parts + i.Part]; float4 q = float4(i.P, 1); float3 p = float3(dot(m.X, q), dot(m.Y, q), dot(m.Z, q)); Mid o; float push = -i.Bias;
    #ifdef HULL
        // The outline: the same shape a touch bigger, seen from its inside, and set back so that it only shows around the edges.
        float w = mul(float4(p, 1), VP).w; float3 n = normalize(float3(dot(m.X.xyz, i.O), dot(m.Y.xyz, i.O), dot(m.Z.xyz, i.O))); p += n * clamp(w * .0014, .002, .019); push = k.Push;
    #else
        float3 n = normalize(float3(dot(m.X.xyz, i.N), dot(m.Y.xyz, i.N), dot(m.Z.xyz, i.N)));
    #endif
        o.Pos = mul(float4(p, 1), VP); o.P = float4(p, o.Pos.w); o.N = n; o.C = i.C; o.H = float2(i.P.y * k.InvH, i.P.y); o.K = i.K;
        o.Pos.z = .05 * (1 - push / max(o.Pos.w + push, o.Pos.w * .3 + .001)); return o; // our own depth: 1 near, 0 far away
    }
    float3 Shift(float3 c) { float g = dot(c, float3(.3, .5, .2)); return saturate(lerp(g.xxx, float3(c.y * .35 + c.z * .75, c.x * .55 + c.z * .45, c.x * .75 + c.y * .45), 1.35) + .03); }
    float4 PS(Mid i) : SV_Target
    {
        Creature k = Creatures[i.K]; float seen = Seen(i.Pos.xy, i.P.w); if (seen <= 0) discard;
        float3 b = i.C.rgb, c, N = normalize(i.N), V = -normalize(i.P.xyz); float glow = i.C.a;
        if (k.Prismatic > 0) b = Shift(b); if (k.Elder > 0) b = lerp(b, float3(1.05, .86, .48) * (dot(b, float3(.3, .59, .11)) * .8 + .22), .38);
        // Low down there is less open sky to be lit by.
        float low = lerp(.70, 1, smoothstep(-.02, .42, i.H.x));
    #ifdef HULL
        c = b * .30 * (Amb.rgb + SunC.rgb * .4) * low; c = lerp(c, b * .55, glow * (1 - saturate(k.Dim)));
    #else
        float lit = smoothstep(-.15, .42, dot(N, Sun.xyz)), rim = pow(1 - saturate(dot(N, V)), 3) * .30 * (.4 + .6 * lit) * low;
        float3 sky = Amb.rgb * (.80 + .20 * N.y) * low; c = b * (sky + SunC.rgb * lit * .62 * lerp(low, 1, .5)) + SunC.rgb * rim * .55;
        if (k.Prismatic > 0) { float h = dot(N, V) * 4 + i.H.x * 3 + k.Time * .8; c += (.5 + .5 * cos(h + float3(0, 2.1, 4.2))) * (rim * .9 + .035) * Amb.w; }
        // Bright parts keep their form, and in the dark pale fur is held back sooner. What glows is added after this.
        float knee = .72 * Amb.w; c = c < knee ? c : knee + .28 * Amb.w * (1 - exp((knee - c) / (.28 * Amb.w)));
        b *= 1 - k.Dim * .62 * glow; c = lerp(c, b * 1.12, glow) + b * glow * .08 * sin(k.Time * 3 + i.H.y * 5);
        if (k.Elder > 0) c += float3(1, .8, .4) * rim * .6 * Amb.w;
    #endif
        c = lerp(saturate(Fogged(c, i.P.w)), k.FlashC, saturate(k.Flash)); float a = k.Alpha * seen; return float4(c * a, a);
    }
    """;

    /// <summary>Where the scene's surface is under a pixel, and how level it is.</summary>
    public const string Place = """
    float3 Ray(float2 px) { float2 s = px * Size.zw * float2(2, -2) + float2(-1, 1); return Ray0.xyz + s.x * RayX.xyz + s.y * RayY.xyz; }
    // 1/distance changes evenly along any flat surface, so blending it is exact there. Across an edge the nearest texel is taken instead.
    float3 Place(float2 px, float flatAt)
    {
        float3 d = Ray(px); if (Lin.z == 0) return d * clamp((flatAt - RayO.y) / d.y, 0, 1e6) + RayO.xyz;
        float4 k; float2 f; float4 s = Around(px, k, f); float hi = max(max(s.x, s.y), max(s.z, s.w)), lo = min(min(s.x, s.y), min(s.z, s.w));
        float v = hi - lo < hi * .12 ? dot(k, s) : f.y < .5 ? (f.x < .5 ? s.x : s.y) : f.x < .5 ? s.z : s.w; return d / v + RayO.xyz;
    }
    float Upright(float2 px, float3 p, float flatAt)
    {
        if (Lin.z == 0) return 1; float2 e = max(Size.xy / Scene.xy, 1); float3 a = Place(px + float2(e.x, 0), flatAt) - p, b = p - Place(px - float2(e.x, 0), flatAt), u = Place(px + float2(0, e.y), flatAt) - p, v = p - Place(px - float2(0, e.y), flatAt);
        float3 dx = px.x + e.x > Size.x || px.x > e.x && dot(b, b) < dot(a, a) ? b : a, dy = px.y + e.y > Size.y || px.y > e.y && dot(v, v) < dot(u, u) ? v : u, n = cross(dx, dy); n /= max(length(n), 1e-12); if (dot(n, p) > 0) n = -n; return smoothstep(.35, .62, n.y);
    }
    """;

    /// <summary>Shadows and rings: laid onto whatever the scene's depth says is there. Rings go straight onto the picture, shadows (DARK) into the mask that Lay puts onto it.</summary>
    public const string Decal = """
    struct Patch { float4 Rect; float3 At; float R; float4 C; float Inner, Height, Ring, Pad; };
    StructuredBuffer<Patch> Patches : register(t1);
    struct Mid { float4 Pos : SV_Position; nointerpolation uint K : K; };
    Mid VS(uint v : SV_VertexID, uint k : SV_InstanceID)
    {
        float4 r = Patches[k].Rect; Mid o; o.Pos = float4(v & 1 ? r.z : r.x, v & 2 ? r.w : r.y, .5, 1); o.K = k;
    #ifdef DARK
        if (Patches[k].Ring > 0) o.Pos = float4(2, 2, 2, 1);
    #else
        if (Patches[k].Ring == 0) o.Pos = float4(2, 2, 2, 1);
    #endif
        return o;
    }
    """ + Place + """
    float4 PS(Mid i) : SV_Target
    {
        Patch q = Patches[i.K]; float2 px = i.Pos.xy, e = Lin.z == 0 ? 1 : max(Size.xy / Scene.xy, 1); float3 p = Place(px, q.At.y), d = p - q.At; float r = length(d.xz), h = abs(d.y); if (r > q.R * 1.02 + .05 || h > q.Height) discard;
        // Which way the surface faces, measured towards the side without a jump in it.
        float3 a = Place(px + float2(e.x, 0), q.At.y) - p, b = p - Place(px - float2(e.x, 0), q.At.y), u = Place(px + float2(0, e.y), q.At.y) - p, v = p - Place(px - float2(0, e.y), q.At.y);
        float3 dx = px.x + e.x > Size.x || px.x > e.x && dot(b, b) < dot(a, a) ? b : a, dy = px.y + e.y > Size.y || px.y > e.y && dot(v, v) < dot(u, u) ? v : u, n = cross(dx, dy); n /= max(length(n), 1e-12); if (dot(n, p) > 0) n = -n;
        float up = Lin.z == 0 ? 1 : smoothstep(.35, .62, n.y), k; if (up <= 0) discard;
        if (q.Ring > 0)
        {
            // How much of this pixel the band covers, so that thin far rings stay whole.
            float2 o = d.xz / max(r, 1e-4); float f = max(abs(dot(o, dx.xz)) / e.x + abs(dot(o, dy.xz)) / e.y, 1e-4), soft = (q.R - q.Inner) * .15 + 1e-4;
            k = saturate((min(r + f * .5, q.R) - max(r - f * .5, q.Inner)) / f) * smoothstep(0, soft, r - q.Inner + f * .5) * smoothstep(0, soft, q.R - r + f * .5) * (1 - smoothstep(.7, 1, h / q.Height));
        }
        else k = (1 - smoothstep(.28, 1, r / q.R)) * (1 - smoothstep(.25, 1, h / q.Height));
        k *= up * q.C.a; if (k < .002) discard;
    #ifdef DARK
        return float4(0, k, 0, 0);
    #else
        return Out(q.C.rgb * k, k);
    #endif
    }
    """;

    /// <summary>How bright the scene's own picture is, as it looks on screen.</summary>
    public const string Bright = "Texture2D<float4> Ground : register(t2);\nfloat Lum(float3 c) { return dot(c, float3(.3, .55, .15)); }\nfloat Look(float3 c) { c = clamp(Lin.w == 0 ? c : c * Lin.w, 0, 4); return Lin.w == 0 ? Lum(c) : sqrt(Lum(c)); }\n";
    /// <summary>
    /// All shadows at once, out of the mask: x the darkest sun shadow here, y the darkest soft patch under somebody, z how bright the ground hereabouts is in the sun (the root of half of it; 0 when nobody knows).
    /// Two shadows over each other are one shadow. And where the scene is dark already, ours only makes it as dark as a shadow on the sunny ground would be, never darker: nothing is left to take in a tree's shade.
    /// </summary>
    public const string Lay = Whole + Bright + """
    Texture2D<float4> Dark : register(t1);
    static const float2 Near[12] = { float2(1, 0), float2(.5, .87), float2(-.5, .87), float2(-1, 0), float2(-.5, -.87), float2(.5, -.87), float2(.43, .25), float2(0, .5), float2(-.43, .25), float2(-.43, -.25), float2(0, -.5), float2(.43, -.25) };
    float4 PS(float4 p : SV_Position) : SV_Target
    {
        float4 m = Dark.Load(int3(p.xy, 0)); if (max(m.x, m.y) < .002) discard; float k = m.x, open = m.z * m.z * 2;
        if (k > 0 && open > .004)
        {   // A little way around, so that a dark pebble is no shade.
            float w = 1 / Inv(int2(Texel(p.xy))), r = clamp(FogD.w / w * .09, 1.5, 20), sum = Look(Ground.Load(int3(p.xy, 0)).rgb), n = 1;
            [loop] for (int i = 0; i < 12; i++) { float2 px = clamp(p.xy + Near[i] * r, .5, Size.xy - .5); if (abs(1 / Inv(int2(Texel(px))) - w) > .15 + .04 * w) continue; sum += Look(Ground.Load(int3(px, 0)).rgb); n++; }
            float lit = saturate(sum / n / open); lit = lerp(lit, 1, smoothstep(.68, .88, lit)); k = 1 - min(1, (1 - k) / max(lit, .01)); // a little darker than its surroundings is only the colour of the soil, and that stays to be seen in a shadow
        }
        float a = 1 - (1 - k) * (1 - m.y); if (a < .002) discard; if (Lin.w != 0) a = 1 - pow(1 - a, 2.2); return Out(0, a); // a picture blended as light needs a stronger shadow to look the same
    }
    """;

    /// <summary>Sparks, petals, bubbles, puffs. The shape is worked out here; +y is up.</summary>
    public const string Mote = """
    struct Dot { float3 At; float R; float4 C; float Turn, Shape, Glows, Pad; };
    StructuredBuffer<Dot> Dots : register(t1);
    struct Mid { float4 Pos : SV_Position; float2 Q : Q; nointerpolation float2 W : W; nointerpolation uint K : K; };
    Mid VS(uint v : SV_VertexID, uint k : SV_InstanceID)
    {
        Dot d = Dots[k]; Mid o; float w = mul(float4(d.At, 1), VP).w, least = .8 * w / FogD.w, r = max(d.R, least); float2 c = float2(v & 1 ? 1.12 : -1.12, v & 2 ? 1.12 : -1.12);
        o.Pos = mul(float4(d.At + (normalize(RayX.xyz) * c.x + normalize(RayY.xyz) * c.y) * r, 1), VP); o.Pos.z = .05; float s, t; sincos(d.Turn, s, t); o.Q = float2(c.x * t - c.y * s, c.x * s + c.y * t);
        float small = d.R / r; o.W = float2(w, small * small * saturate(w * 2.5 - .25)); o.K = k; return o;
    }
    float4 PS(Mid i) : SV_Target
    {
        Dot d = Dots[i.K]; float2 q = i.Q; float r = length(q), a, light = 0, soft = max(fwidth(r), .02); int s = (int)d.Shape;
        if (s == 1) { float2 z = abs(q); float arm = sqrt(z.x + .0005) + sqrt(z.y + .0005) - 1; a = saturate(-arm / max(fwidth(arm), .05)) * (1 - smoothstep(.75, 1, r) * .6) + .30 * pow(saturate(1 - r), 2); light = saturate(1 - r * 3.2) * .30; } // a touch of white at the heart, or the colour of the move is lost
        else if (s == 2) { float y = q.y * .5 + .5, half_ = .62 * sqrt(saturate(y)) * saturate(1 - y * y) * 1.45, x = abs(q.x); a = saturate((half_ - x) / max(fwidth(x) * 1.3, .03)) * step(0, y); light = (.5 - y) * .28 - saturate(1 - x * 14) * .10; }
        else if (s == 3) { float band = abs(r - .92); a = (1 - smoothstep(.05, .05 + soft * 1.5 + .03, band)) * .85 + (1 - smoothstep(.9, .95, r)) * (.08 + .20 * r * r * r); float g = length(q - float2(-.38, .42)); a = max(a, 1 - smoothstep(.10, .20, g)); light = 1 - smoothstep(.10, .22, g); }
        else if (s == 4) { float t = atan2(q.y, q.x), l = r * (1 + .10 * sin(t * 3 + d.Turn * 2) + .07 * sin(t * 5 + 1.7)); a = pow(saturate(1 - l * .95), 1.25) * 1.15; light = q.y * .10; }
        else { float z = saturate(1 - r * r); a = z * z * (1.6 - .6 * z); light = saturate(1 - r * 2.6) * .15; }
        // Fades where it meets the scene, instead of being cut by it.
        float seen = 1; if (Lin.z != 0) { float4 k; float2 f; float4 g = Around(i.Pos.xy, k, f); seen = dot(k, saturate((1 / g - i.W.x) / (d.R * .7 + .02) + .25)); }
        a = saturate(a) * d.C.a * i.W.y * seen; if (a < .002) discard; float fog = saturate((i.W.x - FogD.x) * FogD.y) * FogC.w; float3 c = saturate(d.C.rgb + light);
        if (d.Glows > 0) return float4(c * a * (1 - fog), 0); return float4(lerp(c, FogC.rgb, fog) * a, a);
    }
    """;

    public const string Whole = "float4 VS(uint v : SV_VertexID) : SV_Position { return float4(v & 1 ? 3 : -1, v & 2 ? -3 : 1, .5, 1); }\n";
    /// <summary>Four samples to one pixel, laid over the picture.</summary>
    public const string Join = Whole + """
    Texture2DMS<float4, 4> Ours : register(t1);
    float4 PS(float4 p : SV_Position) : SV_Target { float4 c = 0; for (int i = 0; i < 4; i++) c += Ours.Load(int2(p.xy), i); c *= .25; if (!any(c)) discard; return Out(c.rgb, c.a); }
    """;
    /// <summary>For ImGui, which multiplies by alpha itself. Glows have no alpha of their own, so they borrow some.</summary>
    public const string Straight = Whole + """
    Texture2D<float4> Ours : register(t1);
    float4 PS(float4 p : SV_Position) : SV_Target { float4 c = Ours.Load(int3(p.xy, 0)); float a = max(c.a, max(c.r, max(c.g, c.b))); return a > 0 ? float4(c.rgb / a, a) : 0; }
    """;

    /// <summary>What the scene's depth says at a few places, one pixel of answer each: as stored, as a distance, and how much of a kith that far away would be seen.</summary>
    public const string Spot = Whole + """
    StructuredBuffer<float4> Spots : register(t1);
    float4 PS(float4 p : SV_Position) : SV_Target { float4 s = Spots[(uint)p.x]; int2 t = clamp(int2(s.xy * Scene.xy), 0, int2(Scene.xy) - 1); return float4(SceneDepth.Load(int3(t, 0)), 1 / Inv(t), Seen(s.xy * Size.xy, s.z), s.z); }
    """;
}
