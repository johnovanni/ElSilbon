using ElSilbon.Core;
using Godot;

namespace ElSilbon.Game.Views;

/// <summary>Everything seen through Juan's eyes, without any words on it.</summary>
public partial class SceneView : Node3D
{
    private readonly ShaderMaterial _finish = Space.Material("drunk");
    private readonly CanvasLayer _finishLayer = new() { Layer = 1, Visible = false };
    private float _soft;
    private float _ghost;
    private float _colorLeft = 1;
    private const float FarBlur = 0.12f;
    private const float Softest = 1.6f;
    private readonly Godot.Environment _air = new()
    {
        BackgroundMode = Godot.Environment.BGMode.Color,
        BackgroundColor = new Color("#0a143a"),
        GlowEnabled = true,
        GlowIntensity = 0.5f,
        GlowBloom = 0.02f,
        GlowHdrThreshold = 0.95f,
    };

    private Haze? _haze;
    private static (double Rain, double Flash)? _weather;

    /// <summary>Most lines the scene is drawn with. Fewer is faster and softer. Null chooses by screen.</summary>
    public static int? MostLines { get; set; }

    public JungleView Jungle { get; } = new();
    public GroundView Ground { get; } = new();
    public SkyView Sky { get; } = new();
    public MistView Mist { get; } = new();
    public RainView Rain { get; } = new();
    public Camera3D Eye { get; } = new() { Fov = 55, Near = 0.1f, Far = 2000 };

    public override void _Ready()
    {
        foreach (Node3D part in new Node3D[] { Sky, Ground, Jungle, Mist, Eye })
            AddChild(part);
        Eye.Attributes = new CameraAttributesPractical { DofBlurFarDistance = 18, DofBlurFarTransition = 25, DofBlurAmount = FarBlur };
        AddChild(new WorldEnvironment { Environment = _air });
        var sheet = new ColorRect { Material = _finish, MouseFilter = Control.MouseFilterEnum.Ignore };
        sheet.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);
        _finishLayer.AddChild(sheet);
        AddChild(_finishLayer);
        AddChild(Rain);
    }

    public override void _EnterTree()
    {
        if (GetViewport() is not Window window)
            return;
        window.SizeChanged += LimitPixels;
        LimitPixels();
    }

    public override void _ExitTree()
    {
        if (GetViewport() is Window window)
            window.SizeChanged -= LimitPixels;
    }

    /// <summary>
    /// Draws the scene with at most 1080 lines, or 810 on a screen reported as larger than that: on the owner's PC
    /// those are the USB screens, which are slower. Words are drawn separately, at full size.
    /// </summary>
    private void LimitPixels()
    {
        float lines = GetWindow().Size.Y;
        int most = MostLines ?? (lines > 1080 ? 810 : 1080);
        GetViewport().Scaling3DScale = Math.Clamp(most / Math.Max(1, lines), 0.25f, 1);
    }

    /// <param name="heading">Core's heading: 0 is north, growing clockwise.</param>
    public void LookFrom(Vec2 player, double heading, double eyeHeight = 1.65, double lift = 0.02, (double Turn, double Tilt) sway = default)
    {
        Eye.Position = Space.ToGodot(player, eyeHeight);
        Eye.Rotation = new Vector3((float)lift, -(float)(heading + sway.Turn), (float)sway.Tilt);
        Sky.Follow(player);
        Ground.Follow(player);
        Mist.Follow(player);
    }

    /// <summary>Softens what Juan sees. Godot is told only when something changes.</summary>
    public void SetHaze(Haze haze)
    {
        if (_haze == haze)
            return;
        _haze = haze;
        var eyes = (CameraAttributesPractical)Eye.Attributes;
        (eyes.DofBlurFarEnabled, eyes.DofBlurAmount) = (haze.Far > 0, FarBlur * haze.Far);
        (_air.GlowIntensity, _air.GlowBloom, _air.GlowHdrThreshold) = (0.5f + 0.9f * haze.Halo, 0.02f + 0.1f * haze.Halo, 0.95f - 0.2f * haze.Halo);
        (_soft, _ghost) = (Softest * haze.Soft, haze.Double);
        UpdateFinish();
    }

    /// <summary>Rain, and lightning behind its clouds, both from 0 to 1.</summary>
    public void SetWeather(double rain, double flash)
    {
        Rain.Show(rain);
        SetSky(rain, flash);
    }

    /// <summary>The weather in the sky now.</summary>
    public static (double Rain, double Flash) WeatherNow => _weather ?? default;

    /// <summary>The sky is one for all scenes, so whoever comes back to the title must clear it.</summary>
    public static void SetSky(double rain, double flash)
    {
        if (_weather == (rain, flash))
            return;
        _weather = (rain, flash);
        RenderingServer.GlobalShaderParameterSet("rain", (float)rain);
        RenderingServer.GlobalShaderParameterSet("flash", (float)flash);
    }

    /// <summary>1 is full color, 0 is gray.</summary>
    public void SetColorLeft(float amount)
    {
        _colorLeft = amount;
        UpdateFinish();
    }

    /// <summary>The finishing layer costs time, so it is there only when it changes something.</summary>
    private void UpdateFinish()
    {
        _finish.SetShaderParameter("soft", _soft);
        _finish.SetShaderParameter("ghost", _ghost);
        _finish.SetShaderParameter("color_left", _colorLeft);
        _finishLayer.Visible = _soft > 0 || _ghost > 0 || _colorLeft < 1;
    }

    /// <summary>How much of its own light everything loses before a sky that is lit from behind.</summary>
    private const double Backlit = 0.8;

    /// <summary>Where one sees less far, under the trees, it is darker too.</summary>
    /// <param name="light">How much of the moonlight is left when he is near.</param>
    /// <param name="flash">How bright the lightning is, from 0 to 1.</param>
    public static void SetViewDistance(double meters, double light = 1, double flash = 0)
    {
        RenderingServer.GlobalShaderParameterSet("view_distance", (float)meters);
        RenderingServer.GlobalShaderParameterSet("moonlight", (float)(Math.Max(0.5, Mathf.Remap(meters, 120, 250, 0.58, 1)) * light * (1 - Backlit * flash)));
    }
}
