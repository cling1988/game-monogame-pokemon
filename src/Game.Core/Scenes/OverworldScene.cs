using System.Numerics;
using Game.Core.Data;
using Game.Core.Gameplay;
using Game.Core.World;

namespace Game.Core.Scenes;

public sealed class OverworldScene : IGameScene
{
    private sealed class RuntimeNpc
    {
        public required string Name { get; init; }
        public required int X { get; init; }
        public required int Y { get; init; }
        public required IReadOnlyList<string> Dialogue { get; init; }
    }

    private readonly Random _random = new();
    private readonly EncounterTables _encounterTables;
    private readonly IReadOnlyDictionary<string, OverworldMapLoadResult> _maps;
    private readonly string _initialMapId;
    private readonly PlayerState _player = new();
    private OverworldMapLoadResult _currentMapData;
    private string _currentMapId;
    private List<RuntimeNpc> _activeNpcs = [];
    private int _activeDialogueNpcIndex = -1;
    private int _activeDialogueLineIndex;
    private bool _confirmHeld;
    private bool _hasSpawned;
    private TimeSpan _encounterCooldown;
    private TimeSpan _transitionCooldown;
    private TimeSpan _moveTick;
    private TimeSpan _stepTimer;

    public const string SceneName = "Overworld";
    public string Name => SceneName;
    public int PlayerSize => 20;
    public OverworldRenderState RenderState => new(
        _currentMapData.Map,
        _player.Position,
        _player.Facing,
        PlayerSize,
        BuildNpcRenderStates(),
        BuildDialogueRenderState());
    public event Action<WildEncounter>? EncounterTriggered;

    public OverworldScene(
        IReadOnlyDictionary<string, OverworldMapLoadResult> maps,
        string initialMapId,
        EncounterTables encounterTables)
    {
        _maps = maps;
        _initialMapId = initialMapId;
        _encounterTables = encounterTables;

        if (!_maps.TryGetValue(_initialMapId, out var initialMapData) || initialMapData is null)
        {
            initialMapData = _maps.Values.First();
            _initialMapId = initialMapData.MapId;
        }

        _currentMapData = initialMapData;
        _initialMapId = _currentMapData.MapId;
        _currentMapId = _currentMapData.MapId;
        LoadMapNpcs(_currentMapData);
    }

    public void Enter()
    {
        if (!_hasSpawned)
        {
            _currentMapId = _initialMapId;
            _currentMapData = _maps[_currentMapId];
            LoadMapNpcs(_currentMapData);
            _player.Position = _currentMapData.SpawnPosition;
            _hasSpawned = true;
        }

        _stepTimer = TimeSpan.Zero;
        _moveTick = TimeSpan.Zero;
        _encounterCooldown = TimeSpan.FromSeconds(1.25);
        _transitionCooldown = TimeSpan.FromMilliseconds(350);
        _confirmHeld = false;
    }

    public void Exit()
    {
    }

    public void Update(GameTickContext context)
    {
        var confirmPressed = context.Input.Confirm && !_confirmHeld;
        _confirmHeld = context.Input.Confirm;

        if (confirmPressed)
        {
            if (_activeDialogueNpcIndex >= 0)
            {
                AdvanceDialogue();
            }
            else
            {
                TryStartDialogue();
            }
        }

        if (_activeDialogueNpcIndex >= 0)
        {
            return;
        }

        if (_encounterCooldown > TimeSpan.Zero)
        {
            _encounterCooldown -= context.Elapsed;
            if (_encounterCooldown < TimeSpan.Zero)
            {
                _encounterCooldown = TimeSpan.Zero;
            }
        }

        if (_transitionCooldown > TimeSpan.Zero)
        {
            _transitionCooldown -= context.Elapsed;
            if (_transitionCooldown < TimeSpan.Zero)
            {
                _transitionCooldown = TimeSpan.Zero;
            }
        }

        var moved = false;
        _moveTick += context.Elapsed;
        if (_moveTick >= TimeSpan.FromMilliseconds(16))
        {
            moved = TryMove(context.Input, (float)context.Elapsed.TotalSeconds);
            _moveTick = TimeSpan.Zero;
        }

        if (moved)
        {
            TryApplyTransition();
        }

        if (!context.Input.HasMovement || !moved || _encounterCooldown > TimeSpan.Zero)
        {
            return;
        }

        _stepTimer += context.Elapsed;
        if (_stepTimer < TimeSpan.FromMilliseconds(120))
        {
            return;
        }

        _stepTimer = TimeSpan.Zero;
        var playerTileX = (int)MathF.Floor(_player.Position.X / _currentMapData.Map.TileSize);
        var playerTileY = (int)MathF.Floor(_player.Position.Y / _currentMapData.Map.TileSize);
        var onEncounterTile = _currentMapData.Map.IsEncounterTile(playerTileX, playerTileY);
        if (!onEncounterTile)
        {
            return;
        }

        var roll = _random.NextDouble();
        if (roll < 0.015d)
        {
            _encounterCooldown = TimeSpan.FromSeconds(2);
            var biomeKey = _currentMapData.Map.GetEncounterBiome(playerTileX, playerTileY);
            var encounter = _encounterTables.RollEncounter(biomeKey, _random);
            EncounterTriggered?.Invoke(encounter);
        }
    }

