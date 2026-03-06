namespace Game.Core.Data;

public sealed class SpeciesCatalogAsset
{
    public List<SpeciesAsset> Species { get; set; } = [];
}

public sealed class SpeciesAsset
{
    public string Name { get; set; } = "Unknown";
    public int BaseHp { get; set; } = 35;
    public List<SpeciesMoveAsset> Moves { get; set; } = [];
}

public sealed class SpeciesMoveAsset
{
    public string Name { get; set; } = "TACKLE";
    public string Type { get; set; } = "NORMAL";
    public int Power { get; set; } = 40;
    public int MaxPp { get; set; } = 35;
    public int MinLevel { get; set; } = 1;
}