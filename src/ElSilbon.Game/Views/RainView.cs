using Godot;

namespace ElSilbon.Game.Views;

/// <summary>The rain before Juan's eyes. When it is dry it isn't drawn at all.</summary>
public partial class RainView : CanvasLayer
{
    private readonly ShaderMaterial _strokes = Space.Material("rain");

    /// <summary>How hard it rains, from 0 to 1.</summary>
    public double Rain { get; private set; }

    public RainView() => (Layer, Visible) = (0, false);

    public override void _Ready()
    {
        var sheet = new ColorRect { Material = _strokes, MouseFilter = Control.MouseFilterEnum.Ignore };
        sheet.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);
        AddChild(sheet);
    }

    public void Show(double rain)
    {
        if (rain == Rain)
            return;
        (Rain, Visible) = (rain, rain > 0);
        Vector2 size = GetViewport().GetVisibleRect().Size;
        _strokes.SetShaderParameter("aspect", size.X / size.Y);
        _strokes.SetShaderParameter("rain", (float)rain);
    }
}
