namespace Game.Core.Gameplay;

public sealed class SpeciesCatalog
{
    private readonly IReadOnlyDictionary<string, SpeciesDefinition> _definitions;

    public SpeciesCatalog(IReadOnlyDictionary<string, SpeciesDefinition> definitions)
    {
        _definitions = definitions;
    }

    public static SpeciesCatalog CreateDefault()
    {
        var definitions = new Dictionary<string, SpeciesDefinition>(StringComparer.OrdinalIgnoreCase)
        {
            ["Bulbasaur"] = new SpeciesDefinition("Bulbasaur", 45,
            [
                new SpeciesMoveDefinition("TACKLE", "NORMAL", 40, 35, 1),
                new SpeciesMoveDefinition("VINE WHIP", "GRASS", 45, 25, 5),
                new SpeciesMoveDefinition("LEECH SEED", "GRASS", 20, 10, 7),
                new SpeciesMoveDefinition("RAZOR LEAF", "GRASS", 55, 25, 10),
            ]),
            ["Pidgey"] = new SpeciesDefinition("Pidgey", 40,
            [
                new SpeciesMoveDefinition("TACKLE", "NORMAL", 40, 35, 1),
                new SpeciesMoveDefinition("GUST", "FLYING", 40, 35, 3),
                new SpeciesMoveDefinition("QUICK ATK", "NORMAL", 40, 30, 7),
            ]),
            ["Rattata"] = new SpeciesDefinition("Rattata", 30,
            [
                new SpeciesMoveDefinition("TACKLE", "NORMAL", 40, 35, 1),
                new SpeciesMoveDefinition("QUICK ATK", "NORMAL", 40, 30, 4),
                new SpeciesMoveDefinition("BITE", "DARK", 60, 25, 8),
            ]),
            ["Caterpie"] = new SpeciesDefinition("Caterpie", 45,
            [
                new SpeciesMoveDefinition("TACKLE", "NORMAL", 35, 35, 1),
                new SpeciesMoveDefinition("STRINGSHOT", "BUG", 15, 40, 1),
            ]),
            ["Oddish"] = new SpeciesDefinition("Oddish", 45,
            [
                new SpeciesMoveDefinition("ABSORB", "GRASS", 20, 25, 1),
                new SpeciesMoveDefinition("ACID", "POISON", 40, 30, 6),
                new SpeciesMoveDefinition("MEGA DRAIN", "GRASS", 40, 15, 10),
            ]),
            ["Bellsprout"] = new SpeciesDefinition("Bellsprout", 50,
            [
                new SpeciesMoveDefinition("VINE WHIP", "GRASS", 45, 25, 1),
                new SpeciesMoveDefinition("GROWTH", "NORMAL", 20, 20, 3),
                new SpeciesMoveDefinition("WRAP", "NORMAL", 35, 20, 7),
            ]),
        };

        return new SpeciesCatalog(definitions);
    }

    public SpeciesBattleProfile BuildProfile(string speciesName, int level)
    {
        if (!_definitions.TryGetValue(speciesName, out var definition))
        {
            definition = new SpeciesDefinition(
                speciesName,
                35,
                [new SpeciesMoveDefinition("TACKLE", "NORMAL", 40, 35, 1)]);
        }

        var effectiveLevel = Math.Max(1, level);
        var maxHp = Math.Max(10, definition.BaseHp + effectiveLevel * 2);

        var movePool = definition.Moves
            .Where(move => move.MinLevel <= effectiveLevel)
            .TakeLast(4)
            .ToList();

        if (movePool.Count == 0)
        {
            movePool.Add(new SpeciesMoveDefinition("TACKLE", "NORMAL", 40, 35, 1));
        }

        var battleMoves = movePool
            .Select(move => new BattleMove(move.Name, move.Type, move.Power, move.MaxPp, move.MaxPp))
            .ToArray();

        return new SpeciesBattleProfile(definition.Name, effectiveLevel, maxHp, battleMoves);
    }

    public sealed record SpeciesDefinition(string Name, int BaseHp, IReadOnlyList<SpeciesMoveDefinition> Moves);
    public sealed record SpeciesMoveDefinition(string Name, string Type, int Power, int MaxPp, int MinLevel);
}

public sealed record SpeciesBattleProfile(
    string Species,
    int Level,
    int MaxHp,
    IReadOnlyList<BattleMove> Moves);