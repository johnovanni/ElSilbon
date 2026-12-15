namespace ElSilbon.Core;

public enum PlantKind { Bush, Palm, Flower }

/// <param name="Size">Height in meters.</param>
/// <param name="Look">From 0 to 1: which picture to use.</param>
/// <param name="Radius">How thick its trunk is. Only palms stop the player.</param>
public readonly record struct Plant(Vec2 Position, PlantKind Kind, double Size, double Look, double Radius);
