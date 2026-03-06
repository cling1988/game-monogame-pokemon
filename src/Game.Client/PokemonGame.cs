using System.IO;
using System.Text.Json;
using Game.Core.Data;
using Game.Core.Gameplay;
using Game.Client.Rendering;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace Game.Client;

public sealed class PokemonGame : Microsoft.Xna.Framework.Game
{
    private readonly GraphicsDeviceManager _graphics;
    private readonly GameSession _session;
    private SpriteBatch? _spriteBatch;
    private SpriteBindings? _spriteBindings;
    private Texture2D? _uiPixel;
    private bool _saveKeyHeld;
    private bool _loadKeyHeld;

    public PokemonGame()
    {
        _graphics = new GraphicsDeviceManager(this);
        Content.RootDirectory = "Content";
        IsMouseVisible = true;
        _session = CreateSession();

        _graphics.PreferredBackBufferWidth = 960;
        _graphics.PreferredBackBufferHeight = 540;
    }

    private static GameSession CreateSession()
    {
        var contentRootPath = Path.Combine(AppContext.BaseDirectory, "Content");
        var mapsFolder = Path.Combine(contentRootPath, "Data", "maps");
        var encounterPath = Path.Combine(AppContext.BaseDirectory, "Content", "Data", "encounters", "starter-town-encounters.json");
        var speciesPath = Path.Combine(AppContext.BaseDirectory, "Content", "Data", "species", "species.json");

        EncounterTables encounterTables;
        try
        {
            if (File.Exists(encounterPath))
            {
                var encounterJson = File.ReadAllText(encounterPath);
                encounterTables = EncounterTablesLoader.LoadFromJson(encounterJson);
            }
            else
            {
                encounterTables = EncounterTables.CreateDefault();
            }
        }
        catch
        {
            encounterTables = EncounterTables.CreateDefault();
        }

        SpeciesCatalog speciesCatalog;
        try
        {
            if (File.Exists(speciesPath))
            {
                var speciesJson = File.ReadAllText(speciesPath);
                speciesCatalog = SpeciesCatalogLoader.LoadFromJson(speciesJson);
            }
            else
            {
                speciesCatalog = SpeciesCatalog.CreateDefault();
            }
        }
        catch
        {
            speciesCatalog = SpeciesCatalog.CreateDefault();
        }

        var mapSet = new Dictionary<string, OverworldMapLoadResult>(StringComparer.OrdinalIgnoreCase);
        try
        {
            if (Directory.Exists(mapsFolder))
            {
                var files = Directory.GetFiles(mapsFolder, "*.json", SearchOption.TopDirectoryOnly);
                foreach (var file in files)
                {
                    var mapJson = File.ReadAllText(file);
                    var loadedMap = OverworldMapLoader.LoadFromJson(mapJson);
                    mapSet[loadedMap.MapId] = loadedMap;
                }
            }
        }
        catch
        {
            mapSet.Clear();
        }

        if (mapSet.Count > 0)
        {
            var initialMapId = mapSet.ContainsKey("starter-town")
                ? "starter-town"
                : mapSet.Keys.First();
            return new GameSession(mapSet, initialMapId, encounterTables, speciesCatalog);
        }

        try
        {
            return new GameSession(encounterTables: encounterTables, speciesCatalog: speciesCatalog);
        }
        catch
        {
        }

        return new GameSession();
    }

    protected override void Initialize()
    {
        _session.Initialize();
        base.Initialize();
    }

    protected override void LoadContent()
    {
        _spriteBatch = new SpriteBatch(GraphicsDevice);
        var contentRootPath = Path.Combine(AppContext.BaseDirectory, "Content");
        _spriteBindings = SpriteBindingsLoader.Load(GraphicsDevice, contentRootPath);
        _uiPixel = new Texture2D(GraphicsDevice, 1, 1);
        _uiPixel.SetData([Color.White]);
    }

