using System.Reflection;
using Xunit.Abstractions;

namespace ElSilbon.Core.Tests;

/// <summary>The ending at Juan's door: he counts the bones, and Juan drives him off.</summary>
public class HomeTests(ITestOutputHelper output)
{
    private const double Dt = Game.StepSeconds;

    /// <summary>A short night with him, Juan put on the road this far from his door, with nothing in his hands.</summary>
    private static Game Near(string seed, double meters, Difficulty difficulty = Difficulty.Normal, int start = 300, bool armed = false)
    {
        Game game = new(GameOptions.Short(seed, difficulty, start));
        if (!armed)
            game.Belongings.LoseWeapons();
        RoadPath road = game.World.Stretches[^1].Main;
        double along = road.Length;
        while (along > 0 && road.PointAt(along).DistanceTo(game.World.HomeSeat) < meters)
            along -= 1;
        typeof(Player).GetMethod("StepTo", BindingFlags.NonPublic | BindingFlags.Instance)!.Invoke(game.Player, [road.PointAt(along), road.HeadingAt(along)]);
        return game;
    }

    /// <summary>Walks to his door and fights with these hands, until the night ends.</summary>
    private sealed class ToTheDoor(IHands hands) : ComputerPlayer
    {
        protected override PlayerInput Decide(Game game)
        {
            if (game.Fight is { } fight)
                return new PlayerInput(0, 0, 0, false, hands.Decide(fight, Frame));
            double toDoor = game.Player.Position.HeadingTo(game.World.HomeSeat);
            return Toward(game, game.Player.Position.DistanceTo(game.World.HomeSeat) > 30 ? OnAlong(game) : toDoor, false);
        }
    }

    /// <summary>For T_SEE_1: what the screen says on the way to the door and while he counts.</summary>
    internal static List<GameEvent> EventsAtTheDoor()
    {
        var told = new List<GameEvent>();
        Game game = Near("told", 270);
        new Walker().Play(game, g =>
        {
            told.AddRange(g.TakeEvents());
            g.Paused = g.Player.Position.DistanceTo(g.World.HomeSeat) < 56;
        }, untilPaused: true);
        game.Paused = false;
        for (int i = 0; i < 60 * 50; i++)
            game.Advance(Dt, default);
        told.AddRange(game.TakeEvents());
        return told;
    }

    /// <summary>T-HOM-9: there is nowhere to hide from him here, so the screen doesn't say so (ES-027).</summary>
    [Fact]
    public void T_HOM_9_TheWordsAtTheDoorSayWhatHelpsThere()
    {
        foreach (bool armed in new[] { false, true })
        {
            Game game = Near("door words", 270, armed: armed);
            if (armed)
                game.Belongings.AddChili(2);
            var said = new HashSet<string>();
            new Walker().Play(game, g =>
            {
                if (g.HomeCount is not null && g.Fight is null && g.Status == GameStatus.Playing)
                    said.Add($"{g.Caption.Main} {g.Caption.Detail}");
                g.Paused = g.Fight is not null;
            }, untilPaused: true);
            Assert.Contains(said, s => s.StartsWith("HE SITS AT YOUR DOOR. DRIVE HIM OFF!", StringComparison.Ordinal));
            Assert.Contains(said, s => s.StartsWith("HE COMES AT YOU! FIGHT!", StringComparison.Ordinal));
            Assert.All(said, s => Assert.DoesNotContain("HIDE", s, StringComparison.Ordinal));
            Assert.All(said, s => Assert.DoesNotContain("WHISTLE", s, StringComparison.Ordinal));
            Assert.All(said, s => Assert.Contains(armed ? "3 throws chili" : "Go up to him and fight", s, StringComparison.Ordinal));
            if (armed)
                Assert.All(said, s => Assert.Contains("Space strikes", s, StringComparison.Ordinal));
        }
    }

