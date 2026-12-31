using System.Reflection;
using Xunit.Abstractions;

namespace ElSilbon.Core.Tests;

/// <summary>Blows before he takes hold: what the pole does, and the whip doesn't.</summary>
public class OpenBlowTests(ITestOutputHelper output)
{
    private const double Dt = Game.StepSeconds;
    private static readonly GameBalance B = GameBalance.For(Difficulty.Normal);

    /// <summary>He hunts Juan, who stands on the road, and has done so for a while.</summary>
    private sealed class Scene
    {
        public Scene(double distance = 6, bool hasPole = true, double hunted = 60)
        {
            World world = WorldGenerator.Create(1, 1, B);
            RoadPath road = world.Stretches[0].Main;
            (Juan, Have) = (road.PointAt(700), new Belongings(B));
            if (hasPole)
                Have.TakeGarrocha();
            Defending = new Defending(Have, B);
            Him = new Silbon(Juan + Vec2.FromHeading(road.HeadingAt(700)) * 110, world, B, new SeededRandom(1));
            for (int i = 0; i < hunted / Dt && Distance > distance; i++)
                Him.Step(new SilbonSenses(Juan, 0, false, false, false, 999, 250), Dt);
        }

        public Vec2 Juan { get; }

        public Belongings Have { get; }

        public Defending Defending { get; }

        public Silbon Him { get; }

        public double Distance => Him.Position.DistanceTo(Juan);

        public IReadOnlyList<GameEvent> Strike() => Defending.Press(PlayerActions.Strike, Him, null, Distance, Juan);

        public void Step(double seconds = Dt)
        {
            for (int i = 0; i < Math.Round(seconds / Dt); i++)
            {
                Him.Step(new SilbonSenses(Juan, 0, false, false, false, 999, 250), Dt);
                Defending.Step(Dt);
            }
        }
    }

    [Fact]
    public void T_FIG_16_ThePolePushesHimBack()
    {
        var scene = new Scene();
        double before = scene.Distance, courage = scene.Him.Courage;
        Assert.Equal(SilbonStateKind.Hunting, scene.Him.State);

        Struck hit = Assert.IsType<Struck>(scene.Strike().Single());
        Assert.Equal((DefenseKind.Garrocha, true), (hit.Kind, hit.IsPushedBack));
        Assert.Equal("YOU HIT HIM, AND HE FALLS BACK! RUN OR HIDE!", hit.Caption);
        Assert.Equal(courage - B.GarrochaOpenCourage, scene.Him.Courage);
        // Not all at once: it can be seen.
        scene.Step();
        Assert.InRange(scene.Distance - before, 0.05, 0.5);
        scene.Step(B.GarrochaPushSeconds - Dt);
        Assert.Equal(B.GarrochaPush, scene.Distance - before, 1);

        // He comes again, and must gather speed again.
        scene.Step();
        Assert.Equal(SilbonStateKind.Hunting, scene.Him.State);
        Assert.Equal(B.HuntStart, scene.Him.Speed, 1);
    }

    [Fact]
    public void T_FIG_16b_TheWhipOnlyStings()
    {
        var scene = new Scene(4.5, hasPole: false);
        double before = scene.Distance;
        Struck hit = Assert.IsType<Struck>(scene.Strike().Single());
        Assert.False(hit.IsPushedBack);
        Assert.Equal("YOU HIT HIM! HIS COURAGE IS 97", hit.Caption);
        scene.Step();
        Assert.True(scene.Distance < before);
    }

    [Fact]
    public void T_FIG_16c_ThePoleBuysTimeButNeverDrivesHimOff()
    {
        double Held(bool strikes)
        {
            var scene = new Scene(7);
            double time = 0;
            for (; !scene.Him.HasCaught; time += Dt)
            {
                Assert.True(time < 60, "He never takes hold.");
                Assert.NotEqual(SilbonStateKind.DrivenOff, scene.Him.State);
                if (strikes && scene.Have.InHand == DefenseKind.Garrocha && scene.Defending.IsReady && scene.Distance <= B.GarrochaReach)
                    scene.Strike();
                scene.Step();
            }

            Assert.Equal(strikes ? 0 : B.GarrochaStrikes, scene.Have.GarrochaStrikes);
            return time;
        }

        double without = Held(false), with = Held(true);
        output.WriteLine($"HELP standing still: he takes hold after {without:0.0} s, with all 8 blows of the pole after {with:0.0} s");
        Assert.InRange(without, 0, 1.5);
        Assert.InRange(with, 10, 25);
    }

