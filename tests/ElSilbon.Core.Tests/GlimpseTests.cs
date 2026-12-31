namespace ElSilbon.Core.Tests;

/// <summary>He darts across the road far ahead, or a shadow like him slips by among the plants.</summary>
public class GlimpseTests
{
    private static readonly GameBalance B = GameBalance.For(Difficulty.Normal);

    /// <summary>One moment of a glimpse: where everybody was.</summary>
    private sealed record Moment(double Time, bool IsHim, Vec2 Juan, double Heading, Vec2 Him, Vec2 Seen, double View, SilbonStateKind State, bool Quiet, WhistleReading Whistle);

    private sealed record Night(string Name, GameStatus Status, int Villages, List<List<Moment>> Glimpses, World World, int EventsOfHim, int EventsOfShadow, double Nearest);

    private static readonly Lazy<Night[]> Nights = new(() =>
    {
        var nights = new Night[24];
        Parallel.For(0, nights.Length, i =>
        {
            // Every other one runs and hides, and the others spend whole nights with songs and rides.
            var game = new Game(new GameOptions($"glimpse {i}", Difficulty.Normal));
            ComputerPlayer player = i % 2 == 0
                ? new Traveler(new Habits(), new Person(0.8, 0.02, new SeededRandom((ulong)i)))
                : new Traveler(new Habits(Cups: i % 4 == 1 ? 1 : 0, Rides: i % 4 == 1 ? [] : [VillageChoice.Horse]), new Person(0.8, 0.02, new SeededRandom((ulong)i)));
            var glimpses = new List<List<Moment>>();
            (bool was, double sinceVillage, int him, int shadow, double nearest) = (false, 0, 0, 0, double.MaxValue);
            player.Play(game, g =>
            {
                sinceVillage = g.World.VillageAt(g.Player.Position) is null ? sinceVillage + ComputerPlayer.Frame : 0;
                foreach (Glimpsed e in g.TakeEvents().OfType<Glimpsed>())
                    (him, shadow) = e.IsHim ? (him + 1, shadow) : (him, shadow + 1);
                bool isHim = g.Silbon.IsCrossing;
                if (g.Silbon.State == SilbonStateKind.Darting)
                    nearest = Math.Min(nearest, g.Silbon.Position.DistanceTo(g.Player.Position));
                bool now = isHim || g.Glimpses.Now is not null;
                if (now && !was)
                    glimpses.Add([]);
                if (now)
                    glimpses[^1].Add(new Moment(g.Clock.Minutes, isHim, g.Player.Position, g.Player.Heading, g.Silbon.Position, isHim ? g.Silbon.Position : g.Glimpses.Now!.Value.Position,
                        g.ViewDistance, g.Silbon.State, g.Fight is null && !g.IsHunted && g.Rain == 0 && sinceVillage > 59 && g.Rides.Current is not Boat && g.HomeCount is null, g.Whistle));
                was = now;
            });
            nights[i] = new Night($"glimpse {i}", game.Status, game.Score.Villages, glimpses, game.World, him, shadow, nearest);
        });
        return nights;
    });

    /// <summary>Together two or three in a whole night, of each kind some.</summary>
    [Fact]
    public void T_ENC_16a_TwoOrThreeInANight()
    {
        Night[] whole = [.. Nights.Value.Where(n => n.Villages >= 3)];
        Assert.True(whole.Length >= 10, $"Value: only {whole.Length} long nights");
        Assert.All(Nights.Value, n => Assert.True(n.Glimpses.Count <= 3, $"Value: {n.Glimpses.Count} in {n.Name}"));
        double average = whole.Average(n => n.Glimpses.Count);
        Assert.InRange(average, 1.7, 3);
        Assert.True(Nights.Value.Sum(n => n.EventsOfHim) >= 10, $"Value: he himself only {Nights.Value.Sum(n => n.EventsOfHim)} times");
        Assert.True(Nights.Value.Sum(n => n.EventsOfShadow) >= 10, $"Value: a shadow only {Nights.Value.Sum(n => n.EventsOfShadow)} times");
        Assert.All(Nights.Value, n => Assert.True(n.Glimpses.Count == n.EventsOfHim + n.EventsOfShadow, $"Value: {n.Glimpses.Count} seen, him {n.EventsOfHim}, shadows {n.EventsOfShadow} in {n.Name}, {n.Status}, last {n.Glimpses.LastOrDefault()?[^1]}"));
    }

