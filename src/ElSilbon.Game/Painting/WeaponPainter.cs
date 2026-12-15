using Godot;

namespace ElSilbon.Game.Painting;

/// <summary>The cat-o'-nine-tails, hung on a post where somebody left it.</summary>
public static class WeaponPainter
{
    public static void CatONineTails(Canvas c)
    {
        c.Limb(new Color("#4a3430"), 54, 46, new(150, 508), new(146, 340), new(152, 170));
        c.Line(new Color("#8a6a50"), 5, new(140, 480), new(138, 340), new(142, 200));
        c.Line(new Color("#2a1d1c"), 14, new(150, 200), new(220, 176));
        // Nine knotted tails.
        for (int i = 0; i < 9; i++)
        {
            var end = new Vector2(176 + i * 36, 470 - Math.Abs(i - 4) * 14);
            Vector2[] tail = Canvas.Curve(new(262, 236), new(230 + i * 24, 330), end, 16);
            c.Line(new Color("#f0cf94"), 9, tail);
            foreach (int k in new[] { 9, 13, 16 })
                c.Dot(tail[k].X, tail[k].Y, 10, new Color("#ffe9a8"));
        }

        c.Limb(new Color("#b0503a"), 34, 30, new(206, 120), new(236, 180), new(264, 240));
        foreach (float t in new[] { 0.15f, 0.4f, 0.65f, 0.9f })
            c.Dot(Mathf.Lerp(206, 264, t), Mathf.Lerp(120, 240, t), 9, new Color("#f2b63c"));
    }
}
