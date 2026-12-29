using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace Ski_Game.States
{
    public class PauseState : IGameState
    {
        private readonly GameStateManager _manager;
        private readonly StateFactory _factory;
        private readonly SpriteFont _font;
        private readonly PlayState _play;

        public PauseState(GameStateManager manager, StateFactory factory, SpriteFont font, PlayState play)
        {
            _manager = manager;
            _factory = factory;
            _font = font;
            _play = play;
        }

        public void Update(GameTime gameTime)
        {
            if (_manager.KeyInput.IsNewPress(Keys.P))
                _factory.Resume(_play);
            else if (_manager.KeyInput.IsNewPress(Keys.M))
                _factory.ShowMenu();
        }

        public void Draw(SpriteBatch spriteBatch)
        {
            _play.Draw(spriteBatch);
            spriteBatch.DrawString(_font, "Pauze", new Vector2(100, 100), Color.Black);
            spriteBatch.DrawString(_font, "P: hervatten", new Vector2(100, 140), Color.Black);
            spriteBatch.DrawString(_font, "M: hoofdmenu", new Vector2(100, 180), Color.Black);
        }
    }
}