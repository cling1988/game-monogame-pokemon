using System.Text.Json;
using Game.Core.Gameplay;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Game.Client.Rendering;

public static class SpriteBindingsLoader
{
    public static SpriteBindings Load(GraphicsDevice graphicsDevice, string contentRootPath)
    {
        var tileBindingsPath = Path.Combine(contentRootPath, "Data", "graphics", "tile-bindings.json");
        var playerBindingsPath = Path.Combine(contentRootPath, "Data", "graphics", "player-bindings.json");

        var tileAsset = TryLoadJson<TileBindingsAsset>(tileBindingsPath) ?? CreateDefaultTileAsset();
        var playerAsset = TryLoadJson<PlayerBindingsAsset>(playerBindingsPath) ?? CreateDefaultPlayerAsset();

        var tileTexture = TryLoadTexture(graphicsDevice, ResolveContentPath(contentRootPath, tileAsset.Texture))
            ?? CreateFallbackTileTexture(graphicsDevice, tileAsset.TileWidth, tileAsset.TileHeight);

        var playerTexture = TryLoadTexture(graphicsDevice, ResolveContentPath(contentRootPath, playerAsset.Texture))
            ?? CreateFallbackPlayerTexture(graphicsDevice, playerAsset.FrameWidth, playerAsset.FrameHeight);

        var tileRegions = CreateTileRegions(tileAsset);
        var playerRegions = CreatePlayerRegions(playerAsset);

        return new SpriteBindings(tileTexture, tileRegions, playerTexture, playerRegions);
    }

    private static Dictionary<int, Rectangle> CreateTileRegions(TileBindingsAsset asset)
    {
        if (asset.Tiles.Count == 0)
        {
            asset.Tiles =
            [
                new TileBindingAsset { Id = 0, X = 0, Y = 0, Width = asset.TileWidth, Height = asset.TileHeight },
                new TileBindingAsset { Id = 1, X = asset.TileWidth, Y = 0, Width = asset.TileWidth, Height = asset.TileHeight },
                new TileBindingAsset { Id = 2, X = asset.TileWidth * 2, Y = 0, Width = asset.TileWidth, Height = asset.TileHeight },
                new TileBindingAsset { Id = 3, X = asset.TileWidth * 3, Y = 0, Width = asset.TileWidth, Height = asset.TileHeight },
            ];
        }

        var result = new Dictionary<int, Rectangle>();
        foreach (var tile in asset.Tiles)
        {
            var width = tile.Width <= 0 ? asset.TileWidth : tile.Width;
            var height = tile.Height <= 0 ? asset.TileHeight : tile.Height;
            result[tile.Id] = new Rectangle(tile.X, tile.Y, width, height);
        }

        return result;
    }

    private static Dictionary<Direction, Rectangle> CreatePlayerRegions(PlayerBindingsAsset asset)
    {
        return new Dictionary<Direction, Rectangle>
        {
            [Direction.Up] = new Rectangle(asset.Up.X, asset.Up.Y, asset.FrameWidth, asset.FrameHeight),
            [Direction.Down] = new Rectangle(asset.Down.X, asset.Down.Y, asset.FrameWidth, asset.FrameHeight),
            [Direction.Left] = new Rectangle(asset.Left.X, asset.Left.Y, asset.FrameWidth, asset.FrameHeight),
            [Direction.Right] = new Rectangle(asset.Right.X, asset.Right.Y, asset.FrameWidth, asset.FrameHeight),
        };
    }

    private static T? TryLoadJson<T>(string path)
    {
        if (!File.Exists(path))
        {
            return default;
        }

        try
        {
            var json = File.ReadAllText(path);
            return JsonSerializer.Deserialize<T>(json, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true,
            });
        }
        catch
        {
            return default;
        }
    }

    private static Texture2D? TryLoadTexture(GraphicsDevice graphicsDevice, string path)
    {
        if (!File.Exists(path))
        {
            return null;
        }

        try
        {
            using var stream = File.OpenRead(path);
            return Texture2D.FromStream(graphicsDevice, stream);
        }
        catch
        {
            return null;
        }
    }

    private static string ResolveContentPath(string contentRootPath, string relativePath)
    {
        var normalized = relativePath.Replace('/', Path.DirectorySeparatorChar);
        return Path.Combine(contentRootPath, normalized);
    }

    private static TileBindingsAsset CreateDefaultTileAsset()
    {
        return new TileBindingsAsset
        {
            Texture = "Textures/tiles/overworld_tiles.png",
            TileWidth = 16,
            TileHeight = 16,
            Tiles =
            [
                new TileBindingAsset { Id = 0, X = 0, Y = 0, Width = 16, Height = 16 },
                new TileBindingAsset { Id = 1, X = 16, Y = 0, Width = 16, Height = 16 },
                new TileBindingAsset { Id = 2, X = 32, Y = 0, Width = 16, Height = 16 },
                new TileBindingAsset { Id = 3, X = 48, Y = 0, Width = 16, Height = 16 },
            ],
        };
    }

    private static PlayerBindingsAsset CreateDefaultPlayerAsset()
    {
        return new PlayerBindingsAsset
        {
            Texture = "Textures/characters/player_overworld.png",
            FrameWidth = 16,
            FrameHeight = 16,
            Up = new SpriteFrameAsset { X = 0, Y = 0 },
            Down = new SpriteFrameAsset { X = 16, Y = 0 },
            Left = new SpriteFrameAsset { X = 32, Y = 0 },
            Right = new SpriteFrameAsset { X = 48, Y = 0 },
        };
    }

    private static Texture2D CreateFallbackTileTexture(GraphicsDevice graphicsDevice, int tileWidth, int tileHeight)
    {
        var width = tileWidth * 4;
        var height = tileHeight;
        var texture = new Texture2D(graphicsDevice, width, height);
        var data = new Color[width * height];

        FillTile(data, width, tileWidth, tileHeight, 0, new Color(132, 198, 110));
        FillTile(data, width, tileWidth, tileHeight, 1, new Color(101, 173, 91));
        FillTile(data, width, tileWidth, tileHeight, 2, new Color(86, 102, 112));
        FillTile(data, width, tileWidth, tileHeight, 3, new Color(70, 143, 89));

        texture.SetData(data);
        return texture;
    }

    private static Texture2D CreateFallbackPlayerTexture(GraphicsDevice graphicsDevice, int frameWidth, int frameHeight)
    {
        var width = frameWidth * 4;
        var height = frameHeight;
        var texture = new Texture2D(graphicsDevice, width, height);
        var data = new Color[width * height];

        FillTile(data, width, frameWidth, frameHeight, 0, new Color(255, 238, 136));
        FillTile(data, width, frameWidth, frameHeight, 1, new Color(246, 214, 110));
        FillTile(data, width, frameWidth, frameHeight, 2, new Color(251, 193, 94));
        FillTile(data, width, frameWidth, frameHeight, 3, new Color(251, 193, 94));

        texture.SetData(data);
        return texture;
    }

    private static void FillTile(Color[] data, int textureWidth, int tileWidth, int tileHeight, int tileIndex, Color color)
    {
        var startX = tileIndex * tileWidth;
        for (var y = 0; y < tileHeight; y++)
        {
            for (var x = 0; x < tileWidth; x++)
            {
                data[y * textureWidth + startX + x] = color;
            }
        }
    }
}