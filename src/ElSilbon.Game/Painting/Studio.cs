using ElSilbon.Core;
using Godot;

namespace ElSilbon.Game.Painting;

/// <summary>Paints every picture the game uses and saves them as PNG files in res://art.</summary>
public static class Studio
{
    private static string[] _only = [];

    /// <param name="only">The beginnings of the names of the pictures to paint. With none, all are painted.</param>
    public static async Task PaintAll(Node host, params string[] only)
    {
        _only = only;
        for (int p = 0; p < PlantPainter.PaletteCount; p++)
        {
            int palette = p;
            for (int v = 0; v < 3; v++)
            {
                int variant = v;
                await Save(host, $"bush-{p}-{v}", PlantPainter.BushSize, c => PlantPainter.Bush(c, palette, variant));
            }

            for (int v = 0; v < 2; v++)
            {
                int variant = v;
                await Save(host, $"palm-{p}-{v}", PlantPainter.PalmSize, c => PlantPainter.Palm(c, palette, variant));
            }
        }

        for (int v = 0; v < 4; v++)
        {
            int variant = v;
            await Save(host, $"flower-{v}", PlantPainter.FlowerSize, c => PlantPainter.FlowerPatch(c, variant));
        }

        await Save(host, "sky", SkyPainter.SkySize, SkyPainter.Sky);
        await Save(host, "moon", SkyPainter.MoonSize, SkyPainter.Moon);
        await Save(host, "road", SkyPainter.TileSize, SkyPainter.Road);
        await Save(host, "ground", SkyPainter.TileSize, SkyPainter.Ground);
        for (int i = 0; i < HousePainter.Count; i++)
        {
            int which = i;
            await Save(host, $"house-{i}-front", HousePainter.FrontSize, c => HousePainter.Front(c, which));
            await Save(host, $"house-{i}-side", HousePainter.SideSize, c => HousePainter.Side(c, which));
            await Save(host, $"house-{i}-back", HousePainter.FrontSize, c => HousePainter.Back(c, which));
        }

        await Save(host, "house-roof", HousePainter.RoofSize, HousePainter.Roof);

        for (int look = 0; look < DogPainter.Looks; look++)
            foreach (DogPose pose in Enum.GetValues<DogPose>())
                for (int v = 0; v < DogPainter.ViewsOf(pose); v++)
                {
                    (int which, int view) = (look, v);
                    await Save(host, DogPainter.NameOf(look, pose, v), DogPainter.Size, c => DogPainter.Paint(c, which, pose, view), pose == DogPose.Lunge ? 1 : 0.625f);
                }

        for (int v = 0; v < SolidPainter.Views; v++)
        {
            int view = v;
            await Save(host, $"horse-stand-{v}", RidePainter.HorseSize, c => RidePainter.Horse(c, false, view), 0.75f);
            await Save(host, $"horse-run-{v}", RidePainter.HorseSize, c => RidePainter.Horse(c, true, view), 0.75f);
            await Save(host, $"mule-stand-{v}", RidePainter.HorseSize, c => RidePainter.Mule(c, false, view), 0.75f);
            await Save(host, $"mule-run-{v}", RidePainter.HorseSize, c => RidePainter.Mule(c, true, view), 0.75f);
            await Save(host, $"boatman-{v}", RidePainter.BoatmanSize, c => RidePainter.Boatman(c, view), 0.75f);
        }

        await Save(host, "horse-neck", RidePainter.NeckSize, RidePainter.Neck);
        await Save(host, "horse-ear", RidePainter.EarSize, c => RidePainter.Ear(c, true));
        await Save(host, "horse-ear-back", RidePainter.EarSize, c => RidePainter.Ear(c, false));
        await Save(host, "mule-neck", RidePainter.NeckSize, RidePainter.MuleNeck);
        await Save(host, "mule-ear", RidePainter.EarSize, c => RidePainter.MuleEar(c, true));
        await Save(host, "mule-ear-back", RidePainter.EarSize, c => RidePainter.MuleEar(c, false));
        await Save(host, "boat-wood", RidePainter.WoodSize, RidePainter.Wood);
        await Save(host, "coins", PlantPainter.FlowerSize, RidePainter.Coins);
        await Save(host, "treasure-jar", PlantPainter.FlowerSize, TreasurePainter.Jar);
        await Save(host, "treasure-spur", PlantPainter.FlowerSize, TreasurePainter.Spur);
        await Save(host, "treasure-medal", PlantPainter.FlowerSize, TreasurePainter.Medal);
        await Save(host, "treasure-purse", PlantPainter.FlowerSize, TreasurePainter.Purse);
        await Save(host, "gathering", GatheringPainter.Size, GatheringPainter.Paint);
        await Save(host, "musicians", GatheringPainter.WalkersSize, GatheringPainter.Walkers, GatheringPainter.WalkersScale);
        await Save(host, "home-door", GatheringPainter.DoorwaySize, GatheringPainter.Doorway);
        foreach (AnimalKind kind in Enum.GetValues<AnimalKind>())
            await Save(host, AnimalPainter.NameOf(kind), AnimalPainter.Size, c => AnimalPainter.Paint(c, kind));
        await Save(host, "chili", PlantPainter.FlowerSize, PlantPainter.ChiliBush);
        await Save(host, "garrocha", PlantPainter.FlowerSize, WeaponPainter.Garrocha);
        await Save(host, "silbon-reaching", SilbonPainter.BustSize, SilbonPainter.Reaching);
        await Save(host, "silbon-bust", SilbonPainter.BustSize, SilbonPainter.Bust);
        await Save(host, "silbon-arm", SilbonPainter.BustSize, c => SilbonPainter.Arm(c, 1));
        await Save(host, "silbon-hand", SilbonPainter.HandSize, SilbonPainter.Hand);
        await Save(host, "silbon-hand-light", SilbonPainter.HandSize, SilbonPainter.HandLight);
        await Save(host, "silbon-sack", new Vector2I(512, 536), SilbonPainter.Sack);
        await Save(host, "silbon-sack-light", new Vector2I(512, 536), SilbonPainter.SackLight);
        await Save(host, "silbon-sitting", new Vector2I(1024, 800), SilbonPainter.Sitting);
        await Save(host, "silbon", SilbonPainter.Size, SilbonPainter.Paint);
        await Save(host, "silbon-pale", SilbonPainter.Size, c =>
        {
            // For the dark last page: the same figure before the moon.
            c.Dot(512, 640, 500, new Color("#b9c6e6"));
            c.Dot(512, 640, 440, new Color("#f3f1dc"));
            SilbonPainter.Paint(c);
        });
    }

