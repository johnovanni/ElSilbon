namespace ElSilbon.Core;

public enum EncounterKind { StandingInRoad, LongStraight, EmptyHouse, LostDog, Musicians, Cano, WrongWhistle, Rainstorm }

/// <summary>The way from one village to the next: a long moonlit road and a short dark trail.</summary>
/// <param name="Fork">How far from the village the trail leaves the road. It comes back the same distance before the next.</param>
/// <param name="Straight">Where the long straight part of the main road is, if it has one.</param>
/// <param name="Creek">The caño that crosses this stretch, if it has one.</param>
public sealed record Stretch(
    int Index, RoadPath Main, RoadPath Trail, double Fork, EncounterKind Encounter, (double From, double To)? Straight, Creek? Creek = null);
