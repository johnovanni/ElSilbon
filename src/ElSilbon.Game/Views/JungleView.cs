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
    private readonly List<PlantCard>[] _sorted = [.. Pictures.Select(_ => new List<PlantCard>())];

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

    /// <summary>Shows these plants. Give the nearest first: that is the quickest to draw.</summary>
    public void Show(IEnumerable<PlantCard> cards)
    {
        foreach (List<PlantCard> list in _sorted)
            list.Clear();
        CardCount = 0;
        foreach (PlantCard card in cards)
        {
            _sorted[card.Picture].Add(card);
            CardCount++;
        }

        for (int i = 0; i < _batches.Length; i++)
        {
            List<PlantCard> list = _sorted[i];
            var data = new float[list.Count * FloatsPerCard];
            for (int n = 0; n < list.Count; n++)
            {
                PlantCard card = list[n];
                Span<float> d = data.AsSpan(n * FloatsPerCard, FloatsPerCard);
                // Three rows of a transform that only moves, then height, mirror and shade.
                d[0] = d[5] = d[10] = 1;
                d[3] = (float)card.Position.X;
                d[11] = -(float)card.Position.Y;
                d[12] = card.Height;
                d[13] = card.Mirrored ? -1 : 1;
                d[14] = card.Shade;
            }

            if (_batches[i].InstanceCount != list.Count)
                _batches[i].InstanceCount = list.Count;
            if (list.Count > 0)
                _batches[i].Buffer = data;
        }
    }
}