    private bool TryMove(InputSnapshot input, float elapsedSeconds)
    {
        var movement = Vector2.Zero;

        if (input.Up)
        {
            movement.Y -= 1f;
            _player.Facing = Direction.Up;
        }
        else if (input.Down)
        {
            movement.Y += 1f;
            _player.Facing = Direction.Down;
        }
        else if (input.Left)
        {
            movement.X -= 1f;
            _player.Facing = Direction.Left;
        }
        else if (input.Right)
        {
            movement.X += 1f;
            _player.Facing = Direction.Right;
        }

        if (movement == Vector2.Zero)
        {
            return false;
        }

        const float moveSpeed = 110f;
        var normalizedMovement = Vector2.Normalize(movement);
        var nextPosition = _player.Position + normalizedMovement * moveSpeed * elapsedSeconds;

        if (CanOccupy(nextPosition))
        {
            _player.Position = nextPosition;
            return true;
        }

        return false;
    }

    private bool CanOccupy(Vector2 center)
    {
        var halfSize = PlayerSize / 2f;
        var left = center.X - halfSize;
        var right = center.X + halfSize;
        var top = center.Y - halfSize;
        var bottom = center.Y + halfSize;

        var map = _currentMapData.Map;
        var minX = (int)MathF.Floor(left / map.TileSize);
        var maxX = (int)MathF.Floor(right / map.TileSize);
        var minY = (int)MathF.Floor(top / map.TileSize);
        var maxY = (int)MathF.Floor(bottom / map.TileSize);

        for (var y = minY; y <= maxY; y++)
        {
            for (var x = minX; x <= maxX; x++)
            {
                if (map.IsBlocked(x, y))
                {
                    return false;
                }
            }
        }

        return true;
    }

    public SaveGameData CreateSaveData()
    {
        return new SaveGameData(
            MapId: _currentMapId,
            PlayerX: _player.Position.X,
            PlayerY: _player.Position.Y,
            Facing: _player.Facing);
    }

    public bool TryApplySaveData(SaveGameData saveData)
    {
        if (!_maps.TryGetValue(saveData.MapId, out var mapData))
        {
            return false;
        }

        var loadedPosition = new Vector2(saveData.PlayerX, saveData.PlayerY);
        if (!CanOccupyInMap(mapData.Map, loadedPosition))
        {
            loadedPosition = mapData.SpawnPosition;
        }

        _currentMapData = mapData;
        _currentMapId = mapData.MapId;
        LoadMapNpcs(_currentMapData);
        _player.Position = loadedPosition;
        _player.Facing = saveData.Facing;
        _hasSpawned = true;
        _encounterCooldown = TimeSpan.FromSeconds(0.5);
        _transitionCooldown = TimeSpan.FromMilliseconds(350);
        _stepTimer = TimeSpan.Zero;
        _moveTick = TimeSpan.Zero;
        return true;
    }

    private void TryApplyTransition()
    {
        if (_transitionCooldown > TimeSpan.Zero)
        {
            return;
        }

        var map = _currentMapData.Map;
        var tileX = (int)MathF.Floor(_player.Position.X / map.TileSize);
        var tileY = (int)MathF.Floor(_player.Position.Y / map.TileSize);

        for (var i = 0; i < _currentMapData.Transitions.Count; i++)
        {
            var transition = _currentMapData.Transitions[i];
            var inside = tileX >= transition.X
                && tileX < transition.X + transition.Width
                && tileY >= transition.Y
                && tileY < transition.Y + transition.Height;
            if (!inside)
            {
                continue;
            }

            if (!_maps.TryGetValue(transition.TargetMapId, out var destination))
            {
                continue;
            }

            var targetPosition = transition.TargetPosition;
            if (!CanOccupyInMap(destination.Map, targetPosition))
            {
                targetPosition = destination.SpawnPosition;
            }

            _currentMapData = destination;
            _currentMapId = destination.MapId;
            LoadMapNpcs(_currentMapData);
            _player.Position = targetPosition;
            _transitionCooldown = TimeSpan.FromMilliseconds(450);
            _encounterCooldown = TimeSpan.FromMilliseconds(700);
            _stepTimer = TimeSpan.Zero;
            return;
        }
    }

