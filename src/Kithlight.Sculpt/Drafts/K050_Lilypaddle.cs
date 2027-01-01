using Kithlight.Core.Models; using static Kithlight.Sculpting.Sculpt;
namespace Kithlight.Sculpting;

public static class Lilypaddle
{
    // Drafted from our concept sculpt by Drafts/draft.py. Units: 24 to a yalm of the concept.
    [Kith(50)] public static void Make(Sculpt s)
    {
        var cow = new Coat(Stuff.Skin, 0x527684, 0x2B485D, Gloss: .18f); // 0C1522 162537 1F354A 2B485D 3C5D71 527684 729498 9BB4AC CBD6C1
        var belly = new Coat(Stuff.WetSkin, 0xBABAA2, 0x838D86, Gloss: 0); // 232A38 4A5560 667274 838D86 9FA595 BABAA2 D3CEAF E5DEBE F4ECCE
        var eye = new Coat(Stuff.Ember, 0x2E2430, Gloss: 0, Glow: .9f); // 0B0910 100C14 1A141D 2E2430 54424C
        var leaf_eye = new Coat(Stuff.Ember, 0x86B83C, Gloss: 0, Glow: .9f); // 3F6A2C 3F6A2C 86B83C D5EF7A
        var glint = new Coat(Stuff.Ember, 0xFFFFFF, Gloss: 0, Glow: .9f); // CFE0E6 E8F3F2 FFFFFF
        var tusk = new Coat(Stuff.Horn, 0xD4C299, 0xB6A180, Gloss: 0); // 2A2024 6D5A50 937E68 B6A180 D4C299 E9DBB5 F8EFD2
        var puddle = new Coat(Stuff.Ember, 0xA1D7D5, Gloss: 0, Glow: .9f); // 1B3A5A 28597F 35769C 4B96B4 6FB6C5 A1D7D5 DFF5EA
        var mossy = new Coat(Stuff.Moss, 0x527D3D, 0x2F5633, Gloss: 0); // 101D1A 1B3528 24452E 2F5633 3E6937 527D3D 6A9145 87A652 A6BD61
        var weed = new Coat(Stuff.Skin, 0x518047, 0x2B5539, Gloss: 0); // 0C1C1A 173228 204331 2B5539 3B6A41 518047 6E964C 8EAB57 B0BF66
        var lily = new Coat(Stuff.Leaf, 0x679E48, 0x336D39, Gloss: 0); // 0E211E 1A3D2C 255433 336D39 49863F 679E48 8DB654 B3CC6A D6DD8C
        var lotus = new Coat(Stuff.Skin, 0xE18BA0, 0xB95077, Gloss: 0); // 4A1836 7E2C52 9D3B64 B95077 D06D8C E18BA0 EDAAB3 F7C8C7 FDE4DA
        var coin = new Coat(Stuff.Skin, 0xF1C254, 0xC58729, Gloss: .4f); // 3A200F 7A4818 A1671F C58729 DEA638 F1C254 FDDA78 FFEAA2 FFF6CC
        var frog = new Coat(Stuff.Skin, 0xD5A835, 0x9B6F1C, Gloss: .2f); // 231608 5A3A10 7A5415 9B6F1C BB8C24 D5A835 E8C34E F4DA75 FBEEA0
        var padrim = new Coat(Stuff.Skin, 0xA34A3A, 0x883935, Gloss: 0); // 3A1720 6D2B30 883935 A34A3A BA6244 CF7C50

        // Joints: see docs/SCULPT.md. Everything hangs on "root" until you say otherwise.

        s.Use("body");
        s.Loft([V(0, 15, -35.5f), V(0, 15, -27), V(0, 15, -16.5f), V(0, 15, -2.5f), V(0, 15, 10.5f), V(0, 15, 21.5f)], [3.48f, 6.09f, 11.6f, 14.5f, 13.49f, 9.57f], [2.6f, 4.68f, 9.88f, 13, 12.35f, 9.62f], cow, sq: 2.15f); // seacow.py:56 seacow, painted there
        s.Use("tail");
        s.Loft([V(0, 15, -31.5f), V(0, 15, -37.5f), V(0, 15, -44), V(0, 15, -50.5f), V(0, 15, -54.5f)], [3.48f, 8.99f, 12.18f, 9.57f, 1.74f], [2.32f, 1.45f, 1.16f, .87f, .43f], cow).Light(.03f); // seacow.py:57 seacow, painted there
        s.Use("head");
        s.Loft([V(0, 16.45f, 15.1f), V(0, 17.55f, 21.2f), V(0, 16.8f, 26.8f), V(0, 14.02f, 31.89f), V(0, 12.1f, 35.16f), V(0, 11.63f, 36.63f)], [8.65f, 8.84f, 8.08f, 6.58f, 5.45f, 3.2f], [8.27f, 8.46f, 7.71f, 6.02f, 4.7f, 2.82f], cow, sq: 2.25f); // seacow.py:60 seacow, painted there
        s.Loft([V(5.08f, 20.84f, 25.56f), V(7.43f, 19.92f, 28.14f), V(6.02f, 17.63f, 31.38f)], [1.13f, 1.79f, .56f], [.85f, 1.13f, .38f], cow).Light(.12f).Pair(); // seacow.py:63 seacow
        s.Use("muzzle");
        s.Ball(V(3.57f, 10.86f, 33.94f), V(4.04f, 3.57f, 3.29f), belly).Pair(); // seacow.py:62 seacow, painted there
        s.Use("flip-1");
        s.Loft([V(10.44f, 10.06f, 12.5f), V(17.98f, 6.44f, 10), V(22.16f, 3.89f, 6.09f), V(24.95f, 2.19f, 3.49f)], [5.03f, 5.9f, 5.47f, 2.19f], [3.68f, 2.3f, 1.73f, .92f], cow, up: V(.3f, 1, .1f)).Light(.03f).Pair(); // seacow.py:67 seacow
        s.Use("flip1");
        s.Use("bank0");
        s.Ball(V(0, 26.71f, 11.28f), V(2.5f, 2.12f, 2.5f), mossy).Light(-.04f); // seacow.py:83 pond
        s.Ball(V(7.37f, 26.63f, 7.55f), V(1.85f, 1.58f, 1.85f), mossy).Light(.04f).Pair(); // seacow.py:83 pond
        s.Ball(V(10.9f, 26.55f, -1.68f), V(3, 2.55f, 3), mossy); // seacow.py:83 pond
        s.Ball(V(8.73f, 26.48f, -11.61f), V(2.76f, 2.35f, 2.76f), mossy).Light(-.04f); // seacow.py:83 pond
        s.Ball(V(2.01f, 26.44f, -17.04f), V(1.8f, 1.53f, 1.8f), mossy).Light(.04f); // seacow.py:83 pond
        s.Ball(V(-5.76f, 26.41f, -15.14f), V(2.78f, 2.36f, 2.78f), mossy); // seacow.py:83 pond
        s.Ball(V(-10.53f, 26.41f, -6.91f), V(2.99f, 2.54f, 2.99f), mossy).Light(-.04f); // seacow.py:83 pond
        s.Ball(V(-9.8f, 26.44f, 3.37f), V(1.85f, 1.57f, 1.85f), mossy).Light(.04f); // seacow.py:83 pond
        s.Ball(V(-3.95f, 26.48f, 10.32f), V(2.52f, 2.14f, 2.52f), mossy); // seacow.py:83 pond
        s.Use("bank1");
        s.Ball(V(3.95f, 26.75f, 10.32f), V(1.92f, 1.63f, 1.92f), mossy); // seacow.py:83 pond
        s.Ball(V(9.8f, 26.83f, 3.37f), V(2.37f, 2.01f, 2.37f), mossy).Light(-.04f); // seacow.py:83 pond
        s.Ball(V(10.53f, 26.91f, -6.91f), V(3.19f, 2.71f, 3.19f), mossy).Light(.04f); // seacow.py:83 pond
        s.Ball(V(5.76f, 26.96f, -15.14f), V(2.11f, 1.79f, 2.11f), mossy); // seacow.py:83 pond
        s.Ball(V(-2.01f, 27, -17.04f), V(2.12f, 1.8f, 2.12f), mossy).Light(-.04f); // seacow.py:83 pond
        s.Ball(V(-8.73f, 27.01f, -11.61f), V(3.19f, 2.71f, 3.19f), mossy).Light(.04f); // seacow.py:83 pond
        s.Ball(V(-10.9f, 27, -1.68f), V(2.35f, 2, 2.35f), mossy); // seacow.py:83 pond
        s.Use("weed0-1");
        s.Loft([V(-5.69f, 27.01f, 9.04f), V(-12.84f, 26.56f, 8.84f), V(-15.53f, 25.13f, 8.54f), V(-15.23f, 23.67f, 8.24f)], [1.2f, 1.7f, 1.5f, .2f], [.5f, .5f, .4f, .1f], weed, up: V(-1, .12f, 0)); // seacow.py:86 pond
        s.Loft([V(-10.71f, 27.01f, .92f), V(-14.1f, 26, .72f), V(-15.53f, 23.82f, .74f), V(-14.99f, 21.58f, .92f)], [1.2f, 1.7f, 1.5f, .2f], [.5f, .5f, .4f, .1f], weed, up: V(-1, .12f, 0)); // seacow.py:86 pond
        s.Loft([V(-10.65f, 27.01f, -7.2f), V(-14.08f, 26.68f, -7.4f), V(-15.53f, 25.42f, -7.72f), V(-15.24f, 24.13f, -8.05f)], [1.2f, 1.7f, 1.5f, .2f], [.5f, .5f, .4f, .1f], weed, up: V(-1, .12f, 0)); // seacow.py:86 pond
        s.Loft([V(-5.3f, 27.01f, -15.32f), V(-12.74f, 26.19f, -15.52f), V(-15.53f, 24.26f, -16.14f), V(-15.46f, 22.27f, -16.92f)], [1.2f, 1.7f, 1.5f, .2f], [.5f, .5f, .4f, .1f], weed, up: V(-1, .12f, 0)); // seacow.py:86 pond
        s.Use("weed1-1");
        s.Loft([V(-9.17f, 27.01f, 4.98f), V(-13.71f, 23.71f, 4.78f), V(-15.53f, 18.42f, 4.71f), V(-15.05f, 12.99f, 4.75f)], [1.2f, 1.7f, 1.5f, .2f], [.5f, .5f, .4f, .1f], mossy, up: V(-1, .12f, 0)).Light(.03f); // seacow.py:86 pond
        s.Loft([V(-11.16f, 27.01f, -3.14f), V(-14.21f, 24.55f, -3.34f), V(-15.53f, 20.4f, -3.42f), V(-15.06f, 16.14f, -3.4f)], [1.2f, 1.7f, 1.5f, .2f], [.5f, .5f, .4f, .1f], mossy, up: V(-1, .12f, 0)).Light(.03f); // seacow.py:86 pond
        s.Loft([V(-9.01f, 27.01f, -11.26f), V(-13.67f, 23.41f, -11.46f), V(-15.53f, 17.7f, -12), V(-15.41f, 11.84f, -12.67f)], [1.2f, 1.7f, 1.5f, .2f], [.5f, .5f, .4f, .1f], mossy, up: V(-1, .12f, 0)).Light(.03f); // seacow.py:86 pond
        s.Use("weed01");
        s.Loft([V(5.69f, 27.01f, 9.04f), V(12.84f, 26.37f, 8.84f), V(15.53f, 24.69f, 8.54f), V(15.23f, 22.97f, 8.24f)], [1.2f, 1.7f, 1.5f, .2f], [.5f, .5f, .4f, .1f], weed, up: V(1, .12f, 0)); // seacow.py:86 pond
        s.Loft([V(10.71f, 27.01f, .92f), V(14.1f, 25.72f, .72f), V(15.53f, 23.15f, .74f), V(15.46f, 20.51f, .92f)], [1.2f, 1.7f, 1.5f, .2f], [.5f, .5f, .4f, .1f], weed, up: V(1, .12f, 0)); // seacow.py:86 pond
        s.Loft([V(10.65f, 27.01f, -7.2f), V(14.08f, 26.52f, -7.4f), V(15.53f, 25.04f, -7.72f), V(15.21f, 23.52f, -8.05f)], [1.2f, 1.7f, 1.5f, .2f], [.5f, .5f, .4f, .1f], weed, up: V(1, .12f, 0)); // seacow.py:86 pond
        s.Loft([V(5.3f, 27.01f, -15.32f), V(12.74f, 25.94f, -15.52f), V(15.53f, 23.66f, -16.14f), V(14.99f, 21.33f, -16.92f)], [1.2f, 1.7f, 1.5f, .2f], [.5f, .5f, .4f, .1f], weed, up: V(1, .12f, 0)); // seacow.py:86 pond
        s.Use("weed11");
        s.Loft([V(9.17f, 27.01f, 4.98f), V(13.71f, 23.9f, 4.78f), V(15.53f, 18.86f, 4.71f), V(15.4f, 13.69f, 4.75f)], [1.2f, 1.7f, 1.5f, .2f], [.5f, .5f, .4f, .1f], mossy, up: V(1, .12f, 0)).Light(.03f); // seacow.py:86 pond
        s.Loft([V(11.16f, 27.01f, -3.14f), V(14.21f, 24.7f, -3.34f), V(15.53f, 20.75f, -3.42f), V(15.39f, 16.69f, -3.4f)], [1.2f, 1.7f, 1.5f, .2f], [.5f, .5f, .4f, .1f], mossy, up: V(1, .12f, 0)).Light(.03f); // seacow.py:86 pond
        s.Loft([V(9.01f, 27.01f, -11.26f), V(13.67f, 23.61f, -11.46f), V(15.53f, 18.17f, -12), V(15.04f, 12.59f, -12.67f)], [1.2f, 1.7f, 1.5f, .2f], [.5f, .5f, .4f, .1f], mossy, up: V(1, .12f, 0)).Light(.03f); // seacow.py:86 pond
        s.Use("pad3");
        s.Net(9, [-4.51f, 27.96f, 2.88f, -4.51f, 27.96f, 2.88f, -4.51f, 27.96f, 2.88f, -4.51f, 27.96f, 2.88f, -4.51f, 27.96f, 2.88f, -4.51f, 27.96f, 2.88f, -4.51f, 27.96f, 2.88f, -4.51f, 27.96f, 2.88f, -4.51f, 27.96f, 2.88f, -3.69f, 27.96f, 3.2f, -3.71f, 27.96f, 2.52f, -4.12f, 27.96f, 2.13f, -4.68f, 27.96f, 2.02f, -5.21f, 27.96f, 2.43f, -5.36f, 27.96f, 3.08f, -5.04f, 27.96f, 3.55f, -4.51f, 27.96f, 3.75f, -3.88f, 27.96f, 3.49f, -3.29f, 27.97f, 3.35f, -3.32f, 27.97f, 2.33f, -3.93f, 27.97f, 1.75f, -4.77f, 27.97f, 1.58f, -5.56f, 27.97f, 2.2f, -5.78f, 27.97f, 3.18f, -5.3f, 27.97f, 3.88f, -4.51f, 27.97f, 4.18f, -3.56f, 27.97f, 3.8f, -2.47f, 27.99f, 3.67f, -2.52f, 27.99f, 1.97f, -3.55f, 27.99f, 1, -4.94f, 27.99f, .72f, -6.27f, 27.99f, 1.75f, -6.64f, 27.99f, 3.38f, -5.83f, 27.99f, 4.55f, -4.51f, 27.99f, 5.04f, -2.93f, 27.99f, 4.41f, -2.07f, 28.02f, 3.83f, -2.13f, 28.02f, 1.79f, -3.36f, 28.02f, .62f, -5.03f, 28.02f, .29f, -6.62f, 28.02f, 1.52f, -7.06f, 28.02f, 3.48f, -6.1f, 28.02f, 4.88f, -4.51f, 28.02f, 5.48f, -2.62f, 28.02f, 4.72f, -1.25f, 28.09f, 4.14f, -1.34f, 28.09f, 1.42f, -2.97f, 28.09f, -.14f, -5.2f, 28.09f, -.57f, -7.32f, 28.09f, 1.07f, -7.91f, 28.09f, 3.68f, -6.63f, 28.09f, 5.55f, -4.51f, 28.09f, 6.34f, -1.99f, 28.09f, 5.33f, -.44f, 28.21f, 4.46f, -.54f, 28.21f, 1.06f, -2.59f, 28.21f, -.89f, -5.37f, 28.21f, -1.44f, -8.02f, 28.21f, .62f, -8.77f, 28.21f, 3.88f, -7.16f, 28.21f, 6.22f, -4.52f, 28.21f, 7.21f, -1.36f, 28.21f, 5.94f, -.04f, 28.3f, 4.62f, -.15f, 28.3f, .87f, -2.4f, 28.3f, -1.27f, -5.46f, 28.3f, -1.87f, -8.38f, 28.3f, .4f, -9.19f, 28.3f, 3.98f, -7.42f, 28.3f, 6.55f, -4.52f, 28.3f, 7.64f, -1.04f, 28.3f, 6.25f, .78f, 28.52f, 4.93f, .65f, 28.52f, .51f, -2.01f, 28.52f, -2.02f, -5.63f, 28.52f, -2.73f, -9.08f, 28.52f, -.06f, -10.04f, 28.52f, 4.18f, -7.95f, 28.52f, 7.22f, -4.52f, 28.52f, 8.51f, -.41f, 28.52f, 6.86f], lily); // seacow.py:18 lilypad, painted there
        s.Use("pad4");
        s.Net(9, [4.29f, 27.91f, -10, 4.29f, 27.91f, -10, 4.29f, 27.91f, -10, 4.29f, 27.91f, -10, 4.29f, 27.91f, -10, 4.29f, 27.91f, -10, 4.29f, 27.91f, -10, 4.29f, 27.91f, -10, 4.29f, 27.91f, -10, 3.6f, 27.91f, -10.39f, 3.54f, 27.91f, -9.78f, 3.82f, 27.91f, -9.33f, 4.34f, 27.91f, -9.22f, 4.91f, 27.91f, -9.46f, 5.08f, 27.91f, -10.07f, 4.87f, 27.91f, -10.55f, 4.41f, 27.91f, -10.8f, 3.81f, 27.91f, -10.62f, 3.25f, 27.92f, -10.59f, 3.17f, 27.92f, -9.66f, 3.59f, 27.92f, -8.99f, 4.36f, 27.92f, -8.83f, 5.22f, 27.92f, -9.19f, 5.48f, 27.92f, -10.11f, 5.16f, 27.92f, -10.83f, 4.46f, 27.92f, -11.19f, 3.58f, 27.92f, -10.93f, 2.56f, 27.94f, -10.98f, 2.41f, 27.94f, -9.44f, 3.11f, 27.94f, -8.32f, 4.4f, 27.94f, -8.06f, 5.85f, 27.94f, -8.66f, 6.27f, 27.94f, -10.18f, 5.75f, 27.94f, -11.38f, 4.58f, 27.94f, -11.99f, 3.1f, 27.94f, -11.54f, 2.21f, 27.96f, -11.17f, 2.04f, 27.96f, -9.33f, 2.88f, 27.96f, -7.99f, 4.42f, 27.96f, -7.67f, 6.16f, 27.96f, -8.39f, 6.66f, 27.96f, -10.21f, 6.04f, 27.96f, -11.65f, 4.64f, 27.96f, -12.39f, 2.86f, 27.96f, -11.85f, 1.51f, 28.03f, -11.56f, 1.29f, 28.03f, -9.1f, 2.41f, 28.03f, -7.32f, 4.47f, 28.03f, -6.89f, 6.78f, 28.03f, -7.85f, 7.45f, 28.03f, -10.28f, 6.62f, 28.03f, -12.2f, 4.75f, 28.03f, -13.18f, 2.38f, 28.03f, -12.47f, .82f, 28.15f, -11.95f, .54f, 28.15f, -8.88f, 1.94f, 28.15f, -6.65f, 4.51f, 28.15f, -6.12f, 7.4f, 28.15f, -7.31f, 8.24f, 28.15f, -10.36f, 7.2f, 28.15f, -12.76f, 4.87f, 28.15f, -13.98f, 1.91f, 28.15f, -13.08f, .47f, 28.23f, -12.15f, .16f, 28.23f, -8.77f, 1.7f, 28.23f, -6.31f, 4.53f, 28.23f, -5.73f, 7.71f, 28.23f, -7.05f, 8.64f, 28.23f, -10.39f, 7.49f, 28.23f, -13.03f, 4.93f, 28.23f, -14.37f, 1.67f, 28.23f, -13.39f, -.22f, 28.43f, -12.54f, -.59f, 28.43f, -8.54f, 1.23f, 28.43f, -5.64f, 4.58f, 28.43f, -4.95f, 8.33f, 28.43f, -6.51f, 9.43f, 28.43f, -10.46f, 8.07f, 28.43f, -13.58f, 5.04f, 28.43f, -15.17f, 1.19f, 28.43f, -14.01f], lily); // seacow.py:18 lilypad, painted there
        s.Use("pad5");
        s.Net(9, [5.58f, 27.96f, 1.2f, 5.58f, 27.96f, 1.2f, 5.58f, 27.96f, 1.2f, 5.58f, 27.96f, 1.2f, 5.58f, 27.96f, 1.2f, 5.58f, 27.96f, 1.2f, 5.58f, 27.96f, 1.2f, 5.58f, 27.96f, 1.2f, 5.58f, 27.96f, 1.2f, 5.79f, 27.96f, .62f, 5.31f, 27.96f, .66f, 5.01f, 27.96f, .93f, 5, 27.96f, 1.33f, 5.26f, 27.96f, 1.74f, 5.74f, 27.96f, 1.79f, 6.07f, 27.96f, 1.57f, 6.2f, 27.96f, 1.18f, 5.98f, 27.96f, .76f, 5.89f, 27.96f, .33f, 5.18f, 27.96f, .39f, 4.72f, 27.96f, .79f, 4.71f, 27.96f, 1.4f, 5.09f, 27.96f, 2.01f, 5.82f, 27.96f, 2.09f, 6.31f, 27.96f, 1.75f, 6.51f, 27.96f, 1.17f, 6.19f, 27.96f, .54f, 6.1f, 27.98f, -.26f, 4.91f, 27.98f, -.14f, 4.15f, 27.98f, .52f, 4.13f, 27.98f, 1.54f, 4.77f, 27.98f, 2.55f, 5.98f, 27.98f, 2.69f, 6.8f, 27.98f, 2.11f, 7.14f, 27.98f, 1.16f, 6.59f, 27.98f, .1f, 6.2f, 28, -.55f, 4.78f, 28, -.41f, 3.86f, 28, .39f, 3.83f, 28, 1.6f, 4.61f, 28, 2.82f, 6.06f, 28, 2.98f, 7.05f, 28, 2.3f, 7.45f, 28, 1.15f, 6.79f, 28, -.12f, 6.41f, 28.05f, -1.13f, 4.51f, 28.05f, -.95f, 3.29f, 28.05f, .12f, 3.25f, 28.05f, 1.74f, 4.28f, 28.05f, 3.36f, 6.21f, 28.05f, 3.58f, 7.54f, 28.05f, 2.66f, 8.07f, 28.05f, 1.13f, 7.19f, 28.05f, -.56f, 6.61f, 28.14f, -1.71f, 4.25f, 28.14f, -1.49f, 2.72f, 28.14f, -.15f, 2.67f, 28.14f, 1.87f, 3.96f, 28.14f, 3.9f, 6.37f, 28.14f, 4.17f, 8.03f, 28.14f, 3.03f, 8.69f, 28.14f, 1.12f, 7.6f, 28.14f, -1, 6.72f, 28.2f, -2, 4.11f, 28.2f, -1.75f, 2.43f, 28.2f, -.29f, 2.38f, 28.2f, 1.94f, 3.8f, 28.2f, 4.17f, 6.45f, 28.2f, 4.47f, 8.27f, 28.2f, 3.21f, 9, 28.2f, 1.11f, 7.8f, 28.2f, -1.22f, 6.93f, 28.36f, -2.59f, 3.85f, 28.36f, -2.29f, 1.86f, 28.36f, -.56f, 1.8f, 28.36f, 2.07f, 3.47f, 28.36f, 4.7f, 6.61f, 28.36f, 5.07f, 8.76f, 28.36f, 3.58f, 9.63f, 28.36f, 1.09f, 8.2f, 28.36f, -1.66f], lily); // seacow.py:18 lilypad, painted there
        s.Use("lily06");
        s.Loft([V(-.6f, 27.91f, -4.02f), V(-.6f, 29.03f, .67f), V(-.6f, 30.76f, 3.27f)], [.82f, 2.05f, .1f], [.49f, .74f, .06f], lotus, up: V(0, 1, -.6f)); // seacow.py:25 lily
        s.Loft([V(-.14f, 27.91f, -4.22f), V(3.19f, 29.03f, -.89f), V(5.02f, 30.76f, .94f)], [.82f, 2.05f, .1f], [.49f, .74f, .06f], lotus, up: V(-.42f, 1, -.42f)); // seacow.py:25 lily
        s.Loft([V(.06f, 27.91f, -4.68f), V(4.75f, 29.03f, -4.68f), V(7.35f, 30.76f, -4.68f)], [.82f, 2.05f, .1f], [.49f, .74f, .06f], lotus, up: V(-.6f, 1, 0)); // seacow.py:25 lily
        s.Loft([V(-.14f, 27.91f, -5.14f), V(3.19f, 29.03f, -8.47f), V(5.02f, 30.76f, -10.3f)], [.82f, 2.05f, .1f], [.49f, .74f, .06f], lotus, up: V(-.42f, 1, .42f)); // seacow.py:25 lily
        s.Loft([V(-.6f, 27.91f, -5.34f), V(-.6f, 29.03f, -10.03f), V(-.6f, 30.76f, -12.63f)], [.82f, 2.05f, .1f], [.49f, .74f, .06f], lotus, up: V(0, 1, .6f)); // seacow.py:25 lily
        s.Loft([V(-1.06f, 27.91f, -5.14f), V(-4.39f, 29.03f, -8.47f), V(-6.22f, 30.76f, -10.3f)], [.82f, 2.05f, .1f], [.49f, .74f, .06f], lotus, up: V(.42f, 1, .42f)); // seacow.py:25 lily
        s.Loft([V(-1.26f, 27.91f, -4.68f), V(-5.95f, 29.03f, -4.68f), V(-8.55f, 30.76f, -4.68f)], [.82f, 2.05f, .1f], [.49f, .74f, .06f], lotus, up: V(.6f, 1, 0)); // seacow.py:25 lily
        s.Loft([V(-1.06f, 27.91f, -4.22f), V(-4.39f, 29.03f, -.89f), V(-6.22f, 30.76f, .94f)], [.82f, 2.05f, .1f], [.49f, .74f, .06f], lotus, up: V(.42f, 1, -.42f)); // seacow.py:25 lily
        s.Use("lily16");
        s.Loft([V(-.32f, 27.91f, -4.09f), V(1.16f, 30.11f, -1.02f), V(1.83f, 32.73f, .37f)], [.82f, 2.05f, .1f], [.49f, .74f, .06f], lotus, up: V(-.26f, 1, -.54f)).Light(.05f); // seacow.py:25 lily
        s.Loft([V(.04f, 27.91f, -4.53f), V(3.37f, 30.11f, -3.77f), V(4.87f, 32.73f, -3.43f)], [.82f, 2.05f, .1f], [.49f, .74f, .06f], lotus, up: V(-.58f, 1, -.13f)).Light(.05f); // seacow.py:25 lily
        s.Loft([V(-.09f, 27.91f, -5.09f), V(2.58f, 30.11f, -7.22f), V(3.78f, 32.73f, -8.18f)], [.82f, 2.05f, .1f], [.49f, .74f, .06f], lotus, up: V(-.47f, 1, .37f)).Light(.05f); // seacow.py:25 lily
        s.Loft([V(-.6f, 27.91f, -5.34f), V(-.6f, 30.11f, -8.75f), V(-.6f, 32.73f, -10.29f)], [.82f, 2.05f, .1f], [.49f, .74f, .06f], lotus, up: V(0, 1, .6f)).Light(.05f); // seacow.py:25 lily
        s.Loft([V(-1.11f, 27.91f, -5.09f), V(-3.78f, 30.11f, -7.22f), V(-4.98f, 32.73f, -8.18f)], [.82f, 2.05f, .1f], [.49f, .74f, .06f], lotus, up: V(.47f, 1, .37f)).Light(.05f); // seacow.py:25 lily
        s.Loft([V(-1.24f, 27.91f, -4.53f), V(-4.57f, 30.11f, -3.77f), V(-6.07f, 32.73f, -3.43f)], [.82f, 2.05f, .1f], [.49f, .74f, .06f], lotus, up: V(.58f, 1, -.13f)).Light(.05f); // seacow.py:25 lily
        s.Loft([V(-.88f, 27.91f, -4.09f), V(-2.36f, 30.11f, -1.02f), V(-3.03f, 32.73f, .37f)], [.82f, 2.05f, .1f], [.49f, .74f, .06f], lotus, up: V(.26f, 1, -.54f)).Light(.05f); // seacow.py:25 lily
        s.Use("lily26");
        s.Loft([V(.02f, 27.91f, -4.48f), V(1.73f, 30.19f, -3.92f), V(1.93f, 32.87f, -3.86f)], [.82f, 2.05f, .1f], [.49f, .74f, .06f], lotus, up: V(-.57f, 1, -.19f)).Light(.1f); // seacow.py:25 lily
        s.Loft([V(-.21f, 27.91f, -5.21f), V(.84f, 30.19f, -6.66f), V(.96f, 32.87f, -6.83f)], [.82f, 2.05f, .1f], [.49f, .74f, .06f], lotus, up: V(-.35f, 1, .49f)).Light(.1f); // seacow.py:25 lily
        s.Loft([V(-.99f, 27.91f, -5.21f), V(-2.04f, 30.19f, -6.66f), V(-2.16f, 32.87f, -6.83f)], [.82f, 2.05f, .1f], [.49f, .74f, .06f], lotus, up: V(.35f, 1, .49f)).Light(.1f); // seacow.py:25 lily
        s.Loft([V(-1.22f, 27.91f, -4.48f), V(-2.93f, 30.19f, -3.92f), V(-3.13f, 32.87f, -3.86f)], [.82f, 2.05f, .1f], [.49f, .74f, .06f], lotus, up: V(.57f, 1, -.19f)).Light(.1f); // seacow.py:25 lily
        s.Loft([V(-.6f, 27.91f, -4.02f), V(-.6f, 30.19f, -2.23f), V(-.6f, 32.87f, -2.02f)], [.82f, 2.05f, .1f], [.49f, .74f, .06f], lotus, up: V(0, 1, -.6f)).Light(.1f); // seacow.py:25 lily
        s.Use("frog-4.34.0");
        s.Loft([V(-5.22f, 29.77f, 1.46f), V(-4.48f, 30.85f, 3.49f), V(-3.61f, 31.66f, 5.86f), V(-3.06f, 31.39f, 7.38f)], [1.26f, 2.34f, 2.07f, 1.08f], [1.08f, 1.89f, 1.44f, .81f], frog); // seacow.py:30 frog
        s.Ball(V(-3.49f, 30.49f, 6.2f), V(1.44f, 1.26f, 1.26f), belly); // seacow.py:30 frog
        s.Ball(V(-4.79f, 32.92f, 6.58f), V(.9f, .9f, .9f), frog).Light(.06f); // seacow.py:32 frog
        s.Ball(V(-2.25f, 32.92f, 5.65f), V(.9f, .9f, .9f), frog).Light(.06f); // seacow.py:32 frog
        s.Use("frog-4.34.0l");
        s.Loft([V(-6.48f, 29.95f, 3.26f), V(-7.44f, 30.49f, 5.34f), V(-7.2f, 28.78f, 3.91f)], [1.26f, 1.08f, .63f], null, frog); // seacow.py:32 frog
        s.Loft([V(-5.26f, 30.85f, 6.08f), V(-5.02f, 28.69f, 7.52f)], [.72f, .54f], null, frog, up: V(0, .1f, 1)); // seacow.py:33 frog
        s.Loft([V(-3.09f, 29.95f, 2.03f), V(-1.02f, 30.49f, 3), V(-2.13f, 28.78f, 2.06f)], [1.26f, 1.08f, .63f], null, frog); // seacow.py:32 frog
        s.Loft([V(-2.21f, 30.85f, 4.97f), V(-1.47f, 28.69f, 6.23f)], [.72f, .54f], null, frog, up: V(0, .1f, 1)); // seacow.py:33 frog
        s.Use("chain");
        s.Ball(V(10.67f, 21.96f, 17.79f), V(.73f, .73f, .73f), coin).Light(.06f).Pair(); // seacow.py:97 fawn_flower
        s.Ball(V(11.1f, 20.94f, 18.05f), V(.73f, .73f, .73f), coin).Light(.06f).Pair(); // seacow.py:97 fawn_flower
        s.Ball(V(10.65f, 20.62f, 19.04f), V(.73f, .73f, .73f), coin).Light(.06f).Pair(); // seacow.py:97 fawn_flower
        s.Ball(V(9.95f, 21.43f, 19.39f), V(.73f, .73f, .73f), coin).Light(.06f).Pair(); // seacow.py:97 fawn_flower
        s.Ball(V(9.96f, 22.26f, 18.62f), V(.73f, .73f, .73f), coin).Light(.06f).Pair(); // seacow.py:97 fawn_flower
        s.Ball(V(12.22f, 18.11f, 18.65f), V(.73f, .73f, .73f), coin).Light(.06f).Pair(); // seacow.py:97 fawn_flower
        s.Ball(V(12.39f, 17, 18.71f), V(.73f, .73f, .73f), coin).Light(.06f).Pair(); // seacow.py:97 fawn_flower
        s.Ball(V(11.93f, 16.62f, 19.67f), V(.73f, .73f, .73f), coin).Light(.06f).Pair(); // seacow.py:97 fawn_flower
        s.Ball(V(11.47f, 17.5f, 20.2f), V(.73f, .73f, .73f), coin).Light(.06f).Pair(); // seacow.py:97 fawn_flower
        s.Ball(V(11.65f, 18.43f, 19.58f), V(.73f, .73f, .73f), coin).Light(.06f).Pair(); // seacow.py:97 fawn_flower
        s.Ball(V(12.4f, 13.95f, 19.57f), V(.73f, .73f, .73f), coin).Light(.06f).Pair(); // seacow.py:97 fawn_flower
        s.Ball(V(12.27f, 12.83f, 19.46f), V(.73f, .73f, .73f), coin).Light(.06f).Pair(); // seacow.py:97 fawn_flower
        s.Ball(V(11.7f, 12.45f, 20.37f), V(.73f, .73f, .73f), coin).Light(.06f).Pair(); // seacow.py:97 fawn_flower
        s.Ball(V(11.48f, 13.34f, 21.04f), V(.73f, .73f, .73f), coin).Light(.06f).Pair(); // seacow.py:97 fawn_flower
        s.Ball(V(11.91f, 14.26f, 20.54f), V(.73f, .73f, .73f), coin).Light(.06f).Pair(); // seacow.py:97 fawn_flower
        s.Ball(V(11.14f, 9.96f, 20.46f), V(.73f, .73f, .73f), coin).Light(.06f).Pair(); // seacow.py:97 fawn_flower
        s.Ball(V(10.73f, 8.94f, 20.19f), V(.73f, .73f, .73f), coin).Light(.06f).Pair(); // seacow.py:97 fawn_flower
        s.Ball(V(10.02f, 8.62f, 21.01f), V(.73f, .73f, .73f), coin).Light(.06f).Pair(); // seacow.py:97 fawn_flower
        s.Ball(V(10, 9.44f, 21.79f), V(.73f, .73f, .73f), coin).Light(.06f).Pair(); // seacow.py:97 fawn_flower
        s.Ball(V(10.69f, 10.27f, 21.45f), V(.73f, .73f, .73f), coin).Light(.06f).Pair(); // seacow.py:97 fawn_flower
        s.Ball(V(8.6f, 6.64f, 21.25f), V(.73f, .73f, .73f), coin).Light(.06f).Pair(); // seacow.py:97 fawn_flower
        s.Ball(V(8, 5.8f, 20.79f), V(.73f, .73f, .73f), coin).Light(.06f).Pair(); // seacow.py:97 fawn_flower
        s.Ball(V(7.13f, 5.58f, 21.49f), V(.73f, .73f, .73f), coin).Light(.06f).Pair(); // seacow.py:97 fawn_flower
        s.Ball(V(7.21f, 6.28f, 22.37f), V(.73f, .73f, .73f), coin).Light(.06f).Pair(); // seacow.py:97 fawn_flower
        s.Ball(V(8.12f, 6.94f, 22.22f), V(.73f, .73f, .73f), coin).Light(.06f).Pair(); // seacow.py:97 fawn_flower
        s.Ball(V(5.08f, 4.4f, 21.88f), V(.73f, .73f, .73f), coin).Light(.06f).Pair(); // seacow.py:97 fawn_flower
        s.Ball(V(4.42f, 3.77f, 21.21f), V(.73f, .73f, .73f), coin).Light(.06f).Pair(); // seacow.py:97 fawn_flower
        s.Ball(V(3.4f, 3.68f, 21.69f), V(.73f, .73f, .73f), coin).Light(.06f).Pair(); // seacow.py:97 fawn_flower
        s.Ball(V(3.43f, 4.26f, 22.66f), V(.73f, .73f, .73f), coin).Light(.06f).Pair(); // seacow.py:97 fawn_flower
        s.Ball(V(4.46f, 4.7f, 22.78f), V(.73f, .73f, .73f), coin).Light(.06f).Pair(); // seacow.py:97 fawn_flower
        s.Ball(V(.94f, 3.53f, 22.36f), V(.73f, .73f, .73f), coin).Light(.06f).Pair(); // seacow.py:97 fawn_flower
        s.Ball(V(.47f, 3.03f, 21.45f), V(.73f, .73f, .73f), coin).Light(.06f).Pair(); // seacow.py:97 fawn_flower
        s.Ball(V(.11f, 3.9f, 23.03f), V(.73f, .73f, .73f), coin).Light(.06f); // seacow.py:97 fawn_flower
        s.Use("rest");
        s.Alone(s.Ball(V(1.79f, 15.37f, 35.66f), V(.98f, .75f, .94f), eye).Light(-.4f).Pair()); // seacow.py:62 seacow
        s.Alone(s.Ball(V(7.05f, 17.37f, 28.16f), V(1.53f, 1.53f, 1.53f), eye).Pair()); // parts.py:12 eye
        s.Alone(s.Ball(V(7.38f, 17.42f, 28.42f), V(1.3f, 1.22f, 1.3f), leaf_eye).Light(-.1f).Pair()); // parts.py:13 eye
        s.Alone(s.Ball(V(7.67f, 17.45f, 28.76f), V(.96f, 1.05f, .96f), eye).Light(-.5f).Pair()); // parts.py:13 eye
        s.Alone(s.Ball(V(8, 18.23f, 29.05f), V(.43f, .43f, .43f), glint).Pair()); // parts.py:14 eye
        s.Alone(s.Loft([V(2.82f, 9.25f, 32.71f), V(3.76f, 5.8f, 33.61f), V(4.32f, 3, 36.06f)], [1.4f, .78f, .17f], null, tusk).Pair()); // seacow.py:64 seacow
        s.Alone(s.Ball(V(24.49f, 2.47f, 1.96f), V(.97f, .83f, .97f), tusk).Light(-.05f).Pair()); // seacow.py:68 seacow
        s.Alone(s.Ball(V(25.1f, 2.09f, 3.34f), V(.97f, .83f, .97f), tusk).Light(-.05f).Pair()); // seacow.py:68 seacow
        s.Alone(s.Ball(V(24.49f, 2.47f, 5.87f), V(.97f, .83f, .97f), tusk).Light(-.05f).Pair()); // seacow.py:68 seacow
        s.Net(9, [0, 27.61f, -3, 0, 27.61f, -3, 0, 27.61f, -3, 0, 27.61f, -3, 0, 27.61f, -3, 0, 27.61f, -3, 0, 27.61f, -3, 0, 27.61f, -3, 0, 27.61f, -3, 0, 27.61f, -1.53f, .84f, 27.61f, -2.01f, 1.13f, 27.61f, -3, .84f, 27.61f, -3.99f, 0, 27.61f, -4.47f, -.84f, 27.61f, -3.99f, -1.13f, 27.61f, -3, -.84f, 27.61f, -2.01f, 0, 27.61f, -1.53f, 0, 27.61f, .68f, 2.1f, 27.61f, -.53f, 2.82f, 27.61f, -3, 2.1f, 27.61f, -5.47f, 0, 27.61f, -6.68f, -2.1f, 27.61f, -5.47f, -2.82f, 27.61f, -3, -2.1f, 27.61f, -.53f, 0, 27.61f, .68f, 0, 27.61f, 2.16f, 2.94f, 27.61f, .45f, 3.95f, 27.61f, -3, 2.94f, 27.61f, -6.45f, 0, 27.61f, -8.16f, -2.94f, 27.61f, -6.45f, -3.95f, 27.61f, -3, -2.94f, 27.61f, .45f, 0, 27.61f, 2.16f, 0, 27.61f, 4.37f, 4.2f, 27.61f, 1.93f, 5.65f, 27.61f, -3, 4.2f, 27.61f, -7.93f, 0, 27.61f, -10.37f, -4.2f, 27.61f, -7.93f, -5.65f, 27.61f, -3, -4.2f, 27.61f, 1.93f, 0, 27.61f, 4.37f, 0, 27.61f, 5.84f, 5.04f, 27.61f, 2.92f, 6.78f, 27.61f, -3, 5.04f, 27.61f, -8.92f, 0, 27.61f, -11.84f, -5.04f, 27.61f, -8.92f, -6.78f, 27.61f, -3, -5.04f, 27.61f, 2.92f, 0, 27.61f, 5.84f, 0, 27.61f, 7.32f, 5.88f, 27.61f, 3.9f, 7.91f, 27.61f, -3, 5.88f, 27.61f, -9.9f, 0, 27.61f, -13.32f, -5.88f, 27.61f, -9.9f, -7.91f, 27.61f, -3, -5.88f, 27.61f, 3.9f, 0, 27.61f, 7.32f, 0, 27.61f, 9.53f, 7.13f, 27.61f, 5.38f, 9.6f, 27.61f, -3, 7.13f, 27.61f, -11.38f, 0, 27.61f, -15.53f, -7.13f, 27.61f, -11.38f, -9.6f, 27.61f, -3, -7.13f, 27.61f, 5.38f, 0, 27.61f, 9.53f, 0, 27.61f, 11, 7.97f, 27.61f, 6.37f, 10.73f, 27.61f, -3, 7.97f, 27.61f, -12.37f, 0, 27.61f, -17, -7.97f, 27.61f, -12.37f, -10.73f, 27.61f, -3, -7.97f, 27.61f, 6.37f, 0, 27.61f, 11], puddle); // seacow.py:82 pond, painted there
        s.Alone(s.Ball(V(-.6f, 30.21f, -4.68f), V(1.8f, 1.31f, 1.8f), coin).Light(.1f)); // seacow.py:26 lily
        s.Alone(s.Ball(V(-4.94f, 33.01f, 7.21f), V(.58f, .58f, .58f), eye).Light(-.5f)); // seacow.py:32 frog
        s.Alone(s.Ball(V(-1.73f, 33.01f, 6.03f), V(.58f, .58f, .58f), eye).Light(-.5f)); // seacow.py:32 frog
        s.Alone(s.Ball(V(10.93f, 21.71f, 18.87f), V(.53f, .53f, .53f), padrim).Light(.2f).Pair()); // seacow.py:98 fawn_flower
        s.Alone(s.Ball(V(12.46f, 17.63f, 19.66f), V(.53f, .53f, .53f), padrim).Light(.2f).Pair()); // seacow.py:98 fawn_flower
        s.Alone(s.Ball(V(12.48f, 13.28f, 20.49f), V(.53f, .53f, .53f), padrim).Light(.2f).Pair()); // seacow.py:98 fawn_flower
        s.Alone(s.Ball(V(10.98f, 9.18f, 21.28f), V(.53f, .53f, .53f), padrim).Light(.2f).Pair()); // seacow.py:98 fawn_flower
        s.Alone(s.Ball(V(8.16f, 5.84f, 21.92f), V(.53f, .53f, .53f), padrim).Light(.2f).Pair()); // seacow.py:98 fawn_flower
        s.Alone(s.Ball(V(4.34f, 3.66f, 22.34f), V(.53f, .53f, .53f), padrim).Light(.2f).Pair()); // seacow.py:98 fawn_flower
        s.Alone(s.Ball(V(0, 2.9f, 22.48f), V(.53f, .53f, .53f), padrim).Light(.2f)); // seacow.py:98 fawn_flower
    }
}
