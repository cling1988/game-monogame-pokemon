namespace Game.Core.World;

public sealed class OverworldMap
{
    private readonly bool[,] _blockedTiles;
    private readonly bool[,] _encounterTiles;
    private readonly string?[,] _encounterBiomes;
    private readonly int[,] _tileIds;

    public OverworldMap(int width, int height, int tileSize)
    {
        Width = width;
        Height = height;
        TileSize = tileSize;
        _blockedTiles = new bool[width, height];
        _encounterTiles = new bool[width, height];
        _encounterBiomes = new string[width, height];
        _tileIds = new int[width, height];
    }

    public int Width { get; }
    public int Height { get; }
    public int TileSize { get; }

    public int GetTileId(int x, int y) => _tileIds[x, y];

    public bool IsBlocked(int x, int y)
    {
        if (x < 0 || y < 0 || x >= Width || y >= Height)
        {
            return true;
        }

        return _blockedTiles[x, y];
    }

    public bool IsEncounterTile(int x, int y)
    {
        if (x < 0 || y < 0 || x >= Width || y >= Height)
        {
            return false;
        }

        return _encounterTiles[x, y];
    }

    public string GetEncounterBiome(int x, int y)
    {
        if (x < 0 || y < 0 || x >= Width || y >= Height)
        {
            return "default";
        }

        return _encounterBiomes[x, y] ?? "default";
    }

    public void SetTile(int x, int y, int tileId, bool blocked)
    {
        SetTile(x, y, tileId, blocked, false);
    }

    public void SetTile(int x, int y, int tileId, bool blocked, bool encounter)
    {
        SetTile(x, y, tileId, blocked, encounter, encounter ? "default" : null);
    }

    public void SetTile(int x, int y, int tileId, bool blocked, bool encounter, string? encounterBiome)
    {
        _tileIds[x, y] = tileId;
        _blockedTiles[x, y] = blocked;
        _encounterTiles[x, y] = encounter;
        _encounterBiomes[x, y] = encounter ? encounterBiome ?? "default" : null;
    }

    public static OverworldMap CreateStarterMap()
    {
        const int width = 40;
        const int height = 28;
        const int tileSize = 32;

        var map = new OverworldMap(width, height, tileSize);

        for (var y = 0; y < height; y++)
        {
            for (var x = 0; x < width; x++)
            {
                var isBorder = x == 0 || y == 0 || x == width - 1 || y == height - 1;
                map.SetTile(x, y, isBorder ? 2 : 0, isBorder);
            }
        }

        for (var y = 6; y < 12; y++)
        {
            for (var x = 9; x < 19; x++)
            {
                map.SetTile(x, y, 1, false, true, "starter_grass");
            }
        }

        for (var x = 14; x < 27; x++)
        {
            map.SetTile(x, 16, 2, true);
        }

        for (var y = 14; y < 20; y++)
        {
            map.SetTile(26, y, 2, true);
        }

        for (var x = 3; x < 8; x++)
        {
            for (var y = 17; y < 23; y++)
            {
                map.SetTile(x, y, 3, true);
            }
        }

        return map;
    }
}