using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace Ski_Game.States
{
    public class GameOverState : IGameState
    {
        private readonly GameStateManager _manager;
        private readonly StateFactory _factory;
        private readonly SpriteFont _font;
        private readonly int _finalScore;

        public GameOverState(GameStateManager manager, StateFactory factory, SpriteFont font, int finalScore)
        {
            _manager = manager;
            _factory = factory;
            _font = font;
            _finalScore = finalScore;
        }

        public void Update(GameTime gameTime)
        {
            if (_manager.KeyInput.IsNewPress(Keys.Enter))
                _factory.ShowMenu();
        }

        public void Draw(SpriteBatch spriteBatch)
        {
            spriteBatch.DrawString(_font, "Game over", new Vector2(100, 100), Color.White);
            spriteBatch.DrawString(_font, $"Eindscore: {_finalScore}", new Vector2(100, 140), Color.White);
            spriteBatch.DrawString(_font, "Enter: hoofdmenu", new Vector2(100, 180), Color.White);
        }
    }
}