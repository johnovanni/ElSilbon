using ElSilbon.Game.Hud;
using Godot;

namespace ElSilbon.Game.Screens;

/// <summary>
/// Shows at once that a choice was taken, while the next scene is made. Clicks and keys meant for the screen before stop here.
/// </summary>
public partial class Veil(string words) : CanvasLayer
{
    public override void _Ready()
    {
        Layer = 5;
        var dark = new ColorRect { Color = Style.Dark, MouseFilter = Control.MouseFilterEnum.Stop };
        dark.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);
        AddChild(dark);
        Label label = Style.Loose(words, 64, Style.Whistle);
        dark.AddChild(label);
        Style.Pin(label, Control.LayoutPreset.Center, 0);
    }

    public override void _Input(InputEvent e)
    {
        if (e is InputEventKey or InputEventMouseButton)
            GetViewport().SetInputAsHandled();
    }
}
