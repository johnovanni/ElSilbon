using Xunit.Abstractions;

namespace ElSilbon.Core.Tests;

/// <summary>From the first party to the door, as the player plays it.</summary>
public class WholeNightTests(ITestOutputHelper output)
{
    private static readonly VillageChoice[] Rides = [VillageChoice.Horse, VillageChoice.Mule, VillageChoice.Boat];

    [Fact]
    public void T_ENC_14_EveryEncounterIsMetAndNoneTakesHimUnwarned()
    {
        const int nights = 440;
        var met = new int[Enum.GetValues<EncounterKind>().Length];
        var held = new int[met.Length];
        int unwarned = 0;
        Parallel.For(0, nights, i =>
        {
            Game game = new(new GameOptions($"meet {i}", Difficulty.Normal));
            double now = 0, warned = -999;
            EncounterKind? last = null;
            bool wasHeld = false;
            // On foot, as the way is meant to be walked: a horse passes an encounter in seconds, and a boat skips it.
            new Traveler(new Habits(), new Person(0.75, 0.06, new SeededRandom((ulong)i))).Play(game, g =>
            {
                now += ComputerPlayer.Frame;
                foreach (EncounterStarted _ in g.TakeEvents().OfType<EncounterStarted>())
                {
                    last = g.World.NearestWay(g.Player.Position).Stretch.Encounter;
                    Interlocked.Increment(ref met[(int)last.Value]);
                }

                // Warned: the whistle is on screen, or he can be seen.
                if (g.Whistle.Level != WhistleLevel.None || g.Silbon.Position.DistanceTo(g.Player.Position) <= g.ViewDistance)
                    warned = now;
                if (g.Fight is not null && !wasHeld)
                {
                    if (last is { } kind)
                        Interlocked.Increment(ref held[(int)kind]);
                    if (now - warned > 30)
                        Interlocked.Increment(ref unwarned);
                }

                wasHeld = g.Fight is not null;
            });
        });
        output.WriteLine("RATES encounters met: " + string.Join(", ", Enum.GetValues<EncounterKind>().Select(k => $"{k} {met[(int)k]}, held after it {held[(int)k]}")));
        foreach (EncounterKind kind in Enum.GetValues<EncounterKind>())
            Assert.True(met[(int)kind] >= 200, $"Value: {kind} met {met[(int)kind]} times");
        Assert.Equal(0, unwarned);
    }

    [Fact]
    public void T_JRN_12b_WholeNights()
    {
        var kinds = new (string Name, Habits Habits)[]
        {
            ("no cup, on foot", new Habits()),
            ("no cup, with rides", new Habits(Rides: Rides)),
            ("one cup, on foot", new Habits(1)),
            ("one cup, with rides", new Habits(1, Rides: Rides)),
            ("one cup, dance and verses, with rides", new Habits(1, true, true, Rides: Rides)),
            ("no cup, verses, with rides", new Habits(0, Sings: true, Rides: Rides)),
            ("no cup, a dance in every village, with rides", new Habits(0, true, Rides: Rides)),
            ("no cup, dance and verses, with rides", new Habits(0, true, true, Rides: Rides)),
            ("two cups, on foot", new Habits(2)),
            ("two cups, with rides", new Habits(2, Rides: Rides)),
            ("as many cups as there are, with rides", new Habits(9, Rides: Rides)),
            ("no weapon, on foot", new Habits(Arms: false)),
        };
        var homes = new Dictionary<string, (double Home, double Points)>();
        foreach ((string name, Habits habits) in kinds)
        {
            const int many = 24;
            var ends = new (GameStatus Status, int Points, double Minutes, string Clock)[many];
            Parallel.For(0, many, i =>
            {
                Game game = new(new GameOptions($"night {i}", Difficulty.Normal));
                int frames = 0;
                new Traveler(habits, new Person(0.75, 0.06, new SeededRandom((ulong)i))).Play(game, g =>
                {
                    frames++;
                    // What is always true.
                    Assert.True(g.Rides.Current is not Boat || g.Fight is null);
                    Assert.True(g.Rides.Current is Boat || g.World.TerrainAt(g.Player.Position) != Terrain.Water);
                    Assert.False(g.World.IsInRiver(g.Silbon.Position));
                    Assert.Equal(g.Belongings.Money, Math.Max(0, g.Belongings.Money));
                    Assert.True(g.Dogs.Friends.Count <= 3);
                });
                Assert.NotEqual(GameStatus.Playing, game.Status);
                ends[i] = (game.Status, game.Score.Total, frames * ComputerPlayer.Frame / 60, game.Clock.Text);
            });
            double Share(GameStatus status) => ends.Average(e => e.Status == status ? 1 : 0);
            output.WriteLine($"RATES {name}: home {Share(GameStatus.Home):P0}, captured {Share(GameStatus.Captured):P0}, dawn {Share(GameStatus.Dawn):P0}; {ends.Average(e => e.Points):0} points; {ends.Average(e => e.Minutes):0.0} minutes outside villages; home at {string.Join(", ", ends.Where(e => e.Status == GameStatus.Home).Select(e => e.Clock).Take(3))}");
            homes[name] = (Share(GameStatus.Home), ends.Average(e => e.Points));
            if (name == "no cup, on foot")
            {
                // What the village screen says about the way home is about right.
                Game game = new(new GameOptions("night 0", Difficulty.Normal));
                Assert.InRange(game.Village!.MinutesHomeOnFoot / (ends.Average(e => e.Minutes) * 18), 0.85, 1.15);
            }

        }

        // Care is rewarded, a cup in every village can be survived, and drinking on is the end, as the legend says.
        foreach (string careful in new[] { "no cup, on foot", "no cup, with rides" })
            Assert.True(homes[careful].Home >= 0.6, $"Value: {careful}: {homes[careful].Home:P0} get home");
        Assert.True(homes["one cup, with rides"].Home >= 0.4, $"Value: one cup: {homes["one cup, with rides"].Home:P0} get home");
        Assert.True(homes["no cup, verses, with rides"].Points > homes["no cup, with rides"].Points + 300, "Value: singing isn't worth it");
        foreach (string greedy in new[] { "two cups, on foot", "one cup, dance and verses, with rides", "as many cups as there are, with rides" })
            Assert.True(homes[greedy].Home <= 0.3, $"Value: {greedy}: {homes[greedy].Home:P0} get home");
    }
}
