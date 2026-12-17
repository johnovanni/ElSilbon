namespace ElSilbon.Core;

/// <summary>He sits at the door of a dark hut beside the way and counts the bones in his bag. What is inside can be had when he has gone.</summary>
public sealed class EmptyHouse : Encounter
{
    public override EncounterKind Kind => EncounterKind.EmptyHouse;

    public override bool TryStart(EncounterScene scene)
    {
        GameBalance b = scene.Balance;
        (RoadPath way, bool isMain, double along) = scene.PlayerWay();
        if (!scene.IsQuiet || scene.World.Huts.FirstOrDefault(h => h.Stretch == scene.Stretch.Index && h.IsOnTrail == !isMain) is not { } hut)
            return false;
        double nearest = Cano.Nearest(b, isMain), distance = hut.Seat.DistanceTo(scene.Player.Position);
        // Before the fork it isn't yet known which way Juan will take.
        if (along < scene.Stretch.Fork + 10 || along > way.Nearest(hut.House.Door).Along || distance < nearest || distance > b.StandingFarthest)
            return false;
        scene.Silbon.CountAt(hut.Seat, scene.Player.Position, nearest);
        return true;
    }

    public override bool Step(EncounterScene scene, double dt) => scene.Silbon.State == SilbonStateKind.Counting;
}
