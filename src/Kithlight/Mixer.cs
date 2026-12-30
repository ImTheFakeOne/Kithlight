using System.Collections.Concurrent; using System.Runtime.InteropServices; using Kithlight.Core.Audio; using Kithlight.Game;
namespace Kithlight;

/// <summary>A small Windows audio player for Kithlight's own sounds and music.</summary>
public sealed unsafe class Mixer : IDisposable
{
    [StructLayout(LayoutKind.Sequential, Pack = 1)] struct Format { public ushort Tag, Channels; public uint Rate, Bytes; public ushort Align, Bits, Size; }
    [StructLayout(LayoutKind.Sequential)] struct Header { public nint Data; public uint Length, Recorded; public nint User; public uint Flags, Loops; public nint Next, Reserved; }
    [DllImport("winmm.dll")] static extern int waveOutOpen(out nint h, uint dev, ref Format f, nint cb, nint inst, uint flags); [DllImport("winmm.dll")] static extern int waveOutPrepareHeader(nint h, nint hdr, uint size); [DllImport("winmm.dll")] static extern int waveOutUnprepareHeader(nint h, nint hdr, uint size); [DllImport("winmm.dll")] static extern int waveOutWrite(nint h, nint hdr, uint size); [DllImport("winmm.dll")] static extern int waveOutReset(nint h); [DllImport("winmm.dll")] static extern int waveOutClose(nint h);
    const int N = 1024, Buffers = 4; readonly ConcurrentDictionary<int, float[]> music = new(); readonly ConcurrentDictionary<Sfx, float[]> sfx = new(); readonly ConcurrentQueue<float[]> play = new(); readonly CancellationTokenSource stop = new(); readonly Thread thread; volatile int track; volatile float sfxVol = .5f, musVol = .35f;
    public Mixer(Action<string> log) { Task.Run(() => { foreach (var s in Enum.GetValues<Sfx>()) sfx[s] = Synth.Effect(s.ToString()); for (int i = 1; i <= 3; i++) music[i] = Synth.Music(i); }); thread = new Thread(() => { try { Loop(); } catch (Exception e) { log("Sound is off: " + e.Message); } }) { IsBackground = true, Name = "Kithlight audio" }; thread.Start(); }
    public void Play(Sfx s) { if (sfxVol > .01f && play.Count < 8 && sfx.TryGetValue(s, out var d)) play.Enqueue(d); } public void Music(Track t) => track = (int)t; public void Volume(float s, float m) { sfxVol = s; musVol = m; }
    void Loop()
    {
        var f = new Format { Tag = 1, Channels = 1, Rate = Synth.Rate, Bits = 16, Align = 2, Bytes = Synth.Rate * 2 }; if (waveOutOpen(out var h, 0xFFFFFFFF, ref f, 0, 0, 0) != 0) return; uint hs = (uint)sizeof(Header); var hdr = new nint[Buffers]; for (int i = 0; i < Buffers; i++) { hdr[i] = Marshal.AllocHGlobal(sizeof(Header) + N * 2); var p = (Header*)hdr[i]; *p = new Header { Data = hdr[i] + sizeof(Header), Length = N * 2 }; waveOutPrepareHeader(h, hdr[i], hs); p->Flags |= 1; }
        var live = new List<(float[] D, int At)>(); int now = 0, pos = 0; float fade = 0; var mix = new float[N];
        while (!stop.IsCancellationRequested)
        {
            for (int i = 0; i < Buffers; i++)
            {
                var p = (Header*)hdr[i]; if ((p->Flags & 1) == 0) continue; Array.Clear(mix); while (play.TryDequeue(out var d)) live.Add((d, 0)); for (int k = live.Count - 1; k >= 0; k--) { var (d, at) = live[k]; int n = Math.Min(N, d.Length - at); for (int j = 0; j < n; j++) mix[j] += d[at + j] * sfxVol * .6f; if (at + n >= d.Length) live.RemoveAt(k); else live[k] = (d, at + n); }
                for (int j = 0; j < N; j++) { if (now != track) { fade -= 1f / (Synth.Rate * .5f); if (fade <= 0) { fade = 0; now = track; pos = 0; } } else if (fade < 1) fade += 1f / (Synth.Rate * 1.2f); if (now > 0 && music.TryGetValue(now, out var m)) { mix[j] += m[pos] * fade * musVol * .55f; if (++pos >= m.Length) pos = 0; } } var o = (short*)p->Data; for (int j = 0; j < N; j++) o[j] = (short)(MathF.Tanh(mix[j]) * 32000); p->Flags &= ~1u; waveOutWrite(h, hdr[i], hs);
            }
            Thread.Sleep(5);
        }
        waveOutReset(h); foreach (var x in hdr) { waveOutUnprepareHeader(h, x, hs); Marshal.FreeHGlobal(x); } waveOutClose(h);
    }
    public void Dispose() { stop.Cancel(); thread.Join(1500); }
}
