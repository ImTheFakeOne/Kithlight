using Kithlight.Core.Models; using static Kithlight.Sculpting.Sculpt;
namespace Kithlight.Sculpting;

public static class Cindrick
{
    // Drafted from our concept sculpt by Drafts/draft.py. Units: 24 to a yalm of the concept.
    [Kith(27)] public static void Make(Sculpt s)
    {
        var rust = new Coat(Stuff.Skin, 0xD36B34, 0x8F3324, Gloss: .26f); // 210D12 451619 69221E 8F3324 B34B2B D36B34 EB9249 FABC72 FFE0A8
        var char_ = new Coat(Stuff.Skin, 0x7D412F, 0x4C2423, Gloss: .24f); // 130B10 24131A 3A1C1F 4C2423 623029 7D412F 9E5B3C C38358 E8B283
        var wing = new Coat(Stuff.Chitin, 0x724633, 0x482926, Gloss: .12f); // 160D12 2A171B 371E20 482926 5C362C 724633 8B5B3D A8774E C99A68
        var eye = new Coat(Stuff.Ember, 0x2E2430, Gloss: 0, Glow: .9f); // 0B0910 100C14 1A141D 2E2430 54424C
        var amber = new Coat(Stuff.Ember, 0xE79A2C, Gloss: 0, Glow: .9f); // A8551C A8551C E79A2C FFD56A
        var glint = new Coat(Stuff.Ember, 0xFFFFFF, Gloss: 0, Glow: .9f); // CFE0E6 E8F3F2 FFFFFF
        var ember = new Coat(Stuff.Ember, 0xFFCC63, Gloss: 0, Glow: .9f); // 4A1118 8F2219 C13B1A E65F1E FA8729 FFAB3E FFCC63 FFE48D FFF3B8
        var flame = new Coat(Stuff.Ember, 0xFFCE5E, Gloss: 0, Glow: .9f); // 8A2318 D8481C F87A23 FFA732 FFCE5E FFF0A0

        // Joints: see docs/SCULPT.md. Everything hangs on "root" until you say otherwise.

        s.Use("body");
        s.Loft([V(0, 8.6f, -14.5f), V(0, 9, -11), V(0, 9.4f, -5), V(0, 9.8f, 1.5f), V(0, 10.2f, 5)], [1.2f, 3.4f, 4.5f, 4.7f, 3.6f], [1.2f, 3.1f, 4.2f, 4.4f, 3.6f], rust); // cricket.py:27 cindrick, painted there
        s.Use("wing-1");
        s.Loft([V(1.6f, 13, 3), V(2.54f, 13.62f, -2.53f), V(2.7f, 12.75f, -8.85f), V(2, 12.2f, -12.8f)], [2.2f, 3.4f, 3, .7f], [1.5f, 1.9f, 1.3f, .3f], wing).Pair(); // cricket.py:35 cindrick, painted there
        s.Use("wing1");
        s.Use("saddle");
        s.Loft([V(0, 10.6f, 1.6f), V(0, 10.8f, 3.4f), V(0, 10.8f, 7), V(0, 10.4f, 8.4f)], [4.7f, 5.4f, 5, 4.2f], [4.5f, 5.2f, 4.9f, 4], char_, sq: 2.3f); // cricket.py:37 cindrick, painted there
        s.Use("head");
        s.Loft([V(0, 11, 7.4f), V(0, 11.5f, 9.4f), V(0, 11.1f, 12), V(0, 10.1f, 13.9f), V(0, 8.6f, 14.5f)], [3.9f, 4.6f, 4.5f, 3.4f, 1.7f], [4, 4.9f, 4.8f, 3.6f, 1.8f], rust, sq: 2.2f); // cricket.py:43 cindrick, painted there
        s.Use("hind-1");
        s.Loft([V(-3.78f, 8.19f, -2.53f), V(-4.9f, 11.24f, -4.87f), V(-5.98f, 14.2f, -7.13f), V(-7.2f, 17.5f, -9.67f)], [1.4f, 2, 1.45f, .8f], [1.9f, 3.3f, 2.1f, 1], rust, up: V(0, .3f, 1)).Light(.03f); // cricket.py:60 cindrick, painted there
        s.Use("flame");
        s.Loft([V(-7.2f, 18.3f, -9.67f), V(-7.2f, 19.91f, -9.67f), V(-7.49f, 22.87f, -9.67f)], [.63f, .86f, .1f], null, flame, up: V(0, 0, 1)); // cricket.py:16 flame, painted there
        s.Loft([V(-7.83f, 18.3f, -9.67f), V(-7.64f, 19.3f, -9.67f), V(-8.15f, 20.54f, -9.67f)], [.63f, .86f, .1f], null, flame, up: V(0, 0, 1)); // cricket.py:16 flame, painted there
        s.Loft([V(-6.57f, 18.3f, -9.67f), V(-6.36f, 19.43f, -9.67f), V(-6.62f, 20.86f, -9.67f)], [.63f, .86f, .1f], null, flame, up: V(0, 0, 1)); // cricket.py:16 flame, painted there
        s.Use("hind1");
        s.Loft([V(3.8f, 8.13f, -2.61f), V(4.9f, 11.74f, -4.72f), V(5.98f, 15.31f, -6.8f), V(7.2f, 19.3f, -9.13f)], [1.4f, 2, 1.45f, .8f], [1.9f, 3.3f, 2.1f, 1], rust, up: V(0, .3f, 1)).Light(.03f); // cricket.py:60 cindrick, painted there
        s.Use("rest");
        s.Alone(s.Loft([V(-.9f, 9, -13.4f), V(-2.4f, 9.8f, -16.8f), V(-3.6f, 11.06f, -20.2f)], [.52f, .34f, .16f], null, char_)); // cricket.py:28 cindrick
        s.Alone(s.Loft([V(.9f, 9, -13.4f), V(2.4f, 9.8f, -16.8f), V(3.6f, 11.74f, -20.2f)], [.52f, .34f, .16f], null, char_)); // cricket.py:28 cindrick
        s.Alone(s.Loft([V(-1.6f, 7.8f, 13.6f), V(0, 7.4f, 14.7f), V(1.6f, 7.8f, 13.6f)], [.8f, 1.2f, .8f], [1, 1.3f, 1], char_).Light(.05f)); // cricket.py:44 cindrick
        s.Alone(s.Ball(V(3.55f, 11.3f, 12.35f), V(1.53f, 1.53f, 1.53f), eye).Pair()); // parts.py:12 eye
        s.Alone(s.Ball(V(3.88f, 11.36f, 12.61f), V(1.31f, 1.22f, 1.31f), amber).Light(-.1f).Pair()); // parts.py:13 eye
        s.Alone(s.Ball(V(4.17f, 11.42f, 12.95f), V(.97f, 1.05f, .97f), eye).Light(-.5f).Pair()); // parts.py:13 eye
        s.Alone(s.Ball(V(4.5f, 12.21f, 13.24f), V(.43f, .43f, .43f), glint).Pair()); // parts.py:14 eye
        s.Alone(s.Loft([V(-1.5f, 7.6f, 13.9f), V(-2.2f, 6.2f, 15), V(-1.6f, 4.75f, 15.6f)], [.5f, .42f, .35f], null, char_).Light(.1f)); // cricket.py:46 cindrick
        s.Alone(s.Loft([V(-1.3f, 13.5f, 14), V(-2.6f, 17, 17), V(-4.27f, 20.87f, 17.4f), V(-6.14f, 23.3f, 14)], [.75f, .5f, .42f, .42f], null, char_, up: V(0, 0, 1)).Light(.1f)); // cricket.py:48 cindrick
        s.Alone(s.Ball(V(-6.14f, 23.3f, 14), V(.95f, 1.05f, .95f), ember).Light(-.1f)); // cricket.py:48 cindrick
        s.Alone(s.Loft([V(1.5f, 7.6f, 13.9f), V(2.2f, 6.2f, 15), V(1.6f, 5.25f, 15.6f)], [.5f, .42f, .35f], null, char_).Light(.1f)); // cricket.py:46 cindrick
        s.Alone(s.Loft([V(1.3f, 13.5f, 14), V(2.6f, 17, 17), V(4.93f, 21.53f, 17.4f), V(7.46f, 25.5f, 14)], [.75f, .5f, .42f, .42f], null, char_, up: V(0, 0, 1)).Light(.1f)); // cricket.py:48 cindrick
        s.Alone(s.Ball(V(7.46f, 25.5f, 14), V(.95f, 1.05f, .95f), ember).Light(-.1f)); // cricket.py:48 cindrick
        s.Alone(s.Loft([V(2.8f, 8, 6.2f), V(4.4f, 8.12f, 7.65f), V(5.99f, 7.65f, 9.1f)], [.95f, 1.05f, .7f], null, char_, up: V(0, 0, 1)).Light(.04f).Pair()); // cricket.py:56 cindrick
        s.Alone(s.Loft([V(5.99f, 7.65f, 9.1f), V(6.84f, 3.3f, 10.24f), V(7.4f, .4f, 11)], [.68f, .55f, .4f], null, char_, up: V(0, 0, 1)).Light(.02f).Pair()); // cricket.py:56 cindrick
        s.Alone(s.Ball(V(5.99f, 7.65f, 9.1f), V(.8f, .8f, .8f), ember).Light(-.35f).Pair()); // cricket.py:56 cindrick
        s.Alone(s.Loft([V(7.4f, .4f, 11), V(8.35f, .3f, 12.29f)], [.42f, .17f], null, char_).Pair()); // cricket.py:56 cindrick
        s.Alone(s.Loft([V(2.8f, 8, 2.2f), V(4.92f, 8.12f, 1.96f), V(7.03f, 7.65f, 1.72f)], [.95f, 1.05f, .7f], null, char_, up: V(0, 0, 1)).Light(.04f).Pair()); // cricket.py:56 cindrick
        s.Alone(s.Loft([V(7.03f, 7.65f, 1.72f), V(8.45f, 3.3f, .99f), V(9.4f, .4f, .5f)], [.68f, .55f, .4f], null, char_, up: V(0, 0, 1)).Light(.02f).Pair()); // cricket.py:56 cindrick
        s.Alone(s.Ball(V(7.03f, 7.65f, 1.72f), V(.8f, .8f, .8f), ember).Light(-.35f).Pair()); // cricket.py:56 cindrick
        s.Alone(s.Loft([V(9.4f, .4f, .5f), V(10.82f, .3f, -.23f)], [.42f, .17f], null, char_).Pair()); // cricket.py:56 cindrick
        s.Alone(s.Ball(V(-7.2f, 17.5f, -9.67f), V(1.2f, 1.2f, 1.3f), ember).Light(-.18f)); // cricket.py:61 cindrick
        s.Alone(s.Loft([V(-7.2f, 17.5f, -9.67f), V(-7.4f, 9, -11.87f), V(-7.6f, .5f, -14.08f)], [.72f, .66f, .5f], null, char_, up: V(0, 0, 1)).Light(.08f)); // cricket.py:61 cindrick
        s.Alone(s.Loft([V(-7.34f, 11.38f, -11.26f), V(-7.36f, 10.89f, -12.93f)], [.36f, .04f], null, char_).Light(.14f)); // cricket.py:63 cindrick
        s.Alone(s.Loft([V(-7.42f, 8.32f, -12.05f), V(-7.44f, 7.83f, -13.73f)], [.36f, .04f], null, char_).Light(.14f)); // cricket.py:63 cindrick
        s.Alone(s.Loft([V(-7.49f, 5.26f, -12.84f), V(-7.51f, 4.77f, -14.52f)], [.36f, .04f], null, char_).Light(.14f)); // cricket.py:63 cindrick
        s.Alone(s.Loft([V(-7.55f, 2.54f, -13.55f), V(-7.57f, 2.05f, -15.23f)], [.36f, .04f], null, char_).Light(.14f)); // cricket.py:63 cindrick
        s.Alone(s.Loft([V(-7.6f, .5f, -14.08f), V(-7.81f, .5f, -11.49f)], [.5f, .35f], null, char_, up: V(0, 1, .01f)).Light(.05f)); // cricket.py:64 cindrick
        s.Alone(s.Ball(V(7.2f, 19.3f, -9.13f), V(1.2f, 1.2f, 1.3f), ember).Light(-.18f)); // cricket.py:61 cindrick
        s.Alone(s.Loft([V(7.2f, 19.3f, -9.13f), V(7.4f, 9.9f, -10.53f), V(7.6f, .5f, -11.92f)], [.72f, .66f, .5f], null, char_, up: V(0, 0, 1)).Light(.08f)); // cricket.py:61 cindrick
        s.Alone(s.Loft([V(7.34f, 12.53f, -10.14f), V(7.36f, 11.86f, -11.75f)], [.36f, .04f], null, char_).Light(.14f)); // cricket.py:63 cindrick
        s.Alone(s.Loft([V(7.42f, 9.15f, -10.64f), V(7.43f, 8.48f, -12.25f)], [.36f, .04f], null, char_).Light(.14f)); // cricket.py:63 cindrick
        s.Alone(s.Loft([V(7.49f, 5.76f, -11.14f), V(7.51f, 5.09f, -12.76f)], [.36f, .04f], null, char_).Light(.14f)); // cricket.py:63 cindrick
        s.Alone(s.Loft([V(7.55f, 2.76f, -11.59f), V(7.57f, 2.09f, -13.2f)], [.36f, .04f], null, char_).Light(.14f)); // cricket.py:63 cindrick
        s.Alone(s.Loft([V(7.6f, .5f, -11.92f), V(7.91f, .5f, -9.34f)], [.5f, .35f], null, char_, up: V(0, 1, .01f)).Light(.05f)); // cricket.py:64 cindrick
    }
}
