using ElSilbon.Core;
using ElSilbon.Game.Hud;
using ElSilbon.Game.Sound;
using ElSilbon.Game.Views;
using Godot;

namespace ElSilbon.Game.Screens;

/// <summary>The gathering in a village, with everything to do there. The night waits behind it.</summary>
/// <param name="left">Juan goes on, or the night has ended.</param>
/// <param name="sounds">Null in a picture.</param>
public sealed partial class VillageScreen(Core.Game game, Action left, SoundPlayer? sounds = null) : Menu
{
    private const float Wide = 590;
    private const double LongestStep = 0.1;

    /// <summary>After a pause in the middle of a dance, the hand needs time to get back to the arrows.</summary>
    public const double ReadySeconds = 2.5;
    private readonly VillageStop _village = game.Village!;
    private readonly Dictionary<VillageChoice, Button> _choices = [];
    private readonly Label _say = Style.Text("", 30, Style.Whistle);
    private readonly Label[] _now = [.. Enumerable.Range(0, 5).Select(_ => Style.Text("", 26, Style.White))];
    private readonly Label[] _after = [.. Enumerable.Range(0, 5).Select(_ => Style.Text("", 26, Style.White))];
    private readonly Label _way = Style.Text("", 28, Style.White);
    private readonly DanceView _dance = new() { Visible = false };
    private readonly HarpNotesView _harp = new(sounds);
    private readonly VBoxContainer _host = Style.Column(10), _song = Style.Column(10);
    private readonly Label _hostSays = Style.Text("", 34, Style.Whistle), _cupWords = Style.Text("", 28, Style.White), _cupTime = Style.Text("", 28, Style.White);
    private readonly Label _songTitle = Style.Text("", 28, Style.Whistle), _sung = Style.Text("", 38, Style.White), _sungEnglish = Style.Text("", 26, Style.Pale, false), _ask = Style.Text("", 28, Style.Green);
    private readonly Dictionary<CupAnswer, Button> _cup = [];
    private readonly Button[] _answers = new Button[4];
    private readonly PlayerKeys _keys = new();
    private VillageChoice _looked = VillageChoice.Dance;
    private Part _shown = Part.None;
    private ulong _deafUntil;
    private double _getReady = game.Village!.Dance is { Time: > 0 } ? ReadySeconds : 0;

    private enum Part { None, Choices, Cup, Song, Dance }

    /// <summary>What the village says now.</summary>
    public string Says => _say.Text;

    public DanceView Dance => _dance;

    /// <summary>The notes that rise from the harp.</summary>
    public HarpNotesView Harp => _harp;

    public Button this[VillageChoice choice] => _choices[choice];

    public Button this[CupAnswer answer] => _cup[answer];

    /// <summary>The verses that can be answered with, from the top.</summary>
    public IReadOnlyList<Button> Answers => [.. _answers.Where(a => a.Visible)];

    protected override float Shade => 0;

    // The key that opened the village may still be down.
    protected override double DeafSeconds => 0.35;

    protected override string Keys => _village.Dance is null ? "← → ↑ ↓ choose     Enter select     Esc pause     F11 window" : "← → ↑ ↓ or A D W S dance     Esc pause     F11 window";

    private Part Wanted => _village.Dance is not null ? Part.Dance : _village.Verses is not null ? Part.Song : _village.IsCupOffered ? Part.Cup : Part.Choices;

    protected override Button First => Wanted switch { Part.Cup => _cup[CupAnswer.Drink], Part.Song => _answers[0], _ => _choices[_looked] };

