using System.Globalization;
using ElSilbon.Core;
using ElSilbon.Game.Hud;
using ElSilbon.Game.Painting;
using ElSilbon.Game.Screens;
using ElSilbon.Game.Sound;
using ElSilbon.Game.Views;
using Godot;

namespace ElSilbon.Game;

/// <summary>Opens every screen and presses every key, without a window. Run it with --headless -- --smoke.</summary>
public partial class SmokeTest : Node
{
    private static readonly string[] Menus = ["title", "difficulty", "howto", "howto-fight", "howto-party", "howto-home", "pause", "end-home", "end-captured", "end-dawn", "party", "party-late", "cup", "cup-again", "verses", "verses-drunk", "title-saved", "difficulty-saved", "settings", "scores", "scores-none", "about-1", "about-2", "about-3", "about-4", "about-5", "go-back"];
    private static readonly string[] HudSamples = ["hit-pole", "hit-pole-back", "hit-whip", "hit-chili", "hit-behind", "whistle-loud", "whistle-silent", "hidden", "hide-help", "hide-bare", "searching", "map", "map-near", "fight", "fight-sack", "fight-sack-near", "treasure", "treasure-false", "fight-both", "fight-trick", "fight-held", "fight-sack-held", "fight-left", "fight-right", "fight-cat", "dogs", "dogs-behind", "lost-dog", "map-long", "drunk-80", "ride-horse", "ride-horse-behind", "ride-mule", "ride-mule-stands", "ride-boat", "ride-boat-stuck", "fight-drunk", "fight-drunk-sack", "rides", "coins", "cano-trail", "cano-road", "hut", "hut-counting", "musicians", "musicians-horse", "lost-dog-crying", "home-count", "home-fight", "near-30", "storm-trail", "animal-toad", "animal-potoo", "animal-howler", "animal-chachalaca"];
    private readonly List<string> _failures = [];
    private int _checks;

    public override async void _Ready()
    {
        try
        {
            // No check depends on another, so parts can run side by side: --smoke --part screens, play, nights, door or door2, or the name of one check. Without a part, all of them.
            string[] args = OS.GetCmdlineUserArgs();
            int at = Array.IndexOf(args, "--part");
            string part = at >= 0 && at + 1 < args.Length ? args[at + 1] : "";
            (string Part, string Name, Func<Task> Run)[] checks =
            [
                ("screens", nameof(CheckWords), CheckWords), ("screens", nameof(CheckNotices), CheckNotices), ("screens", nameof(CheckJourney), CheckJourney),
                ("screens", nameof(CheckVillage), CheckVillage), ("screens", nameof(CheckRides), CheckRides), ("play", nameof(CheckCrowded), CheckCrowded), ("play", nameof(CheckCounting), CheckCounting), ("play", nameof(CheckSilentNight), AtOnce(CheckSilentNight)),
                ("play", nameof(CheckMouse), CheckMouse), ("play", nameof(CheckCapture), CheckCapture), ("play", nameof(CheckKeys), CheckKeys),
                ("play", nameof(CheckMapStopsNothing), CheckMapStopsNothing), ("play", nameof(CheckShiftShortcuts), AtOnce(CheckShiftShortcuts)), ("play", nameof(CheckSwitchingWindows), CheckSwitchingWindows),
                ("play", nameof(CheckSounds), CheckSounds), ("play", nameof(CheckSettings), CheckSettings), ("play", nameof(CheckKeeping), CheckKeeping), ("play", nameof(CheckTreasures), CheckTreasures), ("play", nameof(CheckPole), CheckPole),
                ("nights", nameof(CheckWholeNights), AtOnce(CheckWholeNights)), ("door", "NightToTheDoor1", () => CheckNightToTheDoor("caño", [EncounterKind.LostDog, EncounterKind.Cano])),
                ("door2", "NightToTheDoor2", () => CheckNightToTheDoor("palma", [EncounterKind.Musicians, EncounterKind.Rainstorm])),
            ];
            // Any other night, to see what it holds: --part word:luna
            checks = part.StartsWith("word:", StringComparison.Ordinal) ? [("", part, () => CheckNightToTheDoor(part[5..], []))]
                : [.. checks.Where(c => part == "" || c.Part == part || c.Name == part)];
            Check(checks.Length > 0, $"there is no part \"{part}\"");
            foreach ((_, string name, Func<Task> run) in checks)
            {
                Say(name);
                await run();
            }
        }
        catch (Exception e)
        {
            _failures.Add(e.ToString());
        }

        foreach (string failure in _failures)
            GD.Print($"SMOKE FAILED: {failure}");
        GD.Print($"SMOKE {(_failures.Count == 0 ? "OK" : "FAILED")}: {_checks} checks, {_failures.Count} failed, .NET {System.Environment.Version}");
        GetTree().Quit(_failures.Count == 0 ? 0 : 1);
    }

    private static Func<Task> AtOnce(Action check) => () =>
    {
        check();
        return Task.CompletedTask;
    };

    /// <summary>So that one can see how far it has come.</summary>
    private void Say(string part) => GD.Print($"smoke: {part}, {_checks} checks and {_failures.Count} failed so far, {Time.GetTicksMsec() / 1000} s");

    private void Check(bool good, string what)
    {
        _checks++;
        if (!good)
            _failures.Add(what);
    }

    private async Task Frames(int count)
    {
        for (int i = 0; i < count; i++)
            await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
    }

    /// <summary>T-SEE-2: size, contrast and place of all words on all screens.</summary>
    private async Task CheckWords()
    {
        // Without a window Godot's own screen is square, so the words get a room of the right shape.
        var room = new SubViewport { Size = new Vector2I(1920, 1080) };
        AddChild(room);
        foreach (string name in Menus)
        {
            Menu menu = Samples.MakeMenu(name)!;
            room.AddChild(menu);
            await Frames(3);
            CheckWordsIn(menu, name);
            CheckNothingCovered(menu, name);
            await Awake(menu);
            Check(menu.Buttons.Any(b => b.IsVisibleInTree() && b.HasFocus()) && (menu is VillageScreen || menu.Buttons[0].HasFocus()), $"{name}: the first choice is not ready for Enter");
            menu.QueueFree();
        }

        foreach (string name in HudSamples)
        {
            var hud = new HudView();
            room.AddChild(hud);
            hud.IsMapOpen = name.StartsWith("map", StringComparison.Ordinal);
            hud.Show(Samples.Make(name)!, 1, settled: true);
            await Frames(3);
            CheckWordsIn(hud, name);
            CheckNothingCovered(hud, name);
            hud.QueueFree();
        }

        // With the largest words about sounds, everything still has its place.
        Preferences.Now = new Settings { Captions = CaptionSize.Larger };
        foreach (string name in HudSamples)
        {
            var hud = new HudView();
            room.AddChild(hud);
            hud.IsMapOpen = name.StartsWith("map", StringComparison.Ordinal);
            hud.Show(Samples.Make(name)!, 1, settled: true);
            await Frames(3);
            CheckWordsIn(hud, name + ", large words");
            CheckNothingCovered(hud, name + ", large words");
            hud.QueueFree();
        }

        Preferences.Now = new Settings();
        room.QueueFree();
    }

    /// <summary>Words of one box never lie on those of another.</summary>
    private void CheckNothingCovered(Node screen, string name)
    {
        Label[] words = [.. screen.FindChildren("*", "Label", true, false).OfType<Label>().Where(l => l.IsVisibleInTree() && l.Text != "")];
        for (int i = 0; i < words.Length; i++)
            for (int k = i + 1; k < words.Length; k++)
                Check(!words[i].GetGlobalRect().Grow(-2).Intersects(words[k].GetGlobalRect().Grow(-2)), $"{name}: \"{words[i].Text}\" lies on \"{words[k].Text}\"");
    }

    /// <summary>
    /// T-HOM-9: at Juan's door there are few boxes, one message, and the middle of the view is free, where he, the house and the dogs are to be seen (ES-027).
    /// </summary>
    private void CheckRoomAtTheDoor(HudView hud, string name)
    {
        Control[] boxes = [.. hud.FindChildren("*", "PanelContainer", true, false).OfType<Control>().Where(c => c.IsVisibleInTree())];
        string all = string.Join(", ", boxes.Select(b => $"{b.GetType().Name} {b.GetGlobalRect()}"));
        Check(boxes.Length <= 7, $"{name}: {boxes.Length} boxes at the door: {all}");
        Vector2 window = hud.GetViewport().GetVisibleRect().Size;
        var middle = new Rect2(window * new Vector2(0.25f, 0.32f), window * new Vector2(0.5f, 0.4f));
        Check(!boxes.Any(b => b.GetGlobalRect().Intersects(middle)), $"{name}: the middle of the view is covered: {all}");
        Check(hud.WhistleWords.Contains("DOOR", StringComparison.Ordinal) || hud.WhistleWords.Contains("HIM", StringComparison.Ordinal) || hud.WhistleWords.Contains("HE ", StringComparison.Ordinal), $"{name}: the line at the bottom says \"{hud.WhistleWords}\"");
        Check(!hud.WhistleWords.Contains("HIDE", StringComparison.Ordinal), $"{name}: there is nowhere to hide, but it says \"{hud.WhistleWords}\"");
    }

    private void CheckWordsIn(Node screen, string name)
    {
        Rect2 window = screen.GetViewport().GetVisibleRect();
        foreach (Control words in screen.FindChildren("*", "Control", true, false).OfType<Control>().Where(c => c is Label or Button or LineEdit && c.IsVisibleInTree()))
        {
            string text = words is Label l ? l.Text : words is Button b ? b.Text : ((LineEdit)words).PlaceholderText;
            int size = words.GetThemeFontSize("font_size");
            Check(size >= Style.SmallestText, $"{name}: \"{text}\" is {size} pixels high");
            Check(window.Grow(0.5f).Encloses(words.GetGlobalRect()), $"{name}: \"{text}\" is at {words.GetGlobalRect()}, outside {window.Size}");
            Color color = words.GetThemeColor(words is LineEdit ? "font_placeholder_color" : "font_color");
            double contrast = Contrast(color, Behind(words));
            Check(contrast >= 4.5, $"{name}: \"{text}\" has a contrast of only {contrast:0.0}");
        }
    }

    /// <summary>The lightest the background can be: a panel with the moon behind it, or the dark edge of the letters.</summary>
    private static Color Behind(Control words)
    {
        if (words is Label && words.GetThemeConstant("outline_size") >= 10)
            return words.GetThemeColor("font_outline_color");
        for (Node? at = words; at is not null; at = at.GetParent())
            if (at is Button || at is PanelContainer)
                return Colors.White.Lerp(new Color(Style.Panel, 1), Style.Panel.A);
        return Colors.White;
    }

    private static double Contrast(Color a, Color b)
    {
        double la = a.SrgbToLinear().Luminance, lb = b.SrgbToLinear().Luminance;
        return (Math.Max(la, lb) + 0.05) / (Math.Min(la, lb) + 0.05);
    }

    /// <summary>Waits until the scene that was asked for is there.</summary>
    private async Task Settle(Journey journey)
    {
        do
            await Frames(1);
        while (journey.IsBusy);
        await Frames(2);
    }

    private async Task Press(Key key, bool down = true)
    {
        Input.ParseInputEvent(new InputEventKey { Keycode = key, PhysicalKeycode = key, Pressed = down });
        Input.FlushBufferedEvents();
        await Frames(2);
    }

    private async Task Tap(Key key)
    {
        await Press(key);
        await Press(key, false);
    }

    private async Task Type(string word)
    {
        foreach (char letter in word)
        {
            var key = (Key)char.ToUpperInvariant(letter);
            Input.ParseInputEvent(new InputEventKey { Keycode = key, PhysicalKeycode = key, Unicode = letter, Pressed = true });
            Input.ParseInputEvent(new InputEventKey { Keycode = key, PhysicalKeycode = key, Pressed = false });
            Input.FlushBufferedEvents();
            await Frames(1);
        }
    }

