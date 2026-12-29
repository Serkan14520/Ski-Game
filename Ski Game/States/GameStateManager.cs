using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Ski_Game.Input;

namespace Ski_Game.States
{
    public class GameStateManager
    {
        private IGameState _currentState;

        public KeyboardTracker KeyInput { get; } = new KeyboardTracker();

        public void ChangeState(IGameState newState)
        {
            _currentState = newState;
        }

        public void Update(GameTime gameTime)
        {
            KeyInput.Update();
            _currentState?.Update(gameTime);
        }

        public void Draw(SpriteBatch spriteBatch)
        {
            _currentState?.Draw(spriteBatch);
        }
    }
}