    private bool CanOccupyInMap(OverworldMap map, Vector2 center)
    {
        var halfSize = PlayerSize / 2f;
        var left = center.X - halfSize;
        var right = center.X + halfSize;
        var top = center.Y - halfSize;
        var bottom = center.Y + halfSize;

        var minX = (int)MathF.Floor(left / map.TileSize);
        var maxX = (int)MathF.Floor(right / map.TileSize);
        var minY = (int)MathF.Floor(top / map.TileSize);
        var maxY = (int)MathF.Floor(bottom / map.TileSize);

        for (var y = minY; y <= maxY; y++)
        {
            for (var x = minX; x <= maxX; x++)
            {
                if (map.IsBlocked(x, y))
                {
                    return false;
                }
            }
        }

        return true;
    }

    private IReadOnlyList<OverworldNpcRenderState> BuildNpcRenderStates()
    {
        var map = _currentMapData.Map;
        var states = new List<OverworldNpcRenderState>(_activeNpcs.Count);
        for (var index = 0; index < _activeNpcs.Count; index++)
        {
            var npc = _activeNpcs[index];
            var npcPos = new Vector2((npc.X + 0.5f) * map.TileSize, (npc.Y + 0.5f) * map.TileSize);
            states.Add(new OverworldNpcRenderState(
                Name: npc.Name,
                Position: npcPos,
                Size: 20,
                IsTalking: index == _activeDialogueNpcIndex));
        }

        return states;
    }

    private OverworldDialogueRenderState? BuildDialogueRenderState()
    {
        if (_activeDialogueNpcIndex < 0 || _activeDialogueNpcIndex >= _activeNpcs.Count)
        {
            return null;
        }

        var npc = _activeNpcs[_activeDialogueNpcIndex];
        if (_activeDialogueLineIndex < 0 || _activeDialogueLineIndex >= npc.Dialogue.Count)
        {
            return null;
        }

        return new OverworldDialogueRenderState(npc.Name, npc.Dialogue[_activeDialogueLineIndex]);
    }

    private void LoadMapNpcs(OverworldMapLoadResult mapData)
    {
        _activeNpcs = mapData.Npcs
            .Select(npc => new RuntimeNpc
            {
                Name = npc.Name,
                X = npc.X,
                Y = npc.Y,
                Dialogue = npc.Dialogue,
            })
            .ToList();
        _activeDialogueNpcIndex = -1;
        _activeDialogueLineIndex = 0;
    }

    private void TryStartDialogue()
    {
        var map = _currentMapData.Map;
        var playerTileX = (int)MathF.Floor(_player.Position.X / map.TileSize);
        var playerTileY = (int)MathF.Floor(_player.Position.Y / map.TileSize);

        var targetTile = _player.Facing switch
        {
            Direction.Up => (x: playerTileX, y: playerTileY - 1),
            Direction.Down => (x: playerTileX, y: playerTileY + 1),
            Direction.Left => (x: playerTileX - 1, y: playerTileY),
            Direction.Right => (x: playerTileX + 1, y: playerTileY),
            _ => (x: playerTileX, y: playerTileY),
        };

        for (var i = 0; i < _activeNpcs.Count; i++)
        {
            var npc = _activeNpcs[i];
            if (npc.X != targetTile.x || npc.Y != targetTile.y)
            {
                continue;
            }

            _activeDialogueNpcIndex = i;
            _activeDialogueLineIndex = 0;
            _encounterCooldown = TimeSpan.FromMilliseconds(650);
            _stepTimer = TimeSpan.Zero;
            return;
        }
    }

    private void AdvanceDialogue()
    {
        if (_activeDialogueNpcIndex < 0 || _activeDialogueNpcIndex >= _activeNpcs.Count)
        {
            _activeDialogueNpcIndex = -1;
            _activeDialogueLineIndex = 0;
            return;
        }

        var npc = _activeNpcs[_activeDialogueNpcIndex];
        if (_activeDialogueLineIndex < npc.Dialogue.Count - 1)
        {
            _activeDialogueLineIndex++;
            return;
        }

        _activeDialogueNpcIndex = -1;
        _activeDialogueLineIndex = 0;
        _encounterCooldown = TimeSpan.FromMilliseconds(500);
        _transitionCooldown = TimeSpan.FromMilliseconds(350);
    }
}