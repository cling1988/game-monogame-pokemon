using Game.Core.Gameplay;

namespace Game.Core.Scenes;

public readonly record struct GameTickContext(TimeSpan Elapsed, InputSnapshot Input);