    [Fact]
    public void T_ENC_16b_HeCrossesTheRoadFarAhead()
    {
        (Night Night, List<Moment> Dart)[] darts = [.. Nights.Value.SelectMany(n => n.Glimpses.Where(g => g[0].IsHim).Select(g => (n, g)))];
        Assert.True(darts.Length >= 10, $"Value: only {darts.Length}");
        Assert.All(Nights.Value, n => Assert.True(n.Nearest >= 50, $"Value: on his way he comes to {n.Nearest:0} m in {n.Name}"));
        foreach ((Night night, List<Moment> dart) in darts)
        {
            Assert.All(dart, m => Assert.True(m.Quiet, $"Value: not quiet in {night.Name}"));
            Assert.All(dart, m => Assert.True(m.Seen.DistanceTo(m.Juan) >= 50, $"Value: {m.Seen.DistanceTo(m.Juan):0} m in {night.Name}"));
            Moment crossing = dart.MinBy(m => night.World.NearestWay(m.Seen).Distance)!;
            Assert.True(night.World.NearestWay(crossing.Seen).Distance < 2, $"Value: he doesn't cross in {night.Name}");
            Assert.True(crossing.Seen.DistanceTo(crossing.Juan) <= crossing.View * 0.85, $"Value: too far off in {night.Name}");
            // Afterward he may have turned to the bushes, since the whistle has grown faint.
            Assert.True(Math.Abs(Vec2.WrapAngle(dart[0].Juan.HeadingTo(dart[0].Seen) - dart[0].Heading)) < 0.6, $"Value: Juan looks elsewhere in {night.Name}");
            // From among the plants on one side to those on the other, in a moment.
            Assert.True(dart[0].Seen.DistanceTo(dart[^1].Seen) > 25, $"Value: only {dart[0].Seen.DistanceTo(dart[^1].Seen):0} m in {night.Name}");
            Assert.InRange(dart.Count * ComputerPlayer.Frame, 0.8, 4);
        }
    }

    /// <summary>Whatever becomes of it, a glimpse is no way for him to come near: he runs off out of sight and hunts nobody for a while. Then the stretch's encounter can still begin.</summary>
    [Fact]
    public void T_ENC_16d_HeRunsOffAfterwards()
    {
        var seen = new System.Collections.Concurrent.ConcurrentBag<(string What, bool Crossed)>();
        Parallel.For(0, 60, i =>
        {
            // A third of them look away as soon as he starts.
            var game = new Game(new GameOptions($"glimpse {i}", Difficulty.Normal));
            (int kind, double since, bool crossed, bool ended, double farthest) = (i % 3, 0, false, false, 0);
            new Traveler(new Habits(), new Person(0.8, 0.02, new SeededRandom((ulong)i))).Play(game, g =>
            {
                if (ended)
                    return;
                if (g.Silbon.State == SilbonStateKind.Darting)
                {
                    since = 0;
                    crossed |= g.Silbon.IsCrossing;
                    if (kind == 1 && !crossed)
                        Turn(g, Math.PI);
                    farthest = Math.Max(farthest, 1);
                    return;
                }

                if (farthest == 0)
                    return;
                // It is over.
                (ended, double away) = (true, g.Silbon.Position.DistanceTo(g.Player.Position));
                g.Paused = true;
                seen.Add(($"{(away >= 245 ? "far" : $"near {away:0}")} {(g.IsHunted ? "HUNTS" : "")}", crossed));
            }, untilPaused: true);
        });
        Assert.True(seen.Count >= 15 && seen.Any(s => !s.Crossed) && seen.Any(s => s.Crossed), $"Value: {seen.Count} darts, {seen.Count(s => s.Crossed)} crossed");
        Assert.DoesNotContain(seen, s => s.What.Contains("HUNTS"));
        int far = seen.Count(s => s.What.StartsWith("far", StringComparison.Ordinal));
        Assert.True(far >= seen.Count * 0.8, $"Value: {far} of {seen.Count} far: {string.Join(", ", seen)}");

        static void Turn(Game g, double by) =>
            typeof(Player).GetMethod("StepTo", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)!.Invoke(g.Player, [g.Player.Position, g.Player.Heading + by]);
    }

