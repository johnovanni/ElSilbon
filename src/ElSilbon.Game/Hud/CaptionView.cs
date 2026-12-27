using ElSilbon.Core;
using Godot;

namespace ElSilbon.Game.Hud;

/// <summary>What can be heard, in words. They are the same size and brightness however faint the whistle is.</summary>
public partial class CaptionView : VBoxContainer
{
    private readonly Label _main = Style.Text("", 40, Style.Whistle);
    private readonly Label _detail = Style.Text("", 30, Style.Warm);
    private readonly Label _rule = Style.Text("Quiet means close", 30, Style.White);
    private readonly PanelContainer _prompt = Style.Box(40, 8);
    private readonly Label _promptWords = Style.Text("", 38, Style.Green);
    private const string OnFoot = "W or ↑ walk     S or ↓ back     A D or ← → or mouse turn     Shift run     Space strike     M map     Esc pause";
    private readonly Label _keys = Style.Text(OnFoot, 26, Style.Pale, false);

    public override void _Ready()
    {
        MouseFilter = MouseFilterEnum.Ignore;
        AddThemeConstantOverride("separation", 10);
        // The keys stay at the bottom, however many words are above them.
        Alignment = AlignmentMode.End;
        PanelContainer words = Style.Box(40), keys = Style.Box(30, 6);
        words.AddChild(Style.Column(2, _main, _detail, _rule));
        words.SizeFlagsHorizontal = SizeFlags.ShrinkCenter;
        keys.SizeFlagsHorizontal = SizeFlags.ShrinkCenter;
        keys.AddChild(_keys);
        _prompt.AddChild(_promptWords);
        _prompt.SizeFlagsHorizontal = SizeFlags.ShrinkCenter;
        _prompt.Visible = false;
        AddChild(_prompt);
        AddChild(words);
        AddChild(keys);
        Style.Pin(this, LayoutPreset.CenterBottom, 18);
    }

    /// <param name="prompt">What the E key does here, if it does anything.</param>
    /// <param name="riding">What Juan rides. It has its own keys.</param>
    /// <param name="isEscorted">Musicians walk beside Juan, who keeps their pace unless Shift is held.</param>
    public void Say(CaptionText caption, string? prompt = null, RideKind? riding = null, bool isEscorted = false)
    {
        string keys = riding switch
        {
            null => isEscorted ? OnFoot.Replace("Shift run", "Shift run ahead", StringComparison.Ordinal) : OnFoot,
            RideKind.Boat => "A D or ← → or mouse look about     E go ashore     M map     Esc pause",
            // E does what the prompt says, if there is one.
            _ => $"W or ↑ ride     S or ↓ back     A D or ← → or mouse turn     {(isEscorted ? "Shift ride ahead     " : "")}{(prompt is null ? "E get off     " : "")}M map     Esc pause",
        };
        if (_keys.Text != keys)
            _keys.Text = keys;
        (_promptWords.Text, _prompt.Visible) = (prompt ?? "", prompt is not null);
        (_main.Text, _main.Visible) = (caption.Main, caption.Main != "");
        (_detail.Text, _detail.Visible) = (caption.Detail, caption.Detail != "");
    }
}
