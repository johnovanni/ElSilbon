namespace ElSilbon.Core;

/// <summary>Far away. He drifts nearer, and if he is left behind he appears ahead, like a ghost.</summary>
internal sealed class Wandering : SilbonState
{
    private const double TryAgainAfter = 1;
    private double _leftBehind;

    public override SilbonStateKind Kind => SilbonStateKind.Wandering;

    public override SilbonState Step(Silbon him, SilbonSenses senses, double dt)
    {
        GameBalance b = him.Balance;
        if (him.DistanceTo(senses) <= b.WanderDistance)
            return new Stalking();
        him.Go(senses.Player, b.StalkSpeed, dt);
        _leftBehind = senses.SecondsSinceVillage < b.VillageGraceSeconds ? 0 : _leftBehind + dt;
        if (_leftBehind < b.AppearAfterSeconds)
            return this;
        if (PlaceAhead(him, senses) is not { } place)
        {
            _leftBehind -= TryAgainAfter;
            return this;
        }

        him.Appear(place);
        return new Stalking();
    }

    private static Vec2? PlaceAhead(Silbon him, SilbonSenses senses)
    {
        GameBalance b = him.Balance;
        double nearest = Math.Max(b.AppearNearest, senses.ViewDistance + 10), home = him.World.DistanceHome(senses.Player);
        for (int i = 0; i < 60; i++)
        {
            (Vec2 on, double heading) = him.World.Ahead(senses.Player, him.Random.Range(nearest, nearest * 2.2));
            double side = him.Random.NextDouble() < 0.5 ? -1 : 1;
            Vec2 place = on + Vec2.FromHeading(heading + side * Math.PI / 2) * him.Random.Range(b.AppearBesideNearest, b.AppearBesideFarthest);
            double distance = place.DistanceTo(senses.Player);
            if (distance >= nearest && distance <= b.AppearFarthest && him.IsOutsideVillages(place) && him.World.DistanceHome(place) < home)
                return place;
        }

        return null;
    }
}
