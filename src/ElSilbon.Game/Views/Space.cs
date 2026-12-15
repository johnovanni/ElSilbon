using ElSilbon.Core;
using Godot;

namespace ElSilbon.Game.Views;

/// <summary>Turns places on Core's flat map into Godot's 3D space.</summary>
public static class Space
{
    /// <summary>East stays X; north is Godot's minus Z.</summary>
    public static Vector3 ToGodot(Vec2 p, double height) => new((float)p.X, (float)height, -(float)p.Y);

    public static Texture2D Picture(string name) => GD.Load<Texture2D>($"res://art/{name}.png");

    public static ShaderMaterial Material(string shader, params (string Name, Variant Value)[] settings)
    {
        var material = new ShaderMaterial { Shader = GD.Load<Shader>($"res://shaders/{shader}.gdshader") };
        foreach ((string name, Variant value) in settings)
            material.SetShaderParameter(name, value);
        return material;
    }
}