    protected override Control? Backdrop()
    {
        var party = new TextureRect { Texture = Space.Picture("gathering"), ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize, StretchMode = TextureRect.StretchModeEnum.KeepAspectCovered, MouseFilter = Control.MouseFilterEnum.Ignore };
        party.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);
        // The people stand above the choices.
        (party.OffsetTop, party.OffsetBottom) = (-165, -165);
        var under = new ColorRect { Color = new Color("#1a2245"), MouseFilter = Control.MouseFilterEnum.Ignore };
        under.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);
        under.AddChild(party);
        return under;
    }

    protected override void PlaceColumn(Control all)
    {
        Style.Pin(Column, Control.LayoutPreset.CenterBottom, 72);
        all.AddChild(_harp);
        all.AddChild(_dance);
        Style.Pin(_dance, Control.LayoutPreset.CenterBottom, 84);
        foreach (VBoxContainer part in new[] { _host, _song })
        {
            all.AddChild(part);
            Style.Pin(part, Control.LayoutPreset.CenterBottom, 84);
        }

        PanelContainer words = Style.Box(40, 8);
        words.AddChild(Style.Column(0, Style.Text(_village.Place.Name.ToUpperInvariant(), 44, Style.White), _say));
        all.AddChild(Style.Holder(Control.LayoutPreset.CenterTop, 14, 0, words));
        ShowPart();
    }

    protected override void Fill()
    {
        Column.AddThemeConstantOverride("separation", 8);
        var groups = new HBoxContainer();
        groups.AddThemeConstantOverride("separation", 22);
        bool rides = game.Rides.Current is not null, byHorse = game.Rides.Current is Horse;
        Group(groups, "MUSIC AND COMPANY", VillageChoice.Dance, VillageChoice.Verses, VillageChoice.Cup, VillageChoice.Hammock);
        Group(groups, "FOOD AND SHOP", VillageChoice.Eat, VillageChoice.Chili, VillageChoice.Whip, VillageChoice.Arepa);
        Group(groups, "GO ON HOME", VillageChoice.Walk, rides && byHorse ? VillageChoice.RideOn : VillageChoice.Horse, rides && !byHorse ? VillageChoice.RideOn : VillageChoice.Mule, VillageChoice.Boat);
        Add(groups);

        PanelContainer box = Style.Box(30, 8);
        var table = new GridContainer { Columns = 6 };
        table.AddThemeConstantOverride("h_separation", 54);
        table.AddThemeConstantOverride("v_separation", 0);
        table.AddChild(Style.Text("NOW", 26, Style.Pale));
        foreach (Label label in _now)
            table.AddChild(label);
        table.AddChild(Style.Text("AFTER THIS", 26, Style.Whistle));
        foreach (Label label in _after)
            table.AddChild(label);
        table.SizeFlagsHorizontal = Control.SizeFlags.ShrinkCenter;
        box.AddChild(Style.Column(2, table, _way));
        box.CustomMinimumSize = new Vector2(3 * Wide + 44, 0);
        Add(box);
        FillCup();
        FillSong();
        _say.Text = _village.IsStart ? "Your friend says: \"Don't go tonight. They say that he is out there, whistling.\"" : "He can't come in here. The night waits while you choose, and it is saved in every village.";
        Refresh();
    }

    /// <summary>The host holds out a cup.</summary>
    private void FillCup()
    {
        PanelContainer words = Style.Box(50, 12);
        words.AddChild(Style.Column(4, _hostSays, _cupWords, _cupTime));
        _host.AddChild(words);
        foreach (CupAnswer answer in Enum.GetValues<CupAnswer>())
            _cup[answer] = Choice("", () => AnswerCup(answer), null, _host, 1100, 30, 9);
    }

    /// <summary>Two lines are sung, and Juan chooses two to answer with.</summary>
    private void FillSong()
    {
        PanelContainer words = Style.Box(50, 12);
        words.AddChild(Style.Column(4, _songTitle, _sung, _sungEnglish, _ask));
        _song.AddChild(words);
        for (int i = 0; i < _answers.Length; i++)
        {
            int which = i;
            _answers[i] = Choice("", () => Sing(which), null, _song, 1500, 28, 8);
        }
    }

    private void Group(Container groups, string name, params VillageChoice[] choices)
    {
        VBoxContainer column = Style.Column(6, Style.Loose(name, 30, Style.Whistle));
        groups.AddChild(column);
        foreach (VillageChoice choice in choices)
        {
            Button button = Choice("", () => Choose(choice), null, column, Wide, 25, 6);
            button.AddThemeConstantOverride("line_spacing", -2);
            button.FocusEntered += () =>
            {
                _looked = choice;
                Refresh();
            };
            _choices[choice] = button;
        }
    }

    /// <summary>Something else has come up where the last choice was. A second click of a double click isn't meant for it.</summary>
    private void BeDeafAMoment() => _deafUntil = Time.GetTicksMsec() + (ulong)(1000 * DeafSeconds);

    /// <summary>Choices are taken now.</summary>
    public bool IsListening => Time.GetTicksMsec() >= _deafUntil;

    private void Choose(VillageChoice choice)
    {
        if (IsListening)
            After(_village.Choose(choice), choice switch { VillageChoice.Cup or VillageChoice.Eat => "glass", VillageChoice.Dance or VillageChoice.Verses => "stamp", VillageChoice.Hammock => null, _ => "coin" });
    }

    private void AnswerCup(CupAnswer answer)
    {
        if (IsListening)
            After(_village.AnswerCup(answer), answer == CupAnswer.Decline ? null : "glass");
    }

    private void Sing(int which)
    {
        if (IsListening)
            After(_village.AnswerVerse(which), "stamp");
    }

    /// <summary>Says what came of it, and goes on.</summary>
    /// <param name="noise">What can be heard of it, if it was done.</param>
    private void After(VillageAnswer answer, string? noise)
    {
        if (game.Village is null)
        {
            left();
            return;
        }

        if (answer.Words != "")
            Style.Say(_say, answer.Words, answer.IsDone ? Style.Green : Style.Warm);
        if (answer.IsDone && noise is not null)
            sounds?.Do(noise);
        _keys.Forget();
        Refresh();
        ShowPart();
    }

    /// <summary>Only one thing is on the screen at a time: the choices, the cup, the song or the dance.</summary>
    private void ShowPart()
    {
        Part wanted = Wanted;
        if (wanted == Part.Cup)
            ShowCup();
        else if (wanted == Part.Song)
            ShowSong();
        if (wanted == _shown)
        {
            if (wanted != Part.Song)
                return;
            _answers[0].GrabFocus();
            BeDeafAMoment();
            return;
        }

        _harp.Plays = wanted != Part.Dance;
        bool isFirst = _shown == Part.None;
        _shown = wanted;
        (Column.Visible, _host.Visible, _song.Visible, _dance.Visible) = (wanted == Part.Choices, wanted == Part.Cup, wanted == Part.Song, wanted == Part.Dance);
        ShowKeys();
        if (isFirst || wanted == Part.Dance)
            return;
        First.GrabFocus();
        BeDeafAMoment();
    }

    private void ShowCup()
    {
        Outlook drinks = _village.After(VillageChoice.Cup);
        bool isFirst = !_village.Past.WasWelcomed;
        _hostSays.Text = isFirst ? "Your host holds out a cup: \"Bienvenido, Juan. Tómese uno.\" (Welcome, Juan. Have one.)" : "The cup comes round again: \"¿Otro más, Juan?\" (Another one, Juan?)";
        Style.Say(_cupWords, drinks.PassesOut ? $"You are {game.Drink.Level:0} drunk. This one would be too many: you would pass out for {game.Balance.PassedOutMinutes} minutes!"
            : $"It would make you {drinks.Drunk:0} drunk, of 100. Now you are {game.Drink.Level:0}. It gives no points, and wears off slowly: {60 / game.Balance.MinutesPerDrunkPoint:0} in an hour.", drinks.PassesOut ? Style.Warm : Style.White);
        VillageActivity cup = _village[VillageChoice.Cup], meal = _village[VillageChoice.Eat];
        Style.Say(_cupTime, $"It is {game.Clock.Text}. Dawn comes in {Hours(_village.MinutesLeft)}. Going home on foot takes about {Hours(_village.MinutesHomeOnFoot)}.", _village.MinutesLeft < _village.MinutesHomeOnFoot ? Style.Warm : Style.White);
        string Until(double minutes) => minutes >= _village.MinutesLeft ? "DAWN WOULD COME FIRST!" : $"until {GameClock.TextAt(game.Clock.Minutes + minutes)}";
        _cup[CupAnswer.Drink].Text = $"DRINK IT   {cup.Minutes} min, {Until(cup.Minutes + (drinks.PassesOut ? game.Balance.PassedOutMinutes : 0))}\nthe easy way";
        _cup[CupAnswer.EatFirst].Text = _village.WhyNotEatFirst is { } why ? $"EAT FIRST, AND THEN DRINK\n{why}" : $"EAT FIRST, AND THEN DRINK   {cup.Minutes + meal.Minutes} min, {meal.Price} reales, {Until(cup.Minutes + meal.Minutes)}\nthen it is only half as strong";
        _cup[CupAnswer.EatFirst].AddThemeColorOverride("font_color", _village.WhyNotEatFirst is null ? Style.White : Style.Pale);
        _cup[CupAnswer.Decline].Text = $"DECLINE WITH A VERSE   {game.Balance.DeclineMinutes} min, {Until(game.Balance.DeclineMinutes)}\nif it doesn't rhyme or makes no sense, they laugh and hand you the cup";
    }

    private void ShowSong()
    {
        VerseContest verses = _village.Verses!;
        Verse sung = verses.Now.Sung;
        _songTitle.Text = verses.IsDecline ? "YOUR HOST SINGS, AND YOU ANSWER"
            : $"THE SINGER SINGS TO YOU     VERSE {verses.Round} OF {verses.Rounds}     {verses.Right} ANSWERED WELL     +{game.Balance.VersePoints} FOR EACH";
        _sung.Text = $"{sung.First}\n{sung.Second}";
        _sungEnglish.Text = sung.English;
        _ask.Text = $"Which answer rhymes with \"{LastWord(sung.Second)}\", and makes sense? Take your time.";
        for (int i = 0; i < _answers.Length; i++)
        {
            _answers[i].Visible = i < verses.Now.Choices.Count;
            if (_answers[i].Visible)
                _answers[i].Text = $"{verses.Now.Choices[i].First} {verses.Now.Choices[i].Second}\n{verses.Now.Choices[i].English}";
        }
    }

    private static string LastWord(string line) => new([.. line.Split(' ')[^1].Where(char.IsLetter)]);

    /// <summary>Says anew what everything costs, and what it would lead to.</summary>
    private void Refresh()
    {
        foreach ((VillageChoice choice, Button button) in _choices)
        {
            VillageActivity activity = _village[choice];
            string price = string.Join(", ", new[] { activity.Minutes > 0 ? $"{activity.Minutes} min" : "", activity.Price > 0 ? $"{activity.Price} reales" : "" }.Where(p => p != ""));
            string cost = price == "" ? activity.Kind is VillageChoice.Horse ? "   free" : "" : $"   {price}";
            string text = $"{activity.Name}{cost}\n{activity.WhyNot ?? activity.Gives}";
            if (button.Text != text)
                button.Text = text;
            Color color = activity.WhyNot is null ? Style.White : Style.Pale;
            if (button.GetThemeColor("font_color") != color)
                button.AddThemeColorOverride("font_color", color);
        }

        Put(_now, new Outlook(game.Score.Carried, game.Drink.Level, game.Clock.Text, game.Belongings.Money, false, false), null);
        VillageActivity looked = _village[_looked];
        Put(_after, looked.WhyNot is null ? _village.After(_looked) : null, looked);
        (double dawn, double walk) = (_village.MinutesLeft, _village.MinutesHomeOnFoot);
        string warning = looked.WhyNot is null && _village.After(_looked) is { PassesOut: true } ? $"   YOU WOULD PASS OUT FOR {game.Balance.PassedOutMinutes} MINUTES!"
            : game.Drink.IsClumsy ? "   Drunk, you take half again as long for everything." : "";
        Style.Say(_way, $"Dawn comes in {Hours(dawn)}. Going home on foot takes about {Hours(walk)}.{warning}", dawn < walk || warning != "" ? Style.Warm : Style.White);
    }

    private static string Hours(double minutes) => $"{(int)minutes / 60} h {(int)minutes % 60:00} min";

    private void Put(Label[] labels, Outlook? how, VillageActivity? activity)
    {
        string upTo = activity?.Points > 0 ? "UP TO " : "";
        string[] words = how is null ? ["", "", "", "", ""]
            : [$"CARRYING {upTo}{how.Carried:N0}", $"SAFE {game.Score.Total:N0}", $"DRUNK {how.Drunk:0}", how.IsDawn ? "DAWN!" : how.Time, $"{how.Money} REALES"];
        for (int i = 0; i < labels.Length; i++)
            Style.Say(labels[i], words[i], how is { IsDawn: true } && i == 3 ? Style.Warm : Style.White);
    }

    public override void _Process(double delta)
    {
        if (_village.Dance is not { } dance)
            return;
        Style.Say(_say, dance.IsClumsy ? "Your feet are heavy. Press each arrow just as it reaches the ring" : "Press each arrow when it reaches the ring", Style.Whistle);
        if (_getReady > 0)
        {
            _getReady -= Math.Min(delta, LongestStep);
            _keys.Forget();
            _dance.Show(dance, [], _getReady > 0);
            return;
        }

        IReadOnlyList<DanceMark> marks = _village.StepDance(Math.Min(delta, LongestStep), _keys.Read().Pressed);
        if (marks.Any(m => m != DanceMark.Missed))
            sounds?.Do("stamp");
        _dance.Show(dance, marks);
        if (_village.Dance is not null)
            return;
        Style.Say(_say, $"THE DANCE IS OVER.  +{_dance.Points} POINTS TO CARRY", Style.Green);
        Refresh();
        ShowPart();
    }

    /// <summary>While Juan dances, the arrows are steps and choose nothing.</summary>
    public override void _Input(InputEvent e)
    {
        if (_village.Dance is null || e.IsActionPressed("ui_cancel") || e is InputEventKey { PhysicalKeycode: Key.F11 })
            return;
        _keys.Notice(e, GetViewport().GetVisibleRect().Size);
        if (e is InputEventKey or InputEventMouseButton)
            GetViewport().SetInputAsHandled();
    }
}