    [Fact]
    public void T_HOM_1_HeIsAtTheDoor()
    {
        for (int n = 0; n < 8; n++)
        {
            Game game = Near($"door {n}", 270);
            var told = new List<GameEvent>();
            new Walker().Play(game, g =>
            {
                told.AddRange(g.TakeEvents());
                g.Paused = g.Player.Position.DistanceTo(g.World.HomeSeat) < 59;
            }, untilPaused: true);
            game.Paused = false;
            Assert.Contains(told, e => e is HeRushesToTheDoor);
            Assert.Equal(SilbonStateKind.AtTheDoor, game.Silbon.State);
            Assert.True(game.Silbon.Position.DistanceTo(game.World.HomeSeat) < 0.5);
            game.Advance(Dt, default);
            told.AddRange(game.TakeEvents());
            Assert.Contains(told, e => e is CountStarted);
            Assert.InRange(game.HomeCount!.SecondsLeft, game.Balance.HomeCountSeconds - 2, game.Balance.HomeCountSeconds);
            Assert.Equal(2, game.Dogs.All.Count(d => d.IsHomeDog));
            Assert.Equal(["CANELA", "NEGRO"], game.Dogs.All.Where(d => d.IsHomeDog).Select(d => d.Name).Order());
        }
    }

    [Theory]
    [InlineData(Difficulty.Easy, 50)]
    [InlineData(Difficulty.Normal, 40)]
    [InlineData(Difficulty.Hard, 35)]
    public void T_HOM_2_TheCount(Difficulty difficulty, int seconds)
    {
        Game game = Near($"count {difficulty}", 56, difficulty);
        for (int i = 0; i < 60 * 60 && game.HomeCount?.IsCounting != true; i++)
            game.Advance(Dt, default);
        Assert.True(game.HomeCount!.IsCounting);
        // A pause stops it.
        game.Paused = true;
        double left = game.HomeCount.SecondsLeft;
        game.Advance(1, default);
        Assert.Equal(left, game.HomeCount.SecondsLeft);
        game.Paused = false;
        double counted = 0;
        while (!game.HomeCount.IsFinished)
        {
            game.Advance(Dt, default);
            counted += Dt;
            Assert.True(game.HomeCount.Counted <= seconds);
        }

        Assert.InRange(counted, left - 0.05, left + 0.05);
        Assert.Equal(seconds, game.HomeCount.Counted);
        Assert.Contains(game.TakeEvents(), e => e is CountFinished);
        Assert.Equal(GameStatus.Playing, game.Status);
    }

    /// <summary>He whistles on Juan's way to the gate, and then he counts, and has no mouth to whistle with.</summary>
    [Fact]
    public void T_SND_9b_HeDoesNotWhistleWhileHeCounts()
    {
        Game game = Near("mouth", 130);
        for (int i = 0; i < 60 * 25; i++)
            game.Advance(Dt, default);
        Assert.True(game.HomeCount is not { IsCounting: true } && game.Silbon.State == SilbonStateKind.AtTheDoor, $"Value: {game.Silbon.State}");
        Assert.Contains(game.TakeEvents(), e => e is WhistleNote);
        game = Near("mouth", 56);
        for (int i = 0; i < 60 * 60 && game.HomeCount?.IsCounting != true; i++)
            game.Advance(Dt, default);
        game.TakeEvents();
        for (int i = 0; i < 60 * 25; i++)
            game.Advance(Dt, default);
        Assert.True(game.HomeCount!.IsCounting && game.Whistle.Loudness > 0, $"Value: loudness {game.Whistle.Loudness}");
        Assert.DoesNotContain(game.TakeEvents(), e => e is WhistleNote);
    }

    /// <summary>How fights at the door end, with these hands.</summary>
    private (int Won, int Lost, double Seconds) Fights(Difficulty difficulty, Func<int, IHands> hands, int count, double drunk = 0, int drivenOff = 0, bool armed = false)
    {
        int won = 0, lost = 0;
        double seconds = 0;
        object gate = new();
        Parallel.For(0, count, i =>
        {
            Game game = Near($"home {difficulty} {i}", 70, difficulty, armed: armed);
            game.Drink.Add(drunk);
            object tricks = typeof(Game).GetField("_tricks", BindingFlags.NonPublic | BindingFlags.Instance)!.GetValue(game)!;
            for (int k = 0; k < drivenOff; k++)
                ((Tricks)tricks).DrivenOff();
            double from = 0;
            new ToTheDoor(hands(i)).Play(game, g => from = g.Fight is null ? from : from + ComputerPlayer.Frame);
            lock (gate)
            {
                won += game.Status == GameStatus.Home ? 1 : 0;
                lost += game.Status == GameStatus.Captured ? 1 : 0;
                seconds += from;
            }
        });
        return (won, lost, seconds / count);
    }

