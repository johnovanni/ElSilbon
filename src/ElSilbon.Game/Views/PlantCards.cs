using ElSilbon.Core;

namespace ElSilbon.Game.Views;

/// <summary>Chooses which plants to draw: all that are near, and fewer of the small ones farther off.</summary>
public sealed class PlantCards(JungleGenerator jungle, World world)
{
    private const double Everything = 75;
    private const int NewSquaresAtOnce = 40;
    private readonly Dictionary<(int, int), (PlantCard[] All, PlantCard[] Far)> _squares = [];

    /// <summary>Whether the last look had every square it needed.</summary>
    public bool IsComplete { get; private set; }

    /// <summary>Plants around this place, nearest first.</summary>
    /// <param name="atOnce">Make every square now, instead of a few at a time.</param>
    public List<PlantCard> Around(Vec2 player, double viewDistance, bool atOnce)
    {
        const double size = JungleGenerator.CellSize;
        int reach = (int)Math.Ceiling(viewDistance / size), made = 0;
        int cx = (int)Math.Floor(player.X / size), cy = (int)Math.Floor(player.Y / size);
        var squares = new List<(double Distance, int X, int Y)>();
        for (int x = cx - reach; x <= cx + reach; x++)
            for (int y = cy - reach; y <= cy + reach; y++)
            {
                double distance = player.DistanceTo(new Vec2((x + 0.5) * size, (y + 0.5) * size));
                if (distance < viewDistance + size)
                    squares.Add((distance, x, y));
            }

        var cards = new List<PlantCard>(6000);
        foreach ((double distance, int x, int y) in squares.OrderBy(s => s.Distance))
        {
            if (!_squares.TryGetValue((x, y), out (PlantCard[] All, PlantCard[] Far) square))
            {
                if (!atOnce && made++ >= NewSquaresAtOnce)
                    continue;
                _squares[(x, y)] = square = Make(x, y);
            }

            cards.AddRange(distance < Everything ? square.All : square.Far);
        }

        IsComplete = atOnce || made <= NewSquaresAtOnce;
        cards.Sort((a, b) => a.Position.DistanceTo(player).CompareTo(b.Position.DistanceTo(player)));
        return cards;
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
