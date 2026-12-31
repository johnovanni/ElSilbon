using System.Globalization;
using ElSilbon.Core;
using ElSilbon.Game.Hud;
using Godot;

namespace ElSilbon.Game.Screens;

/// <summary>Where the title leads.</summary>
public sealed record TitleChoices(Action<string> Start, Action<string> HowToPlay, Action Quit)
{
    /// <summary>The night that can be gone on with.</summary>
    public NightFile? Night { get; init; }

    public Action GoOn { get; init; } = () => { };

    public Action Settings { get; init; } = () => { };

    public Action Scores { get; init; } = () => { };

    public Action About { get; init; } = () => { };

    /// <summary>Something about the files that the player should know.</summary>
    public string? News { get; init; }
}

public sealed partial class TitleScreen(string word, TitleChoices to) : Menu
{
    private const float Half = 420, Gap = 16;

    protected override string Keys => "← → ↑ ↓ choose     Enter select     F11 window";

    /// <summary>What went wrong with the files, if anything did.</summary>
    public string? News => to.News;

    protected override void PlaceColumn(Control all)
    {
        base.PlaceColumn(all);
        // From the wide choice down to the first of the pair.
        if (to.Night is not null)
            Buttons[0].FocusNeighborBottom = Buttons[1].GetPath();
    }

    private readonly LineEdit _word = new()
    {
        Text = word, PlaceholderText = "leave empty for a new map", CustomMinimumSize = new Vector2(560, 60), Alignment = HorizontalAlignment.Center, MaxLength = 60,
    };

    protected override float Shade => 0.3f;

    protected override void Fill()
    {
        Add(Style.Loose("EL SILBÓN", 150, Style.Whistle));
        Add(Style.Loose("The Whistler. Quiet means close.", 40, Style.White));
        if (to.News is { } news)
        {
            PanelContainer told = Style.Box(30, 6);
            told.AddChild(Style.Text(news, 28, Style.Warm));
            Add(told);
        }

        if (to.Night is { Newest: { } save } night)
            Choice("Continue", to.GoOn, night.IsOver
                ? $"Back to {save.Where}, {save.Time}. It costs {(save.Points - night.PointsAfterGoingBack(save.Farthest)).ToString("N0", CultureInfo.InvariantCulture)} points"
                : $"{(save.Departure is null ? "In" : "On the way from")} {save.Where}, {save.Time}", width: 2 * Half + Gap);
        foreach ((string Name, Action Do)[] pair in new (string, Action)[][]
                 {
                     [("Start", () => to.Start(_word.Text)), ("How to play", () => to.HowToPlay(_word.Text))], [("Settings", to.Settings), ("The best nights", to.Scores)],
                     [("The legend and the art", to.About), ("Quit", to.Quit)],
                 })
        {
            var row = new HBoxContainer();
            row.AddThemeConstantOverride("separation", (int)Gap);
            Add(row);
            foreach ((string name, Action action) in pair)
                Choice(name, action, null, row, Half);
        }

        PanelContainer box = Style.Box();
        _word.AddThemeFontSizeOverride("font_size", 30);
        // Ready for typing as soon as it is reached, by arrow keys too.
        _word.FocusEntered += () => _word.Edit();
        _word.GuiInput += e =>
        {
            if (!e.IsActionPressed("ui_up") && !e.IsActionPressed("ui_down"))
                return;
            _word.AcceptEvent();
            Buttons[e.IsActionPressed("ui_up") ? Buttons.Count - 1 : 0].GrabFocus();
        };
        _word.TextSubmitted += typed => to.Start(typed);
        _word.AddThemeColorOverride("font_placeholder_color", Style.Pale);
        box.AddChild(Style.Column(6, Style.Text("Map word: the same word makes the same map", 28, Style.White), _word));
        Add(box);
    }
}

/// <param name="saved">The night that a new one takes the place of.</param>
public sealed partial class DifficultyScreen(Action<Difficulty> chosen, NightSave? saved = null) : Menu
{
    protected override void Fill()
    {
        Add(Style.Loose("How hard?", 64, Style.Whistle));
        if (saved is not null)
            Add(Style.Loose($"Your saved night ({saved.Where}, {saved.Time}) is gone when the new one leaves its first village.", 30, Style.Warm));
        Choice("Easy", () => chosen(Difficulty.Easy), "He is slower, and the words explain the whistle");
        Choice("Normal", () => chosen(Difficulty.Normal), "As the legend tells it");
        Choice("Hard", () => chosen(Difficulty.Hard), "He is faster, and dawn comes sooner");
    }
}

public sealed partial class HowToPlayScreen(Action next, Action done) : Menu
{
    protected override float Shade => 0.78f;