    /// <summary>T-CTL-1 and T-TEC-2: title, difficulty, night, map, pause and back, by keys alone.</summary>
    private async Task CheckJourney()
    {
        var journey = new Journey();
        AddChild(journey);
        await Settle(journey);
        Check(journey.CurrentMenu is TitleScreen { News: null }, "the game doesn't begin with the title");
        await Tap(Key.Right);
        await Tap(Key.Enter);
        Check(journey.CurrentMenu is HowToPlayScreen, "How to play doesn't open by keys");
        await Tap(Key.Enter);
        Check(journey.CurrentMenu is HowToFightScreen, "the page about fighting doesn't open by keys");
        await Tap(Key.Enter);
        Check(journey.CurrentMenu is HowToPartyScreen, "the page about villages doesn't open by keys");
        await Tap(Key.Enter);
        Check(journey.CurrentMenu is HowToHomeScreen, "the page about the way and the door doesn't open by keys");
        await Tap(Key.Escape);
        Check(journey.CurrentMenu is HowToPartyScreen, "Esc doesn't lead back to the third page");
        await Tap(Key.Escape);
        Check(journey.CurrentMenu is HowToFightScreen, "Esc doesn't lead back to the second page");
        await Tap(Key.Escape);
        Check(journey.CurrentMenu is HowToPlayScreen, "Esc doesn't lead back to the first page");
        await Tap(Key.Escape);
        Check(journey.CurrentMenu is TitleScreen, "Esc doesn't lead back to the title");
        await Tap(Key.Enter);
        Check(journey.CurrentMenu is DifficultyScreen, "Start doesn't ask for the difficulty");
        await Tap(Key.Enter);
        await Settle(journey);
        Check(journey.CurrentMenu is VillageScreen, "the night doesn't start at the party");
        await WalkOn(journey);
        Check(journey.CurrentMenu is null && journey.Night is { Game.Paused: false }, "the night doesn't start");
        await Tap(Key.M);
        Core.Game game = journey.Night!.Game;
        (double minutes, Vec2 place) = (game.Clock.Minutes, game.Player.Position);
        await Press(Key.W);
        await Frames(20);
        await Press(Key.W, false);
        Check(journey.Night.Hud.IsMapOpen, "M doesn't open the map");
        Check(journey.CurrentMenu is null && !game.Paused && game.Clock.Minutes > minutes, "the map stops the night");
        Check(game.Player.Position != place, "Juan can't walk while the map is open");
        await Tap(Key.M);
        Check(!journey.Night.Hud.IsMapOpen && !game.Paused, "M doesn't close the map");
        await Tap(Key.M);
        await Tap(Key.Escape);
        Check(journey.CurrentMenu is null && !journey.Night.Hud.IsMapOpen && !game.Paused, "Esc doesn't close the map");
        await Tap(Key.Escape);
        Check(journey.CurrentMenu is PauseScreen && journey.Night!.Game.Paused, "Esc doesn't pause");
        await Tap(Key.Enter);
        Check(journey.CurrentMenu is null && !journey.Night!.Game.Paused, "Go on doesn't go on");

        // A made-up map word is used once. A typed one is kept.
        string first = journey.Word;
        journey.ShowTitle();
        await Settle(journey);
        // The night can be gone on with now, and a new one is the next choice.
        Check(journey.CurrentMenu!.Buttons[0].Text.StartsWith("Continue", StringComparison.Ordinal), "the title doesn't offer to go on");
        await Tap(Key.Down);
        await Tap(Key.Enter);
        Check(journey.Word != first && journey.Word != "", "Start from the title gives the same map again");
        await Tap(Key.Escape);
        for (int i = 0; i < 4; i++)
            await Tap(Key.Down);
        await Type("luna");
        for (int i = 0; i < 3; i++)
            await Tap(Key.Up);
        await Tap(Key.Enter);
        Check(journey.CurrentMenu is HowToPlayScreen, "the arrow keys don't lead out of the map word");
        await Tap(Key.Escape);
        await Tap(Key.Down);
        await Tap(Key.Enter);
        Check(journey.Word == "luna", $"the typed map word was lost: \"{journey.Word}\"");
        journey.QueueFree();
        await Frames(2);
    }

    /// <summary>T-JRN-13: the same night twice, once with the map open all the time. He comes, whistles and catches just the same.</summary>
    private async Task CheckMapStopsNothing()
    {
        var ends = new List<(double Minutes, Vec2 Player, Vec2 Silbon, int Notes)>();
        foreach (bool map in new[] { false, true })
        {
            var night = new NightScreen(GameOptions.Short("jungle", Difficulty.Normal));
            AddChild(night);
            night.SetProcess(false);
            if (map)
                await Tap(Key.M);
            Check(night.Hud.IsMapOpen == map, "the map isn't as asked");
            int notes = 0;
            AudioStreamPlayer3D? last = null;
            night.Keys.Notice(new InputEventKey { PhysicalKeycode = Key.W, Pressed = true });
            for (int i = 0; i < 12_000 && night.Game.Status == GameStatus.Playing; i++)
            {
                Vec2 here = night.Game.Player.Position;
                double off = Vec2.WrapAngle(here.HeadingTo(night.Game.World.Ahead(here, 14).Place) - night.Game.Player.Heading);
                night.Keys.Notice(new InputEventMouseMotion { Relative = new Vector2((float)(Math.Clamp(off, -0.2, 0.2) / 0.0022), 0) });
                night._Process(0.1);
                if (night.Sounds.LastWhistle != last)
                    notes++;
                last = night.Sounds.LastWhistle;
            }

            ends.Add((night.Game.Clock.Minutes, night.Game.Player.Position, night.Game.Silbon.Position, notes));
            night.QueueFree();
            await Frames(2);
        }

        Check(ends[0].Notes > 20, $"only {ends[0].Notes} notes were whistled");
        Check(ends[0] == ends[1], $"the map changes the night: {ends[0]} without it, {ends[1]} with it");
    }

    /// <summary>Waits until a menu takes keys.</summary>
    private async Task Awake(Menu menu)
    {
        ulong until = Time.GetTicksMsec() + 3000;
        while ((menu.Buttons[0].Disabled || menu is VillageScreen { IsListening: false }) && Time.GetTicksMsec() < until)
            await Frames(1);
        await Frames(1);
    }

    /// <summary>Leaves the village on foot, by keys.</summary>
    private async Task WalkOn(Journey journey)
    {
        var village = (VillageScreen)journey.CurrentMenu!;
        await Awake(village);
        // The host's cup first, and it is drunk with Enter.
        await Tap(Key.Enter);
        await Awake(village);
        village[VillageChoice.Walk].GrabFocus();
        await Tap(Key.Enter);
    }

    /// <summary>T-VIL-10: everything in a village by arrow keys, Enter and mouse, with a pause and another window in between.</summary>
    private async Task CheckVillage()
    {
        var journey = new Journey();
        AddChild(journey);
        await Settle(journey);
        journey.AskDifficulty("jungle");
        journey.StartNight();
        await Settle(journey);
        var village = (VillageScreen)journey.CurrentMenu!;
        NightScreen night = journey.Night!;
        Core.Game game = night.Game;
        // Enter that is still down from the menu before chooses nothing.
        await Tap(Key.Enter);
        Check(game.Village!.IsCupOffered && !night.Hud.Visible, "a key from the menu before drinks the cup, or the signs of the road are still there");
        await Awake(village);

        // The host's cup comes before everything else. Down and Down leads to the verse, and a pause changes nothing.
        Check(village[CupAnswer.Drink].HasFocus() && !village[VillageChoice.Whip].IsVisibleInTree(), "the host doesn't offer a cup");
        CheckWordsIn(village, "the cup");
        CheckNothingCovered(village, "the cup");
        await Tap(Key.Down);
        await Tap(Key.Down);
        Check(village[CupAnswer.Decline].HasFocus(), "the arrow keys don't lead to the verse");
        await Tap(Key.Enter);
        await Frames(2);
        // Enter twice in a hurry: the second isn't an answer.
        await Tap(Key.Enter);
        Check(game.Village!.Verses is { IsDecline: true } && village.Answers.Count == 3 && village.Answers[0].HasFocus(), "no verse is sung");
        Verse sung = game.Village!.Verses!.Now.Sung;
        await Tap(Key.Escape);
        Check(journey.CurrentMenu is PauseScreen, "Esc doesn't pause during the verses");
        await Tap(Key.Enter);
        await Frames(3);
        village = (VillageScreen)journey.CurrentMenu!;
        await Awake(village);
        Check(game.Village!.Verses?.Now.Sung == sung, "a pause changes the verse");
        CheckWordsIn(village, "the verses");
        for (int i = 0; i < game.Village!.Verses!.Now.RightOne; i++)
            await Tap(Key.Down);
        await Tap(Key.Enter);
        await Frames(2);
        Check(village.Says.StartsWith("WELL SAID", StringComparison.Ordinal) && game.Drink.Level == 0 && game.Clock.Text == "7:05 PM" && village[VillageChoice.Dance].HasFocus(), $"the right verse doesn't decline the cup: \"{village.Says}\"");

        // By arrow keys from one to the other.
        await Awake(village);
        await Tap(Key.Right);
        Check(village[VillageChoice.Eat].HasFocus(), "Right doesn't lead from the music to the shop");
        await Tap(Key.Down);
        await Tap(Key.Down);
        Check(village[VillageChoice.Whip].HasFocus(), "Down doesn't lead to the whip");
        await Tap(Key.Enter);
        Check(game.Belongings is { HasWhip: true, Money: 25 } && village.Says == "THE WHIP IS YOURS" && night.Sounds.LastDeed is not null, $"Enter doesn't buy the whip: \"{village.Says}\"");
        await Tap(Key.Enter);
        Check(game.Belongings.Money == 25 && village.Says == "YOU HAVE A WHIP", $"a second whip: \"{village.Says}\"");
        await Tap(Key.Right);
        Check(GetViewport().GuiGetFocusOwner() is Button, "nothing is chosen any more");
        await Click(village[VillageChoice.Cup], true);
        Check(game.Drink.Level == 20 && game.Score.Carried == 0 && game.Clock.Text == "7:20 PM" && village[VillageChoice.Cup].Text.Contains("ONE MORE CUP"), "a click doesn't pour a cup, or it gives points");
        CheckWordsIn(village, "village after a cup");

        // Three verses, by mouse. Two are right.
        await Awake(village);
        await Click(village[VillageChoice.Verses], true);
        for (int round = 1; round <= 3; round++)
        {
            await Awake(village);
            VerseContest verses = game.Village!.Verses!;
            Check(verses.Round == round && village.Answers.Count == verses.Now.Choices.Count, $"verse {round} isn't shown");
            CheckWordsIn(village, $"verse {round}");
            CheckNothingCovered(village, $"verse {round}");
            await Click(village.Answers[round == 2 ? (verses.Now.RightOne + 1) % verses.Now.Choices.Count : verses.Now.RightOne], true);
            Check(village.Says.Contains(round == 2 ? "IT SHOULD BE" : "BIEN DICHO"), $"after verse {round} it says \"{village.Says}\"");
        }

        await Frames(2);
        Check(game.Score.Carried == 200 && village[VillageChoice.Dance].IsVisibleInTree(), "the verses don't end, or don't count");

        // The other window, and Esc.
        night.Notification((int)NotificationWMWindowFocusOut);
        await Frames(2);
        Check(journey.CurrentMenu == village, "another window closes the village");
        await Tap(Key.Escape);
        Check(journey.CurrentMenu is PauseScreen, "Esc doesn't pause in the village");
        await Tap(Key.Enter);
        await Frames(3);
        village = (VillageScreen)journey.CurrentMenu!;
        Check(game.Score.Carried == 200, "a pause changes the village");
        await Awake(village);

        // The dance, by keys, with another window in the middle.
        village[VillageChoice.Dance].GrabFocus();
        await Tap(Key.Enter);
        Check(game.Village!.Dance is not null, "the dance doesn't begin");
        await Frames(2);
        Check(village.Dance.Visible && !village[VillageChoice.Cup].IsVisibleInTree(), "the dance isn't shown");
        CheckWordsIn(village, "dance");
        bool away = false;
        int pressed = 0;
        village.SetProcess(false);
        while (game.Village!.Dance is { } dance)
        {
            village._Process(1 / 60.0);
            if (!away && dance.Time > 4.2)
            {
                away = true;
                night.Notification((int)NotificationWMWindowFocusOut);
                await Frames(2);
                double time = dance.Time;
                Check(journey.CurrentMenu is PauseScreen, "another window doesn't stop the dance");
                await Frames(10);
                Check(dance.Time == time, "the dance goes on in a pause");
                journey.GoOn();
                await Frames(3);
                village = (VillageScreen)journey.CurrentMenu!;
                village.SetProcess(false);
                Check(game.Village.Dance == dance, "after the pause there is another dance");
                for (int i = 0; i < 60; i++)
                    village._Process(1 / 60.0);
                Check(dance.Time == time && village.Dance.How == "GET READY...", "after a pause the dance goes on before the hands are ready");
                for (int i = 0; i < 60 * (VillageScreen.ReadySeconds - 1); i++)
                    village._Process(1 / 60.0);
                continue;
            }

            if (dance.Steps.FirstOrDefault(s => s.Mark is null) is { } step && Math.Abs(step.At - dance.Time) < 0.06)
            {
                Key key = step.Key switch { Answer.StrikeLeft => pressed % 2 == 0 ? Key.Left : Key.A, Answer.StrikeRight => Key.Right, Answer.Duck => Key.S, _ => Key.Up };
                await Tap(key);
                pressed++;
                village._Process(1 / 60.0);
                Check(step.Mark == DanceMark.Great && village.Dance.How.StartsWith("¡ESO!", StringComparison.Ordinal), $"step {pressed} is {step.Mark}, and says \"{village.Dance.How}\"");
            }
        }

        village.SetProcess(true);
        await Frames(3);
        Check(pressed >= 11 && game.Score.Carried >= 200 + 11 * 25, $"{pressed} steps gave {game.Score.Carried - 200} points");
        Check(village[VillageChoice.Dance].IsVisibleInTree() && village.Says.StartsWith("THE DANCE IS OVER", StringComparison.Ordinal), $"after the dance it says \"{village.Says}\"");

        // By boat to the next one, and in again with E.
        await Awake(village);
        village[VillageChoice.Boat].GrabFocus();
        await Tap(Key.Enter);
        Check(journey.CurrentMenu is null && game.Rides.Current is Boat && night.Hud.Visible, "the boat doesn't leave");
        night.SetProcess(false);
        night._Process(0.1);
        Check(night.Hud.Notice.Contains("THE BOAT SETS OFF FOR"), $"nothing says that the boat leaves: \"{night.Hud.Notice}\"");
        Check(night.Sounds.River.Playing, "the water makes no sound");
        while (game.Rides.Current is Boat && game.Status == GameStatus.Playing)
            night._Process(0.1);
        for (int i = 0; i < 3; i++)
            night._Process(0.1);
        Check(night.Hud.Notice.Contains("YOU CARRIED ARE SAFE NOW"), $"nothing says that the points are safe: \"{night.Hud.Notice}\"");
        await Tap(Key.E);
        night._Process(0.1);
        night._Process(0.1);
        await Frames(2);
        Check(journey.CurrentMenu is VillageScreen && game.Village?.Index == 1, "E doesn't stop in the next village");

        // Dawn with the cup in his hand.
        village = (VillageScreen)journey.CurrentMenu!;
        game.Clock.Spend(617 - game.Clock.Minutes);
        await Awake(village);
        night.SetProcess(true);
        village[CupAnswer.Drink].GrabFocus();
        await Tap(Key.Enter);
        await Frames(5);
        Check(journey.CurrentMenu is EndScreen && game.Status == GameStatus.Dawn, "dawn in a village doesn't end the night");
        journey.QueueFree();
        await Frames(2);
    }

