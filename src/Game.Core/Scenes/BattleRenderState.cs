namespace Game.Core.Scenes;

public sealed record BattleRenderState(
    string PlayerSpecies,
    int PlayerLevel,
    string EnemySpecies,
    int EnemyLevel,
    int PlayerHp,
    int PlayerMaxHp,
    int EnemyHp,
    int EnemyMaxHp,
    BattleUiMode UiMode,
    int ActionSelection,
    int MoveSelection,
    string Message,
    IReadOnlyList<BattleMoveRenderState> Moves
);