using System.Numerics;
using Game.Core.Gameplay;
using Game.Core.World;

namespace Game.Core.Scenes;

public sealed record OverworldRenderState(
    OverworldMap Map,
    Vector2 PlayerPosition,
    Direction PlayerFacing,
    int PlayerSize,
    IReadOnlyList<OverworldNpcRenderState> Npcs,
    OverworldDialogueRenderState? Dialogue
);

public sealed record OverworldNpcRenderState(
    string Name,
    Vector2 Position,
    int Size,
    bool IsTalking);

public sealed record OverworldDialogueRenderState(
    string Speaker,
    string Text);