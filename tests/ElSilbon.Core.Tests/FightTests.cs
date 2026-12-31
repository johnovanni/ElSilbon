using Xunit.Abstractions;

namespace ElSilbon.Core.Tests;

public class FightTests(ITestOutputHelper output)
{
    private const double Dt = Game.StepSeconds;

    private static Game Held(string seed = "held", Difficulty difficulty = Difficulty.Normal)
    {
        for (int i = 0; ; i++)
        {
            Game game = new(GameOptions.Short($"{seed} {i}", difficulty));
            var walker = new Walker();
            walker.Play(game, g => g.Paused = g.Fight is not null, untilPaused: true);
            game.Paused = false;
            game.TakeEvents();
            // A fight on the road: the one at Juan's door has its own tests.
            if (game.Fight is { FixedReach: null })
                return game;
        }
    }

    private static PlayerInput Press(PlayerActions what) => new(0, 0, 0, false, what);

    private static (double Grip, double Courage) Read(Game g) => (g.Fight!.Grip, g.Silbon.Courage);

    private static void Wait(Game game, double seconds)
    {
        for (int i = 0; i < Math.Round(seconds / Dt); i++)
            game.Advance(Dt, default);
    }

    /// <summary>What this press changes, beside the rise of the grip in the same step.</summary>
    private static (double Grip, double Courage) Change(Game game, PlayerActions what)
    {
        (double grip, double courage) = Read(game);
        game.Advance(Dt, Press(what));
        return (Math.Round(game.Fight!.Grip - grip - game.Balance.GripPerSecond * Dt, 6), Math.Round(game.Silbon.Courage - courage, 6));
    }

    /// <summary>Waits until a hand reaches, and has come this far.</summary>
    private static Side WaitForHand(Game game, double far = 0.3)
    {
        return WaitFor(game, AttackKind.Hand, far).Side;
    }

    /// <summary>The same for any kind of attack. Every other kind that comes first is answered.</summary>
    private static Attack WaitFor(Game game, AttackKind kind, double far = 0.3)
    {
        for (int i = 0; i < 60 * 120; i++)
        {
            if (game.Fight!.Now?.Kind == kind && game.Fight.Reach >= far)
                return game.Fight.Now;
            // Nothing is won or lost meanwhile: his grip is kept at about 40.
            game.Silbon.TakeHeart(1);
            game.Fight.Loosen(Math.Max(0, game.Fight.Grip - 45));
            game.Advance(Dt, game.Fight.Grip > 30 && game.Fight.Now is { Wanted: { } wanted } now && now.Kind != kind ? Press(Keys.For(wanted)) : default);
        }

        throw new InvalidOperationException($"No {kind} came.");
    }

    private static PlayerActions Toward(Side side) => side == Side.Left ? PlayerActions.StrikeLeft : PlayerActions.StrikeRight;

    private static Side Other(Side side) => side == Side.Left ? Side.Right : Side.Left;

    [Theory]
    [InlineData(Difficulty.Easy, 10, 18)]
    [InlineData(Difficulty.Normal, 8, 14)]
    [InlineData(Difficulty.Hard, 4.5, 10)]
    public void T_FIG_1_HeldAndCaptured(Difficulty difficulty, double least, double most)
    {
        Game game = Held(difficulty: difficulty);
        Vec2 place = game.Player.Position;
        double time = 0;
        while (game.Status == GameStatus.Playing)
        {
            game.Advance(Dt, new PlayerInput(1, 1, 0.1, true));
            time += Dt;
        }

        Assert.Equal(GameStatus.Captured, game.Status);
        Assert.InRange(time, least, most);
        // Held fast, and face to face.
        Assert.Equal(place, game.Player.Position);
        Assert.Equal(0, Vec2.WrapAngle(place.HeadingTo(game.Silbon.Position) - game.Player.Heading), 2);
        Assert.Equal(1, game.Fight!.Grip / 100, 6);
    }

    [Fact]
    public void T_FIG_1b_CourageComesBackWhenNothingHurtsHim()
    {
        GameBalance b = GameBalance.For(Difficulty.Normal);
        var him = new Silbon(new Vec2(0, 2), WorldGenerator.Create(1, 1, b), b, new SeededRandom(1));
        him.Frighten(30);
        for (int i = 0; i < 60 * 2.4; i++)
            him.Recover(Dt);
        Assert.Equal(70, him.Courage, 6);
        for (int i = 0; i < 60 * 2.1; i++)
            him.Recover(Dt);
        Assert.Equal(74, him.Courage, 1);
        him.TakeHeart(50);
        Assert.Equal(100, him.Courage);
    }

    [Fact]
    public void T_FIG_1c_LostIsLostEvenWithADogOnHim()
    {
        Fight fight = NewFight(GameBalance.For(Difficulty.Hard));
        while (fight.Grip < 100)
            fight.Step(Dt);
        fight.Loosen(2);
        Assert.True(fight.IsLost);
    }

    private static Fight NewFight(GameBalance b, ulong seed = 1) => new(b, new SeededRandom(seed));

    [Fact]
    public void T_FIG_2_BareHands()
    {
        Game game = Held();
        game.Belongings.LoseWeapons();
        Wait(game, 2);
        Assert.Equal((-1, -1), Change(game, Toward(WaitForHand(game))));
        Assert.Equal("YOU PUSH HIS HAND AWAY! HIS COURAGE IS 99", game.TakeEvents().OfType<Struck>().Single().Caption);
    }

    [Fact]
    public void T_FIG_3_TheRightSideInTime()
    {
        Game game = Held();
        Wait(game, 2);
        GameBalance b = game.Balance;
        Wait(game, 2);
        for (int i = 0; i < 3; i++)
        {
            Side side = WaitForHand(game);
            game.TakeEvents();
            Assert.Equal((-b.WhipGrip, -b.WhipCourage), Change(game, Toward(side)));
            Assert.True(game.TakeEvents().OfType<Struck>().Single() is { Kind: DefenseKind.Whip } s && s.Side == side);
            Assert.Null(game.Fight!.Now);
        }
    }

