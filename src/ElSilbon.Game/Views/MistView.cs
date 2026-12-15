using ElSilbon.Core;
using Godot;

namespace ElSilbon.Game.Views;

/// <summary>Drifting mist and fireflies. They stay near the player by wrapping round as the player moves.</summary>
public partial class MistView : Node3D
{
    private const double MistReach = 110;
    private const double FlyReach = 45;
    private readonly List<(Vec2 Home, double Height)> _mist = [];
    private readonly List<(Vec2 Home, double Height)> _flies = [];
    private MultiMesh _mistBatch = null!;
    private MultiMesh _flyBatch = null!;

    public override void _Ready()
    {
        var random = new SeededRandom(77);
        _mistBatch = Batch("mist", 40);
        _flyBatch = Batch("firefly", 150);
        Scatter(_mist, _mistBatch, MistReach, 1.2, 2.2);
        Scatter(_flies, _flyBatch, FlyReach, 0.5, 3.4);

        void Scatter(List<(Vec2, double)> list, MultiMesh batch, double reach, double low, double high)
        {
            for (int i = 0; i < batch.InstanceCount; i++)
            {
                list.Add((new Vec2(random.Range(0, 2 * reach), random.Range(0, 2 * reach)), random.Range(low, high)));
                batch.SetInstanceCustomData(i, new Color((float)random.NextDouble(), 0, 0));
            }
        }
    }

    public void Follow(Vec2 player)
    {
        Place(_mist, _mistBatch, MistReach, player);
        Place(_flies, _flyBatch, FlyReach, player);
    }

    private static void Place(List<(Vec2 Home, double Height)> list, MultiMesh batch, double reach, Vec2 player)
    {
        for (int i = 0; i < list.Count; i++)
        {
            Vec2 home = list[i].Home;
            var at = new Vec2(Wrap(home.X, player.X, reach), Wrap(home.Y, player.Y, reach));
            batch.SetInstanceTransform(i, new Transform3D(Basis.Identity, Space.ToGodot(at, list[i].Height)));
        }
    }

    private static double Wrap(double home, double player, double reach) =>
        player - reach + (((home - player) % (2 * reach)) + 2 * reach) % (2 * reach);

    private MultiMesh Batch(string shader, int count)
    {
        var batch = new MultiMesh
        {
            TransformFormat = MultiMesh.TransformFormatEnum.Transform3D,
            UseCustomData = true,
            Mesh = new QuadMesh { Size = Vector2.One },
            InstanceCount = count,
        };
        AddChild(new MultiMeshInstance3D
        {
            Multimesh = batch,
            MaterialOverride = Space.Material(shader),
            CustomAabb = new Aabb(new Vector3(-1e5f, -100, -1e5f), new Vector3(2e5f, 300, 2e5f)),
        });
        return batch;
    }
}
