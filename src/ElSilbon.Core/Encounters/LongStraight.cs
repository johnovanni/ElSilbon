namespace ElSilbon.Core;

/// <summary>Two hundred meters with nowhere to hide, and the whistle starts behind.</summary>
public sealed class LongStraight : Encounter
{
    private const double StartsWithin = 40;
    private double _left;

    public override EncounterKind Kind => EncounterKind.LongStraight;

    public override bool TryStart(EncounterScene scene)
    {
        GameBalance b = scene.Balance;
        (_, bool isMain, double along) = scene.PlayerWay();
        if (!scene.IsQuiet || !isMain || scene.Stretch.Straight is not { } straight
            || along < straight.From || along > straight.From + StartsWithin
            || OnTheWay(scene, false, b.AppearNearest, b.AppearFarthest) is not { } place)
            return false;
        scene.Silbon.PlaceAt(place, scene.Player.Position);
        scene.Silbon.StalkFasterFor(b.StraightSeconds);
        _left = b.StraightSeconds;
        return true;
    }

    public override bool Step(EncounterScene scene, double dt) =>
        (_left -= dt) > 0 && scene.Silbon.State == SilbonStateKind.Stalking;
}