    [Fact]
    public void T_FIG_16d_AtJuansDoorHeDoesntGiveWay()
    {
        var scene = new Scene();
        typeof(Silbon).GetMethod("GoToDoor", BindingFlags.NonPublic | BindingFlags.Instance)!.Invoke(scene.Him, [scene.Him.Position, B.HomeCourage]);
        double before = scene.Distance;
        Struck hit = Assert.IsType<Struck>(scene.Strike().Single());
        Assert.False(hit.IsPushedBack);
        Assert.StartsWith("YOU HIT HIM! HIS COURAGE IS", hit.Caption);
        scene.Step();
        Assert.True(scene.Distance < before);
    }

    [Fact]
    public void T_FIG_16e_NeverIntoTheRiverOrAmongTheLamps()
    {
        World world = WorldGenerator.Create(1, 5, B);
        int tried = 0;
        bool MayStand(Vec2 p) => world.OnLand(p).DistanceTo(p) < 1e-6 && world.Places.All(v => v.IsHome || v.Position.DistanceTo(p) >= B.LampReach + B.VillageLimit - 1e-6);
        foreach (Place village in world.Places.Skip(1).Where(p => !p.IsHome))
            for (int i = 0; i < 24; i++)
            {
                Vec2 outward = Vec2.FromHeading(i * Math.PI / 12);
                var him = new Silbon(village.Position + outward * (B.LampReach + B.VillageLimit + 1), world, B, new SeededRandom(1));
                if (!MayStand(him.Position))
                    continue;
                tried++;
                // Juan stands farther out, and pushes him toward the lamps.
                Vec2 juan = him.Position + outward * 6;
                Assert.True(him.FallBack(juan, B.GarrochaPush, B.GarrochaPushSeconds));
                for (int s = 0; s < B.GarrochaPushSeconds / Dt; s++)
                {
                    him.Step(new SilbonSenses(juan, 0, false, false, false, 999, 250), Dt);
                    Assert.True(MayStand(him.Position));
                }
            }

        Assert.True(tried > 40, $"Value: {tried}");
    }

    /// <summary>He doesn't slide back sitting down.</summary>
    [Fact]
    public void T_FIG_16h_PushedFromAHutsDoorHeGetsUp()
    {
        var scene = new Scene();
        typeof(Silbon).GetField("_state", BindingFlags.NonPublic | BindingFlags.Instance)!.SetValue(scene.Him,
            Activator.CreateInstance(typeof(Silbon).Assembly.GetType("ElSilbon.Core.Counting")!, scene.Him));
        Assert.True(scene.Him.IsSitting);
        Assert.True(Assert.IsType<Struck>(scene.Strike().Single()).IsPushedBack);
        scene.Step();
        Assert.Equal((false, SilbonStateKind.Hunting), (scene.Him.IsSitting, scene.Him.State));
    }

    [Fact]
    public void T_FIG_16f_HoldingJuanHeCantBePushedAway()
    {
        var scene = new Scene(2);
        Assert.True(scene.Him.HasCaught);
        Assert.False(scene.Him.FallBack(scene.Juan, 5, 0.5));
        scene.Step();
        Assert.True(scene.Him.HasCaught);
    }

    /// <summary>In the whole game: Juan strikes, and then runs.</summary>
    [Fact]
    public void T_FIG_16g_AfterAHitJuanCanRunFromHim()
    {
        double Lasts(bool strikes)
        {
            Game game = new(GameOptions.Short("pole", Difficulty.Normal));
            game.Belongings.TakeGarrocha();
            new Walker().Play(game, g => g.Paused = g.Silbon.State == SilbonStateKind.Hunting && g.Silbon.Position.DistanceTo(g.Player.Position) < 7, untilPaused: true);
            game.Paused = false;
            Assert.Null(game.Fight);
            if (strikes)
                game.Advance(Dt, new PlayerInput(0, 0, 0, false, PlayerActions.Strike));
            double time = 0;
            // Away from him, straight on.
            while (game.Fight is null && time < 30)
            {
                double turn = Vec2.WrapAngle(game.Silbon.Position.HeadingTo(game.Player.Position) - game.Player.Heading);
                game.Advance(Dt, new PlayerInput(1, 0, turn, true));
                time += Dt;
            }

            return time;
        }

        double without = Lasts(false), with = Lasts(true);
        output.WriteLine($"HELP running away: he takes hold after {without:0.0} s, after one blow of the pole after {with:0.0} s");
        Assert.True(with > without + 2, $"Value: {without:0.0} s without, {with:0.0} s with");
    }
}
