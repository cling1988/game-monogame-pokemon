namespace Game.Core.Data;

public sealed class OverworldMapAsset
{
    public string Id { get; set; } = "starter-town";
    public int Width { get; set; }
    public int Height { get; set; }
    public int TileSize { get; set; }
    public float SpawnX { get; set; }
    public float SpawnY { get; set; }
    public List<OverworldTileTypeAsset> TileTypes { get; set; } = [];
    public List<List<int>> Tiles { get; set; } = [];
    public List<MapTransitionAsset> Transitions { get; set; } = [];
    public List<MapNpcAsset> Npcs { get; set; } = [];
}

public sealed class OverworldTileTypeAsset
{
    public int Id { get; set; }
    public bool Blocked { get; set; }
    public bool Encounter { get; set; }
    public string Biome { get; set; } = "default";
}

public sealed class MapTransitionAsset
{
    public int X { get; set; }
    public int Y { get; set; }
    public int Width { get; set; } = 1;
    public int Height { get; set; } = 1;
    public string TargetMapId { get; set; } = "starter-town";
    public float TargetX { get; set; }
    public float TargetY { get; set; }
}

public sealed class MapNpcAsset
{
    public string Id { get; set; } = "npc";
    public string Name { get; set; } = "NPC";
    public int X { get; set; }
    public int Y { get; set; }
    public List<string> Dialogue { get; set; } = [];
}