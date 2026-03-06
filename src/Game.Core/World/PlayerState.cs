using System.Numerics;
using Game.Core.Gameplay;

namespace Game.Core.World;

public sealed class PlayerState
{
    public Vector2 Position { get; set; }
    public Direction Facing { get; set; } = Direction.Down;
}