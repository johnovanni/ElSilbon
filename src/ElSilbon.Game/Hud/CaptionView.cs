using ElSilbon.Core;
using Godot;

namespace ElSilbon.Game.Hud;

/// <summary>What can be heard, in words. They are the same size and brightness however faint the whistle is.</summary>
public partial class CaptionView : VBoxContainer
{
    private readonly Label _main = Style.Text("", 40, Style.Whistle);
    private readonly Label _detail = Style.Text("", 30, Style.Warm);
    private readonly Label _rule = Style.Text("Quiet means close", 30, Style.White);
    private readonly Label _keys = Style.Text("W or ↑ walk     S or ↓ back     A D or ← → or mouse turn     Shift run     M map     Esc pause", 26, Style.Pale, false);

    public override void _Ready()
    {
        MouseFilter = MouseFilterEnum.Ignore;
        AddThemeConstantOverride("separation", 10);
        PanelContainer words = Style.Box(40), keys = Style.Box(30, 6);
        words.AddChild(Style.Column(2, _main, _detail, _rule));
        words.SizeFlagsHorizontal = SizeFlags.ShrinkCenter;
        keys.SizeFlagsHorizontal = SizeFlags.ShrinkCenter;
        keys.AddChild(_keys);
        AddChild(words);
        AddChild(keys);
        Style.Pin(this, LayoutPreset.CenterBottom, 18);
    }

    public void Say(CaptionText caption)
    {
        (_main.Text, _main.Visible) = (caption.Main, caption.Main != "");
        (_detail.Text, _detail.Visible) = (caption.Detail, caption.Detail != "");
    }
}
