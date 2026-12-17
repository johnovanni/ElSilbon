using ElSilbon.Core;
using ElSilbon.Game.Hud;
using ElSilbon.Game.Views;
using Godot;

namespace ElSilbon.Game;

/// <summary>
/// He has won. He bends nearer, it grows dark, and then he is seen counting the bones.
/// </summary>
public partial class CaptureScene(Shown last) : CanvasLayer
{
    public const double Seconds = DarkFrom + DarkFor + BonesView.Seconds;
    private const double DarkFrom = 1.7, DarkFor = 0.8;
    private readonly ColorRect _dark = new() { Color = new Color(0.01f, 0.012f, 0.03f, 0), MouseFilter = Control.MouseFilterEnum.Ignore };
    private readonly Label _words = Style.Loose("HE HAS YOU", 110, Style.Whistle);
    private readonly Looming _him = new();
    private readonly BonesView _bones = new() { Visible = false };
    private double _time;

    public bool IsOver => _time >= Seconds;

    public string Words => _words.Visible ? _words.Text : "";

    public BonesView Bones => _bones;

    /// <summary>The part of the window's height that he fills.</summary>
    public float HisSize => _him.Visible ? _him.Share : 0;

    public override void _Ready()
    {
        Layer = 2;
        AddChild(_him);
        _dark.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);
        AddChild(_dark);
        var all = new Control { MouseFilter = Control.MouseFilterEnum.Ignore };
        all.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);
        AddChild(all);
        all.AddChild(_words);
        Style.Pin(_words, Control.LayoutPreset.CenterBottom, 90);
        AddChild(_bones);
    }

    /// <summary>For a player who has seen it before. A Space meant for the fight doesn't do it.</summary>
    public void Skip()
    {
        if (_time > DarkFrom + DarkFor + 1)
            _time = Seconds;
    }

    /// <summary>What Juan sees now, behind him.</summary>
    public Shown Pass(double dt)
    {
        _time += dt;
        _dark.Color = new Color(_dark.Color, (float)Math.Clamp((_time - DarkFrom) / DarkFor, 0, 1));
        _bones.Visible = _time >= DarkFrom + DarkFor;
        _words.Visible = _him.Visible = !_bones.Visible;
        _him.Near = (float)Math.Min(1, _time / (DarkFrom + DarkFor));
        _him.Grown = (float)(last.Drunk / Core.Drunkenness.Most);
        _him.QueueRedraw();
        if (_bones.Visible)
            _bones.Show(_time - DarkFrom - DarkFor);
        return last with { Fight = null, Silbon = null };
    }

    /// <summary>As large as at the end of the fight, and larger.</summary>
    private sealed partial class Looming : Control
    {
        public float Near { get; set; }

        public float Grown { get; set; }

        public float Share => FightView.HisSize(1 + Near * 2, Grown).Y / Size.Y;

        public override void _Ready()
        {
            MouseFilter = MouseFilterEnum.Ignore;
            SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
        }

        public override void _Draw() => FightView.DrawHim(this, 1 + Near * 2, Vector2.Zero, Grown);
    }
}