    [Fact]
    public void T_FIG_3b_TheWrongSideOrTooLate()
    {
        Game game = Held();
        GameBalance b = game.Balance;
        Side side = WaitForHand(game);
        game.Silbon.Frighten(50);
        Assert.Equal((b.ClosedGrip, b.ClosedCourage), Change(game, Toward(Other(side))));
        Assert.True(game.TakeEvents().OfType<AttackLanded>().Single() is { Given: not null, Caption: "WRONG SIDE! HIS GRIP TIGHTENS" } wrong && wrong.Attack.Side == side);

        side = WaitForHand(game, 0.9);
        game.Silbon.Frighten(50);
        game.TakeEvents();
        double grip = game.Fight!.Grip;
        double courage = game.Silbon.Courage;
        Wait(game, 0.3);
        Assert.InRange(game.Silbon.Courage - courage, b.ClosedCourage, b.ClosedCourage + 1);
        Assert.InRange(game.Fight!.Grip - grip, b.ClosedGrip, b.ClosedGrip + 2);
        Assert.True(game.TakeEvents().OfType<AttackLanded>().Single() is { Given: null, Caption: "TOO LATE! HIS GRIP TIGHTENS" } late && late.Attack.Side == side);

        // Both keys at once are no answer.
        side = WaitForHand(game);
        game.Silbon.Frighten(50);
        Assert.Equal((b.ClosedGrip, b.ClosedCourage), Change(game, PlayerActions.StrikeLeft | PlayerActions.StrikeRight));
    }

    [Fact]
    public void T_FIG_3c_TooSoon()
    {
        Game game = Held();
        GameBalance b = game.Balance;
        // Keys that were meant for walking, just when he takes hold, do nothing.
        Assert.Equal((0, 0), Change(game, PlayerActions.StrikeLeft));
        Side side = WaitForHand(game, 0.5);
        Change(game, Toward(side));
        // Nor does a second press just after a blow.
        Assert.Equal((0, 0), Change(game, Toward(side)));
        // Until there is nothing for a while.
        for (int quiet = 0; quiet < 25; quiet = game.Fight!.Now is null ? quiet + 1 : 0)
            game.Advance(Dt, game.Fight!.Now?.Wanted is { } wanted && game.Fight.Reach > 0.3 ? Press(Keys.For(wanted)) : default);
        game.TakeEvents();
        Assert.Equal((b.TooSoonGrip, 0), Change(game, Toward(side)));
        Assert.Single(game.TakeEvents().OfType<StruckTooSoon>());
        // The arm is out: the next press comes to nothing, and costs nothing.
        Assert.Equal((0, 0), Change(game, Toward(side)));
        // But it is back for the next hand, however soon that comes.
        side = WaitForHand(game, 0.01);
        Assert.Equal(-b.WhipCourage, Change(game, Toward(side)).Courage);
    }

    [Fact]
    public void T_FIG_3d_HisAttacksAreFair()
    {
        foreach (Difficulty d in Enum.GetValues<Difficulty>())
        {
            GameBalance b = GameBalance.For(d) with { GripPerSecond = 0, ClosedGrip = 0 };
            foreach ((double courage, int drivenOff) in new[] { (100.0, 0), (1, 0), (1, 12) })
            {
                var random = new SeededRandom(5);
                var tricks = new Tricks(b, random);
                for (int i = 0; i < drivenOff; i++)
                    tricks.DrivenOff();
                var fight = new Fight(b, random, tricks);
                var seen = new List<(Attack Attack, double Seconds)>();
                double lasted = 0, first = 0;
                for (int i = 0; i < 60 * 2500; i++)
                {
                    Attack? before = fight.Now;
                    fight.Step(Dt, courage);
                    first += seen.Count == 0 && fight.Now is null ? Dt : 0;
                    if (before is not null && fight.Now is null)
                    {
                        seen.Add((before, lasted));
                        lasted = 0;
                    }

                    lasted += fight.Now is not null ? Dt : 0;
                }

                var lit = seen.Where(a => a.Attack.Wanted is not null).ToArray();
                output.WriteLine($"ATTACKS {d}, courage {courage}, driven off {drivenOff} times: {lit.Min(a => a.Seconds):0.00} to {lit.Max(a => a.Seconds):0.00} s; "
                    + string.Join(", ", seen.GroupBy(a => a.Attack.Kind).Select(g => $"{g.Key} {g.Count() / (double)seen.Count:P0}")));
                Assert.True(lit.Min(a => a.Seconds) >= 0.7 - 0.001, $"Value: {lit.Min(a => a.Seconds)}");
                Assert.True(first >= 1);
                Assert.InRange(seen.Average(a => a.Attack.Side == Side.Left ? 1.0 : 0), 0.45, 0.55);
                Attack[] all = [.. seen.Select(a => a.Attack)];
                Assert.DoesNotContain(Enumerable.Range(0, all.Length - 3), i => all.Skip(i).Take(4).Select(a => a.Side).Distinct().Count() == 1);
                Assert.DoesNotContain(Enumerable.Range(0, all.Length - 1), i => all[i].Kind == AttackKind.Trick && all[i + 1].Kind == AttackKind.Trick);
                // Each new kind once with more time, and the plain hand from the start.
                Assert.Equal([AttackKind.Sack, AttackKind.BothHands, AttackKind.Trick], all.Where(a => a.IsFirst).Select(a => a.Kind));
                Assert.Equal((b.SackAfter, d == Difficulty.Hard), (Array.FindIndex(all, a => a.Kind == AttackKind.Sack), b.TrickAfter == 0));
                foreach (AttackKind kind in Enum.GetValues<AttackKind>())
                    Assert.True(all.Count(a => a.Kind == kind) > all.Length * 0.08, $"Value: {kind} is too rare");
            }
        }

        Assert.True(GameBalance.For(Difficulty.Easy).ReachSeconds > GameBalance.For(Difficulty.Normal).ReachSeconds);
        Assert.True(GameBalance.For(Difficulty.Normal).ReachSeconds > GameBalance.For(Difficulty.Hard).ReachSeconds);
    }

