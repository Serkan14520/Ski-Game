using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Ski_Game.Core;

namespace Ski_Game.States
{
    public class MenuState : IGameState
    {
        private readonly GameStateManager _manager;
        private readonly StateFactory _factory;
        private readonly SpriteFont _font;
        private readonly Action _exit;

        public MenuState(GameStateManager manager, StateFactory factory, SpriteFont font, Action exit)
        {
            _manager = manager;
            _factory = factory;
            _font = font;
            _exit = exit;
        }

        public void Update(GameTime gameTime)
        {
            if (_manager.KeyInput.IsNewPress(Keys.D1))
                _factory.StartGame(GameMode.Solo);
            else if (_manager.KeyInput.IsNewPress(Keys.D2))
                _factory.StartGame(GameMode.Duo);
            else if (_manager.KeyInput.IsNewPress(Keys.D3))
                _exit();
        }

        public void Draw(SpriteBatch spriteBatch)
        {
            spriteBatch.DrawString(_font, "1: Solo", new Vector2(100, 100), Color.White);
            spriteBatch.DrawString(_font, "2: Duo", new Vector2(100, 140), Color.White);
            spriteBatch.DrawString(_font, "3: Afsluiten", new Vector2(100, 180), Color.White);
        }
    }
}