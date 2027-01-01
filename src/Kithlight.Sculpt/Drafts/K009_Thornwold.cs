using Kithlight.Core.Models; using static Kithlight.Sculpting.Sculpt;
namespace Kithlight.Sculpting;

public static class Thornwold
{
    // Drafted from our concept sculpt by Drafts/draft.py. Units: 24 to a yalm of the concept.
    [Kith(9)] public static void Make(Sculpt s)
    {
        var coat = new Coat(Stuff.ShortFur, 0x6A4638, 0x412C2C, Gloss: 0); // 110D16 21161F 302126 412C2C 543831 6A4638 835B42 9D7450 B8905F
        var pit = new Coat(Stuff.Skin, 0x1D151B, 0x120D14, Gloss: 0); // 0B0910 120D14 1D151B 2B1F22
        var wisp = new Coat(Stuff.Ember, 0xE6FB9A, Gloss: 0, Glow: .9f); // 16302A 4F9A4A A8DC58 E6FB9A FBFFE0
        var bark = new Coat(Stuff.Bark, 0x9A8564, 0x614F47, Gloss: 0); // 17121A 30262B 47393A 614F47 7E6952 9A8564 B6A079 D0BB92 E6D8AE
        var moss = new Coat(Stuff.Moss, 0x32644E, 0x1C4242, Gloss: 0); // 0A131A 112631 16323A 1C4242 255349 32644E 497854 6A8E5C 94A668
        var haw = new Coat(Stuff.Skin, 0xCF4B36, 0xAC312E, Gloss: .3f); // 2A0C18 5E1524 862029 AC312E CF4B36 E6704F F39A72
        var hoof = new Coat(Stuff.Horn, 0x594646, 0x32262D, Gloss: .2f); // 0E0B12 1A141D 251C25 32262D 423339 594646 765F56 907767 A98F79

        // Joints: see docs/SCULPT.md. Everything hangs on "root" until you say otherwise.

        s.Use("trunk");
        s.Loft([V(0, 37.6f, -23.5f), V(0, 39.01f, -18.8f), V(0, 38.07f, -9.4f), V(0, 37.79f, 1.88f), V(0, 38.26f, 11.28f), V(0, 38.07f, 18.8f)], [2.82f, 7.33f, 6.77f, 8.84f, 8.08f, 4.23f], [3.76f, 8.65f, 7.52f, 11.84f, 12.41f, 7.52f], coat, sq: 2.2f); // stag.py:29 thornwold, painted there
        s.Loft([V(0, 37.6f, 10.34f), V(0, 43.24f, 17.86f), V(0, 48.88f, 24.44f), V(0, 54.05f, 28.2f)], [7.14f, 6.02f, 4.51f, 3.67f], [12.03f, 9.21f, 6.58f, 4.51f], coat, up: V(0, .7f, -.7f)); // stag.py:32 thornwold, painted there
        s.Loft([V(-5.64f, 41.36f, 10.81f), V(-5.64f, 36.66f, 11.75f), V(-6.09f, 26.79f, 9.6f)], [3.2f, 4.23f, 2.54f], [4.23f, 5.83f, 3.2f], coat, up: V(0, 0, 1)).Light(.03f); // stag.py:78 thornwold, painted there
        s.Loft([V(-5.26f, 43.24f, -16.45f), V(-6.02f, 36.66f, -15.7f), V(-6.58f, 28.2f, -12.13f)], [2.82f, 4.32f, 2.73f], [5.17f, 7.14f, 3.76f], coat, up: V(0, 0, 1)).Light(.03f); // stag.py:83 thornwold, painted there
        s.Loft([V(5.64f, 41.36f, 10.81f), V(5.64f, 36.66f, 11.75f), V(6.09f, 26.79f, 10.17f)], [3.2f, 4.23f, 2.54f], [4.23f, 5.83f, 3.2f], coat, up: V(0, 0, 1)).Light(.03f); // stag.py:78 thornwold, painted there
        s.Loft([V(5.26f, 43.24f, -16.45f), V(6.02f, 36.66f, -15.7f), V(6.58f, 28.2f, -13.42f)], [2.82f, 4.32f, 2.73f], [5.17f, 7.14f, 3.76f], coat, up: V(0, 0, 1)).Light(.03f); // stag.py:83 thornwold, painted there
        s.Use("head");
        s.Loft([V(0, 55.46f, 24.91f), V(0, 55.93f, 28.67f), V(0, 53.67f, 33.84f), V(0, 50.48f, 39.48f), V(0, 48.97f, 42.11f)], [3.2f, 4.42f, 3.48f, 2.44f, 1.79f], [3.38f, 4.61f, 3.67f, 2.54f, 1.69f], coat, sq: 2.4f); // stag.py:36 thornwold, painted there
        s.Use("jaw");
        s.Loft([V(0, 51.98f, 28.67f), V(0, 49.16f, 34.31f), V(0, 47.38f, 39.76f)], [2.73f, 1.88f, 1.13f], [2.63f, 1.69f, .94f], coat).Light(-.06f); // stag.py:37 thornwold
        s.Use("ruff0");
        s.Loft([V(-2.87f, 45.12f, 4.19f), V(-3.45f, 37, 2.47f), V(-3.16f, 27.42f, 2.23f)], [2.71f, 3.38f, .14f], [1.42f, 1.42f, .09f], moss, up: V(-.37f, .67f, -.65f)).Light(.01f); // stag.py:19 tuft
        s.Loft([V(-5.65f, 43.51f, 5.95f), V(-7.01f, 36, 4.5f), V(-6.66f, 27.44f, 4.1f)], [2.71f, 3.38f, .14f], [1.42f, 1.42f, .09f], moss, up: V(-.74f, .48f, -.46f)).Light(-.09f); // stag.py:19 tuft
        s.Loft([V(-7.26f, 41.06f, 8.61f), V(-9.13f, 34.54f, 7.58f), V(-8.83f, 27.6f, 6.96f)], [2.71f, 3.38f, .14f], [1.42f, 1.42f, .09f], moss, up: V(-.96f, .2f, -.18f)).Light(-.07f); // stag.py:19 tuft
        s.Loft([V(-7.38f, 38.29f, 11.63f), V(-9.36f, 30.41f, 11.11f), V(-9.14f, 22.83f, 10.27f)], [2.71f, 3.38f, .14f], [1.42f, 1.42f, .09f], moss, up: V(-.97f, -.12f, .14f)).Light(-.13f); // stag.py:19 tuft
        s.Loft([V(-5.97f, 35.77f, 14.39f), V(-7.63f, 28.57f, 14.37f), V(-7.49f, 22.33f, 13.39f)], [2.71f, 3.38f, .14f], [1.42f, 1.42f, .09f], moss, up: V(-.79f, -.41f, .43f)).Light(.04f); // stag.py:19 tuft
        s.Loft([V(-3.33f, 34.01f, 16.31f), V(-4.27f, 24.88f, 16.7f), V(-4.2f, 17.17f, 15.67f)], [2.71f, 3.38f, .14f], [1.42f, 1.42f, .09f], moss, up: V(-.44f, -.61f, .63f)).Light(-.1f); // stag.py:19 tuft
        s.Loft([V(0, 33.38f, 17), V(0, 24.78f, 17.6f), V(0, 17.77f, 16.62f)], [2.71f, 3.38f, .14f], [1.42f, 1.42f, .09f], moss, up: V(.01f, -.69f, .71f)).Light(.04f); // stag.py:19 tuft
        s.Loft([V(3.33f, 34.01f, 16.31f), V(4.27f, 24.18f, 16.87f), V(4.2f, 15.79f, 16)], [2.71f, 3.38f, .14f], [1.42f, 1.42f, .09f], moss, up: V(.46f, -.61f, .63f)).Light(.01f); // stag.py:19 tuft
        s.Loft([V(5.97f, 35.77f, 14.39f), V(7.63f, 27.6f, 14.63f), V(7.49f, 20.39f, 13.9f)], [2.71f, 3.38f, .14f], [1.42f, 1.42f, .09f], moss, up: V(.81f, -.41f, .43f)).Light(-.05f); // stag.py:19 tuft
        s.Loft([V(7.38f, 38.29f, 11.63f), V(9.36f, 29.65f, 11.34f), V(9.14f, 21.32f, 10.73f)], [2.71f, 3.38f, .14f], [1.42f, 1.42f, .09f], moss, up: V(.99f, -.12f, .14f)).Light(-.13f); // stag.py:19 tuft
        s.Loft([V(7.26f, 41.06f, 8.61f), V(9.13f, 33.12f, 7.67f), V(8.83f, 24.77f, 7.14f)], [2.71f, 3.38f, .14f], [1.42f, 1.42f, .09f], moss, up: V(.98f, .2f, -.18f)).Light(-.09f); // stag.py:19 tuft
        s.Loft([V(5.65f, 43.51f, 5.95f), V(7.01f, 34.97f, 4.41f), V(6.66f, 25.39f, 3.92f)], [2.71f, 3.38f, .14f], [1.42f, 1.42f, .09f], moss, up: V(.76f, .48f, -.46f)).Light(-.13f); // stag.py:19 tuft
        s.Loft([V(2.87f, 45.12f, 4.19f), V(3.45f, 37.36f, 2.25f), V(3.16f, 28.13f, 1.77f)], [2.71f, 3.38f, .14f], [1.42f, 1.42f, .09f], moss, up: V(.39f, .67f, -.65f)).Light(.02f); // stag.py:19 tuft
        s.Loft([V(6.96f, 46.06f, 8.46f), V(9.4f, 41.02f, 7.05f), V(9.21f, 35.72f, 5.64f)], [2.56f, 3.2f, .14f], [1.34f, 1.34f, .09f], moss, up: V(1.01f, .12f, 0)).Light(.05f).Pair(); // stag.py:19 tuft
        s.Loft([V(7.66f, 43.24f, 12.22f), V(9.75f, 37.26f, 10.81f), V(9.21f, 31.02f, 9.4f)], [2.56f, 3.2f, .14f], [1.34f, 1.34f, .09f], moss, up: V(1.01f, .12f, 0)).Light(.05f).Pair(); // stag.py:19 tuft
        s.Loft([V(8.6f, 39.48f, 9.4f), V(10.22f, 34.44f, 7.99f), V(9.21f, 29.14f, 6.58f)], [2.56f, 3.2f, .14f], [1.34f, 1.34f, .09f], moss, up: V(1.01f, .12f, 0)).Light(-.05f).Pair(); // stag.py:19 tuft
        s.Loft([V(8.84f, 37.6f, 13.16f), V(10.34f, 31.62f, 11.75f), V(9.21f, 25.38f, 10.34f)], [2.56f, 3.2f, .14f], [1.34f, 1.34f, .09f], moss, up: V(1.01f, .12f, 0)).Light(-.05f).Pair(); // stag.py:19 tuft
        s.Loft([V(7.19f, 45.12f, 4.7f), V(9.52f, 40.55f, 3.29f), V(9.21f, 35.72f, 1.88f)], [2.56f, 3.2f, .14f], [1.34f, 1.34f, .09f], moss, up: V(1.01f, .12f, 0)).Light(.03f).Pair(); // stag.py:19 tuft
        s.Use("ruff1");
        s.Loft([V(-3.46f, 47.48f, 11.22f), V(-4.44f, 41.35f, 9.49f), V(-4.23f, 33.87f, 9.12f)], [2.48f, 3.1f, .14f], [1.3f, 1.3f, .09f], moss, up: V(-.52f, .62f, -.6f)).Light(.06f); // stag.py:19 tuft
        s.Loft([V(-5.59f, 45.88f, 12.97f), V(-7.28f, 37.8f, 11.56f), V(-7.06f, 28.88f, 10.99f)], [2.48f, 3.1f, .14f], [1.3f, 1.3f, .09f], moss, up: V(-.84f, .39f, -.37f)).Light(-.1f); // stag.py:19 tuft
        s.Loft([V(-6.56f, 43.73f, 15.31f), V(-8.59f, 35.74f, 14.39f), V(-8.38f, 27.6f, 13.64f)], [2.48f, 3.1f, .14f], [1.3f, 1.3f, .09f], moss, up: V(-.98f, .09f, -.07f)).Light(-.1f); // stag.py:19 tuft
        s.Loft([V(-6.18f, 41.47f, 17.77f), V(-8.09f, 33.67f, 17.43f), V(-7.89f, 26.42f, 16.54f)], [2.48f, 3.1f, .14f], [1.3f, 1.3f, .09f], moss, up: V(-.93f, -.22f, .24f)).Light(-.02f); // stag.py:19 tuft
        s.Loft([V(-4.53f, 39.58f, 19.83f), V(-5.89f, 32.26f, 20.04f), V(-5.69f, 26.1f, 19.1f)], [2.48f, 3.1f, .14f], [1.3f, 1.3f, .09f], moss, up: V(-.68f, -.49f, .51f)).Light(-.04f); // stag.py:19 tuft
        s.Loft([V(-1.94f, 38.44f, 21.08f), V(-2.45f, 29.35f, 21.67f), V(-2.28f, 21.78f, 20.74f)], [2.48f, 3.1f, .14f], [1.3f, 1.3f, .09f], moss, up: V(-.29f, -.66f, .68f)).Light(-.04f); // stag.py:19 tuft
        s.Loft([V(1.05f, 38.28f, 21.25f), V(1.49f, 30.9f, 21.96f), V(1.57f, 25.09f, 21.09f)], [2.48f, 3.1f, .14f], [1.3f, 1.3f, .09f], moss, up: V(.17f, -.68f, .7f)).Light(.03f); // stag.py:19 tuft
        s.Loft([V(3.82f, 39.14f, 20.31f), V(5.08f, 31.11f, 20.82f), V(5.02f, 24.37f, 20.02f)], [2.48f, 3.1f, .14f], [1.3f, 1.3f, .09f], moss, up: V(.59f, -.55f, .57f)).Light(.04f); // stag.py:19 tuft
        s.Loft([V(5.81f, 40.84f, 18.45f), V(7.58f, 33.65f, 18.48f), V(7.35f, 27.2f, 17.76f)], [2.48f, 3.1f, .14f], [1.3f, 1.3f, .09f], moss, up: V(.89f, -.31f, .33f)).Light(-.04f); // stag.py:19 tuft
        s.Loft([V(6.59f, 43.04f, 16.06f), V(8.48f, 34.7f, 15.46f), V(8.11f, 26.42f, 14.79f)], [2.48f, 3.1f, .14f], [1.3f, 1.3f, .09f], moss, up: V(1.01f, -.01f, .03f)).Light(-.01f); // stag.py:19 tuft
        s.Loft([V(6.02f, 45.27f, 13.63f), V(7.63f, 38.05f, 12.37f), V(7.19f, 30.19f, 11.77f)], [2.48f, 3.1f, .14f], [1.3f, 1.3f, .09f], moss, up: V(.92f, .31f, -.29f)).Light(-.06f); // stag.py:19 tuft
        s.Loft([V(4.2f, 47.07f, 11.66f), V(5.24f, 41.44f, 9.9f), V(4.83f, 34.59f, 9.36f)], [2.48f, 3.1f, .14f], [1.3f, 1.3f, .09f], moss, up: V(.65f, .56f, -.54f)).Light(.07f); // stag.py:19 tuft
        s.Loft([V(1.51f, 48.08f, 10.56f), V(1.8f, 42.43f, 8.55f), V(1.57f, 35.22f, 8.09f)], [2.48f, 3.1f, .14f], [1.3f, 1.3f, .09f], moss, up: V(.24f, .71f, -.69f)).Light(.05f); // stag.py:19 tuft
        s.Use("ruff2");
        s.Loft([V(-2.11f, 50.83f, 16.49f), V(-2.95f, 45.73f, 14.57f), V(-2.92f, 39.16f, 14.12f)], [2.26f, 2.82f, .14f], [1.18f, 1.18f, .09f], moss, up: V(-.37f, .67f, -.65f)).Light(.11f); // stag.py:19 tuft
        s.Loft([V(-4.87f, 49, 18.48f), V(-6.55f, 43.48f, 17.22f), V(-6.23f, 37.2f, 16.7f)], [2.26f, 2.82f, .14f], [1.18f, 1.18f, .09f], moss, up: V(-.87f, .35f, -.33f)).Light(.11f); // stag.py:19 tuft
        s.Loft([V(-5.42f, 46.31f, 21.42f), V(-7.17f, 39.93f, 21.08f), V(-6.71f, 33.86f, 20.44f)], [2.26f, 2.82f, .14f], [1.18f, 1.18f, .09f], moss, up: V(-.97f, -.12f, .14f)).Light(-.02f); // stag.py:19 tuft
        s.Loft([V(-3.51f, 43.97f, 23.97f), V(-4.55f, 36.75f, 24.42f), V(-4.14f, 30.75f, 23.64f)], [2.26f, 2.82f, .14f], [1.18f, 1.18f, .09f], moss, up: V(-.63f, -.52f, .54f)).Light(.06f); // stag.py:19 tuft
        s.Loft([V(0, 43.05f, 24.97f), V(.15f, 35.77f, 25.7f), V(.3f, 30.07f, 24.84f)], [2.26f, 2.82f, .14f], [1.18f, 1.18f, .09f], moss, up: V(.01f, -.69f, .71f)).Light(.02f); // stag.py:19 tuft
        s.Loft([V(3.51f, 43.97f, 23.97f), V(4.77f, 37.82f, 24.35f), V(4.6f, 32.9f, 23.5f)], [2.26f, 2.82f, .14f], [1.18f, 1.18f, .09f], moss, up: V(.65f, -.52f, .54f)).Light(.06f); // stag.py:19 tuft
        s.Loft([V(5.42f, 46.31f, 21.42f), V(7.22f, 40.86f, 20.98f), V(6.81f, 35.71f, 20.22f)], [2.26f, 2.82f, .14f], [1.18f, 1.18f, .09f], moss, up: V(.99f, -.12f, .14f)).Light(.06f); // stag.py:19 tuft
        s.Loft([V(4.87f, 49, 18.48f), V(6.4f, 42.99f, 17.12f), V(5.93f, 36.22f, 16.51f)], [2.26f, 2.82f, .14f], [1.18f, 1.18f, .09f], moss, up: V(.89f, .35f, -.33f)).Light(.01f); // stag.py:19 tuft
        s.Loft([V(2.11f, 50.83f, 16.49f), V(2.67f, 44.84f, 14.53f), V(2.36f, 37.38f, 14.04f)], [2.26f, 2.82f, .14f], [1.18f, 1.18f, .09f], moss, up: V(.39f, .67f, -.65f)).Light(-.03f); // stag.py:19 tuft
        s.Use("ruff3");
        s.Loft([V(-2.42f, 54.1f, 21.54f), V(-3.28f, 50.24f, 19.91f), V(-2.95f, 45.03f, 19.63f)], [2.03f, 2.54f, .14f], [1.07f, 1.07f, .09f], moss, up: V(-.52f, .62f, -.6f)).Light(.12f); // stag.py:19 tuft
        s.Loft([V(-4.59f, 51.67f, 24.2f), V(-6.29f, 47.23f, 23.54f), V(-5.75f, 42.63f, 23.05f)], [2.03f, 2.54f, .14f], [1.07f, 1.07f, .09f], moss, up: V(-.98f, .09f, -.07f)).Light(.11f); // stag.py:19 tuft
        s.Loft([V(-3.17f, 48.98f, 27.13f), V(-4.34f, 43.53f, 27.49f), V(-3.95f, 39.24f, 26.69f)], [2.03f, 2.54f, .14f], [1.07f, 1.07f, .09f], moss, up: V(-.68f, -.49f, .51f)).Light(.15f); // stag.py:19 tuft
        s.Loft([V(.73f, 48.14f, 28.05f), V(1.06f, 41.91f, 28.66f), V(1.02f, 37.26f, 27.7f)], [2.03f, 2.54f, .14f], [1.07f, 1.07f, .09f], moss, up: V(.17f, -.68f, .7f)).Light(.11f); // stag.py:19 tuft
        s.Loft([V(4.06f, 49.8f, 26.23f), V(5.63f, 44.26f, 26.1f), V(5.21f, 39.47f, 25.22f)], [2.03f, 2.54f, .14f], [1.07f, 1.07f, .09f], moss, up: V(.89f, -.31f, .33f)).Light(.01f); // stag.py:19 tuft
        s.Loft([V(4.21f, 52.67f, 23.11f), V(5.77f, 47.97f, 21.81f), V(5.26f, 42.63f, 21.15f)], [2.03f, 2.54f, .14f], [1.07f, 1.07f, .09f], moss, up: V(.92f, .31f, -.29f)).Light(.13f); // stag.py:19 tuft
        s.Loft([V(1.06f, 54.49f, 21.11f), V(1.34f, 50.72f, 19.1f), V(1.1f, 45.39f, 18.64f)], [2.03f, 2.54f, .14f], [1.07f, 1.07f, .09f], moss, up: V(.24f, .71f, -.69f)).Light(.08f); // stag.py:19 tuft
        s.Use("mantle");
        s.Loft([V(-.75f, 51.89f, 12.22f), V(-4.34f, 48.4f, 10.72f), V(-5.95f, 42.95f, 9.21f)], [2.48f, 3.1f, .14f], [1.3f, 1.3f, .09f], moss, up: V(-.69f, .72f, 0)).Light(.02f); // stag.py:19 tuft
        s.Loft([V(.75f, 51.89f, 12.22f), V(4.34f, 48.68f, 10.72f), V(5.95f, 43.49f, 9.21f)], [2.48f, 3.1f, .14f], [1.3f, 1.3f, .09f], moss, up: V(.71f, .72f, 0)).Light(-.07f); // stag.py:19 tuft
        s.Loft([V(-.75f, 51.63f, 7.92f), V(-5.3f, 48.17f, 6.42f), V(-7.88f, 42.74f, 4.91f)], [2.48f, 3.1f, .14f], [1.3f, 1.3f, .09f], moss, up: V(-.69f, .72f, 0)).Light(-.06f); // stag.py:19 tuft
        s.Loft([V(.75f, 51.63f, 7.92f), V(5.3f, 47.2f, 6.42f), V(7.88f, 40.79f, 4.91f)], [2.48f, 3.1f, .14f], [1.3f, 1.3f, .09f], moss, up: V(.71f, .72f, 0)).Light(.02f); // stag.py:19 tuft
        s.Loft([V(.75f, 51.37f, 3.63f), V(4.38f, 47.71f, 2.12f), V(6.04f, 42.08f, .62f)], [2.48f, 3.1f, .14f], [1.3f, 1.3f, .09f], moss, up: V(.71f, .72f, 0)).Light(-.1f).Pair(); // stag.py:19 tuft
        s.Loft([V(-.75f, 49.99f, -.67f), V(-5.03f, 46.1f, -2.18f), V(-7.33f, 40.25f, -3.68f)], [2.48f, 3.1f, .14f], [1.3f, 1.3f, .09f], moss, up: V(-.69f, .72f, 0)).Light(-.1f); // stag.py:19 tuft
        s.Loft([V(.75f, 49.99f, -.67f), V(5.03f, 46.64f, -2.18f), V(7.33f, 41.33f, -3.68f)], [2.48f, 3.1f, .14f], [1.3f, 1.3f, .09f], moss, up: V(.71f, .72f, 0)).Light(-.12f); // stag.py:19 tuft
        s.Loft([V(-.75f, 48.34f, -4.97f), V(-3.88f, 45.7f, -6.47f), V(-5.03f, 41.09f, -7.98f)], [2.48f, 3.1f, .14f], [1.3f, 1.3f, .09f], moss, up: V(-.69f, .72f, 0)); // stag.py:19 tuft
        s.Loft([V(.75f, 48.34f, -4.97f), V(3.88f, 46.54f, -6.47f), V(5.03f, 42.76f, -7.98f)], [2.48f, 3.1f, .14f], [1.3f, 1.3f, .09f], moss, up: V(.71f, .72f, 0)).Light(-.05f); // stag.py:19 tuft
        s.Loft([V(-.75f, 47.08f, -9.27f), V(-4.34f, 44.82f, -10.77f), V(-5.95f, 40.59f, -12.27f)], [2.48f, 3.1f, .14f], [1.3f, 1.3f, .09f], moss, up: V(-.69f, .72f, 0)).Light(-.05f); // stag.py:19 tuft
        s.Loft([V(.75f, 47.08f, -9.27f), V(4.34f, 44.52f, -10.77f), V(5.95f, 39.98f, -12.27f)], [2.48f, 3.1f, .14f], [1.3f, 1.3f, .09f], moss, up: V(.71f, .72f, 0)).Light(-.11f); // stag.py:19 tuft
        s.Loft([V(-.75f, 47.51f, -13.56f), V(-3.7f, 45.54f, -15.07f), V(-4.68f, 41.59f, -16.57f)], [2.48f, 3.1f, .14f], [1.3f, 1.3f, .09f], moss, up: V(-.69f, .72f, 0)).Light(-.09f); // stag.py:19 tuft
        s.Loft([V(.75f, 47.51f, -13.56f), V(3.7f, 45.91f, -15.07f), V(4.68f, 42.34f, -16.57f)], [2.48f, 3.1f, .14f], [1.3f, 1.3f, .09f], moss, up: V(.71f, .72f, 0)).Light(-.12f); // stag.py:19 tuft
        s.Loft([V(-.75f, 47.94f, -17.86f), V(-4.46f, 46.21f, -19.36f), V(-6.2f, 42.5f, -20.87f)], [2.48f, 3.1f, .14f], [1.3f, 1.3f, .09f], moss, up: V(-.69f, .72f, 0)).Light(-.1f); // stag.py:19 tuft
        s.Loft([V(.75f, 47.94f, -17.86f), V(4.46f, 45.94f, -19.36f), V(6.2f, 41.97f, -20.87f)], [2.48f, 3.1f, .14f], [1.3f, 1.3f, .09f], moss, up: V(.71f, .72f, 0)).Light(.02f); // stag.py:19 tuft
        s.Use("leg-1True");
        s.Loft([V(-6.09f, 27.73f, 9.6f), V(-5.98f, 22.84f, 10.46f), V(-5.81f, 16.92f, 11.76f)], [2.44f, 1.97f, 1.6f], [2.91f, 2.26f, 1.79f], coat, up: V(0, 0, 1)); // stag.py:79 thornwold
        s.Ball(V(-5.81f, 16.92f, 11.76f), V(1.64f, 1.79f, 1.88f), coat).Light(.05f); // stag.py:85 thornwold
        s.Loft([V(-5.81f, 16.92f, 11.76f), V(-5.63f, 10.81f, 10.67f), V(-5.45f, 4.7f, 9.59f)], [1.46f, 1.17f, 1.36f], [1.6f, 1.27f, 1.5f], coat, up: V(0, 0, 1)).Light(-.1f); // stag.py:86 thornwold
        s.Use("leg-1False");
        s.Loft([V(-6.58f, 30.08f, -12.13f), V(-6.13f, 23.03f, -17.48f), V(-5.69f, 17.86f, -21.71f)], [2.63f, 2.07f, 1.5f], [3.67f, 2.54f, 1.79f], coat, up: V(0, 0, 1)); // stag.py:84 thornwold
        s.Ball(V(-5.69f, 17.86f, -21.71f), V(1.64f, 1.79f, 1.88f), coat).Light(.05f); // stag.py:85 thornwold
        s.Loft([V(-5.69f, 17.86f, -21.71f), V(-5.57f, 11.37f, -20.21f), V(-5.45f, 4.89f, -18.71f)], [1.46f, 1.17f, 1.36f], [1.6f, 1.27f, 1.5f], coat, up: V(0, 0, 1)).Light(-.1f); // stag.py:86 thornwold
        s.Use("leg1True");
        s.Loft([V(6.09f, 27.73f, 10.17f), V(5.98f, 22.84f, 11.6f), V(5.81f, 16.92f, 13.74f)], [2.44f, 1.97f, 1.6f], [2.91f, 2.26f, 1.79f], coat, up: V(0, 0, 1)); // stag.py:79 thornwold
        s.Ball(V(5.81f, 16.92f, 13.74f), V(1.64f, 1.79f, 1.88f), coat).Light(.05f); // stag.py:85 thornwold
        s.Loft([V(5.81f, 16.92f, 13.74f), V(5.63f, 10.81f, 13.26f), V(5.45f, 4.7f, 12.78f)], [1.46f, 1.17f, 1.36f], [1.6f, 1.27f, 1.5f], coat, up: V(0, 0, 1)).Light(-.1f); // stag.py:86 thornwold
        s.Use("leg1False");
        s.Loft([V(6.58f, 30.08f, -13.42f), V(6.13f, 23.03f, -19.65f), V(5.69f, 17.86f, -24.74f)], [2.63f, 2.07f, 1.5f], [3.67f, 2.54f, 1.79f], coat, up: V(0, 0, 1)); // stag.py:84 thornwold
        s.Ball(V(5.69f, 17.86f, -24.74f), V(1.64f, 1.79f, 1.88f), coat).Light(.05f); // stag.py:85 thornwold
        s.Loft([V(5.69f, 17.86f, -24.74f), V(5.57f, 11.37f, -23.89f), V(5.45f, 4.89f, -23.03f)], [1.46f, 1.17f, 1.36f], [1.6f, 1.27f, 1.5f], coat, up: V(0, 0, 1)).Light(-.1f); // stag.py:86 thornwold
        s.Use("rest");
        s.Alone(s.Ball(V(3.67f, 55.37f, 31.49f), V(1.32f, 1.79f, 2.44f), pit).Pair()); // stag.py:39 thornwold
        s.Alone(s.Ball(V(4.32f, 55.08f, 31.87f), V(.89f, .89f, 1.41f), wisp).Light(-.12f).Pair()); // stag.py:39 thornwold
        s.Alone(s.Loft([V(2.44f, 58.37f, 29.14f), V(4.23f, 57.62f, 31.11f), V(3.57f, 55.55f, 34.5f)], [.85f, 1.08f, .47f], [.75f, .85f, .38f], bark).Light(.05f).Pair()); // stag.py:40 thornwold
        s.Alone(s.Loft([V(3.2f, 57.43f, 25.66f), V(7.14f, 58.85f, 23.59f), V(10.72f, 57.82f, 22.09f)], [.85f, 2.16f, .19f], [.66f, .75f, .14f], coat, up: V(0, .5f, .8f)).Light(.04f).Pair()); // stag.py:41 thornwold
        s.Alone(s.Loft([V(-1.77f, 58.31f, 27.26f), V(-4.77f, 62.73f, 24.44f), V(-11.04f, 68.47f, 20.68f), V(-16.79f, 75.54f, 20.68f), V(-18.2f, 83.49f, 23.03f), V(-16.35f, 90.56f, 26.32f)], [1.88f, 1.64f, 1.5f, 1.36f, 1.08f, .23f], null, bark).Light(.03f)); // stag.py:44 thornwold, painted there
        s.Alone(s.Loft([V(-1.77f, 58.4f, 26.79f), V(-3.98f, 60.96f, 32.43f), V(-5.3f, 65.82f, 37.6f)], [1.17f, 1, .14f], null, bark).Light(.05f)); // stag.py:46 thornwold, painted there
        s.Alone(s.Loft([V(-7.6f, 65.82f, 22.84f), V(-10.6f, 67.14f, 28.67f), V(-12.02f, 72, 32.9f)], [1.08f, .92f, .14f], null, bark).Light(.05f)); // stag.py:46 thornwold, painted there
        s.Alone(s.Loft([V(-14.31f, 72.18f, 20.59f), V(-19.88f, 74.21f, 18.8f), V(-24.3f, 79.96f, 18.33f)], [1.13f, .96f, .14f], null, bark).Light(.05f)); // stag.py:46 thornwold, painted there
        s.Alone(s.Loft([V(-17.58f, 78.63f, 21.34f), V(-22.44f, 83.05f, 22.09f), V(-23.86f, 89.68f, 22.56f)], [.99f, .84f, .14f], null, bark).Light(.05f)); // stag.py:46 thornwold, painted there
        s.Alone(s.Loft([V(-6.19f, 64.49f, 23.41f), V(-3.89f, 66.79f, 22.65f)], [.7f, .11f], null, bark).Light(.1f)); // stag.py:47 thornwold
        s.Alone(s.Loft([V(-12.37f, 70.24f, 20.68f), V(-14.93f, 68.47f, 21.62f)], [.7f, .11f], null, bark).Light(.1f)); // stag.py:47 thornwold
        s.Alone(s.Loft([V(-18.03f, 81.28f, 22.28f), V(-15.37f, 81.99f, 23.69f)], [.7f, .11f], null, bark).Light(.1f)); // stag.py:47 thornwold
        s.Alone(s.Loft([V(-20.85f, 81.55f, 21.81f), V(-23.24f, 81.02f, 21.81f)], [.7f, .11f], null, bark).Light(.1f)); // stag.py:47 thornwold
        s.Alone(s.Loft([V(-8.39f, 66.91f, 22.28f), V(-8.39f, 62.87f, 22.37f), V(-8.39f, 58.83f, 21.9f)], [1.28f, 1.6f, .14f], [.67f, .67f, .09f], moss, up: V(.01f, .02f, 1)).Light(.05f)); // stag.py:19 tuft
        s.Alone(s.Loft([V(-12.19f, 70.27f, 20.59f), V(-11.92f, 65.29f, 20.82f), V(-11.64f, 60.31f, 20.49f)], [1.28f, 1.6f, .14f], [.67f, .67f, .09f], moss, up: V(.01f, .02f, 1)).Light(-.01f)); // stag.py:19 tuft
        s.Alone(s.Loft([V(-18.56f, 74.34f, 19.27f), V(-18.26f, 70.76f, 19.51f), V(-17.96f, 67.19f, 19.19f)], [1.28f, 1.6f, .14f], [.67f, .67f, .09f], moss, up: V(.01f, .02f, 1)).Light(.05f)); // stag.py:19 tuft
        s.Alone(s.Loft([V(1.88f, 58.28f, 27.26f), V(5.08f, 62.98f, 24.44f), V(11.75f, 69.09f, 20.68f), V(17.86f, 76.61f, 20.68f), V(19.36f, 85.07f, 23.03f), V(17.39f, 92.59f, 26.32f)], [1.88f, 1.64f, 1.5f, 1.36f, 1.08f, .23f], null, bark).Light(.03f)); // stag.py:44 thornwold, painted there
        s.Alone(s.Loft([V(1.88f, 58.37f, 26.79f), V(4.23f, 61.1f, 32.43f), V(5.64f, 66.27f, 37.6f)], [1.17f, 1, .14f], null, bark).Light(.05f)); // stag.py:46 thornwold, painted there
        s.Alone(s.Loft([V(8.08f, 66.27f, 22.84f), V(11.28f, 67.68f, 28.67f), V(12.78f, 72.85f, 32.9f)], [1.08f, .92f, .14f], null, bark).Light(.05f)); // stag.py:46 thornwold, painted there
        s.Alone(s.Loft([V(15.23f, 73.04f, 20.59f), V(21.15f, 75.2f, 18.8f), V(25.85f, 81.31f, 18.33f)], [1.13f, .96f, .14f], null, bark).Light(.05f)); // stag.py:46 thornwold, painted there
        s.Alone(s.Loft([V(18.71f, 79.9f, 21.34f), V(23.88f, 84.6f, 22.09f), V(25.38f, 91.65f, 22.56f)], [.99f, .84f, .14f], null, bark).Light(.05f)); // stag.py:46 thornwold, painted there
        s.Alone(s.Loft([V(19.08f, 86.48f, 23.78f), V(14.29f, 88.83f, 21.62f), V(11.66f, 94.47f, 20.21f)], [.89f, .76f, .14f], null, bark).Light(.05f)); // stag.py:46 thornwold, painted there
        s.Alone(s.Loft([V(6.58f, 64.86f, 23.41f), V(4.14f, 67.3f, 22.65f)], [.7f, .11f], null, bark).Light(.1f)); // stag.py:47 thornwold
        s.Alone(s.Loft([V(13.16f, 70.97f, 20.68f), V(15.89f, 69.09f, 21.62f)], [.7f, .11f], null, bark).Light(.1f)); // stag.py:47 thornwold
        s.Alone(s.Loft([V(19.18f, 82.72f, 22.28f), V(16.36f, 83.47f, 23.69f)], [.7f, .11f], null, bark).Light(.1f)); // stag.py:47 thornwold
        s.Alone(s.Loft([V(22.18f, 83, 21.81f), V(24.72f, 82.44f, 21.81f)], [.7f, .11f], null, bark).Light(.1f)); // stag.py:47 thornwold
        s.Alone(s.Loft([V(8.93f, 67.4f, 22.28f), V(8.93f, 63.36f, 22.37f), V(8.93f, 59.31f, 21.9f)], [1.28f, 1.6f, .14f], [.67f, .67f, .09f], moss, up: V(.01f, .02f, 1)).Light(.05f)); // stag.py:19 tuft
        s.Alone(s.Loft([V(12.97f, 70.97f, 20.59f), V(13.25f, 65.99f, 20.82f), V(13.53f, 61.01f, 20.49f)], [1.28f, 1.6f, .14f], [.67f, .67f, .09f], moss, up: V(.01f, .02f, 1)).Light(-.01f)); // stag.py:19 tuft
        s.Alone(s.Loft([V(18.14f, 78.11f, 20.87f), V(18.19f, 75.01f, 20.99f), V(18.23f, 71.91f, 20.54f)], [1.28f, 1.6f, .14f], [.67f, .67f, .09f], moss, up: V(.01f, .02f, 1)).Light(-.01f)); // stag.py:19 tuft
        s.Alone(s.Ball(V(15.04f, 72.29f, 21.71f), V(1.08f, 1.08f, 1.08f), haw).Light(.1f)); // stag.py:52 thornwold
        s.Alone(s.Loft([V(0, 47.94f, 13.16f), V(0, 52.17f, 11.75f), V(0, 55.46f, 8.93f)], [1.22f, .86f, .09f], null, bark).Light(.05f)); // stag.py:66 thornwold
        s.Alone(s.Loft([V(0, 47.94f, 7.52f), V(0, 53.11f, 6.11f), V(0, 57.34f, 3.29f)], [1.41f, .99f, .09f], null, bark).Light(.05f)); // stag.py:66 thornwold
        s.Alone(s.Loft([V(0, 47.94f, 1.88f), V(0, 52.64f, .47f), V(0, 56.4f, -2.35f)], [1.32f, .92f, .09f], null, bark).Light(.05f)); // stag.py:66 thornwold
        s.Alone(s.Loft([V(0, 46.29f, -3.76f), V(0, 50.29f, -5.17f), V(0, 53.34f, -7.99f)], [1.13f, .79f, .09f], null, bark).Light(.05f)); // stag.py:66 thornwold
        s.Alone(s.Loft([V(0, 44.65f, -9.4f), V(0, 47.94f, -10.81f), V(0, 50.29f, -13.63f)], [1.03f, .72f, .09f], null, bark).Light(.05f)); // stag.py:66 thornwold
        s.Alone(s.Loft([V(0, 45.21f, -15.04f), V(0, 47.94f, -16.45f), V(0, 49.73f, -19.27f)], [.85f, .59f, .09f], null, bark).Light(.05f)); // stag.py:66 thornwold
        s.Alone(s.Loft([V(0, 42.3f, -22.09f), V(0, 37.6f, -25.38f), V(0, 32.9f, -25.85f)], [1.96f, 2.44f, .14f], [1.03f, 1.03f, .09f], coat, up: V(.01f, .02f, 1)).Light(.04f)); // stag.py:19 tuft
        s.Alone(s.Loft([V(0, 43.24f, -21.62f), V(0, 39.95f, -25.38f), V(0, 36.66f, -26.32f)], [1.43f, 1.79f, .14f], [.75f, .75f, .09f], moss, up: V(.01f, .02f, 1))); // stag.py:19 tuft
        s.Alone(s.Loft([V(-6.46f, 6.02f, 9.16f), V(-6.96f, 4.14f, 9.22f), V(-7.46f, 2.26f, 8.53f)], [.98f, 1.22f, .14f], [.51f, .51f, .09f], moss, up: V(.01f, .02f, 1)).Light(.02f)); // stag.py:19 tuft
        s.Alone(s.Loft([V(-5.45f, 6.02f, 8.65f), V(-5.45f, 4.14f, 8.55f), V(-5.45f, 2.26f, 7.71f)], [.98f, 1.22f, .14f], [.51f, .51f, .09f], moss, up: V(.01f, .02f, 1)).Light(.02f)); // stag.py:19 tuft
        s.Alone(s.Loft([V(-4.45f, 6.02f, 9.16f), V(-3.94f, 4.14f, 9.22f), V(-3.44f, 2.26f, 8.53f)], [.98f, 1.22f, .14f], [.51f, .51f, .09f], moss, up: V(.01f, .02f, 1)).Light(.02f)); // stag.py:19 tuft
        s.Alone(s.Loft([V(-6.11f, 4.14f, 9.96f), V(-6.34f, 2.73f, 11.09f), V(-6.44f, .56f, 12.6f)], [1.03f, 1.27f, .85f], [1.13f, 1.41f, .75f], hoof, up: V(0, 1, .3f))); // stag.py:88 thornwold
        s.Alone(s.Loft([V(-4.79f, 4.14f, 9.96f), V(-4.56f, 2.73f, 11.09f), V(-4.46f, .56f, 12.6f)], [1.03f, 1.27f, .85f], [1.13f, 1.41f, .75f], hoof, up: V(0, 1, .3f))); // stag.py:88 thornwold
        s.Alone(s.Loft([V(-6.46f, 6.2f, -19.13f), V(-6.96f, 4.32f, -19.07f), V(-7.46f, 2.44f, -19.76f)], [.98f, 1.22f, .14f], [.51f, .51f, .09f], coat, up: V(.01f, .02f, 1)).Light(.02f)); // stag.py:19 tuft
        s.Alone(s.Loft([V(-5.45f, 6.2f, -19.65f), V(-5.45f, 4.32f, -19.74f), V(-5.45f, 2.44f, -20.59f)], [.98f, 1.22f, .14f], [.51f, .51f, .09f], coat, up: V(.01f, .02f, 1)).Light(.02f)); // stag.py:19 tuft
        s.Alone(s.Loft([V(-4.45f, 6.2f, -19.13f), V(-3.94f, 4.32f, -19.07f), V(-3.44f, 2.44f, -19.76f)], [.98f, 1.22f, .14f], [.51f, .51f, .09f], coat, up: V(.01f, .02f, 1)).Light(.02f)); // stag.py:19 tuft
        s.Alone(s.Loft([V(-6.11f, 4.32f, -18.33f), V(-6.34f, 2.82f, -17.11f), V(-6.44f, .56f, -15.51f)], [1.03f, 1.27f, .85f], [1.13f, 1.41f, .75f], hoof, up: V(0, 1, .3f))); // stag.py:88 thornwold
        s.Alone(s.Loft([V(-4.79f, 4.32f, -18.33f), V(-4.56f, 2.82f, -17.11f), V(-4.46f, .56f, -15.51f)], [1.03f, 1.27f, .85f], [1.13f, 1.41f, .75f], hoof, up: V(0, 1, .3f))); // stag.py:88 thornwold
        s.Alone(s.Loft([V(4.45f, 6.02f, 12.36f), V(3.94f, 4.14f, 12.42f), V(3.44f, 2.26f, 11.73f)], [.98f, 1.22f, .14f], [.51f, .51f, .09f], moss, up: V(.01f, .02f, 1)).Light(.02f)); // stag.py:19 tuft
        s.Alone(s.Loft([V(5.45f, 6.02f, 11.84f), V(5.45f, 4.14f, 11.75f), V(5.45f, 2.26f, 10.9f)], [.98f, 1.22f, .14f], [.51f, .51f, .09f], moss, up: V(.01f, .02f, 1)).Light(.02f)); // stag.py:19 tuft
        s.Alone(s.Loft([V(6.46f, 6.02f, 12.36f), V(6.96f, 4.14f, 12.42f), V(7.46f, 2.26f, 11.73f)], [.98f, 1.22f, .14f], [.51f, .51f, .09f], moss, up: V(.01f, .02f, 1)).Light(.02f)); // stag.py:19 tuft
        s.Alone(s.Loft([V(4.79f, 4.14f, 13.16f), V(4.56f, 2.73f, 14.29f), V(4.46f, .56f, 15.79f)], [1.03f, 1.27f, .85f], [1.13f, 1.41f, .75f], hoof, up: V(0, 1, .3f))); // stag.py:88 thornwold
        s.Alone(s.Loft([V(6.11f, 4.14f, 13.16f), V(6.34f, 2.73f, 14.29f), V(6.44f, .56f, 15.79f)], [1.03f, 1.27f, .85f], [1.13f, 1.41f, .75f], hoof, up: V(0, 1, .3f))); // stag.py:88 thornwold
        s.Alone(s.Loft([V(4.45f, 6.2f, -23.46f), V(3.94f, 4.32f, -23.4f), V(3.44f, 2.44f, -24.09f)], [.98f, 1.22f, .14f], [.51f, .51f, .09f], coat, up: V(.01f, .02f, 1)).Light(.02f)); // stag.py:19 tuft
        s.Alone(s.Loft([V(5.45f, 6.2f, -23.97f), V(5.45f, 4.32f, -24.06f), V(5.45f, 2.44f, -24.91f)], [.98f, 1.22f, .14f], [.51f, .51f, .09f], coat, up: V(.01f, .02f, 1)).Light(.02f)); // stag.py:19 tuft
        s.Alone(s.Loft([V(6.46f, 6.2f, -23.46f), V(6.96f, 4.32f, -23.4f), V(7.46f, 2.44f, -24.09f)], [.98f, 1.22f, .14f], [.51f, .51f, .09f], coat, up: V(.01f, .02f, 1)).Light(.02f)); // stag.py:19 tuft
        s.Alone(s.Loft([V(4.79f, 4.32f, -22.65f), V(4.56f, 2.82f, -21.43f), V(4.46f, .56f, -19.83f)], [1.03f, 1.27f, .85f], [1.13f, 1.41f, .75f], hoof, up: V(0, 1, .3f))); // stag.py:88 thornwold
        s.Alone(s.Loft([V(6.11f, 4.32f, -22.65f), V(6.34f, 2.82f, -21.43f), V(6.44f, .56f, -19.83f)], [1.03f, 1.27f, .85f], [1.13f, 1.41f, .75f], hoof, up: V(0, 1, .3f))); // stag.py:88 thornwold
    }
}
