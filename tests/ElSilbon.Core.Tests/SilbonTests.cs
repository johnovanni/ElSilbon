namespace ElSilbon.Core.Tests;

public class SilbonTests
{
    private const double Dt = 1 / 60.0;

    /// <summary>A straight road to the north, with him on it, and no villages near.</summary>
    private sealed class Scene
    {
        public static readonly World Road = MakeRoad();
        public readonly GameBalance B;
        public readonly Silbon Him;
        public Vec2 Player = new(0, 0);
        public bool InJungle, Hidden;
        public double SinceVillage = 999, View = 250;

        public Scene(double distance, Difficulty difficulty = Difficulty.Normal, World? world = null)
        {
            B = GameBalance.For(difficulty);
            Him = new Silbon(new Vec2(0, -distance), world ?? Road, B, new SeededRandom(1));
        }

        public double Distance => Him.Position.DistanceTo(Player);

        public void Go(double seconds, Action<double>? each = null)
        {
            for (int i = 0; i < Math.Round(seconds / Dt); i++)
            {
                each?.Invoke(i * Dt);
                Him.Step(new SilbonSenses(Player, 0, InJungle, Hidden, false, SinceVillage, View), Dt);
            }
        }

        private static World MakeRoad()
        {
            var road = new RoadPath([new Vec2(0, -9000), new Vec2(0, 0), new Vec2(0, 9000)]);
            return new World(1, [new Stretch(0, road, road, 100, EncounterKind.StandingInRoad, null)],
                [new Place("a", new Vec2(0, -9000), false), new Place("b", new Vec2(0, 9000), true)], GameBalance.For(Difficulty.Normal));
        }
    }

    [Fact]
    public void T_SIL_1_ComesNearerFromFarAway()
    {
        var far = new Scene(600);
        far.Go(5);
        Assert.Equal(SilbonStateKind.Wandering, far.Him.State);
        Assert.InRange(far.Distance, 570, 599);

        var stalking = new Scene(300);
        stalking.Go(10);
        Assert.Equal(SilbonStateKind.Stalking, stalking.Him.State);
        Assert.Equal(300 - 35, stalking.Distance, 0);
        Assert.Equal(3.5, stalking.Him.Speed, 6);
    }

    [Theory]
    [InlineData(Difficulty.Easy, 4.5, 5, 7.5)]
    [InlineData(Difficulty.Normal, 5, 6, 8)]
    [InlineData(Difficulty.Hard, 5.5, 7, 8.5)]
    public void T_SIL_2_HuntingSpeed(Difficulty difficulty, double start, double afterTen, double most)
    {
        var scene = new Scene(119, difficulty);
        // The player keeps the same distance, so that only his speed changes.
        void Keep(double _) => scene.Player = scene.Him.Position + new Vec2(0, 100);
        scene.Go(Dt);
        Assert.Equal(SilbonStateKind.Hunting, scene.Him.State);
        scene.Go(Dt, Keep);
        Assert.Equal(start, scene.Him.Speed, 1);
        scene.Go(10, Keep);
        Assert.Equal(afterTen, scene.Him.Speed, 1);
        scene.Go(80, Keep);
        Assert.Equal(most, scene.Him.Speed, 6);

        // The same in the jungle beside the road.
        var jungle = new Scene(119, difficulty);
        jungle.Go(Dt);
        jungle.Go(100, _ => jungle.Player = jungle.Him.Position + new Vec2(jungle.Him.Position.X < 50 ? 80 : 0, 60));
        Assert.Equal(most * 0.8, jungle.Him.Speed, 6);
    }

    [Fact]
    public void T_SIL_3_JoggingDoesNotSaveYou()
    {
        var scene = new Scene(120);
        double caught = 0;
        scene.Go(Dt);
        scene.Go(120, t =>
        {
            if (caught == 0 && scene.Him.HasCaught)
                caught = t;
            scene.Player += new Vec2(0, (t % 30 < 15 ? 7 : 4) * Dt);
        });
        Assert.InRange(caught, 60, 85);
    }

    [Fact]
    public void T_SIL_4_JungleAndHidingShortenHisReach()
    {
        bool Hunts(double distance, bool hidden)
        {
            var scene = new Scene(distance) { InJungle = true, Hidden = hidden };
            scene.Go(Dt);
            return scene.Him.State == SilbonStateKind.Hunting;
        }

        Assert.False(Hunts(100, false));
        Assert.True(Hunts(50, false));
        Assert.False(Hunts(30, true));
        Assert.False(Hunts(24, true));
        Assert.False(Hunts(4, true));
    }

