using ElSilbon.Core;
using ElSilbon.Game.Hud;
using ElSilbon.Game.Views;
using Godot;

namespace ElSilbon.Game.Screens;

/// <summary>The party in a village, with everything to do there. The night waits behind it.</summary>
/// <param name="left">Juan goes on, or the night has ended.</param>
/// <param name="sound">Plays a sound with this name.</param>
public sealed partial class VillageScreen(Core.Game game, Action left, Action<string>? sound = null) : Menu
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
    private readonly PlayerKeys _keys = new();
    private VillageChoice _looked = VillageChoice.Drink;
    private double _getReady = game.Village!.Dance is { Time: > 0 } ? ReadySeconds : 0;

    /// <summary>What the village says now.</summary>
    public string Says => _say.Text;

    public DanceView Dance => _dance;

    public Button this[VillageChoice choice] => _choices[choice];

    protected override float Shade => 0;

    // The key that opened the village may still be down.
    protected override double DeafSeconds => 0.35;

    protected override string Keys => _village.Dance is null ? "← → ↑ ↓ choose     Enter select     Esc pause     F11 window" : "← → ↑ ↓ or A D W S dance     Esc pause     F11 window";

    protected override Control? Backdrop()
    {
        var party = new TextureRect { Texture = Space.Picture("party"), ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize, StretchMode = TextureRect.StretchModeEnum.KeepAspectCovered, MouseFilter = Control.MouseFilterEnum.Ignore };
        party.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);
        // The people stand above the choices.
        (party.OffsetTop, party.OffsetBottom) = (-105, -105);
        var under = new ColorRect { Color = new Color("#1a2245"), MouseFilter = Control.MouseFilterEnum.Ignore };
        under.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);
        under.AddChild(party);
        return under;
    }

    protected override void PlaceColumn(Control all)
    {
        Style.Pin(Column, Control.LayoutPreset.CenterBottom, 72);
        all.AddChild(_dance);
        Style.Pin(_dance, Control.LayoutPreset.CenterBottom, 84);
        PanelContainer words = Style.Box(40, 8);
        words.AddChild(Style.Column(0, Style.Text(_village.Place.Name.ToUpperInvariant(), 44, Style.White), _say));
        all.AddChild(Style.Holder(Control.LayoutPreset.CenterTop, 14, 0, words));
    }

    protected override void Fill()
    {
        Column.AddThemeConstantOverride("separation", 8);
        var groups = new HBoxContainer();
        groups.AddThemeConstantOverride("separation", 22);
        bool rides = game.Rides.Current is not null, byHorse = game.Rides.Current is Horse;
        Group(groups, "PARTY", VillageChoice.Drink, VillageChoice.Dance, VillageChoice.Eat);
        Group(groups, "SHOP", VillageChoice.Chili, VillageChoice.Whip, VillageChoice.Arepa);
        Group(groups, "GO ON HOME", VillageChoice.Walk, rides && byHorse ? VillageChoice.RideOn : VillageChoice.Horse, rides && !byHorse ? VillageChoice.RideOn : VillageChoice.Motorcycle, VillageChoice.Bus);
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
        _say.Text = _village.IsStart ? "Your friend says: \"Don't go tonight. They say that he is out there, whistling.\"" : "He can't come in here. The night waits while you choose.";
        Refresh();
    }

    private void Group(Container groups, string name, params VillageChoice[] choices)
    {
        VBoxContainer column = Style.Column(6, Style.Loose(name, 30, Style.Whistle));
        groups.AddChild(column);
        foreach (VillageChoice choice in choices)
        {
            Button button = Choice("", () => Choose(choice), null, column, Wide, 25, 7);
            button.AddThemeConstantOverride("line_spacing", -2);
            button.FocusEntered += () =>
            {
                _looked = choice;
                Refresh();
            };
            _choices[choice] = button;
        }
    }

    private void Choose(VillageChoice choice)
    {
        VillageAnswer answer = _village.Choose(choice);
        if (game.Village is null)
        {
            left();
            return;
        }

        if (answer.Words != "")
            Style.Say(_say, answer.Words, answer.IsDone ? Style.Green : Style.Warm);
        if (answer.IsDone)
            sound?.Invoke(choice is VillageChoice.Drink or VillageChoice.Eat ? "glass" : choice == VillageChoice.Dance ? "stamp" : "coin");
        _keys.Forget();
        Refresh();
    }

    /// <summary>Says anew what everything costs, and what it would lead to.</summary>
    private void Refresh()
    {
        foreach ((VillageChoice choice, Button button) in _choices)
        {
            VillageActivity activity = _village[choice];
            string price = string.Join(", ", new[] { activity.Minutes > 0 ? $"{activity.Minutes} min" : "", activity.Price > 0 ? $"{activity.Price} bolívares" : "" }.Where(p => p != ""));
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
        string minutes = looked.WhyNot is null && _village.After(_looked) is { FallsAsleep: true } ? "   YOU WOULD FALL ASLEEP FOR 90 MINUTES!" : "";
        Style.Say(_way, $"Dawn comes in {Hours(dawn)}. Going home on foot takes about {Hours(walk)}.{minutes}", dawn < walk || minutes != "" ? Style.Warm : Style.White);
    }

    private static string Hours(double minutes) => $"{(int)minutes / 60} h {(int)minutes % 60:00} min";

    private void Put(Label[] labels, Outlook? how, VillageActivity? activity)
    {
        string upTo = activity?.Kind == VillageChoice.Dance ? "UP TO " : "";
        string[] words = how is null ? ["", "", "", "", ""]
            : [$"CARRYING {upTo}{how.Carried:N0}", $"SAFE {game.Score.Total:N0}", $"DRUNK {how.Drunk:0}", how.IsDawn ? "DAWN!" : how.Time, $"{how.Money} BOLÍVARES"];
        for (int i = 0; i < labels.Length; i++)
            Style.Say(labels[i], words[i], how is { IsDawn: true } && i == 3 ? Style.Warm : Style.White);
    }

    public override void _Process(double delta)
    {
        bool dances = _village.Dance is not null;
        if (_dance.Visible != dances)
        {
            (_dance.Visible, Column.Visible) = (dances, !dances);
            ShowKeys();
            if (!dances)
                EndDance();
        }

        if (_village.Dance is not { } dance)
            return;
        Style.Say(_say, "Press each arrow when it reaches the ring", Style.Whistle);
        if (_getReady > 0)
        {
            _getReady -= Math.Min(delta, LongestStep);
            _keys.Forget();
            _dance.Show(dance, [], _getReady > 0);
            return;
        }

        IReadOnlyList<DanceMark> marks = _village.StepDance(Math.Min(delta, LongestStep), _keys.Read().Pressed);
        if (marks.Any(m => m != DanceMark.Missed))
            sound?.Invoke("stamp");
        _dance.Show(dance, marks);
    }

    private void EndDance()
    {
        Style.Say(_say, $"THE DANCE IS OVER.  +{_dance.Points} POINTS TO CARRY", Style.Green);
        Refresh();
        _choices[VillageChoice.Dance].GrabFocus();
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
            DrawArc(new Vector2(RingAt, y), 78, 0, Mathf.Tau, 48, Style.White, 9, true);
            foreach (DanceStep step in dance.Steps)
            {
                float x = RingAt + (float)(step.At - dance.Time) * PixelsPerSecond;
                if (x < -80 || x > Size.X - 60)
                    continue;
                bool inRing = step.Mark is null && Math.Abs(x - RingAt) < 46;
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
