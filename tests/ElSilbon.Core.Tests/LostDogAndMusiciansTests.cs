namespace ElSilbon.Core.Tests;

public class LostDogAndMusiciansTests
{
    private const double Dt = 1 / 60.0;
    private static readonly GameBalance B = GameBalance.For(Difficulty.Normal);

    private static IEnumerable<(World World, Stretch Stretch)> Dealt(EncounterKind kind, int count) =>
        Enumerable.Range(1, 400).Select(seed => WorldGenerator.Create((ulong)seed, 5, B))
            .Select(w => (w, w.Stretches.FirstOrDefault(s => s.Encounter == kind)))
            .Where(p => p.Item2 is not null).Take(count)!;

    /// <summary>Juan on this way, some meters before a place on it, and him far off.</summary>
    private static EncounterScene Before(World world, Stretch stretch, bool trail, double share, double back)
    {
        RoadPath way = trail ? stretch.Trail : stretch.Main;
        double along = way.Length * share - back;
        Vec2 juan = way.PointAt(along);
        var him = new Silbon(world.OnLand(juan + Vec2.FromHeading(way.HeadingAt(along) - world.RiverSide * Math.PI / 2) * 350), world, B, new SeededRandom(1));
        return new EncounterScene(world, stretch, new Player(juan, way.HeadingAt(along)), him, B, new SeededRandom(5), 100);
    }

    /// <summary>For T_SEE_1: what the lost dog and the musicians tell, raised by the encounters themselves.</summary>
    internal static List<GameEvent> EventsOnTheWay()
    {
        var told = new List<GameEvent>();
        (World world, Stretch stretch) = Dealt(EncounterKind.LostDog, 1).First();
        (_, IReadOnlyList<Dog> dogs) = FindGenerator.Create(world, B);
        Dog crier = dogs.Single(d => d.CriesOnStretch == stretch.Index && !d.CriesOnTrail);
        var crying = new LostDogCrying(new DogPack(dogs, B, new SeededRandom(3), world));
        EncounterScene scene = Before(world, stretch, false, stretch.Main.Nearest(crier.Position).Along / stretch.Main.Length, 60);
        Assert.True(crying.TryStart(scene));
        for (int i = 0; i < 60 * 10 && crying.Step(scene, Dt); i++)
            told.AddRange(crying.TakeEvents());

        (world, stretch) = Dealt(EncounterKind.Musicians, 1).First();
        scene = Before(world, stretch, false, 0.3, 0);
        var walk = new Musicians();
        Assert.True(walk.TryStart(scene));
        RoadPath way = stretch.Main;
        double along = way.Nearest(scene.Player.Position).Along;
        for (int i = 0; i < 60 * 600; i++)
        {
            along = Math.Min(along + (walk.Walk!.IsWithJuan ? B.MusiciansSpeed : B.WalkSpeed) * Dt, way.Length - 30);
            if (!walk.Step(scene with { Player = new Player(way.PointAt(along), way.HeadingAt(along)) }, Dt))
                break;
            told.AddRange(walk.TakeEvents());
        }

        return told;
    }