    /// <summary>T-MOV-13: each ride through the real screens, on and off, with its picture, words and sound.</summary>
    private async Task CheckRides()
    {
        foreach (VillageChoice ride in new[] { VillageChoice.Horse, VillageChoice.Mule, VillageChoice.Boat })
        {
            NightScreen night;
            for (int i = 0; ; i++)
            {
                night = new NightScreen(new GameOptions($"smoke {i}", Difficulty.Normal, SilbonOn: false));
                if (night.Game.Village![ride].WhyNot is null)
                    break;
                night.Free();
            }

            AddChild(night);
            night.SetProcess(false);
            Core.Game game = night.Game;
            game.Village!.AnswerCup(CupAnswer.Drink);
            game.Village!.Choose(ride);
            night._Process(0.1);
            Check(night.Hud.RideWords.Words != "" && night.Hud.Notice != "", $"{ride}: nothing says that Juan rides");
            Check(night.Sounds.River.Playing == (ride == VillageChoice.Boat) && night.Sounds.River.VolumeDb < -30, $"{ride}: the water is wrong or loud");
            for (int i = 0; i < 200; i++)
            {
                Vec2 here = game.Player.Position;
                double off = Vec2.WrapAngle(here.HeadingTo(game.World.Ahead(here, 18).Place) - game.Player.Heading);
                night.Keys.Notice(new InputEventKey { PhysicalKeycode = Key.W, Pressed = true });
                night.Keys.Notice(new InputEventMouseMotion { Relative = new Vector2((float)(Math.Clamp(off, -0.2, 0.2) / 0.0022), 0) });
                night._Process(0.1);
            }

            await Frames(1);
            CheckWordsIn(night.Hud, $"{ride}");
            CheckNothingCovered(night.Hud, $"{ride}");
            night.Stop();
            Check(!night.Sounds.River.Playing, $"{ride}: the water runs in a pause");
            night.GoOn();
            night.Keys.Notice(new InputEventKey { PhysicalKeycode = Key.E, Pressed = true });
            night._Process(0.1);
            Check(game.Rides.Current is null && night.Hud.RideWords.Words == "" && !night.Sounds.River.Playing, $"{ride}: E doesn't get off");
            night._Process(0.1);
            if (ride != VillageChoice.Boat)
                Check(game.Prompt?.StartsWith("E   GET ON", StringComparison.Ordinal) == true, $"{ride}: it doesn't wait");
            night.QueueFree();
            await Frames(2);
        }

        // The ears follow him all the way round.
        var view = new RideView();
        AddChild(view);
        foreach (double ears in new[] { 0.0, 1.5, 3.0, -3.0, -1.5 })
        {
            for (int i = 0; i < 60; i++)
                view.Show(new RidingShown(RideKind.Horse, 5, ears), 1 / 60.0, false);
            Check(Math.Abs(Vec2.WrapAngle(view.EarsTurned - ears)) < 0.01, $"the ears point {view.EarsTurned:0.0} and not {ears:0.0}");
        }

        view.QueueFree();
        await Frames(2);

        // Four messages at once: the points stay.
        var hud = new HudView();
        AddChild(hud);
        hud.Tell(new VillageReached(new Place("El Samán", default, false), 250, 750).Caption!, weight: MessageWeight.Matters);
        foreach (string words in new[] { "A IS BACK", "B IS BACK", "THE HORSE TURNS BACK FOR HOME." })
            hud.Tell(words);
        Check(hud.Notice.Contains("THE 750 YOU CARRIED ARE SAFE NOW"), $"that the points are safe is lost: \"{hud.Notice}\"");
        hud.QueueFree();
        await Frames(2);
    }

    private async Task Click(Button button, bool moveFirst)
    {
        Vector2 at = button.GetViewport().GetFinalTransform() * button.GetGlobalRect().GetCenter();
        if (moveFirst)
            Input.ParseInputEvent(new InputEventMouseMotion { Position = at, GlobalPosition = at, Relative = new Vector2(3, 0) });
        foreach (bool down in new[] { true, false })
        {
            Input.ParseInputEvent(new InputEventMouseButton { ButtonIndex = MouseButton.Left, ButtonMask = down ? MouseButtonMask.Left : 0, Pressed = down, Position = at, GlobalPosition = at });
            Input.FlushBufferedEvents();
            await Frames(1);
        }

        await Frames(2);
    }

    /// <summary>T-SIL-11b: he comes from behind, and still the player sees who it was before the last page.</summary>
    private async Task CheckCapture()
    {
        var night = new NightScreen(GameOptions.Short("jungle", Difficulty.Hard));
        AddChild(night);
        bool ended = false;
        night.Ended += () => ended = true;
        while (night.Game.Status == GameStatus.Playing)
        {
            Vec2 here = night.Game.Player.Position;
            double off = Vec2.WrapAngle(here.HeadingTo(night.Game.World.Ahead(here, 14).Place) - night.Game.Player.Heading);
            night.Keys.Notice(new InputEventKey { PhysicalKeycode = Key.W, Pressed = true });
            night.Keys.Notice(new InputEventMouseMotion { Relative = new Vector2((float)(Math.Clamp(off, -0.2, 0.2) / 0.0022), 0) });
            night._Process(0.1);
        }

        night.SetProcess(false);
        Check(night.Game.Status == GameStatus.Captured && night.Capture is not null && !ended, "capture doesn't show him first");
        double seconds = 0;
        while (!ended && seconds < 20)
        {
            night._Process(0.1);
            seconds += 0.1;
            if (Math.Abs(seconds - 1.5) > 0.04)
                continue;
            await Frames(2);
            Check(night.Capture!.Words == "HE HAS YOU", "capture doesn't say so");
            CheckWordsIn(night.Capture, "capture");
            Check(night.Capture.HisSize > 0.6, $"he fills only {night.Capture.HisSize:P0} of the view");
        }

        Check(ended && seconds is > 9 and < 12, $"the last page came after {seconds:0.0} seconds");
        Check(night.Capture!.Bones.Counted == 10 && night.Sounds.LastDeed is not null, "he doesn't count the bones");
        Check(night.Sounds.LastCount == "count-grunt-3", $"with Juan's bones in his hands he says {night.Sounds.LastCount} last");
        night.QueueFree();
        await Frames(2);
        CheckDogPictures();
        await CheckFight();
    }

    /// <summary>Walks on until he takes hold.</summary>
    private static void WalkIntoHisArms(NightScreen night) => Walk(night, () => night.Game.Fight is not null);

    /// <summary>A night in which he comes this near on the road, and hasn't taken hold yet.</summary>
    private NightScreen Hunted(double near, Action<Core.Game> with)
    {
        for (int i = 0; ; i++)
        {
            var night = new NightScreen(GameOptions.Short(i == 0 ? "jungle" : $"hunted {i}", Difficulty.Normal));
            AddChild(night);
            night.SetProcess(false);
            with(night.Game);
            bool IsNear() => night.Game.Silbon.State == SilbonStateKind.Hunting && night.Game.Silbon.Position.DistanceTo(night.Game.Player.Position) < near;
            Walk(night, () => night.Game.Fight is not null || night.Game.HomeCount is not null || IsNear());
            if ((night.Game.Fight is null && IsNear()) || i == 20)
                return night;
            night.QueueFree();
        }
    }

    /// <param name="takes">Whether to pick up and feed what is there.</param>
    private static void Walk(NightScreen night, Func<bool> until, bool takes = false)
    {
        night.Keys.Notice(new InputEventKey { PhysicalKeycode = Key.W, Pressed = true });
        while (!until() && night.Game.Status == GameStatus.Playing)
        {
            if (takes && night.Game.Prompt is { } prompt && !prompt.Contains("STOP IN"))
                night.Keys.Notice(new InputEventKey { PhysicalKeycode = Key.E, Pressed = true });
            Vec2 here = night.Game.Player.Position;
            double off = Vec2.WrapAngle(here.HeadingTo(night.Game.World.Ahead(here, 14).Place) - night.Game.Player.Heading);
            night.Keys.Notice(new InputEventMouseMotion { Relative = new Vector2((float)(Math.Clamp(off, -0.2, 0.2) / 0.0022), 0) });
            night._Process(0.1);
        }

        night.Keys.Forget();
    }

