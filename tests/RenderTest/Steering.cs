using System.Numerics; using System.Runtime.InteropServices; using Kithlight.Render; using TerraFX.Interop.DirectX; using TerraFX.Interop.Windows;
/// <summary>The picture's own camera, taken out of the game's constants on the card: with it ours stands where the picture has it, although the processor tells of another.</summary>
static unsafe partial class Program
{
    /// <summary>The game's constants: 1 KB in a vertex slot, written anew for every pass, as games do.</summary>
    sealed class Constants : IDisposable
    {
        public ID3D11Buffer* B; public const int Slot = 3, At = 96; public static CameraPlace Place(bool turned = false, bool zero = false) => new(0, Slot, At, turned, zero, 0);
        public Constants() { B = Gpu.Buffer(rig.D, 1024, Gpu.Constant, null, 0, true); }
        public void Put(Matrix4x4 m, bool turned = false) { if (turned) m = Matrix4x4.Transpose(m); D3D11_MAPPED_SUBRESOURCE map; Gpu.Check(rig.C->Map((ID3D11Resource*)B, 0, D3D11_MAP.D3D11_MAP_WRITE_DISCARD, 0, &map), "Map"); new Span<float>(map.pData, 256).Fill(.37f); *(Matrix4x4*)((byte*)map.pData + At) = m; rig.C->Unmap((ID3D11Resource*)B, 0); var b = B; rig.C->VSSetConstantBuffers(Slot, 1, &b); }
        public void Dispose() => B->Release();
    }
    /// <summary>A camera as the game has it, moved by part of a texel.</summary>
    static Matrix4x4 Nudged(Matrix4x4 m, Vector2 by) { m.M11 += by.X * m.M14; m.M21 += by.X * m.M24; m.M31 += by.X * m.M34; m.M41 += by.X * m.M44; m.M12 += by.Y * m.M14; m.M22 += by.Y * m.M24; m.M32 += by.Y * m.M34; m.M42 += by.Y * m.M44; return m; }
    static (float Mean, int Far) Apart(Vector4[] a, Vector4[] b) { double s = 0; int n = 0; for (int i = 0; i < a.Length; i++) { float d = (Vector3.Abs(new Vector3(a[i].X, a[i].Y, a[i].Z) - new Vector3(b[i].X, b[i].Y, b[i].Z)) is var v) ? MathF.Max(v.X, MathF.Max(v.Y, v.Z)) : 0; s += d; if (d > .06f) n++; } return ((float)(s / a.Length), n); }