    [Fact]
    public void T_ENC_10b_JuanWalksAtTheirPace()
    {
        int walked = 0;
        for (int seed = 0; walked < 3 && seed < 400; seed++)
        {
            Game game = new(new GameOptions($"pace {seed}", Difficulty.Normal));
            if (game.World.Stretches.FirstOrDefault(s => s.Encounter == EncounterKind.Musicians) is not { } stretch)
                continue;
            VillageTests.NoCup(game);
            game.Village!.Choose(VillageChoice.Walk);
            RoadPath way = stretch.Main;
            typeof(Player).GetMethod("StepTo", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)!.Invoke(game.Player, [way.PointAt(stretch.Fork + 12), way.HeadingAt(stretch.Fork + 12)]);
            typeof(Game).GetField("_sinceVillage", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)!.SetValue(game, 100.0);
            Vec2 far = game.World.OnLand(game.Player.Position + Vec2.FromHeading(way.HeadingAt(stretch.Fork + 12) + Math.PI) * 600);
            typeof(Silbon).GetProperty("Position")!.SetValue(game.Silbon, far);
            PlayerInput Ahead(bool run)
            {
                double off = Vec2.WrapAngle(game.Player.Position.HeadingTo(game.World.Ahead(game.Player.Position, 14).Place) - game.Player.Heading);
                return new PlayerInput(1, 0, Math.Clamp(off, -0.1, 0.1), run);
            }

            for (int i = 0; i < 60 * 200 && game.Musicians is not { IsWithJuan: true }; i++)
                game.Advance(Game.StepSeconds, Ahead(false));
            if (game.Musicians is not { IsWithJuan: true } || game.Status != GameStatus.Playing)
                Assert.Fail($"Value: the musicians never walked with Juan, seed {seed}: musicians {game.Musicians is not null}, {game.Status}, him {game.Silbon.State} {game.Silbon.Position.DistanceTo(game.Player.Position):0} m, juan at {game.World.NearestWay(game.Player.Position).Along:0} of stretch {game.World.NearestWay(game.Player.Position).Stretch.Index} (musicians on {stretch.Index}, fork {stretch.Fork:0}), in village {game.World.VillageAt(game.Player.Position) is not null}");
            if (game.Musicians is not { IsWithJuan: true } them)
                continue;
            walked++;
            game.TakeEvents();
            // Walking, he keeps their pace and stays in their light.
            for (int i = 0; i < 60 * 30; i++)
            {
                Vec2 before = game.Player.Position;
                game.Advance(Game.StepSeconds, Ahead(false));
                Assert.True(before.DistanceTo(game.Player.Position) <= B.MusiciansSpeed * Game.StepSeconds + 1e-6, "Value: he walks on faster than they do");
                Assert.True(them.Escorts(game.Player.Position, B));
            }

            // Running, he leaves them, and the screen says so.
            var told = new List<GameEvent>();
            for (int i = 0; i < 60 * 10; i++)
            {
                game.Advance(Game.StepSeconds, Ahead(true));
                told.AddRange(game.TakeEvents());
            }

            Assert.False(them.Escorts(game.Player.Position, B));
            Assert.Contains(told, e => e is Told t && t.What.StartsWith("YOU LEAVE THE MUSICIANS", StringComparison.Ordinal));
        }

        Assert.Equal(3, walked);
    }

    [Fact]
    public void T_ENC_6_TheLostDogCries()
    {
        foreach ((World world, Stretch stretch) in Dealt(EncounterKind.LostDog, 8))
        {
            (_, IReadOnlyList<Dog> dogs) = FindGenerator.Create(world, B);
            foreach (bool trail in new[] { false, true })
            {
                Dog crier = dogs.Single(d => d.CriesOnStretch == stretch.Index && d.CriesOnTrail == trail);
                RoadPath way = trail ? stretch.Trail : stretch.Main;
                Assert.InRange(way.Nearest(crier.Position).Distance, 45, 85);
                Assert.Equal(B.LostDogBravery, crier.Bravery);
                Assert.NotEqual(Terrain.Water, world.TerrainAt(crier.Position));
                Assert.NotEqual(Terrain.ThickJungle, world.TerrainAt(crier.Position));

                // Coming along the way, Juan is told where it cries, every few seconds, until he has passed it by far.
                var pack = new DogPack(dogs, B, new SeededRandom(3), world);
                double at = way.Nearest(crier.Position).Along;
                var encounter = new LostDogCrying(pack);
                EncounterScene scene = Before(world, stretch, trail, at / way.Length, 100);
                Assert.True(encounter.TryStart(scene));
                var told = new List<double>();
                double time = 0;
                for (double along = at - 100; along < at + 200; along += 4 * Dt)
                {
                    time += Dt;
                    Player juan = new(way.PointAt(along), way.HeadingAt(along));
                    if (!encounter.Step(scene with { Player = juan }, Dt))
                        break;
                    foreach (GameEvent e in encounter.TakeEvents())
                        if (e is DogWhimpers whimper)
                        {
                            told.Add(time);
                            Direction where = WhistleModel.DirectionOf(Vec2.WrapAngle(juan.Position.HeadingTo(crier.Position) - juan.Heading));
                            Assert.Equal(where, whimper.Where);
                            Assert.StartsWith("A DOG WHIMPERS", whimper.Caption);
                            Assert.True(juan.Position.DistanceTo(crier.Position) <= 150);
                        }
                }

                Assert.True(told.Count >= 8, $"Value: told {told.Count} times");
                Assert.All(told.Zip(told.Skip(1)), p => Assert.InRange(p.Second - p.First, 0, 6.05));
            }
        }
    }

