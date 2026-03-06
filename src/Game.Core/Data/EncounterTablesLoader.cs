using System.Text.Json;
using Game.Core.Gameplay;

namespace Game.Core.Data;

public static class EncounterTablesLoader
{
    public static EncounterTables LoadFromJson(string json)
    {
        var asset = JsonSerializer.Deserialize<EncounterTablesAsset>(json, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true,
        });

        if (asset is null)
        {
            throw new InvalidOperationException("Could not deserialize encounter tables json.");
        }

        if (asset.Biomes.Count == 0)
        {
            throw new InvalidOperationException("Encounter table must define at least one biome.");
        }

        var dictionary = new Dictionary<string, IReadOnlyList<EncounterTables.EncounterEntry>>(StringComparer.OrdinalIgnoreCase);
        foreach (var biome in asset.Biomes)
        {
            if (string.IsNullOrWhiteSpace(biome.Key))
            {
                continue;
            }

            var entries = new List<EncounterTables.EncounterEntry>();
            foreach (var entry in biome.Entries)
            {
                if (string.IsNullOrWhiteSpace(entry.Species))
                {
                    continue;
                }

                var minLevel = Math.Max(1, entry.MinLevel);
                var maxLevel = Math.Max(minLevel, entry.MaxLevel);
                entries.Add(new EncounterTables.EncounterEntry(
                    entry.Species,
                    Math.Max(1, entry.Weight),
                    minLevel,
                    maxLevel));
            }

            if (entries.Count > 0)
            {
                dictionary[biome.Key] = entries;
            }
        }

        if (!dictionary.ContainsKey("default"))
        {
            dictionary["default"] =
            [
                new EncounterTables.EncounterEntry("Rattata", 100, 2, 3),
            ];
        }

        return new EncounterTables(dictionary);
    }
}