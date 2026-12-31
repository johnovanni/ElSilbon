using Godot;

namespace ElSilbon.Game.Hud;

/// <summary>A large bar with a name, a number and what the end of it means.</summary>
public partial class Meter : PanelContainer
{
    private readonly Label _number = Style.Text("", 44, Style.White);
    private readonly ProgressBar _bar = new() { MinValue = 0, MaxValue = 100, ShowPercentage = false, CustomMinimumSize = new Vector2(640, 38) };

    public Meter(string name, string meaning, Color color)
    {
        MouseFilter = MouseFilterEnum.Ignore;
        AddThemeStyleboxOverride("panel", Style.BoxStyle(28, 10));
        var line = new HBoxContainer();
        line.AddThemeConstantOverride("separation", 24);
        Label title = Style.Text(name, 34, Style.White), end = Style.Text(meaning, 26, Style.Pale, false);
        end.SizeFlagsHorizontal = SizeFlags.ExpandFill;
        end.HorizontalAlignment = HorizontalAlignment.Left;
        foreach (Control part in new Control[] { title, end, _number })
            line.AddChild(part);
        _bar.AddThemeStyleboxOverride("fill", Style.Bar(color));
        _bar.AddThemeStyleboxOverride("background", Style.Bar(new Color("#26345a")));
        AddChild(Style.Column(4, line, _bar));
    }

    public void Show(double value, double most = 100) => (_bar.MaxValue, _bar.Value, _number.Text) = (most, value, $"{Math.Ceiling(value):0}");
}