    [Fact]
    public void T_ENC_17a_AShadowSlipsByAndIsGone()
    {
        (Night Night, List<Moment> Slip)[] shadows = [.. Nights.Value.SelectMany(n => n.Glimpses.Where(g => !g[0].IsHim).Select(g => (n, g)))];
        Assert.True(shadows.Length >= 10, $"Value: only {shadows.Length}");
        foreach ((Night night, List<Moment> slip) in shadows)
        {
            Assert.True(slip[0].Quiet, $"Value: not quiet in {night.Name}");
            Assert.InRange(slip[0].Seen.DistanceTo(slip[0].Juan), 42, 72);
            Assert.All(slip, m => Assert.True(m.Seen.DistanceTo(m.Juan) >= 25, $"Value: {m.Seen.DistanceTo(m.Juan):0} m in {night.Name}"));
            Assert.All(slip, m => Assert.True(m.Seen.DistanceTo(m.Him) > 40, $"Value: he is there himself in {night.Name}"));
            Assert.InRange(slip.Count * ComputerPlayer.Frame, 0.8, 3);
            Assert.True(slip[0].Seen.DistanceTo(slip[^1].Seen) > 8, $"Value: it hardly moves in {night.Name}");
            Assert.All(slip, m => Assert.NotEqual(Terrain.Village, night.World.TerrainAt(m.Seen)));
        }
    }

    /// <summary>His whistle tells where he is, whatever Juan sees.</summary>
    [Fact]
    public void T_ENC_17b_TheWhistleTellsTheTruth()
    {
        Moment[] all = [.. Nights.Value.SelectMany(n => n.Glimpses).SelectMany(g => g)];
        Assert.True(all.Length > 500, $"Value: only {all.Length}");
        Assert.All(all.Where(m => m.State != SilbonStateKind.DrivenOff), m => Assert.Equal(WhistleModel.Read(m.Him, m.Juan, m.Heading, B), m.Whistle));
        Assert.All(all.Where(m => m.State == SilbonStateKind.DrivenOff), m => Assert.Equal(default, m.Whistle));
    }

    /// <summary>What was seen before the save isn't seen again, and an older save goes on as well.</summary>
    [Fact]
    public void T_ENC_16c_Saved()
    {
        var saves = new List<NightSave>();
        for (int i = 0; i < 12 && !saves.Any(s => s is { GlimpsesSeen.Count: > 0, Departure: null }); i++)
            new Traveler(new Habits(), new Person(0.9, 0.02, new SeededRandom((ulong)i))).Play(new Game(new GameOptions($"glimpse save {i}", Difficulty.Normal)),
                g => saves.AddRange(g.TakeEvents().OfType<NightSaved>().Select(e => e.Save)));
        NightSave save = saves.First(s => s is { GlimpsesSeen.Count: > 0, Departure: null });
        var again = new List<NightSave>();
        Game loaded = Game.Load(save);
        // Leaving saves it again.
        VillageTests.NoCup(loaded);
        loaded.Village!.Choose(VillageChoice.Walk);
        again.AddRange(loaded.TakeEvents().OfType<NightSaved>().Select(e => e.Save));
        Assert.Equal(save.GlimpsesSeen, again[^1].GlimpsesSeen);
        Assert.Empty(new NightSave
        {
            Options = save.Options, At = 1, Farthest = 1, Tricks = save.Tricks, Pasts = save.Pasts, EncountersMet = [], TrailsStarted = [], Route = [], FindsTaken = [], Dogs = [], Friends = [],
            Mounts = [], VersesLeft = [], DeclinesLeft = [], Luck = [],
        }.GlimpsesSeen);
    }
}
