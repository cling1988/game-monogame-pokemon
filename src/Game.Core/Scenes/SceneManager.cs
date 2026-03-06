namespace Game.Core.Scenes;

public sealed class SceneManager
{
    private readonly Dictionary<string, IGameScene> _scenes = new(StringComparer.Ordinal);

    public IGameScene? CurrentScene { get; private set; }

    public void Register(IGameScene scene)
    {
        _scenes[scene.Name] = scene;
    }

    public void SwitchTo(string sceneName)
    {
        if (!_scenes.TryGetValue(sceneName, out var nextScene))
        {
            throw new InvalidOperationException($"Scene '{sceneName}' was not registered.");
        }

        CurrentScene?.Exit();
        CurrentScene = nextScene;
        CurrentScene.Enter();
    }

    public void Update(GameTickContext context)
    {
        CurrentScene?.Update(context);
    }
}