    [Fact]
    public void T_SIL_5_LosesAHiddenPlayer()
    {
        var scene = new Scene(100);
        scene.Go(1);
        Assert.Equal(SilbonStateKind.Hunting, scene.Him.State);
        scene.Player = scene.Him.Position + new Vec2(0, 60);
        (scene.InJungle, scene.Hidden) = (true, true);
        // He comes to look, stops ten meters away, and stands there.
        scene.Go(10.5);
        Assert.Equal(SilbonStateKind.Searching, scene.Him.State);
        Assert.Equal(10, scene.Distance, 0);
        scene.Go(1.4);
        Assert.Equal(SilbonStateKind.Searching, scene.Him.State);
        Assert.Equal(10, scene.Distance, 0);
        Assert.Equal(0, scene.Him.Speed);
        scene.Go(0.2);
        Assert.Equal(SilbonStateKind.Withdrawing, scene.Him.State);
        double farthest = 0;
        scene.Go(49.5, _ =>
        {
            farthest = Math.Max(farthest, scene.Distance);
            Assert.NotEqual(SilbonStateKind.Hunting, scene.Him.State);
        });
        Assert.InRange(farthest, 180, 220);

        // Out in the open again, close to him: now he may hunt, and starts slowly.
        (scene.InJungle, scene.Hidden) = (false, false);
        scene.Player = scene.Him.Position + new Vec2(0, 110);
        scene.Go(1.2);
        Assert.Equal(SilbonStateKind.Hunting, scene.Him.State);
        Assert.InRange(scene.Him.Speed, 4, 5.2);
    }

    [Theory]
    [InlineData(300)]
    [InlineData(119)]
    [InlineData(30)]
    [InlineData(6)]
    [InlineData(3.5)]
    public void T_SIL_5c_HidingWorksBeforeTheHuntToo(double distance)
    {
        var scene = new Scene(distance) { InJungle = true, Hidden = true };
        bool searched = false;
        double nearest = Math.Min(distance, 9.9);
        scene.Go(240, _ =>
        {
            searched |= scene.Him.State == SilbonStateKind.Searching;
            Assert.NotEqual(SilbonStateKind.Hunting, scene.Him.State);
            Assert.False(scene.Him.HasCaught);
            Assert.True(scene.Distance >= nearest, $"Value: he came to {scene.Distance:0.0} m of a hidden player");
        });
        Assert.True(searched);
    }

    [Theory]
    [InlineData(39)]
    [InlineData(15)]
    [InlineData(5)]
    public void T_SIL_5d_HidingAtTheLastMomentWorks(double distance)
    {
        var scene = new Scene(100);
        scene.Go(1);
        Assert.Equal(SilbonStateKind.Hunting, scene.Him.State);
        scene.Player = scene.Him.Position + new Vec2(0, distance);
        (scene.InJungle, scene.Hidden) = (true, true);
        scene.Go(Dt);
        scene.Go(60, _ => Assert.NotEqual(SilbonStateKind.Hunting, scene.Him.State));
        Assert.False(scene.Him.HasCaught);
    }

    [Fact]
    public void T_SIL_5e_MovingWhileHeLooksGivesYouAway()
    {
        var scene = new Scene(60) { InJungle = true };
        scene.Go(1);
        scene.Hidden = true;
        scene.Go(12);
        Assert.Equal(SilbonStateKind.Searching, scene.Him.State);
        scene.Hidden = false;
        scene.Go(4);
        Assert.True(scene.Him.HasCaught);
    }

    [Fact]
    public void T_SIL_8c_BacksAwayWhileHeMayNotHunt()
    {
        var scene = new Scene(200) { SinceVillage = 0 };
        // The player walks straight at him for 50 seconds.
        scene.Go(50, t =>
        {
            scene.SinceVillage = t;
            if (scene.Distance > 5)
                scene.Player += (scene.Him.Position - scene.Player).Normalized() * (4 * Dt);
            Assert.True(scene.Distance > 120, $"Value: {scene.Distance:0} m after {t:0} s");
        });
    }

    [Fact]
    public void T_SIL_5b_StepOutTooSoonAndTheHuntGoesOn()
    {
        var scene = new Scene(100);
        scene.Go(5);
        (scene.InJungle, scene.Hidden) = (true, true);
        scene.Player = scene.Him.Position + new Vec2(0, 55);
        scene.Go(3);
        double speed = 5.5;
        scene.Hidden = false;
        scene.Go(2 * Dt);
        Assert.Equal(SilbonStateKind.Hunting, scene.Him.State);
        Assert.InRange(scene.Him.Speed, speed - 0.1, speed + 0.1);
    }