    protected override void Update(GameTime gameTime)
    {
        var keyboard = Keyboard.GetState();
        var savePressed = keyboard.IsKeyDown(Keys.F5) && !_saveKeyHeld;
        var loadPressed = keyboard.IsKeyDown(Keys.F9) && !_loadKeyHeld;
        _saveKeyHeld = keyboard.IsKeyDown(Keys.F5);
        _loadKeyHeld = keyboard.IsKeyDown(Keys.F9);

        if (savePressed)
        {
            TrySaveGame();
        }

        if (loadPressed)
        {
            TryLoadGame();
        }

        if (keyboard.IsKeyDown(Keys.Escape))
        {
            Exit();
            return;
        }

        var input = new InputSnapshot(
            Up: keyboard.IsKeyDown(Keys.Up) || keyboard.IsKeyDown(Keys.W),
            Down: keyboard.IsKeyDown(Keys.Down) || keyboard.IsKeyDown(Keys.S),
            Left: keyboard.IsKeyDown(Keys.Left) || keyboard.IsKeyDown(Keys.A),
            Right: keyboard.IsKeyDown(Keys.Right) || keyboard.IsKeyDown(Keys.D),
            Confirm: keyboard.IsKeyDown(Keys.Enter) || keyboard.IsKeyDown(Keys.Space) || keyboard.IsKeyDown(Keys.Z),
            Cancel: keyboard.IsKeyDown(Keys.Back) || keyboard.IsKeyDown(Keys.X));

        _session.Update(gameTime.ElapsedGameTime, input);
        base.Update(gameTime);
    }

    protected override void Draw(GameTime gameTime)
    {
        if (_spriteBatch is null)
        {
            return;
        }

        var clearColor = _session.CurrentSceneName == "Battle"
            ? new Color(26, 26, 56)
            : new Color(104, 180, 96);

        GraphicsDevice.Clear(clearColor);

        if (_session.CurrentSceneName == "Overworld" && _session.OverworldRenderState is { } state)
        {
            DrawOverworld(state);
        }
        else if (_session.CurrentSceneName == "Battle" && _session.BattleRenderState is { } battleState)
        {
            DrawBattle(battleState);
        }

        base.Draw(gameTime);
    }

    private void DrawOverworld(Game.Core.Scenes.OverworldRenderState state)
    {
        if (_spriteBatch is null || _spriteBindings is null || _uiPixel is null)
        {
            return;
        }

        var viewport = GraphicsDevice.Viewport;
        var camera = state.PlayerPosition - new System.Numerics.Vector2(viewport.Width / 2f, viewport.Height / 2f);

        _spriteBatch.Begin(samplerState: SamplerState.PointClamp);

        for (var y = 0; y < state.Map.Height; y++)
        {
            for (var x = 0; x < state.Map.Width; x++)
            {
                var tileId = state.Map.GetTileId(x, y);
                if (!_spriteBindings.TileRegions.TryGetValue(tileId, out var tileRegion))
                {
                    tileRegion = _spriteBindings.TileRegions[0];
                }

                var worldPosition = new Vector2(x * state.Map.TileSize, y * state.Map.TileSize);
                var screenPosition = worldPosition - ToXna(camera);

                _spriteBatch.Draw(
                    _spriteBindings.TileTexture,
                    new Rectangle((int)screenPosition.X, (int)screenPosition.Y, state.Map.TileSize, state.Map.TileSize),
                    tileRegion,
                    Color.White);
            }
        }

        var playerPosition = ToXna(state.PlayerPosition - camera);
        var half = state.PlayerSize / 2;
        var playerRect = new Rectangle(
            (int)playerPosition.X - half,
            (int)playerPosition.Y - half,
            state.PlayerSize,
            state.PlayerSize);

        if (!_spriteBindings.PlayerRegions.TryGetValue(state.PlayerFacing, out var playerRegion))
        {
            playerRegion = _spriteBindings.PlayerRegions[Direction.Down];
        }

        _spriteBatch.Draw(_spriteBindings.PlayerTexture, playerRect, playerRegion, Color.White);

        for (var i = 0; i < state.Npcs.Count; i++)
        {
            var npc = state.Npcs[i];
            var npcScreenPosition = ToXna(npc.Position - camera);
            var npcHalf = npc.Size / 2;
            var npcRect = new Rectangle(
                (int)npcScreenPosition.X - npcHalf,
                (int)npcScreenPosition.Y - npcHalf,
                npc.Size,
                npc.Size);
            var npcColor = npc.IsTalking ? new Color(255, 214, 140) : new Color(200, 96, 126);
            _spriteBatch.Draw(_uiPixel, npcRect, npcColor);
        }

        if (state.Dialogue is { } dialogue)
        {
            var box = new Rectangle(24, viewport.Height - 170, viewport.Width - 48, 146);
            DrawPanel(box, new Color(16, 26, 54, 240), new Color(226, 234, 255));
            PixelTextRenderer.DrawText(_spriteBatch, _uiPixel, dialogue.Speaker, new Vector2(box.X + 18, box.Y + 18), new Color(255, 225, 130), 2);
            PixelTextRenderer.DrawText(_spriteBatch, _uiPixel, dialogue.Text, new Vector2(box.X + 18, box.Y + 58), Color.White, 2);
        }

        _spriteBatch.End();
    }

