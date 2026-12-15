namespace ElSilbon.Core;

/// <param name="Forward">From -1, backward, to 1.</param>
/// <param name="Turn">From -1, left, to 1, by keys.</param>
/// <param name="MouseTurn">Radians turned by the mouse since the last step.</param>
public readonly record struct PlayerInput(double Forward, double Turn, double MouseTurn, bool Run);
