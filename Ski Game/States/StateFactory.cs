using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Ski_Game.Core;
using System;

namespace Ski_Game.States
{
    public class StateFactory
    {
        private readonly GameStateManager _manager;
        private readonly SessionFactory _sessionFactory;
        private readonly Texture2D _backgroundTexture;
        private readonly SpriteFont _font;
        private readonly Action _exit;

        public StateFactory(GameStateManager manager, SessionFactory sessionFactory,
                            Texture2D backgroundTexture, SpriteFont font, Action exit)
        {
            _manager = manager;
            _sessionFactory = sessionFactory;
            _backgroundTexture = backgroundTexture;
            _font = font;
            _exit = exit;
        }

        public void ShowMenu()
        {
            _manager.ChangeState(new MenuState(_manager, this, _font, _exit));
        }

        public void StartGame(GameMode mode)
        {
            Session session = _sessionFactory.Create(mode);
            Background background = new Background(_backgroundTexture);
            _manager.ChangeState(new PlayState(_manager, this, _font, session, background));
        }

        public void Pause(PlayState play)
        {
            _manager.ChangeState(new PauseState(_manager, this, _font, play));
        }

        public void Resume(PlayState play)
        {
            _manager.ChangeState(play);
        }

        public void ShowGameOver(int score)
        {
            _manager.ChangeState(new GameOverState(_manager, this, _font, score));
        }
    }
}