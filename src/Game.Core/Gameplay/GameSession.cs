using System.Numerics;
using Game.Core.Data;
using Game.Core.Scenes;
using Game.Core.World;

namespace Game.Core.Gameplay;

public sealed class GameSession
{
    private readonly SceneManager _sceneManager = new();
    private readonly EncounterTables _encounterTables;
    private readonly SpeciesCatalog _speciesCatalog;
    private readonly IReadOnlyDictionary<string, OverworldMapLoadResult> _maps;
    private readonly string _initialMapId;
    private OverworldScene? _overworldScene;
    private BattleScene? _battleScene;

    public string CurrentSceneName => _sceneManager.CurrentScene?.Name ?? "None";
    public OverworldRenderState? OverworldRenderState => _overworldScene?.RenderState;
    public BattleRenderState? BattleRenderState => _battleScene?.RenderState;

    public GameSession(
        IReadOnlyDictionary<string, OverworldMapLoadResult>? maps = null,
        string? initialMapId = null,
        EncounterTables? encounterTables = null,
        SpeciesCatalog? speciesCatalog = null)
    {
        _maps = maps ?? CreateDefaultMapSet();
        _initialMapId = string.IsNullOrWhiteSpace(initialMapId) ? _maps.Keys.First() : initialMapId;
        _encounterTables = encounterTables ?? EncounterTables.CreateDefault();
        _speciesCatalog = speciesCatalog ?? SpeciesCatalog.CreateDefault();
    }

    public void Initialize()
    {
        var overworldScene = new OverworldScene(_maps, _initialMapId, _encounterTables);
        var battleScene = new BattleScene(_speciesCatalog);
        _overworldScene = overworldScene;
        _battleScene = battleScene;

        overworldScene.EncounterTriggered += encounter =>
        {
            battleScene.SetEncounter(encounter);
            _sceneManager.SwitchTo(BattleScene.SceneName);
        };
        battleScene.BattleFinished += () => _sceneManager.SwitchTo(OverworldScene.SceneName);

        _sceneManager.Register(overworldScene);
        _sceneManager.Register(battleScene);
        _sceneManager.SwitchTo(OverworldScene.SceneName);
    }

    public void Update(TimeSpan elapsed, InputSnapshot input)
    {
        _sceneManager.Update(new GameTickContext(elapsed, input));
    }

    public SaveGameData? CreateSaveData()
    {
        return _overworldScene?.CreateSaveData();
    }

    public bool TryApplySaveData(SaveGameData saveData)
    {
        if (_overworldScene is null)
        {
            return false;
        }

        return _overworldScene.TryApplySaveData(saveData);
    }

    private static IReadOnlyDictionary<string, OverworldMapLoadResult> CreateDefaultMapSet()
    {
        var map = OverworldMap.CreateStarterMap();
        var result = new OverworldMapLoadResult(
            MapId: "starter-town",
            Map: map,
            SpawnPosition: new Vector2(112f, 112f),
            Transitions: [],
            Npcs:
            [
                new MapNpcDefinition(
                    Id: "guide",
                    Name: "Guide",
                    X: 6,
                    Y: 6,
                    Dialogue:
                    [
                        "Welcome to starter town",
                        "Press F5 to save and F9 to load",
                    ]),
            ]);
        return new Dictionary<string, OverworldMapLoadResult>(StringComparer.OrdinalIgnoreCase)
        {
            [result.MapId] = result,
        };
    }
}