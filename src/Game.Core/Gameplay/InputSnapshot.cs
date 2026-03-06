namespace Game.Core.Gameplay;

public readonly record struct InputSnapshot(
    bool Up,
    bool Down,
    bool Left,
    bool Right,
    bool Confirm,
    bool Cancel)
{
    public bool HasMovement => Up || Down || Left || Right;
}