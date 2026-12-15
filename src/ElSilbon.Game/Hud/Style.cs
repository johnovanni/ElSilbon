using Godot;

namespace ElSilbon.Game.Hud;

/// <summary>One look for all words: large, light on dark.</summary>
public static class Style
{
    /// <summary>No words are smaller than this, on a screen of 1080 lines.</summary>
    public const int SmallestText = 24;

    public static readonly Color Panel = new(0.024f, 0.04f, 0.095f, 0.86f);
    public static readonly Color Edge = new("#f2b63c");
    public static readonly Color Dark = new("#070b1c");
    public static readonly Color White = new("#ffffff");
    public static readonly Color Pale = new("#cfe0ff");
    public static readonly Color Whistle = new("#ffe9a8");
    public static readonly Color Warm = new("#ffb49e");
    public static readonly Color Green = new("#a7e08a");

    private static readonly Font Regular = new SystemFont { FontNames = ["Segoe UI", "Arial"], FontWeight = 400 };
    private static readonly Font Strong = new SystemFont { FontNames = ["Segoe UI", "Arial"], FontWeight = 700 };

    public static Label Text(string text, int size, Color color, bool strong = true)
    {
        var label = new Label { Text = text, HorizontalAlignment = HorizontalAlignment.Center };
        label.AddThemeFontOverride("font", strong ? Strong : Regular);
        label.AddThemeFontSizeOverride("font_size", Math.Max(size, SmallestText));
        label.AddThemeColorOverride("font_color", color);
        return label;
    }

    /// <summary>Words that stand on the scene itself, with a dark edge so they can be read on anything.</summary>
    public static Label Loose(string text, int size, Color color, bool strong = true)
    {
        Label label = Text(text, size, color, strong);
        label.AddThemeConstantOverride("outline_size", Math.Max(12, size / 5));
        label.AddThemeColorOverride("font_outline_color", Dark);
        return label;
    }

    public static PanelContainer Box(float side = 26, float top = 12)
    {
        var style = new StyleBoxFlat { BgColor = Panel, BorderColor = new Color(Edge, 0.65f) };
        style.SetBorderWidthAll(2);
        style.SetCornerRadiusAll(12);
        (style.ContentMarginLeft, style.ContentMarginRight, style.ContentMarginTop, style.ContentMarginBottom) = (side, side, top, top);
        var box = new PanelContainer { MouseFilter = Control.MouseFilterEnum.Ignore };
        box.AddThemeStyleboxOverride("panel", style);
        return box;
    }

    /// <summary>A column of controls.</summary>
    public static VBoxContainer Column(int gap, params Control[] parts)
    {
        var column = new VBoxContainer { MouseFilter = Control.MouseFilterEnum.Ignore };
        column.AddThemeConstantOverride("separation", gap);
        foreach (Control part in parts)
            column.AddChild(part);
        return column;
    }

    /// <summary>Puts a control at an edge or corner, a little in from it.</summary>
    public static T Pin<T>(T control, Control.LayoutPreset where, float margin = 34) where T : Control
    {
        control.SetAnchorsAndOffsetsPreset(where, Control.LayoutPresetMode.Minsize, (int)margin);
        control.GrowHorizontal = where switch
        {
            Control.LayoutPreset.TopLeft or Control.LayoutPreset.BottomLeft => Control.GrowDirection.End,
            Control.LayoutPreset.TopRight or Control.LayoutPreset.BottomRight => Control.GrowDirection.Begin,
            _ => Control.GrowDirection.Both,
        };
        control.GrowVertical = where switch
        {
            Control.LayoutPreset.TopLeft or Control.LayoutPreset.TopRight or Control.LayoutPreset.CenterTop => Control.GrowDirection.End,
            Control.LayoutPreset.Center => Control.GrowDirection.Both,
            _ => Control.GrowDirection.Begin,
        };
        return control;
    }
}
