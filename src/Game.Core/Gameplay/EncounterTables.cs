namespace Game.Core.Gameplay;

public sealed class EncounterTables
{
    private readonly IReadOnlyDictionary<string, IReadOnlyList<EncounterEntry>> _entriesByBiome;

    public EncounterTables(IReadOnlyDictionary<string, IReadOnlyList<EncounterEntry>> entriesByBiome)
    {
        _entriesByBiome = entriesByBiome;
    }

    public static EncounterTables CreateDefault()
    {
        var entries = new Dictionary<string, IReadOnlyList<EncounterEntry>>(StringComparer.OrdinalIgnoreCase)
        {
            ["starter_grass"] =
            [
                new EncounterEntry("Pidgey", 50, 2, 4),
                new EncounterEntry("Rattata", 35, 2, 4),
                new EncounterEntry("Caterpie", 15, 3, 5),
            ],
            ["default"] =
            [
                new EncounterEntry("Rattata", 100, 2, 3),
            ],
        };

        return new EncounterTables(entries);
    }

    public WildEncounter RollEncounter(string biomeKey, Random random)
    {
        var resolvedBiome = biomeKey;
        if (!_entriesByBiome.TryGetValue(biomeKey, out var entries) || entries.Count == 0)
        {
            resolvedBiome = "default";
            entries = _entriesByBiome.TryGetValue("default", out var fallback)
                ? fallback
                : [new EncounterEntry("Rattata", 1, 2, 3)];
        }

        var totalWeight = 0;
        for (var i = 0; i < entries.Count; i++)
        {
            totalWeight += Math.Max(1, entries[i].Weight);
        }

        var roll = random.Next(0, Math.Max(1, totalWeight));
        var cumulative = 0;
        for (var i = 0; i < entries.Count; i++)
        {
            var weight = Math.Max(1, entries[i].Weight);
            cumulative += weight;
            if (roll < cumulative)
            {
                var minLevel = Math.Max(1, entries[i].MinLevel);
                var maxLevel = Math.Max(minLevel, entries[i].MaxLevel);
                var level = random.Next(minLevel, maxLevel + 1);
                return new WildEncounter(entries[i].Species, level, resolvedBiome);
            }
        }

        return new WildEncounter(entries[0].Species, Math.Max(1, entries[0].MinLevel), resolvedBiome);
    }

    public sealed record EncounterEntry(string Species, int Weight, int MinLevel, int MaxLevel);
}