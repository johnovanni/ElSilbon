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

    /// <summary>How fights at the door end, with these hands.</summary>
    private (int Won, int Lost, double Seconds) Fights(Difficulty difficulty, Func<int, IHands> hands, int count, double drunk = 0, int drivenOff = 0)
    {
        int won = 0, lost = 0;
        double seconds = 0;
        object gate = new();
        Parallel.For(0, count, i =>
        {
            Game game = Near($"home {difficulty} {i}", 70, difficulty);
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
    }
}
