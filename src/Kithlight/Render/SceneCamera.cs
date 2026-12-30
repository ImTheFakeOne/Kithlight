using System.Numerics;
namespace Kithlight.Render;

/// <summary>How distance becomes depth: depth = A / w + B, where w is the distance ahead of the camera. Near is 1 and far is 0 when reversed.</summary>
public readonly record struct DepthLaw(float A, float B)
{
    public bool Reversed => A > 0;
    public float Near => Reversed ? A / (1 - B) : -A / B;
    /// <summary>0 or less: there is no far end.</summary>
    public float Far => Reversed ? (B == 0 ? 0 : -A / B) : (B == 1 ? 0 : A / (1 - B));
    public bool Sane => float.IsFinite(A + B) && A != 0 && Near is > .005f and < 10 && (Far <= 0 || Far > 50 || !float.IsFinite(Far));
    public static DepthLaw Of(in Matrix4x4 vp) { Vector3 c = new(vp.M14, vp.M24, vp.M34), z = new(vp.M13, vp.M23, vp.M33); float b = Vector3.Dot(z, c) / c.LengthSquared(); if (MathF.Abs(b) < 1e-6f) b = 0; return new(vp.M43 - b * vp.M44, b); }
    public static DepthLaw OfProjection(in Matrix4x4 p) => new(p.M43, p.M33 / p.M34);
    public static DepthLaw OfPlanes(float near, float far, bool standard, bool finite) => standard ? finite ? new(-near * far / (far - near), far / (far - near)) : new(-near, 1) : finite ? new(near * far / (far - near), -near / (far - near)) : new(near, 0);
    public Matrix4x4 PutInto(Matrix4x4 vp) { vp.M13 = B * vp.M14; vp.M23 = B * vp.M24; vp.M33 = B * vp.M34; vp.M43 = B * vp.M44 + A; return vp; }
}

/// <summary>One camera: the matrix from the world to the screen without upscaler jitter, and the point it looks from.</summary>
public readonly record struct SceneCamera(Matrix4x4 ViewProj, Vector3 Eye, Vector2 Jitter)
{
    public Vector3 Ahead => Vector3.Normalize(new(ViewProj.M14, ViewProj.M24, ViewProj.M34));

    /// <summary>
    /// Upscalers and DLAA nudge the camera by part of a pixel each frame. The finished picture no longer has the nudge, so ours mustn't either.
    /// A nudge adds a little of w to x and y. Without it x, y and w look in directions at right angles to each other, so whatever part of
    /// x lies along w is the nudge. Large ones are left alone: that would be a camera made off-centre on purpose.
    /// </summary>
    public static bool From(Matrix4x4 m, out SceneCamera cam)
    {
        cam = default; Vector3 a = new(m.M11, m.M21, m.M31), b = new(m.M12, m.M22, m.M32), c = new(m.M14, m.M24, m.M34); float cc = c.LengthSquared();
        if (!float.IsFinite(m.M11 + m.M12 + m.M13 + m.M14 + m.M21 + m.M22 + m.M23 + m.M24 + m.M31 + m.M32 + m.M33 + m.M34 + m.M41 + m.M42 + m.M43 + m.M44) || cc is < .9f or > 1.1f || a.LengthSquared() < 1e-3f || b.LengthSquared() < 1e-3f) return false;
        var j = new Vector2(Vector3.Dot(a, c), Vector3.Dot(b, c)) / cc; if (MathF.Abs(j.X) > .02f) j.X = 0; if (MathF.Abs(j.Y) > .02f) j.Y = 0;
        m.M11 -= j.X * m.M14; m.M21 -= j.X * m.M24; m.M31 -= j.X * m.M34; m.M41 -= j.X * m.M44; m.M12 -= j.Y * m.M14; m.M22 -= j.Y * m.M24; m.M32 -= j.Y * m.M34; m.M42 -= j.Y * m.M44; a -= j.X * c; b -= j.Y * c;
        // The eye is the one point that projects to x = y = w = 0.
        float det = Vector3.Dot(a, Vector3.Cross(b, c)); if (MathF.Abs(det) < 1e-6f) return false; var eye = (Vector3.Cross(b, c) * -m.M41 + Vector3.Cross(c, a) * -m.M42 + Vector3.Cross(a, b) * -m.M44) / det;
        if (!float.IsFinite(eye.X + eye.Y + eye.Z)) return false; cam = new(m, eye, j); return true;
    }

    /// <summary>The same camera in a world moved so that it stands at zero, as some games draw.</summary>
    public SceneCamera AtZero() => this with { ViewProj = Matrix4x4.CreateTranslation(Eye) * ViewProj, Eye = default };

    /// <summary>How far apart two cameras draw the same things, as a part of half the screen. 0.001 is about a pixel.</summary>
    public static float Apart(in SceneCamera p, in SceneCamera q)
    {
        var f = p.Ahead; var side = Vector3.Normalize(Vector3.Cross(f, MathF.Abs(f.Y) > .9f ? Vector3.UnitX : Vector3.UnitY)); var up = Vector3.Cross(side, f); float worst = 0;
        for (int i = 0; i < 4; i++) { var at = p.Eye + f * (i < 2 ? 5 : 20) + side * ((i & 1) == 0 ? 2 : -2) + up * (i is 1 or 2 ? 1 : -1); var u = Vector4.Transform(new Vector4(at, 1), p.ViewProj); var v = Vector4.Transform(new Vector4(at, 1), q.ViewProj); if (v.W < .1f || u.W < .1f) return 10; worst = MathF.Max(worst, Vector2.Distance(new Vector2(u.X, u.Y) / u.W, new Vector2(v.X, v.Y) / v.W)); }
        return float.IsFinite(worst) ? worst : 10;
    }
}

