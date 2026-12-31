namespace Kithlight.Core.Audio;

/// <summary>Every sound in Kithlight is made here from scratch: plucked strings, soft pads, small bells and drums.</summary>
public static class Synth
{
    public const int Rate = 44100; const float Tau = MathF.Tau;
    static float Midi(float n) => 440 * MathF.Pow(2, (n - 69) / 12);
    static void Pluck(float[] o, float at, float note, float vol, float bright = .5f, float len = 1.6f)
    {
        int s = (int)(at * Rate), n = (int)(len * Rate); float f = Midi(note); int p = Math.Max(2, (int)(Rate / f)); var b = new float[p]; var r = new Rng((long)(note * 100) + s); float lp = 0; for (int i = 0; i < p; i++) { float w = r.Float() * 2 - 1; lp += (w - lp) * (.25f + bright * .6f); b[i] = lp; }
        for (int i = 0; i < n; i++) { int k = i % p; float v = b[k]; b[k] = (v + b[(k + 1) % p]) * .5f * .9965f; o[(s + i) % o.Length] += v * vol * MathF.Min(1, (n - i) / 3000f); }
    }
    static void Tone(float[] o, float at, float note, float len, float vol, float attack, float release, Func<float, float> wave, bool wrap = true, float bend = 0)
    {
        int s = (int)(at * Rate), n = (int)((len + release) * Rate); float ph = 0; for (int i = 0; i < n; i++) { if (!wrap && s + i >= o.Length) return; float t = i / (float)Rate; ph += Midi(note + bend * t) / Rate; ph -= MathF.Floor(ph); float e = MathF.Min(1, t / attack) * (t > len ? MathF.Max(0, 1 - (t - len) / release) : 1); o[(s + i) % o.Length] += wave(ph) * vol * e * e; }
    }
    static float Sine(float p) => MathF.Sin(p * Tau); static float Soft(float p) => MathF.Sin(p * Tau) + .28f * MathF.Sin(p * 2 * Tau) + .10f * MathF.Sin(p * 3 * Tau); static float Reed(float p) => MathF.Sin(p * Tau) + .45f * MathF.Sin(p * 2 * Tau) + .30f * MathF.Sin(p * 3 * Tau) + .14f * MathF.Sin(p * 5 * Tau);
    static void Bell(float[] o, float at, float note, float vol, bool wrap = true, float len = .9f) { foreach (var (m, v) in new[] { (0f, 1f), (12.02f, .5f), (19.1f, .28f), (27.9f, .12f) }) Tone(o, at, note + m, .005f, vol * v, .003f, len * (1 - m * .02f), Sine, wrap); }
    static void Noise(float[] o, float at, float len, float vol, float cut0, float cut1, bool wrap = false, long seed = 1) { int s = (int)(at * Rate), n = (int)(len * Rate); var r = new Rng(seed + s); float lp = 0, lp2 = 0; for (int i = 0; i < n; i++) { if (!wrap && s + i >= o.Length) return; float t = i / (float)n, c = cut0 + (cut1 - cut0) * t; lp += (r.Float() * 2 - 1 - lp) * c; lp2 += (lp - lp2) * c; o[(s + i) % o.Length] += lp2 * vol * (1 - t) * (1 - t) * MathF.Min(1, i / 60f); } }
    static void Drum(float[] o, float at, float vol, float note = 40, bool wrap = true) => Tone(o, at, note, .02f, vol, .002f, .22f, Sine, wrap, -60);
    static float[] Finish(float[] o, float peak) { float m = 1e-6f; foreach (var v in o) m = MathF.Max(m, MathF.Abs(v)); for (int i = 0; i < o.Length; i++) o[i] = MathF.Tanh(o[i] / m * 1.25f) / MathF.Tanh(1.25f) * peak; return o; }