    protected override void Fill()
    {
        Add(Style.Loose("How to play", 56, Style.Whistle));
        PanelContainer box = Style.Box(40, 18);
        box.AddChild(Style.Column(
            10,
            Line("Walk home along the road before dawn. El Silbón is out there. He whistles seldom when far away, and often when near."),
            Line("His whistle is backwards: the closer he is, the quieter it gets. Watch the notes and the stripes.", Style.Whistle),
            new WhistleStepView(WhistleLevel.Loud, "Loud, with large notes and bright stripes: he is far away"),
            new WhistleStepView(WhistleLevel.Medium, "Softer and smaller: he is coming closer"),
            new WhistleStepView(WhistleLevel.Faint, "Faint and tiny: he is NEAR. Hide now"),
            new WhistleStepView(WhistleLevel.Silent, "Silence, and the color goes out of the world: he is upon you. Hide at once"),
            Line("W walks, Shift runs, and A and D or the mouse turn you. The keys are always listed at the bottom."),
            Line("To hide, step off the road among the bushes and stand still until you see HIDDEN. Then he can't find you.", Style.Green),
            Line("He may come and look for you. Turn and watch him, but don't walk until he has gone.", Style.Green),
            Line("You run faster than he walks, but not for long, and he gets faster the longer he hunts."),
            Line("Villages are safe, and E stops in one. The dark trail is shorter than the road, but he starts closer there.")));
        Add(box);
        Choice("Next: how to fight him off", next);
        Choice("Back", done);
    }

    internal static Label Line(string text, Color? color = null)
    {
        Label line = Style.Text(text, 30, color ?? Style.White, false);
        line.HorizontalAlignment = HorizontalAlignment.Left;
        return line;
    }
}

public sealed partial class HowToFightScreen(Action next, Action done) : Menu
{
    protected override float Shade => 0.78f;

    protected override void Fill()
    {
        Add(Style.Loose("How to fight him off", 56, Style.Whistle));
        PanelContainer box = Style.Box(40, 18);
        box.AddChild(Style.Column(
            12,
            HowToPlayScreen.Line("If he comes within reach he takes hold of you. When his grip reaches 100 he has you. When his courage reaches 0 he runs.", Style.Whistle),
            HowToPlayScreen.Line("A hand lights up on the left or the right: strike that side before it closes.  ← or A, → or D", Style.Green),
            HowToPlayScreen.Line("His bag of bones swings round: duck.  ↓ or S          Both hands light up: push him back.  ↑ or W", Style.Green),
            HowToPlayScreen.Line("A hand that stays dark is a trick. Do nothing. Too soon, too late or the wrong key, and his grip tightens.", Style.Green),
            HowToPlayScreen.Line("With the mouse, click to the left, to the right, above or below. Each time he is driven off he comes back quicker."),
            HowToPlayScreen.Line("3 throws chili in his eyes, up to 12 meters. For four seconds he stands still, or is slow. Pick it from red bushes by the way."),
            HowToPlayScreen.Line("A garrocha, the cattlemen's long pole, lies by dark trails. Before he holds you, Space pushes him back with it from 8 meters."),
            HowToPlayScreen.Line("In a fight ← and → strike with it, harder than with the whip. It lasts 8 blows. 2 takes it in hand, 1 takes the whip."),
            HowToPlayScreen.Line("E gives a lost dog an arepa, a corn cake, and it follows you. Three can follow. They growl and point when he is near."),
            HowToPlayScreen.Line("F sends the dogs at him, within 40 meters or in a fight. One hangs on to his arm and slows it. Sometimes one runs off."),
            HowToPlayScreen.Line("Tired dogs rest while you stay in one place. If you run, they stay behind. Go back for them, or they find you later."),
            HowToPlayScreen.Line("Hiding is still the safest. Fight when you can't.", Style.Whistle)));
        Add(box);
        Choice("Next: villages, drink and rides", next);
        Choice("Back", done);
    }
}

public sealed partial class HowToPartyScreen(Action next, Action done) : Menu
{
    protected override float Shade => 0.78f;