    [Theory]
    [InlineData(Difficulty.Easy)]
    [InlineData(Difficulty.Normal)]
    [InlineData(Difficulty.Hard)]
    public void T_HOM_5_BareHandsAlwaysWin(Difficulty difficulty)
    {
        foreach ((double drunk, int drivenOff) in new[] { (0.0, 0), (50, 2), (100, 5) })
        {
            (int won, int lost, double seconds) = Fights(difficulty, i => new Person(0.9, 0, new SeededRandom((ulong)i)), 34, drunk, drivenOff);
            output.WriteLine($"RATES home, {difficulty}, drunk {drunk}, driven off {drivenOff} times before: won {won} of 34 in {seconds:0} s");
            Assert.Equal(34, won);
        }

        (int hammered, _, _) = Fights(difficulty, _ => new Hammering(0.3, PlayerActions.StrikeLeft, PlayerActions.StrikeRight), 20);
        (int idle, _, _) = Fights(difficulty, _ => new Idle(), 20);
        Assert.Equal((0, 0), (hammered, idle));
    }

    [Theory]
    [InlineData(Difficulty.Normal)]
    [InlineData(Difficulty.Hard)]
    public void T_HOM_5b_AWhipIsNoWorseThanBareHands(Difficulty difficulty)
    {
        (int bare, _, double bareSeconds) = Fights(difficulty, i => new Person(0.9, 0, new SeededRandom((ulong)i)), 20);
        (int whip, _, double whipSeconds) = Fights(difficulty, i => new Person(0.9, 0, new SeededRandom((ulong)i)), 20, armed: true);
        output.WriteLine($"RATES home, {difficulty}: bare hands {bare} of 20 in {bareSeconds:0.0} s, with the whip {whip} of 20 in {whipSeconds:0.0} s");
        Assert.Equal((20, 20), (bare, whip));
        Assert.True(whipSeconds <= bareSeconds + 0.5, $"Value: {whipSeconds:0.0} s with the whip, {bareSeconds:0.0} s bare-handed");
    }

    [Fact]
    public void T_HOM_11_HeIsNotWornDownFromAfar()
    {
        // Whip and chili from a few meters, again and again: he gets up and takes hold, as anywhere else.
        foreach (double away in new[] { 4.0, 10 })
        {
            Game game = Near($"afar {away}", 56, armed: true);
            game.Belongings.AddChili(5);
            for (int i = 0; i < 60 * 40 && !game.Silbon.IsSitting; i++)
                game.Advance(Dt, default);
            Assert.True(game.Silbon.IsSitting);
            Vec2 seat = game.World.HomeSeat, juan = game.World.OnLand(seat + Vec2.FromHeading(game.Player.Position.HeadingTo(seat) + Math.PI) * away);
            typeof(Player).GetMethod("StepTo", BindingFlags.NonPublic | BindingFlags.Instance)!.Invoke(game.Player, [juan, juan.HeadingTo(seat)]);
            bool held = false;
            for (int i = 0; i < 60 * 90 && game.Status == GameStatus.Playing && !held; i++)
            {
                PlayerActions press = i % 90 == 0 ? (away < 6 ? PlayerActions.Strike : PlayerActions.Chili) : PlayerActions.None;
                game.Advance(Dt, new PlayerInput(0, 0, 0, false, press));
                held = game.Fight is not null;
            }

            Assert.True(held, $"Value: from {away} m the night ended {game.Status} without a fight");
        }
    }

    [Fact]
    public void T_HOM_3_FullOrHalf()
    {
        foreach (bool waits in new[] { false, true })
        {
            Game game = Near($"bonus {waits}", 56);
            for (int i = 0; i < 60 * 70 && (waits ? game.HomeCount?.IsFinished != true : game.HomeCount?.IsCounting != true); i++)
                game.Advance(Dt, default);
            double minutes = game.Clock.MinutesLeft;
            new ToTheDoor(new Hands(1, new SeededRandom(4))).Play(game);
            Assert.Equal(GameStatus.Home, game.Status);
            Assert.Equal(waits ? 1500 : 3000, game.Score.ForHome);
            Assert.InRange(game.Score.ForTime, (int)(minutes - 15) * 5, (int)minutes * 5);
        }
    }

