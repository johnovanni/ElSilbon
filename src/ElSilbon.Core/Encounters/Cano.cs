namespace ElSilbon.Core;

/// <summary>He waits beyond the caño, where Juan must cross it: by the log on the trail, by the stones on the road.</summary>
public sealed class Cano : Encounter
{
    private double _left;

    public override EncounterKind Kind => EncounterKind.Cano;

    public override bool TryStart(EncounterScene scene)
    {
        GameBalance b = scene.Balance;
        (RoadPath way, bool isMain, double along) = scene.PlayerWay();
        // He can't hunt before Juan has crossed, long after the village's first minute, so he may be put there sooner.
        if (!scene.IsAway || scene.Stretch.Creek is not { } creek)
            return false;
        double crossing = way.Nearest(isMain ? creek.Ford : creek.Log).Along, nearest = Nearest(b, isMain);
        Vec2 place = way.PointAt(crossing + b.CanoWaitsBeyond);
        double distance = place.DistanceTo(scene.Player.Position);
        // Before the fork it isn't yet known which way Juan will take.
        if (along < scene.Stretch.Fork + 10 || along > crossing || distance < nearest || distance > b.StandingFarthest)
            return false;
        scene.Silbon.PlaceAt(place, scene.Player.Position, nearest);
        scene.Silbon.WaitAcross(b.StandingSeconds, creek);
        _left = b.StandingSeconds;
        return true;
    }

    /// <summary>How near Juan he may be put: under the trees one sees little.</summary>
    public static double Nearest(GameBalance b, bool isMain) => isMain ? b.AppearNearest : b.ViewTrail + 60;

    public override bool Step(EncounterScene scene, double dt)
    {
        _left -= dt;
        if (scene.Silbon.State == SilbonStateKind.Standing && _left > 0)
            return true;
        scene.Silbon.StopStanding();
        return false;
    }
}