    protected override void Fill()
    {
        Add(Style.Loose("Villages, drink and rides", 56, Style.Whistle));
        PanelContainer box = Style.Box(40, 18);
        box.AddChild(Style.Column(
            11,
            HowToPlayScreen.Line("Among a village's torches you are safe. E stops there, and the night waits while you choose. Each choice takes its time.", Style.Whistle),
            HowToPlayScreen.Line("Dancing and answering the singer's verses give points. You only carry them until the next village. If he catches you they are lost.", Style.Green),
            HowToPlayScreen.Line("Every host offers a cup. Drink it, or decline with a verse that rhymes and makes sense. Drink never gives points.", Style.Green),
            HowToPlayScreen.Line("Drink blurs your eyes and takes your breath, your time and your balance: you weave, fall, and rustle when you hide. It wears off slowly."),
            HowToPlayScreen.Line("And the more you have drunk, the sooner he comes, and the taller, faster and stronger he is. Or is it your eyes?", Style.Warm),
            HowToPlayScreen.Line("You also get points for each village, for driving him off, and for coming home early. If you don't get home, half of all is lost."),
            HowToPlayScreen.Line("Reales are money. You begin with 40, and find more by the way. Buy a whip first."),
            HowToPlayScreen.Line("Horse: free, for one stretch. Its ears turn toward him. It goes no nearer to him than 60 meters, and at 25 it throws you.", Style.Green),
            HowToPlayScreen.Line("Mule: slower, for two stretches. It throws nobody, but when he is near it won't take a step. Get off and hide.", Style.Green),
            HowToPlayScreen.Line("River boat: leaves once an hour. He can't reach you on the water. It may run onto a sandbank, and then you wait.", Style.Green),
            HowToPlayScreen.Line("Outside a village, E gets off. You can't hide on an animal. Dawn comes at 5:30 AM. There isn't time for everything.", Style.Whistle)));
        Add(box);
        Choice("Next: on the way, and at your door", next);
        Choice("Back", done);
    }
}

public sealed partial class HowToHomeScreen(Action done) : Menu
{
    protected override float Shade => 0.78f;

    protected override void Fill()
    {
        Add(Style.Loose("On the way, and at your door", 56, Style.Whistle));
        PanelContainer box = Style.Box(40, 18);
        box.AddChild(Style.Column(
            11,
            HowToPlayScreen.Line("Each stretch holds one meeting with him, and no two are alike. The night is saved in every village.", Style.Whistle),
            HowToPlayScreen.Line("At an empty hut he may sit counting the bones in his bag. Walk by quietly, or he looks up. When he has gone, E looks inside.", Style.Green),
            HowToPlayScreen.Line("A lost dog whimpers among the trees. The screen says from which side. Find it, and give it an arepa.", Style.Green),
            HowToPlayScreen.Line("Musicians coming home from a joropo (a country dance) may walk with you a while. He keeps away from their lantern. Shift leaves them.", Style.Green),
            HowToPlayScreen.Line("If you have danced, musicians may save you once from his hands on the road. You keep your points, not your whip or chili."),
            HowToPlayScreen.Line("A caño, a deep creek, crosses one stretch: a log on the trail, stones on the road. He may wait on the far side."),
            HowToPlayScreen.Line("Animals call in the night, with a picture where they are. When he is near they fall silent. One bird whistles a little like him.", Style.Green),
            HowToPlayScreen.Line("In a rainstorm you can't see far, and he comes faster. Watch the notes of his whistle."),
            HowToPlayScreen.Line("A bluish light among the trees may hang over treasure. Drunk, you see lights that aren't there, and gold that isn't gold.", Style.Green),
            HowToPlayScreen.Line("Far ahead something may dart by. Shadows can fool you. His whistle never does."),
            HowToPlayScreen.Line("Near home he hurries ahead and sits at your door. Come through the gate and he counts your bones. Drive him off before he finishes.", Style.Whistle),
            HowToPlayScreen.Line("Your dogs, Negro (Blackie) and Canela (Cinnamon), fight beside you there. Bare hands are enough if you answer in time.", Style.Green),
            HowToPlayScreen.Line("A chili bush grows by your fence. Before he finishes counting: the whole home bonus. After: half.")));
        Add(box);
        Choice("Back", done);
    }
}

/// <param name="saved">Where the night is saved.</param>
public sealed partial class PauseScreen(string word, string why, Action resume, Action howToPlay, Action settings, Action title, Action quit, NightSave? saved = null) : Menu
{
    protected override void Fill()
    {
        Add(Style.Loose("Paused", 72, Style.Whistle));
        if (why != "")
            Add(Style.Loose(why, 30, Style.White));
        Choice("Go on", resume);
        Choice("How to play", howToPlay);
        Choice("Settings", settings);
        Choice("Back to the title", title);
        Choice("Quit", quit);
        Add(Style.Loose(saved is null ? "The night is saved when you leave the first village." : $"Saved: {(saved.Departure is null ? "in" : "leaving")} {saved.Where}, {saved.Time}. Continue on the title goes on from there.", 30, Style.White, false));
        Add(Style.Loose($"Map word: {word}", 30, Style.Pale, false));
    }
}

/// <param name="goBack">To an earlier village, if there is one.</param>
/// <param name="place">Among the ten best nights, or null.</param>
public sealed partial class EndScreen(Core.Game game, string word, Action same, Action another, Action title, Action? goBack = null, int? place = null) : Menu
{
    protected override double DeafSeconds => 0.8;