    /// <param name="scale">Smaller than 1 for pictures that are never seen large. There are many of those.</param>
    private static async Task Save(Node host, string name, Vector2I size, Action<Canvas> paint, float scale = 1)
    {
        if (_only.Length > 0 && !_only.Any(o => name.StartsWith(o, StringComparison.Ordinal)))
            return;
        var room = new SubViewport
        {
            Size = (Vector2I)((Vector2)size * scale),
            TransparentBg = true,
            Msaa2D = Viewport.Msaa.Msaa8X,
            RenderTargetUpdateMode = SubViewport.UpdateMode.Always,
        };
        room.AddChild(new Canvas { Paint = paint, Scale = new Vector2(scale, scale) });
        host.AddChild(room);
        for (int i = 0; i < 3; i++)
            await host.ToSignal(RenderingServer.Singleton, RenderingServer.SignalName.FramePostDraw);
        Image image = room.GetTexture().GetImage();
        image.Convert(Image.Format.Rgba8);
        ClearEdges(image);
        Error error = image.SavePng($"res://art/{name}.png");
        GD.Print($"painted {name} {error}");
        room.QueueFree();
    }

    /// <summary>Soft edges come out mixed with black. This takes the black out again.</summary>
    private static void ClearEdges(Image image)
    {
        byte[] data = image.GetData();
        for (int i = 0; i < data.Length; i += 4)
        {
            int a = data[i + 3];
            if (a is 0 or 255)
                continue;
            for (int k = 0; k < 3; k++)
                data[i + k] = (byte)Math.Min(255, data[i + k] * 255 / a);
        }

        image.SetData(image.GetWidth(), image.GetHeight(), false, Image.Format.Rgba8, data);
    }
}