    [Fact]
    public void T_HOM_6_TheEndingBeginsWhateverHeWasDoing()
    {
        foreach (string was in new[] { "hunting", "driven off", "far" })
        {
            Game game = Near($"whatever {was}", 262);
            Vec2 juan = game.Player.Position;
            if (was == "driven off")
                game.Silbon.Frighten(100);
            else
                typeof(Silbon).GetProperty("Position")!.SetValue(game.Silbon, game.World.OnLand(juan + Vec2.FromHeading(game.Player.Heading + 2) * (was == "far" ? 600 : 60)));
            game.Advance(Dt, default);
            new Walker().Play(game, g => g.Paused = g.Player.Position.DistanceTo(g.World.HomeSeat) < 200, untilPaused: true);
            game.Paused = false;
            for (int i = 0; i < 60 * 20; i++)
                game.Advance(Dt, default);
            Assert.True(game.Silbon.State == SilbonStateKind.AtTheDoor && game.Silbon.Position.DistanceTo(game.World.HomeSeat) < 0.5, $"Value: {was}: {game.Silbon.State}, {game.Silbon.Position.DistanceTo(game.World.HomeSeat):0} m from the door");
            Assert.Equal(150, game.Silbon.Courage);
        }
    }

    [Fact]
    public void T_HOM_10_AChiliBushByTheFence()
    {
        for (int n = 0; n < 12; n++)
        {
            Game game = new(GameOptions.Short($"bush {n}", Difficulty.Normal));
            Find bush = Assert.Single(game.Finds, f => f.Kind == FindKind.Chili && f.Position.DistanceTo(game.World.HomeHouse.Door) < 25);
            Assert.InRange(bush.Position.DistanceTo(game.World.HomeHouse.Door), 18, 22);
            Assert.Equal(2, bush.Count);
            Assert.True(game.World.IsFree(bush.Position, bush.Position, 0.5));
        }
    }

    /// <summary>He takes hold of Juan where he stands.</summary>
    private static void HoldNow(Game game)
    {
        Type silbon = typeof(Silbon);
        silbon.GetProperty("Position")!.SetValue(game.Silbon, game.Player.Position + Vec2.FromHeading(game.Player.Heading) * 1.5);
        silbon.GetField("_state", BindingFlags.NonPublic | BindingFlags.Instance)!.SetValue(game.Silbon, Activator.CreateInstance(silbon.Assembly.GetType("ElSilbon.Core.Holding")!, true));
        game.Advance(Dt, default);
        Assert.NotNull(game.Fight);
    }

    [Fact]
    public void T_HOM_6b_HeldOrRescuedOnTheWayHome()
    {
        foreach ((string how, double meters) in new[] { ("held", 262.0), ("held inside", 240), ("rescued", 262) })
        {
            Game game = Near($"on the way {how}", meters, armed: how != "rescued");
            if (how == "rescued")
                HasDanced(game);
            HoldNow(game);
            // Held, he is driven off after a while; a dancer who does nothing is rescued.
            for (int i = 0; i < 60 * 120 && game.Fight is not null; i++)
            {
                if (how != "rescued" && i == 60 * 3)
                    game.Silbon.Frighten(1000);
                game.Advance(Dt, default);
            }

            Assert.Null(game.Fight);
            Assert.Equal(GameStatus.Playing, game.Status);
            new ToTheDoor(new Person(0.9, 0, new SeededRandom(4))).Play(game, g => g.Paused = g.Silbon.IsSitting && g.Player.Position.DistanceTo(g.World.HomeSeat) < 59, untilPaused: true);
            Assert.True(game.Silbon.State == SilbonStateKind.AtTheDoor && game.Silbon.IsSitting, $"Value: {how}: {game.Silbon.State}, {game.Status}");
            game.Paused = false;
            new ToTheDoor(new Person(0.9, 0, new SeededRandom(5))).Play(game);
            Assert.Equal(GameStatus.Home, game.Status);
        }
    }

    private static void HasDanced(Game game)
    {
        var pasts = (System.Collections.IDictionary)typeof(Game).GetField("_pasts", BindingFlags.NonPublic | BindingFlags.Instance)!.GetValue(game)!;
        var past = new VillagePast();
        typeof(VillagePast).GetProperty("HasDanced")!.SetValue(past, true);
        pasts[0] = past;
    }

