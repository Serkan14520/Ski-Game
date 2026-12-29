using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Ski_Game.Input;
using Ski_Game.Entities;
using Ski_Game.Entities.Obstacles;
using Ski_Game.Core;
using System.Collections.Generic;
using Ski_Game.States;


namespace Ski_Game
{
    public class Game1 : Game
    {
        private GraphicsDeviceManager _graphics;
        private SpriteBatch _spriteBatch;
        private SpriteFont _font;
        private GameStateManager _gameStateManager;
        private Texture2D _backgroundTexture;
        private Vector2 _backgroundPosition;

        private Session _session;

        public Game1()
        {
            _graphics = new GraphicsDeviceManager(this);
            Content.RootDirectory = "Content";
            IsMouseVisible = true;
        }

        protected override void Initialize()
        {
            _backgroundPosition = Vector2.Zero;
            base.Initialize();
        }

        protected override void LoadContent()
        {
            _spriteBatch = new SpriteBatch(GraphicsDevice);
            _backgroundTexture = Content.Load<Texture2D>("background");
            _font = Content.Load<SpriteFont>("File");



            Texture2D skierTexture = Content.Load<Texture2D>("skiier");
            Texture2D stumpTexture = Content.Load<Texture2D>("tree-bottom");
            Texture2D snowmanTexture = Content.Load<Texture2D>("snowman");
            Texture2D rockTexture = Content.Load<Texture2D>("rock");
            IInputSource input = new Controls(Keys.Left, Keys.Right, Keys.Up, Keys.Down);

            int screenWidth = GraphicsDevice.Viewport.Width;
            int screenHeight = GraphicsDevice.Viewport.Height;

            Vector2 startPosition = new Vector2(screenWidth / 2f, screenHeight / 3f);
            Skier skier = new Skier(skierTexture, startPosition, input, screenWidth, screenHeight);
            _gameStateManager = new GameStateManager();
            _gameStateManager.ChangeState(new MenuState(_gameStateManager, _font));

            List<Obstacle> obstacles = new List<Obstacle>();
            List<Skier> skiers = new List<Skier> { skier };
            Score score = new Score();
            Collision collision = new Collision();
            SpawnObjects spawner = new SpawnObjects(stumpTexture, snowmanTexture, rockTexture, screenWidth, screenHeight);

            _session = new Session(obstacles, skiers, score, collision, spawner);
        }

        protected override void Update(GameTime gameTime)
        {
            if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
                Exit();

            _session.Update(gameTime);
            _gameStateManager.Update(gameTime);
            UpdateBackgroundPosition(gameTime);

            if (_session.IsGameOver)
            {
                Exit();
            }

            base.Update(gameTime);
        }

        private void UpdateBackgroundPosition(GameTime gameTime)
        {
            _backgroundPosition.Y -= _session.WorldSpeed * (float)gameTime.ElapsedGameTime.TotalSeconds;

            if (_backgroundPosition.Y <= -_backgroundTexture.Height)
            {
                _backgroundPosition.Y = 0;
            }
        }

        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.CornflowerBlue);
            _spriteBatch.Begin();
            _gameStateManager.Draw(_spriteBatch);
            _spriteBatch.Draw(_backgroundTexture, _backgroundPosition, Color.White);
            _spriteBatch.Draw(_backgroundTexture, new Vector2(_backgroundPosition.X, _backgroundPosition.Y + _backgroundTexture.Height), Color.White);

            _session.Draw(_spriteBatch);

            _spriteBatch.DrawString(_font, $"Score: {_session.ScoreValue}", new Vector2(10, 10), Color.Black);
            _spriteBatch.End();
            base.Draw(gameTime);
        }
    }
}