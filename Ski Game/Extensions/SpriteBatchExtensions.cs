using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Ski_Game.Extensions;

internal static class SpriteBatchExtensions
{
    public static void Draw(
        this SpriteBatch spriteBatch,
        Texture2D texture,
        Vector2 position)
    {
        spriteBatch.Draw(texture, position, Color.White);
    }

    public static void Draw(
        this SpriteBatch spriteBatch,
        Texture2D texture,
        Vector2 position,
        float scale)
    {
        spriteBatch.Draw(texture, position, null, Color.White,
            0f, Vector2.Zero, scale, SpriteEffects.None, 0f);
    }
}