    [Fact]
    public void T_FIG_3e_AnArmThatADogHangsOnToIsSlow()
    {
        GameBalance b = GameBalance.For(Difficulty.Hard) with { GripPerSecond = 0, ClosedGrip = 0 };
        Fight fight = NewFight(b, 9);
        var seen = new List<(Attack Attack, double Seconds)>();
        double lasted = 0;
        for (int i = 0; i < 60 * 1500; i++)
        {
            Attack? before = fight.Now;
            fight.Step(Dt, held: Side.Left);
            lasted += Dt;
            if (before is null)
                lasted = 0;
            else if (fight.Now is null)
                seen.Add((before, lasted));
        }

        foreach (var kind in seen.Where(a => !a.Attack.IsFirst).GroupBy(a => a.Attack.Kind).Where(k => k.Key != AttackKind.BothHands))
            Assert.InRange(kind.Where(a => a.Attack.Side == Side.Left).Average(a => a.Seconds) / kind.Where(a => a.Attack.Side == Side.Right).Average(a => a.Seconds), 1.7, 1.9);
        // Both sides must still be watched.
        Assert.InRange(seen.Average(a => a.Attack.Side == Side.Left ? 1.0 : 0), 0.4, 0.6);
    }

    [Fact]
    public void T_FIG_3f_ALatePressIsNotMeantForTheNextAttack()
    {
        GameBalance b = GameBalance.For(Difficulty.Hard) with { GripPerSecond = 0, AtOnceChance = 1, ClosedGrip = 0 };
        Fight fight = NewFight(b, 4);
        int followed = 0;
        for (int n = 0; n < 200; n++)
        {
            Attack? landed = null;
            while (landed is null)
                landed = fight.Step(Dt);
            for (int i = 0; i < 12; i++)
                fight.Step(Dt);
            // 0.2 seconds late, and the next one is already coming.
            followed += fight.Now is not null ? 1 : 0;
            if (fight.Now?.Wanted != landed.Wanted)
                Assert.Equal(Outcome.Ignored, fight.Try(landed.Wanted!.Value));
        }

        Assert.True(followed > 150);
    }

    [Theory]
    [InlineData(AttackKind.Sack, PlayerActions.Duck, "YOU DUCK UNDER HIS BAG OF BONES!", "HIS BAG HITS YOU! DUCK WITH ↓")]
    [InlineData(AttackKind.BothHands, PlayerActions.Push, "YOU PUSH HIM BACK!", "BOTH HANDS CLOSE! PUSH WITH ↑")]
    public void T_FIG_14_DuckAndPush(AttackKind kind, PlayerActions key, string escaped, string landed)
    {
        Game game = Held();
        GameBalance b = game.Balance;
        game.Belongings.TakeGarrocha();
        Assert.True(WaitFor(game, kind).IsFirst);
        int cat = game.Belongings.GarrochaStrikes;
        game.TakeEvents();
        (double grip, double courage) = Read(game);
        game.Advance(Dt, Press(key));
        Assert.Equal(escaped, game.TakeEvents().OfType<Escaped>().Single().Caption);
        Assert.True(game.Silbon.Courage < courage && game.Fight!.Grip <= grip);
        Assert.Equal(b.DuckCourage, Math.Round(courage - game.Silbon.Courage, 1));
        // It is no blow, and wears nothing.
        Assert.Equal(cat, game.Belongings.GarrochaStrikes);

        foreach (PlayerActions wrong in new[] { PlayerActions.StrikeLeft, PlayerActions.StrikeRight, key == PlayerActions.Duck ? PlayerActions.Push : PlayerActions.Duck, PlayerActions.Duck | PlayerActions.Push })
        {
            Assert.False(WaitFor(game, kind).IsFirst);
            game.Silbon.Frighten(50);
            game.TakeEvents();
            Assert.Equal((b.ClosedGrip, b.ClosedCourage), Change(game, wrong));
            Assert.Equal(landed, game.TakeEvents().OfType<AttackLanded>().Single().Caption);
            game.Belongings.TakeGarrocha();
        }

        WaitFor(game, kind, 0.95);
        game.TakeEvents();
        Wait(game, 0.2);
        Assert.Null(game.TakeEvents().OfType<AttackLanded>().Single().Given);

        // Ducking under a single hand is no wrong side, but a wrong key.
        WaitForHand(game);
        game.TakeEvents();
        game.Advance(Dt, Press(key));
        Assert.Equal("WRONG KEY! HIS GRIP TIGHTENS", game.TakeEvents().OfType<AttackLanded>().Single().Caption);
    }

    [Fact]
    public void T_FIG_15_ATrick()
    {
        Game game = Held();
        GameBalance b = game.Balance;
        WaitFor(game, AttackKind.Trick);
        // Left alone it does nothing.
        game.TakeEvents();
        double courage = game.Silbon.Courage;
        while (game.Fight!.Now is not null)
            game.Advance(Dt, default);
        Assert.DoesNotContain(game.TakeEvents(), e => e is AttackLanded or StruckTooSoon or Struck);
        Assert.True(game.Silbon.Courage >= courage);

        Side side = WaitFor(game, AttackKind.Trick).Side;
        game.TakeEvents();
        Assert.Equal((b.TooSoonGrip, 0), Change(game, Toward(side)));
        Assert.Equal("A TRICK! A DARK HAND DOES NOTHING", game.TakeEvents().OfType<StruckTooSoon>().Single().Caption);
        Assert.Null(game.Fight!.Now);
    }

