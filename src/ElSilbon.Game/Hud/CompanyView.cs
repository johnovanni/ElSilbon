using ElSilbon.Core;
using ElSilbon.Game.Views;
using Godot;

namespace ElSilbon.Game.Hud;

/// <summary>What Juan carries, each with its key.</summary>
public partial class BelongingsView : PanelContainer
{
    private readonly Label[] _lines = [.. Enumerable.Range(0, 5).Select(_ => Style.Text("", 26, Style.White))];

    public BelongingsView()
    {
        MouseFilter = MouseFilterEnum.Ignore;
        AddThemeStyleboxOverride("panel", Style.BoxStyle(22, 10));
        AddChild(Style.Column(4, _lines));
        foreach (Label line in _lines)
            line.HorizontalAlignment = HorizontalAlignment.Left;
    }

    public void Show(Belongings have)
    {
        Put(0, true, have.HasWhip ? "1   WHIP" : "     NO WHIP", have.InHand == DefenseKind.Whip);
        Put(1, have.GarrochaStrikes > 0, $"2   GARROCHA: {have.GarrochaStrikes}", have.InHand == DefenseKind.Garrocha);
        Put(2, true, $"3   CHILI: {have.Chili}", false);
        Put(3, true, $"     AREPAS: {have.Arepas}", false);
        Put(4, true, $"     REALES: {have.Money}", false);
    }

    private void Put(int line, bool there, string words, bool inHand)
    {
        _lines[line].Visible = there;
        Style.Say(_lines[line], inHand ? words + " ◄" : words, inHand ? Style.Whistle : Style.White);
    }
}

/// <summary>The dogs that follow, and how each is. When they growl, they show where he is.</summary>
public partial class DogsView : PanelContainer
{
    private readonly Label _growl = Style.Text("", 26, Style.Warm);
    private readonly Label _send = Style.Text("F   SEND THE DOGS", 26, Style.Whistle);
    private readonly Label[] _dogs = [.. Enumerable.Range(0, 3).Select(_ => Style.Text("", 26, Style.White))];

    public DogsView()
    {
        MouseFilter = MouseFilterEnum.Ignore;
        AddThemeStyleboxOverride("panel", Style.BoxStyle(22, 10));
        AddChild(Style.Column(4, [.. _dogs, _growl, _send]));
        foreach (Label line in _dogs.Append(_growl).Append(_send))
            line.HorizontalAlignment = HorizontalAlignment.Left;
    }

    public void Show(Shown now)
    {
        DogShown[] friends = [.. now.Dogs.Where(d => d.State != DogState.Lost)];
        Visible = friends.Length > 0;
        for (int i = 0; i < _dogs.Length; i++)
        {
            _dogs[i].Visible = i < friends.Length;
            if (i >= friends.Length)
                continue;
            (string how, Color color) = friends[i] switch
            {
                { State: DogState.Attacking } => ("ATTACKING", Style.Whistle),
                { State: DogState.Following, IsTired: false } => ("READY", Style.Green),
                { State: DogState.Following, IsFallingBehind: true } => ("TIRED! DON'T RUN", Style.Warm),
                { State: DogState.Following, Rested: > 0.02 } dog => ($"RESTED {dog.Rested * 100:0}%", Style.Pale),
                { State: DogState.Following } => ("TIRED", Style.Pale),
                { State: DogState.Riding } dog => (dog.IsTired ? $"IN THE BOAT, RESTED {dog.Rested * 100:0}%" : "IN THE BOAT", Style.Green),
                { State: DogState.LeftBehind } => ("LEFT BEHIND", Style.Warm),
                { State: DogState.AtHome } => ("AT YOUR DOOR", Style.Green),
                _ => ("RAN OFF", Style.Warm),
            };
            Style.Say(_dogs[i], $"{friends[i].Name}: {how}", color);
        }

        _growl.Visible = now.GrowlToward is not null;
        if (now.GrowlToward is { } toward)
            _growl.Text = $"THEY GROWL. HE IS\n{Captions.Words(toward).ToUpperInvariant()}";
        _send.Visible = now.CanSendDogs;
    }
}