    protected override float Shade => game.Status == GameStatus.Home ? 0.6f : 0.88f;

    protected override string Keys => "← → choose     Enter select     F11 window";

    protected override void Fill()
    {
        (string head, string line) = game.Status switch
        {
            GameStatus.Home => ("YOU ARE HOME", $"Your mother opened the door at {game.Clock.Text}. Negro (Blackie) and Canela (Cinnamon) came in with you."),
            GameStatus.Captured => ("EL SILBÓN HAS YOUR BONES", $"He put them in his bag at {game.Clock.Text}, and walked on."),
            _ when game.HomeCount is not null => ("DAWN", "Day came while he sat at your door. He goes, and you have lost the night."),
            _ => ("DAWN", "He reached your house first."),
        };
        Add(Style.Loose(head, 80, Style.Whistle));
        Add(Style.Loose(line, 38, Style.White));
        if (game.LastTruth != "")
            Add(Style.Loose($"Juan looks into his bag. {game.LastTruth}", 28, Style.Warm));
        var row = new HBoxContainer();
        row.AddThemeConstantOverride("separation", 40);
        // At home, his mother opens the door; otherwise, it is El Silbón's night.
        row.AddChild(new TextureRect
        {
            Texture = GD.Load<Texture2D>(game.Status == GameStatus.Home ? "res://art/home-door.png" : "res://art/silbon-pale.png"),
            ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize,
            StretchMode = TextureRect.StretchModeEnum.KeepAspectCentered,
            CustomMinimumSize = game.Status == GameStatus.Home ? new Vector2(500, 370) : new Vector2(250, 370),
        });
        row.AddChild(Points());
        var map = new MapView { CustomMinimumSize = new Vector2(game.World.Stretches.Count > 2 ? 820 : 720, 370) };
        map.Follow(game.World, game.Player.Position, null, game.Route);
        row.AddChild(map);
        Add(row);
        var choices = new HBoxContainer();
        choices.AddThemeConstantOverride("separation", 20);
        Add(choices);
        if (goBack is not null)
            Choice("Go back to a village", goBack, null, choices, 440);
        Choice("Same road again", same, null, choices, 380);
        Choice("A new road", another, null, choices, 380);
        Choice("Back to the title", title, null, choices, 380);
        if (goBack is not null)
            Add(Style.Loose("This night is kept until a new one leaves its first village. Then that one takes its place.", 28, Style.White, false));
        if (place is { } among)
            Add(Style.Loose(among == 1 ? "YOUR BEST NIGHT YET!" : $"NUMBER {among} OF YOUR TEN BEST NIGHTS", 34, Style.Green));
        Add(Style.Loose($"Map word: {word}", 28, Style.Pale, false));
    }

    /// <summary>Where the points came from.</summary>
    private PanelContainer Points()
    {
        ScoreKeeper score = game.Score;
        var table = new GridContainer { Columns = 2 };
        table.AddThemeConstantOverride("h_separation", 30);
        table.AddThemeConstantOverride("v_separation", 2);
        void Line(string what, int points, Color? color = null, int size = 26)
        {
            foreach ((string text, HorizontalAlignment side) in new[] { (what, HorizontalAlignment.Left), (points.ToString("N0", CultureInfo.InvariantCulture), HorizontalAlignment.Right) })
            {
                Label label = Style.Text(text, size, color ?? Style.White, size > 26);
                label.HorizontalAlignment = side;
                table.AddChild(label);
            }
        }

        Line($"Villages reached: {score.Villages}", score.ForVillages);
        Line($"Driven off: {score.TimesDrivenOff}", score.ForDrivingOff);
        Line("Dances, verses and treasures", score.Kept);
        if (score.Lost > 0)
            Line($"Dances, verses and treasures: {score.Lost:N0} lost", 0, Style.Warm);
        if (score.TimesBack > 0)
            Line($"Went back to a village: {score.TimesBack}", -score.ForGoingBack, Style.Warm);
        if (game.Status == GameStatus.Home)
        {
            Line(game.HomeCount?.IsFinished == true ? "Home: half, for he had counted every bone" : "Home", score.ForHome);
            Line("Time left before dawn", score.ForTime);
        }
        else
        {
            Line("Not home: half is lost", score.Total - Math.Max(0, score.Kept + score.ForVillages + score.ForDrivingOff - score.ForGoingBack), Style.Warm);
        }

        Line("POINTS", score.Total, Style.Whistle, 40);
        PanelContainer box = Style.Box(26, 14);
        box.AddChild(table);
        box.SizeFlagsVertical = Control.SizeFlags.ShrinkCenter;
        return box;
    }
}
