# game-monogame-pokemon

Pokemon FireRed-style clone built with MonoGame.

## Current status

- Base solution scaffolded (`Game.Client` + `Game.Core`)
- Core scene system implemented (overworld and battle loop)
- Overworld tilemap placeholder rendering implemented
- Player movement and collision against blocked tiles implemented
- Camera follow centered on player implemented
- Data-driven map loading from JSON implemented
- Tile IDs now bind to texture source rectangles via JSON
- Player facing now binds to directional sprite frames via JSON
- Runtime sprite loading supports PNG assets with fallback textures
- Basic battle UI with action/move selection implemented
- Turn resolution implemented (damage exchange, run, and battle exit)
- Biome-specific encounter tables with weighted species rates implemented
- Encounter selection now carries species/level data into battle scene state
- Save/load implemented (map, position, facing)
- Map transition points implemented via map JSON definitions
- Battle text labels implemented (species, level, hp, action prompts)
- Move metadata implemented and shown in battle (type, power, pp)
- Species data integration implemented for battle stats and movesets
- NPC interactions and dialogue boxes implemented

## Run

1. Install .NET SDK 9 and MonoGame prerequisites for DesktopGL.
2. Restore and build:
   - `dotnet restore`
   - `dotnet build`
3. Run:
   - `dotnet run --project src/Game.Client/Game.Client.csproj`

## Controls

- Move: `Arrow keys` or `WASD`
- Interact / advance dialogue: `Enter` / `Space` / `Z`
- Battle navigate: `Arrow keys` or `WASD`
- Battle confirm: `Enter` / `Space` / `Z`
- Battle cancel: `Backspace` / `X`
- Save game: `F5`
- Load game: `F9`
- Exit: `Esc`

## Next milestones

1. Add inventory and item use flow.
2. Add trainer battles with encounter scripts.
3. Add quest/event flags and conditional map changes.
4. Add NPC movement patterns and facing states.

## Assets

- Placeholders can be added under `src/Game.Client/Content`.
- Map data sources: `src/Game.Client/Content/Data/maps/starter-town.json` and `src/Game.Client/Content/Data/maps/meadow-gate.json`.
- NPCs are configured per-map in each map JSON under `npcs`.
- Encounter tables: `src/Game.Client/Content/Data/encounters/starter-town-encounters.json`.
- Species catalog: `src/Game.Client/Content/Data/species/species.json`.
- Tile bindings: `src/Game.Client/Content/Data/graphics/tile-bindings.json`.
- Player bindings: `src/Game.Client/Content/Data/graphics/player-bindings.json`.
- Optional sprite PNGs: `src/Game.Client/Content/Textures/tiles/overworld_tiles.png` and `src/Game.Client/Content/Textures/characters/player_overworld.png`.

## Save file

- Save file location: `%LocalAppData%/game-monogame-pokemon/savegame.json`.