    /// <summary>T-FIG-11: a whole fight by the keys and a click, with a pause in it, and what the screen says meanwhile.</summary>
    private async Task CheckFight()
    {
        // Near enough on the road that the fight isn't at Juan's door.
        NightScreen night = Hunted(8, _ => { });
        bool paused = false;
        night.PauseWanted += _ => paused = true;
        night.Hud.IsMapOpen = true;
        WalkIntoHisArms(night);
        Core.Game game = night.Game;
        Check(game.Fight is not null && night.Hud.Fight.Visible && !night.Hud.IsMapOpen, "the fight isn't shown, or the map stays open in it");
        await Tap(Key.M);
        Check(!night.Hud.IsMapOpen, "M opens the map in a fight");

        Check(night.HasPointer, "there is no pointer to click with in a fight");
        int right = 0, quiet = 0;
        bool wrong = false, soon = false;
        var met = new HashSet<AttackKind>();
        for (int i = 0; i < 60 * 150 && game.Fight is not null; i++)
        {
            night._Process(1 / 60.0);
            if (game.Fight is not { } fight)
                break;
            string where = fight.Now switch
            {
                { Wanted: Answer.StrikeLeft } => "← LEFT", { Wanted: Answer.StrikeRight } => "RIGHT →", { Wanted: Answer.Duck } => "↓ DUCK", { Wanted: Answer.Push } => "↑ PUSH",
                { IsFirst: true } => "WAIT", _ => "",
            };
            Check(night.Hud.Fight.Where == where, $"{fight.Now} is shown as \"{night.Hud.Fight.Where}\"");
            // He keeps his courage until every kind of attack has been seen.
            if (met.Count < 4 || !wrong || !soon)
                game.Silbon.TakeHeart(1);
            quiet = fight.Now is null ? quiet + 1 : 0;
            // Once, between two attacks, there is a blow at nothing.
            if (!soon && right >= 3 && quiet == 25)
            {
                await Tap(Key.Left);
                night._Process(1 / 60.0);
                soon = night.Hud.Fight.Blow.StartsWith("TOO SOON!", StringComparison.Ordinal);
                Check(soon, $"a blow at nothing says \"{night.Hud.Fight.Blow}\"");
                continue;
            }

            if (fight.Now is not { } attack || fight.Reach < 0.4)
                continue;
            if (met.Add(attack.Kind))
            {
                double grip = fight.Grip, reach = fight.Reach;
                paused = false;
                await Tap(Key.Escape);
                Check(paused, "Esc doesn't pause in a fight");
                night.Stop();
                for (int k = 0; k < 60; k++)
                    night._Process(0.1);
                Check(fight.Grip == grip && fight.Reach == reach && !night.Hud.Visible, $"the fight goes on in a pause, at {attack.Kind}");
                night.GoOn();
                Check(night.Hud.Visible && night.HasPointer, "after a pause the fight isn't there");
            }

            // A trick is left alone.
            if (attack.Wanted is not { } wanted)
                continue;
            double before = game.Silbon.Courage, gripBefore = fight.Grip;
            if (!wrong && right >= 2)
            {
                await Tap(wanted == Answer.StrikeLeft ? Key.Right : Key.Left);
                night._Process(1 / 60.0);
                wrong = true;
                Check(night.Hud.Fight.Blow.Length > 12 && fight.Grip > gripBefore + 10, $"a wrong answer says \"{night.Hud.Fight.Blow}\"");
                continue;
            }

            (Key arrow, Key letter, Vector2 way) = wanted switch
            {
                Answer.StrikeLeft => (Key.Left, Key.A, new Vector2(0.2f, 0.45f)), Answer.StrikeRight => (Key.Right, Key.D, new Vector2(0.8f, 0.55f)),
                Answer.Duck => (Key.Down, Key.S, new Vector2(0.55f, 0.8f)), _ => (Key.Up, Key.W, new Vector2(0.45f, 0.2f)),
            };
            switch (right % 3)
            {
                case 0:
                    Input.ParseInputEvent(new InputEventKey { Keycode = arrow, PhysicalKeycode = arrow, Pressed = true });
                    // Held down, it repeats, and still counts once.
                    Input.ParseInputEvent(new InputEventKey { Keycode = arrow, PhysicalKeycode = arrow, Pressed = true, Echo = true });
                    Input.ParseInputEvent(new InputEventKey { Keycode = arrow, PhysicalKeycode = arrow, Pressed = false });
                    break;
                case 1:
                    await Tap(letter);
                    break;
                default:
                    Vector2 at = GetViewport().GetFinalTransform() * (GetViewport().GetVisibleRect().Size * way);
                    Input.ParseInputEvent(new InputEventMouseButton { ButtonIndex = MouseButton.Left, ButtonMask = MouseButtonMask.Left, Pressed = true, Position = at, GlobalPosition = at });
                    Input.ParseInputEvent(new InputEventMouseButton { ButtonIndex = MouseButton.Left, Pressed = false, Position = at, GlobalPosition = at });
                    break;
            }

            Input.FlushBufferedEvents();
            night._Process(1 / 60.0);
            right++;
            double taken = attack.Kind switch { AttackKind.Hand => game.Balance.WhipCourage, AttackKind.Sack => game.Balance.DuckCourage, _ => game.Balance.PushCourage };
            Check(Math.Abs(Math.Max(0, before - taken) - game.Silbon.Courage) < 0.5, $"answer {right} to {attack.Kind} took {before - game.Silbon.Courage:0.0} courage");
            string said = attack.Kind switch { AttackKind.Hand => "HIT!", AttackKind.Sack => "YOU DUCK UNDER HIS BAG OF BONES!", _ => "YOU PUSH HIM BACK!" };
            Check(game.Fight is null || night.Hud.Fight.Blow == said, $"answer {right} to {attack.Kind} says \"{night.Hud.Fight.Blow}\"");
        }

        Check(met.Count == 4 && wrong && soon && right >= 11, $"{right} right answers, met {string.Join(", ", met)}, wrong {wrong}, too soon {soon}");
        Check(!night.HasPointer, "the pointer stays after the fight");
        Check(game.Status == GameStatus.Playing && night.Hud.Notice.StartsWith("YOU DROVE HIM OFF!", StringComparison.Ordinal), $"he isn't driven off: {game.Status}, \"{night.Hud.Notice}\"");
        Check(!night.Hud.Fight.Visible, "the fight stays on the screen");
        night.QueueFree();
        await Frames(2);

        // The last scene can be left early, but not by a key meant for the fight.
        night = new NightScreen(GameOptions.Short("jungle", Difficulty.Hard));
        AddChild(night);
        night.SetProcess(false);
        bool ended = false;
        night.Ended += () => ended = true;
        WalkIntoHisArms(night);
        while (night.Game.Status == GameStatus.Playing)
            night._Process(0.1);
        await Tap(Key.Space);
        night._Process(0.1);
        Check(!ended, "a late Space skips his whole scene");
        for (int i = 0; i < 26; i++)
            night._Process(0.1);
        await Tap(Key.Space);
        night._Process(0.1);
        Check(night.Capture!.Bones.Visible && !ended, "the bones aren't shown, or Space skips them before they are seen");
        CheckWordsIn(night.Capture, "bones");
        for (int i = 0; i < 12; i++)
            night._Process(0.1);
        await Tap(Key.Space);
        night._Process(0.1);
        Check(ended, "Space doesn't go on from the bones");
        night.QueueFree();
        await Frames(2);
    }

    /// <summary>T-FIG-18: with the pole in hand, the screen names its keys, a hit names it, a miss draws it, and 3 without chili says so.</summary>
    private async Task CheckPole()
    {
        NightScreen night = Hunted(8, g => g.Belongings.TakeGarrocha());
        WalkIntoHisArms(night);
        Core.Game game = night.Game;
        FightView view = night.Hud.Fight;
        night._Process(1 / 60.0);
        Check(view.InHand == "GARROCHA IN HAND:  ← → STRIKE WITH IT  (8 LEFT)", $"the pole in hand is told as \"{view.InHand}\"");
        Check(!view.Ways.Contains("GARROCHA", StringComparison.Ordinal), $"the pole stands among the other keys: \"{view.Ways}\"");
        await Tap(Key.Key3);
        night._Process(1 / 60.0);
        Check(night.Hud.Notice == "YOU HAVE NO CHILI", $"3 without chili says \"{night.Hud.Notice}\"");
        CheckWordsIn(night.Hud, "the pole in a fight");

        bool hit = false, miss = false;
        for (int i = 0; i < 60 * 60 && game.Fight is { } fight && !(hit && miss); i++)
        {
            night._Process(1 / 60.0);
            if (fight.Now is not { Wanted: { } wanted } || fight.Reach < 0.4)
                continue;
            bool isHand = wanted is Answer.StrikeLeft or Answer.StrikeRight, wrongly = isHand && hit;
            await Tap(wanted switch { Answer.StrikeLeft => wrongly ? Key.Right : Key.Left, Answer.StrikeRight => wrongly ? Key.Left : Key.Right, Answer.Duck => Key.Down, _ => Key.Up });
            night._Process(1 / 60.0);
            if (!isHand)
                continue;
            Check(view.Swung == DefenseKind.Garrocha, $"a {(wrongly ? "miss" : "hit")} with the pole is drawn as {view.Swung}");
            Check(wrongly ? view.Blow.StartsWith("WRONG SIDE!", StringComparison.Ordinal) : view.Blow == "THE POLE HITS HIM!", $"the pole says \"{view.Blow}\"");
            (hit, miss) = (true, wrongly);
        }

        Check(hit && miss, "the pole neither hit nor missed");
        await Tap(Key.Key1);
        night._Process(1 / 60.0);
        Check(view.InHand == "" && view.Ways.Contains("2:  TAKE THE GARROCHA", StringComparison.Ordinal), $"with the whip in hand: \"{view.InHand}\", \"{view.Ways}\"");
        night.QueueFree();
        await Frames(2);
    }

    /// <summary>T-DOG-12: the picture of a dog looks where the dog looks, from wherever it is seen.</summary>
    private void CheckDogPictures()
    {
        var player = new Vec2(0, 0);
        var view = new FiguresView();
        AddChild(view);
        foreach (DogPose pose in new[] { DogPose.Sit, DogPose.Run, DogPose.Point })
            for (int i = 0; i < 48; i++)
            {
                double bearing = i * 0.7, turned = Vec2.WrapAngle(i * Math.PI / 24 + 0.01);
                Vec2 dog = player + Vec2.FromHeading(bearing) * 6;
                (string name, bool mirrored) = DogPainter.Seen(1, pose, turned);
                // The way the painted dog's nose points: away from the eye, and to the right unless it is mirrored.
                double painted = int.Parse(name[(name.LastIndexOf('-') + 1)..], CultureInfo.InvariantCulture) * Math.PI / (DogPainter.Views - 1) * (mirrored ? -1 : 1);
                Check(Math.Abs(Vec2.WrapAngle(painted - turned)) < 0.2, $"a dog turned {turned:0.0} is painted turned {painted:0.0}");
                Check(ResourceLoader.Exists($"res://art/{name}.png"), $"there is no picture {name}");

                view.Show([new DogShown("", 1, DogState.Following, dog, bearing + turned, pose == DogPose.Run ? 5 : 0, IsPointing: pose == DogPose.Point)], [], player, 0.1);
                if (pose != DogPose.Sit)
                    Check(view.PictureOf(0) == (name, mirrored), $"the road shows {view.PictureOf(0)}, not {name} {mirrored}");
            }

        view.QueueFree();
    }

    /// <summary>T-SEE-8: no message is lost because another comes at the same moment, or because the game is paused.</summary>
    private async Task CheckCrowded()
    {
        // The largest words about sounds, three long messages, and an animal and his whistle at the same time.
        Preferences.Now = new Settings { Captions = CaptionSize.Larger };
        var room = new SubViewport { Size = new Vector2I(1920, 1080) };
        AddChild(room);
        string[] messages = [new HeRushesToTheDoor().Caption!, new CountStarted(40).Caption!, "2 CHILI! Throw it at him with 3, when he is near."];
        AnimalHeard heard = Samples.Make("animal-thickknee")!.Heard!;
        foreach (string name in new[] { "whistle-loud", "whistle-silent", "home-count", "home-blow", "storm-trail", "hut-counting", "ride-mule-stands", "searching", "hide-help", "near-30" })
        {
            Shown shown = Samples.Make(name)! with { Heard = name == "storm-trail" || name.StartsWith("home", StringComparison.Ordinal) ? null : heard }; // Near him nothing calls, nor in the rain.
            var hud = new HudView();
            room.AddChild(hud);
            hud.Show(shown, 0.1, settled: true);
            foreach (string message in messages)
                hud.Tell(message);
            hud.Show(shown, 0.1, settled: true);
            await Frames(3);
            CheckWordsIn(hud, name + ", crowded");
            CheckNothingCovered(hud, name + ", crowded");
            if (name.StartsWith("home", StringComparison.Ordinal))
                CheckRoomAtTheDoor(hud, name + ", crowded");
            if (hud.Door.IsVisibleInTree())
                foreach (Label words in hud.FindChildren("*", "Label", true, false).OfType<Label>().Where(l => l.IsVisibleInTree() && l.Text != "" && !hud.Door.IsAncestorOf(l)))
                    Check(!words.GetGlobalRect().Grow(-2).Intersects(hud.Door.GetGlobalRect()), $"{name}, crowded: \"{words.Text}\" at {words.GetGlobalRect()} lies on his picture at {hud.Door.GetGlobalRect()}");
            hud.QueueFree();
        }

        Preferences.Now = new Settings();
        room.QueueFree();
        await Frames(1);
    }

    /// <summary>T-SEE-6: the same stretch of a night with every sound on, and with all off and reduced. The screen tells the same.</summary>
    private void CheckSilentNight()
    {
        var told = new List<string>();
        foreach (Settings settings in new[] { new Settings(), new Settings { Whistle = 0, Animals = 0, Steps = 0, Water = 0, SameInBothEars = true, LowWhistle = true, LessSway = true, LessBlur = true, NoLightning = true } })
        {
            Preferences.Now = settings;
            var night = new NightScreen(GameOptions.Short("jungle", Difficulty.Normal));
            AddChild(night);
            night.SetProcess(false);
            var all = new List<string>();
            for (int i = 0; i < 1500 && night.Game.Status == GameStatus.Playing && night.Game.Fight is null; i++)
            {
                if (night.Game.Village is { } village)
                {
                    village.AnswerCup(CupAnswer.Drink);
                    village.Choose(VillageChoice.Walk);
                    night.GoOn();
                }

                night.Keys.Notice(new InputEventKey { PhysicalKeycode = Key.W, Pressed = true });
                Vec2 here = night.Game.Player.Position;
                double off = Vec2.WrapAngle(here.HeadingTo(night.Game.World.Ahead(here, 14).Place) - night.Game.Player.Heading);
                night.Keys.Notice(new InputEventMouseMotion { Relative = new Vector2((float)(Math.Clamp(off, -0.2, 0.2) / 0.0022), 0) });
                night._Process(0.1);
                string words = $"{night.Hud.Notice}|{night.Hud.AnimalWords}|{night.Hud.WhistleWords}";
                if (all.Count == 0 || all[^1] != words)
                    all.Add(words);
            }

            told.Add(string.Join("\n", all));
            night.Free();
        }

        Preferences.Now = new Settings();
        Check(told[0] == told[1], "with every sound off the screen tells something else");
        foreach (string word in new[] { "WHISTLE", "THE FROGS HAVE GONE QUIET", "to your" })
            Check(told[1].Contains(word, StringComparison.OrdinalIgnoreCase), $"with every sound off nothing says \"{word}\"");
    }

