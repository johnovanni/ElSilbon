using ElSilbon.Core;
using Godot;

namespace ElSilbon.Game.Views;

/// <param name="Picture">Which of <see cref="JungleView.Pictures"/> to show.</param>
/// <param name="Height">Height of the whole picture in meters.</param>
public readonly record struct PlantCard(Vec2 Position, int Picture, float Height, bool Mirrored, float Shade = 1);

/// <summary>Draws all the plants: one batch for each picture.</summary>
public partial class JungleView : Node3D
{
    public static readonly string[] Pictures =
    [
        .. from p in Enumerable.Range(0, 5) from v in Enumerable.Range(0, 3) select $"bush-{p}-{v}",
        .. from p in Enumerable.Range(0, 5) from v in Enumerable.Range(0, 2) select $"palm-{p}-{v}",
        .. from v in Enumerable.Range(0, 4) select $"flower-{v}",
    ];

    public const int FirstPalm = 15;
    public const int FirstFlower = 25;

    private const int FloatsPerCard = 16;
    private readonly MultiMesh[] _batches = new MultiMesh[Pictures.Length];

    public int CardCount { get; private set; }

    public override void _Ready()
    {
        for (int i = 0; i < Pictures.Length; i++)
        {
            Texture2D picture = Space.Picture(Pictures[i]);
            Vector2 size = picture.GetSize();
            _batches[i] = new MultiMesh
            {
                TransformFormat = MultiMesh.TransformFormatEnum.Transform3D,
                UseCustomData = true,
                Mesh = new QuadMesh { Size = Vector2.One, CenterOffset = new Vector3(0, 0.5f, 0) },
            };
            AddChild(new MultiMeshInstance3D
            {
                Multimesh = _batches[i],
                MaterialOverride = Space.Material("card", ("picture", picture), ("aspect", size.X / size.Y)),
                CustomAabb = new Aabb(new Vector3(-1e5f, -100, -1e5f), new Vector3(2e5f, 300, 2e5f)),
                CastShadow = GeometryInstance3D.ShadowCastingSetting.Off,
            });
        }
    }

    /// <summary>Sorts the plants by picture, the nearest first, because that is the quickest to draw. It touches nothing of Godot's, so it can be done beside the drawing.</summary>
    public static float[][] Arrange(PlantCard[][] squares, Vec2 player)
    {
        var sorted = new List<(double Away, PlantCard Card)>[Pictures.Length];
        for (int i = 0; i < sorted.Length; i++)
            sorted[i] = new(400);
        foreach (PlantCard[] square in squares)
            foreach (PlantCard card in square)
                sorted[card.Picture].Add((card.Position.DistanceTo(player), card));
        return [.. sorted.Select(list =>
        {
            list.Sort((a, b) => a.Away.CompareTo(b.Away));
            var data = new float[list.Count * FloatsPerCard];
            for (int n = 0; n < list.Count; n++)
            {
                PlantCard card = list[n].Card;
                Span<float> d = data.AsSpan(n * FloatsPerCard, FloatsPerCard);
                // Three rows of a transform that only moves, then height, mirror and shade.
                d[0] = d[5] = d[10] = 1;
                d[3] = (float)card.Position.X;
                d[11] = -(float)card.Position.Y;
                d[12] = card.Height;
                d[13] = card.Mirrored ? -1 : 1;
                d[14] = card.Shade;
            }

            return data;
        })];
    }

    /// <summary>Shows plants that have been arranged.</summary>
    public void Show(float[][] arranged)
    {
        CardCount = arranged.Sum(a => a.Length) / FloatsPerCard;
        for (int i = 0; i < _batches.Length; i++)
        {
            int count = arranged[i].Length / FloatsPerCard;
            if (_batches[i].InstanceCount != count)
                _batches[i].InstanceCount = count;
            if (count > 0)
                _batches[i].Buffer = arranged[i];
        }
    }
}
