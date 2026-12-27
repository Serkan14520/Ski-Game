using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Ski_Game.Input;
using Ski_Game.Entities;
using Ski_Game.Entities.Obstacles;
using Ski_Game.Core;
using System.Collections.Generic;



namespace Ski_Game
{
    public class Game1 : Game
    {
        private GraphicsDeviceManager _graphics;
        private SpriteBatch _spriteBatch;
        private SpriteFont _font;
        private Texture2D _backgroundTexture;
        private Vector2 _backgroundPosition;
        private const float BACKGROUND_SPEED = 150;

        private Skier _skier;

        private Collision _collision;
        private Session _session;
        private SpawnObjects _spawner;

        private List<Skier> _skiers;
        private List<Obstacle> _obstacles;

        private Score _score = new Score();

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

            Texture2D skierTexture = Content.Load<Texture2D>("skiier");
            Texture2D stumpTexture = Content.Load<Texture2D>("tree-bottom");
            Texture2D snowmanTexture = Content.Load<Texture2D>("snowman");
            Texture2D rockTexture = Content.Load<Texture2D>("rock");
            _font = Content.Load<SpriteFont>("File");
            IInputSource input = new Controls(Keys.Left, Keys.Right, Keys.Up, Keys.Down);

            int screenWidth = GraphicsDevice.Viewport.Width;
            int screenHeight = GraphicsDevice.Viewport.Height;

            Vector2 startPosition = new Vector2(screenWidth / 2f, screenHeight / 3f);
            _skier = new Skier(skierTexture, startPosition, input, screenWidth, screenHeight);

            _spawner = new SpawnObjects(stumpTexture, snowmanTexture, rockTexture, screenWidth, screenHeight);
            _obstacles = new List<Obstacle>();

            _collision = new Collision();
            _skiers = new List<Skier> { _skier };
            _session = new Session();
        }

        protected override void Update(GameTime gameTime)
        {
            if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
                Exit();

            UpdateBackgroundPosition(gameTime);

            _skier.Update(gameTime);

            _obstacles.AddRange(_spawner.Update(gameTime));

            foreach (Obstacle obstacle in _obstacles)
            {
                obstacle.Update(gameTime, BACKGROUND_SPEED);
            }

            _collision.HandleCollision(_skiers, _obstacles, _session);
            _obstacles.RemoveAll(o => o.HasHit);

            foreach (Obstacle obstacle in _obstacles)
            {
                if (obstacle.IsAvoided)
                {
                    _score.Add(obstacle.Points);
                }
            }

            _obstacles.RemoveAll(o => o.Position.Y + o.Height < 0);

            if (_session.IsGameOver)
            {
                Exit();
            }

            base.Update(gameTime);
        }

        private void UpdateBackgroundPosition(GameTime gameTime)
        {
            _backgroundPosition.Y -= BACKGROUND_SPEED * (float)gameTime.ElapsedGameTime.TotalSeconds;

            if (_backgroundPosition.Y <= -_backgroundTexture.Height)
            {
                _backgroundPosition.Y = 0;
            }
        }

        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.CornflowerBlue);

            _spriteBatch.Begin();
            _spriteBatch.Draw(_backgroundTexture, _backgroundPosition, Color.White);
            _spriteBatch.Draw(_backgroundTexture, new Vector2(_backgroundPosition.X, _backgroundPosition.Y + _backgroundTexture.Height), Color.White);
            _spriteBatch.DrawString(_font, $"Score: {_score.Value}", new Vector2(10, 10), Color.White);
            foreach (Obstacle obstacle in _obstacles)
            {
                obstacle.Draw(_spriteBatch);
            }

            _skier.Draw(_spriteBatch);
            _spriteBatch.End();
            base.Draw(gameTime);
        }
    }
}