    /// <summary>Short sounds, by the name of the game's Sfx value.</summary>
    public static float[] Effect(string name)
    {
        var o = new float[(int)(Rate * (name is "Bond" or "Evolve" or "Win" or "Stay" ? 1.9f : name is "LanternBright" or "Flicker3" or "BreakFree" or "LanternOpen" or "LevelUp" or "Rest" or "Lose" or "Kindle" ? 1.3f : .55f))]; void B(float t, float n, float v = .5f, float l = .9f) => Bell(o, t, n, v, false, l);
        switch (name)
        {
            case "Click": B(0, 88, .4f, .12f); Noise(o, 0, .02f, .3f, .6f, .3f); break; case "Open": B(0, 76, .4f, .3f); B(.06f, 83, .4f, .35f); break; case "Hit": Drum(o, 0, .9f, 48, false); Noise(o, 0, .14f, 1.6f, .5f, .08f); break; case "WeakSpot": Drum(o, 0, 1, 52, false); Noise(o, 0, .3f, 2.2f, .8f, .06f); B(.03f, 79, .35f, .4f); break;
            case "Step": Noise(o, 0, .12f, .8f, .4f, .2f); Noise(o, .16f, .2f, .6f, .35f, .2f); break;
            case "Soft": Drum(o, 0, .5f, 43, false); Noise(o, 0, .08f, .7f, .2f, .05f); break; case "Cast": Tone(o, 0, 62, .22f, .4f, .05f, .2f, Soft, false, 34); Noise(o, 0, .35f, .7f, .08f, .5f); break; case "Guard": B(0, 67, .5f, .4f); B(.02f, 74, .4f, .45f); break; case "Kindle": Noise(o, 0, .5f, .9f, .05f, .25f); B(.1f, 74, .35f); B(.22f, 78, .35f); B(.34f, 81, .4f); break;
            case "Bond": { int i = 0; foreach (var n in new[] { 69, 73, 76, 81, 85, 88 }) B(i++ * .1f, n, .4f, 1.1f); Tone(o, .55f, 69, .5f, .2f, .1f, .7f, Soft, false); Tone(o, .55f, 76, .5f, .16f, .1f, .7f, Soft, false); break; } case "Faint": Tone(o, 0, 64, .3f, .5f, .02f, .2f, Soft, false, -30); break; case "LevelUp": { int i = 0; foreach (var n in new[] { 74, 78, 81, 86 }) B(i++ * .08f, n, .45f, .8f); break; }
            case "Evolve": { for (int i = 0; i < 12; i++) B(i * .07f, 62 + new[] { 0, 4, 7, 11, 12, 16, 19, 23, 24, 28, 31, 36 }[i], .32f, 1); Tone(o, .7f, 62, .6f, .25f, .2f, .5f, Soft, false); break; } case "Pickup": B(0, 83, .4f, .3f); B(.07f, 90, .45f, .4f); break; case "Rest": { int i = 0; foreach (var n in new[] { 64, 71, 76, 80 }) B(i++ * .14f, n, .35f, 1); break; } case "Alert": B(0, 81, .5f, .18f); B(.11f, 81, .55f, .35f); break;
            case "Win": { foreach (var (t, n) in new[] { (0f, 67f), (.12f, 71), (.24f, 74), (.4f, 79), (.62f, 76), (.76f, 79) }) { B(t, n, .4f, .9f); Tone(o, t, n - 12, .1f, .2f, .01f, .3f, Reed, false); } break; } case "Lose": Tone(o, 0, 62, .28f, .35f, .03f, .2f, Soft, false); Tone(o, .32f, 58, .28f, .35f, .03f, .2f, Soft, false); Tone(o, .64f, 55, .3f, .35f, .03f, .3f, Soft, false); break;
            // The lantern: a flick of paper and a rising whirl, folds springing open, three sways each a step higher and more uneasy, then either a gust or a warm settling chord
            case "LanternThrow": Noise(o, 0, .06f, 1.2f, .7f, .3f); Tone(o, .02f, 57, .26f, .34f, .04f, .2f, Soft, false, 42); Noise(o, .04f, .45f, .7f, .04f, .4f); break;
            case "LanternBright": Noise(o, 0, .06f, 1.2f, .7f, .3f); Tone(o, .02f, 57, .3f, .3f, .04f, .25f, Soft, false, 50); { int i = 0; foreach (var n in new[] { 74, 81, 86, 90, 93, 98 }) B(.05f + i++ * .075f, n, .36f, .9f); } break;
            case "LanternOpen": for (int i = 0; i < 4; i++) Noise(o, i * .045f, .035f, .9f, .75f, .4f, false, 7 + i); B(.16f, 74, .32f, .6f); B(.24f, 81, .3f, .8f); Noise(o, .2f, .8f, .5f, .03f, .3f); break;
            case "Flicker1": case "Flicker2": case "Flicker3": { int k = name[^1] - '1'; float n = 64 + k * 2.5f; Noise(o, 0, .05f, .5f, .5f, .3f); B(0, n + 12, .42f, .4f); Tone(o, .02f, n, .1f + k * .06f, .28f, .02f, .16f, Soft, false, -9); B(.21f, n + 11, .3f, .34f); if (k > 0) Tone(o, .1f, n - 11.9f + k, .2f + k * .1f, .12f + k * .05f, .08f, .2f, Reed, false); if (k == 2) { Drum(o, .52f, .5f, 40, false); Drum(o, .7f, .38f, 40, false); } break; }
            case "BreakFree": Noise(o, 0, .1f, 2, .8f, .4f); Noise(o, .03f, .6f, 1.6f, .55f, .04f); B(0, 78, .35f, .3f); B(.07f, 73, .32f, .35f); B(.15f, 66, .34f, .5f); Tone(o, .05f, 60, .22f, .32f, .01f, .25f, Soft, false, -36); break;
            case "Stay": { int i = 0; foreach (var n in new[] { 62, 69, 74, 78, 81 }) B(i++ * .075f, n, .4f, 1.2f); B(.62f, 86, .42f, 1.2f); B(.62f, 90, .28f, 1.2f); Tone(o, .1f, 50, .9f, .2f, .2f, .7f, Soft, false); Tone(o, .1f, 57, .9f, .16f, .2f, .7f, Soft, false); Tone(o, .4f, 66, .6f, .12f, .2f, .7f, Soft, false); for (int j = 0; j < 3; j++) Noise(o, 1.05f + j * .06f, .04f, .5f, .7f, .4f, false, 3 + j); break; }
            default: Drum(o, 0, .5f, 50, false); break;
        }
        for (int i = 0; i < 600 && i < o.Length; i++) o[^(i + 1)] *= i / 600f; return Finish(o, .8f);
    }

