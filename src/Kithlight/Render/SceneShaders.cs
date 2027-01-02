namespace Kithlight.Render;

/// <summary>
/// What the graphics card runs when ours is drawn inside the scene, before FFXIV's upscaler. Plants are the same text as ever (MeadowShaders, ThicketShaders): here it is only asked twice, for now and for the
/// picture before, so that wind and footsteps come out as movement too. The camera's share of the movement is worked out from the depth, in Deep.
/// </summary>
static class SceneShaders
{
    /// <summary>A plant's shader that also says how far each corner has moved by itself since the last picture, from -1 to 1 across the screen, seen through that picture's camera. Throws when the text isn't what it was: then ours stays where it is drawn today.</summary>
    public static string Stirred(string plant, string shade)
    {
        return "static float Clock;\n" + Turn(Turn(Turn(plant, "Mid VS(In i)", "Mid Sprout(In i)"), shade, "float4 Shade(Mid i)"), "FogD.z", "Clock", true) + """

        struct Moved { Mid M; float2 Stir : STIR; };
        Moved VS(In i)
        {
            Moved o; Clock = FogD.z; o.M = Sprout(i); o.Stir = float2(0, 0); if (!(o.M.P.w > .05) || Then.x == FogD.z) return o;
            Clock = Then.x; Mid b = Sprout(i); float4 p = mul(float4(o.M.P.xyz, 1), Was), q = mul(float4(b.P.xyz, 1), Was); if (p.w > .05 && q.w > .05) o.Stir = clamp(q.xy / q.w - p.xy / p.w, -.1, .1); return o;
        }
        struct Both { float4 C : SV_Target0; float4 Stir : SV_Target1; };
        [earlydepthstencil] Both PS(Moved i) { Both o; Clock = FogD.z; o.C = Shade(i.M); o.Stir = float4(i.Stir, 0, 1); return o; }
        """;
    }
    static string Turn(string t, string a, string b, bool all = false) { int at = t.IndexOf(a, StringComparison.Ordinal); if (at < 0) throw new InvalidOperationException($"The shader has no \"{a}\""); if (!all && t.IndexOf(a, at + 1, StringComparison.Ordinal) >= 0) throw new InvalidOperationException($"The shader has \"{a}\" twice"); return t.Replace(a, b); }
    /// <summary>The same for a sculpted kith: its parts stand in the list once more as they were in the last picture, from Pad.x on (0: nobody knows, then it is taken to have stood still).</summary>
    public static string StirredSkin(string body) => "static uint Before;\n" + Turn(Turn(Turn(body, "Mid VS(In i)", "Mid Sprout(In i)"), "float4 PS(Mid i, bool front : SV_IsFrontFace, out uint cover : SV_Coverage) : SV_Target", "float4 Shade(Mid i, bool front, out uint cover)"), "Parts[k.Parts + i.J[j]]", "Parts[(Before > 0 ? Before : k.Parts) + i.J[j]]") + """

        struct Moved { Mid M; float2 Stir : STIR; };
        Moved VS(In i)
        {
            Moved o; Before = 0; o.M = Sprout(i); o.Stir = float2(0, 0); Before = (uint)Beasts[i.K].Pad.x; if (Before == 0 || !(o.M.P.w > .05)) return o;
            Mid b = Sprout(i); float4 p = mul(float4(o.M.P.xyz, 1), Was), q = mul(float4(b.P.xyz, 1), Was); if (p.w > .05 && q.w > .05) o.Stir = clamp(q.xy / q.w - p.xy / p.w, -.5, .5); return o;
        }
        struct Both { float4 C : SV_Target0; float4 Stir : SV_Target1; };
        Both PS(Moved i, bool front : SV_IsFrontFace, out uint cover : SV_Coverage) { Both o; o.C = Shade(i.M, front, cover); o.Stir = float4(i.Stir, 0, 1); return o; }
        """;
    public const string MeadowShade = "EARLY float4 PS(Mid i) TARGET", ThicketShade = "[earlydepthstencil] float4 PS(Mid i) : SV_Target";

    /// <summary>Where ours covers half a pixel or more, the scene's own depth and movement become ours.</summary>
    public const string Deep = Shaders.Whole + """
    Texture2DMS<float4, 4> Ours : register(t1); Texture2DMS<float, 4> Near : register(t2); Texture2DMS<float2, 4> Stir : register(t3);
    #ifdef STILL
    struct Both { float Z : SV_Depth; };
    #else
    struct Both { float4 V : SV_Target0; float Z : SV_Depth; };
    #endif
    Both PS(float4 p : SV_Position)
    {
        float a = 0, z = 0; float2 s = float2(0, 0); for (int i = 0; i < 4; i++) { float k = Ours.Load(int2(p.xy), i).a, n = Near.Load(int2(p.xy), i); a += k; if (k > 0 && n > z) { z = n; s = Stir.Load(int2(p.xy), i); } } if (a < 2 || z <= 0) discard;
        Both o; float w = .05 / z; float2 e = p.xy * Size.zw * float2(2, -2) + float2(-1, 1); float4 b = mul(float4((Ray0.xyz + RayX.xyz * e.x + RayY.xyz * e.y) * w + RayO.xyz, 1), Was);
    #ifndef STILL
        float2 d = b.w > .05 ? b.xy / b.w + s - (e - Then.zw * (1 - Then.y)) : float2(0, 0); o.V = float4(d * Motion.xy + Motion.zw, 0, 0);
    #endif
        o.Z = saturate(Lin.x + 1 / (w * Lin.y)); return o;
    }
    """;

    /// <summary>For SceneProof. Spots of a picture, 16 by 9 over the part in use, each one pixel. Expect: instead the movement (from -1 to 1) that standing ground there has, and how far it is.</summary>
    public const string Spots = Shaders.Whole + """
    Texture2D<float4> From : register(t1); StructuredBuffer<float4> Part : register(t2);
    float4 PS(float4 p : SV_Position) : SV_Target
    {
        float2 at = (float2((uint)p.x % 16, (uint)p.x / 16) + .5) / float2(16, 9);
    #ifdef EXPECT
        int2 t = int2(at * Scene.xy); float w = 1 / Inv(t); float2 e = (float2(t) + .5) * Size.zw * float2(2, -2) + float2(-1, 1); float4 b = mul(float4((Ray0.xyz + RayX.xyz * e.x + RayY.xyz * e.y) * w + RayO.xyz, 1), Was); return b.w > .05 ? float4(b.xy / b.w - (e - Then.zw * (1 - Then.y)), w, 1) : float4(0, 0, w, 0);
    #else
        return From.Load(int3(at * Part[0].xy, 0));
    #endif
    }
    """;
}