    [Fact]
    public void T_ENC_6b_ItStopsWhenItIsAFriend()
    {
        (World world, Stretch stretch) = Dealt(EncounterKind.LostDog, 1).Single();
        (_, IReadOnlyList<Dog> dogs) = FindGenerator.Create(world, B);
        var pack = new DogPack(dogs, B, new SeededRandom(3), world);
        Dog crier = dogs.Single(d => d.CriesOnStretch == stretch.Index && !d.CriesOnTrail);
        var encounter = new LostDogCrying(pack);
        RoadPath way = stretch.Main;
        EncounterScene scene = Before(world, stretch, false, way.Nearest(crier.Position).Along / way.Length, 100);
        Assert.True(encounter.TryStart(scene));
        pack.Befriend(crier);
        Assert.False(encounter.Step(scene, Dt));
    }

    [Fact]
    public void T_ENC_10_TheMusicians()
    {
        foreach ((World world, Stretch stretch) in Dealt(EncounterKind.Musicians, 6))
            foreach (bool trail in new[] { false, true })
            {
                RoadPath way = trail ? stretch.Trail : stretch.Main;
                EncounterScene scene = Before(world, stretch, trail, 0.3, 0);
                var walk = new Musicians();
                Assert.True(walk.TryStart(scene));
                MusiciansWalk them = walk.Walk!;
                Assert.InRange(them.Position.DistanceTo(scene.Player.Position), Cano.Nearest(B, !trail), B.StandingFarthest + 1);
                // Juan walks on to meet them, and then goes at their pace.
                double along = way.Nearest(scene.Player.Position).Along, with = 0, before = -1;
                bool greeted = false, parted = false;
                Silbon him = scene.Silbon;
                for (int i = 0; i < 60 * 600 && !parted; i++)
                {
                    double speed = them.IsWithJuan ? B.MusiciansSpeed : B.WalkSpeed;
                    along = Math.Min(along + speed * Dt, way.Length - 30);
                    var juan = new Player(way.PointAt(along), way.HeadingAt(along));
                    EncounterScene now = scene with { Player = juan };
                    if (!walk.Step(now, Dt))
                        break;
                    bool escorted = them.IsWithJuan && them.Position.DistanceTo(juan.Position) <= 15;
                    him.Step(new SilbonSenses(juan.Position, juan.Heading, false, false, false, 999, 250, Escorted: escorted), Dt);
                    if (escorted)
                    {
                        Assert.True(him.Position.DistanceTo(juan.Position) >= B.MusiciansLight, $"Value: he came within {him.Position.DistanceTo(juan.Position):0} m");
                        Assert.NotEqual(SilbonStateKind.Hunting, him.State);
                        with = Math.Max(with, them.WalkedWith);
                    }

                    foreach (MusiciansSay e in walk.TakeEvents().OfType<MusiciansSay>())
                    {
                        Assert.False(string.IsNullOrWhiteSpace(e.Spanish) || string.IsNullOrWhiteSpace(e.English));
                        Assert.Contains(e.Spanish, e.Caption);
                        Assert.Contains(e.English, e.Caption);
                        if (!greeted)
                            (greeted, before) = (true, along);
                        else
                            parted = true;
                    }
                }

                Assert.True(greeted && parted, $"Value: greeted {greeted}, parted {parted}");
                Assert.InRange(along - before, B.MusiciansWalkWith - 5, B.MusiciansWalkWith + 25);
                Assert.True(with >= B.MusiciansWalkWith - 5);
            }
    }
}
