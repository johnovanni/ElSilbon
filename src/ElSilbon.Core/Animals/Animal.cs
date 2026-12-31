namespace ElSilbon.Core;

public enum AnimalKind { Toad, Potoo, Pauraque, ThickKnee, Howler, Chachalaca }

/// <summary>An animal of the llano that is heard at night. Sources for names, calls and hours are in docs/culture.md.</summary>
/// <param name="Does">What its call is like.</param>
/// <param name="From">The first minute after 7:00 PM in which it calls.</param>
/// <param name="To">The last.</param>
/// <param name="Often">How often it calls, compared with the others.</param>
public sealed record Animal(AnimalKind Kind, string Spanish, string English, string Does, double From, double To, double Often)
{
    public static IReadOnlyList<Animal> All { get; } =
    [
        new(AnimalKind.Toad, "SAPO", "toad", "trills", 0, 630, 1),
        new(AnimalKind.Potoo, "NICTIBIO", "potoo, a night bird", "wails", 120, 540, 0.6),
        new(AnimalKind.Pauraque, "AGUAITACAMINO", "pauraque, a night bird", "whistles", 0, 630, 0.6),
        new(AnimalKind.ThickKnee, "ALCARAVÁN", "thick-knee, a long-legged bird", "cackles", 60, 570, 1.5),
        new(AnimalKind.Howler, "ARAGUATO", "howler monkey", "roars", 510, 630, 1.2),
        new(AnimalKind.Chachalaca, "GUACHARACA", "chachalaca, a bird of the dawn", "shouts", 590, 630, 3),
    ];

    public static Animal Of(AnimalKind kind) => All[(int)kind];
}

/// <summary>An animal that has just called, as Juan hears it now.</summary>
/// <param name="Bearing">0 is ahead, positive is to the right.</param>
public sealed record AnimalHeard(AnimalKind Kind, Direction Direction, double Bearing);
