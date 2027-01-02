// MeadowTest's drawing without a graphics card, and beside it a look at every single plant: what makes it as high and as bright as it is right now.
#include SOFT
// far, rank, height in yalms, up, most, thin, what walkers leave of it, footing, hidden, learned brightness, where on screen (x, y), known, kind of place
extern "C" void lab_probe(const uint* ids, int n, float* to, int each)
{
    Both(64, [&](int k) { for (int i = (long long)n * k / 64; i < (long long)n * (k + 1) / 64; i++) {
        float* o = to + (long long)i * each; Plant p = Read(ids[i]); float far = length(p.At); float thin, low; float2 away, wild; Around_(p, thin, low, away, wild); float high = p.High * .8f; float4 trod = Trodden(p.At.xz); float left = 1;
        if (trod.w > .01f) { float top = PTOP * .86f; left = min(high, max(.05f, 1 - trod.w) * top + max(0, high - top) * (1 - smoothstep(0.f, .25f, trod.w))) / max(high, .001f); }
        float4 s = Screen(p.At); float4 l = Learned(p, ids[i], far); o[0] = far; o[1] = p.Rank; o[2] = high; o[3] = p.Up; o[4] = p.Most; o[5] = saturate(thin * 1.4f - frac(p.Rank) * .4f); o[6] = left * (1 - .78f * trod.z); 
#ifdef STEADY
        float4 f = Foot(ids[i] % uint(LIGHTW), ids[i] / uint(LIGHTW)); o[7] = f.w > 0 ? saturate(f.x / f.w) : 1;
#else
        o[7] = Footing(p.At);
#endif
         o[8] = Hidden(p.At, high * .8f, .14f + .05f * 1.5f) ? 0 : 1; o[9] = l.w; o[10] = s.x / s.w; o[11] = s.w > .2f ? s.y / s.w : 9; o[12] = Light(ids[i] % uint(LIGHTW), ids[i] / uint(LIGHTW)).w; o[13] = p.At.x; o[14] = p.At.y; o[15] = p.At.z;
#ifdef HUB
        o[16] = Away(p.At);
#else
        o[16] = far;
#endif
        } });
}
