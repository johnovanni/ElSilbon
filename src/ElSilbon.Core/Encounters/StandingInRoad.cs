namespace ElSilbon.Core;

/// <summary>A tall shape stands in the road far ahead, not moving.</summary>
public sealed class StandingInRoad : Encounter
{
    private double _left;

    public override EncounterKind Kind => EncounterKind.StandingInRoad;

    public override bool TryStart(EncounterScene scene)
    {
        GameBalance b = scene.Balance;
        (RoadPath way, _, double along) = scene.PlayerWay();
        if (!scene.IsQuiet || along < way.Length / 3 || along > way.Length * 2 / 3
            || OnTheWay(scene, true, b.AppearNearest, b.StandingFarthest) is not { } place)
            return false;
        scene.Silbon.PlaceAt(place, scene.Player.Position);
        scene.Silbon.StandStill(b.StandingSeconds);
        _left = b.StandingSeconds;
        return true;
    }

    public override bool Step(EncounterScene scene, double dt)
    {
        _left -= dt;
        (RoadPath way, _, double along) = scene.PlayerWay();
        bool past = along > way.Nearest(scene.Silbon.Position).Along;
        if (scene.Silbon.State == SilbonStateKind.Standing && !past && _left > 0)
            return true;
        scene.Silbon.StopStanding();
        return false;
    }
}