    private static Vector2 ToXna(System.Numerics.Vector2 value) => new(value.X, value.Y);

    private void DrawBattle(Game.Core.Scenes.BattleRenderState state)
    {
        if (_spriteBatch is null || _uiPixel is null)
        {
            return;
        }

        var viewport = GraphicsDevice.Viewport;
        _spriteBatch.Begin(samplerState: SamplerState.PointClamp);

        DrawPanel(new Rectangle(36, 34, 320, 110), new Color(16, 24, 46), new Color(120, 140, 172));
        DrawPanel(new Rectangle(viewport.Width - 356, viewport.Height - 184, 320, 110), new Color(16, 24, 46), new Color(120, 140, 172));

        DrawHpBar(new Rectangle(54, 86, 260, 16), state.EnemyHp, state.EnemyMaxHp, new Color(102, 216, 96));
        DrawHpBar(new Rectangle(viewport.Width - 338, viewport.Height - 132, 260, 16), state.PlayerHp, state.PlayerMaxHp, new Color(86, 192, 255));

        PixelTextRenderer.DrawText(_spriteBatch, _uiPixel, state.EnemySpecies, new Vector2(54, 48), Color.White, 2);
        PixelTextRenderer.DrawText(_spriteBatch, _uiPixel, $"L{state.EnemyLevel}", new Vector2(250, 48), new Color(255, 225, 138), 2);
        PixelTextRenderer.DrawText(_spriteBatch, _uiPixel, state.PlayerSpecies, new Vector2(viewport.Width - 338, viewport.Height - 168), Color.White, 2);
        PixelTextRenderer.DrawText(_spriteBatch, _uiPixel, $"L{state.PlayerLevel}", new Vector2(viewport.Width - 130, viewport.Height - 168), new Color(255, 225, 138), 2);
        PixelTextRenderer.DrawText(_spriteBatch, _uiPixel, $"HP {state.PlayerHp}/{state.PlayerMaxHp}", new Vector2(viewport.Width - 338, viewport.Height - 108), new Color(220, 240, 255), 2);
        PixelTextRenderer.DrawText(_spriteBatch, _uiPixel, $"HP {state.EnemyHp}/{state.EnemyMaxHp}", new Vector2(54, 110), new Color(220, 240, 255), 2);

        var commandArea = new Rectangle(24, viewport.Height - 220, viewport.Width - 48, 196);
        DrawPanel(commandArea, new Color(20, 32, 62), new Color(180, 194, 222));

        if (state.UiMode == Game.Core.Scenes.BattleUiMode.ActionMenu)
        {
            DrawActionOption(new Rectangle(commandArea.X + 32, commandArea.Y + 36, 180, 60), state.ActionSelection == 0);
            DrawActionOption(new Rectangle(commandArea.X + 232, commandArea.Y + 36, 180, 60), state.ActionSelection == 1);
            PixelTextRenderer.DrawText(_spriteBatch, _uiPixel, "FIGHT", new Vector2(commandArea.X + 84, commandArea.Y + 57), new Color(10, 18, 34), 2);
            PixelTextRenderer.DrawText(_spriteBatch, _uiPixel, "RUN", new Vector2(commandArea.X + 296, commandArea.Y + 57), new Color(10, 18, 34), 2);
        }
        else if (state.UiMode == Game.Core.Scenes.BattleUiMode.MoveMenu)
        {
            for (var i = 0; i < state.Moves.Count; i++)
            {
                var row = i / 2;
                var col = i % 2;
                var rect = new Rectangle(
                    commandArea.X + 32 + col * 210,
                    commandArea.Y + 30 + row * 72,
                    190,
                    58);
                DrawMoveOption(rect, i, state.MoveSelection == i);

                var move = state.Moves[i];
                PixelTextRenderer.DrawText(_spriteBatch, _uiPixel, move.Name, new Vector2(rect.X + 10, rect.Y + 10), new Color(20, 26, 44), 2);
                PixelTextRenderer.DrawText(_spriteBatch, _uiPixel, move.Type, new Vector2(rect.X + 10, rect.Y + 30), new Color(28, 36, 58), 1);
                PixelTextRenderer.DrawText(_spriteBatch, _uiPixel, $"PP {move.CurrentPp}/{move.MaxPp}", new Vector2(rect.X + 92, rect.Y + 30), new Color(28, 36, 58), 1);
            }

            if (state.MoveSelection >= 0 && state.MoveSelection < state.Moves.Count)
            {
                var selectedMove = state.Moves[state.MoveSelection];
                PixelTextRenderer.DrawText(_spriteBatch, _uiPixel, $"PWR {selectedMove.Power}", new Vector2(commandArea.Right - 176, commandArea.Y + 148), new Color(228, 236, 255), 2);
            }
        }
        else
        {
            DrawMessagePulse(new Rectangle(commandArea.X + 32, commandArea.Y + 42, commandArea.Width - 64, 98), state.Message);
            PixelTextRenderer.DrawText(_spriteBatch, _uiPixel, state.Message, new Vector2(commandArea.X + 48, commandArea.Y + 86), Color.White, 2);
        }

        _spriteBatch.End();
    }

