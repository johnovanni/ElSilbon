using Xunit.Abstractions;

namespace ElSilbon.Core.Tests;

public class FightTests(ITestOutputHelper output)
{
    private const double Dt = Game.StepSeconds;

    private static Game Held(string seed = "held", Difficulty difficulty = Difficulty.Normal)
    {
        for (int i = 0; ; i++)
        {
            Game game = new(new GameOptions($"{seed} {i}", difficulty));
            var walker = new Walker();
            walker.Play(game, g => g.Paused = g.Fight is not null, untilPaused: true);
            game.Paused = false;
            game.TakeEvents();
            if (game.Fight is not null)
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
        for (int i = 0; i < 600 && !(game.Fight!.Reaching is not null && game.Fight.Reach >= far); i++)
            game.Advance(Dt, default);
        return game.Fight!.Reaching!.Value;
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
            Assert.Null(game.Fight!.Reaching);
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
        Assert.True(game.TakeEvents().OfType<HandClosed>().Single() is { WrongSide: true } wrong && wrong.Side == side);

        side = WaitForHand(game, 0.9);
        double grip = game.Fight!.Grip;
        double courage = game.Silbon.Courage;
        Wait(game, 0.3);
        Assert.InRange(game.Silbon.Courage - courage, b.ClosedCourage, b.ClosedCourage + 1);
        Assert.InRange(game.Fight!.Grip - grip, b.ClosedGrip, b.ClosedGrip + 2);
        Assert.True(game.TakeEvents().OfType<HandClosed>().Single() is { WrongSide: false } late && late.Side == side);

        // Both keys at once are no answer.
        side = WaitForHand(game);
        game.Silbon.Frighten(1);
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
        game.TakeEvents();
        Wait(game, 0.4);
        Assert.Null(game.Fight!.Reaching);
        Assert.Equal((b.TooSoonGrip, 0), Change(game, Toward(side)));
        Assert.Single(game.TakeEvents().OfType<StruckTooSoon>());
        // The arm is out: the next press comes to nothing, and costs nothing.
        Assert.Equal((0, 0), Change(game, Toward(side)));
        // But it is back for the next hand, however soon that comes.
        side = WaitForHand(game, 0.01);
        Assert.Equal(-b.WhipCourage, Change(game, Toward(side)).Courage);
    }

    [Fact]
    public void T_FIG_3d_HisHandsAreFair()
    {
        foreach (Difficulty d in Enum.GetValues<Difficulty>())
        {
            GameBalance b = GameBalance.For(d) with { GripPerSecond = 0, ClosedGrip = 0 };
            foreach (double courage in new[] { 100.0, 1 })
            {
                Fight fight = NewFight(b, 5);
                var sides = new List<Side>();
                double lasted = 0, least = 99, most = 0, first = 0;
                for (int i = 0; i < 60 * 2000; i++)
                {
                    Side? before = fight.Reaching;
                    fight.Step(Dt, courage);
                    if (fight.Reaching is { } side && before is null)
                        sides.Add(side);
                    first += sides.Count == 0 ? Dt : 0;
                    if (before is not null && fight.Reaching is null)
                        (least, most, lasted) = (Math.Min(least, lasted), Math.Max(most, lasted), 0);
                    else if (fight.Reaching is not null)
                        lasted += Dt;
                }

                output.WriteLine($"HANDS {d}, courage {courage}: {least:0.00} to {most:0.00} s, first after {first:0.0} s");
                Assert.True(least >= 0.7, $"Value: {least}");
                Assert.True(first >= 1);
                Assert.InRange(sides.Average(s => s == Side.Left ? 1.0 : 0), 0.45, 0.55);
                Assert.DoesNotContain(Enumerable.Range(0, sides.Count - 3), i => sides.Skip(i).Take(4).Distinct().Count() == 1);
            }
        }

        Assert.True(GameBalance.For(Difficulty.Easy).ReachSeconds > GameBalance.For(Difficulty.Normal).ReachSeconds);
        Assert.True(GameBalance.For(Difficulty.Normal).ReachSeconds > GameBalance.For(Difficulty.Hard).ReachSeconds);
    }

    [Fact]
    public void T_FIG_3e_AnArmThatADogHoldsDoesNotReach()
    {
        GameBalance b = GameBalance.For(Difficulty.Normal) with { GripPerSecond = 0 };
        foreach (Side held in Enum.GetValues<Side>())
        {
            Fight fight = NewFight(b, 9);
            while (fight.Reaching != held)
                Assert.True(fight.Step(Dt) is null || fight.Grip < 100);
            double grip = fight.Grip;
            // The dog takes hold in the middle of a reach.
            Assert.Null(fight.Step(Dt, held: held));
            Assert.Null(fight.Reaching);
            Assert.Equal(grip, fight.Grip);
            int others = 0;
            for (int i = 0; i < 60 * 10; i++)
            {
                fight.Step(Dt, held: held);
                Assert.NotEqual(held, fight.Reaching);
                others += fight.Reaching is not null ? 1 : 0;
            }

            Assert.True(others > 60);
        }
    }

    [Fact]
    public void T_FIG_4_TheCatONineTailsWearsOut()
    {
        Game game = Held(difficulty: Difficulty.Easy);
        game.Belongings.TakeCatONineTails();
        GameBalance b = game.Balance;
        Assert.True(b.CatCourage >= 1.8 * b.WhipCourage && b.CatGrip > b.WhipGrip);
        for (int i = 8; i > 1; i--)
        {
            Assert.Equal((i, DefenseKind.CatONineTails), (game.Belongings.CatStrikes, game.Belongings.InHand));
            game.Silbon.Recover(60);
            Assert.Equal(-b.CatCourage, Change(game, Toward(WaitForHand(game))).Courage);
        }

        game.TakeEvents();
        // A blow on the wrong side wears it too.
        game.Advance(Dt, Press(Toward(Other(WaitForHand(game)))));
        Assert.Contains(game.TakeEvents(), e => e.Caption == "THE CAT-O'-NINE-TAILS IS WORN OUT");
        Assert.Equal((0, DefenseKind.Whip), (game.Belongings.CatStrikes, game.Belongings.InHand));
    }

    [Fact]
    public void T_FIG_5_Chili()
    {
        Game game = Held();
        GameBalance b = game.Balance;
        Assert.Equal(5, Enumerable.Range(0, 6).Sum(_ => game.Belongings.AddChili(1)));
        while (game.Fight!.Grip < 40)
            game.Advance(Dt, default);
        while (game.Fight!.Reaching is not null)
            game.Advance(Dt, default);
        Assert.Equal((-b.ChiliGrip, -b.ChiliCourage), Change(game, PlayerActions.Chili));
        Assert.Equal((4, true), (game.Belongings.Chili, game.Silbon.IsBlinded));
        // Blinded, his hands are slow.
        WaitForHand(game, 0.01);
        double time = 0;
        while (game.Fight!.Reaching is not null && game.Silbon.IsBlinded)
        {
            game.Advance(Dt, default);
            time += Dt;
        }

        Assert.True(time > b.ReachSeconds * 1.2, $"Value: {time}");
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
            GameEvent e = defending.Press(what, him, null, distance).Single();
            Assert.Equal(100 - loss, him.Courage);
            Assert.Equal(loss > 0, e is Struck);
            Assert.Equal(loss > 0 && what == PlayerActions.Chili, him.IsBlinded);
            Assert.Equal(loss > 0 && what == PlayerActions.Chili ? 0 : 1, have.Chili);
            // A try that can't reach him costs no time.
            Assert.Equal(loss == 0, defending.IsReady);
            // The keys for turning are no blows out here.
            Assert.Empty(defending.Press(PlayerActions.StrikeLeft | PlayerActions.StrikeRight, him, null, distance));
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
        Game game = new(new GameOptions("blind", Difficulty.Normal));
        game.Belongings.AddChili(1);
        new Walker().Play(game, g => g.Paused = g.Silbon.Position.DistanceTo(g.Player.Position) < 11, untilPaused: true);
        game.Paused = false;
        game.Advance(Dt, Press(PlayerActions.Chili));
        Assert.Equal("HE CAN'T SEE! RUN OR HIDE!", game.Caption.Main);
        Wait(game, game.Balance.BlindSeconds + 0.1);
        Assert.NotEqual("HE CAN'T SEE! RUN OR HIDE!", game.Caption.Main);
    }

    [Fact]
    public void T_FIG_6c_ALashGivesAHiddenPlayerAway()
    {
        Game game = new(new GameOptions("lash", Difficulty.Normal));
        new Hider().Play(game, g => g.Paused = g.Player.IsHidden && g.Silbon.State == SilbonStateKind.Searching, untilPaused: true);
        game.Paused = false;
        Assert.True(game.Player.IsHidden);
        // Out of reach the whip does nothing, and nobody is given away.
        Assert.True(game.Silbon.Position.DistanceTo(game.Player.Position) > 5.5);
        game.Advance(Dt, Press(PlayerActions.Strike));
        Assert.True(game.Player.IsHidden);
        game.Player.GiveAway();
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
                Game game = new(new GameOptions($"lash {i}", Difficulty.Easy));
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
        Assert.Equal("STRIKE WITH ← OR →  (A OR D)", game.TakeEvents().OfType<Refused>().Single().Caption);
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
    private static (bool Won, double Share, double Seconds) Play(int seed, Difficulty difficulty, IHands hands, bool whip = true, int dogs = 0, int chili = 0, double? bravery = null, double chiliFrom = 0)
    {
        GameBalance b = GameBalance.For(difficulty);
        var random = new SeededRandom((ulong)seed);
        var player = new Vec2(0, 0);
        var him = new Silbon(new Vec2(0, 2), WorldGenerator.Create(1, 1, b), b, new SeededRandom(1));
        var fight = new Fight(b, random);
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
            foreach (GameEvent e in defending.Press(pressed, him, fight, 2))
            {
                away += e is Struck { Side: not null } ? 1 : 0;
                all += e is Struck { Side: not null } or HandClosed ? 1 : 0;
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
            (bool Won, double Share, double Seconds)[] fights = [.. Enumerable.Range(0, 6000).Select(i => Play(i, d, new Hands(i % 101 / 100.0, new SeededRandom((ulong)i))))];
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

    [Fact]
    public void T_FIG_7b_HammeringTheKeysLoses()
    {
        var tooMany = new List<string>();
        foreach (Difficulty d in Enum.GetValues<Difficulty>())
            foreach ((int dogs, int chili, double most) in new[] { (0, 0, 0.05), (1, 2, 0.15), (3, 2, 0.4) })
                foreach (double every in new[] { 0.08, 0.15, 0.3, 0.7 })
                    foreach (bool bothSides in new[] { true, false })
                    {
                        double won = Enumerable.Range(0, 600).Average(i => Play(i, d, new Hammering(every, bothSides), dogs: dogs, chili: chili, chiliFrom: 30).Won ? 1.0 : 0);
                        string what = $"HAMMERING {d}, {dogs} dogs, {chili} chili, every {every} s, {(bothSides ? "both sides" : "one side")}: {won:P0}";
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
                Enumerable.Range(0, 1000).Average(i => Play(i, d, new Idle(), dogs: dogs, chili: chili, bravery: bravery).Won ? 1.0 : 0);
            output.WriteLine($"NO STRIKES {d}: " + string.Join(", ", from dogs in new[] { 0, 1, 2, 3 } from chili in new[] { 0, 2, 5 } select $"{dogs} dogs and {chili} chili {Rate(dogs, chili):P0}"));
            output.WriteLine($"NO STRIKES {d}, chili kept for later: 3 dogs and 2 chili {Enumerable.Range(0, 1000).Average(i => Play(i, d, new Idle(), dogs: 3, chili: 2, chiliFrom: 50).Won ? 1.0 : 0):P0}");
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
            double Rate(int dogs, int chili) => Enumerable.Range(0, 500).Average(i => Play(i, d, new Person(slow, 0.05, new SeededRandom((ulong)i)), dogs: dogs, chili: chili, chiliFrom: 50).Won ? 1.0 : 0);
            (double alone, double chili, double dog, double all) = (Rate(0, 0), Rate(0, 2), Rate(1, 0), Rate(2, 2));
            output.WriteLine($"HELP {d}: alone {alone:P0}, 2 chili {chili:P0}, a dog {dog:P0}, 2 dogs and 2 chili {all:P0}");
            Assert.True(chili > alone + 0.05 && dog > alone && all > alone + 0.25, $"Value: {alone:P0} {chili:P0} {dog:P0} {all:P0}");
        }
    }

    [Fact]
    public void T_FIG_8_DrivenOffAndGone()
    {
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
                double distance = g.Silbon.Position.DistanceTo(g.Player.Position);
                if (gone > 12 && gone < 120)
                    Assert.True(distance >= 495, $"Value: {distance:0} m after {gone:0} s");
                if (gone < 120)
                    Assert.Equal(WhistleLevel.None, g.Whistle.Level);
                g.Paused = gone > 125 && g.Whistle.Level != WhistleLevel.None;
            }, untilPaused: true);
            Assert.True(game.Status == GameStatus.Home || (gone > 120 && game.Silbon.Courage == 100), $"Value: {game.Status} after {gone}");
            Assert.True(game.Whistle.Level is WhistleLevel.None or WhistleLevel.Loud);
        }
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
            double Rate(double seconds) => Enumerable.Range(0, 500).Average(i => Play(i, d, new Person(seconds, 0.05, new SeededRandom((ulong)i))).Won ? 1.0 : 0);
            (double Seconds, double Won)[] all = [.. new[] { 0.5, 0.6, 0.7, 0.8, 0.9, 1.0, 1.2 }.Select(s => (s, Rate(s)))];
            output.WriteLine($"PEOPLE {d}, whip only: " + string.Join(", ", all.Select(a => $"{a.Seconds} s {a.Won:P0}")));
            if (d == Difficulty.Easy)
                Assert.True(all.Single(a => a.Seconds == 0.9).Won > 0.9);
            if (d == Difficulty.Normal)
                Assert.True(all.Single(a => a.Seconds == 0.6).Won > 0.9);
        }
    }

    [Fact]
    public void T_WHI_3d_WordsInStage2() =>
        Assert.Equal("THE WHISTLE HAS STOPPED. RUN, HIDE OR FIGHT!",
            Captions.Whistle(new(WhistleLevel.Silent, Direction.Behind, 3, 0), Direction.Behind, false, Difficulty.Normal).Main);
}
