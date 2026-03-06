namespace Game.Core.Scenes;

public sealed record BattleMoveRenderState(
    string Name,
    string Type,
    int Power,
    int CurrentPp,
    int MaxPp);