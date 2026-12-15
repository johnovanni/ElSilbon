using ElSilbon.Core;
using ElSilbon.Game.Painting;
using Godot;

namespace ElSilbon.Game.Views;

/// <summary>The dogs, and what there is to pick up. A soft light hangs over what is still waiting to be found.</summary>
public partial class FiguresView : Node3D
{
    private const float DogPictureHeight = 1.25f;
    private const float FindHeight = 1.5f;
    private readonly Dictionary<string, Texture2D> _pictures = [];
    private readonly List<Card> _dogs = [];
    private readonly List<Card> _finds = [];
    private double _time;

    private sealed record Card(MeshInstance3D Board, ShaderMaterial Paint, MeshInstance3D Light);

    /// <param name="heading">Where the player looks.</param>
    public void Show(IReadOnlyList<DogShown> dogs, IReadOnlyList<Find> finds, Vec2 player, double heading, double dt)
    {
        _time += dt;
        for (int i = 0; i < dogs.Count; i++)
        {
            DogShown dog = dogs[i];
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
            card.Paint.SetShaderParameter("picture", Picture(DogPainter.NameOf(dog.Look, pose)));
            // A lost dog watches the player come.
            double looks = dog.State == DogState.Lost ? dog.Position.HeadingTo(player) : dog.Heading;
            card.Paint.SetShaderParameter("mirror", Math.Sin(looks - heading) < 0 ? -1f : 1f);
            double hop = dog.Speed > 0.6 ? 0.09 * Math.Abs(Math.Sin(_time * 9 + i)) : dog.IsBiting ? 0.12 * Math.Abs(Math.Sin(_time * 6 + i)) : 0;
            card.Board.Position = Space.ToGodot(dog.Position, hop);
            card.Light.Visible = dog.State == DogState.Lost;
        }

        for (int i = 0; i < finds.Count; i++)
        {
            if (_finds.Count <= i)
            {
                _finds.Add(Make(FindHeight, PlantPainter.FlowerSize));
                _finds[i].Paint.SetShaderParameter("picture", Picture(finds[i].Kind == FindKind.Chili ? "chili" : "cat-o-nine-tails"));
                _finds[i].Board.Position = Space.ToGodot(finds[i].Position, 0);
            }

            _finds[i].Board.Visible = !finds[i].IsTaken;
        }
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
        AddChild(board);
        return new Card(board, paint, light);
    }
}
