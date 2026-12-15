using ElSilbon.Core;
using Godot;

namespace ElSilbon.Game.Hud;

/// <summary>
/// Thin colored stripes along the top and sides, after Cruz-Diez and Soto. They do what the whistle does: wide and bright when
/// he is far, thin and dim when he is near, dark and still when he is upon the player.
/// </summary>
public partial class DangerBandView : Control
{
    private const float ChangePerSecond = 1;
    private const float DriftPixelsPerSecond = 10;
    private readonly ColorRect[] _strips = new ColorRect[3];
    private float _width, _light, _drift, _shown;

    public override void _Ready()
    {
        MouseFilter = MouseFilterEnum.Ignore;
        SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
        LayoutPreset[] places = [LayoutPreset.TopWide, LayoutPreset.LeftWide, LayoutPreset.RightWide];
        for (int i = 0; i < 3; i++)
        {
            var material = new ShaderMaterial { Shader = GD.Load<Shader>("res://shaders/band.gdshader") };
            material.SetShaderParameter("edge", i);
            _strips[i] = new ColorRect { Material = material, MouseFilter = MouseFilterEnum.Ignore };
            AddChild(_strips[i]);
            _strips[i].SetAnchorsAndOffsetsPreset(places[i]);
        }
    }

    public void Show(WhistleReading whistle, double dt, bool settled)
    {
        (float width, float light) = whistle.Level switch
        {
            WhistleLevel.Loud => (28f, 1f),
            WhistleLevel.Medium => (18, 0.6f),
            WhistleLevel.Faint => (9, 0.3f),
            WhistleLevel.Silent => (9, 0),
            _ => (_width, _light),
        };
        float there = whistle.Level == WhistleLevel.None ? 0 : 1, step = settled ? 1000 : (float)dt * ChangePerSecond;
        _width = Mathf.MoveToward(_width, width, step * 20);
        _light = Mathf.MoveToward(_light, light, step);
        _shown = Mathf.MoveToward(_shown, there, step);
        if (whistle.Level != WhistleLevel.Silent)
            _drift += (float)dt * DriftPixelsPerSecond;
        _strips[0].OffsetBottom = _width;
        _strips[1].OffsetRight = _width;
        _strips[2].OffsetLeft = -_width;
        foreach (ColorRect strip in _strips)
        {
            var material = (ShaderMaterial)strip.Material;
            material.SetShaderParameter("light", _light);
            material.SetShaderParameter("shown", _shown);
            material.SetShaderParameter("drift", _drift);
            material.SetShaderParameter("toward", (float)(whistle.Bearing / Math.PI));
            material.SetShaderParameter("size", strip.Size);
        }
    }
}
