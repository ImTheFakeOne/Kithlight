namespace Kithlight.Render;

/// <summary>
/// How sculpted kith look. Surface is compiled twice: for the graphics card, and by tests/ModelSheet as C++ for the pictures sculptors work with.
/// So it is written in the part of HLSL that is both: no swizzles on single numbers, no casts like (float3)0, no `out`, no attributes but FORK and LOOP, and 1.0 rather than 1 where a float is meant.
/// </summary>
static partial class SkinShaders
{
    public const string Surface = """
    // What a pixel of a body is. Places are in yalms. R, Nr and Tr are as the body was sculpted, the others as it stands now.
    struct Surf { float3 N, T, V, R, Nr, Tr, C; float Glow, Gloss, Hair, Mix, Open, Lit, Foot, Time, Dim, High, Small, Ex, Ey, Layer; uint A, B; }; // Small: 1 through the kith's height. Layer: under 0 on the skin itself, else how far up the hair (0 to 1)
    struct Look { float3 Dif, Spec; };

    //                                  rough  shine  wrap  through
    static const float4 TabA[21] = { float4(.70, .030, .25, .05), float4(.60, .028, .35, .25), float4(.33, .038, .30, .25), float4(.76, .024, .40, .10), float4(.80, .024, .50, .15), float4(.66, .026, .40, .12), float4(.52, .034, .12, .00),
        float4(.47, .036, .15, .00), float4(.90, .020, .10, .00), float4(.92, .018, .12, .00), float4(.95, .016, .45, .15), float4(.47, .034, .25, .12), float4(.38, .550, .05, .00), float4(.10, .070, .55, .55),
        float4(.88, .022, .30, .12), float4(.52, .030, .45, .45), float4(.84, .024, .20, .00), float4(.60, .026, .30, .60), float4(.06, .040, .20, .00), float4(.66, .024, .45, .70), float4(.80, .022, .12, .00) };
    //                                  bump   tone   sheen  grain: how many tiles of noise to a yalm
    static const float4 TabB[21] = { float4(.0, .10, .00, 4.), float4(.35, .18, .05, 6.), float4(.30, .20, .05, 5.), float4(.62, .50, .30, 9.), float4(.95, .60, .45, 6.), float4(.80, .42, .22, 5.), float4(.13, .34, .05, 3.4),
        float4(.95, .40, .05, 3.2), float4(1.1, .60, .00, 2.4), float4(1.5, .70, .00, 2.6), float4(1.2, .70, .50, 4.5), float4(.60, .42, .02, 3.5), float4(.22, .22, .00, 5.), float4(.35, .30, .10, 1.6),
        float4(.45, .28, .35, 9.), float4(.40, .32, .10, 3.5), float4(1.2, .50, .00, 2.6), float4(.45, .35, .12, 4.5), float4(.0, .00, .00, 1.), float4(.25, .20, .15, 5.), float4(.40, .36, .00, 3.4) };

    float4 Noise(float3 p, float often, float foot) { return Grain3(p * often, log2(max(foot * often * 64.0, .001))); }
    // Fibres: how far apart the five places lie that are blurred into one along the hair, how much contrast that gets back, soft bumps instead of fine ones, and how much finer the second noise is.
    static const float4 TabC[21] = { float4(0, 0, 0, 2.), float4(0, 0, 0, 2.), float4(0, 0, 0, 2.), float4(.0045, 2.1, 0, .244), float4(.009, 2.1, 0, .317), float4(.006, 2.1, 0, .42), float4(0, 0, 0, 3.),
        float4(0, 0, 0, 2.), float4(0, 0, 0, 3.1), float4(.016, 2.6, 1., 2.7), float4(0, 0, 0, 2.3), float4(.012, 2.1, 0, 1.1), float4(.010, 2.1, 0, .44), float4(0, 0, 0, 2.),
        float4(.003, 2.1, 0, 2.), float4(0, 0, 0, 2.), float4(0, 0, 0, 3.), float4(.008, 2.1, 0, .667), float4(0, 0, 0, 2.), float4(0, 0, 0, 2.), float4(0, 0, 0, 3.3) };

    // How high the surface stands here, 0 to 1. y: how deep in a crack. z: a slow change of tone.
    // Everything is looked up first and only put together differently for each stuff: written out for each, this would take a graphics card's compiler a quarter of a minute.
    float3 Height(uint s, float3 p, float3 t, float foot, float o)
    {
        float4 q = TabC[s]; float a = 0; FORK if (q.x > 0) { LOOP for (int i = -2; i <= 2; i++) { float4 f = Noise(p + t * ((float)i * q.x), s == 5u ? o * 1.5 : o, foot); a += lerp(f.g, f.r, q.z); } a = saturate((a * .2 - .5) * q.y + .5); }
        float4 n = Noise(p, o, foot), m = Noise(s == 11u ? t * dot(p, t) + p * .15 : p, o * q.w, foot); float slow = Noise(p, .9, foot).r, e = 0; float2 h = float2(n.r * .6 + n.g * .4, 0);
        if (s == 3u) h = float2(a * .75 + m.r * .25, 0);
        if (s == 4u) h = float2(a * .5 + m.r * .5, saturate(.42 - m.r) * 1.2);
        if (s == 5u) h = float2(saturate(1.25 - m.b * 1.4) * .7 + a * .3, saturate(m.b * 1.6 - .9));
        if (s == 6u) { e = saturate(.34 - m.b) * 2.0; h = float2(n.r * .80 + m.r * .08 + .1 - e * .10, e * .22); }
        if (s == 7u) { e = smoothstep(.02, .26, n.a); h = float2(e * .8 + n.r * .2, 1.0 - e); }
        if (s == 8u) { e = smoothstep(.0, .10, n.a + (m.r - .5) * .12); h = float2(n.r * .40 + m.r * .30 + m.g * .12 + e * .18, (1.0 - e) * .9); }
        if (s == 9u) h = float2(a * .78 + m.r * .22, saturate(.42 - a) * 2.2);
        if (s == 10u) h = float2(saturate(1.0 - n.b * 1.1) * .6 + m.g * .4, saturate(n.b - .55) * 1.6);
        if (s == 11u) h = float2(a * .5 + m.r * .5, 0);
        if (s == 12u) h = float2(a * .5 + m.r * .5, saturate(.3 - m.r) * 1.5);
        if (s == 13u) h = float2(n.r, 1.0 - smoothstep(.0, .06, n.a));
        if (s == 14u) h = float2(n.g * .5 + a * .5, 0);
        if (s == 16u) { e = smoothstep(.02, .20, n.a + (m.r - .5) * .2); h = float2(e * .6 + m.r * .4, 1.0 - e); }
        if (s == 17u) h = float2(a * .6 + m.r * .4, 0);
        if (s == 20u) h = float2(n.r * .5 + m.r * .3 + m.g * .2, saturate(.3 - m.b) * .9);
        return float3(h.x, h.y, slow);
    }
    // The sky's light, less blue than it is told to us: a clear sky fills shadows, it does not paint them.
    float3 Sky() { float3 a = Amb.rgb * Amb.rgb; float g = dot(a, float3(.3, .55, .15)); return lerp(a, float3(g, g, g), .42); }
    float3 SkyAt(float3 d, float rough) { float3 a = Sky(); float3 sun = SunC.rgb * SunC.rgb; float up = smoothstep(-.10 - rough * .7, .12 + rough * .8, d.y), brim = saturate(1.0 - abs(d.y - .08) / (.22 + rough * .5)); float3 land = a * float3(.34, .34, .20) + sun * float3(.055, .055, .025), sky = a * float3(.92, 1.06, 1.30) + sun * .07; return lerp(land, sky, up) + (a * .30 + sun * .09) * (brim * (1.0 - rough * .6)); }

    // FFXIV's own stuffs seldom pass a saturation of .6. Ours keep their hue and brightness, and only what goes beyond gives way a little. C is linear.
    float3 Worldly(float3 c) { float top = max(c.x, max(c.y, c.z)), least = min(c.x, min(c.y, c.z)), sat = 1.0 - sqrt(saturate(least / max(top, .0001))); float over = saturate((sat - .45) / .55), g = dot(c, float3(.30, .59, .11)); return lerp(c, float3(g, g, g), over * .24); }

    Look LitBy(uint s, Surf x)
    {
        Look o; float4 a = TabA[s], b = TabB[s]; float3 N = x.N, T = x.T, V = x.V, C = Worldly(x.C * x.C); bool fur = s == 3u || s == 4u; float rough = saturate(a.x - x.Gloss * .45), shine = a.y * (1.0 + saturate(x.Gloss) * .6), low = lerp(.80, 1.0, smoothstep(-.02, .40, x.High));
        // The fine shape of it, which dies away when it is smaller than a pixel.
        float3 h, B = cross(N, T); float often = b.w; if (s == 5u || s == 7u) often = x.Hair > .002 ? 1.0 / (x.Hair * 2.0) : b.w * clamp(x.Small * 1.25, .7, 2.8); // scales and small feathers: as large as the sculptor says, or else as the kith is
        float near = saturate(1.5 - x.Foot * often * 22.0), e = max(x.Foot * .8, .0012 + .004 / often); h = float3(.5, 0, .5);
        FORK if (fur && x.Layer >= 0) { float4 n = Noise(x.R + x.Tr * (x.Layer * .01), 1.9, x.Foot); h = float3(.12 + x.Layer * .55 + n.r * .38, saturate(.45 - n.r) * (1.0 - x.Layer), Noise(x.R, .9, x.Foot).r); }
        else
        {   // Here, a little way along the hair, and a little way across it: that gives the slope.
            float3 Br = cross(x.Nr, x.Tr); float2 d = float2(0, 0); int many = near > 0 && b.x > 0 ? 3 : 1; LOOP for (int i = 0; i < many; i++) { float3 g = Height(s, x.R + x.Tr * (i == 1 ? e : 0.0) + Br * (i == 2 ? e : 0.0), x.Tr, x.Foot, often); if (i == 0) h = g; if (i == 1) d.x = g.x - h.x; if (i == 2) d.y = g.x - h.x; }
            float k = b.x * .0105 * near / e / (1.0 + often * .12); N = normalize(N - (T * d.x * (fur ? .35 : 1.0) + B * d.y) * k);
        }
        float tone = (h.x - .5) * b.y * (x.Layer >= 0 ? 1.0 : lerp(.45, 1.0, near)), drift = (h.z - .5) * .9; C *= max(.15, 1.0 + tone * 1.5 + drift * .55 * saturate(b.y * 3.0)); C = lerp(C, C * float3(1.10, .99, .86), saturate(drift) * .7); C = lerp(C, C * float3(.88, .98, 1.10), saturate(-drift) * .7); C *= 1.0 - saturate(h.y) * .62;
        float ao = saturate(x.Open * 1.04), nv = saturate(dot(N, V)), nl = dot(N, Sun.xyz); float3 ao3 = lerp(float3(ao, ao, ao), float3(1, 1, 1), C * ao * .55) * low; float cave = saturate(ao * 1.5 - .05) * x.Lit;
        float3 sun = SunC.rgb * SunC.rgb * 1.08; float wrap = a.z, dif = saturate((nl + wrap) / (1.0 + wrap)); dif *= lerp(1.0, dif, wrap); float3 edge = lerp(float3(1, 1, 1), float3(1.25, .92, .78), saturate(wrap * 1.6) * (1.0 - dif)); // light that has gone a little way through is warmer
        float hemi = .5 + .5 * N.y; float3 a2 = Sky(), sky = lerp(a2 * float3(.50, .43, .35) + sun * .055, a2 * float3(.98, 1.02, 1.10), hemi); float3 light = sky * ao3 + sun * edge * (dif * cave);
        // Leaves, petals, wings and ears let the light from behind come through.
        light += sun * float3(1.05, 1.0, .62) * (a.w * saturate(.25 - nl * .85) * lerp(.35, 1.0, x.Lit) * (.3 + .7 * ao)); o.Dif = C * light;
        float3 H = normalize(Sun.xyz + V); float fres = pow(1.0 - nv, 5.0), vh = saturate(dot(V, H)); o.Spec = float3(0, 0, 0);
        if (fur)
        {   // Hair shines in a band across the way it lies, and its tips catch the light at the edge.
            float th = dot(T, H), sh = sqrt(saturate(1.0 - th * th)); float band = pow(sh, 26.0) * .10 + pow(sh, 90.0) * .07; o.Spec = sun * lerp(C, float3(1, 1, 1), .25) * (band * (.4 + .9 * h.x) * saturate(nl * 1.4 + .25) * cave * (1.0 + x.Gloss));
        }
        else
        {
            // No real surface shines evenly: it is rubbed smooth in places, dusty in others, and full of pores.
            float4 n1 = Noise(x.R, 2.7, x.Foot), n2 = Noise(x.R + x.Tr * .05, 8.5, x.Foot); float dust = saturate(n1.r * 1.7 - .45), pore = saturate((.42 - n2.b) * 3.0) * saturate(1.3 - x.Foot * 260.0); rough = saturate(rough + (dust - .38) * (.40 - .22 * a.w) + (n2.g - .5) * .14 + pore * .22 + saturate(h.y) * .3 + saturate(N.y - .55) * .16); float keep = (1.0 - pore * .55) * (1.0 - .45 * dust * saturate(.3 + N.y)) * (1.0 - .6 * saturate(h.y)); o.Dif *= 1.0 + (dust - .4) * .16 * saturate(b.y * 3.0); shine *= keep;
            rough = saturate(rough + saturate(x.Foot * 42.0 - .12) * .20); // from afar all the small unevenness adds up to a duller shine
            float r2 = max(rough * rough, .012), n = 2.0 / (r2 * r2) - 2.0, nh = saturate(dot(N, H)); float3 f0 = s == 12u ? C * 1.25 : float3(shine, shine, shine); float3 F = f0 + (1.0 - f0) * pow(1.0 - vh, 5.0); o.Spec = sun * F * min((n + 2.0) * .125 * pow(nh, n), 14.0) * (saturate(nl) * cave);
            float3 R = N * (2.0 * dot(N, V)) - V; float smoother = 1.0 - rough; float3 E = f0 + (max(float3(smoother, smoother, smoother) * .75, f0) - f0) * fres; o.Spec += SkyAt(R, rough) * E * (ao * ao * keep * (s == 12u ? 1.4 : 1.8)); if (s == 12u) o.Dif *= .30;
            if (s == 6u) { o.Dif *= 1.0 - .22 * fres; float3 hue = .5 + .5 * cos(float3(0, 2.1, 4.2) + nv * 5.0 + h.z * 2.0); o.Spec += SkyAt(R, .4) * hue * (.030 * (1.0 - nv) * ao); } // the faint bloom on a beetle's back
            if (s == 13u) { // ice: bright where it is thin, deep where it is thick, and something glints inside
                float3 in_ = normalize(V * -.7 - N * .5); float g = Noise(x.R + x.Nr * -.03 + x.Tr * (dot(in_, T) * .05), 3.0, x.Foot).a; float thin = pow(1.0 - nv, 2.0); o.Dif = C * light * (.45 + .55 * thin) + C * (sky + sun * .35 * x.Lit) * (.35 * thin + .30 * smoothstep(.35, .0, g) * ao); }
        }
        // Down, cloth and moss catch light on all the ends that stand up along the edge.
        float fuzz = b.z * pow(1.0 - nv, 2.6); o.Spec += lerp(C, float3(1, 1, 1), .10) * (sky * (.5 + .5 * N.y) * ao + sun * (saturate(nl * .7 + .45) * cave * .55)) * (fuzz * 1.25);
        return o;
    }
    Look EyeLook(Surf x)
    {
        Look o; float2 q = float2(x.Ex, x.Ey); float r = length(q), big = max(x.Mix, .05), w = max(x.Foot * 12.0, .03); float3 C = x.C * x.C; float ang = atan2(q.y, q.x); float fib = Grain3(float3(cos(ang) * .45, sin(ang) * .45, r * .25 + .3), 1.0).r;
        float iris = 1.0 - smoothstep(big - w, big + w, r), rim = smoothstep(big * .72, big, r); float3 c = C * (.55 + .95 * fib) * (1.0 - rim * .75) * (1.0 + .7 * saturate(-q.y / big)); float p = 0;
        if (x.B == 0u) p = 1.0 - smoothstep(big * .44 - w, big * .44 + w, r); if (x.B == 1u) { float y = abs(q.y) / (big * .86); p = 1.0 - smoothstep(-w, w, abs(q.x) - big * .24 * sqrt(saturate(1.0 - y * y)) + (y > 1.0 ? 1.0 : 0.0)); } if (x.B == 2u) { float y = abs(q.x) / (big * .84); p = 1.0 - smoothstep(-w, w, abs(q.y) - big * .28 * sqrt(saturate(1.0 - y * y)) + (y > 1.0 ? 1.0 : 0.0)); }
        c = lerp(c, float3(.004, .004, .006), p); float3 white = lerp(float3(.030, .022, .020), C, .05); c = lerp(white, c, iris); float shade = .35 + .65 * smoothstep(.85, .10, q.y); float3 a2 = Sky(), sun = SunC.rgb * SunC.rgb;
        float nl = saturate(dot(x.N, Sun.xyz) * .7 + .3); o.Dif = c * (a2 * .9 + sun * nl * lerp(.35, 1.0, x.Lit)) * (shade * lerp(.6, 1.0, x.Open)) + C * (iris * (1.0 - p) * x.Glow * (1.0 - x.Dim * .6) * (.6 + .6 * fib));
        // The wet skin over it: the sun, and the bright part of the sky as a small window.
        float3 H = normalize(Sun.xyz + x.V); float n = pow(saturate(dot(x.N, H)), 260.0) * 5.0 * lerp(.25, 1.0, x.Lit); float3 win = normalize(normalize(Sun.xyz * .5 + float3(0, 1.1, 0)) + x.V); float k = smoothstep(.962, .985, dot(x.N, win)); float fres = pow(1.0 - saturate(dot(x.N, x.V)), 4.0);
        o.Spec = sun * n * .6 + (a2 * 1.25 + sun * .25) * (k * .60) + SkyAt(x.N, .2) * (fres * .35); return o;
    }
    // Light leaving the surface, where 1 is white paper by day.
    float3 Surface(Surf x)
    {
        Look o; if (x.A == 18u) o = EyeLook(x); else { float m = x.A == x.B ? 0.0 : smoothstep(.30, .70, x.Mix); int many = m > 0.0 && m < 1.0 ? 2 : 1; o.Dif = float3(0, 0, 0); o.Spec = float3(0, 0, 0); LOOP for (int i = 0; i < many; i++) { Look p = LitBy(i == 1 || m >= 1.0 ? x.B : x.A, x); float w = many == 1 ? 1.0 : i == 1 ? m : 1.0 - m; o.Dif += p.Dif * w; o.Spec += p.Spec * w; }
            // What glows does so from within: hottest where one looks straight in, dying towards its edges and under its own crust.
            float g = saturate(x.Glow * (1.0 - x.Dim * .62)); FORK if (g > .01) {
                float3 c = x.C * x.C; bool coal = x.A == 16u && x.B == 16u; float4 n = Noise(x.R, coal ? 2.1 : 3.0, x.Foot), n2 = Noise(x.R, 13.0, x.Foot); float beat = 1.0 + .10 * sin(x.Time * 2.1 + x.R.y * 6.0 + x.R.z * 4.0), nv = saturate(dot(x.N, x.V));
                float crust = coal ? smoothstep(.02, .30, n.a + (n2.r - .5) * .22) : .75 + .25 * n.r, heat = saturate(g * (.30 + .85 * n.r + .25 * n2.r) * (.42 + .68 * nv) * lerp(.30, 1.0, crust) * beat * 1.18);
                float3 deep = c * c * .8 + c * .12, hot = lerp(c, float3(1, .93, .78), .45) * 1.9, burn = lerp(deep, c * 1.25, smoothstep(.12, .58, heat)); burn = lerp(burn, hot, smoothstep(.60, 1.02, heat)); float own = smoothstep(.02, .45, g) * (coal ? lerp(.55, 1.0, smoothstep(.10, .40, heat)) : 1.0); o.Dif = lerp(o.Dif, burn, own); o.Spec *= 1.0 - own * .75; } }
        return o.Dif + o.Spec;
    }
    // Back to colours as they look on screen; the brightest are held back softly instead of cut.
    float3 Seen3(float3 c) { c = sqrt(max(c, float3(0, 0, 0))); float knee = .74; float3 over = max(c - knee, float3(0, 0, 0)); return min(c, float3(knee, knee, knee)) + (1.0 - knee) * (1.0 - exp(over * (-1.0 / (1.0 - knee)))); }

    // Hair near by is drawn in layers, each a little further out. This says whether there is still hair at this height (0 skin, 1 the tips).
    float Hairs(float3 r, float3 t, uint s, float height, float foot)
    {
        // Fine strands, drawn out the way they lie, that stand in loose locks; some are longer than others.
        float often = s == 4u ? 17.0 : 27.0, lod = log2(max(foot * often * 30.0, .001)), lie = .62 / (often * 16.0); float4 n = Grain3(r * often, lod); float dot_ = min(n.b, min(Grain3((r + t * lie) * often, lod).b, Grain3((r - t * lie) * often, lod).b)); float4 m = Grain3((r + t * (height * .010)) * (often * .16), 0);
        float tall = saturate(.34 + .50 * n.g + .55 * (m.r - .25)); float thick = (s == 4u ? .60 : .56) * sqrt(saturate(1.0 - height / max(tall, .05))); return thick - dot_ * 1.15;
    }
    """;
}
