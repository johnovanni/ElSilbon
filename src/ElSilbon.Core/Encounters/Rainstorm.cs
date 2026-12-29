namespace ElSilbon.Core;

/// <summary>A downpour. One sees little, no animal calls, and he comes faster.</summary>
public sealed class Rainstorm : Encounter
{
    private double _gone, _toLightning;
    private double? _toThunder;

    public override EncounterKind Kind => EncounterKind.Rainstorm;

    /// <summary>How hard it rains, from 0 to 1.</summary>
    public double Rain { get; private set; }

    public override bool TryStart(EncounterScene scene)
    {
        GameBalance b = scene.Balance;
        (RoadPath way, _, double along) = scene.PlayerWay();
        if (!scene.IsQuiet || along < way.Length * 0.2 || along > way.Length * 0.6
            || (OnTheWay(scene, false, b.AppearNearest, b.AppearFarthest) ?? OnTheWay(scene, true, b.AppearNearest, b.AppearFarthest)) is not { } place)
            return false;
        scene.Silbon.PlaceAt(place, scene.Player.Position);
        scene.Silbon.StalkFasterFor(b.StormSeconds);
        _toLightning = scene.Random.Range(b.LightningLeast, b.LightningMost);
        Tell(new Told("AN AGUACERO, a downpour!\nYou can't see far now, and he comes faster in the rain."));
        return true;
    }

    public override bool Step(EncounterScene scene, double dt)
    {
        GameBalance b = scene.Balance;
        _gone += dt;
        double left = b.StormSeconds - _gone;
        Rain = Math.Clamp(Math.Min(_gone, left) / b.StormChanges, 0, 1);
        if ((_toLightning -= dt) <= 0 && left > b.ThunderMost + b.StormChanges / 2)
        {
            _toLightning = scene.Random.Range(b.LightningLeast, b.LightningMost);
            _toThunder = scene.Random.Range(b.ThunderLeast, b.ThunderMost);
            Tell(new Lightning());
        }

        if (_toThunder is not null && (_toThunder -= dt) <= 0)
        {
            _toThunder = null;
            Tell(new Thunder());
        }

        return left > 0;
    }
}
