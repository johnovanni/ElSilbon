using Godot;

namespace ElSilbon.Game.Hud;

/// <summary>An arrow that points the way home. Up is straight ahead.</summary>
public partial class ArrowView : Control
{
    private float _turn;

    public void Turn(float radians)
    {
        if (Math.Abs(radians - _turn) < 0.01f)
            return;
        _turn = radians;
        QueueRedraw();
    }

    public override void _Draw()
    {
        DrawSetTransform(Size / 2, _turn);
        DrawColoredPolygon([new(0, -30), new(21, 2), new(8, 2), new(8, 28), new(-8, 28), new(-8, 2), new(-21, 2)], Style.Edge);
    }
}
