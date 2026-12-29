using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Ski_Game.Core
{
    public class Background
    {
        private readonly Texture2D _texture;
        private float _offsetY;

        public Background(Texture2D texture)
        {
            _texture = texture;
        }

        public void Update(GameTime gameTime, float worldSpeed)
        {
            _offsetY -= worldSpeed * (float)gameTime.ElapsedGameTime.TotalSeconds;

            if (_offsetY <= -_texture.Height)
            {
                _offsetY += _texture.Height;
            }
        }

        public void Draw(SpriteBatch spriteBatch)
        {
            spriteBatch.Draw(_texture, new Vector2(0, _offsetY), Color.White);
            spriteBatch.Draw(_texture, new Vector2(0, _offsetY + _texture.Height), Color.White);
        }
    }
}