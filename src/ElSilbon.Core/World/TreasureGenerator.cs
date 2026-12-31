namespace ElSilbon.Core;

/// <summary>Buries one real treasure off each way of each stretch, and puts one false light there. The same map always has the same ones.</summary>
public static class TreasureGenerator
{
    private const int Attempts = 80;

    /// <summary>So far from the dogs and the huts.</summary>
    private const double Room = 13;

    /// <summary>No plant stands so near, or it would hide what lies there.</summary>
    private const double Clear = 2.2;

    public static IReadOnlyList<Find> Create(World world, JungleGenerator jungle, IReadOnlyList<Dog> dogs, GameBalance b)
    {
        SeededRandom random = new SeededRandom(world.Seed).Fork("treasures");
        var all = new List<Find>();
        foreach (Stretch stretch in world.Stretches)
            foreach (RoadPath way in new[] { stretch.Main, stretch.Trail })
            {
                Treasure real = random.NextDouble() < b.JarChance ? new(TreasureKind.Jar, b.JarPoints) : (int)(random.NextDouble() * 3) switch
                {
                    0 => new(TreasureKind.Spur, b.SpurPoints),
                    1 => new(TreasureKind.Medal, b.MedalPoints),
                    _ => new(TreasureKind.Purse, b.PursePoints),
                };
                TreasureKind wrong = random.NextDouble() switch { < 0.35 => TreasureKind.Stones, < 0.6 => TreasureKind.Stirrup, < 0.85 => TreasureKind.Husks, _ => TreasureKind.Toad };
                double? at = real.Kind == TreasureKind.Jar ? Bury(real, way, b.JarAsideLeast, b.JarAsideMost, null) : Bury(real, way, b.TrinketAsideLeast, b.TrinketAsideMost, null);
                Bury(new Treasure(wrong, 0), way, b.FalseAsideLeast, b.FalseAsideMost, at);
            }

        return all;

        // Straight off the way, where one can walk to it.
        double? Bury(Treasure what, RoadPath way, double least, double most, double? notNear)
        {
            for (int attempt = 0; attempt < Attempts; attempt++)
            {
                double along = way.Length * random.Range(0.2, 0.82), aside = random.Range(least, most);
                Vec2 from = way.PointAt(along), aways = Vec2.FromHeading(way.HeadingAt(along) + (attempt % 2 == 0 ? 1 : -1) * Math.PI / 2), place = from + aways * aside;
                if ((notNear is { } other && Math.Abs(other - along) < b.TreasuresApart) || !IsGood(place, aside) || !IsOpen(from, aways, aside) || jungle.Near(place, Clear).Any())
                    continue;
                all.Add(new Find(FindKind.Treasure, place, 1) { Treasure = what });
                return along;
            }

            return null;
        }

        bool IsGood(Vec2 p, double aside) =>
            world.TerrainAt(p) == Terrain.Jungle && !world.IsInRiver(p, 4) && !world.IsInCreek(p, 4) && world.OutsideHouses(p, 3) == p
            // As far from every way as from its own, or nearly so.
            && world.NearestWay(p).Distance > aside - 4
            && dogs.All(d => d.Position.DistanceTo(p) > Room) && world.Huts.All(h => h.House.Door.DistanceTo(p) > Room) && all.All(f => f.Position.DistanceTo(p) > 2 * Room);

        bool IsOpen(Vec2 from, Vec2 aways, double aside)
        {
            for (double away = 0; away < aside; away += 2)
                if (world.IsInCreek(from + aways * away, 0.5) || world.IsInRiver(from + aways * away, 0.5))
                    return false;
            return true;
        }
    }
}
