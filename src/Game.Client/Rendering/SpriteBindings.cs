using Game.Core.Gameplay;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Game.Client.Rendering;

public sealed record SpriteBindings(
    Texture2D TileTexture,
    IReadOnlyDictionary<int, Rectangle> TileRegions,
    Texture2D PlayerTexture,
    IReadOnlyDictionary<Direction, Rectangle> PlayerRegions
);