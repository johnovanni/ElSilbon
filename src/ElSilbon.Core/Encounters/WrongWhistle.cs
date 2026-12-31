namespace ElSilbon.Core;

/// <summary>A bird whistles ahead, on one side, while he comes from behind. Whoever knows the seven notes isn't fooled.</summary>
public sealed class WrongWhistle : Encounter
{
    private double _left, _wait, _aside;

    public override EncounterKind Kind => EncounterKind.WrongWhistle;

    public override bool TryStart(EncounterScene scene)
    {
        GameBalance b = scene.Balance;
        (RoadPath way, _, double along) = scene.PlayerWay();
        if (!scene.IsQuiet || along > way.Length * 0.75 || OnTheWay(scene, false, b.AppearNearest, b.StandingFarthest) is not { } place)
            return false;
        scene.Silbon.PlaceAt(place, scene.Player.Position);
        (_left, _wait) = (b.WrongWhistleSeconds, b.WrongWhistleFirst);
        _aside = (scene.Random.NextDouble() < 0.5 ? -1 : 1) * scene.Random.Range(0.35, 1.2);
        return true;
    }

    public override bool Step(EncounterScene scene, double dt)
    {
        GameBalance b = scene.Balance;
        Vec2 juan = scene.Player.Position;
        _left -= dt;
        if (_left <= 0 || scene.Silbon.State == SilbonStateKind.DrivenOff || scene.Silbon.Position.DistanceTo(juan) < b.AnimalsHearHim)
            return false;
        _wait -= dt;
        // It never whistles into his own tune: there would be nothing to compare.
        if (_wait > 0 || scene.IsWhistling)
            return true;
        _wait = b.WrongWhistleEvery;
        // Pauraques flutter up and sit down again farther along the road. So it is always away from him.
        Vec2 from = juan + Vec2.FromHeading(scene.Silbon.Position.HeadingTo(juan) + _aside) * scene.Random.Range(b.AnimalsNearest + 5, b.AnimalsFarthest - 5);
        Tell(new AnimalCalls(AnimalKind.Pauraque, from, WhistleModel.DirectionOf(Vec2.WrapAngle(juan.HeadingTo(from) - scene.Player.Heading))));
        return true;
    }
}
