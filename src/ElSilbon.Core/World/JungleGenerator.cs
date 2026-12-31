namespace ElSilbon.Core;

/// <summary>
/// Grows the jungle in squares, as they are needed. A square always has the same plants, whichever way the player comes.
/// Bushes line the roads; the rest of the jungle is scattered.
/// </summary>
public sealed class JungleGenerator
{
    public const double CellSize = 20;
    private const int ScatteredPerCell = 36;
    private const int EdgeThickness = 5;
    private const double HedgeStep = 2.6;
    private const double BareDistance = 27;
    private const double PalmGap = 2;
    private readonly World _world;
    private readonly GameBalance _balance;
    private readonly Dictionary<(int X, int Y), Plant[]> _cells = [];
    private readonly Lazy<Dictionary<(int X, int Y), List<Plant>>> _hedges;

    public JungleGenerator(World world, GameBalance balance)
    {
        (_world, _balance) = (world, balance);
        _hedges = new(Hedges);
    }

    /// <summary>Along all ways of the night, when the first plants are wanted.</summary>
    private Dictionary<(int X, int Y), List<Plant>> Hedges()
    {
        var hedges = new Dictionary<(int X, int Y), List<Plant>>();
        SeededRandom random = new SeededRandom(_world.Seed).Fork("hedges");
        foreach (Stretch stretch in _world.Stretches)
        {
            Hedge(hedges, stretch.Main, _balance.RoadHalfWidth, 0, random);
            // Trees close over the trail. That is what makes it dark.
            Hedge(hedges, stretch.Trail, _balance.TrailHalfWidth, 0.3, random);
        }

        return hedges;
    }

    public IReadOnlyList<Plant> PlantsIn(int cellX, int cellY)
    {
        if (_cells.TryGetValue((cellX, cellY), out Plant[]? known))
            return known;
        SeededRandom random = new SeededRandom(_world.Seed).Fork($"cell {cellX} {cellY}");
        List<Plant> plants = _hedges.Value.TryGetValue((cellX, cellY), out List<Plant>? hedge) ? [.. hedge] : [];
        // At the edge of the world the jungle closes into a wall. Behind it nobody comes, so it needs no more than elsewhere.
        double away = _world.NearestWay(new Vec2((cellX + 0.5) * CellSize, (cellY + 0.5) * CellSize)).Distance;
        bool isWall = away > _balance.WorldHalfWidth - CellSize && away < _balance.WorldHalfWidth + CellSize;
        int count = isWall ? ScatteredPerCell * EdgeThickness : ScatteredPerCell;
        for (int i = 0; i < count; i++)
        {
            var at = new Vec2((cellX + random.NextDouble()) * CellSize, (cellY + random.NextDouble()) * CellSize);
            double kind = random.NextDouble();
            Plant plant = Make(kind < 0.2 ? PlantKind.Palm : kind < 0.85 ? PlantKind.Bush : PlantKind.Flower, at, random);
            if (HasRoom(plant) && (kind >= 0.2 || PalmFits(at)))
                plants.Add(plant);
        }

        // Palms stand far enough apart to walk between, also from one square to the next.
        bool PalmFits(Vec2 at) =>
            at.X - cellX * CellSize is > PalmGap / 2 and < CellSize - PalmGap / 2
            && at.Y - cellY * CellSize is > PalmGap / 2 and < CellSize - PalmGap / 2
            && plants.All(p => p.Kind != PlantKind.Palm || p.Position.DistanceTo(at) > PalmGap);

        return _cells[(cellX, cellY)] = [.. plants];
    }

    public IEnumerable<Plant> Near(Vec2 p, double distance)
    {
        for (int x = Cell(p.X - distance); x <= Cell(p.X + distance); x++)
            for (int y = Cell(p.Y - distance); y <= Cell(p.Y + distance); y++)
                foreach (Plant plant in PlantsIn(x, y))
                    if (plant.Position.DistanceTo(p) <= distance)
                        yield return plant;
    }

