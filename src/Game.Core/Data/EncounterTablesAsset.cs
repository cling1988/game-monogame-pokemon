namespace Game.Core.Data;

public sealed class EncounterTablesAsset
{
    public List<BiomeEncounterAsset> Biomes { get; set; } = [];
}

public sealed class BiomeEncounterAsset
{
    public string Key { get; set; } = "default";
    public List<EncounterEntryAsset> Entries { get; set; } = [];
}

public sealed class EncounterEntryAsset
{
    public string Species { get; set; } = "MISSINGNO";
    public int Weight { get; set; } = 1;
    public int MinLevel { get; set; } = 2;
    public int MaxLevel { get; set; } = 2;
}