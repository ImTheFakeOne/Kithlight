using Kithlight.Core.Models; using static Kithlight.Sculpting.Sculpt;
namespace Kithlight.Sculpting;

public static class Edelhare
{
    // Drafted from our concept sculpt by Drafts/draft.py. Units: 24 to a yalm of the concept.
    [Kith(38)] public static void Make(Sculpt s)
    {
        var pipfur = new Coat(Stuff.ShortFur, 0xC2D3D7, 0x8297A9, Gloss: 0); // 1A2232 3E4E64 5F7388 8297A9 A4B8C4 C2D3D7 DCE7E4 EFF5EE FDFDF6
        var pippit = new Coat(Stuff.Skin, 0x20202E, 0x14141E, Gloss: 0); // 0C0C14 14141E 20202E 30303E
        var edeleye = new Coat(Stuff.Ember, 0xB0DCE7, Gloss: 0, Glow: .9f); // 142030 3C7090 72ADC2 B0DCE7 F0FCFC
        var edelfelt = new Coat(Stuff.Skin, 0xD6D5C4, 0xA9AAA1, Gloss: 0); // 26282E 6C7074 8B8E8B A9AAA1 C1C2B4 D6D5C4 E6E5D2 F3F0E0 FCFAEE
        var pipleaf = new Coat(Stuff.Leaf, 0x579267, 0x2F644D, Gloss: .14f); // 0E1C1C 1A3A34 234E41 2F644D 3F7A59 579267 74A878 94BE8B B4D4A0
        var edelgold = new Coat(Stuff.Metal, 0xE8BD52, 0xC48B2F, Gloss: .2f); // 3A2012 8A5620 A77027 C48B2F D9A53F E8BD52 F3D26E FAE392 FFF2B4

        // Joints: see docs/SCULPT.md. Everything hangs on "root" until you say otherwise.

        s.Use("trunk");
        s.Loft([V(0, 4.6f, -6.81f), V(0, 7.73f, -5.15f), V(0, 13.8f, -2.39f), V(0, 20.79f, -.37f), V(0, 25.39f, .74f)], [2.02f, 5.52f, 4.78f, 4.32f, 2.94f], [2.02f, 5.52f, 4.78f, 4.6f, 3.13f], pipfur, up: V(0, .3f, -1)); // edelhare.py:33 edelhare, painted there
        s.Loft([V(0, 23.55f, .29f), V(0, 27.43f, 1.04f), V(0, 30.49f, 1.1f)], [3.59f, 2.94f, 2.76f], [3.68f, 3.13f, 2.76f], pipfur, up: V(0, .3f, -1)); // edelhare.py:35 edelhare
        s.Use("scut");
        s.Ball(V(0, 5.15f, -8.83f), V(2.39f, 2.39f, 2.21f), pipfur).Light(.08f); // edelhare.py:33 edelhare
        s.Use("head");
        s.Loft([V(0, 30.8f, -1.39f), V(0, 31.59f, .44f), V(0, 31.6f, 3.12f), V(0, 30.79f, 6.04f), V(0, 29.95f, 8.34f), V(0, 29.68f, 9.28f)], [1.84f, 3.31f, 3.4f, 2.39f, 1.56f, .74f], [1.84f, 3.04f, 3.04f, 2.3f, 1.47f, .74f], pipfur); // edelhare.py:36 edelhare, painted there
        s.Ball(V(.72f, 29.43f, 8.26f), V(.92f, .78f, 1.1f), pipfur).Light(.04f).Pair(); // edelhare.py:38 edelhare
        s.Loft([V(1.34f, 33.45f, 5.52f), V(2.89f, 33.62f, 4.69f), V(3.5f, 32.62f, 2.97f)], [.32f, .51f, .28f], [.29f, .41f, .28f], pipfur).Light(.06f).Pair(); // edelhare.py:38 edelhare
        s.Use("eye-1.05.16");
        s.Loft([V(-1.93f, 32.42f, 6.16f), V(-2.18f, 32.35f, 5.68f), V(-2.42f, 32.29f, 5.19f), V(-2.66f, 32.22f, 4.71f), V(-2.91f, 32.16f, 4.23f), V(-3.15f, 32.09f, 3.74f), V(-3.39f, 32.03f, 3.26f)], [0, .51f, .65f, .69f, .65f, .51f, 0], [0, 1.05f, 1.32f, 1.4f, 1.32f, 1.05f, 0], pippit, up: V(.07f, .98f, -.17f)); // anatomy.py:12 lambda
        s.Use("ck-1");
        s.Loft([V(2.68f, 29.72f, 2.57f), V(3.96f, 28.32f, 2.36f), V(4.95f, 26.6f, 1.87f)], [.81f, 1.01f, .11f], [.46f, .46f, .09f], edelfelt, up: V(.94f, .03f, .37f)).Pair(); // anatomy.py:8 lock
        s.Loft([V(2.68f, 29.31f, 2.59f), V(3.63f, 27.64f, 2.76f), V(4.22f, 25.6f, 2.74f)], [.81f, 1.01f, .11f], [.46f, .46f, .09f], edelfelt, up: V(.94f, .03f, .37f)).Pair(); // anatomy.py:8 lock
        s.Loft([V(2.68f, 28.9f, 2.61f), V(3.31f, 26.97f, 3.16f), V(3.5f, 24.61f, 3.6f)], [.81f, 1.01f, .11f], [.46f, .46f, .09f], edelfelt, up: V(.94f, .03f, .37f)).Pair(); // anatomy.py:8 lock
        s.Use("ear-1");
        s.Loft([V(-1.44f, 33.98f, .75f), V(-2.31f, 39.69f, -.71f), V(-3.75f, 46.66f, -1.82f), V(-3.55f, 51.93f, -4.09f)], [.92f, 1.84f, 2.02f, .13f], [.64f, .64f, .55f, .11f], pipleaf, up: V(0, .19f, 1.12f)); // edelhare.py:41 edelhare, painted there
        s.Use("ar-1");
        s.Loft([V(3.5f, 21.71f, .74f), V(3.86f, 17.2f, 1.84f), V(2.39f, 16.65f, 5.89f)], [2.12f, 1.47f, 1.06f], null, pipfur, up: V(0, 0, 1)).Light(.03f).Pair(); // edelhare.py:43 edelhare
        s.Use("pw-1");
        s.Ball(V(2.39f, 17, 5.7f), V(1.31f, 1.03f, 1.43f), edelfelt).Light(.04f).Pair(); // anatomy.py:21 paw
        s.Use("pw-1t0");
        s.Ball(V(3.27f, 16.2f, 6.62f), V(.47f, .6f, .71f), edelfelt).Light(.08f).Pair(); // anatomy.py:23 paw
        s.Use("pw-1t1");
        s.Ball(V(2.39f, 16, 6.94f), V(.47f, .6f, .71f), edelfelt).Light(.08f).Pair(); // anatomy.py:23 paw
        s.Use("pw-1t2");
        s.Ball(V(1.51f, 16.2f, 6.62f), V(.47f, .6f, .71f), edelfelt).Light(.08f).Pair(); // anatomy.py:23 paw
        s.Use("hq-1");
        s.Loft([V(3.31f, 9.38f, -5.34f), V(4.78f, 7.52f, -1.56f), V(5.15f, 6.81f, 1.93f)], [2.76f, 3.5f, 1.93f], [4.05f, 4.42f, 2.3f], pipfur, up: V(0, 0, 1)).Light(.02f).Pair(); // edelhare.py:44 edelhare
        s.Use("sn-1");
        s.Loft([V(5.15f, 6.81f, 1.93f), V(4.6f, 4.14f, -1.43f), V(4.05f, 1.47f, -4.05f)], [1.84f, 1.38f, 1.01f], null, pipfur, up: V(0, 0, 1)).Light(-.02f).Pair(); // edelhare.py:45 edelhare
        s.Use("ft-1");
        s.Loft([V(4.05f, 1.47f, -4.05f), V(4.05f, 1.01f, -.37f), V(4.05f, .83f, 3.5f)], [1.1f, 1.56f, 1.01f], [1.01f, 1.1f, .74f], edelfelt, up: V(0, 1, .1f)).Light(.03f).Pair(); // edelhare.py:45 edelhare
        s.Use("eye1.05.16");
        s.Loft([V(3.39f, 32.03f, 3.26f), V(3.15f, 32.09f, 3.74f), V(2.91f, 32.16f, 4.23f), V(2.66f, 32.22f, 4.71f), V(2.42f, 32.29f, 5.19f), V(2.18f, 32.35f, 5.68f), V(1.93f, 32.42f, 6.16f)], [0, .51f, .65f, .69f, .65f, .51f, 0], [0, 1.05f, 1.32f, 1.4f, 1.32f, 1.05f, 0], pippit, up: V(-.07f, .98f, -.17f)); // anatomy.py:12 lambda
        s.Use("ck1");
        s.Use("ear1");
        s.Loft([V(1.44f, 33.98f, .75f), V(3.05f, 39.69f, -.71f), V(4.49f, 46.66f, -1.82f), V(4.29f, 51.93f, -4.09f)], [.92f, 1.84f, 2.02f, .13f], [.64f, .64f, .55f, .11f], pipleaf, up: V(0, .19f, 1.12f)); // edelhare.py:41 edelhare, painted there
        s.Use("ar1");
        s.Use("pw1");
        s.Use("pw1t0");
        s.Use("pw1t1");
        s.Use("pw1t2");
        s.Use("hq1");
        s.Use("sn1");
        s.Use("ft1");
        s.Use("ruff0");
        s.Loft([V(2.38f, 25.94f, .48f), V(4.84f, 25.15f, .29f), V(6.5f, 24.02f, .2f), V(7.42f, 23.07f, .17f)], [.87f, 1.75f, 1.36f, .09f], [.35f, .52f, .45f, .07f], edelfelt, up: V(.95f, .29f, -.1f)).Light(-.14f).Pair(); // edelhare.py:8 bract, painted there
        s.Loft([V(1.78f, 25.94f, 2.33f), V(3.75f, 24.6f, 3.52f), V(5.13f, 22.89f, 4.13f), V(5.92f, 21.5f, 4.37f)], [.87f, 1.75f, 1.36f, .09f], [.35f, .52f, .45f, .07f], edelfelt, up: V(.71f, .29f, .64f)).Light(-.14f).Pair(); // edelhare.py:8 bract, painted there
        s.Loft([V(0, 25.94f, 3.13f), V(0, 24.07f, 5.11f), V(0, 21.8f, 6.25f), V(0, 19.98f, 6.77f)], [.87f, 1.75f, 1.36f, .09f], [.35f, .52f, .45f, .07f], edelfelt, up: V(0, .29f, .96f)).Light(-.14f); // edelhare.py:8 bract, painted there
        s.Use("ruff1");
        s.Loft([V(2.28f, 25.94f, 1.47f), V(4.66f, 24.91f, 1.99f), V(6.27f, 23.53f, 2.24f), V(7.17f, 22.39f, 2.33f)], [.87f, 1.75f, 1.36f, .09f], [.35f, .52f, .45f, .07f], edelfelt, up: V(.91f, .29f, .29f)).Light(-.1f).Pair(); // edelhare.py:8 bract, painted there
        s.Loft([V(.98f, 25.94f, 2.92f), V(2.14f, 24.27f, 4.65f), V(2.99f, 22.22f, 5.6f), V(3.49f, 20.56f, 6.01f)], [.87f, 1.75f, 1.36f, .09f], [.35f, .52f, .45f, .07f], edelfelt, up: V(.39f, .29f, .87f)).Light(-.1f).Pair(); // edelhare.py:8 bract, painted there
        s.Use("br00");
        s.Loft([V(0, 23.76f, 5.21f), V(1.92f, 23.91f, 5.71f), V(3.95f, 23.94f, 5.81f), V(5.49f, 23.92f, 5.73f)], [.83f, 1.66f, 1.29f, .09f], [.33f, .5f, .43f, .07f], edelfelt, up: V(0, .29f, .96f)).Light(.04f); // edelhare.py:8 bract, painted there
        s.Loft([V(0, 23.76f, 5.21f), V(-.39f, 25.54f, 5.2f), V(-.8f, 27.3f, 4.76f), V(-1.11f, 28.58f, 4.28f)], [.83f, 1.66f, 1.29f, .09f], [.33f, .5f, .43f, .07f], edelfelt, up: V(0, .29f, .96f)).Light(.04f); // edelhare.py:8 bract, painted there
        s.Loft([V(0, 23.76f, 5.21f), V(-1.59f, 23.17f, 5.91f), V(-3.27f, 22.42f, 6.23f), V(-4.54f, 21.81f, 6.32f)], [.83f, 1.66f, 1.29f, .09f], [.33f, .5f, .43f, .07f], edelfelt, up: V(0, .29f, .96f)).Light(.04f); // edelhare.py:8 bract, painted there
        s.Loft([V(0, 23.76f, 5.21f), V(1.21f, 22.46f, 6.15f), V(2.49f, 20.95f, 6.71f), V(3.46f, 19.76f, 6.98f)], [.83f, 1.66f, 1.29f, .09f], [.33f, .5f, .43f, .07f], edelfelt, up: V(0, .29f, .96f)).Light(.04f); // edelhare.py:8 bract, painted there
        s.Use("br01");
        s.Loft([V(0, 23.76f, 5.21f), V(1.26f, 25.43f, 5.26f), V(2.59f, 27.06f, 4.89f), V(3.6f, 28.25f, 4.46f)], [.83f, 1.66f, 1.29f, .09f], [.33f, .5f, .43f, .07f], edelfelt, up: V(0, .29f, .96f)).Light(-.04f); // edelhare.py:8 bract, painted there
        s.Loft([V(0, 23.76f, 5.21f), V(-1.9f, 24.79f, 5.46f), V(-3.92f, 25.76f, 5.3f), V(-5.44f, 26.44f, 5.03f)], [.83f, 1.66f, 1.29f, .09f], [.33f, .5f, .43f, .07f], edelfelt, up: V(0, .29f, .96f)).Light(-.04f); // edelhare.py:8 bract, painted there
        s.Loft([V(0, 23.76f, 5.21f), V(-.45f, 22.04f, 6.28f), V(-.92f, 20.1f, 6.98f), V(-1.27f, 18.58f, 7.36f)], [.83f, 1.66f, 1.29f, .09f], [.33f, .5f, .43f, .07f], edelfelt, up: V(0, .29f, .96f)).Light(-.04f); // edelhare.py:8 bract, painted there
        s.Use("br10");
        s.Loft([V(0, 23.84f, 5.47f), V(1.1f, 24.65f, 6.09f), V(2.27f, 25.39f, 6.33f), V(3.15f, 25.9f, 6.35f)], [.75f, 1.49f, 1.16f, .09f], [.3f, .45f, .39f, .07f], edelfelt, up: V(0, .29f, .96f)).Light(.04f); // edelhare.py:8 bract, painted there
        s.Loft([V(0, 23.84f, 5.47f), V(-.98f, 24.64f, 6.05f), V(-2.01f, 25.35f, 6.24f), V(-2.79f, 25.84f, 6.23f)], [.75f, 1.49f, 1.16f, .09f], [.3f, .45f, .39f, .07f], edelfelt, up: V(0, .29f, .96f)).Light(.04f); // edelhare.py:8 bract, painted there
        s.Loft([V(0, 23.84f, 5.47f), V(-.03f, 22.96f, 6.56f), V(-.06f, 21.91f, 7.28f), V(-.08f, 21.07f, 7.68f)], [.75f, 1.49f, 1.16f, .09f], [.3f, .45f, .39f, .07f], edelfelt, up: V(0, .29f, .96f)).Light(.04f); // edelhare.py:8 bract, painted there
        s.Use("br11");
        s.Loft([V(0, 23.84f, 5.47f), V(.03f, 25.35f, 5.91f), V(.06f, 26.82f, 5.95f), V(.09f, 27.88f, 5.83f)], [.75f, 1.49f, 1.16f, .09f], [.3f, .45f, .39f, .07f], edelfelt, up: V(0, .29f, .96f)).Light(-.04f); // edelhare.py:8 bract, painted there
        s.Loft([V(0, 23.84f, 5.47f), V(1.12f, 23.43f, 6.48f), V(2.3f, 22.87f, 7.13f), V(3.19f, 22.41f, 7.46f)], [.75f, 1.49f, 1.16f, .09f], [.3f, .45f, .39f, .07f], edelfelt, up: V(0, .29f, .96f)).Light(-.04f).Pair(); // edelhare.py:8 bract, painted there
        s.Use("rest");
        s.Alone(s.Ball(V(0, 30.14f, 9.26f), V(.63f, .46f, .39f), pippit).Light(.3f)); // edelhare.py:36 edelhare
        s.Alone(s.Loft([V(-2.6f, 32.17f, 5.98f), V(-2.77f, 32.13f, 5.64f), V(-2.94f, 32.08f, 5.3f), V(-3.11f, 32.04f, 4.96f), V(-3.28f, 31.99f, 4.62f), V(-3.45f, 31.95f, 4.28f), V(-3.62f, 31.9f, 3.94f)], [0, .36f, .46f, .48f, .46f, .36f, 0], [0, .58f, .74f, .78f, .74f, .58f, 0], edeleye, up: V(.07f, .98f, -.17f))); // anatomy.py:12 lambda
        s.Alone(s.Loft([V(3.46f, 31.44f, 5.22f), V(3.42f, 32.08f, 5.11f), V(3.37f, 32.73f, 5)], [.05f, .48f, .05f], null, pippit, up: V(.45f, -.12f, -.89f)).Pair()); // anatomy.py:18 eye
        s.Alone(s.Loft([V(3.62f, 31.9f, 3.94f), V(3.45f, 31.95f, 4.28f), V(3.28f, 31.99f, 4.62f), V(3.11f, 32.04f, 4.96f), V(2.94f, 32.08f, 5.3f), V(2.77f, 32.13f, 5.64f), V(2.6f, 32.17f, 5.98f)], [0, .36f, .46f, .48f, .46f, .36f, 0], [0, .58f, .74f, .78f, .74f, .58f, 0], edeleye, up: V(-.07f, .98f, -.17f))); // anatomy.py:12 lambda
        s.Alone(s.Ball(V(1.16f, 24, 6), V(1.05f, 1.05f, 1.05f), edelgold)); // edelhare.py:14 flower
        s.Alone(s.Ball(V(.36f, 25.05f, 5.68f), V(1.05f, 1.05f, 1.05f), edelgold)); // edelhare.py:14 flower
        s.Alone(s.Ball(V(-.94f, 24.65f, 5.8f), V(1.05f, 1.05f, 1.05f), edelgold)); // edelhare.py:14 flower
        s.Alone(s.Ball(V(-.94f, 23.34f, 6.19f), V(1.05f, 1.05f, 1.05f), edelgold)); // edelhare.py:14 flower
        s.Alone(s.Ball(V(.36f, 22.94f, 6.32f), V(1.05f, 1.05f, 1.05f), edelgold)); // edelhare.py:14 flower
        s.Alone(s.Ball(V(0, 24, 6), V(1.05f, 1.05f, 1.05f), edelgold)); // edelhare.py:14 flower
    }
}
