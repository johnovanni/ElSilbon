using System.Globalization;
using ElSilbon.Core;
using ElSilbon.Game.Views;
using Godot;

namespace ElSilbon.Game.Hud;

/// <summary>All the words and signs over the scene. They stay sharp whatever happens to the scene.</summary>
public partial class HudView : CanvasLayer
{
    public const double NoticeSeconds = 6;
    // Between the panels on the left and on the right. In a fight they are gone.
    private const float WidestNotice = 820;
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
    private readonly PanelContainer _notice = Style.Box(24, 10);
    private readonly Label _noticeWords = Style.Text("", 34, Style.White);
    private readonly PanelContainer _count = Style.Box(40, 8);
    private readonly Label _countWords = Style.Text("", 36, Style.Whistle);
    private readonly DoorCountView _door = new(false) { Visible = false }, _doorInFight = new(true) { Visible = false };
    private readonly MapPanel _map = new() { Visible = false };
    private readonly BelongingsView _belongings = new();
    private readonly DogsView _dogs = new();
    private readonly FightView _fight = new() { Visible = false };
    private readonly OpenBlowView _blow = new();
    private readonly Meter _courage = new("HIS COURAGE", "At 0 he runs", new Color("#5cb8d6")) { Visible = false };
    private readonly RideView _ride = new();
    private readonly RidePanel _ridePanel = new() { Visible = false };
    private readonly Label _points = Style.Text("", 28, Style.White);
    private readonly Label _carried = Style.Text("", 28, Style.Whistle);
    private readonly Label _thinks = Style.Text("", 28, Style.Warm);
    private readonly Label _drunkWord = Style.Text("", 28, Style.Whistle);
    private readonly ProgressBar _drunk = new() { MinValue = 0, MaxValue = 100, ShowPercentage = false, CustomMinimumSize = new Vector2(270, 24) };
    private readonly Control _walking = new() { MouseFilter = Control.MouseFilterEnum.Ignore };
    private readonly MessageLine _messages = new();

    public HudView() => Layer = 2;

