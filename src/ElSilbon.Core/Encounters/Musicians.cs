namespace ElSilbon.Core;

/// <summary>
/// The musicians come along the way toward Juan, greet him, and walk with him at their pace for a while. He keeps away from their lantern and their music.
/// So the 1870s engraving in culture.md shows them, and so the legend has them.
/// </summary>
public sealed class Musicians : Encounter
{
    private const double Aside = 1.6, Meets = 6, LeavesFor = 40;
    private RoadPath _way = null!;
    private double _along, _left = LeavesFor;

    public override EncounterKind Kind => EncounterKind.Musicians;

    public MusiciansWalk? Walk { get; private set; }

    public override bool TryStart(EncounterScene scene)
    {
        GameBalance b = scene.Balance;
        (RoadPath way, bool isMain, double along) = scene.PlayerWay();
        if (!scene.IsQuiet || along < scene.Stretch.Fork + 10)
            return false;
        double nearest = Cano.Nearest(b, isMain), ahead = along;
        while (ahead < way.Length - 40 && way.PointAt(ahead).DistanceTo(scene.Player.Position) < nearest)
            ahead += 2;
        if (way.PointAt(ahead).DistanceTo(scene.Player.Position) < nearest || way.PointAt(ahead).DistanceTo(scene.Player.Position) > b.StandingFarthest)
            return false;
        (_way, _along) = (way, ahead);
        Walk = new MusiciansWalk { Position = way.PointAt(ahead), Heading = way.HeadingAt(ahead) + Math.PI };
        return true;
    }

    public override bool Step(EncounterScene scene, double dt)
    {
        GameBalance b = scene.Balance;
        MusiciansWalk them = Walk!;
        Vec2 juan = scene.Player.Position;
        double juanAlong = _way.Nearest(juan).Along;
        if (them.IsLeaving)
        {
            _along = Math.Max(0, _along - b.MusiciansSpeed * dt);
            Put(_along, -Aside, _way.HeadingAt(_along) + Math.PI);
            return (_left -= dt) > 0;
        }

        if (!them.IsWithJuan)
        {
            _along = Math.Max(juanAlong, _along - b.MusiciansSpeed * dt);
            Put(_along, Aside, _way.HeadingAt(_along) + Math.PI);
            // Juan has gone off the way, or behind them: they walk on home.
            if (juanAlong > _along + 30)
                return false;
            if (them.Position.DistanceTo(juan) <= Meets)
            {
                them.IsWithJuan = true;
                Tell(new MusiciansSay("¡Buenas noches, compadre! Lo acompañamos un rato.", "Good evening, friend! We'll walk with you a while."));
            }

            return true;
        }

        them.IsLeftBehind &= them.Position.DistanceTo(juan) > Meets;
        // He has gone on without them, and they turn home. Nobody calls goodbye after somebody far away.
        if (them.Position.DistanceTo(juan) > b.MusiciansLight)
        {
            them.IsLeaving = true;
            return true;
        }

        // Beside him, at their own pace. They don't run.
        double before = _along;
        _along = Math.Min(Math.Min(_along + b.MusiciansSpeed * dt, juanAlong + 3), _way.Length - 20);
        them.WalkedWith += Math.Max(0, _along - before);
        Put(_along, Aside, _way.HeadingAt(_along));
        if (them.WalkedWith >= b.MusiciansWalkWith || _along >= _way.Length - 20)
            SayGoodbye(juan, b);
        return true;
    }

    /// <summary>They go no farther with Juan, and say so if he is beside them.</summary>
    internal void SayGoodbye(Vec2 juan, GameBalance b)
    {
        if (Walk!.Escorts(juan, b))
            Tell(new MusiciansSay("Hasta aquí llegamos. ¡Que llegue con bien!", "This is as far as we go. Get home safely!"));
        Walk.IsLeaving = true;
    }

    private void Put(double along, double aside, double heading)
    {
        Walk!.Position = _way.PointAt(along) + Vec2.FromHeading(_way.HeadingAt(along) + Math.PI / 2) * aside;
        Walk.Heading = heading;
    }
}
