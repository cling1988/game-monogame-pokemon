# Setup

## Prerequisites

- Windows
- .NET SDK 9.x
- OpenGL-capable graphics driver

## Build and run

1. `dotnet restore`
2. `dotnet build`
3. `dotnet run --project src/Game.Client/Game.Client.csproj`

## Controls

- Move: Arrow keys or WASD
- Interact / advance dialogue: Enter / Space / Z
- Battle navigate: Arrow keys or WASD
- Battle confirm: Enter / Space / Z
- Battle cancel: Backspace / X
- Save game: F5
- Load game: F9
- Exit: Esc

## Notes

- Milestone 10 is complete: NPC interactions and dialogue boxes are in place.
- NPCs are configured in each map file under the `npcs` section.
- Milestone 9 is complete: species data now drives battle HP and movesets.
- Species catalog file is `Content/Data/species/species.json`.
- Milestone 8 is complete: battle text labels and move metadata display are in place.
- Milestone 7 is complete: save/load and map transition points are in place.
- Save file is written to `%LocalAppData%/game-monogame-pokemon/savegame.json`.
- Map transitions are defined in each map JSON under `transitions`.
- Current map files: `Content/Data/maps/starter-town.json` and `Content/Data/maps/meadow-gate.json`.
- Milestone 6 is complete: biome-specific encounter tables with weighted rates are in place.
- Encounter data file is `Content/Data/encounters/starter-town-encounters.json`.
- Encounter biome is defined by map tile type in `Content/Data/maps/starter-town.json`.
- Milestone 5 is complete: basic battle UI and turn resolution are in place.
- Milestone 4 is complete: tile/player rendering binds to sprite regions from JSON.
- Graphics binding files are `Content/Data/graphics/tile-bindings.json` and `Content/Data/graphics/player-bindings.json`.
- If map JSON is missing or invalid, the game falls back to the built-in starter map.
- If texture PNG files are missing or invalid, the game falls back to generated placeholder textures.
- Content files under `src/Game.Client/Content` are copied to build output automatically.