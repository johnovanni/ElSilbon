using ElSilbon.Core;
using ElSilbon.Game.Painting;
using ElSilbon.Game.Views;
using Godot;

namespace ElSilbon.Game.Hud;

/// <summary>Seven notes rising from where he is, drawn as they are whistled.</summary>
public partial class WhistleNotesView : Control
{
    private const double Life = 2.4;
    private const float HalfViewAngle = 27.5f;
    private readonly List<(WhistleNote Note, double Age)> _notes = [];
    private AnimalHeard? _animal;
    private float _animalSeen;

    public override void _Ready()
    {
        MouseFilter = MouseFilterEnum.Ignore;
        SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
    }

    /// <summary>An animal that calls is seen on its side too, small, and gone when his next note comes.</summary>
    public void Hear(AnimalHeard? animal, double dt)
    {
        if (animal is null && _animalSeen <= 0)
            return;
        bool isShown = animal is not null && _notes.Count == 0;
        _animalSeen = Mathf.MoveToward(_animalSeen, isShown ? 1 : 0, (float)dt * 4);
        _animal = animal ?? _animal;
        QueueRedraw();
    }

    public void Add(WhistleNote note) => _notes.Add((note, 0));

    /// <summary>For a sample picture: the whole tune at once.</summary>
    public void AddAll(WhistleReading whistle)
    {
        if (whistle.Loudness > 0)
            for (int i = 0; i < 7; i++)
                _notes.Add((new WhistleNote(i, whistle.Level, whistle.Loudness, whistle.Bearing), Life * 0.3));
        QueueRedraw();
    }

    public void Pass(double dt)
    {
        if (_notes.Count == 0)
            return;
        for (int i = 0; i < _notes.Count; i++)
            _notes[i] = (_notes[i].Note, _notes[i].Age + dt);
        _notes.RemoveAll(n => n.Age > Life);
        QueueRedraw();
    }

    public override void _Draw()
    {
        if (_animal is not null && _animalSeen > 0)
        {
            Vector2 middle = StartOf(_animal.Bearing) - new Vector2(0, Math.Abs(_animal.Bearing) < 3 * Mathf.Pi / 4 ? 0 : 30);
            var light = new Color(Style.Pale, _animalSeen);
            DrawCircle(middle, 50, new Color(Style.Panel, 0.8f * _animalSeen));
            DrawTextureRect(Space.Picture(AnimalPainter.NameOf(_animal.Kind)), new Rect2(middle - new Vector2(38, 38), new Vector2(76, 76)), false, new Color(1, 1, 1, _animalSeen));
            // Its voice.
            foreach (float turn in new[] { 0, Mathf.Pi })
                for (int i = 0; i < 2; i++)
                    DrawArc(middle, 60 + 12 * i, turn - 0.45f, turn + 0.45f, 12, light, 4, true);
        }

        foreach ((WhistleNote note, double age) in _notes)
        {
            // Large when loud, small when faint, in three clear sizes.
            float tall = note.Level switch { WhistleLevel.Loud => 64, WhistleLevel.Medium => 44, _ => 28 };
            float t = (float)(age / Life);
            Vector2 at = StartOf(note.Bearing) + RiseOf(note.Bearing) * ((note.Note - 3) * tall) - new Vector2(0, 70 * t);
            DrawNote(this, at, tall, Math.Min(1, (1 - t) * 2.5f));
        }
    }

    private Vector2 StartOf(double bearing)
    {
        float half = Mathf.Atan(Mathf.Tan(Mathf.DegToRad(HalfViewAngle)) * Size.X / Size.Y), b = (float)bearing;
        if (Math.Abs(b) < half * 0.82f)
            return new Vector2(Size.X * (0.5f + 0.5f * Mathf.Tan(b) / Mathf.Tan(half)), Size.Y * 0.44f);
        if (Math.Abs(b) < 3 * Mathf.Pi / 4)
            return new Vector2(b > 0 ? Size.X - 110 : 110, Size.Y * 0.6f);
        // Behind: along the bottom edge, beside the words.
        return new Vector2(Size.X * (b > 0 ? 0.87f : 0.13f), Size.Y - 50);
    }

    /// <summary>The line the seven notes climb: up to the right, or steeply up and inward at the side of the screen.</summary>
    private static Vector2 RiseOf(double bearing) =>
        Math.Abs(bearing) is > 0.75 and < 3 * Math.PI / 4 ? new Vector2(bearing > 0 ? -0.35f : 0.35f, -0.95f) : new Vector2(0.95f, -0.42f);

    public static void DrawNote(CanvasItem on, Vector2 at, float tall, float alpha)
    {
        // Dark first, a little larger, so the note stands out on leaves and on the moon.
        foreach ((Color color, float grow) in new[] { (new Color(0.02f, 0.03f, 0.08f, 0.85f * alpha), 5f), (new Color(Style.Whistle, alpha), 0f) })
        {
            float k = tall / 44;
            on.DrawSetTransform(at, -0.35f, new Vector2(1.35f, 1));
            on.DrawCircle(Vector2.Zero, 8 * k + grow * 0.6f, color);
            on.DrawSetTransform(Vector2.Zero);
            Vector2 stem = at + new Vector2(9.5f * k, -2 * k), top = stem + new Vector2(0, -34 * k);
            on.DrawLine(stem, top, color, 3.6f * k + grow, true);
            on.DrawPolyline(Curve(top, top + new Vector2(13 * k, 8 * k), top + new Vector2(11 * k, 21 * k)), color, 3.6f * k + grow, true);
        }
    }

    private static Vector2[] Curve(Vector2 a, Vector2 b, Vector2 c) =>
        [.. Enumerable.Range(0, 9).Select(i => a.Lerp(b, i / 8f).Lerp(b.Lerp(c, i / 8f), i / 8f))];
}