/// <summary>
/// Which of the game's cameras the picture was really drawn with. The choices are the camera as it stands now, the one at the last
/// Present, and the one before. CameraProof reads the matrix the graphics card used, and Judge votes for the choice that equals it.
/// Until enough votes are in, "now" is used.
/// </summary>
public sealed class CameraChoice
{
    public const int Choices = 3; public static readonly string[] Names = ["this frame's", "the last frame's", "the one before that"];
    readonly int[] votes = new int[Choices]; int total; public int Best { get; private set; } public bool Settled { get; private set; } public int Votes => total; public int Agree => votes[Best]; /// <summary>Set by hand from the chat command, for finding out.</summary>
    public int Forced = -1; public int Use => Forced >= 0 ? Forced : Best;
    /// <summary>Looks through a block of shader constants, whichever way round matrices are stored in it, for the camera of one of the choices.</summary>
    public bool Search(ReadOnlySpan<float> data, ReadOnlySpan<SceneCamera> choices, out SceneCamera real, out DepthLaw law)
    {
        real = default; law = default; if (choices.Length == 0) return false; Span<SceneCamera> atZero = stackalloc SceneCamera[choices.Length]; for (int i = 0; i < choices.Length; i++) atZero[i] = choices[i].AtZero();
        for (int at = 0; at + 16 <= data.Length; at += 4) for (int turned = 0; turned < 2; turned++)
        {
            var d = data.Slice(at, 16); var c = turned == 0 ? new Vector3(d[3], d[7], d[11]) : new Vector3(d[12], d[13], d[14]); if (!(c.LengthSquared() is > .98f and < 1.02f)) continue;
            var m = new Matrix4x4(d[0], d[1], d[2], d[3], d[4], d[5], d[6], d[7], d[8], d[9], d[10], d[11], d[12], d[13], d[14], d[15]); if (turned == 1) m = Matrix4x4.Transpose(m); if (!SceneCamera.From(m, out var cam)) continue;
            bool zero = cam.Eye.LengthSquared() < 1 && choices[0].Eye.LengthSquared() > 9; if (!Judge(cam, zero ? atZero : choices)) continue; real = cam; law = DepthLaw.Of(m); return true;
        }
        return false;
    }
    /// <summary>The real matrix beside the choices of that moment. True if it is one of them at all.</summary>
    public bool Judge(in SceneCamera real, ReadOnlySpan<SceneCamera> choices)
    {
        int best = -1; float low = float.MaxValue, second = float.MaxValue; for (int i = 0; i < choices.Length; i++) { float d = SceneCamera.Apart(real, choices[i]); if (d < low) { second = low; low = d; best = i; } else if (d < second) second = d; }
        if (best < 0 || low > 4e-4f) return false; if (second < 2e-3f || second < low * 5) return true; // The camera is still, so the choices look alike and say nothing.
        votes[best]++; total++; int top = 0; for (int i = 1; i < Choices; i++) if (votes[i] > votes[top]) top = i; if (total >= 3) Best = top; if (total >= 12) Settled = true; return true;
    }
}

/// <summary>Finds the part of the depth texture the scene fills, in texels. Dynamic resolution and upscalers leave the rest unused.</summary>
public static class SceneSize
{
    public static (Vector2 Size, string From) Pick(int texW, int texH, Vector2 drawn, Vector2 actual, Vector2 resolution, int renderHeight, int screenW, int screenH)
    {
        if (texW <= 0 || texH <= 0 || screenW <= 0 || screenH <= 0) return (new(Math.Max(1, texW), Math.Max(1, texH)), "nothing to go by"); float shape = (float)screenW / screenH;
        // A rounded width or height is up to a pixel off, which matters for the shape of a small picture.
        bool Fits(Vector2 s) => float.IsFinite(s.X + s.Y) && s.X >= 64 && s.Y >= 64 && s.X <= texW + .5f && s.Y <= texH + .5f && MathF.Abs(s.X - s.Y * shape) <= 2 + s.X * .01f;
        if (Fits(drawn)) return (drawn, "the scene's viewport"); if (Fits(actual)) return (actual, "the texture's used size"); if (Fits(resolution)) return (resolution, "the game's resolution"); var byHeight = new Vector2(MathF.Round(renderHeight * shape), renderHeight); if (Fits(byHeight)) return (byHeight, "the render height"); return (new(texW, texH), "the whole texture");
    }
}
