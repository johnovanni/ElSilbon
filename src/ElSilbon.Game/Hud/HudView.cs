using System.Globalization;
using ElSilbon.Core;
using ElSilbon.Game.Views;
using Godot;

namespace ElSilbon.Game.Hud;

/// <summary>All the words and signs over the scene. They stay sharp whatever happens to the scene.</summary>
public partial class HudView : CanvasLayer
{
    private const double NoticeSeconds = 6;
    private readonly CaptionView _caption = new();
    private readonly DangerBandView _band = new();
    private readonly WhistleNotesView _notes = new();
    private readonly Label _home = Style.Text("", 38, Style.White);
    private readonly Label _time = Style.Text("", 28, Style.Pale, false);
    private readonly Label _breathWord = Style.Text("BREATH", 28, Style.White);
    private readonly ProgressBar _breath = new() { MinValue = 0, MaxValue = 1, ShowPercentage = false, CustomMinimumSize = new Vector2(270, 24) };
    private readonly ArrowView _arrow = new() { CustomMinimumSize = new Vector2(64, 64) };
    private readonly PanelContainer _hidden = Style.Box(40, 6);
    private readonly Label _hiddenWords = Style.Text("", 44, Style.Green);
    private readonly PanelContainer _notice = Style.Box(40, 10);
    private readonly Label _noticeWords = Style.Text("", 34, Style.White);
    private readonly MapPanel _map = new() { Visible = false };
    private double _noticeLeft;

    public HudView() => Layer = 2;

    public override void _Ready()
    {
        var all = new Control { MouseFilter = Control.MouseFilterEnum.Ignore };
        all.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);
        AddChild(all);
        // Under everything else, so that no sign of him is ever covered.
        all.AddChild(_map);
        all.AddChild(_band);
        all.AddChild(_notes);

        _home.HorizontalAlignment = _time.HorizontalAlignment = HorizontalAlignment.Left;
        var line = new HBoxContainer();
        line.AddThemeConstantOverride("separation", 20);
        line.AddChild(_arrow);
        line.AddChild(Style.Column(0, _home, _time));
        PanelContainer left = Style.Box(), right = Style.Box();
        left.AddChild(line);
        right.AddChild(Style.Column(6, _breathWord, _breath));
        _breath.AddThemeStyleboxOverride("fill", Bar(Style.Green));
        _breath.AddThemeStyleboxOverride("background", Bar(new Color("#26345a")));
        _hidden.AddChild(_hiddenWords);
        all.AddChild(left);
        all.AddChild(right);
        all.AddChild(_hidden);
        _notice.AddChild(_noticeWords);
        _notice.Visible = false;
        all.AddChild(_notice);
        all.AddChild(_caption);
        Style.Pin(left, Control.LayoutPreset.TopLeft, 44);
        Style.Pin(right, Control.LayoutPreset.TopRight, 44);
        Style.Pin(_hidden, Control.LayoutPreset.CenterTop, 44);
        Style.Pin(_notice, Control.LayoutPreset.CenterTop, 150);
    }

    private static StyleBoxFlat Bar(Color color)
    {
        var bar = new StyleBoxFlat { BgColor = color };
        bar.SetCornerRadiusAll(8);
        return bar;
    }

    public void Hear(WhistleNote note) => _notes.Add(note);

    public bool IsMapOpen
    {
        get => _map.Visible;
        set => _map.Visible = value;
    }

    /// <summary>The message on screen now, if there is one.</summary>
    public string Notice => _notice.Visible ? _noticeWords.Text : "";

    /// <summary>Shows a message for a few seconds.</summary>
    public void Tell(string words)
    {
        (_noticeWords.Text, _noticeLeft, _notice.Visible) = (words, NoticeSeconds, true);
    }

    public void Show(Shown now, double dt, bool settled = false)
    {
        _home.Text = string.Create(CultureInfo.InvariantCulture, $"HOME {now.MetersHome / 1000:0.0} km");
        _time.Text = $"{now.Time}     Dawn 5:30 AM";
        _arrow.Turn((float)now.ArrowHome);
        _breath.Value = now.Breath;
        _breathWord.Text = now.IsOutOfBreath ? "OUT OF BREATH" : "BREATH";
        (_hiddenWords.Text, _hidden.Visible) = (now.Hiding, now.Hiding != "");
        _hiddenWords.AddThemeColorOverride("font_color", now.Cover == Cover.Hidden ? Style.Green : now.Cover == Cover.Bushes ? Style.Whistle : Style.Warm);
        _noticeLeft -= dt;
        _notice.Visible = _noticeLeft > 0;
        if (IsMapOpen)
            _map.Show(now);
        _caption.Say(now.Caption);
        _band.Show(now.Whistle, dt, settled);
        if (settled)
            _notes.AddAll(now.Whistle);
        else
            _notes.Pass(dt);
    }
}
