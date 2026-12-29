namespace ElSilbon.Core;

/// <summary>Puts chili bushes, coins, lost dogs and the garrocha on a map. The same map always has the same ones.</summary>
public static class FindGenerator
{
    private const double BesideRoad = 0.9;
    private const double BesideTrail = 0.8;

    // More than there are dogs in a night, and none like Juan's own CANELA (Cinnamon) and NEGRO (Blackie). In each row the coats are cinnamon brown, cream, spotted, slate and gold.
    private static readonly (string Name, string Meaning)[] Names =
    [
        ("CHISPA", "Spark"), ("LUCERO", "Bright Star"), ("MANCHAS", "Spots"), ("TRUENO", "Thunder"), ("SULTÁN", "Sultan"),
        ("CAPITÁN", "Captain"), ("COPITO", "Little Tuft"), ("PINTO", "Speckled"), ("CARBÓN", "Coal"), ("MIEL", "Honey"),
        ("TIZÓN", "Ember"), ("ALGODÓN", "Cotton"), ("NUBE", "Cloud"), ("PIMIENTA", "Pepper"), ("RAYO", "Lightning"),
        ("GUARDIÁN", "Guardian"), ("PRÍNCIPE", "Prince"), ("FAROL", "Lantern"), ("COCUYO", "Firefly"), ("LEÓN", "Lion"),
    ];

    /// <returns>Both in the order in which the player comes to them, and the coins after everything else.</returns>
    public static (IReadOnlyList<Find> Finds, IReadOnlyList<Dog> Dogs) Create(World world, GameBalance b)
    {
        SeededRandom random = new SeededRandom(world.Seed).Fork("finds");
        var finds = new List<Find>();
        var homes = new List<Vec2>();
        int withCat = random.NextDouble() < b.GarrochaChance ? (int)(random.NextDouble() * world.Stretches.Count) : -1;
        foreach (Stretch stretch in world.Stretches)
        {
            (RoadPath main, RoadPath trail) = (stretch.Main, stretch.Trail);
            if (stretch.Index == 0)
                homes.Add(Beside(main, random.Range(60, 95), b.RoadHalfWidth + BesideRoad));
            else
                homes.Add(world.Places[stretch.Index].Position + Vec2.FromHeading(main.HeadingAt(0) + Math.PI / 2) * 5);

            finds.Add(new Find(FindKind.Chili, OnTrail(0.24), Bunch()));
            homes.Add(OnTrail(0.38));
            if (stretch.Index == withCat)
                finds.Add(new Find(FindKind.Garrocha, FarFromMain(), 1));
            finds.Add(new Find(FindKind.Chili, OnTrail(0.74), Bunch()));

            // The road is easier, so there is less on it.
            if (stretch.Index > 0)
                homes.Add(OnMain(0.4));
            finds.Add(new Find(FindKind.Chili, OnMain(0.6), Bunch()));

            Vec2 OnTrail(double share) => Beside(trail, trail.Length * (share + random.Range(-0.03, 0.03)), b.TrailHalfWidth + BesideTrail);
            Vec2 OnMain(double share) => Beside(main, main.Length * (share + random.Range(-0.04, 0.04)), b.RoadHalfWidth + BesideRoad);

            // Off the beaten road: where the trail is farthest from it.
            Vec2 FarFromMain() => Enumerable.Range(0, 12)
                .Select(i => Beside(trail, trail.Length * (0.46 + i * 0.017), b.TrailHalfWidth + BesideTrail)).MaxBy(p => main.Nearest(p).Distance);
        }

        finds.AddRange(CoinsOn(world, b));
        if (HomeBush(world, b) is { } bush)
            finds.Add(new Find(FindKind.Chili, bush, 2));
        foreach (Hut hut in world.Huts)
        {
            SeededRandom inside = new SeededRandom(world.Seed).Fork($"inside {hut.Stretch} {hut.IsOnTrail}");
            (FindKind kind, int count) = (int)(inside.NextDouble() * 3) switch
            {
                0 => (FindKind.Chili, b.HutChili),
                1 => (FindKind.Arepas, b.HutArepas),
                _ => (FindKind.Coins, (int)inside.Range(b.HutCoinsLeast, b.HutCoinsMost + 1)),
            };
            (FindKind, int)? instead = kind != FindKind.Chili ? null
                : inside.NextDouble() < 0.5 ? (FindKind.Arepas, b.HutArepas) : (FindKind.Coins, (int)inside.Range(b.HutCoinsLeast, b.HutCoinsMost + 1));
            finds.Add(new Find(kind, hut.Loot, count) { IsInHut = true, Instead = instead });
        }

        // Nothing lies in a caño: whatever would, lies on its bank.
        finds = [.. finds.Select(f => f.IsInHut ? f : new Find(f.Kind, Dry(world, f.Position), f.Count))];
        homes = [.. homes.Select(h => Dry(world, h))];
        int first = (int)(random.NextDouble() * Names.Length);
        int tureco = random.NextDouble() < b.TurecoChance ? (int)(random.NextDouble() * homes.Count) : -1;
        Dog[] dogs = [.. homes.Select((home, i) =>
        {
            (string name, string meaning) = Names[(first + i) % Names.Length];
            double bravery = random.Range(b.DogBraveryLeast, b.DogBraveryMost);
            return i == tureco ? new Dog("TURECO", "the black dog of the legend", home, bravery, true, Dog.TurecoLook)
                : new Dog(name, meaning, home, bravery, false, (first + i) % Names.Length % Dog.TurecoLook);
        })];
        // The dogs that cry among the trees, one off each way of a stretch that deals them.
        SeededRandom deep = new SeededRandom(world.Seed).Fork("criers");
        int named = homes.Count;
        foreach (Stretch stretch in world.Stretches.Where(s => s.Encounter == EncounterKind.LostDog))
            foreach (bool onTrail in new[] { false, true })
                if (Crying(world, stretch, onTrail, b, deep) is { } home)
                {
                    int which = (first + named++) % Names.Length;
                    (string name, string meaning) = Names[which];
                    dogs = [.. dogs, new Dog(name, meaning, home, b.LostDogBravery, false, which % Dog.TurecoLook) { CriesOnStretch = stretch.Index, CriesOnTrail = onTrail }];
                }

        return (finds, dogs);

        int Bunch() => random.NextDouble() < 0.5 ? 1 : 2;

        Vec2 Beside(RoadPath way, double along, double away) => FindGenerator.Beside(random, way, along, away);
    }

