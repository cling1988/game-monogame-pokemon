namespace Game.Core.Gameplay;

public sealed record SaveGameData(
    string MapId,
    float PlayerX,
    float PlayerY,
    Direction Facing);