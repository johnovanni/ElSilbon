namespace ElSilbon.Core.Tests;

public class FindTests
{
    private static readonly GameBalance B = GameBalance.For(Difficulty.Normal);

    [Fact]
    public void T_ENC_3_WhereThingsAre()
    {
        int cats = 0, turecos = 0;
        for (ulong seed = 0; seed < 200; seed++)
        {
            World world = WorldGenerator.Create(seed, 2, B);
            (IReadOnlyList<Find> finds, IReadOnlyList<Dog> dogs) = FindGenerator.Create(world, B);
            Assert.Contains(finds, f => f.Kind == FindKind.Chili);
            foreach (Find cat in finds.Where(f => f.Kind == FindKind.CatONineTails))
            {
                cats++;
                Assert.True(world.Stretches.Min(s => s.Main.Nearest(cat.Position).Distance) > 15, $"Value: seed {seed}");
            }

            Assert.True(finds.Count(f => f.Kind == FindKind.CatONineTails) <= 1);
            // The first dog comes before the first fork, so nobody misses it. One more is in the village.
            Assert.Contains(dogs, d => world.Stretches[0].Main.Nearest(d.Position) is var n && n.Distance < 6 && n.Along is > 35 and < 110);
            Assert.Contains(dogs, d => d.Position.DistanceTo(world.Places[1].Position) < B.LampReach);
            Assert.Equal(dogs.Count, dogs.Select(d => d.Name).Distinct().Count());
            Assert.True(dogs.Count(d => d.IsTureco) <= 1);
            turecos += dogs.Count(d => d.IsTureco);
            foreach (Vec2 place in finds.Select(f => f.Position).Concat(dogs.Select(d => d.Position)))
                Assert.True(world.NearestWay(place).Distance < B.UseDistance, "Value: out of reach from the way");
            // The same map has the same things.
            Assert.Equal(finds.Select(f => (f.Kind, f.Position)), FindGenerator.Create(world, B).Finds.Select(f => (f.Kind, f.Position)));
        }

        Assert.InRange(cats, 70, 130);
        Assert.InRange(turecos, 12, 50);
    }

    [Fact]
    public void T_ENC_3b_PickingUp()
    {
        Game game = new(new GameOptions("finds", Difficulty.Normal, SilbonOn: false));
        Assert.Null(game.Prompt);
        Find[] chili = [.. game.Finds.Where(f => f.Kind == FindKind.Chili)];
        int carried = 0;
        foreach (Find find in chili)
        {
            Goer.Go(game, find.Position);
            game.Advance(Game.StepSeconds, default);
            Assert.StartsWith("E   PICK THE CHILI", game.Prompt);
            game.Advance(Game.StepSeconds, new PlayerInput(0, 0, 0, false, PlayerActions.Use));
            bool full = carried == 5;
            carried = Math.Min(5, carried + find.Count);
            Assert.Equal(carried, game.Belongings.Chili);
            Assert.Equal(!full, find.IsTaken);
            Assert.Contains(game.TakeEvents(), e => full ? e is Refused { Why: "YOU CAN'T CARRY MORE THAN 5 CHILI" } : e is Told);
        }

        Assert.True(chili.Length >= 4);
    }

    [Fact]
    public void T_ENC_3c_TheCatONineTails()
    {
        for (int i = 0; ; i++)
        {
            Game game = new(new GameOptions($"cat {i}", Difficulty.Normal, SilbonOn: false));
            if (game.Finds.FirstOrDefault(f => f.Kind == FindKind.CatONineTails) is not { } cat)
                continue;
            Goer.Go(game, cat.Position);
            game.Advance(Game.StepSeconds, new PlayerInput(0, 0, 0, false, PlayerActions.Use));
            Assert.Equal((8, DefenseKind.CatONineTails, true), (game.Belongings.CatStrikes, game.Belongings.InHand, cat.IsTaken));
            return;
        }
    }

    [Fact]
    public void T_ENC_3d_TheVillageGivesArepasOnce()
    {
        Game game = new(new GameOptions("gift", Difficulty.Normal, SilbonOn: false));
        Goer.Go(game, game.World.Places[1].Position);
        game.Advance(Game.StepSeconds, default);
        Assert.Equal(5, game.Belongings.Arepas);
        Assert.Contains("2 arepas", game.TakeEvents().OfType<VillageReached>().Single().Caption);
        Goer.Go(game, game.World.Stretches[1].Main.PointAt(60));
        game.Advance(Game.StepSeconds, default);
        Goer.Go(game, game.World.Places[1].Position);
        game.Advance(Game.StepSeconds, default);
        Assert.Equal(5, game.Belongings.Arepas);
    }
}
