using ElSilbon.Core;

namespace ElSilbon.Game.Views;

/// <summary>Chooses which plants to draw: all that are near, and fewer of the small ones farther off.</summary>
public sealed class PlantCards(JungleGenerator jungle, World world)
{
    private const double Everything = 75;

    // Squares are made this far beyond what can be seen, so that they are ready in time even on a motorcycle.
    private const double Ahead = 70;
    private readonly Dictionary<(int, int), (PlantCard[] All, PlantCard[] Far)> _squares = [];
    private readonly Queue<(int X, int Y)> _missing = new();
    private (int X, int Y, double View)? _plannedAt;

    /// <summary>Makes some of the squares that will be needed soon, the nearest first.</summary>
    /// <param name="milliseconds">Stops when so much time is used.</param>
    /// <returns>Whether any was made.</returns>
    public bool Prepare(Vec2 player, double viewDistance, double milliseconds)
    {
        (int x, int y) = SquareOf(player);
        if (_plannedAt != (x, y, viewDistance))
        {
            _plannedAt = (x, y, viewDistance);
            _missing.Clear();
            foreach ((_, int sx, int sy) in Around(player, viewDistance + Ahead).Where(s => !_squares.ContainsKey((s.X, s.Y))))
                _missing.Enqueue((sx, sy));
        }

        if (_missing.Count == 0)
            return false;
        long start = System.Diagnostics.Stopwatch.GetTimestamp();
        while (_missing.TryDequeue(out (int X, int Y) next) && System.Diagnostics.Stopwatch.GetElapsedTime(start).TotalMilliseconds < milliseconds)
            if (!_squares.ContainsKey(next))
                _squares[next] = Make(next.X, next.Y);
        return true;
    }

    /// <summary>The plants of all squares around this place that are ready.</summary>
    public PlantCard[][] Around(Vec2 player, double viewDistance, bool atOnce)
    {
        if (atOnce)
            while (Prepare(player, viewDistance, double.MaxValue))
            {
            }

        return [.. Around(player, viewDistance).Where(s => _squares.ContainsKey((s.X, s.Y))).Select(s => s.Distance < Everything ? _squares[(s.X, s.Y)].All : _squares[(s.X, s.Y)].Far)];
    }

    private static (int, int) SquareOf(Vec2 p) => ((int)Math.Floor(p.X / JungleGenerator.CellSize), (int)Math.Floor(p.Y / JungleGenerator.CellSize));

    private static IEnumerable<(double Distance, int X, int Y)> Around(Vec2 player, double far)
    {
        const double size = JungleGenerator.CellSize;
        int reach = (int)Math.Ceiling(far / size);
        (int cx, int cy) = SquareOf(player);
        var squares = new List<(double Distance, int X, int Y)>();
        for (int x = cx - reach; x <= cx + reach; x++)
            for (int y = cy - reach; y <= cy + reach; y++)
            {
                double distance = player.DistanceTo(new Vec2((x + 0.5) * size, (y + 0.5) * size));
                if (distance < far + size)
                    squares.Add((distance, x, y));
            }

        return squares.OrderBy(s => s.Distance);
    }

    private (PlantCard[], PlantCard[]) Make(int x, int y)
    {
        const double size = JungleGenerator.CellSize;
        IReadOnlyList<Plant> plants = jungle.PlantsIn(x, y);
        double away = world.NearestWay(new Vec2((x + 0.5) * size, (y + 0.5) * size)).Distance;
        PlantCard[] all = [.. plants.Select(p => Card(p, away))];
        // Beside a road the bushes matter at any distance. Elsewhere the palms are what one sees.
        PlantCard[] far = [.. plants.Where(p => p.Kind == PlantKind.Palm || (p.Kind == PlantKind.Bush && away < 22)).Select(p => Card(p, away))];
        return (all, far);
    }

    private static PlantCard Card(Plant plant, double awayFromRoad)
    {
        (int first, int count) = plant.Kind switch
        {
            PlantKind.Palm => (JungleView.FirstPalm, 10),
            PlantKind.Flower => (JungleView.FirstFlower, 4),
            _ => (0, 15),
        };
        double pick = plant.Look * count, rest = pick - Math.Floor(pick);
        double shade = (0.72 + 0.28 * rest) * (1 - 0.35 * Math.Min(1, awayFromRoad / 45));
        return new PlantCard(plant.Position, first + (int)pick, (float)plant.Size, rest * 10 % 1 < 0.5, (float)shade);
    }
}