    /// <summary>One purse by each road, and two by each trail.</summary>
    private static IEnumerable<Find> CoinsOn(World world, GameBalance b)
    {
        SeededRandom random = new SeededRandom(world.Seed).Fork("coins");
        foreach (Stretch stretch in world.Stretches)
            foreach ((RoadPath way, double share, double away) in new[]
                     {
                         (stretch.Trail, 0.3, b.TrailHalfWidth + BesideTrail), (stretch.Trail, 0.63, b.TrailHalfWidth + BesideTrail), (stretch.Main, 0.5, b.RoadHalfWidth + BesideRoad),
                     })
                yield return new Find(FindKind.Coins, Beside(random, way, way.Length * (share + random.Range(-0.03, 0.03)), away), (int)random.Range(b.CoinsLeast, b.CoinsMost + 1));
    }

    /// <summary>Deep among the trees, away from the river, the caño and the other way.</summary>
    private static Vec2? Crying(World world, Stretch stretch, bool onTrail, GameBalance b, SeededRandom random)
    {
        RoadPath way = onTrail ? stretch.Trail : stretch.Main, other = onTrail ? stretch.Main : stretch.Trail;
        for (int attempt = 0; attempt < 30; attempt++)
        {
            double along = way.Length * random.Range(0.45, 0.6);
            Vec2 p = way.PointAt(along) + Vec2.FromHeading(way.HeadingAt(along) + (attempt % 2 == 0 ? 1 : -1) * Math.PI / 2) * random.Range(b.LostDogAsideLeast, b.LostDogAsideMost);
            if (world.TerrainAt(p) == Terrain.Jungle && !world.IsInRiver(p, 4) && !world.IsInCreek(p, 4) && other.Nearest(p).Distance > 40
                && Math.Abs(way.Nearest(p).Distance - Math.Abs((p - way.PointAt(along)).Length)) < 5)
                return p;
        }

        return null;
    }

    /// <summary>A chili bush by the fence of Juan's yard, beside the road 20 m from his door, for the last fight.</summary>
    private static Vec2? HomeBush(World world, GameBalance b)
    {
        RoadPath road = world.Stretches[^1].Main;
        Vec2 door = world.HomeHouse.Door;
        for (double along = road.Length; along > 0; along -= 0.5)
        {
            foreach (int side in new[] { 1, -1 })
            {
                Vec2 p = road.PointAt(along) + Vec2.FromHeading(road.HeadingAt(along) + side * Math.PI / 2) * (b.RoadHalfWidth + BesideRoad);
                if (Math.Abs(p.DistanceTo(door) - 20) < 0.5 && world.IsFree(p, p, 0.8) && !world.IsInCreek(p, 1) && !world.IsInRiver(p, 1))
                    return p;
            }
        }

        return null;
    }

    private static Vec2 Dry(World world, Vec2 p)
    {
        foreach (Creek creek in world.Creeks)
        {
            (double distance, double along) = creek.Water.Nearest(p);
            double room = creek.HalfWidth + 3;
            if (distance >= room)
                continue;
            Vec2 middle = creek.Water.PointAt(along), side = distance > 1e-6 ? (p - middle).Normalized() : Vec2.FromHeading(creek.Water.HeadingAt(along) + Math.PI / 2);
            p = middle + side * room;
        }

        return p;
    }

    private static Vec2 Beside(SeededRandom random, RoadPath way, double along, double away) =>
        way.PointAt(along) + Vec2.FromHeading(way.HeadingAt(along) + (random.NextDouble() < 0.5 ? -1 : 1) * Math.PI / 2) * away;
}
