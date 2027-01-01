using Kithlight.Core.Models; using static Kithlight.Sculpting.Sculpt;
namespace Kithlight.Sculpting;

public static class Emberjack
{
    // Drafted from our concept sculpt by Drafts/draft.py. Units: 24 to a yalm of the concept.
    [Kith(28)] public static void Make(Sculpt s)
    {
        var forge = new Coat(Stuff.Skin, 0xC2532C, 0x7B241E, Gloss: .28f); // 1B0A10 381016 56181A 7B241E 9F3724 C2532C E17B3C F6AB5F FFD899
        var jet = new Coat(Stuff.Skin, 0x764334, 0x3F2122, Gloss: .26f); // 0F090E 1C1016 2B171C 3F2122 582F29 764334 9B6248 C68E68 EEBF96
        var cinder = new Coat(Stuff.Skin, 0x724432, 0x432625, Gloss: .14f); // 120A10 21131A 301B1F 432625 59332B 724432 8F5A3E AF7851 CF9C6C
        var eye = new Coat(Stuff.Ember, 0x2E2430, Gloss: 0, Glow: .9f); // 0B0910 100C14 1A141D 2E2430 54424C
        var amber = new Coat(Stuff.Ember, 0xE79A2C, Gloss: 0, Glow: .9f); // A8551C A8551C E79A2C FFD56A
        var glint = new Coat(Stuff.Ember, 0xFFFFFF, Gloss: 0, Glow: .9f); // CFE0E6 E8F3F2 FFFFFF
        var ember = new Coat(Stuff.Ember, 0xFFCC63, Gloss: 0, Glow: .9f); // 4A1118 8F2219 C13B1A E65F1E FA8729 FFAB3E FFCC63 FFE48D FFF3B8
        var flame = new Coat(Stuff.Ember, 0xFFCE5E, Gloss: 0, Glow: .9f); // 8A2318 D8481C F87A23 FFA732 FFCE5E FFF0A0

        // Joints: see docs/SCULPT.md. Everything hangs on "root" until you say otherwise.

        s.Use("body");
        s.Loft([V(0, 13.72f, -26.9f), V(0, 15.8f, -19.67f), V(0, 18.92f, -7.29f), V(0, 21.44f, 2.15f), V(0, 23.07f, 7.17f)], [1.55f, 4.39f, 5.8f, 6.06f, 4.64f], [1.62f, 4.18f, 5.67f, 5.94f, 4.86f], forge, up: V(0, .98f, -.2f)); // cricket.py:27 cindrick, painted there
        s.Use("wing-1");
        s.Loft([V(2.4f, 26.59f, 3.4f), V(3.81f, 25.28f, -7.75f), V(4.05f, 21.46f, -20.01f), V(3, 19.07f, -27.68f)], [3.3f, 5.1f, 4.5f, 1.05f], [2.25f, 2.85f, 1.95f, .45f], cinder, up: V(0, .98f, -.2f)).Pair(); // cricket.py:35 cindrick, painted there
        s.Use("wing1");
        s.Use("saddle");
        s.Loft([V(0, 22.65f, 2.05f), V(0, 23.48f, 4.64f), V(0, 24.55f, 9.93f), V(0, 24.38f, 12.11f)], [7.33f, 8.42f, 7.8f, 6.55f], [7.42f, 8.58f, 8.08f, 6.6f], jet, up: V(0, .98f, -.2f), sq: 2.3f); // cricket.py:37 cindrick, painted there
        s.Use("head");
        s.Loft([V(0, 25.82f, 10.84f), V(0, 26.62f, 13.57f), V(0, 26.21f, 17.18f), V(0, 24.94f, 19.85f), V(0, 22.9f, 20.76f)], [5.85f, 6.9f, 6.75f, 5.1f, 2.55f], [6, 7.35f, 7.2f, 5.4f, 2.7f], forge, up: V(0, 1, -.04f), sq: 2.2f); // cricket.py:43 cindrick, painted there
        s.Loft([V(3.45f, 29.86f, 15.1f), V(5.8f, 29.12f, 17.34f), V(4.97f, 27.3f, 20.17f)], [.75f, 1.2f, .3f], [.6f, .75f, .22f], forge).Light(.14f).Pair(); // cricket.py:46 cindrick
        s.Use("hind-1");
        s.Loft([V(-5.74f, 17.89f, -3.26f), V(-7.34f, 22.51f, -8.93f), V(-8.98f, 27.22f, -14.71f), V(-10.8f, 32.48f, -21.17f)], [2.1f, 3, 2.17f, 1.2f], [2.85f, 4.95f, 3.15f, 1.5f], forge, up: V(0, .3f, 1)).Light(.03f); // cricket.py:60 cindrick, painted there
        s.Use("flame");
        s.Loft([V(-10.8f, 33.68f, -21.17f), V(-10.8f, 36.62f, -21.17f), V(-11.39f, 42.02f, -21.17f)], [1.28f, 1.74f, .15f], null, flame, up: V(0, 0, 1)); // cricket.py:16 flame, painted there
        s.Loft([V(-12.08f, 33.68f, -21.17f), V(-11.69f, 35.51f, -21.17f), V(-12.71f, 37.78f, -21.17f)], [1.28f, 1.74f, .15f], null, flame, up: V(0, 0, 1)); // cricket.py:16 flame, painted there
        s.Loft([V(-9.52f, 33.68f, -21.17f), V(-9.1f, 35.74f, -21.17f), V(-9.62f, 38.36f, -21.17f)], [1.28f, 1.74f, .15f], null, flame, up: V(0, 0, 1)); // cricket.py:16 flame, painted there
        s.Loft([V(10.8f, 36.48f, -20.91f), V(10.8f, 39.42f, -20.91f), V(10.21f, 43.62f, -20.91f)], [1.28f, 1.74f, .15f], null, flame, up: V(0, 0, 1)); // cricket.py:16 flame, painted there
        s.Loft([V(9.52f, 36.48f, -20.91f), V(9.91f, 38.31f, -20.91f), V(8.89f, 40.34f, -20.91f)], [1.28f, 1.74f, .15f], null, flame, up: V(0, 0, 1)); // cricket.py:16 flame, painted there
        s.Loft([V(12.08f, 36.48f, -20.91f), V(12.5f, 38.54f, -20.91f), V(11.98f, 42.36f, -20.91f)], [1.28f, 1.74f, .15f], null, flame, up: V(0, 0, 1)); // cricket.py:16 flame, painted there
        s.Use("hind1");
        s.Loft([V(5.76f, 17.8f, -3.34f), V(7.34f, 23.29f, -8.86f), V(8.98f, 28.95f, -14.55f), V(10.8f, 35.28f, -20.91f)], [2.1f, 3, 2.17f, 1.2f], [2.85f, 4.95f, 3.15f, 1.5f], forge, up: V(0, .3f, 1)).Light(.03f); // cricket.py:60 cindrick, painted there
        s.Use("rest");
        s.Alone(s.Loft([V(-1.35f, 15.83f, -19.52f), V(-3.6f, 15.99f, -24.76f), V(-5.4f, 16.83f, -30.13f)], [.78f, .51f, .23f], null, jet)); // cricket.py:28 cindrick
        s.Alone(s.Loft([V(1.35f, 15.83f, -19.52f), V(3.6f, 15.99f, -24.76f), V(5.4f, 17.82f, -30.33f)], [.78f, .51f, .23f], null, jet)); // cricket.py:28 cindrick
        s.Alone(s.Loft([V(0, 29.77f, 3.98f), V(0, 32.88f, 1.2f), V(0, 36.16f, -3.75f)], [2.02f, 1.09f, .16f], null, jet).Light(.08f)); // cricket.py:39 cindrick
        s.Alone(s.Loft([V(0, 30.84f, 9.27f), V(0, 33.95f, 6.5f), V(0, 36.06f, 1.78f)], [2.02f, 1.09f, .16f], null, jet).Light(.08f)); // cricket.py:39 cindrick
        s.Alone(s.Loft([V(6.9f, 25.83f, 4.16f), V(10.5f, 27.24f, 2.04f), V(13.2f, 29.34f, -2.67f)], [1.87f, 1.01f, .15f], null, jet).Light(.08f).Pair()); // cricket.py:40 cindrick
        s.Alone(s.Loft([V(-2.21f, 21.75f, 19.56f), V(0, 21.26f, 21.1f), V(2.21f, 21.75f, 19.56f)], [1.2f, 1.8f, 1.2f], [1.5f, 1.95f, 1.5f], jet).Light(.05f)); // cricket.py:44 cindrick
        s.Alone(s.Ball(V(4.9f, 26.51f, 17.65f), V(2.14f, 2.14f, 2.14f), eye).Pair()); // parts.py:12 eye
        s.Alone(s.Ball(V(5.36f, 26.61f, 18.01f), V(1.82f, 1.7f, 1.82f), amber).Light(-.1f).Pair()); // parts.py:13 eye
        s.Alone(s.Ball(V(5.76f, 26.7f, 18.48f), V(1.35f, 1.47f, 1.35f), eye).Light(-.5f).Pair()); // parts.py:13 eye
        s.Alone(s.Ball(V(6.22f, 27.83f, 18.88f), V(.59f, .59f, .59f), glint).Pair()); // parts.py:14 eye
        s.Alone(s.Loft([V(2.21f, 21.77f, 20.12f), V(3.73f, 20.62f, 22.37f), V(2.21f, 20.02f, 24.74f)], [1.42f, .78f, .14f], null, jet).Light(.12f).Pair()); // cricket.py:46 cindrick
        s.Alone(s.Loft([V(-2.07f, 21.49f, 19.99f), V(-3.04f, 19.62f, 21.58f), V(-2.21f, 17.65f, 22.49f)], [.75f, .64f, .52f], null, jet).Light(.1f)); // cricket.py:46 cindrick
        s.Alone(s.Loft([V(-1.79f, 29.63f, 19.8f), V(-3.59f, 35.86f, 23.7f), V(-5.89f, 43.32f, 24.78f), V(-8.48f, 48.62f, 21.53f)], [1.12f, .82f, .69f, .63f], null, jet, up: V(0, 0, 1)).Light(.1f)); // cricket.py:48 cindrick
        s.Alone(s.Ball(V(-8.48f, 48.62f, 21.53f), V(1.42f, 1.57f, 1.42f), ember).Light(-.1f)); // cricket.py:48 cindrick
        s.Alone(s.Loft([V(2.07f, 21.49f, 19.99f), V(3.04f, 19.62f, 21.58f), V(2.21f, 18.35f, 22.46f)], [.75f, .64f, .52f], null, jet).Light(.1f)); // cricket.py:46 cindrick
        s.Alone(s.Loft([V(1.79f, 29.63f, 19.8f), V(3.59f, 35.86f, 23.7f), V(6.8f, 44.23f, 24.74f), V(10.29f, 51.65f, 21.41f)], [1.12f, .82f, .69f, .63f], null, jet, up: V(0, 0, 1)).Light(.1f)); // cricket.py:48 cindrick
        s.Alone(s.Ball(V(10.29f, 51.65f, 21.41f), V(1.42f, 1.57f, 1.42f), ember).Light(-.1f)); // cricket.py:48 cindrick
        s.Alone(s.Loft([V(4.2f, 20.2f, 9.59f), V(7.14f, 19.15f, 12.66f), V(10.08f, 17.21f, 15.73f)], [1.42f, 1.57f, 1.05f], null, jet, up: V(0, 0, 1)).Light(.04f).Pair()); // cricket.py:56 cindrick
        s.Alone(s.Loft([V(10.08f, 17.21f, 15.73f), V(11.95f, 7.24f, 18.44f), V(13.2f, .6f, 20.25f)], [1.02f, .82f, .6f], null, jet, up: V(0, 0, 1)).Light(.02f).Pair()); // cricket.py:56 cindrick
        s.Alone(s.Ball(V(10.08f, 17.21f, 15.73f), V(1.2f, 1.2f, 1.2f), ember).Light(-.35f).Pair()); // cricket.py:56 cindrick
        s.Alone(s.Loft([V(13.2f, .6f, 20.25f), V(14.56f, .45f, 22.22f)], [.63f, .25f], null, jet).Pair()); // cricket.py:56 cindrick
        s.Alone(s.Loft([V(4.2f, 19, 3.71f), V(8, 18.27f, 2.85f), V(11.8f, 16.63f, 1.99f)], [1.42f, 1.57f, 1.05f], null, jet, up: V(0, 0, 1)).Light(.04f).Pair()); // cricket.py:56 cindrick
        s.Alone(s.Loft([V(11.8f, 16.63f, 1.99f), V(14.62f, 7.01f, .35f), V(16.5f, .6f, -.75f)], [1.02f, .82f, .6f], null, jet, up: V(0, 0, 1)).Light(.02f).Pair()); // cricket.py:56 cindrick
        s.Alone(s.Ball(V(11.8f, 16.63f, 1.99f), V(1.2f, 1.2f, 1.2f), ember).Light(-.35f).Pair()); // cricket.py:56 cindrick
        s.Alone(s.Loft([V(16.5f, .6f, -.75f), V(18.57f, .45f, -1.96f)], [.63f, .25f], null, jet).Pair()); // cricket.py:56 cindrick
        s.Alone(s.Ball(V(-10.8f, 32.48f, -21.17f), V(1.8f, 1.8f, 1.95f), ember).Light(-.18f)); // cricket.py:61 cindrick
        s.Alone(s.Loft([V(-10.8f, 32.48f, -21.17f), V(-11.85f, 16.62f, -23.77f), V(-12.9f, .75f, -26.37f)], [1.08f, .99f, .75f], null, jet, up: V(0, 0, 1)).Light(.08f)); // cricket.py:61 cindrick
        s.Alone(s.Loft([V(-11.56f, 21.06f, -23.04f), V(-11.69f, 19.68f, -27.14f)], [.75f, .07f], null, jet).Light(.14f)); // cricket.py:63 cindrick
        s.Alone(s.Loft([V(-11.93f, 15.35f, -23.97f), V(-12.07f, 13.97f, -28.08f)], [.75f, .07f], null, jet).Light(.14f)); // cricket.py:63 cindrick
        s.Alone(s.Loft([V(-12.31f, 9.64f, -24.91f), V(-12.44f, 8.26f, -29.01f)], [.75f, .07f], null, jet).Light(.14f)); // cricket.py:63 cindrick
        s.Alone(s.Loft([V(-12.65f, 4.56f, -25.74f), V(-12.78f, 3.18f, -29.84f)], [.75f, .07f], null, jet).Light(.14f)); // cricket.py:63 cindrick
        s.Alone(s.Loft([V(-12.9f, .75f, -26.37f), V(-14.2f, .75f, -22.69f)], [.75f, .52f], null, jet, up: V(0, 1, .01f)).Light(.05f)); // cricket.py:64 cindrick
        s.Alone(s.Ball(V(10.8f, 35.28f, -20.91f), V(1.8f, 1.8f, 1.95f), ember).Light(-.18f)); // cricket.py:61 cindrick
        s.Alone(s.Loft([V(10.8f, 35.28f, -20.91f), V(11.85f, 18.02f, -22.02f), V(12.9f, .75f, -23.13f)], [1.08f, .99f, .75f], null, jet, up: V(0, 0, 1)).Light(.08f)); // cricket.py:61 cindrick
        s.Alone(s.Loft([V(11.56f, 22.85f, -21.71f), V(11.68f, 21.08f, -25.66f)], [.75f, .07f], null, jet).Light(.14f)); // cricket.py:63 cindrick
        s.Alone(s.Loft([V(11.93f, 16.64f, -22.11f), V(12.06f, 14.86f, -26.06f)], [.75f, .07f], null, jet).Light(.14f)); // cricket.py:63 cindrick
        s.Alone(s.Loft([V(12.31f, 10.42f, -22.51f), V(12.43f, 8.65f, -26.46f)], [.75f, .07f], null, jet).Light(.14f)); // cricket.py:63 cindrick
        s.Alone(s.Loft([V(12.65f, 4.9f, -22.87f), V(12.77f, 3.12f, -26.81f)], [.75f, .07f], null, jet).Light(.14f)); // cricket.py:63 cindrick
        s.Alone(s.Loft([V(12.9f, .75f, -23.13f), V(15.15f, .75f, -19.95f)], [.75f, .52f], null, jet, up: V(0, 1, .01f)).Light(.05f)); // cricket.py:64 cindrick
    }
}
