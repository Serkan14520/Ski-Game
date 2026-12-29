using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Ski_Game.States
{
    public class MenuState : IGameState
    {
        private readonly GameStateManager _gameStateManager;
        private readonly SpriteFont _font;

        public MenuState(GameStateManager gameStateManager, SpriteFont font)
        {
            _gameStateManager = gameStateManager;
            _font = font;
        }

        public void Update(GameTime gameTime)
        {
        }

        public void Draw(SpriteBatch spriteBatch)
        {
            spriteBatch.DrawString(_font, "1: Solo", new Vector2(100, 100), Color.White);
            spriteBatch.DrawString(_font, "2: Duo", new Vector2(100, 140), Color.White);
            spriteBatch.DrawString(_font, "3: Afsluiten", new Vector2(100, 180), Color.White);
        }
    }
}