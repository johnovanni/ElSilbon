using ElSilbon.Core;
using ElSilbon.Game.Hud;
using ElSilbon.Game.Views;
using Godot;

namespace ElSilbon.Game;

/// <summary>
/// He has caught Juan. The view turns round to him, wherever he came from, he bends nearer, and then it is dark.
/// </summary>
public partial class CaptureScene(Shown last) : CanvasLayer
{
    public const double Seconds = 5.5;
    private const double TurnSeconds = 0.8, DarkFrom = 3.6, DarkFor = 1.1;
    private const double Far = 3.7, Near = 2.5;
    private readonly ColorRect _dark = new() { Color = new Color(0.01f, 0.012f, 0.03f, 0), MouseFilter = Control.MouseFilterEnum.Ignore };
    private readonly Label _words = Style.Loose("HE HAS YOU", 110, Style.Whistle);
    private readonly double _toHim = last.Silbon is { } him && him != last.Player ? last.Player.HeadingTo(him) : last.Heading;
    private double _time;

    public bool IsOver => _time >= Seconds;

    public string Words => _words.Visible ? _words.Text : "";

    public override void _Ready()
    {
        Layer = 2;
        _dark.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);
        AddChild(_dark);
        var all = new Control { MouseFilter = Control.MouseFilterEnum.Ignore };
        all.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);
        AddChild(all);
        all.AddChild(_words);
        Style.Pin(_words, Control.LayoutPreset.CenterBottom, 90);
        _words.Visible = false;
    }

    /// <summary>What Juan sees now.</summary>
    public Shown Pass(double dt)
    {
        _time += dt;
        double turned = Mathf.SmoothStep(0, 1, Math.Min(1, _time / TurnSeconds));
        double nearer = Mathf.SmoothStep(0, 1, Math.Clamp((_time - TurnSeconds) / (DarkFrom + DarkFor - TurnSeconds), 0, 1));
        _words.Visible = _time > TurnSeconds * 0.75;
        _dark.Color = new Color(_dark.Color, (float)Math.Clamp((_time - DarkFrom) / DarkFor, 0, 1));
        return last with
        {
            Heading = last.Heading + Vec2.WrapAngle(_toHim - last.Heading) * turned,
            Silbon = last.Player + Vec2.FromHeading(_toHim) * Mathf.Lerp(Far, Near, nearer),
            Lift = last.Lift + 0.2 * nearer,
        };
    }
}
