namespace Kithlight.Render;

/// <summary>What only the graphics card needs of sculpted kith. The look itself is SkinShaders.Surface.</summary>
static partial class SkinShaders
{
    /// <summary>Looking up the sun's view of near kith: sixteen squares on one sheet.</summary>
    const string Shade = """
    Texture2D<float> Cast : register(t4); SamplerComparisonState CastS : register(s13);
    float3 SunSide() { return normalize(cross(float3(.01, 1, 0), Sun.xyz)); }
    static const float2 Ring[8] = { float2(.92, .30), float2(-.30, .92), float2(-.92, -.30), float2(.30, -.92), float2(.38, .44), float2(-.44, .38), float2(-.38, -.44), float2(.44, -.38) };
    float Shaded(float3 p, int tile, float4 ball, float soft, float give)
    {
        float3 x = SunSide(), y = cross(Sun.xyz, x), d = p - ball.xyz; float2 uv = float2(dot(d, x), dot(d, y)) / ball.w * .5 + .5; float z = min(.5 - (dot(d, Sun.xyz) + give) / ball.w * .5, .9998); /* ground further from the sun than the sheet reaches lies behind whatever is on it, and behind nothing where it is empty */ if (any(abs(uv - .5) > .495)) return 1; float2 cell = float2((uint)tile % 4, (uint)tile / 4), at = (cell + uv) * .25, lo = (cell + .004) * .25, hi = (cell + .996) * .25;
        float s = Cast.SampleCmpLevelZero(CastS, at, z) * 2; [unroll] for (int i = 0; i < 8; i++) s += Cast.SampleCmpLevelZero(CastS, clamp(at + Ring[i] * (soft / 2048.0), lo, hi), z); return s * .1;
    }
    """;

    /// <summary>Is somebody standing in a tree's or a house's shade? The finished picture knows: ground round the feet that is much darker than ground in this sun would be. Only places as far away as the feet are asked, and where too few are left the answer is no.</summary>
    public const string Under = Shaders.Whole + """
    struct Foot { float2 From, At; float Size, W, P0, P1; }; StructuredBuffer<Foot> Feet : register(t1); Texture2D<float4> Ground : register(t2);
    float Lum(float3 c) { return dot(c, float3(.3, .55, .15)); }
    float4 PS(float4 p : SV_Position) : SV_Target
    {
        Foot f = Feet[(uint)p.x]; if (f.Size < 4 || Lin.z == 0) return 1; float sum = 0, n = 0; [loop] for (int i = 0; i < 49; i++) { float2 o = floor((float2((uint)i % 7, (uint)i / 7) + .5) / 7 * f.Size), px = f.At + o; float w = 1 / Inv(int2((px + .5) * Size.zw * Scene.xy)); if (abs(w - f.W) > .30 + .05 * f.W) continue; float3 c = Ground.Load(int3(f.From + o, 0)).rgb; c = clamp(c, 0, 4); sum += Lin.w == 0 ? Lum(c) : sqrt(Lum(c)); n++; }
        if (n < 8) return 1; float open = sqrt(.12 * (Lum(Amb.rgb * Amb.rgb) + Lum(SunC.rgb * SunC.rgb) * 1.08 * max(Sun.y, .25))); return lerp(1, smoothstep(.40, .74, sum / n / max(open, .02)), saturate((n - 8) / 10));
    }
    """;

