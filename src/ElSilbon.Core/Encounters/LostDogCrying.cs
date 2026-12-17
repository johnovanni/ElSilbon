namespace ElSilbon.Core;

/// <summary>A dog whimpers deep among the trees beside the way. The screen says where, every few seconds, until it is a friend or far behind.</summary>
public sealed class LostDogCrying(DogPack dogs) : Encounter
{
    private Dog? _dog;
    private double _since = double.MaxValue;

    public override EncounterKind Kind => EncounterKind.LostDog;

    public override bool TryStart(EncounterScene scene)
    {
        (RoadPath way, bool isMain, double along) = scene.PlayerWay();
        _dog = dogs.All.FirstOrDefault(d => d.CriesOnStretch == scene.Stretch.Index && d.CriesOnTrail == !isMain && d.State == DogState.Lost);
        if (!scene.IsQuiet || _dog is null || along < scene.Stretch.Fork + 10 || along > way.Nearest(_dog.Position).Along
            || _dog.Position.DistanceTo(scene.Player.Position) > scene.Balance.WhimperHeard)
            return false;
        scene.Silbon.IsDrawn = true;
        return true;
    }

    public override bool Step(EncounterScene scene, double dt)
    {
        GameBalance b = scene.Balance;
        double distance = _dog!.Position.DistanceTo(scene.Player.Position);
        if (_dog.State != DogState.Lost || distance > b.WhimperHeard + 50)
        {
            scene.Silbon.IsDrawn = false;
            return false;
        }

        _since += dt;
        if (distance <= b.WhimperHeard && _since >= b.WhimperEvery)
        {
            _since = 0;
            Tell(new DogWhimpers(WhistleModel.DirectionOf(Vec2.WrapAngle(scene.Player.Position.HeadingTo(_dog.Position) - scene.Player.Heading))));
        }

        return true;
    }
}
