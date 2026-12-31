using ElSilbon.Core;
using ElSilbon.Game.Painting;
using Godot;

namespace ElSilbon.Game.Views;

/// <summary>The dogs, and what there is to pick up. A soft light hangs over what is still waiting to be found.</summary>
public partial class FiguresView : Node3D
{
    private const float DogPictureHeight = 1.25f;
    private const float FindHeight = 1.5f;
    private const float TreasureHeight = 1.15f;
    private Card? _toad;

    public int FindsSeen => _finds.Count(f => f.Board.Visible);

    public bool SeesToad => _toad?.Board.Visible == true;
    private readonly Dictionary<string, Texture2D> _pictures = [];
    private readonly List<Card> _dogs = [];
    private readonly List<Card> _finds = [];
    private double _time;

    private sealed record Card(MeshInstance3D Board, ShaderMaterial Paint, MeshInstance3D Light, MeshInstance3D Shadow);

    /// <param name="boatHeading">Where the boat goes that Juan sits in, or null.</param>
    public void Show(IReadOnlyList<DogShown> dogs, IReadOnlyList<Find> finds, Vec2 player, double dt, double? boatHeading = null, bool isClumsy = false)
    {
        _time += dt;
        int aboard = 0;
        for (int i = 0; i < dogs.Count; i++)
        {
            DogShown dog = dogs[i];
            // In the boat each has its place before Juan, and looks out over the water.
            if (dog.State == DogState.Riding)
            {
                Vec2 ahead = Vec2.FromHeading(boatHeading ?? dog.Heading), right = new(ahead.Y, -ahead.X);
                dog = dog with { Position = player + ahead * (1.9 + 0.55 * aboard) + right * (aboard % 2 == 0 ? 0.34 : -0.34), Heading = (boatHeading ?? dog.Heading) + (aboard % 2 == 0 ? 0.7 : -0.7) };
                aboard++;
            }

            if (_dogs.Count <= i)
                _dogs.Add(Make(DogPictureHeight, DogPainter.Size));
            Card card = _dogs[i];
            card.Board.Visible = dog.State != DogState.Away;
            if (!card.Board.Visible)
                continue;
            DogPose pose = dog.State == DogState.Lost ? DogPose.Sit
                : dog.IsBiting ? DogPose.Lunge
                : dog.Speed > 0.6 ? DogPose.Run
                : dog.IsPointing ? DogPose.Point : DogPose.Sit;
            // A dog that sits by the way watches the player.
            double looks = dog.State is DogState.Lost or DogState.LeftBehind ? dog.Position.HeadingTo(player) : dog.Heading;
            (string picture, bool mirrored) = DogPainter.Seen(dog.Look, pose, Vec2.WrapAngle(looks - player.HeadingTo(dog.Position)));
            card.Paint.SetShaderParameter("picture", Picture(picture));
            card.Paint.SetShaderParameter("mirror", mirrored ? -1f : 1f);
            double hop = dog.State == DogState.Riding ? 0.2 : dog.Speed > 0.6 ? 0.09 * Math.Abs(Math.Sin(_time * 9 + i)) : dog.IsBiting ? 0.12 * Math.Abs(Math.Sin(_time * 6 + i)) : 0;
            card.Board.Position = Space.ToGodot(dog.Position, hop);
            card.Light.Visible = dog.State is DogState.Lost or DogState.LeftBehind;
            card.Shadow.Position = new Vector3(0, 0.05f - (float)hop, 0);
        }

        for (int i = 0; i < finds.Count; i++)
        {
            if (_finds.Count <= i)
            {
                _finds.Add(Make(finds[i].Treasure is null ? FindHeight : TreasureHeight, PlantPainter.FlowerSize));
                _finds[i].Paint.SetShaderParameter("picture", Picture(finds[i].Treasure is { } treasure ? $"treasure-{treasure.LooksLike.ToString().ToLowerInvariant()}"
                    : finds[i].Kind switch { FindKind.Chili => "chili", FindKind.Coins => "coins", _ => "garrocha" }));
                if (finds[i].Treasure is not null)
                    LightOverTreasure(_finds[i].Light);
                _finds[i].Board.Position = Space.ToGodot(finds[i].Position, 0);
            }

            // What lies inside a hut is not seen from outside.
            // A light that isn't there is only for eyes that have seen too many cups.
            _finds[i].Board.Visible = !finds[i].IsTaken && !finds[i].IsInHut && (finds[i].Treasure is not { IsFalse: true } || isClumsy);
            // Far away it is still large enough to be seen from the road.
            if (finds[i].Treasure is not null)
                ((ShaderMaterial)_finds[i].Light.MaterialOverride).SetShaderParameter("size", 7 + 0.2f * (float)Math.Min(60, finds[i].Position.DistanceTo(player)));
        }
    }