    /// <summary>What only the graphics card needs: bending at the joints, layers of hair, levels melting into one another.</summary>
    public const string Body = "#define FORK [branch]\n#define LOOP [loop]\nTexture3D<float4> GrainT : register(t3); SamplerState GrainS : register(s12);\nfloat4 Grain3(float3 p, float lod) { return GrainT.SampleLevel(GrainS, p, lod); }\n" + Surface + Shade + """
    struct Beast { float Alpha, Flash, Dim, Time; float3 FlashC; float InvH; float Prismatic, Elder, From, To; uint Parts; int Tile; float Fur, Layers; float4 Ball; float Small; float3 Pad; };
    struct Part { float4 X, Y, Z; };
    Texture2D<float> UnderT : register(t5); StructuredBuffer<Beast> Beasts : register(t1); StructuredBuffer<Part> Parts : register(t2);
    struct In { float3 P : P; float4 N : N; float4 T : T; float4 C : C; uint4 M : M; uint4 J : J; float4 W : W; uint K : K; uint Shell : SV_InstanceID; };
    struct Mid { float4 Pos : SV_Position; centroid float4 P : P; centroid float3 N : N; centroid float3 T : T; centroid float4 R : R; centroid float3 Nr : O; centroid float3 Tr : Q; centroid float4 C : C; centroid float4 X : X; nointerpolation uint4 K : K; nointerpolation float Sunny : S; };

    Mid VS(In i)
    {
        Beast k = Beasts[i.K]; float4 a = 0, b = 0, c = 0; [unroll] for (int j = 0; j < 4; j++) { Part m = Parts[k.Parts + i.J[j]]; a += m.X * i.W[j]; b += m.Y * i.W[j]; c += m.Z * i.W[j]; }
        float4 q = float4(i.P, 1); float3 p = float3(dot(a, q), dot(b, q), dot(c, q)); Mid o; o.N = normalize(float3(dot(a.xyz, i.N.xyz), dot(b.xyz, i.N.xyz), dot(c.xyz, i.N.xyz))); o.T = float3(dot(a.xyz, i.T.xyz), dot(b.xyz, i.T.xyz), dot(c.xyz, i.T.xyz)); float layer = -1;
    #ifdef HAIR
        layer = 1 - i.Shell / k.Layers; /* from the tips down */
        float len = i.T.w * i.T.w * .25 * k.Fur * length(a.xyz); p += normalize(o.N * (1 - .55 * layer) + normalize(o.T + 1e-5) * (.35 + .75 * layer)) * (len * layer);
    #endif
        o.Pos = mul(float4(p, 1), VP); o.P = float4(p, o.Pos.w); o.R = float4(i.P, layer); o.Nr = i.N.xyz; o.Tr = i.T.xyz; o.C = i.C; o.X = float4(i.M.z / 255.0, i.M.w / 255.0, i.N.w, i.T.w); o.K = uint4(i.K, i.M.x & 127, i.M.y, i.M.x >> 7);
        o.Sunny = k.Tile >= 0 ? UnderT.Load(int3(k.Tile, 0, 0)) : 1; o.Pos.z = .05; return o; // our own depth: 1 near, 0 far away
    }
    float Grainy(float2 p) { return frac(52.9829189 * frac(dot(floor(p), float2(.06711056, .00583715)))); }
    float3 Shift(float3 c) { float g = dot(c, float3(.3, .5, .2)); return saturate(lerp(float3(g, g, g), float3(c.y * .35 + c.z * .75, c.x * .55 + c.z * .45, c.x * .75 + c.y * .45), 1.35) + .03); }
    float4 PS(Mid i, bool front : SV_IsFrontFace, out uint cover : SV_Coverage) : SV_Target
    {
        cover = 15; if (!front && i.K.w == 0) discard; Beast k = Beasts[i.K.x]; float chance = Grainy(i.Pos.xy); if (chance < k.From || chance >= k.To) discard;
        Surf x; float foot = i.P.w / FogD.w * k.Small; x.R = i.R.xyz; x.Layer = i.R.w; x.A = i.K.y; x.B = i.K.z; x.Mix = i.X.x; x.Hair = i.X.w * i.X.w; x.Nr = normalize(i.Nr); x.Tr = normalize(i.Tr - x.Nr * dot(i.Tr, x.Nr) + 1e-6);
    #ifdef HAIR
        uint st = x.Mix > .5 ? x.B : x.A; float hair = Hairs(x.R, x.Tr, st, x.Layer, foot), wide = max(fwidth(hair), .02); if (st != 3u && st != 4u || x.Hair * k.Fur < .003) discard; float much = saturate(hair / wide + .5); cover = much > .875 ? 15 : much > .625 ? 7 : much > .375 ? 5 : much > .125 ? 1 : 0; if (cover == 0) discard;
    #endif
        float seen = Seen(i.Pos.xy, i.P.w); if (seen <= 0) discard;
        x.V = -normalize(i.P.xyz); x.N = normalize(i.N); if (!front) { x.N = -x.N; x.Nr = -x.Nr; } x.T = normalize(i.T - x.N * dot(i.T, x.N) + 1e-6); x.C = i.C.rgb; x.Glow = i.C.a; x.Open = i.X.y; x.Gloss = x.A == 18u ? 0 : i.X.z; x.Ex = i.X.z; x.Ey = i.X.w; x.Foot = foot; x.Time = k.Time; x.Dim = k.Dim; x.High = i.R.y * k.InvH; x.Small = k.InvH;
        if (x.Layer >= 0) x.Open *= .50 + .50 * x.Layer; else if (k.Fur > 0 && x.A != 18u && x.Hair > .004 && (x.A == 3u || x.A == 4u || x.B == 3u || x.B == 4u)) x.Open *= lerp(1, .5, k.Fur);
        x.Lit = 1; [branch] if (k.Tile >= 0) x.Lit = Shaded(i.P.xyz + x.N * (k.Ball.w * .022), k.Tile, k.Ball, 1.6, k.Ball.w * .012); x.Lit *= lerp(.22, 1, i.Sunny);
        if (k.Prismatic > 0) x.C = Shift(x.C); if (k.Elder > 0) x.C = lerp(x.C, float3(1.05, .86, .48) * (dot(x.C, float3(.3, .59, .11)) * .8 + .22), .38);
        // A zone darkens more at night than the light we are told of has it, and Amb already says so; what glows is not dimmed.
        float3 c = Surface(x); float rim = pow(1 - saturate(dot(x.N, x.V)), 3);
        if (k.Prismatic > 0) { float h = dot(x.N, x.V) * 4 + x.High * 3 + k.Time * .8; float3 hue = .5 + .5 * cos(h + float3(0, 2.1, 4.2)); c += hue * hue * (rim * .55 + .03) * Amb.w; } if (k.Elder > 0) c += float3(1, .62, .18) * rim * .40 * Amb.w;
        c = Seen3(c); c = lerp(saturate(Fogged(c, i.P.w)), k.FlashC, saturate(k.Flash)); float al = k.Alpha * seen; return float4(c * al, al);
    }
    """;

