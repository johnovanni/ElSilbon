using Godot;

namespace ElSilbon.Game.Painting;

/// <summary>The garrocha, the long pole with which plainsmen turn cattle, left leaning in a forked branch.</summary>
public static class WeaponPainter
{
    public static void Garrocha(Canvas c)
    {
        c.Limb(new Color("#3c2c26"), 46, 38, new(330, 508), new(326, 400), new(332, 300));
        c.Limb(new Color("#3c2c26"), 30, 18, new(332, 310), new(300, 260), new(268, 226));
        c.Limb(new Color("#3c2c26"), 30, 16, new(332, 310), new(372, 258), new(398, 220));
        // The pole, peeled and straight, with a small iron point.
        c.Limb(new Color("#f2dca8"), 27, 22, new(96, 500), new(262, 270), new(410, 64));
        c.Limb(new Color("#b98a4e"), 19, 15, new(96, 500), new(262, 270), new(410, 64));
        foreach (float t in new[] { 0.16f, 0.34f, 0.55f, 0.78f })
            c.Dot(Mathf.Lerp(96, 410, t), Mathf.Lerp(500, 64, t) - 4, 5, new Color("#7a5530"));
        c.Shape(new Color("#dfe7ff"), new(402, 74), new(418, 84), new(440, 22));
        c.Limb(new Color("#8a4a3c"), 24, 24, new(186, 376), new(196, 362), new(206, 348));
    }
}