    /// <summary>T-SND-9: he counts aloud at a hut, on the seven notes, from his side, and breaks off to whistle.</summary>
    private async Task CheckCounting()
    {
        Preferences.Now = new Settings();
        var night = new NightScreen(GameOptions.Short("jungle", Difficulty.Normal));
        AddChild(night);
        night.SetProcess(false);
        const System.Reflection.BindingFlags inside = System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance;
        Vec2 here = night.Game.Player.Position, seat = here + Vec2.FromHeading(night.Game.Player.Heading + Math.PI / 2) * 35;
        typeof(Silbon).GetProperty("Position")!.SetValue(night.Game.Silbon, here + new Vec2(900, 0));
        typeof(Silbon).GetMethod("CountAt", inside)!.Invoke(night.Game.Silbon, [here + new Vec2(700, 0), here, 60.0]);
        // Too far away to be seen, he can't be heard counting either: the screen would say nothing of it.
        for (int i = 0; i < 40; i++)
            night._Process(0.1);
        Check(night.Game.Silbon.BonesCounted > 2 && night.Sounds.LastCount is null, $"he is heard counting from 700 m: {night.Sounds.LastCount}");
        typeof(Silbon).GetProperty("Position")!.SetValue(night.Game.Silbon, seat);
        var said = new List<string>();
        bool isTold = true;
        for (int i = 0; i < 260; i++)
        {
            int before = night.Game.Silbon.BonesCounted;
            night._Process(0.1);
            if (night.Game.Silbon.BonesCounted <= before || before == 0)
                continue;
            said.Add(night.Sounds.LastCount ?? "");
            await Frames(1);
            isTold &= night.Hud.FindChildren("*", "Label", true, false).OfType<Label>().Any(l => l.IsVisibleInTree() && l.Text.Contains($"BONES: {night.Game.Silbon.BonesCounted}", StringComparison.Ordinal));
        }

        Check(said.Distinct().Count() >= 14, $"at the hut he counts with only {said.Distinct().Count()} sounds: {string.Join(" ", said)}");
        Check(said.Zip(said.Skip(1)).All(p => p.First != p.Second), "he says the same twice running");
        Check(isTold, "a number that he says isn't on the screen");
        SoundPlayer sounds = night.Sounds;
        Check(sounds.Counting is { Playing: true, VolumeDb: <= -22 and >= -30 }, $"his counting is silent or loud: {sounds.Counting.VolumeDb:0} dB");
        Vector3 off = sounds.Counting.Position - Space.ToGodot(here, sounds.Counting.Position.Y);
        Vector3 wanted = Space.ToGodot(seat, 0) - Space.ToGodot(here, 0);
        Check(off.Normalized().Dot(wanted.Normalized()) > 0.99, "his counting doesn't come from where he sits");

        // One mouth: while he whistles he doesn't count, and nothing covers the whistle.
        sounds.Play(new WhistleNote(0, WhistleLevel.Faint, 0.1, 0), here, 0);
        string? last = sounds.LastCount;
        sounds.CountBone(last == "count-grunt-1" ? 9 : 8, seat, here);
        Check(sounds.LastCount == last, "he counts and whistles at the same time");
        await ToSignal(GetTree().CreateTimer(0.3), SceneTreeTimer.SignalName.Timeout);
        Check(!sounds.Counting.Playing, "his counting goes on over his whistle");
        sounds.Pass(1);
        sounds.CountBone(8, seat, here);
        Check(sounds.LastCount == "count-grunt-1", $"after his whistle he doesn't count on: {sounds.LastCount}");
        Preferences.Now = new Settings { Whistle = 0, SameInBothEars = true };
        sounds.CountBone(9, seat, here);
        Check(sounds.Counting is { VolumeDb: <= -79, PanningStrength: 0 }, "his counting can't be turned off, or one ear hears more of it");
        Preferences.Now = new Settings();
        sounds.Quiet();
        Check(!sounds.Counting.Playing, "he counts on in the pause");
        night.QueueFree();
        await Frames(1);
    }

    private async Task CheckNotices()
    {
        var room = new SubViewport { Size = new Vector2I(1920, 1080) };
        AddChild(room);
        var hud = new HudView();
        room.AddChild(hud);
        hud.Show(Samples.Make("fight-cat")!, 0.1, settled: true);
        hud.Tell("PIMIENTA IS TIRED NOW");
        hud.Tell("YOU DROVE HIM OFF!\nHe will be gone for two minutes.", weight: MessageWeight.Matters);
        Check(hud.Notice == "YOU DROVE HIM OFF!\nHe will be gone for two minutes.", $"what matters isn't alone on the screen: {hud.Notice}");
        hud.Show(Samples.Make("fight-cat")!, 0.1, settled: true);
        await Frames(3);
        CheckWordsIn(hud, "fight with messages");
        CheckNothingCovered(hud, "fight with messages");
        // As many lines as there can be, over the attack whose word stands highest.
        hud.Show(Samples.Make("fight-both")!, 0.1, settled: true);
        hud.Tell("MIEL, RAYO AND PINTO ARE TOO TIRED TO RUN, AND STAY BEHIND.\nThey will find you again.");
        hud.Show(Samples.Make("fight-both")!, 0.1, settled: true);
        await Frames(3);
        Rect2 notice = hud.FindChildren("*", "Label", true, false).OfType<Label>().Single(l => l.IsVisibleInTree() && l.Text == hud.Notice).GetGlobalRect();
        Rect2 push = hud.FindChildren("*", "Label", true, false).OfType<Label>().Single(l => l.IsVisibleInTree() && l.Text == "↑ PUSH").GetGlobalRect();
        Check(!notice.Intersects(push), $"messages {notice} cover the word PUSH {push}");
        for (int i = 0; i < 6; i++)
            hud.Tell($"MESSAGE {i}");
        Check(hud.Notice == "YOU DROVE HIM OFF!\nHe will be gone for two minutes.", $"more than one message: {hud.Notice}");
        for (int i = 0; i < 40; i++)
        {
            hud.Show(Samples.Make("dogs")!, 0.5, settled: true);
            Check(hud.Notice.Split('\n').Length <= 2 && !(hud.Notice.Contains("MESSAGE") && hud.Notice.Contains('\n')), $"more than one message: {hud.Notice}");
        }

        Check(hud.Notice == "", "messages stay for ever");

        // The map lies beside the lists, and not under them.
        hud.IsMapOpen = true;
        hud.Show(Samples.Make("dogs")!, 0.1, settled: true);
        await Frames(3);
        CheckNothingCovered(hud, "map and dogs");
        Rect2 map = hud.FindChildren("*", "PanelContainer", true, false).OfType<MapPanel>().Single().GetGlobalRect();
        foreach (Control list in hud.FindChildren("*", "PanelContainer", true, false).OfType<Control>().Where(c => c is DogsView or BelongingsView))
            Check(!map.Intersects(list.GetGlobalRect()), $"the map {map} lies under {list.GetType().Name} {list.GetGlobalRect()}");
        room.QueueFree();

        // A blow before he takes hold is seen, and a pause keeps the message.
        NightScreen night = Hunted(11.5, g => g.Belongings.AddChili(5));
        night.Keys.Notice(new InputEventKey { PhysicalKeycode = Key.Key3, Pressed = true });
        night._Process(0.05);
        Check(night.Hud.Notice.Contains("CHILI IN HIS EYES! HE CAN'T SEE. RUN OR HIDE!"), $"a hit in the open isn't shown: \"{night.Hud.Notice}\"");
        Check(night.Hud.ShowsCourage, "his courage isn't shown after a hit in the open");
        night.Stop();
        for (int i = 0; i < 100; i++)
            night._Process(0.1);
        night.GoOn();
        night._Process(0.01);
        Check(night.Hud.Notice.Contains("CHILI IN HIS EYES!"), "a pause loses the message");
        for (int i = 0; i < 90; i++)
            night._Process(0.05);
        Check(!night.Hud.ShowsCourage, "his courage stays on screen");
        night.QueueFree();

        // The pole pushes him back, and the screen says so.
        night = Hunted(7.5, g => g.Belongings.TakeGarrocha());
        double Away() => night.Game.Silbon.Position.DistanceTo(night.Game.Player.Position);
        double before = Away();
        night.Keys.Notice(new InputEventKey { PhysicalKeycode = Key.Space, Pressed = true });
        for (int i = 0; i < 30; i++)
            night._Process(1 / 60.0);
        Check(Away() > before + 3 && night.Hud.ShowsCourage && night.Hud.Notice.Contains("HE FALLS BACK"), $"the pole doesn't push him back: {before:0.0} m, then {Away():0.0} m, \"{night.Hud.Notice}\"");
        night.QueueFree();

        // A fight with dogs in it, won: that he was driven off is still the first thing to read.
        int won = 0;
        foreach (string word in new[] { "jungle", "luna", "perro", "camino" })
        {
            night = new NightScreen(GameOptions.Short(word, Difficulty.Easy));
            AddChild(night);
            night.SetProcess(false);
            Walk(night, () => night.Game.Fight is not null, takes: true);
            bool dogs = night.Game.Dogs.Friends.Any(d => d.State == DogState.Attacking);
            for (int i = 0; i < 60 * 40 && night.Game.Fight is not null; i++)
            {
                if (i == 60)
                    night.Keys.Notice(new InputEventKey { PhysicalKeycode = Key.F, Pressed = true });
                if (night.Game.Fight is { Now.Wanted: { } wanted, Reach: > 0.4 })
                    night.Keys.Notice(new InputEventKey
                    {
                        PhysicalKeycode = wanted switch { Answer.StrikeLeft => Key.Left, Answer.StrikeRight => Key.Right, Answer.Duck => Key.Down, _ => Key.Up }, Pressed = true,
                    });
                dogs |= night.Game.Dogs.Friends.Any(d => d.State == DogState.Attacking);
                night._Process(1 / 60.0);
            }

            night._Process(1 / 60.0);
            if (dogs && night.Game.Status == GameStatus.Playing)
                won++;
            Check(night.Game.Status != GameStatus.Playing || night.Hud.Notice.StartsWith("YOU DROVE HIM OFF!", StringComparison.Ordinal), $"{word}: after the fight it says \"{night.Hud.Notice}\"");
            night.QueueFree();
            await Frames(2);
        }

        Check(won > 0, "no fight with dogs was won");
    }

    /// <summary>T-CTL-1c: one click is enough, even when a new screen opens under a mouse that lies still.</summary>
    private async Task CheckMouse()
    {
        var journey = new Journey();
        AddChild(journey);
        await Settle(journey);
        await Click(journey.CurrentMenu!.Buttons[1], true);
        Check(journey.CurrentMenu is HowToPlayScreen, "one click on How to play isn't enough");
        await Click(journey.CurrentMenu!.Buttons[^1], true);
        Check(journey.CurrentMenu is TitleScreen && !journey.IsBusy, "one click on Back doesn't lead back at once");
        await Click(journey.CurrentMenu!.Buttons[0], true);
        Check(journey.CurrentMenu is DifficultyScreen, "one click on Start isn't enough");
        Button normal = journey.CurrentMenu!.Buttons[1];
        Vector2 at = normal.GetViewport().GetFinalTransform() * normal.GetGlobalRect().GetCenter();
        // The menu opened under a mouse that lies still, and the player clicks three times to be sure.
        for (int i = 0; i < 6; i++)
            Input.ParseInputEvent(new InputEventMouseButton { ButtonIndex = MouseButton.Left, ButtonMask = i % 2 == 0 ? MouseButtonMask.Left : 0, Pressed = i % 2 == 0, Position = at, GlobalPosition = at });
        Input.FlushBufferedEvents();
        Check(journey.IsBusy && journey.GetChildren().OfType<Veil>().Any(), "nothing shows at once that the click was taken");
        await Settle(journey);
        Check(journey.CurrentMenu is VillageScreen { Says: var says } && says.StartsWith("Your friend", StringComparison.Ordinal), "one click on Normal isn't enough when the mouse hasn't moved, or it chooses something in the village");
        Check(!journey.GetChildren().OfType<Veil>().Any(), "the waiting words stay");
        journey.ShowTitle();
        await Settle(journey);
        Check(journey.CurrentMenu is TitleScreen && journey.Night is null, "the title doesn't come back after a night");
        Check(journey.GetViewport().GetCamera3D() is not null, "the title has nothing behind it after a night");
        journey.QueueFree();
        await Frames(2);
    }

