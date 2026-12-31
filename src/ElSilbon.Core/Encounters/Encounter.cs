namespace ElSilbon.Core;

/// <summary>What an encounter can see and use.</summary>
public sealed record EncounterScene(
    World World, Stretch Stretch, Player Player, Silbon Silbon, GameBalance Balance, SeededRandom Random, double SecondsSinceVillage)
{
    /// <summary>One of his seven notes is still to come.</summary>
    public bool IsWhistling { get; init; }

    /// <summary>How drunk Juan is, from 0 to 1.</summary>
    public double Drunk { get; init; }

    /// <summary>How fast Juan goes on, on foot or on an animal.</summary>
    public double Pace { get; init; }

    /// <summary>The road or trail the player is on, or nearest to, within this stretch.</summary>
    public (RoadPath Way, bool IsMain, double Along) PlayerWay()
    {
        (double onMain, double alongMain) = Stretch.Main.Nearest(Player.Position);
        (double onTrail, double alongTrail) = Stretch.Trail.Nearest(Player.Position);
        return onTrail < onMain - 0.5 ? (Stretch.Trail, false, alongTrail) : (Stretch.Main, true, alongMain);
    }

    /// <summary>Nothing begins soon after a village, or when he is already close.</summary>
    public bool IsQuiet => SecondsSinceVillage >= Balance.VillageGraceSeconds && IsAway;

    /// <summary>He neither hunts nor holds, nor has just been driven off, and is out of sight: he may be moved, though the village is still near.</summary>
    public bool IsAway =>
        Silbon.State is not (SilbonStateKind.Hunting or SilbonStateKind.Holding or SilbonStateKind.DrivenOff or SilbonStateKind.Darting)
        && Silbon.Position.DistanceTo(Player.Position) >= Balance.MoveHimOnlyBeyond;
}

/// <summary>One planned thing that happens on a stretch.</summary>
public abstract class Encounter
{
    public abstract EncounterKind Kind { get; }

    /// <summary>The form that a stretch's encounter takes on the way Juan is on.</summary>
    public static Encounter For(EncounterKind kind, bool isMain) => kind switch
    {
        EncounterKind.LongStraight when isMain => new LongStraight(),
        EncounterKind.Cano => new Cano(),
        EncounterKind.EmptyHouse => new EmptyHouse(),
        EncounterKind.Musicians => new Musicians(),
        EncounterKind.WrongWhistle => new WrongWhistle(),
        EncounterKind.Rainstorm => new Rainstorm(),
        _ => new StandingInRoad(),
    };

    /// <summary>Begins if this is the right place and time.</summary>
    public abstract bool TryStart(EncounterScene scene);

    /// <returns>False when it is over.</returns>
    public abstract bool Step(EncounterScene scene, double dt);

    private readonly List<GameEvent> _events = [];

    /// <summary>What it has told since it was last asked.</summary>
    public IReadOnlyList<GameEvent> TakeEvents()
    {
        GameEvent[] taken = [.. _events];
        _events.Clear();
        return taken;
    }

    protected void Tell(GameEvent what) => _events.Add(what);

    /// <summary>A place on the way, straight-line distance from the player within the limits, ahead or behind.</summary>
    protected static Vec2? OnTheWay(EncounterScene scene, bool ahead, double nearest, double farthest)
    {
        (RoadPath way, _, double along) = scene.PlayerWay();
        double villageLimit = scene.Balance.LampReach + scene.Balance.VillageLimit;
        for (double away = nearest; away < way.Length; away += 4)
        {
            double at = along + (ahead ? away : -away);
            if (at < villageLimit || at > way.Length - villageLimit)
                return null;
            Vec2 place = way.PointAt(at);
            double distance = place.DistanceTo(scene.Player.Position);
            if (distance >= nearest && distance <= farthest)
                return place;
        }

        return null;
    }
}
