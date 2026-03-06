namespace Game.Client.Rendering;

public sealed class TileBindingsAsset
{
    public string Texture { get; set; } = "Textures/tiles/overworld_tiles.png";
    public int TileWidth { get; set; } = 16;
    public int TileHeight { get; set; } = 16;
    public List<TileBindingAsset> Tiles { get; set; } = [];
}

public sealed class TileBindingAsset
{
    public int Id { get; set; }
    public int X { get; set; }
    public int Y { get; set; }
    public int Width { get; set; }
    public int Height { get; set; }
}

public sealed class PlayerBindingsAsset
{
    public string Texture { get; set; } = "Textures/characters/player_overworld.png";
    public int FrameWidth { get; set; } = 16;
    public int FrameHeight { get; set; } = 16;
    public SpriteFrameAsset Up { get; set; } = new();
    public SpriteFrameAsset Down { get; set; } = new();
    public SpriteFrameAsset Left { get; set; } = new();
    public SpriteFrameAsset Right { get; set; } = new();
}

public sealed class SpriteFrameAsset
{
    public int X { get; set; }
    public int Y { get; set; }
}