    /// <summary>T-CTL-1: each key and the mouse do what the list on screen says.</summary>
    private async Task CheckKeys()
    {
        foreach ((Key key, Func<PlayerInput, bool> does, string what) in new (Key, Func<PlayerInput, bool>, string)[]
                 {
                     (Key.W, i => i is { Forward: 1, Pressed: PlayerActions.Push }, "W walks"), (Key.Up, i => i is { Forward: 1, Pressed: PlayerActions.Push }, "Up walks"),
                     (Key.S, i => i is { Forward: -1, Pressed: PlayerActions.Duck }, "S goes back"), (Key.Down, i => i is { Forward: -1, Pressed: PlayerActions.Duck }, "Down goes back"),
                     (Key.A, i => i is { Turn: -1, Pressed: PlayerActions.StrikeLeft }, "A turns left"), (Key.Left, i => i is { Turn: -1, Pressed: PlayerActions.StrikeLeft }, "Left turns left"),
                     (Key.D, i => i is { Turn: 1, Pressed: PlayerActions.StrikeRight }, "D turns right"), (Key.Right, i => i is { Turn: 1, Pressed: PlayerActions.StrikeRight }, "Right turns right"),
                     (Key.Shift, i => i.Run, "Shift runs"),
                     (Key.Space, i => i.Pressed == PlayerActions.Strike, "Space strikes"), (Key.Key1, i => i.Pressed == PlayerActions.Whip, "1 takes the whip"),
                     (Key.Key2, i => i.Pressed == PlayerActions.Garrocha, "2 takes the garrocha"),
                     (Key.Key3, i => i.Pressed == PlayerActions.Chili, "3 throws chili"), (Key.F, i => i.Pressed == PlayerActions.SendDogs, "F sends the dogs"),
                     (Key.E, i => i.Pressed == PlayerActions.Use, "E does what the screen names"),
                 })
        {
            var night = new NightScreen(GameOptions.Short("1", Difficulty.Normal));
            AddChild(night);
            await Frames(1);
            // Otherwise the night reads the key itself.
            night.SetProcess(false);
            await Press(key);
            Check(does(night.Keys.Read()), $"not so: {what}");
            await Press(key, false);
            Check(night.Keys.Read() == default, $"{key} stays down");
            night.QueueFree();
        }

        var turned = new NightScreen(GameOptions.Short("1", Difficulty.Normal));
        AddChild(turned);
        await Frames(1);
        double before = turned.Game.Player.Heading;
        Input.ParseInputEvent(new InputEventMouseMotion { Relative = new Vector2(200, 0) });
        Input.FlushBufferedEvents();
        await Frames(20);
        Check(Vec2.WrapAngle(turned.Game.Player.Heading - before) > 0.3, "moving the mouse right doesn't turn right");
        turned.QueueFree();
    }

    /// <summary>0.13 seconds of a plain tone. The finished game holds no sound files of its own that could be copied.</summary>
    private static void WriteWav(string file)
    {
        const int rate = 22050, samples = rate * 13 / 100;
        using var to = new BinaryWriter(File.Create(file));
        to.Write("RIFF"u8);
        to.Write(36 + samples * 2);
        to.Write("WAVEfmt "u8);
        to.Write(16);
        to.Write((short)1);
        to.Write((short)1);
        to.Write(rate);
        to.Write(rate * 2);
        to.Write((short)2);
        to.Write((short)16);
        to.Write("data"u8);
        to.Write(samples * 2);
        for (int i = 0; i < samples; i++)
            to.Write((short)(8000 * Math.Sin(i * 2 * Math.PI * 440 / rate)));
    }

    /// <summary>T-SND-1: quieter as he nears, by our rules only. T-SND-2: the player's own WAV files.</summary>
    private async Task CheckSounds()
    {
        string folder = Directory.CreateTempSubdirectory("elsilbon").FullName;
        WriteWav(Path.Combine(folder, "whistle-1.wav"));
        File.WriteAllText(Path.Combine(folder, "whistle-2.wav"), new string('x', 500));
        File.WriteAllBytes(Path.Combine(folder, "whistle-3.wav"), []);
        foreach (string name in new[] { "hoof-1", "hoof-2", "coin", "glass", "stamp", "river" })
            Check(ResourceLoader.Exists($"res://sounds/{name}.wav"), $"there is no sound {name}");
        var sounds = new SoundPlayer(folder);
        AddChild(sounds);
        GameBalance b = GameBalance.For(Difficulty.Normal);
        // Seven decibels is a step that anyone notices. The first game had three.
        float last = -12;
        foreach (double distance in new[] { 325.0, 185, 80 })
        {
            WhistleReading heard = WhistleModel.Read(new Vec2(distance, 0), new Vec2(0, 0), 0, b);
            sounds.Play(new WhistleNote(0, heard.Level, heard.Loudness, heard.Bearing), new Vec2(0, 0), 0);
            AudioStreamPlayer3D whistle = sounds.LastWhistle!;
            Check(whistle.VolumeDb is < -19 and > -42, $"the whistle's volume at {distance} m is {whistle.VolumeDb:0} dB");
            Check(whistle.VolumeDb <= last - 6.5, $"the whistle at {distance} m is only {last - whistle.VolumeDb:0.0} dB softer than the step before");
            Check(whistle.Position.X > 9, "the whistle doesn't come from his side");
            Check(whistle.AttenuationModel == AudioStreamPlayer3D.AttenuationModelEnum.Disabled, "Godot changes the loudness by distance");
            last = whistle.VolumeDb;
        }

        sounds.Play(new Footstep(Terrain.Road), new Vec2(0, 0), 0);
        Check(sounds.LastStep!.VolumeDb < -22, $"footsteps are loud: {sounds.LastStep.VolumeDb:0} dB");

        foreach (GameEvent deed in new GameEvent[]
                 {
                     new Struck(DefenseKind.Whip), new Struck(DefenseKind.Garrocha), new Struck(DefenseKind.Chili),
                     new Struck(DefenseKind.Struggle), new DogsGrowl(1), new AttackLanded(new Attack(AttackKind.Hand, Core.Side.Left)), new StruckTooSoon(Answer.StrikeRight),
                 })
        {
            AudioStream? before = sounds.LastDeed?.Stream;
            sounds.Play(deed, new Vec2(0, 0), 0);
            Check(sounds.LastDeed is { Stream: not null, VolumeDb: < -22 } player && player.Stream != before, $"{deed} is silent or loud");
        }

        // The voices of the night: each from its side, well below his whistle, and hushed as soon as he whistles.
        foreach (Animal animal in Animal.All)
        {
            sounds.Play(new AnimalCalls(animal.Kind, new Vec2(80, 0), Direction.Right), new Vec2(0, 0), 0);
            Check(sounds.Animals is { Stream: not null, VolumeDb: <= -23 } voice && voice.Position.X > 9, $"{animal.Spanish} is silent, loud, or on the wrong side");
        }

        // His whistle stops them.
        sounds.Play(new WhistleNote(0, WhistleLevel.Faint, 0.1, 0), new Vec2(0, 0), 0);
        await ToSignal(GetTree().CreateTimer(0.5), SceneTreeTimer.SignalName.Timeout);
        Check(!sounds.Animals.Playing, "an animal calls on over his whistle");
        sounds.LetItRain(1);
        Check(sounds.Rain is { Playing: true, VolumeDb: < -30 }, "the rain is silent or loud");
        sounds.LetItRain(0);
        Check(!sounds.Rain.Playing, "it rains on");
        sounds.Play(new Core.Thunder(), new Vec2(0, 0), 0);
        Check(sounds.Thunder is { Playing: true, VolumeDb: <= -23 }, "the thunder is silent or loud");
        sounds.TryMusic();
        sounds.TryWater();
        Check(!sounds.Harp.Playing, "the harp plays on while the river is tried");
        await ToSignal(GetTree().CreateTimer(2.5), SceneTreeTimer.SignalName.Timeout);
        sounds.StartHarp(3);
        Check(sounds.Harp is { Playing: true, VolumeDb: <= -23 } && sounds.HarpAt is >= 2.9 and < 4, "the harp is silent, loud, or begins somewhere else");
        sounds.Quiet();
        Check(!sounds.Harp.Playing && !sounds.Thunder.Playing, "a pause isn't quiet");

        // Everything off: nothing sounds. And what one asked for in place of it does.
        Preferences.Now = new Settings { Whistle = 0, Animals = 0, Steps = 0, Water = 0 };
        sounds.Play(new WhistleNote(0, WhistleLevel.Loud, 1, 0), new Vec2(0, 0), 0);
        sounds.Play(new AnimalCalls(AnimalKind.Toad, new Vec2(80, 0), Direction.Right), new Vec2(0, 0), 0);
        sounds.Play(new Footstep(Terrain.Road), new Vec2(0, 0), 0);
        sounds.Do("whip");
        sounds.LetItRain(1);
        sounds.StartHarp(0);
        foreach ((string what, float volume) in new[] { ("whistle", sounds.LastWhistle!.VolumeDb), ("toad", sounds.Animals.VolumeDb), ("step", sounds.LastStep!.VolumeDb), ("whip", sounds.LastDeed!.VolumeDb), ("rain", sounds.Rain.VolumeDb), ("harp", sounds.Harp.VolumeDb) })
            Check(volume <= -79, $"the {what} is off and still has {volume:0} dB");
        Preferences.Now = new Settings { Whistle = 7, SameInBothEars = true, LowWhistle = true };
        sounds.Play(new WhistleNote(4, WhistleLevel.Loud, 1, 1), new Vec2(0, 0), 0);
        Check(Math.Abs(sounds.LastWhistle.VolumeDb - -11) < 0.1, $"two steps louder is {sounds.LastWhistle.VolumeDb:0} dB");
        Check(sounds.LastWhistle.PanningStrength == 0, "one ear hears more than the other");
        Check(sounds.LastWhistle.Stream == sounds.SoundCalled("whistle-low-5"), "the whistle isn't lower");
        Preferences.Now = new Settings();
        sounds.Quiet();

        double LengthOf(string name) => sounds.SoundCalled(name).GetLength();
        Check(Math.Abs(LengthOf("whistle-1") - 0.13) < 0.02, "the player's own WAV isn't used");
        Check(Math.Abs(LengthOf("whistle-2") - 0.45) < 0.02, "a broken WAV isn't passed over");
        Check(Math.Abs(LengthOf("whistle-3") - 0.45) < 0.02, "an empty WAV isn't passed over");
        sounds.QueueFree();
        Directory.Delete(folder, true);
    }

    /// <summary>T-SEE-6: every setting by keys and by mouse, and what each does.</summary>
    private async Task CheckSettings()
    {
        Settings? kept = null;
        var screen = new SettingsScreen(s => kept = s, () => { }) { Back = () => { } };
        AddChild(screen);
        await Frames(3);
        (string Name, Func<Settings, object> Of)[] rows =
        [
            ("whistle", s => s.Whistle), ("animals", s => s.Animals), ("steps", s => s.Steps), ("water", s => s.Water), ("both ears", s => s.SameInBothEars), ("lower whistle", s => s.LowWhistle),
            ("captions", s => s.Captions), ("sway", s => s.LessSway), ("blur", s => s.LessBlur), ("lightning", s => s.NoLightning),
        ];
        Check(screen.FindChildren("*", "Button", true, false).OfType<Button>().All(b => b.Disabled), "the second of two clicks on Settings changes a setting");
        await Awake(screen);
        Check(screen.FindChildren("*", "Button", true, false).OfType<Button>().All(b => !b.Disabled), "a setting stays deaf");
        Check(screen.Buttons.Count == rows.Length + 1, $"there are {screen.Buttons.Count - 1} settings");
        for (int i = 0; i < rows.Length; i++)
        {
            Check(screen.Buttons[i].HasFocus(), $"the arrow keys don't lead to {rows[i].Name}");
            object before = rows[i].Of(Preferences.Now);
            string words = screen.Buttons[i].Text;
            await Tap(Key.Right);
            Check(!rows[i].Of(Preferences.Now).Equals(before) && kept == Preferences.Now && screen.Buttons[i].Text != words, $"the right arrow doesn't change {rows[i].Name}");
            await Tap(Key.Left);
            Check(rows[i].Of(Preferences.Now).Equals(before) && screen.Buttons[i].Text == words, $"the left arrow doesn't change {rows[i].Name} back");
            await Tap(Key.Enter);
            Check(!rows[i].Of(Preferences.Now).Equals(before), $"Enter doesn't change {rows[i].Name}");
            await Click(screen.Buttons[i].GetParent().GetChild<Button>(1), true);
            Check(rows[i].Of(Preferences.Now).Equals(before), $"a click doesn't change {rows[i].Name} back");
            await Click(screen.Buttons[i].GetParent().GetChild<Button>(2), true);
            Check(!rows[i].Of(Preferences.Now).Equals(before), $"a click doesn't change {rows[i].Name}");
            await Tap(Key.Down);
        }

        Check(screen.Buttons[^1].HasFocus(), "the arrow keys don't lead to Back");
        Check(Preferences.Now == new Settings { Whistle = 6, Animals = 6, Steps = 6, Water = 6, SameInBothEars = true, LowWhistle = true, Captions = CaptionSize.Large, LessSway = true, LessBlur = true, NoLightning = true }, $"the settings are {Preferences.Now}");
        for (int i = 0; i < 12; i++)
            await Tap(Key.Up);
        for (int i = 0; i < 8; i++)
            await Tap(Key.Left);
        Check(Preferences.Now.Steps is 0 or 6 && Preferences.Now is { Whistle: >= 0, Animals: >= 0, Water: >= 0 }, "a volume goes below nothing");
        screen.QueueFree();
        await Frames(2);

        // Everything off and reduced: each warning is still there to be read.
        foreach ((string sample, string words) in new[] { ("whistle-loud", "LOUD"), ("whistle-silent", "THE WHISTLE HAS STOPPED"), ("storm-trail", "TRUENO"), ("animal-toad", "SAPO") })
        {
            Shown shown = Samples.Make(sample)!;
            var texts = new List<string>();
            foreach (Settings settings in new[] { new Settings(), new Settings { Whistle = 0, Animals = 0, Steps = 0, Water = 0, LessSway = true, LessBlur = true, NoLightning = true, SameInBothEars = true } })
            {
                Preferences.Now = settings;
                var hud = new HudView();
                AddChild(hud);
                hud.Show(shown, 1, settled: true);
                await Frames(2);
                texts.Add(string.Join("|", hud.FindChildren("*", "Label", true, false).OfType<Label>().Where(l => l.IsVisibleInTree()).Select(l => l.Text)));
                hud.QueueFree();
            }

            Check(texts[0] == texts[1] && texts[0].Contains(words, StringComparison.OrdinalIgnoreCase), $"{sample}: with everything off the screen says \"{texts[1]}\", not \"{texts[0]}\"");
        }

        Shown storm = Samples.Make("storm-lightning")! with { Drunk = 80 };
        foreach (bool isLess in new[] { false, true })
        {
            Preferences.Now = new Settings { NoLightning = isLess, LessBlur = isLess, LessSway = isLess };
            var view = new NightView(storm.World, storm.Jungle);
            AddChild(view);
            view.Show(storm, 1, settled: true);
            Check(SceneView.WeatherNow.Flash > 0 != isLess, $"lightning, no lightning {isLess}: {SceneView.WeatherNow}");
            Check(view.Scene.Sky.HasBolt != isLess, $"a bolt, no lightning {isLess}: {view.Scene.Sky.HasBolt}");
            float tilt = Math.Abs(view.Scene.Eye.Rotation.Z);
            Check(isLess ? tilt < 0.015 : tilt > 0.03, $"the view tilts by {tilt:0.000}, less sway {isLess}");
            view.QueueFree();
            await Frames(2);
        }

        Haze full = Haze.Of(80);
        Check(full.Less() is var less && less.Soft < full.Soft / 2 && less.Double < full.Double / 2 && less.Soft > 0, "less blur isn't less, or none at all");
        Preferences.Now = new Settings();
        SceneView.SetSky(0, 0);
    }