    [Fact]
    public void T_FIG_16_HeLearns()
    {
        GameBalance b = GameBalance.For(Difficulty.Easy);
        var tricks = new Tricks(b, new SeededRandom(1));
        Assert.Equal(1, tricks.Pace);
        tricks.DrivenOff();
        tricks.DrivenOff();
        Assert.Equal(b.PaceAfterEach * b.PaceAfterEach, tricks.Pace, 6);
        Assert.InRange(tricks.Pace, 0.8, 0.95);

        // In a game, from one fight to the next.
        Game game;
        for (int i = 0; ; i++)
        {
            Assert.True(i < 20, "Value: there is never a second fight");
            game = Held($"again {i}", Difficulty.Easy);
            WaitFor(game, AttackKind.Trick);
            game.Silbon.Frighten(100);
            game.Advance(Dt, default);
            new Walker().Play(game, g => g.Paused = g.Fight is not null, untilPaused: true);
            if (game.Fight is not null)
                break;
        }

        game.Paused = false;
        var kinds = new HashSet<AttackKind>();
        for (int i = 0; i < 60 * 20 && game.Fight is not null && game.Status == GameStatus.Playing; i++)
        {
            game.Fight.Loosen(5);
            game.Advance(Dt, default);
            if (game.Fight?.Now is not { } now)
                continue;
            kinds.Add(now.Kind);
            Assert.False(now.IsFirst);
        }

        Assert.True(kinds.Count >= 3, $"Value: only {string.Join(", ", kinds)}");
    }

    [Theory]
    [InlineData(DefenseKind.Garrocha)]
    [InlineData(DefenseKind.Whip)]
    [InlineData(DefenseKind.Struggle)]
    public void T_FIG_4b_AMissTellsWhatWasInHand(DefenseKind kind)
    {
        Game game = Held(difficulty: Difficulty.Easy);
        game.Belongings.LoseWeapons();
        if (kind == DefenseKind.Whip)
            game.Belongings.AddWhip();
        if (kind == DefenseKind.Garrocha)
            game.Belongings.TakeGarrocha();
        Side hand = WaitForHand(game);
        game.TakeEvents();
        game.Advance(Dt, Press(Toward(Other(hand))));
        Assert.Equal(kind, game.TakeEvents().OfType<AttackLanded>().Single().With);
        Side trick = WaitFor(game, AttackKind.Trick).Side;
        game.TakeEvents();
        game.Advance(Dt, Press(Toward(trick)));
        Assert.Equal(kind, game.TakeEvents().OfType<StruckTooSoon>().Single().With);
    }

    [Fact]
    public void T_FIG_4_TheGarrochaWearsOut()
    {
        Game game = Held(difficulty: Difficulty.Easy);
        game.Belongings.TakeGarrocha();
        GameBalance b = game.Balance;
        Assert.True(b.GarrochaCourage >= 1.8 * b.WhipCourage && b.GarrochaGrip > b.WhipGrip);
        for (int i = 8; i > 1; i--)
        {
            Assert.Equal((i, DefenseKind.Garrocha), (game.Belongings.GarrochaStrikes, game.Belongings.InHand));
            game.Silbon.Recover(60);
            Assert.Equal(-b.GarrochaCourage, Change(game, Toward(WaitForHand(game))).Courage);
        }

        game.TakeEvents();
        // A blow on the wrong side wears it too.
        game.Advance(Dt, Press(Toward(Other(WaitForHand(game)))));
        Assert.Contains(game.TakeEvents(), e => e.Caption == "THE GARROCHA HAS SPLINTERED");
        Assert.Equal((0, DefenseKind.Whip), (game.Belongings.GarrochaStrikes, game.Belongings.InHand));
    }

    [Fact]
    public void T_FIG_5_Chili()
    {
        Game game = Held();
        GameBalance b = game.Balance;
        Assert.Equal(5, Enumerable.Range(0, 6).Sum(_ => game.Belongings.AddChili(1)));
        while (game.Fight!.Grip < 40)
            game.Advance(Dt, default);
        while (game.Fight!.Now is not null)
            game.Advance(Dt, default);
        Assert.Equal((-b.ChiliGrip, -b.ChiliCourage), Change(game, PlayerActions.Chili));
        Assert.Equal((4, true), (game.Belongings.Chili, game.Silbon.IsBlinded));
        // Blinded, his hands are slow.
        WaitForHand(game, 0.01);
        double time = 0;
        while (game.Fight!.Now is not null && game.Silbon.IsBlinded)
        {
            game.Advance(Dt, default);
            time += Dt;
        }

        Assert.True(time > b.ReachSeconds * 1.1, $"Value: {time}");
        Wait(game, 4);
        Assert.False(game.Silbon.IsBlinded);
        for (int i = 4; i > 0; i--)
            game.Belongings.SpendChili();
        game.TakeEvents();
        Assert.Equal(0, Change(game, PlayerActions.Chili).Courage);
        Assert.Equal("YOU HAVE NO CHILI", game.TakeEvents().OfType<Refused>().Single().Caption);
    }

    [Fact]
    public void T_FIG_6_Reach()
    {
        GameBalance b = GameBalance.For(Difficulty.Normal);
        foreach ((PlayerActions what, double distance, double loss) in new[]
                 {
                     (PlayerActions.Strike, 5.0, b.WhipOpenCourage), (PlayerActions.Strike, 6, 0), (PlayerActions.Chili, 12, b.ChiliCourage), (PlayerActions.Chili, 13, 0),
                 })
        {
            var have = new Belongings(b);
            have.AddChili(1);
            var him = new Silbon(new Vec2(0, distance), WorldGenerator.Create(1, 1, b), b, new SeededRandom(1));
            var defending = new Defending(have, b);
            GameEvent e = defending.Press(what, him, null, distance, default).Single();
            Assert.Equal(100 - loss, him.Courage);
            Assert.Equal(loss > 0, e is Struck);
            Assert.Equal(loss > 0 && what == PlayerActions.Chili, him.IsBlinded);
            Assert.Equal(loss > 0 && what == PlayerActions.Chili ? 0 : 1, have.Chili);
            // A try that can't reach him costs no time.
            Assert.Equal(loss == 0, defending.IsReady);
            // The keys for turning are no blows out here.
            Assert.Empty(defending.Press(PlayerActions.StrikeLeft | PlayerActions.StrikeRight, him, null, distance, default));
        }
    }

