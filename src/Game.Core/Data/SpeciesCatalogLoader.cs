using System.Text.Json;
using Game.Core.Gameplay;

namespace Game.Core.Data;

public static class SpeciesCatalogLoader
{
    public static SpeciesCatalog LoadFromJson(string json)
    {
        var asset = JsonSerializer.Deserialize<SpeciesCatalogAsset>(json, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true,
        });

        if (asset is null)
        {
            throw new InvalidOperationException("Could not deserialize species catalog json.");
        }

        var definitions = new Dictionary<string, SpeciesCatalog.SpeciesDefinition>(StringComparer.OrdinalIgnoreCase);
        foreach (var species in asset.Species)
        {
            if (string.IsNullOrWhiteSpace(species.Name))
            {
                continue;
            }

            var moves = species.Moves
                .Where(move => !string.IsNullOrWhiteSpace(move.Name))
                .Select(move => new SpeciesCatalog.SpeciesMoveDefinition(
                    move.Name,
                    string.IsNullOrWhiteSpace(move.Type) ? "NORMAL" : move.Type,
                    Math.Max(5, move.Power),
                    Math.Max(1, move.MaxPp),
                    Math.Max(1, move.MinLevel)))
                .ToArray();

            definitions[species.Name] = new SpeciesCatalog.SpeciesDefinition(
                species.Name,
                Math.Max(10, species.BaseHp),
                moves);
        }

        if (definitions.Count == 0)
        {
            return SpeciesCatalog.CreateDefault();
        }

        return new SpeciesCatalog(definitions);
    }
}