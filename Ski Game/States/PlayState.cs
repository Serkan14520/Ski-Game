using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Ski_Game.Core;

namespace Ski_Game.States
{
    public class PlayState : IGameState
    {
        private readonly GameStateManager _manager;
        private readonly StateFactory _factory;
        private readonly SpriteFont _font;
        private readonly Session _session;
        private readonly Background _background;

        public PlayState(GameStateManager manager, StateFactory factory, SpriteFont font,
                         Session session, Background background)
        {
            _manager = manager;
            _factory = factory;
            _font = font;
            _session = session;
            _background = background;
        }

        public void Update(GameTime gameTime)
        {
            if (_manager.KeyInput.IsNewPress(Keys.P))
            {
                _factory.Pause(this);
                return;
            }

            _session.Update(gameTime);
            _background.Update(gameTime, _session.WorldSpeed);

            if (_session.IsGameOver)
            {
                _factory.ShowGameOver(_session.ScoreValue);
            }
        }

        public void Draw(SpriteBatch spriteBatch)
        {
            _background.Draw(spriteBatch);
            _session.Draw(spriteBatch);
            spriteBatch.DrawString(_font, $"Score: {_session.ScoreValue}", new Vector2(10, 10), Color.Black);
        }
    }
}