    [Fact]
    public void T_FIG_6b_BlindedInTheOpenHeStandsStill()
    {
        GameBalance b = GameBalance.For(Difficulty.Normal);
        World world = WorldGenerator.Create(1, 1, b);
        Vec2 player = world.Stretches[0].Main.PointAt(700);
        var him = new Silbon(player + new Vec2(0, 11), world, b, new SeededRandom(1));
        var near = new SilbonSenses(player, 0, false, false, false, 999, 250);
        him.Step(near, Dt);
        him.Step(near, Dt);
        Assert.Equal(SilbonStateKind.Hunting, him.State);
        him.BlindFor(b.BlindSeconds);
        Vec2 place = him.Position;
        for (int i = 0; i < 60 * b.BlindSeconds - 2; i++)
            him.Step(near with { Player = him.Position + new Vec2(1, 0) }, Dt);
        Assert.Equal((place, false), (him.Position, him.HasCaught));
        for (int i = 0; i < 30; i++)
            him.Step(near, Dt);
        Assert.NotEqual(place, him.Position);
    }

    [Fact]
    public void T_SEE_2b_TheCaptionSaysThatHeCantSee()
    {
        Game game = new(GameOptions.Short("blind", Difficulty.Normal));
        game.Belongings.AddChili(1);
        new Walker().Play(game, g => g.Paused = g.Silbon.Position.DistanceTo(g.Player.Position) < 11, untilPaused: true);
        game.Paused = false;
        game.Advance(Dt, Press(PlayerActions.Chili));
        Assert.Equal("HE CAN'T SEE! RUN OR HIDE!", game.Caption.Main);
        Wait(game, game.Balance.BlindSeconds + 0.1);
        Assert.NotEqual("HE CAN'T SEE! RUN OR HIDE!", game.Caption.Main);
    }

    private static void Set(object on, string property, object value) => on.GetType().GetProperty(property)!.SetValue(on, value);

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void T_FIG_6c_ALashGivesAHiddenPlayerAway(bool isPole)
    {
        Game game = new(GameOptions.Short("lash", Difficulty.Normal));
        new Hider().Play(game, g => g.Paused = g.Player.IsHidden && g.Silbon.State == SilbonStateKind.Searching, untilPaused: true);
        game.Paused = false;
        Assert.True(game.Player.IsHidden);
        // Out of reach the whip does nothing, and nobody is given away.
        Assert.True(game.Silbon.Position.DistanceTo(game.Player.Position) > 5.5);
        game.Advance(Dt, Press(PlayerActions.Strike));
        Assert.True(game.Player.IsHidden);
        // Within reach, a whip or a pole leads back to the hand that holds it.
        if (isPole)
            game.Belongings.TakeGarrocha();
        Set(game.Silbon, "Position", game.Player.Position + new Vec2(4.5, 0));
        game.TakeEvents();
        double courage = game.Silbon.Courage;
        game.Advance(Dt, Press(PlayerActions.Strike));
        Assert.True(game.Silbon.Courage < courage);
        Assert.Contains(game.TakeEvents(), e => e is Told t && t.What.Contains(isPole ? "SEEN YOUR POLE" : "SEEN YOUR WHIP"));
        Assert.False(game.Player.IsHidden);
        Assert.True(game.Player.IsMoving);
        // A moment without moving, and one is hidden again.
        Wait(game, 0.5);
        Assert.False(game.Player.IsHidden);
    }

    /// <summary>Holds him with what there is, comes near and whips him.</summary>
    private sealed class Lasher(int dogs) : ComputerPlayer
    {
        protected override PlayerInput Decide(Game game)
        {
            double near = game.Silbon.Position.DistanceTo(game.Player.Position);
            bool held = game.Dogs.Friends.Any(d => d.IsBiting) || game.Silbon.IsBlinded;
            PlayerActions pressed = near < 5 ? PlayerActions.Strike : PlayerActions.None;
            if (near < 35 && dogs > 0)
                pressed |= PlayerActions.SendDogs;
            if (near < 11 && !game.Silbon.IsBlinded)
                pressed |= PlayerActions.Chili;
            double to = game.Player.Position.HeadingTo(game.Silbon.Position);
            if (near > 40)
                return Toward(game, OnAlong(game), false) with { Pressed = pressed };
            return (held && near > 4.5 ? Toward(game, to, false) : default) with { Pressed = pressed };
        }
    }

    [Fact]
    public void T_FIG_6d_HeIsNotWhippedAwayBeforeAFight()
    {
        foreach ((int dogs, int chili, double most) in new[] { (0, 5, 0.0), (1, 2, 0.1), (2, 2, 0.2), (3, 2, 0.6) })
        {
            int away = 0;
            Parallel.For(0, 40, i =>
            {
                Game game = new(GameOptions.Short($"lash {i}", Difficulty.Easy));
                game.Belongings.AddChili(chili);
                foreach (Dog dog in game.Dogs.All.Take(dogs))
                    game.Dogs.Befriend(dog);
                bool driven = false;
                new Lasher(dogs).Play(game, g =>
                {
                    driven |= g.Silbon.State == SilbonStateKind.DrivenOff;
                    g.Paused = driven || g.Fight is not null;
                }, untilPaused: true);
                if (driven)
                    Interlocked.Increment(ref away);
            });
            output.WriteLine($"HELP in the open, {dogs} dogs and {chili} chili: driven off {away} of 40 before he took hold");
            Assert.True(away <= most * 40, $"Value: {away} of 40 with {dogs} dogs");
        }
    }

    [Fact]
    public void T_FIG_9_SpaceSaysWhichKeys()
    {
        Game game = Held();
        WaitForHand(game);
        Assert.Equal((0, 0), Change(game, PlayerActions.Strike));
        Assert.Equal("IN A FIGHT, USE THE ARROWS  (OR W A S D)", game.TakeEvents().OfType<Refused>().Single().Caption);
    }