    /// <summary>T-TRE-8: a treasure, its bluish light, what Juan thinks of it, the toad and the shadow, as they are drawn.</summary>
    private async Task CheckTreasures()
    {
        Shown jar = Samples.Make("treasure")!;
        foreach (double drunk in new[] { 0.0, 60 })
        {
            Shown now = jar with { Drunk = drunk };
            var view = new NightView(now.World, now.Jungle);
            AddChild(view);
            view.Show(now, 1, settled: true);
            int there = now.Finds.Count(f => !f.IsInHut && (f.Treasure is not { IsFalse: true } || drunk >= 50));
            Check(view.FiguresShown.FindsSeen == there, $"at {drunk} drunk {view.FiguresShown.FindsSeen} finds are drawn, not {there}");
            view.QueueFree();
            await Frames(2);
        }

        Shown hops = Samples.Make("toad")!;
        var scene = new NightView(hops.World, hops.Jungle);
        AddChild(scene);
        scene.Show(hops, 1, settled: true);
        Check(scene.FiguresShown.SeesToad, "the toad is not drawn");
        scene.Show(hops with { Toad = null }, 1, settled: true);
        Check(!scene.FiguresShown.SeesToad, "the toad stays");
        scene.QueueFree();

        var hud = new HudView();
        AddChild(hud);
        hud.Show(Samples.Make("treasure-false")!, 1, settled: true);
        Check(Says(hud, "JUAN THINKS: 2,000 POINTS") && Says(hud, "POINTS 700"), "what Juan thinks isn't apart from his points");
        hud.Show(jar, 1, settled: true);
        Check(!Says(hud, "JUAN THINKS") && Says(hud, "TAKE THE GOLD"), "the panel of a sober Juan is wrong");
        hud.QueueFree();
        await Frames(2);

        // Through the real game: a drunk man takes it, goes home, and the last page tells what it was.
        Core.Game game = Samples.WithFalseGold();
        var end = new EndScreen(game, "palma", () => { }, () => { }, () => { });
        AddChild(end);
        await Frames(3);
        Check(game.LastTruth != "" && Says(end, game.LastTruth), $"the last page doesn't tell what it was: \"{game.LastTruth}\"");
        end.QueueFree();
        await Frames(2);
    }

    private static bool Says(Node screen, string words) => screen.FindChildren("*", "Label", true, false).OfType<Label>().Any(l => l.IsVisibleInTree() && l.Text.Contains(words, StringComparison.Ordinal));

    /// <summary>T-SAV-1, 2 and 3 on the screens: going on, going back, the best nights and a damaged file.</summary>
    private async Task CheckKeeping()
    {
        const System.Reflection.BindingFlags inside = System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance;
        string folder = Directory.CreateTempSubdirectory("elsilbon").FullName;
        async Task<Journey> Open()
        {
            var fresh = new Journey(new Shelf(folder));
            AddChild(fresh);
            await Settle(fresh);
            return fresh;
        }

        async Task Close(Journey old)
        {
            old.QueueFree();
            await Frames(3);
        }

        Journey journey = await Open();
        // Settings, the best nights and the legend, by keys.
        await Tap(Key.Down);
        await Tap(Key.Enter);
        Check(journey.CurrentMenu is SettingsScreen, "Settings doesn't open by keys");
        await Awake(journey.CurrentMenu!);
        await Tap(Key.Left);
        await Tap(Key.Escape);
        Check(journey.CurrentMenu is TitleScreen && Preferences.Now.Whistle == 4, "Esc doesn't lead back from the settings");
        await Tap(Key.Down);
        await Tap(Key.Right);
        await Tap(Key.Enter);
        Check(journey.CurrentMenu is ScoresScreen, "The best nights doesn't open by keys");
        await Tap(Key.Enter);
        await Tap(Key.Down);
        await Tap(Key.Down);
        await Tap(Key.Enter);
        for (int i = 1; i < AboutScreen.PageCount; i++)
        {
            Check(journey.CurrentMenu is AboutScreen, $"there is no page {i} about the legend");
            await Tap(Key.Enter);
        }

        Check(journey.CurrentMenu is AboutScreen last && last.FindChildren("*", "Label", true, false).OfType<Label>().Any(l => l.Text.Contains("Permission is hereby granted", StringComparison.Ordinal)), "Godot's license isn't on the last page");
        for (int i = 0; i < AboutScreen.PageCount; i++)
            await Tap(Key.Escape);
        Check(journey.CurrentMenu is TitleScreen, "Esc doesn't lead back from the pages about the legend");

        // A night, left in the middle and gone on with after the game was closed.
        await Tap(Key.Enter);
        await Tap(Key.Down);
        await Tap(Key.Enter);
        await Settle(journey);
        Check(journey.CurrentMenu is VillageScreen { Harp: { Plays: true, Shown.Count: > 0 } }, "no note rises from the harp");
        await WalkOn(journey);
        await Frames(5);
        string word = journey.Word;
        Check(File.Exists(Path.Combine(folder, "night.json")), "the night isn't saved when Juan leaves");
        await Tap(Key.Escape);
        Check(journey.CurrentMenu is PauseScreen, "Esc doesn't pause");
        await Tap(Key.Down);
        await Tap(Key.Down);
        await Tap(Key.Enter);
        Check(journey.CurrentMenu is SettingsScreen, "Settings doesn't open from the pause");
        await Tap(Key.Escape);
        Check(journey.CurrentMenu is PauseScreen, "Esc doesn't lead back from the settings to the pause");
        await Close(journey);
        Preferences.Now = new Settings();
        journey = await Open();
        Check(Preferences.Now.Whistle == 4, "the settings weren't kept");
        await Tap(Key.Enter);
        await Settle(journey);
        Check(journey is { CurrentMenu: null, Night: not null } && journey.Word == word, "Continue doesn't go on with the night");

        // On to the first village, and there the night ends.
        void Arrive(int village)
        {
            Core.Game at = journey.Night!.Game;
            typeof(Player).GetMethod("StepTo", inside)!.Invoke(at.Player, [at.World.Places[village].Position + new Vec2(3, 3), 0.0]);
        }

        Arrive(1);
        await Frames(5);
        Core.Game game = journey.Night!.Game;
        Check(game.Score.Villages == 1, "the village isn't reached");
        typeof(Core.Game).GetMethod("End", inside)!.Invoke(game, [GameStatus.Dawn]);
        await Frames(3);
        await Awake(journey.CurrentMenu!);
        Check(journey.CurrentMenu is EndScreen && journey.CurrentMenu.Buttons.Count == 4, "the end doesn't offer to go back");
        Check(Says(journey.CurrentMenu!, "takes its place"), "nothing says that a new night takes the place of this one");
        await Tap(Key.Enter);
        Check(journey.CurrentMenu is GoBackScreen { Buttons.Count: 2 }, "the villages to go back to aren't there");
        Check(journey.CurrentMenu!.Buttons[0].Disabled, "the second of two clicks pays for going back");
        await Awake(journey.CurrentMenu);
        await Tap(Key.Enter);
        await Settle(journey);
        Check(journey.CurrentMenu is VillageScreen && journey.Night!.Game.Score is { TimesBack: 1, Total: 0 }, "Juan isn't back in the village");
        journey.ShowTitle();
        await Settle(journey);
        Check(new Shelf(folder).Get<ScoreTable>("scores")?.Best(Difficulty.Normal) is [{ IsHome: false, Points: > 0 } line] && line.Word == word, "the night isn't among the best");

        // A new night that ends before Juan has left the first village takes nothing away.
        await Tap(Key.Down);
        await Tap(Key.Enter);
        await Tap(Key.Down);
        await Tap(Key.Enter);
        await Settle(journey);
        Check(journey.CurrentMenu is VillageScreen && journey.Night!.Game.Score.TimesBack == 0, "Start doesn't begin a new night");
        typeof(Core.Game).GetMethod("End", inside)!.Invoke(journey.Night!.Game, [GameStatus.Dawn]);
        journey.GoOn();
        await Frames(3);
        Check(new Shelf(folder).Get<NightFile>("night") is { Newest.Farthest: 1 }, "dawn in the first village takes the older night away");
        journey.ShowTitle();
        await Settle(journey);

        // Caught: whoever closes the game while he counts the bones pays all the same.
        await Tap(Key.Enter);
        await Settle(journey);
        Check(journey.CurrentMenu is VillageScreen, "Continue doesn't lead into the village");
        typeof(Core.Game).GetMethod("End", inside)!.Invoke(journey.Night!.Game, [GameStatus.Captured]);
        journey.GoOn();
        await Frames(3);
        Check(journey.CurrentMenu is null && new Shelf(folder).Get<NightFile>("night") is { IsOver: true, Departure: null }, "closing the game after a capture brings Juan back for nothing");
        await Close(journey);
        journey = await Open();
        Check(journey.CurrentMenu!.Buttons[0].Text.Contains("It costs", StringComparison.Ordinal), "the title doesn't say what going on costs");

        // Home: the night is over for good.
        await Tap(Key.Enter);
        await Settle(journey);
        Check(journey.CurrentMenu is VillageScreen && journey.Night!.Game.Score.TimesBack == 2, "Continue after a capture doesn't lead back into the village");
        game = journey.Night!.Game;
        typeof(Core.Game).GetMethod("End", inside)!.Invoke(game, [GameStatus.Home]);
        journey.GoOn();
        await Frames(3);
        await Awake(journey.CurrentMenu!);
        Check(journey.CurrentMenu is EndScreen { Buttons.Count: 3 } && !File.Exists(Path.Combine(folder, "night.json")), "the night isn't over at home");
        await Close(journey);

        foreach (string bad in new[] { "{\"Id\":\"x\",\"Arrivals\":{", "" })
        {
            File.WriteAllText(Path.Combine(folder, "night.json"), bad);
            File.WriteAllText(Path.Combine(folder, "settings.json"), bad);
            journey = await Open();
            Check(journey.CurrentMenu is TitleScreen title && title.Buttons[0].Text == "Start", "a damaged night can be gone on with");
            Check(journey.CurrentMenu is TitleScreen { News: { } news } && news.Contains("saved night", StringComparison.Ordinal) && news.Contains("settings", StringComparison.Ordinal), "nobody tells the player that two files were damaged");
            Check(Preferences.Now == new Settings(), "damaged settings are used");
            await Close(journey);
        }

        Check(Directory.GetFiles(folder, "*.damaged-*.json").Length == 4, "the damaged files weren't set aside");
        Preferences.Now = new Settings();
        Directory.Delete(folder, true);
    }

