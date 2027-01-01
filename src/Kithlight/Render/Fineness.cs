namespace Kithlight.Render;

/// <summary>How finely the world is drawn, as the player asked: 0 low, 1 normal, 2 high. By itself, so that whoever sets it needs nothing of Direct3D's.</summary>
static class Fineness { public static volatile int Level = 1; }