    /// <summary>High over the bushes, and bluish, as people tell of it.</summary>
    private static void LightOverTreasure(MeshInstance3D light)
    {
        light.Position = new Vector3(0, 3.4f, 0);
        var paint = (ShaderMaterial)light.MaterialOverride;
        paint.SetShaderParameter("tint", new Color("#7fb4ff"));
        paint.SetShaderParameter("breathes", 0.4f);
    }

    /// <summary>The toad that was gold a moment ago hops off.</summary>
    public void ShowToad((Vec2 Place, double Since)? toad)
    {
        if (toad is null && _toad is null)
            return;
        if (_toad is null)
        {
            _toad = Make(0.55f, AnimalPainter.Size);
            _toad.Paint.SetShaderParameter("picture", Picture(AnimalPainter.NameOf(AnimalKind.Toad)));
            _toad.Light.Visible = false;
        }

        _toad.Board.Visible = toad is not null;
        if (toad is not { } it)
            return;
        double hop = 0.3 * Math.Abs(Math.Sin(it.Since * 4.2));
        _toad.Board.Position = Space.ToGodot(it.Place, hop);
        _toad.Shadow.Position = new Vector3(0, 0.05f - (float)hop, 0);
    }

    /// <summary>Gets every picture of these dogs, so that none has to be fetched while the player walks.</summary>
    public void Prepare(IEnumerable<int> looks)
    {
        foreach (int look in looks.Distinct())
            foreach (DogPose pose in Enum.GetValues<DogPose>())
                for (int view = 0; view < DogPainter.ViewsOf(pose); view++)
                    Picture(DogPainter.NameOf(look, pose, view));
    }

    /// <summary>What is shown of this dog: its picture, and whether it is mirrored.</summary>
    public (string Name, bool Mirrored) PictureOf(int dog)
    {
        ShaderMaterial paint = _dogs[dog].Paint;
        return (paint.GetShaderParameter("picture").As<Texture2D>().ResourcePath.GetFile().GetBaseName(), paint.GetShaderParameter("mirror").AsSingle() < 0);
    }

    private Texture2D Picture(string name) => _pictures.TryGetValue(name, out Texture2D? known) ? known : _pictures[name] = Space.Picture(name);

    private Card Make(float height, Vector2I size)
    {
        ShaderMaterial paint = Space.Material("figure");
        var light = new MeshInstance3D
        {
            Mesh = new QuadMesh { Size = Vector2.One },
            Position = new Vector3(0, height + 0.25f, 0),
            MaterialOverride = Space.Material("lamp", ("size", 1.9f)),
            CustomAabb = new Aabb(new Vector3(-2, -2, -2), new Vector3(4, 4, 4)),
        };
        var board = new MeshInstance3D
        {
            Mesh = new QuadMesh { Size = new Vector2(height * size.X / size.Y, height), CenterOffset = new Vector3(0, height / 2, 0) },
            MaterialOverride = paint,
            CustomAabb = new Aabb(new Vector3(-2, 0, -2), new Vector3(4, 3, 4)),
        };
        board.AddChild(light);
        // Without it they seem to hang in the air.
        var shadow = new MeshInstance3D
        {
            Mesh = new PlaneMesh { Size = new Vector2(1.3f, 0.8f) },
            Position = new Vector3(0, 0.05f, 0),
            MaterialOverride = Space.Material("shadow"),
        };
        board.AddChild(shadow);
        AddChild(board);
        return new Card(board, paint, light, shadow);
    }
}