    static void Steers(WorldRenderer r)
    {
        ExactCamera x; try { x = new ExactCamera(rig.D); } catch (Exception e) { Ok(false, "the exact camera: " + e.Message); return; } using var game = new Constants(); int told = 0; SceneCamera read = default; x.Found = (c, _, _, _) => { told++; read = c; };
        // The picture is drawn with `real`. The processor only knows the camera of the frame before, a turn of more than a degree and a step back.
        var real = new Shot(day, new(1.6f, 2.5f, 8.6f), new(.7f, .75f, -1.2f), ss: 1); var old = new Shot(day, new(1.66f, 2.5f, 8.7f), new(.95f, .8f, -1.2f), ss: 1); var texel = new Vector2(.37f, -.29f); var nudge = new Vector2(texel.X * 2 / W, -texel.Y * 2 / H); var z = real.Depth(jitter: texel); var flat = real.Depth();
        WorldFrame Kiths() { var f = Frame(day); Add(f, day, 1, -.9f, 1.6f, .3f); Add(f, day, 8, 2.6f, .6f, -.5f); Add(f, day, 5, -4.1f, .2f, .9f); Add(f, day, 21, 3.25f, -5.2f, -.2f); Add(f, day, 26, -1.5f, -5f, .3f); Add(f, day, 30, 5.9f, -2.1f, -.6f); Add(f, day, 12, 1.75f, 1.2f, -.2f); f.Rings.Add(new RingDraw { Centre = Home + new Vector3(-.9f, 0, 1.6f), Inner = .62f, Outer = .72f, Alpha = .85f, Colour = new(1, .85f, .45f) }); return f; }
        var f = Kiths(); r.Ready(f); SceneCamera Of(in Matrix4x4 m) { SceneCamera.From(m, out var c); return c; }
        Vector4[] Draw(ID3D11Texture2D* depth, in Matrix4x4 known, Action? before = null, bool exact = true)
        {
            var pic = real.Picture(); var cam = Of(known); var all = new SceneCamera[CameraChoice.Choices]; Array.Fill(all, cam); rig.Finish(); x.Begin(rig.C); before?.Invoke(); x.Knows(known, cam, all); r.Nudge = cam.Jitter; r.Exact = exact ? x : null; bool ok = rig.Draw(r, pic, depth, real.Size(1), true, cam.ViewProj with { M13 = known.M13, M23 = known.M23, M33 = known.M33, M43 = known.M43 }, cam.Eye, f); r.Exact = null; r.Nudge = default; if (!ok || x.Trouble is not null) Ok(false, $"steering draws: {r.Problem} {x.Trouble}"); var px = rig.Read(pic); Free((nint)pic); return px;
        }
        var truth = Draw(z, Nudged(real.Cam.VP, nudge), exact: false); var plain = real.Picture(); var bare = rig.Read(plain); Free((nint)plain); int due = Apart(truth, bare).Far; var late = Draw(z, old.Cam.VP, exact: false); var lag = Apart(late, truth); Ok(due > 5000 && lag.Far > 3000, $"a camera one picture late: {lag.Far} pixels are wrong, of {due} that are ours"); Save("steer_late.png", late, W);
        foreach (var (name, turned, zero) in new[] { ("as it is", false, false), ("stored the other way round", true, false) })
        {
            var px = Draw(z, old.Cam.VP, () => { game.Put(Nudged(real.Cam.VP, nudge), turned); x.Take(rig.C, Constants.Place(turned, zero), 0); game.Put(old.Cam.VP, turned); /* what is written later mustn't matter */ }); var a = Apart(px, truth); Ok(a.Far <= 60 && a.Mean < .0006f, $"the picture's own camera, {name}: {a.Far} pixels differ from the truth, {a.Mean:F5} in the mean"); if (!turned) Save("steer_exact.png", px, W);
        }
        {   // From the eye: the turn is right, and the step back stays.
            var turnedOnly = new Shot(day, new(1.6f, 2.5f, 8.6f), new(.95f, .8f, -1.2f), ss: 1); var m = Nudged(Matrix4x4.CreateTranslation(real.Cam.Eye) * real.Cam.VP, nudge); var px = Draw(z, turnedOnly.Cam.VP, () => { game.Put(m); x.Take(rig.C, Constants.Place(false, true), 0); }); var a = Apart(px, truth); Ok(a.Far <= 60, $"a camera made for a world round the eye: {a.Far} pixels differ from the truth");
        }
        {   // Several passes, and some have something else there.
            var px = Draw(z, old.Cam.VP, () => { game.Put(Matrix4x4.Identity); x.Take(rig.C, Constants.Place(), 0); game.Put(Nudged(real.Cam.VP, nudge)); x.Take(rig.C, Constants.Place(), 1); game.Put(Matrix4x4.CreateLookAt(Home + new Vector3(0, 50, 0), Home, Vector3.UnitX) * Matrix4x4.CreateOrthographic(40, 40, 1, 100)); x.Take(rig.C, Constants.Place(), 2); game.Put(Matrix4x4.CreateScale(float.NaN)); x.Take(rig.C, Constants.Place(), 3); }); Ok(Apart(px, truth).Far <= 60, $"found among the sun's, nothing's and nonsense: {Apart(px, truth).Far} pixels differ");
            var without = Draw(z, old.Cam.VP, exact: false); px = Draw(z, old.Cam.VP, () => { game.Put(Matrix4x4.Identity); x.Take(rig.C, Constants.Place(), 0); game.Put(Matrix4x4.CreateScale(float.NaN)); x.Take(rig.C, Constants.Place(), 1); }); Ok(px.AsSpan().SequenceEqual(without), "when none makes sense the processor's camera stands, to the last bit"); px = Draw(z, old.Cam.VP); Ok(px.AsSpan().SequenceEqual(without), "and when there was nothing to copy");
            px = Draw(z, old.Cam.VP, () => { ID3D11Buffer* no = null; rig.C->VSSetConstantBuffers(Constants.Slot, 1, &no); x.Take(rig.C, Constants.Place(), 0); var small = Gpu.Buffer(rig.D, 64, Gpu.Constant, null, 0, true); rig.C->VSSetConstantBuffers(Constants.Slot, 1, &small); x.Take(rig.C, Constants.Place(), 1); small->Release(); }); Ok(px.AsSpan().SequenceEqual(without) && x.Trouble is null, "no constants there, or too few: the same");
        }
        {   // Both agree: then nothing may change, not by rounding either.
            var m = Nudged(real.Cam.VP, nudge); var px = Draw(z, m, () => { game.Put(m); x.Take(rig.C, Constants.Place(), 0); }); var a = Apart(px, truth); int any = 0; for (int i = 0; i < px.Length; i++) if (px[i] != truth[i]) any++; Ok(a.Far == 0 && any < 200, $"when both cameras are one: {any} pixels differ at all, {a.Far} visibly");
        }
        {   // The depth is nudged, the picture is not.
            var still = Draw(flat, real.Cam.VP, exact: false); var wise = Apart(Draw(z, Nudged(real.Cam.VP, nudge), exact: false), still); var blind = Apart(Draw(z, real.Cam.VP, exact: false), still); Ok(wise.Mean < blind.Mean * .8f, $"edges under a nudge of {texel.X}, {texel.Y} texels: {wise.Mean:F6} off when it is known, {blind.Mean:F6} when not ({wise.Far} and {blind.Far} pixels)");
        }
        {   // What is read back, and the game's state.
            int had = told; var m = Nudged(real.Cam.VP, nudge); for (int i = 0; i < 8; i++) Draw(z, old.Cam.VP, () => { game.Put(m, true); x.Take(rig.C, Constants.Place(true), 0); }); rig.Finish(); x.Begin(rig.C); Ok(told >= had + 8 && SceneCamera.Apart(read, Of(m)) < 1e-4f && Vector2.Distance(read.Jitter, nudge) < 2e-5f && x.Drift > .01f && x.Missing == 0, $"read back: {told - had} of 8, nudge {read.Jitter} for {nudge}, off by {x.Drift:F3}");
            var b = Gpu.Compile("RWBuffer<float4> A : register(u0); Buffer<float4> B : register(t1); [numthreads(1,1,1)] void CS() { A[0] = B[0]; }", "CS", "cs_5_0"); ID3D11ComputeShader* cs = null; Gpu.Check(rig.D->CreateComputeShader(b->GetBufferPointer(), b->GetBufferSize(), null, &cs), "cs"); b->Release(); var tex = Gpu.Texture(rig.D, 64, 64, DXGI_FORMAT.DXGI_FORMAT_R8G8B8A8_UNORM, Gpu.Shader | 0x80); var sv = Gpu.View(rig.D, tex, DXGI_FORMAT.DXGI_FORMAT_R8G8B8A8_UNORM); var tex2 = Gpu.Texture(rig.D, 64, 64, DXGI_FORMAT.DXGI_FORMAT_R8G8B8A8_UNORM, Gpu.Shader | 0x80); ID3D11UnorderedAccessView* uv = null; Gpu.Check(rig.D->CreateUnorderedAccessView((ID3D11Resource*)tex2, null, &uv), "uav");
            var pic = real.Picture(); var v = Gpu.TargetView(rig.D, pic, DXGI_FORMAT.DXGI_FORMAT_R8G8B8A8_UNORM); rig.C->ClearState(); game.Put(m); rig.C->CSSetShader(cs, null, 0); rig.C->CSSetShaderResources(1, 1, &sv); rig.C->CSSetShaderResources(2, 1, &sv); uint keep = 0; rig.C->CSSetUnorderedAccessViews(1, 1, &uv, &keep); rig.C->OMSetRenderTargets(1, &v, null); x.Begin(rig.C); x.Take(rig.C, Constants.Place(), 0); var cam = Of(old.Cam.VP); var all = new SceneCamera[CameraChoice.Choices]; Array.Fill(all, cam); x.Knows(old.Cam.VP, cam, all); r.Exact = x; var was = rig.State(); r.Draw(rig.C, v, z, real.Size(1), true, old.Cam.VP, cam.Eye, f); r.Exact = null; var now = rig.State(); var odd = was.Keys.Union(now.Keys).Where(k => was.GetValueOrDefault(k) != now.GetValueOrDefault(k)).ToList(); Ok(odd.Count == 0 && was.ContainsKey("cs0"), $"the game's state is put back, its compute shader and what that reads and writes too ({string.Join(", ", odd)})"); rig.C->ClearState(); Free((nint)cs, (nint)sv, (nint)uv, (nint)tex, (nint)tex2, (nint)v, (nint)pic);
        }
        {   // CameraProof and ExactCamera together, as WorldLayer has them: found while turning, then followed.
            using var proof = new CameraProof(rig.D); var made = new List<SceneCamera>(); int seenAt = -1; for (int n = 0; n < 60 && seenAt < 0; n++)
            {
                Matrix4x4 At(int s) => new Cam(Home + new Vector3(1.6f, 2.5f, 8.6f), Home + new Vector3(.7f + s * .1f, .75f, -1.2f), W, H).VP; var three = new[] { Of(At(n)), Of(At(n - 1)), Of(At(n - 2)) }; rig.Finish(); proof.Read(rig.C); game.Put(Nudged(At(n - 1), nudge)); for (int pass = 0; pass < 12; pass++) if (proof.Sample(rig.C, pass, three)) break; if (proof.Place is not null) seenAt = n;
            }
            Ok(proof.Place is { } p && p.Alike(Constants.Place()) && Vector2.Distance(proof.RealJitter, nudge) < 2e-5f && seenAt < 40, $"the place is found by itself after {seenAt} turning frames: {proof.Place}, {proof.Found} of {proof.Taken} looks"); rig.C->ClearState();
        }
        x.Dispose(); Free((nint)z, (nint)flat);
    }
}
