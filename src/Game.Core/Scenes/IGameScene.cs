namespace Game.Core.Scenes;

public interface IGameScene
{
    string Name { get; }
    void Enter();
    void Exit();
    void Update(GameTickContext context);
}