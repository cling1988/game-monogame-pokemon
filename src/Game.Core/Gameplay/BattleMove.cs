namespace Game.Core.Gameplay;

public sealed record BattleMove(
    string Name,
    string Type,
    int Power,
    int MaxPp,
    int CurrentPp);