    [Fact]
    public void T_HOM_7_DawnAtTheDoor()
    {
        Game game = Near("dawn", 56, start: 625);
        new ToTheDoor(new Idle()).Play(game);
        Assert.Equal(GameStatus.Dawn, game.Status);
        Assert.Equal(0, game.Score.ForHome);
    }

    [Fact]
    public void T_HOM_8_NoRescueAtHome()
    {
        Game game = Near("no rescue", 70);
        var pasts = (System.Collections.IDictionary)typeof(Game).GetField("_pasts", BindingFlags.NonPublic | BindingFlags.Instance)!.GetValue(game)!;
        var past = new VillagePast();
        typeof(VillagePast).GetProperty("HasDanced")!.SetValue(past, true);
        pasts[0] = past;
        new ToTheDoor(new Idle()).Play(game);
        Assert.Equal(GameStatus.Captured, game.Status);
    }

    [Fact]
    public void T_HOM_9_HisOwnDogsNeverTire()
    {
        Game game = Near("dogs", 70);
        bool attacked = false;
        new ToTheDoor(new Person(0.9, 0, new SeededRandom(2))).Play(game, g =>
        {
            foreach (Dog dog in g.Dogs.All.Where(d => d.IsHomeDog))
            {
                Assert.False(dog.IsTired);
                Assert.NotEqual(DogState.RunningOff, dog.State);
                attacked |= g.Fight is not null && dog.State == DogState.Attacking;
            }
        });
        Assert.True(attacked);
        Assert.DoesNotContain(game.Dogs.Friends, d => d.IsHomeDog);
        // One on each side of him.
        Assert.Equal([Side.Left, Side.Right], game.Dogs.All.Where(d => d.IsHomeDog).Select(game.Dogs.SideOf));
    }

    /// <summary>ES-023: each bone is told, with its number, so that the screen can throw it into his bag.</summary>
    [Fact]
    public void T_HOM_8_EachBoneIsTold()
    {
        Game game = Near("bones", 58);
        var bones = new List<(int Number, double At)>();
        double now = 0;
        bool fought = false;
        for (int i = 0; i < 60 * 120 && game.Status == GameStatus.Playing && game.HomeCount is not { IsFinished: true }; i++)
        {
            // In the middle there is a pause.
            if (i == 2000)
            {
                game.Paused = true;
                for (int k = 0; k < 300; k++)
                    game.Advance(Dt, default);
                Assert.DoesNotContain(game.TakeEvents(), e => e is BoneCounted);
                game.Paused = false;
            }

            game.Silbon.TakeHeart(200);
            if (game.Fight is { } fight)
            {
                fought = true;
                fight.Loosen(100);
            }

            game.Advance(Dt, new PlayerInput(1, 0, 0, false));
            now += Dt;
            bones.AddRange(game.TakeEvents().OfType<BoneCounted>().Select(b => (b.Number, now)));
        }

        Assert.True(fought, "Value: he never took hold");
        Assert.Equal(Enumerable.Range(1, 40), bones.Select(b => b.Number));
        for (int i = 1; i < bones.Count; i++)
            Assert.InRange(bones[i].At - bones[i - 1].At, 0.95, 1.05);
    }

    [Theory]
    [InlineData(1, "uno", "one")]
    [InlineData(10, "diez", "ten")]
    [InlineData(15, "quince", "fifteen")]
    [InlineData(16, "dieciséis", "sixteen")]
    [InlineData(20, "veinte", "twenty")]
    [InlineData(21, "veintiuno", "twenty-one")]
    [InlineData(22, "veintidós", "twenty-two")]
    [InlineData(23, "veintitrés", "twenty-three")]
    [InlineData(26, "veintiséis", "twenty-six")]
    [InlineData(30, "treinta", "thirty")]
    [InlineData(31, "treinta y uno", "thirty-one")]
    [InlineData(48, "cuarenta y ocho", "forty-eight")]
    [InlineData(50, "cincuenta", "fifty")]
    public void T_HOM_8b_TheNumbersInWords(int number, string spanish, string english)
    {
        Assert.Equal(spanish, NumberWords.Spanish(number));
        Assert.Equal(english, NumberWords.English(number));
    }
}