    /// <summary>Walks whole nights through the real screens, as fast as they go, to find anything that breaks on the way.</summary>
    private void CheckWholeNights()
    {
        foreach (GameOptions options in new[]
                 {
                     GameOptions.Short("1", Difficulty.Easy, silbonOn: false), GameOptions.Short("jungle", Difficulty.Normal), GameOptions.Short("ñ", Difficulty.Hard),
                     new GameOptions("1", Difficulty.Easy, SilbonOn: false), new GameOptions("jungle", Difficulty.Normal), new GameOptions("luna", Difficulty.Hard),
                 })
        {
            string word = options.SeedText;
            var night = new NightScreen(options);
            bool ended = false;
            string told = "";
            night.Ended += () => ended = true;
            // Every village is tried, and every ride.
            int stops = 0;
            night.VillageWanted += () =>
            {
                VillageStop village = night.Game.Village!;
                village.AnswerCup(stops % 2 == 0 ? CupAnswer.Drink : CupAnswer.Decline);
                while (village.Verses is { } verses)
                    village.AnswerVerse(verses.Now.RightOne);
                foreach (VillageChoice ride in new[] { VillageChoice.Mule, VillageChoice.Horse, VillageChoice.Boat, VillageChoice.Walk }.Skip(stops++ % 2))
                    if (night.Game.Village is not null)
                        village.Choose(ride);
                night.GoOn();
            };
            AddChild(night);
            var stoppedIn = new HashSet<string>();
            for (int i = 0; i < 40_000 && !ended; i++)
            {
                night.Keys.Notice(new InputEventKey { PhysicalKeycode = Key.W, Pressed = true });
                if (night.Game.Prompt?.StartsWith("E   STOP IN", StringComparison.Ordinal) == true && stoppedIn.Add(night.Game.Prompt))
                    night.Keys.Notice(new InputEventKey { PhysicalKeycode = Key.E, Pressed = true });
                Vec2 here = night.Game.Player.Position;
                double off = Vec2.WrapAngle(here.HeadingTo(night.Game.World.Ahead(here, 14).Place) - night.Game.Player.Heading);
                night.Keys.Notice(new InputEventMouseMotion { Relative = new Vector2((float)(Math.Clamp(off, -0.2, 0.2) / 0.0022), 0) });
                night._Process(0.1);
                told += night.Hud.Notice;
            }

            Check(ended, $"the night \"{word}\" never ended");
            Check(options.SilbonOn || told.Contains($"{night.Game.World.Places[1].Name}. You are safe among the torches."), "nothing on screen says that the village is safe");
            Check(options.SilbonOn || night.Game.Status == GameStatus.Home, "nobody hunted, and still Juan didn't get home");
            Check(options is not { StartsAtParty: true, SilbonOn: false } || (stops >= 4 && night.Game.Score.Total > 5000), $"a whole night with {stops} stops gave {night.Game.Score.Total} points");
            night.QueueFree();
        }
    }

    /// <summary>
    /// Stage 4a: whole nights on Easy by the keys, with a whip bought in the first village and every hand answered in time. Each encounter the night deals is met,
    /// and the night ends at the door, won with bare hands, while the screen shows the count.
    /// </summary>
    private async Task CheckNightToTheDoor(string word, EncounterKind[] holds)
    {
        var met = new HashSet<EncounterKind>();
        var night = new NightScreen(new GameOptions(word, Difficulty.Easy));
        Core.Game game = night.Game;
        night.VillageWanted += () =>
        {
            VillageStop village = game.Village!;
            village.AnswerCup(CupAnswer.Decline);
            while (village.Verses is { } verses)
                village.AnswerVerse(verses.Now.RightOne);
            if (!game.Belongings.HasWhip)
                village.Choose(VillageChoice.Whip);
            village.Choose(VillageChoice.Walk);
            night.GoOn();
        };
        // Listening before it is shown: the night begins in the first village.
        AddChild(night);
        night.SetProcess(false);
        string told = "";
        var said = new HashSet<string>();
        bool counted = false, atTheDoor = false, fighting = false, isShown = true, animalSeen = false;
        // At his door each bone is shown as it is counted, in the fight too.
        void CheckTheCount() => isShown &= game.HomeCount is not { } count || (night.Hud.Door.Visible && night.Hud.Door.Counted == count.Counted
            && (count.IsFinished || count.Counted == 0 || night.Hud.Door.Words.Contains(NumberWords.Spanish(count.Counted), StringComparison.OrdinalIgnoreCase)));
        Attack? answered = null;
        var stopped = new HashSet<string>();
        for (int i = 0; i < 400_000 && game.Status == GameStatus.Playing; i++)
        {
            if (game.Fight is { } fight)
            {
                // Let go of W once, as the fight begins; forgetting every frame would forget the answers too.
                if (!fighting)
                    night.Keys.Forget();
                fighting = true;
                night._Process(1 / 60.0);
                if (game.Status == GameStatus.Playing)
                    CheckTheCount();
                if (fight.Now is { Wanted: { } wanted } attack && fight.Reach >= 0.4 && !ReferenceEquals(attack, answered))
                {
                    answered = attack;
                    await Tap(wanted switch { Answer.StrikeLeft => Key.Left, Answer.StrikeRight => Key.Right, Answer.Duck => Key.Down, _ => Key.Up });
                }

                continue;
            }

            fighting = false;
            night.Keys.Notice(new InputEventKey { PhysicalKeycode = Key.W, Pressed = true });
            if (game.Prompt is { } prompt && ((prompt.StartsWith("E   STOP IN", StringComparison.Ordinal) && stopped.Add(prompt)) || prompt.Contains("INSIDE THE HUT", StringComparison.Ordinal)))
                night.Keys.Notice(new InputEventKey { PhysicalKeycode = Key.E, Pressed = true });
            Vec2 here = game.Player.Position;
            double off = Vec2.WrapAngle(here.HeadingTo(game.World.Ahead(here, 14).Place) - game.Player.Heading);
            night.Keys.Notice(new InputEventMouseMotion { Relative = new Vector2((float)(Math.Clamp(off, -0.2, 0.2) / 0.0022), 0) });
            night._Process(0.1);
            told += night.Hud.Notice;
            if (game.Status == GameStatus.Playing)
                CheckTheCount();
            // The real arrival, now and then, when everything has its place.
            if (game.HomeCount is not null && game.Fight is null && game.Status == GameStatus.Playing && i % 5 == 0)
            {
                await Frames(2);
                CheckRoomAtTheDoor(night.Hud, $"the night \"{word}\"");
                CheckNothingCovered(night.Hud, $"the night \"{word}\" at the door");
            }

            if (game.HomeCount is not null && night.Sounds.LastCount is { } word1)
                said.Add(word1);
            animalSeen |= night.Hud.AnimalWords != "";
            if (game.Silbon.State == SilbonStateKind.Counting)
                met.Add(EncounterKind.EmptyHouse);
            if (game.Musicians is not null)
                met.Add(EncounterKind.Musicians);
            if (game.World.Creeks.Any(c => c.IsOnFord(here) || c.IsOnLog(here)))
                met.Add(EncounterKind.Cano);
            if (game.Rain > 0.5)
                met.Add(EncounterKind.Rainstorm);
            counted |= game.HomeCount is { IsCounting: true };
            atTheDoor |= game.Silbon.State == SilbonStateKind.AtTheDoor;
        }

        if (told.Contains("A DOG WHIMPERS", StringComparison.Ordinal))
            met.Add(EncounterKind.LostDog);
        Check(game.Status == GameStatus.Home, $"the night \"{word}\" by the keys ended {game.Status} at {game.Clock.Text}, not at home");
        Check(game.Status != GameStatus.Home || (atTheDoor && counted && told.Contains("HE RUSHES AHEAD OF YOU", StringComparison.Ordinal)), $"the night \"{word}\" ended at home without him at the door and counting");
        Check(said.Count >= 3, $"the night \"{word}\": he counted at the door with {said.Count} different sounds");
        Check(isShown, $"the night \"{word}\": a bone he counted at the door wasn't shown");
        Check(animalSeen && told.Contains("THE FROGS HAVE GONE QUIET", StringComparison.Ordinal), $"the night \"{word}\": no animal was shown, or nothing said that they fell silent");
        night.QueueFree();

        // The same word always brings the same night. (T_ENC_14 counts all kinds over 440 nights.)
        Check(holds.All(met.Contains), $"the night \"{word}\" should hold {string.Join(", ", holds)}, but {string.Join(", ", met)} were met");
        GD.Print($"smoke: whole night by keys, {word}: met {string.Join(", ", met)}");
    }

    private sealed class MadeUpKeyHelp(uint sticky, uint filter) : IKeyHelpSettings
    {
        public Dictionary<KeyHelp, uint> Flags { get; } = new() { [KeyHelp.StickyKeys] = sticky, [KeyHelp.FilterKeys] = filter };

        public uint? Read(KeyHelp help) => Flags[help];

        public bool Write(KeyHelp help, uint flags)
        {
            Flags[help] = flags;
            return true;
        }
    }

    /// <summary>T-CTL-5: in the game's window Shift calls up nothing from Windows. Outside it everything is as the player had it.</summary>
    private void CheckShiftShortcuts()
    {
        // 510 and 126 are what Windows starts with. 4 is the shortcut, 8 the question, and 1 means that the help itself is in use.
        var windows = new MadeUpKeyHelp(510, 126);
        var shift = new ShiftShortcuts(windows);
        AddChild(shift);
        Check(windows.Flags[KeyHelp.StickyKeys] == 498, "five presses of Shift still call up Sticky Keys");
        Check(windows.Flags[KeyHelp.FilterKeys] == 114, "holding Shift still calls up Filter Keys");
        shift.Notification((int)NotificationWMWindowFocusOut);
        Check(windows.Flags[KeyHelp.StickyKeys] == 510 && windows.Flags[KeyHelp.FilterKeys] == 126, "going to another window doesn't put the shortcuts back");
        shift.Notification((int)NotificationWMWindowFocusIn);
        Check(windows.Flags[KeyHelp.StickyKeys] == 498 && windows.Flags[KeyHelp.FilterKeys] == 114, "coming back doesn't turn the shortcuts off again");
        shift.TurnOff();
        windows.Flags[KeyHelp.StickyKeys] |= 512;
        RemoveChild(shift);
        shift.Free();
        Check(windows.Flags[KeyHelp.StickyKeys] == 1022 && windows.Flags[KeyHelp.FilterKeys] == 126, "leaving the game doesn't put back the shortcuts, and only those");

        // Someone who uses Sticky Keys, or has turned the shortcut off, keeps it so.
        foreach (uint flags in new uint[] { 511, 506 })
        {
            windows = new MadeUpKeyHelp(flags, flags);
            shift = new ShiftShortcuts(windows);
            AddChild(shift);
            Check(windows.Flags[KeyHelp.StickyKeys] is var during && (flags == 511 ? during == 511 : (during & 4) == 0), $"{flags} became {during}");
            RemoveChild(shift);
            shift.Free();
            Check(windows.Flags.Values.All(f => f == flags), $"{flags} was not kept");
        }

        // The real ones, for an instant.
        var real = new WindowsKeyHelpSettings();
        if (!OperatingSystem.IsWindows())
            return;
        (uint? sticky, uint? filter) = (real.Read(KeyHelp.StickyKeys), real.Read(KeyHelp.FilterKeys));
        Check(sticky is not null && filter is not null, "Windows doesn't tell its settings");
        Check(sticky is { } same && real.Write(KeyHelp.StickyKeys, same), "Windows doesn't take the Sticky Keys setting");
        shift = new ShiftShortcuts(real);
        AddChild(shift);
        foreach (KeyHelp help in Enum.GetValues<KeyHelp>())
            Check(real.Read(help) is { } now && ((now & 1) != 0 || (now & 4) == 0), $"Windows still has the {help} shortcut on");
        RemoveChild(shift);
        shift.Free();
        Check(real.Read(KeyHelp.StickyKeys) == sticky && real.Read(KeyHelp.FilterKeys) == filter, "Windows didn't get its settings back");
    }

    /// <summary>T-CTL-2: hold W, go to another window, come back.</summary>
    private async Task CheckSwitchingWindows()
    {
        var journey = new Journey();
        AddChild(journey);
        await Settle(journey);
        journey.AskDifficulty("1");
        journey.StartNight();
        await Settle(journey);
        await WalkOn(journey);
        NightScreen night = journey.Night!;
        Vec2 start = night.Game.Player.Position;
        await Press(Key.W);
        await Frames(10);
        Check(night.Game.Player.Position != start, "W doesn't walk");
        night.Notification((int)NotificationWMWindowFocusOut);
        await Frames(2);
        Check(journey.CurrentMenu is PauseScreen && night.Game.Paused, "switching windows doesn't pause");
        journey.GoOn();
        Vec2 stopped = night.Game.Player.Position;
        await Frames(30);
        Check(night.Game.Player.Position == stopped, "Juan walks on by himself after coming back");
        Check(!night.Game.Paused, "the night doesn't go on");
        await Press(Key.W, false);
        journey.QueueFree();
        await Frames(2);
    }
}
