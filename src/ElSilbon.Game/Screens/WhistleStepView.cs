using ElSilbon.Core;
using ElSilbon.Game.Hud;
using Godot;

namespace ElSilbon.Game.Screens;

/// <summary>One step of the whistle, as it looks on the screen, and what it means.</summary>
public partial class WhistleStepView : HBoxContainer
{
    public WhistleStepView(WhistleLevel level, string meaning)
    {
        AddThemeConstantOverride("separation", 24);
        AddChild(new Sign(level) { CustomMinimumSize = new Vector2(250, 64) });
        AddChild(Style.Text(meaning, 30, Style.White));
    }

    private sealed partial class Sign(WhistleLevel level) : Control
    {
        public override void _Draw()
        {
            (float tall, float band, float light) = level switch
            {
                WhistleLevel.Loud => (40f, 12f, 1f),
                WhistleLevel.Medium => (32, 9, 0.6f),
                WhistleLevel.Faint => (20, 5, 0.35f),
                _ => (0, 5, 0),
            };
            Color[] colors = [new("#e4572e"), new("#f2b63c"), new("#2b99b8"), new("#4d61d9")];
            DrawRect(new Rect2(0, 0, Size.X, band), new Color("#101a33"));
            for (int x = 0; x < Size.X && light > 0; x += 10)
                DrawRect(new Rect2(x, 0, 6, band), new Color(colors[x / 10 % 4], light));
            for (int i = 0; i < 5 && tall > 0; i++)
                WhistleNotesView.DrawNote(this, new Vector2(30 + i * tall * 0.95f, Size.Y - 6 - i * 2), tall, 1);
        }
    }
}