    /// <summary>Looping music: 1 the road, 2 battle, 3 an Elder.</summary>
    public static float[] Music(int track)
    {
        float bpm = track switch { 1 => 84, 2 => 146, _ => 126 }, beat = 60 / bpm; int bars = 16, per = track == 1 ? 3 : 4; var o = new float[(int)(bars * per * beat * Rate)]; var r = new Rng(9001 + track * 77);
        // Chords as root + quality steps, two eight-bar phrases
        (int Root, int[] C)[] ch = track switch
        {
            1 => [(50, [0, 4, 7, 9]), (57, [0, 4, 7, 11]), (55, [0, 4, 7, 14]), (52, [0, 3, 7, 10]), (50, [0, 4, 7, 11]), (47, [0, 3, 7, 10]), (55, [0, 4, 7, 11]), (57, [0, 5, 7, 12])],
            2 => [(45, [0, 3, 7, 12]), (45, [0, 3, 7, 14]), (41, [0, 4, 7, 11]), (43, [0, 4, 7, 12]), (45, [0, 3, 7, 12]), (48, [0, 4, 7, 11]), (50, [0, 3, 7, 10]), (52, [0, 4, 7, 10])],
            _ => [(43, [0, 3, 7, 14]), (39, [0, 4, 7, 11]), (41, [0, 4, 7, 9]), (43, [0, 3, 7, 12]), (48, [0, 3, 7, 10]), (39, [0, 4, 7, 14]), (38, [0, 3, 6, 10]), (50, [0, 4, 7, 10])],
        };
        int[] scale = track switch { 1 => [2, 4, 6, 9, 11], 2 => [9, 11, 0, 2, 4, 7], _ => [7, 9, 10, 0, 2, 3, 5] }; int cur = track == 1 ? 78 : 76; var motif = new List<(float T, int Step)>(); for (int i = 0; i < (track == 1 ? 4 : 6); i++) motif.Add((track == 1 ? new[] { 0f, 1, 1.5f, 2 }[i] : new[] { 0, .75f, 1.5f, 2, 2.75f, 3.5f }[i], r.Range(-2, 2)));
        int Snap(int n) { for (int d = 0; d < 6; d++) { if (scale.Contains(((n + d) % 12 + 12) % 12)) return n + d; if (scale.Contains(((n - d) % 12 + 12) % 12)) return n - d; } return n; }
        for (int bar = 0; bar < bars; bar++)
        {
            float t0 = bar * per * beat; var (root, c) = ch[bar % 8]; bool second = bar >= 8;
            foreach (var s in c.Take(3)) Tone(o, t0, root + 12 + s, per * beat * .8f, track == 1 ? .05f : .035f, .35f, .5f, Soft); 
            if (track == 1)
            {
                Pluck(o, t0, root - 12, .55f, .25f, 2.4f); for (int i = 0; i < 6; i++) Pluck(o, t0 + i * beat / 2 + (i % 2) * .012f, root + 12 + c[new[] { 0, 2, 1, 3, 2, 1 }[(i + bar) % 6]], .26f + (i == 0 ? .08f : 0), .45f); if (second || bar % 2 == 0) foreach (var (mt, st) in motif) { if (r.Percent(16)) continue; cur = Snap(Math.Clamp(cur + st * 2 + (cur > 84 ? -3 : cur < 72 ? 3 : 0), 69, 90)); Bell(o, t0 + mt * beat, cur, second ? .15f : .11f, true, 1.5f); if (second) Tone(o, t0 + mt * beat, cur - 12, beat * .5f, .05f, .05f, .3f, Soft); }
            }
            else
            {
                for (int i = 0; i < 8; i++) { float t = t0 + i * beat / 2; Tone(o, t, root - 12 + (i % 4 == 3 ? 7 : i % 8 == 6 ? 12 : 0), beat * .28f, .20f, .005f, .08f, Reed); Pluck(o, t, root + 12 + c[(i * 3 + bar) % 4] + (second && i % 4 == 2 ? 12 : 0), .20f, .7f, .7f); Noise(o, t, .05f, i % 2 == 1 ? .30f : .16f, .95f, .9f, true, i); }
                Drum(o, t0, .55f); Drum(o, t0 + 2 * beat, .5f); Drum(o, t0 + 2.75f * beat, track == 3 ? .5f : .32f); foreach (var b in new[] { 1, 3 }) { Noise(o, t0 + b * beat, .16f, 1.0f, .55f, .25f, true, b); Drum(o, t0 + b * beat, .2f, 52); } if (track == 3) Bell(o, t0, root + 24, .16f, true, 2.2f);
                foreach (var (mt, st) in motif) { if (r.Percent(second ? 8 : 24)) continue; cur = Snap(Math.Clamp(cur + st * 2 + (cur > 84 ? -4 : cur < 70 ? 4 : 0), 67, 88)); Tone(o, t0 + mt * beat, cur, beat * .42f, .10f, .012f, .14f, Reed); if (second) Bell(o, t0 + mt * beat, cur + 12, .05f, true, .6f); }
            }
        }
        // A little room around it
        int d1 = (int)(.23f * Rate), d2 = (int)(.31f * Rate); var wet = new float[o.Length]; for (int pass = 0; pass < 2; pass++) for (int i = 0; i < o.Length; i++) { int a = (i - d1 + o.Length) % o.Length, b = (i - d2 + o.Length) % o.Length; wet[i] = o[a] * .20f + o[b] * .14f + wet[a] * .30f; } for (int i = 0; i < o.Length; i++) o[i] += wet[i]; return Finish(o, .7f);
    }
}