/// <summary>Arrows that come from the right toward a ring, in threes.</summary>
public partial class DanceView : PanelContainer
{
    private const float PixelsPerSecond = 330, RingAt = 330, Row = 150;
    private readonly Label _how = Style.Text("", 46, Style.Green);
    private readonly Label _points = Style.Text("", 34, Style.White);
    private readonly Strip _strip = new() { CustomMinimumSize = new Vector2(1640, 2 * Row) };
    private double _since = 9;

    /// <summary>Of this dance, so far.</summary>
    public int Points { get; private set; }

    public string How => _how.Text;

    public DanceView()
    {
        MouseFilter = MouseFilterEnum.Ignore;
        AddThemeStyleboxOverride("panel", Style.BoxStyle(30, 14));
        AddChild(Style.Column(6, _how, _strip, _points, Style.Text("← or A: step left     → or D: step right     ↓ or S: stamp (zapateo)     ↑ or W: turn (vuelta)", 28, Style.Pale, false)));
    }

    /// <param name="waits">The dance stands still for a moment.</param>
    public void Show(Dance dance, IReadOnlyList<DanceMark> marks, bool waits = false)
    {
        if (marks.Count > 0)
        {
            (string words, Color color) = marks[^1] switch { DanceMark.Great => ("¡ESO! (That's it!)", Style.Green), DanceMark.Good => ("GOOD", Style.Whistle), _ => ("MISSED", Style.Warm) };
            Style.Say(_how, words, color);
            _since = 0;
        }

        _since += GetProcessDeltaTime();
        if (waits || _since > 1.2 || _how.Text == "")
            Style.Say(_how, waits || dance.Time < dance.Steps[0].At - 0.6 ? "GET READY..." : " ", Style.Whistle);
        Points = dance.Points;
        _points.Text = $"{Points} POINTS";
        _strip.Dance = dance;
        _strip.QueueRedraw();
    }