    public bool IsAmongBushes(Vec2 p) => Near(p, _balance.HideDistance).Any(plant => plant.Kind == PlantKind.Bush);

    private static int Cell(double meters) => (int)Math.Floor(meters / CellSize);

    private static Plant Make(PlantKind kind, Vec2 at, SeededRandom random) => kind switch
    {
        PlantKind.Palm => new(at, kind, random.Range(7, 14), random.NextDouble(), 0.35),
        PlantKind.Bush => new(at, kind, random.Range(1.5, 3.1), random.NextDouble(), 0),
        _ => new(at, kind, random.Range(0.7, 1.2), random.NextDouble(), 0),
    };

    private void Hedge(Dictionary<(int X, int Y), List<Plant>> hedges, RoadPath way, double halfWidth, double palms, SeededRandom random)
    {
        for (double s = 0; s < way.Length; s += HedgeStep)
            foreach (int side in new[] { -1, 1 })
            {
                Vec2 across = Vec2.FromHeading(way.HeadingAt(s) + side * Math.PI / 2);
                Vec2 at = way.PointAt(s) + across * (halfWidth + random.Range(1.3, 6.5));
                double kind = random.NextDouble();
                Plant plant = Make(kind < palms ? PlantKind.Palm : kind < 0.84 ? PlantKind.Bush : PlantKind.Flower, at, random);
                if (!HasRoom(plant) || (plant.Kind == PlantKind.Palm && !FitsInHedge(hedges, at)))
                    continue;
                (int, int) cell = (Cell(at.X), Cell(at.Y));
                if (!hedges.TryGetValue(cell, out List<Plant>? list))
                    hedges[cell] = list = [];
                list.Add(plant);
            }
    }

    // The same spacing as elsewhere: away from the edge of its square, and from the other palms of the hedge.
    private static bool FitsInHedge(Dictionary<(int X, int Y), List<Plant>> hedges, Vec2 at)
    {
        double x = at.X - Cell(at.X) * CellSize, y = at.Y - Cell(at.Y) * CellSize;
        return x is > PalmGap / 2 and < CellSize - PalmGap / 2 && y is > PalmGap / 2 and < CellSize - PalmGap / 2
            && (!hedges.TryGetValue((Cell(at.X), Cell(at.Y)), out List<Plant>? others)
                || others.All(p => p.Kind != PlantKind.Palm || p.Position.DistanceTo(at) > PalmGap));
    }

    private bool HasRoom(Plant plant)
    {
        if (_world.Places.Any(v => v.Position.DistanceTo(plant.Position) < _balance.LampReach - 2.5))
            return false;
        if (_world.IsInRiver(plant.Position, 0.8) || _world.IsInCreek(plant.Position, 0.8)
            || _world.Creeks.Any(c => plant.Position.DistanceTo(c.Log) < c.HalfWidth + 7 || plant.Position.DistanceTo(c.Ford) < c.HalfWidth + 7)
            // The ground round a hut is kept clear, and so is the way to its door.
            || _world.Huts.Any(h => h.House.Contains(plant.Position, 6) || plant.Position.DistanceTo(h.Seat) < 12))
            return false;
        if (_world.NearestWay(plant.Position).Distance > BareDistance)
            return true;
        foreach (Stretch stretch in _world.Stretches)
        {
            (double distance, double along) = stretch.Main.Nearest(plant.Position, BareDistance);
            if (distance < _balance.RoadHalfWidth + 1.2)
                return false;
            if (plant.Kind == PlantKind.Bush && distance < BareDistance && stretch.Straight is { } bare
                && along > bare.From - BareDistance && along < bare.To + BareDistance)
                return false;
            if (stretch.Trail.Nearest(plant.Position, BareDistance).Distance < _balance.TrailHalfWidth + 0.8)
                return false;
        }

        return true;
    }
}