    [Fact]
    public void T_FIG_9b_OnePressCountsOnce()
    {
        Game game = Held();
        // Frames too short for a step, and then a long one.
        PlayerActions blow = Toward(WaitForHand(game));
        double before = game.Silbon.Courage;
        game.Advance(Dt / 4, Press(blow));
        Assert.Equal(before, game.Silbon.Courage);
        for (int i = 0; i < 4; i++)
            game.Advance(Dt / 2, default);
        Assert.True(game.Silbon.Courage < before);
        before = game.Silbon.Courage;
        for (int i = 0; i < 20; i++)
            game.Advance(0.1, default);
        Assert.True(game.Silbon.Courage >= before);
    }

    /// <param name="hands">How this player answers them.</param>
    /// <param name="dogs">How many dogs fight.</param>
    /// <param name="bravery">Of all of them. By chance, if not given.</param>
    /// <param name="chili">Thrown one second apart.</param>
    /// <param name="chiliFrom">How tight his grip must be before any is thrown.</param>
    // Always the same place, so it is made only once: nothing in a fight changes it.
    private static readonly System.Collections.Concurrent.ConcurrentDictionary<Difficulty, World> Grounds = new();

    private static World Ground(Difficulty difficulty) => Grounds.GetOrAdd(difficulty, d => WorldGenerator.Create(1, 1, GameBalance.For(d)));

    private static (bool Won, double Share, double Seconds) Play(int seed, Difficulty difficulty, IHands hands, bool whip = true, int dogs = 0, int chili = 0, double? bravery = null, double chiliFrom = 0, int fightsBefore = 0)
    {
        GameBalance b = GameBalance.For(difficulty);
        var random = new SeededRandom((ulong)seed);
        var player = new Vec2(0, 0);
        var him = new Silbon(new Vec2(0, 2), Ground(difficulty), b, new SeededRandom(1));
        var tricks = new Tricks(b, random);
        for (int i = 0; i < fightsBefore; i++)
            tricks.DrivenOff();
        var fight = new Fight(b, random, tricks);
        var have = new Belongings(b);
        have.AddChili(chili);
        if (!whip)
            have.LoseWeapons();
        var pack = new DogPack(Enumerable.Range(0, dogs).Select(i => new Dog($"D{i}", "", player, bravery ?? random.Range(b.DogBraveryLeast, b.DogBraveryMost), false, 0)), b, random);
        foreach (Dog dog in pack.All)
            pack.Befriend(dog);
        var defending = new Defending(have, b);
        int away = 0, all = 0, steps = 0;
        while (!fight.IsLost && him.Courage > 0)
        {
            steps++;
            if (pack.Friends.Any(d => d.IsReady))
                pack.Send(him, 2);
            him.Recover(Dt);
            him.SeeAgain(Dt);
            if (fight.Step(Dt, him.Courage, him.IsBlinded, pack.HeldArm) is not null)
            {
                all++;
                him.TakeHeart(b.ClosedCourage);
            }

            defending.Step(Dt);
            PlayerActions pressed = hands.Decide(fight, Dt);
            if (have.Chili > 0 && steps % 60 == 0 && fight.Grip >= chiliFrom)
                pressed |= PlayerActions.Chili;
            foreach (GameEvent e in defending.Press(pressed, him, fight, 2, default))
            {
                away += e is Struck { Side: not null } or Escaped ? 1 : 0;
                all += e is Struck { Side: not null } or Escaped or AttackLanded ? 1 : 0;
            }

            pack.Step(player, 0, him, fight, Dt);
        }

        return (him.Courage <= 0, all == 0 ? 0 : away / (double)all, steps * Dt);
    }

    [Fact]
    public void T_FIG_7_WhoWins()
    {
        foreach (Difficulty d in Enum.GetValues<Difficulty>())
        {
            // People of every skill, sorted by how many hands they struck away.
            (bool Won, double Share, double Seconds)[] fights = [.. Enumerable.Range(0, 6000).AsParallel().AsOrdered().Select(i => Play(i, d, new Hands(i % 101 / 100.0, new SeededRandom((ulong)i))))];
            double Rate(double from, double to) => fights.Where(f => f.Share >= from && f.Share < to).Average(f => f.Won ? 1.0 : 0);
            output.WriteLine($"FIGHTS {d}, by share struck away: " + string.Join(", ", Enumerable.Range(0, 10).Select(i => i / 10.0)
                .Where(x => fights.Count(f => f.Share >= x && f.Share < x + 0.1) > 20).Select(x => $"{x:P0}-{x + 0.1:P0}: {Rate(x, x + 0.1):P0}"))
                + $"; won in {fights.Where(f => f.Won).Average(f => f.Seconds):0} s");
            double turns = d switch { Difficulty.Easy => 0.65, Difficulty.Hard => 0.8, _ => 0.7 };
            Assert.InRange(Rate(0, turns - 0.15), 0, 0.05);
            Assert.InRange(Rate(turns - 0.05, turns + 0.05), 0.05, 0.95);
            Assert.InRange(Rate(turns + 0.15, 1.1), 0.95, 1);
        }

        foreach (Difficulty d in new[] { Difficulty.Easy, Difficulty.Normal, Difficulty.Hard })
            Assert.DoesNotContain(Enumerable.Range(0, 200), i => Play(i, d, new Hands(0.9, new SeededRandom((ulong)i)), whip: false).Won);
    }

    private static readonly (string, PlayerActions[])[] Hammers =
    [
        ("both sides", [PlayerActions.StrikeLeft, PlayerActions.StrikeRight]), ("left only", [PlayerActions.StrikeLeft]), ("right only", [PlayerActions.StrikeRight]),
        ("right and sometimes down", [PlayerActions.StrikeRight, PlayerActions.StrikeRight, PlayerActions.StrikeRight, PlayerActions.Duck]),
        ("all four keys", [PlayerActions.StrikeLeft, PlayerActions.Push, PlayerActions.StrikeRight, PlayerActions.Duck]),
    ];

