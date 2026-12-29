using ElSilbon.Core;
using Godot;

namespace ElSilbon.Game.Painting;

/// <summary>Small pictures of the animals that are heard at night, in moonlight. They are signs beside words, so they are light and simple.</summary>
public static class AnimalPainter
{
    public static readonly Vector2I Size = new(256, 256);
    private static readonly Color Ink = new("#1b2140"), Eye = new("#ffc94a"), Wood = new("#6a5040");

    public static string NameOf(AnimalKind kind) => $"animal-{kind.ToString().ToLowerInvariant()}";

    public static void Paint(Canvas c, AnimalKind kind)
    {
        switch (kind)
        {
            case AnimalKind.Toad: Toad(c); break;
            case AnimalKind.Potoo: Potoo(c); break;
            case AnimalKind.Pauraque: Pauraque(c); break;
            case AnimalKind.ThickKnee: ThickKnee(c); break;
            case AnimalKind.Howler: Howler(c); break;
            default: Chachalaca(c); break;
        }
    }

    private static void EyeAt(Canvas c, float x, float y, float radius)
    {
        c.Dot(x, y, radius, Eye);
        c.Dot(x, y, radius * 0.55f, Ink);
        c.Dot(x - radius * 0.25f, y - radius * 0.3f, radius * 0.2f, Colors.White);
    }

    /// <summary>Broad and warty, with its throat blown up.</summary>
    private static void Toad(Canvas c)
    {
        Color skin = new("#a58a5e"), light = new("#d9c594"), dark = new("#77603f");
        c.Ellipse(196, 200, 44, 20, 0.2f, dark);
        c.Shape(skin, Canvas.Smooth(new(60, 120), new(96, 78), new(150, 88), new(206, 134), new(226, 196), new(180, 218), new(92, 214), new(58, 170)));
        c.Dot(76, 172, 42, light);
        c.Limb(skin, 26, 18, new(118, 176), new(100, 206), new(116, 226));
        c.Limb(skin, 30, 18, new(190, 180), new(226, 200), new(196, 226));
        c.Dot(100, 84, 19, skin);
        EyeAt(c, 98, 82, 13);
        c.Line(Ink, 5, Canvas.Curve(new(52, 122), new(76, 134), new(118, 124)));
        foreach ((float x, float y) in new[] { (140f, 112f), (164, 130), (186, 154), (150, 146), (204, 180), (172, 178) })
            c.Dot(x, y, 7, dark);
    }

    /// <summary>Upright on a broken branch, like a piece of it, with its beak up.</summary>
    private static void Potoo(Canvas c)
    {
        Color feather = new("#9a93a0"), light = new("#cfc8cf"), dark = new("#5d5768");
        c.Limb(Wood, 40, 34, new(128, 256), new(128, 220), new(126, 180));
        c.Shape(feather, Canvas.Smooth(new(112, 40), new(150, 34), new(168, 70), new(166, 130), new(146, 200), new(130, 236), new(112, 190), new(94, 120), new(94, 70)));
        c.Shape(light, Canvas.Smooth(new(110, 84), new(140, 92), new(142, 140), new(124, 176), new(106, 134)));
        c.Shape(dark, new(108, 42), new(94, 14), new(124, 36));
        for (int i = 0; i < 5; i++)
            c.Line(dark, 4, new(146 + i * 3, 84 + i * 20), new(140 + i, 104 + i * 20));
        EyeAt(c, 124, 60, 15);
    }

    /// <summary>Flat on the ground, with a white mark on its wing.</summary>
    private static void Pauraque(Canvas c)
    {
        Color feather = new("#a9835c"), light = new("#dcc29a"), dark = new("#6f5236");
        c.Ellipse(130, 214, 104, 14, 0, new Color("#59608a"));
        c.Shape(dark, new(168, 150), new(246, 184), new(236, 206), new(150, 204));
        c.Shape(feather, Canvas.Smooth(new(48, 150), new(74, 118), new(116, 118), new(176, 142), new(206, 188), new(150, 212), new(84, 206), new(52, 184)));
        c.Shape(dark, Canvas.Smooth(new(104, 146), new(160, 148), new(204, 186), new(156, 196), new(112, 180)));
        c.Shape(new Color("#f4f1e4"), new(158, 164), new(190, 178), new(184, 190), new(152, 178));
        c.Line(light, 8, Canvas.Curve(new(60, 172), new(76, 184), new(98, 178)));
        c.Shape(Ink, new(52, 150), new(34, 160), new(56, 162));
        EyeAt(c, 78, 144, 14);
    }