    /// <summary>A near kith as the sun sees it, into its square of the sheet.</summary>
    public const string Sunward = """
    struct Square { float4 Ball; uint Parts; uint3 Pad; }; struct Part { float4 X, Y, Z; }; StructuredBuffer<Square> Squares : register(t1); StructuredBuffer<Part> Parts : register(t2);
    float4 VS(float3 P : P, uint4 J : J, float4 W : W, uint K : K) : SV_Position
    {
        Square k = Squares[K]; float4 q = float4(P, 1); float3 p = 0; [unroll] for (int j = 0; j < 4; j++) { Part m = Parts[k.Parts + J[j]]; p += float3(dot(m.X, q), dot(m.Y, q), dot(m.Z, q)) * W[j]; } float3 x = normalize(cross(float3(.01, 1, 0), Sun.xyz)), y = cross(Sun.xyz, x), d = (p - k.Ball.xyz) / k.Ball.w; return float4(dot(d, x), -dot(d, y), .5 - dot(d, Sun.xyz) * .5, 1);
    }
    """;

    /// <summary>How bright the ground round somebody is where the sun does reach it: the brighter part of a hundred places. 0 where too few can be seen.</summary>
    public const string Open = Shaders.Whole + Shaders.Bright + """
    StructuredBuffer<float4> Spots : register(t1);
    float4 PS(float4 p : SV_Position) : SV_Target
    {
        float4 s = Spots[(uint)p.x]; if (s.w <= 0 || Lin.z == 0) return 0; float v[100]; float sum = 0, n = 0;
        [loop] for (int i = 0; i < 100; i++)
        {
            v[i] = -1; float2 g = ((float2((uint)i % 10, (uint)i / 10) + .5) / 5 - 1) * s.w; float4 c = mul(float4(s.xyz + float3(g.x, 0, g.y), 1), VP); if (c.w < .3) continue; float2 px = (c.xy / c.w * float2(.5, -.5) + .5) * Size.xy; if (any(px < 3) || any(px > Size.xy - 3)) continue;
            if (abs(1 / Inv(int2(px * Size.zw * Scene.xy)) - c.w) > .30 + .05 * c.w) continue; float b = 0; [loop] for (int j = 0; j < 4; j++) b += Look(Ground.Load(int3(px + float2((uint)j % 2, (uint)j / 2) * 3 - 1.5, 0)).rgb) * .25; v[i] = b; sum += b; n++;
        }
        if (n < 8) return 0; float mean = sum / n, most = 0, m = 0; [loop] for (int q = 0; q < 100; q++) if (v[q] >= mean) { most += v[q]; m++; } return most / max(m, 1);
    }
    """;

    /// <summary>That shadow on the ground, into the mask.</summary>
    public const string Ground = Shade + """
    struct Fall { float4 Rect, Ball; float3 At; float Alpha; float Reach, Tall; int Tile; float Pad; }; Texture2D<float> UnderT : register(t5); Texture2D<float> OpenT : register(t6); StructuredBuffer<Fall> Falls : register(t1);
    struct Mid { float4 Pos : SV_Position; nointerpolation uint K : K; nointerpolation float2 Sunny : S; };
    Mid VS(uint v : SV_VertexID, uint k : SV_InstanceID) { float4 r = Falls[k].Rect; Mid o; int3 t = int3(Falls[k].Tile, 0, 0); o.Sunny = float2(UnderT.Load(t), sqrt(saturate(OpenT.Load(t) * .5))); o.Pos = float4(v & 1 ? r.z : r.x, v & 2 ? r.w : r.y, .5, 1); o.K = k; return o; }
    """ + Shaders.Place + """
    float4 PS(Mid i) : SV_Target
    {
        Fall q = Falls[i.K]; float2 px = i.Pos.xy; float3 p = Place(px, q.At.y); float h = abs(p.y - q.At.y); if (h > q.Tall) discard; float3 d = p - q.Ball.xyz; if (length(d - Sun.xyz * dot(d, Sun.xyz)) > q.Ball.w * 1.02) discard; float up = Upright(px, p, q.At.y); if (up <= 0) discard;
        // Crisp by the feet and softer further off, as shadows are.
        float off = saturate(length(p.xz - q.At.xz) / max(q.Reach, .01)); float s = 1 - Shaded(p, q.Tile, q.Ball, 2.0 + 7.0 * off, q.Ball.w * .01); float k = s * up * q.Alpha * lerp(.10, 1, i.Sunny.x) * (1 - .45 * off) * (1 - smoothstep(.5, 1, h / q.Tall)); if (k < .003) discard; return float4(k, 0, i.Sunny.y, 0);
    }
    """;
}