    [Fact]
    public void T_FIG_7b_HammeringTheKeysLoses()
    {
        var tooMany = new List<string>();
        foreach (Difficulty d in Enum.GetValues<Difficulty>())
            foreach ((int dogs, int chili, double most) in new[] { (0, 0, 0.05), (1, 2, 0.15), (3, 2, 0.4) })
                foreach (double every in new[] { 0.08, 0.15, 0.3, 0.7 })
                    foreach ((string which, PlayerActions[] keys) in Hammers)
                    {
                        double won = Enumerable.Range(0, 600).AsParallel().Average(i => Play(i, d, new Hammering(every, keys), dogs: dogs, chili: chili, chiliFrom: 30).Won ? 1.0 : 0);
                        string what = $"HAMMERING {d}, {dogs} dogs, {chili} chili, every {every} s, {which}: {won:P0}";
                        output.WriteLine(what);
                        if (won > most)
                            tooMany.Add(what);
                    }

        Assert.True(tooMany.Count == 0, "Value: " + string.Join("; ", tooMany));
    }

    [Fact]
    public void T_FIG_7c_HelpAloneIsNotEnough()
    {
        foreach (Difficulty d in Enum.GetValues<Difficulty>())
        {
            double Rate(int dogs, int chili, double? bravery = null) =>
                Enumerable.Range(0, 1000).AsParallel().Average(i => Play(i, d, new Idle(), dogs: dogs, chili: chili, bravery: bravery).Won ? 1.0 : 0);
            output.WriteLine($"NO STRIKES {d}: " + string.Join(", ", from dogs in new[] { 0, 1, 2, 3 } from chili in new[] { 0, 2, 5 } select $"{dogs} dogs and {chili} chili {Rate(dogs, chili):P0}"));
            output.WriteLine($"NO STRIKES {d}, chili kept for later: 3 dogs and 2 chili {Enumerable.Range(0, 1000).AsParallel().Average(i => Play(i, d, new Idle(), dogs: 3, chili: 2, chiliFrom: 50).Won ? 1.0 : 0):P0}");
            // What the owner did: two chilies and the dogs.
            Assert.InRange(Rate(3, 2), 0, 0.1);
            Assert.InRange(Rate(1, 5), 0, 0.02);
        }
    }

    [Fact]
    public void T_FIG_7d_ButItHelps()
    {
        foreach (Difficulty d in Enum.GetValues<Difficulty>())
        {
            // Somebody just too slow for this level.
            double slow = d switch { Difficulty.Easy => 1.2, Difficulty.Hard => 0.7, _ => 1 };
            double Rate(int dogs, int chili) => Enumerable.Range(0, 500).AsParallel().Average(i => Play(i, d, new Person(slow, 0.05, new SeededRandom((ulong)i)), dogs: dogs, chili: chili, chiliFrom: 50).Won ? 1.0 : 0);
            (double alone, double chili, double dog, double all) = (Rate(0, 0), Rate(0, 2), Rate(1, 0), Rate(2, 2));
            output.WriteLine($"HELP {d}: alone {alone:P0}, 2 chili {chili:P0}, a dog {dog:P0}, 2 dogs and 2 chili {all:P0}");
            Assert.True(chili > alone + 0.05 && dog > alone && all > alone + 0.25, $"Value: {alone:P0} {chili:P0} {dog:P0} {all:P0}");
        }
    }

    [Fact]
    public void T_FIG_8_DrivenOffAndGone()
    {
        int whole = 0;
        for (int seed = 0; seed < 12; seed++)
        {
            Game game = Held($"gone {seed}");
            game.Silbon.Frighten(100);
            game.Advance(Dt, default);
            Assert.Null(game.Fight);
            Assert.Contains(game.TakeEvents(), e => e is DrivenAway);
            Assert.Equal(GameStatus.Playing, game.Status);
            var walker = new Walker();
            double gone = 0;
            walker.Play(game, g =>
            {
                gone += ComputerPlayer.Frame;
                // Near home he hurries to the door, whatever he was doing (HOM-1).
                if (g.Silbon.State == SilbonStateKind.AtTheDoor)
                {
                    g.Paused = true;
                    return;
                }

                double distance = g.Silbon.Position.DistanceTo(g.Player.Position);
                if (gone > 12 && gone < 120)
                    Assert.True(distance >= 495, $"Value: {distance:0} m after {gone:0} s");
                if (gone < 120)
                    Assert.Equal(WhistleLevel.None, g.Whistle.Level);
                g.Paused = gone > 125 && g.Whistle.Level != WhistleLevel.None;
            }, untilPaused: true);
            Assert.True(game.Status == GameStatus.Home || game.Silbon.State == SilbonStateKind.AtTheDoor || (gone > 120 && game.Silbon.Courage == 100), $"Value: {game.Status} after {gone}");
            Assert.True(game.Silbon.State == SilbonStateKind.AtTheDoor || game.Whistle.Level is WhistleLevel.None or WhistleLevel.Loud);
            whole += gone > 120 ? 1 : 0;
        }

        Assert.True(whole >= 6, $"Value: only {whole} of 12 long enough");
    }

    /// <summary>As if Juan had danced in the first village this night.</summary>
    private static void HasDanced(Game game)
    {
        var pasts = (System.Collections.IDictionary)typeof(Game).GetField("_pasts", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)!.GetValue(game)!;
        var past = new VillagePast();
        typeof(VillagePast).GetProperty("HasDanced")!.SetValue(past, true);
        pasts[0] = past;
    }

    /// <summary>Lets him close his hands until he has Juan, or something happens.</summary>
    private static void Lose(Game game)
    {
        for (int i = 0; i < 60 * 60 && game.Fight is not null && game.Status == GameStatus.Playing; i++)
            game.Advance(Dt, default);
    }

    /// <summary>For T_SEE_1: what the screen says at a rescue.</summary>
    internal static IReadOnlyList<GameEvent> EventsOfARescue()
    {
        Game game = Held("rescue told");
        HasDanced(game);
        Lose(game);
        return game.TakeEvents();
    }

