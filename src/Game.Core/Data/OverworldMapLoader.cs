using System.Numerics;
using System.Text.Json;
using Game.Core.World;

namespace Game.Core.Data;

public static class OverworldMapLoader
{
    public static OverworldMapLoadResult LoadFromJson(string json)
    {
        var asset = JsonSerializer.Deserialize<OverworldMapAsset>(json, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true,
        });

        if (asset is null)
        {
            throw new InvalidOperationException("Could not deserialize overworld map json.");
        }

        Validate(asset);

        var behaviorById = asset.TileTypes.ToDictionary(t => t.Id, t => t);
        var map = new OverworldMap(asset.Width, asset.Height, asset.TileSize);

        for (var y = 0; y < asset.Height; y++)
        {
            for (var x = 0; x < asset.Width; x++)
            {
                var tileId = asset.Tiles[y][x];
                if (!behaviorById.TryGetValue(tileId, out var tileType))
                {
                    throw new InvalidOperationException($"Tile id '{tileId}' is missing in tile type definitions.");
                }

                map.SetTile(x, y, tileId, tileType.Blocked, tileType.Encounter, tileType.Biome);
            }
        }

        var transitions = asset.Transitions
            .Where(t => !string.IsNullOrWhiteSpace(t.TargetMapId))
            .Select(t => new MapTransitionPoint(
                X: t.X,
                Y: t.Y,
                Width: Math.Max(1, t.Width),
                Height: Math.Max(1, t.Height),
                TargetMapId: t.TargetMapId,
                TargetPosition: new Vector2(t.TargetX, t.TargetY)))
            .ToArray();

        var npcs = asset.Npcs
            .Where(npc => !string.IsNullOrWhiteSpace(npc.Name))
            .Select(npc => new MapNpcDefinition(
                Id: npc.Id,
                Name: npc.Name,
                X: npc.X,
                Y: npc.Y,
                Dialogue: npc.Dialogue.Count > 0
                    ? npc.Dialogue.Where(line => !string.IsNullOrWhiteSpace(line)).ToArray()
                    : ["..."]))
            .ToArray();

        return new OverworldMapLoadResult(
            asset.Id,
            map,
            new Vector2(asset.SpawnX, asset.SpawnY),
            transitions,
            npcs);
    }

    private static void Validate(OverworldMapAsset asset)
    {
        if (asset.Width <= 0 || asset.Height <= 0 || asset.TileSize <= 0)
        {
            throw new InvalidOperationException("Map width/height/tileSize must be greater than zero.");
        }

        if (asset.TileTypes.Count == 0)
        {
            throw new InvalidOperationException("Map must include at least one tile type definition.");
        }

        if (asset.Tiles.Count != asset.Height)
        {
            throw new InvalidOperationException("Tile row count does not match map height.");
        }

        for (var y = 0; y < asset.Tiles.Count; y++)
        {
            if (asset.Tiles[y].Count != asset.Width)
            {
                throw new InvalidOperationException($"Tile row {y} width does not match map width.");
            }
        }
    }
}