    /// <summary>Long legs with thick joints, a large eye and a white brow.</summary>
    private static void ThickKnee(Canvas c)
    {
        Color feather = new("#b59a76"), light = new("#efe6cf"), dark = new("#7c6448"), leg = new("#c7c07a");
        foreach (float x in new[] { 118f, 144f })
        {
            c.Line(leg, 8, new(x, 158), new(x + 8, 200), new(x - 2, 242));
            c.Dot(x + 8, 200, 8, leg);
            c.Line(leg, 6, new(x - 18, 244), new(x + 14, 244));
        }

        c.Shape(feather, Canvas.Smooth(new(96, 96), new(136, 96), new(196, 122), new(232, 152), new(166, 172), new(110, 162), new(88, 130)));
        c.Shape(light, Canvas.Smooth(new(96, 132), new(130, 146), new(158, 168), new(112, 164)));
        c.Limb(feather, 34, 30, new(108, 120), new(94, 90), new(98, 58));
        c.Dot(96, 48, 26, feather);
        c.Line(dark, 9, Canvas.Curve(new(78, 28), new(100, 18), new(120, 40)));
        c.Line(light, 7, Canvas.Curve(new(76, 38), new(98, 26), new(122, 52)));
        c.Shape(Ink, new(74, 46), new(44, 56), new(76, 58));
        EyeAt(c, 92, 48, 13);
    }

    /// <summary>A bearded monkey on a branch, roaring at the first light.</summary>
    private static void Howler(Canvas c)
    {
        Color fur = new("#b0562e"), light = new("#dd8a4c"), face = new("#4a3040");
        c.Limb(Wood, 26, 20, new(0, 222), new(130, 206), new(256, 226));
        c.Limb(fur, 16, 10, new(196, 190), new(252, 180), new(236, 116));
        c.Shape(fur, Canvas.Smooth(new(116, 98), new(166, 92), new(212, 140), new(214, 200), new(150, 216), new(110, 188)));
        c.Limb(fur, 28, 20, new(126, 140), new(92, 176), new(104, 214));
        c.Dot(100, 82, 48, fur);
        c.Shape(light, Canvas.Smooth(new(60, 96), new(74, 144), new(104, 156), new(134, 138), new(138, 96), new(100, 110)));
        c.Ellipse(90, 80, 28, 32, 0.2f, face);
        c.Ellipse(80, 102, 13, 17, 0.2f, new Color("#180f1c"));
        EyeAt(c, 80, 70, 7);
        EyeAt(c, 102, 70, 7);
    }

    /// <summary>A long tail, a long neck, and its red throat stretched out.</summary>
    private static void Chachalaca(Canvas c)
    {
        Color feather = new("#8d7650"), light = new("#c4aa78"), tail = new("#5f6b5a"), red = new("#d8553c");
        c.Limb(Wood, 20, 16, new(20, 226), new(130, 214), new(250, 232));
        c.Shape(tail, new(164, 150), new(250, 88), new(256, 120), new(176, 182));
        c.Line(new Color("#d9c08a"), 7, new(244, 88), new(256, 118));
        c.Line(new Color("#9c98a8"), 8, new(136, 180), new(132, 214));
        c.Line(new Color("#9c98a8"), 8, new(154, 178), new(156, 216));
        c.Shape(feather, Canvas.Smooth(new(92, 128), new(128, 112), new(178, 138), new(190, 168), new(142, 190), new(100, 172)));
        c.Limb(feather, 34, 26, new(106, 142), new(76, 108), new(82, 58));
        c.Shape(light, Canvas.Smooth(new(92, 156), new(124, 170), new(150, 188), new(108, 178)));
        c.Dot(82, 50, 21, feather);
        c.Line(red, 9, Canvas.Curve(new(68, 62), new(66, 78), new(72, 94)));
        c.Shape(Ink, new(66, 38), new(32, 30), new(62, 48));
        c.Shape(Ink, new(64, 52), new(36, 58), new(64, 62));
        EyeAt(c, 82, 46, 8);
    }
}