    public override void _Ready()
    {
        var all = new Control { MouseFilter = Control.MouseFilterEnum.Ignore };
        all.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);
        AddChild(all);
        all.AddChild(_fight);
        // What is on screen while walking, and not in a fight.
        _walking.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);
        all.AddChild(_walking);
        // Under everything else, so that no sign of him is ever covered.
        _walking.AddChild(_blow);
        _walking.AddChild(_ride);
        _walking.AddChild(_map);
        _walking.AddChild(_band);
        _walking.AddChild(_notes);

        _home.HorizontalAlignment = _time.HorizontalAlignment = _points.HorizontalAlignment = _carried.HorizontalAlignment = _thinks.HorizontalAlignment = HorizontalAlignment.Left;
        var line = new HBoxContainer();
        line.AddThemeConstantOverride("separation", 20);
        line.AddChild(_arrow);
        line.AddChild(Style.Column(0, _home, _time, _points, _carried, _thinks));
        PanelContainer left = Style.Box(), right = Style.Box();
        left.AddChild(line);
        right.AddChild(Style.Column(6, _breathWord, _breath, _drunkWord, _drunk));
        _drunk.AddThemeStyleboxOverride("fill", Style.Bar(Style.Whistle));
        _drunk.AddThemeStyleboxOverride("background", Style.Bar(new Color("#26345a")));
        _breath.AddThemeStyleboxOverride("fill", Style.Bar(Style.Green));
        _breath.AddThemeStyleboxOverride("background", Style.Bar(new Color("#26345a")));
        _hidden.AddChild(_hiddenWords);
        _walking.AddChild(Style.Holder(Control.LayoutPreset.TopLeft, 44, 14, left, _ridePanel, _dogs));
        _walking.AddChild(Style.Holder(Control.LayoutPreset.TopRight, 44, 14, right, _belongings));
        _walking.AddChild(Style.Holder(Control.LayoutPreset.CenterTop, 44, 0, _hidden));
        _notice.AddChild(_noticeWords);
        _notice.Visible = false;
        _count.AddChild(_countWords);
        _count.Visible = false;
        all.AddChild(Style.Holder(Control.LayoutPreset.CenterTop, 164, 12, _courage, _notice, _count, _doorInFight));
        // Where help with hiding stands on the way: at the door nobody hides.
        _walking.AddChild(Style.Holder(Control.LayoutPreset.CenterTop, 24, 0, _door));
        _walking.AddChild(_caption);
    }

    public void Hear(WhistleNote note) => _notes.Add(note);

    public FightView Fight => _fight;

    /// <summary>His courage is on screen, though he doesn't hold Juan.</summary>
    public bool ShowsCourage => _courage.Visible;

    /// <summary>The animal on screen now, in words.</summary>
    public string AnimalWords => _caption.Animal;

    /// <summary>The words about his whistle.</summary>
    public string WhistleWords => _caption.Whistle;

    /// <summary>His counting at Juan's door.</summary>
    public DoorCountView Door => _doorInFight.Visible ? _doorInFight : _door;

    public RideView Ride => _ride;

    public RidePanel RideWords => _ridePanel;

    public bool IsMapOpen
    {
        get => _map.Visible;
        set => _map.Visible = value;
    }

    /// <summary>The message on screen now, if there is one.</summary>
    public string Notice => _notice.Visible ? _noticeWords.Text : "";

    /// <summary>Shows a message for a few seconds, when its turn comes. There is never more than one.</summary>
    public void Tell(string words, double seconds = NoticeSeconds, MessageWeight weight = MessageWeight.News)
    {
        _messages.Tell(words, seconds, weight);
        ShowMessages();
    }

    private void ShowMessages()
    {
        string all = _messages.Now;
        bool isWide = _walking.Visible && Style.WidthOf(_noticeWords, all) > WidestNotice;
        if (_noticeWords.Text != all || isWide != (_noticeWords.AutowrapMode != TextServer.AutowrapMode.Off))
        {
            _noticeWords.Text = all;
            _noticeWords.AutowrapMode = isWide ? TextServer.AutowrapMode.WordSmart : TextServer.AutowrapMode.Off;
            _noticeWords.CustomMinimumSize = new Vector2(isWide ? WidestNotice : 0, 0);
        }

        _notice.Visible = all != "";
    }

    public void Show(Shown now, double dt, bool settled = false)
    {
        _home.Text = string.Create(CultureInfo.InvariantCulture, $"HOME {now.MetersHome / 1000:0.0} km");
        _time.Text = $"{now.Time}     Dawn 5:30 AM";
        _arrow.Turn((float)now.ArrowHome);
        _breath.Value = now.Breath;
        _breathWord.Text = now.IsOutOfBreath ? "OUT OF BREATH" : "BREATH";
        _hidden.Visible = now.Hiding != "" && !now.IsAtTheDoor;
        Style.Say(_hiddenWords, now.Hiding, now.Cover == Cover.Hidden ? Style.Green : now.Cover == Cover.Bushes ? Style.Whistle : Style.Warm);
        _messages.Pass(dt);
        ShowMessages();
        if (IsMapOpen)
            _map.Show(now);
        _fight.Show(now, dt);
        _walking.Visible = now.Fight is null;
        if (now.Fight is not null)
            IsMapOpen = false;
        _blow.Show(now);
        // At the door it stands with his count.
        _courage.Visible = now.Fight is null && !now.IsAtTheDoor && now.Blow is { Since: < OpenBlowView.CourageSeconds };
        if (_courage.Visible)
            _courage.Show(now.Blow!.Courage, now.Blow.CourageMost);
        _points.Text = $"POINTS {now.Points.Safe:N0}";
        _carried.Visible = now.Points.Carried > 0;
        _carried.Text = $"CARRYING {now.Points.Carried:N0}, NOT SAFE YET";
        _thinks.Visible = now.Thinks > 0;
        _thinks.Text = $"JUAN THINKS: {now.Thinks:N0} POINTS";
        _drunk.Visible = _drunkWord.Visible = now.Drunk >= 1;
        _drunk.Value = now.Drunk;
        _drunkWord.Text = now.Drunk >= 70 ? $"VERY DRUNK {now.Drunk:0}" : now.Drunk >= 50 ? $"DRUNK {now.Drunk:0}" : now.Drunk >= 30 ? $"TIPSY {now.Drunk:0}" : $"DRINK {now.Drunk:0}";
        _ride.Show(now.Riding, dt, settled);
        _ridePanel.Show(now.Riding);
        _belongings.Show(now.Belongings);
        _dogs.Show(now);
        _caption.Say(now.Caption, now.Prompt, now.Riding?.Kind, now.IsEscorted, now.IsAtTheDoor);
        _caption.Say(now.Heard, now.Sky);
        _notes.Hear(now.Heard, settled ? 1 : dt);
        _band.Show(now.Whistle, dt, settled);
        // He counts aloud, and the count can be read wherever he can be seen.
        bool counts = now.SeesHimCount;
        _count.Visible = counts;
        (_door.Visible, _doorInFight.Visible) = (now.IsAtTheDoor, now.HomeCount is not null && now.Fight is not null);
        // At Juan's door the count is always shown, in the fight too: it decides the home bonus.
        if (now.HomeCount is (int counted, int total))
            Door.Show(counted, total, now.HisCourage, dt, settled);
        else if (counts)
            Style.Say(_countWords, $"HE SITS AT THE HUT, COUNTING HIS BONES: {now.BonesCounted}\u2026", Style.Whistle);
        if (settled)
            _notes.AddAll(now.Whistle);
        else
            _notes.Pass(dt);
    }
}
