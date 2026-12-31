namespace ElSilbon.Core;

/// <summary>Taking a night out of a save, and putting it into one.</summary>
public sealed partial class Game
{
    /// <summary>Every stream of chance that has moved on since the night began.</summary>
    private SeededRandom[] Lucks => [_random, _falls, _hands, _verses.Luck, Dogs.Luck, Rides.Luck, _animals.Luck, Silbon.Random];

    /// <summary>The same night, in the village where it was saved. If Juan was leaving, he leaves again.</summary>
    public static Game Load(NightSave save)
    {
        var game = new Game(save.Options with { StartsAtParty = false });
        game.Restore(save);
        return game;
    }

    /// <returns>Null if there can't be such a night.</returns>
    public static Game? TryLoad(NightSave save)
    {
        try
        {
            Game game = Load(save);
            return game.Status == GameStatus.Playing ? game : null;
        }
        catch (Exception e) when (e is ArgumentException or IndexOutOfRangeException or InvalidOperationException or InvalidDataException or KeyNotFoundException or NullReferenceException or OverflowException)
        {
            return null;
        }
    }

    internal void SaveNight(int village, VillageChoice? departure = null)
    {
        _isSaveDue = false;
        _events.Add(new NightSaved(new NightSave
        {
            Options = _options, At = village, Where = World.Places[village].Name, Farthest = _village, Departure = departure,
            Minutes = Clock.Minutes, Drunk = Drink.Level,
            Carried = Score.Carried, Kept = Score.Kept, Villages = Score.Villages, TimesDrivenOff = Score.TimesDrivenOff, TimesBack = Score.TimesBack, ForGoingBack = Score.ForGoingBack,
            Player = Player.Position, Heading = Player.Heading, Breath = Player.Breath, IsOutOfBreath = Player.IsOutOfBreath,
            HasWhip = Belongings.HasWhip, GarrochaStrikes = Belongings.GarrochaStrikes, Chili = Belongings.Chili, Arepas = Belongings.Arepas, Money = Belongings.Money, InHand = Belongings.InHand,
            Him = Silbon.Position, Courage = Silbon.Courage, GoneFor = Silbon.GoneFor, Tricks = _tricks.Save(),
            Pasts = _pasts.ToDictionary(p => p.Key, p => p.Value.Save()), EncountersMet = [.. _encountersMet.Order()], TrailsStarted = [.. _trailsStarted.Order()], WasRescued = _wasRescued, GlimpsesSeen = [.. Glimpses.Seen],
            Played = _played, SinceRain = _sinceRain, Route = [.. _route],
            FindsTaken = [.. Enumerable.Range(0, Finds.Count).Where(i => Finds[i].IsTaken)],
            InDoubt = [.. Enumerable.Range(0, Finds.Count).Where(i => _inDoubt.Contains(Finds[i]))], InDoubtButSafe = [.. Enumerable.Range(0, Finds.Count).Where(i => _safeInDoubt.Contains(Finds[i]))], KnowsTheLight = _knowsTheLight,
            Dogs = [.. Dogs.All.Select(d => d.Save())], Friends = [.. Dogs.Friends.Select(f => Dogs.All.TakeWhile(d => d != f).Count())],
            Mounts = Rides.Save(), Riding = Rides.Riding,
            VersesLeft = _verses.ContestLeft, DeclinesLeft = _verses.DeclinesLeft, AnimalsWait = _animals.Wait, Luck = [.. Lucks.Select(l => l.State)],
        }));
    }

    private void Restore(NightSave save)
    {
        // Nonsense in one place would only come to light much later.
        if (!double.IsFinite(save.Player.X + save.Player.Y + save.Heading + save.Him.X + save.Him.Y + save.Played) || save.Luck.Count != Lucks.Length || save.Dogs.Count != Dogs.All.Count
            || save.At >= World.Places.Count - 1 || World.VillageAt(save.Player) != World.Places[save.At])
            throw new InvalidDataException("This is not a night on this map.");
        // The options are the player's again: the party is only where a new night begins.
        _options = save.Options;
        Clock.Spend(save.Minutes - Clock.Minutes);
        if (Clock.IsDawn)
            throw new InvalidDataException("This night is over.");
        Drink.Add(save.Drunk);
        Score.Restore(save);
        Player.Restore(save);
        Belongings.Restore(save);
        Silbon.Restore(save);
        _isDrivenOff = save.GoneFor is not null;
        _tricks.Restore(save.Tricks);
        foreach ((int village, PastSave past) in save.Pasts)
            _pasts[village] = VillagePast.From(past);
        _encountersMet.UnionWith(save.EncountersMet);
        _trailsStarted.UnionWith(save.TrailsStarted);
        Glimpses.Restore(save.GlimpsesSeen);
        (_village, _wasRescued, _played, _sinceRain) = (save.Farthest, save.WasRescued, save.Played, save.SinceRain);
        _route.Clear();
        _route.AddRange(save.Route);
        foreach (int i in save.FindsTaken)
            Finds[i].IsTaken = true;
        _inDoubt.AddRange(save.InDoubt.Select(i => Finds[i]).Where(f => f.Treasure is not null));
        _safeInDoubt.UnionWith(save.InDoubtButSafe.Select(i => Finds[i]));
        _knowsTheLight = save.KnowsTheLight;
        Dogs.Restore(save);
        Rides.Restore(save);
        _verses.Restore(save);
        _animals.Wait = save.AnimalsWait;
        foreach ((SeededRandom luck, ulong state) in Lucks.Zip(save.Luck))
            luck.State = state;
        _distanceBefore = Silbon.Position.DistanceTo(Player.Position);
        _stretch = World.NearestWay(Player.Position).Stretch;
        Listen();
        StopAt(save.At);
        if (save.Departure is { } how)
            Village!.LeaveAgain(how);
    }
}