    private sealed partial class Strip : Control
    {
        public Dance? Dance { get; set; }

        public override void _Draw()
        {
            float y = Size.Y / 2;
            DrawLine(new Vector2(0, y), new Vector2(Size.X, y), new Color(Style.Edge, 0.5f), 4);
            if (Dance is not { } dance)
                return;
            // Smaller for somebody who can't step just in time.
            DrawArc(new Vector2(RingAt, y), dance.IsClumsy ? 62 : 78, 0, Mathf.Tau, 48, Style.White, 9, true);
            foreach (DanceStep step in dance.Steps)
            {
                float x = RingAt + (float)(step.At - dance.Time) * PixelsPerSecond;
                if (x < -80 || x > Size.X - 60)
                    continue;
                bool inRing = step.Mark is null && Math.Abs(x - RingAt) < (dance.IsClumsy ? 30 : 43);
                Color color = step.Mark switch { DanceMark.Great => Style.Green, DanceMark.Good => Style.Whistle, DanceMark.Missed => new Color(Style.Warm, 0.35f), _ => inRing ? Style.Green : Style.White };
                DrawArrow(new Vector2(x, y), step.Key, inRing ? 62 : 52, color);
            }
        }

        private void DrawArrow(Vector2 at, Answer key, float size, Color color)
        {
            float turn = key switch { Answer.StrikeLeft => Mathf.Pi, Answer.Duck => Mathf.Pi / 2, Answer.Push => -Mathf.Pi / 2, _ => 0 };
            Vector2[] shape = [.. new Vector2[] { new(1, 0), new(0.1f, -0.85f), new(0.1f, -0.36f), new(-0.9f, -0.36f), new(-0.9f, 0.36f), new(0.1f, 0.36f), new(0.1f, 0.85f) }.Select(p => at + (p * size).Rotated(turn))];
            DrawColoredPolygon(shape, color);
            DrawPolyline([.. shape, shape[0]], Style.Dark, 5, true);
        }
    }
}