    private void DrawPanel(Rectangle rect, Color fill, Color border)
    {
        if (_spriteBatch is null || _uiPixel is null)
        {
            return;
        }

        _spriteBatch.Draw(_uiPixel, rect, fill);
        _spriteBatch.Draw(_uiPixel, new Rectangle(rect.X, rect.Y, rect.Width, 3), border);
        _spriteBatch.Draw(_uiPixel, new Rectangle(rect.X, rect.Bottom - 3, rect.Width, 3), border);
        _spriteBatch.Draw(_uiPixel, new Rectangle(rect.X, rect.Y, 3, rect.Height), border);
        _spriteBatch.Draw(_uiPixel, new Rectangle(rect.Right - 3, rect.Y, 3, rect.Height), border);
    }

    private void DrawHpBar(Rectangle area, int current, int max, Color fill)
    {
        if (_spriteBatch is null || _uiPixel is null)
        {
            return;
        }

        var ratio = max <= 0 ? 0f : Math.Clamp((float)current / max, 0f, 1f);
        _spriteBatch.Draw(_uiPixel, area, new Color(34, 42, 62));
        _spriteBatch.Draw(_uiPixel, new Rectangle(area.X, area.Y, (int)(area.Width * ratio), area.Height), fill);
        _spriteBatch.Draw(_uiPixel, new Rectangle(area.X, area.Y, area.Width, 2), Color.Black);
        _spriteBatch.Draw(_uiPixel, new Rectangle(area.X, area.Bottom - 2, area.Width, 2), Color.Black);
        _spriteBatch.Draw(_uiPixel, new Rectangle(area.X, area.Y, 2, area.Height), Color.Black);
        _spriteBatch.Draw(_uiPixel, new Rectangle(area.Right - 2, area.Y, 2, area.Height), Color.Black);
    }

    private void DrawActionOption(Rectangle rect, bool selected)
    {
        var fill = selected ? new Color(255, 210, 98) : new Color(118, 144, 196);
        var border = selected ? new Color(255, 238, 176) : new Color(74, 96, 146);
        DrawPanel(rect, fill, border);
    }

    private void DrawMoveOption(Rectangle rect, int index, bool selected)
    {
        var colors = new[]
        {
            new Color(226, 118, 118),
            new Color(124, 176, 255),
            new Color(138, 220, 152),
            new Color(230, 188, 108),
        };
        var fill = selected ? Color.Lerp(colors[index], Color.White, 0.25f) : colors[index];
        var border = selected ? new Color(250, 250, 222) : new Color(62, 72, 94);
        DrawPanel(rect, fill, border);
    }

    private void DrawMessagePulse(Rectangle rect, string message)
    {
        var pulse = (float)((Math.Sin(message.Length + DateTime.UtcNow.Millisecond / 140.0) + 1.0) * 0.5);
        var fill = Color.Lerp(new Color(82, 98, 162), new Color(124, 140, 220), pulse);
        DrawPanel(rect, fill, new Color(228, 236, 255));
    }

    private void TrySaveGame()
    {
        try
        {
            var saveData = _session.CreateSaveData();
            if (saveData is null)
            {
                return;
            }

            var savePath = GetSavePath();
            var directory = Path.GetDirectoryName(savePath);
            if (!string.IsNullOrWhiteSpace(directory))
            {
                Directory.CreateDirectory(directory);
            }

            var json = JsonSerializer.Serialize(saveData, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(savePath, json);
        }
        catch
        {
        }
    }

    private void TryLoadGame()
    {
        try
        {
            var savePath = GetSavePath();
            if (!File.Exists(savePath))
            {
                return;
            }

            var json = File.ReadAllText(savePath);
            var saveData = JsonSerializer.Deserialize<SaveGameData>(json, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true,
            });

            if (saveData is null)
            {
                return;
            }

            _session.TryApplySaveData(saveData);
        }
        catch
        {
        }
    }

    private static string GetSavePath()
    {
        var appData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
        return Path.Combine(appData, "game-monogame-pokemon", "savegame.json");
    }
}