    [Fact]
    public void T_FIG_17_TheMusiciansRescueADancer()
    {
        Game game = Held("rescue");
        HasDanced(game);
        game.Belongings.AddChili(2);
        game.Score.Carry(300);
        int points = game.Score.TimesDrivenOff;
        Lose(game);
        Assert.Equal(GameStatus.Playing, game.Status);
        Assert.Null(game.Fight);
        IReadOnlyList<GameEvent> told = game.TakeEvents();
        Assert.Contains(told, e => e is Rescued);
        Assert.DoesNotContain(told, e => e is DrivenAway);
        Assert.Equal("MUSICIANS COMING HOME FROM A JOROPO (a country dance) FIND YOU. HE FLEES FROM THEIR MUSIC.", new Rescued().Caption);
        Assert.Equal((false, 0, 0, DefenseKind.Struggle), (game.Belongings.HasWhip, game.Belongings.GarrochaStrikes, game.Belongings.Chili, game.Belongings.InHand));
        Assert.Equal((300, points), (game.Score.Carried, game.Score.TimesDrivenOff));
        Assert.NotNull(game.Musicians);
        game.Advance(Dt, default);
        Assert.Equal(SilbonStateKind.DrivenOff, game.Silbon.State);
        // Gone, for as long as if he had been driven off.
        for (int i = 0; i < 60 * 12; i++)
            game.Advance(Dt, default);
        Assert.True(game.Silbon.Position.DistanceTo(game.Player.Position) >= 450);
    }

    [Fact]
    public void T_FIG_17_OnlyOnce()
    {
        // Twice in a night: the second time he has him.
        Game game = Held("rescue twice");
        HasDanced(game);
        Lose(game);
        Assert.Contains(game.TakeEvents(), e => e is Rescued);
        typeof(Silbon).GetMethod("TakeHeart")!.Invoke(game.Silbon, [100.0]);
        for (int i = 0; i < 60 * 600 && game.Fight is null && game.Status == GameStatus.Playing; i++)
            game.Advance(Dt, new PlayerInput(0, 0, 0, false));
        if (game.Fight is not null)
        {
            Lose(game);
            Assert.Equal(GameStatus.Captured, game.Status);
            Assert.DoesNotContain(game.TakeEvents(), e => e is Rescued);
        }

        // And never without a dance.
        Game sober = Held("rescue none");
        Lose(sober);
        Assert.Equal(GameStatus.Captured, sober.Status);
        Assert.DoesNotContain(sober.TakeEvents(), e => e is Rescued);
    }

    [Fact]
    public void T_FIG_8b_HeFleesRoundAVillage()
    {
        GameBalance b = GameBalance.For(Difficulty.Normal);
        World world = WorldGenerator.Create(3, 2, b);
        Vec2 village = world.Places[1].Position;
        for (int i = 0; i < 12; i++)
        {
            // The player, then him, then the village, all in line or nearly so.
            Vec2 toward = Vec2.FromHeading(i * Math.PI / 6);
            var him = new Silbon(village - toward * 110 + new Vec2(i % 3 - 1, 0), world, b, new SeededRandom(1));
            Vec2 player = village - toward * 113;
            // Nobody stands in the river.
            if (world.OnLand(him.Position, 3) != him.Position || world.OnLand(player, 3) != player)
                continue;
            him.Frighten(100);
            for (int k = 0; k < 60 * 25; k++)
            {
                him.Step(new SilbonSenses(player, 0, false, false, false, 999, 250), Dt);
                Assert.True(him.Position.DistanceTo(village) >= b.LampReach + b.VillageLimit - 0.01, $"Value: among the lamps after {k * Dt:0.0} s");
            }

            Assert.True(him.Position.DistanceTo(player) >= 495, $"Value: {him.Position.DistanceTo(player):0} m");
        }
    }

    [Fact]
    public void T_FIG_7e_HowPeopleMayDo()
    {
        // Choosing between two keys takes people about half a second; more when tired, surprised or older.
        foreach (Difficulty d in Enum.GetValues<Difficulty>())
        {
            double Rate(double seconds) => Enumerable.Range(0, 500).AsParallel().Average(i => Play(i, d, new Person(seconds, 0.05, new SeededRandom((ulong)i))).Won ? 1.0 : 0);
            (double Seconds, double Won)[] all = [.. new[] { 0.5, 0.6, 0.7, 0.8, 0.9, 1.0, 1.2 }.Select(s => (s, Rate(s)))];
            output.WriteLine($"PEOPLE {d}, whip only: " + string.Join(", ", all.Select(a => $"{a.Seconds} s {a.Won:P0}")));
            double Later(double seconds, int before) => Enumerable.Range(0, 300).AsParallel().Average(i => Play(i, d, new Person(seconds, 0.05, new SeededRandom((ulong)i)), fightsBefore: before).Won ? 1.0 : 0);
            output.WriteLine($"PEOPLE {d}, fight by fight: " + string.Join("; ", new[] { 0.7, 0.8, 0.9 }.Select(s => $"{s} s " + string.Join(" ", Enumerable.Range(0, 4).Select(n => $"{Later(s, n):P0}")))));
            if (d == Difficulty.Normal)
                Assert.True(all.Single(a => a.Seconds == 0.9).Won < 0.4);
            if (d == Difficulty.Easy)
                Assert.True(all.Single(a => a.Seconds == 0.9).Won > 0.9 && Later(0.8, 2) > 0.85);
            if (d == Difficulty.Normal)
                Assert.True(all.Single(a => a.Seconds == 0.6).Won > 0.9);
        }
    }

    [Fact]
    public void T_WHI_3d_WordsInStage2() =>
        Assert.Equal("THE WHISTLE HAS STOPPED. RUN, HIDE OR FIGHT!",
            Captions.Whistle(new(WhistleLevel.Silent, Direction.Behind, 3, 0), Direction.Behind, false, Difficulty.Normal).Main);
}