    [Fact]
    public void T_SIL_6_DoesNotGiveUpEasily()
    {
        var scene = new Scene(119);
        scene.Go(Dt);
        scene.Player = scene.Him.Position + new Vec2(0, 190);
        scene.Go(Dt);
        Assert.Equal(SilbonStateKind.Hunting, scene.Him.State);
        scene.Player = scene.Him.Position + new Vec2(0, 201);
        scene.Go(Dt);
        Assert.Equal(SilbonStateKind.Stalking, scene.Him.State);
    }

    [Fact]
    public void T_SIL_7_AppearsAheadButNeverInView()
    {
        int appeared = 0, tried = 0;
        foreach (World world in WorldGeneratorTests.Worlds(500))
        {
            var random = new SeededRandom(world.Seed);
            RoadPath main = world.Stretches[0].Main;
            double along = random.Range(60, 900);
            var b = GameBalance.For(Difficulty.Normal);
            Vec2 player = main.PointAt(along);
            Vec2 start = world.OnLand(player + Vec2.FromHeading(main.HeadingAt(along) + Math.PI) * 600);
            // He never stands so near to a village.
            if (world.Places.Any(p => p.Position.DistanceTo(start) < 91) || start.DistanceTo(player) < 560)
                continue;
            tried++;
            var him = new Silbon(start, world, b, random);
            for (int i = 0; i < 25 * 60; i++)
            {
                Vec2 before = him.Position;
                him.Step(new SilbonSenses(player, 0, false, false, false, 999, 250), Dt);
                if (him.Position.DistanceTo(before) < 1)
                    continue;
                appeared++;
                Assert.True(i * Dt > 19);
                Assert.InRange(him.Position.DistanceTo(player), 300, 400);
                Assert.True(world.DistanceHome(him.Position) < world.DistanceHome(player));
                break;
            }
        }

        Assert.True(tried > 250 && appeared > 0.9 * tried, $"Value: appeared {appeared} times of {tried}");
    }

    [Fact]
    public void T_SIL_8_GraceAfterAVillage()
    {
        var scene = new Scene(100) { SinceVillage = 0 };
        scene.Go(59.9, t =>
        {
            scene.SinceVillage = t;
            Assert.NotEqual(SilbonStateKind.Hunting, scene.Him.State);
            Assert.True(scene.Distance > 99);
        });
        scene.SinceVillage = 60;
        scene.Player = scene.Him.Position + new Vec2(0, 110);
        scene.Go(Dt);
        Assert.Equal(SilbonStateKind.Hunting, scene.Him.State);
    }

    [Fact]
    public void T_SIL_10_StaysOutOfVillages()
    {
        World world = WorldGenerator.Create(6, 2);
        Place village = world.Places[1];
        var b = GameBalance.For(Difficulty.Normal);
        var him = new Silbon(village.Position + new Vec2(0, 150), world, b, new SeededRandom(1));
        Vec2 player = village.Position + new Vec2(0, 60);
        for (int i = 0; i < 10 * 60 * 60; i++)
        {
            bool inside = i > 120;
            if (inside)
                player = village.Position;
            him.Step(new SilbonSenses(player, 0, false, false, inside, 999, 250), Dt);
            Assert.True(him.Position.DistanceTo(village.Position) >= b.LampReach + 60 - 1e-6);
            Assert.False(him.HasCaught);
        }
    }

    [Fact]
    public void T_SIL_11a_TakesHoldAtThreeMeters()
    {
        var scene = new Scene(10);
        scene.Go(0.5);
        Assert.False(scene.Him.HasCaught);
        scene.Go(2);
        Assert.True(scene.Him.HasCaught);
    }

    [Fact]
    public void StandsStillUntilYouComeNear()
    {
        var scene = new Scene(320);
        scene.Him.StandStill(90);
        scene.Go(20);
        Assert.Equal(320, scene.Distance, 6);
        Assert.Equal(SilbonStateKind.Standing, scene.Him.State);
        scene.Player = scene.Him.Position + new Vec2(0, 119);
        scene.Go(Dt);
        Assert.Equal(SilbonStateKind.Hunting, scene.Him.State);

        var patient = new Scene(320);
        patient.Him.StandStill(90);
        patient.Go(90.1);
        Assert.Equal(SilbonStateKind.Stalking, patient.Him.State);
    }

    [Fact]
    public void MayOnlyBeMovedOutOfSight()
    {
        var scene = new Scene(260);
        Assert.Throws<InvalidOperationException>(() => scene.Him.PlaceAt(new Vec2(0, 299), scene.Player));
        scene.Him.PlaceAt(new Vec2(0, 301), scene.Player);
        Assert.Equal(new Vec2(0, 301), scene.Him.Position);
        Assert.Throws<InvalidOperationException>(() => new Scene(249).Him.PlaceAt(new Vec2(0, 350), new Vec2(0, 0)));
    }
}
