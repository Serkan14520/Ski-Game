using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;
using Ski_Game.Extensions;
using Ski_Game.Input;
using Ski_Game.Entities;
using Ski_Game.Entities.Obstacles;
using Ski_Game.Core;
using System.Collections.Generic;
using Ski_Game.Behaviors;   
namespace Ski_Game
{ 
    public class Game1 : Game
    {
        private GraphicsDeviceManager _graphics;
        private SpriteBatch _spriteBatch;

        private Stump _stump;

        private Texture2D _backgroundTexture;
        private Vector2 _backgroundPosition;
        private const float BACKGROUND_SPEED = 150;

        private Skier _skier;

        private Collision _collision;

        private Session _session;

        private List<Skier> _skiers;
        private List<Obstacle> _obstacles;

        private Snowman _snowman;

        public Game1()
        {
            _graphics = new GraphicsDeviceManager(this);
            Content.RootDirectory = "Content";
            IsMouseVisible = true;

        }

        protected override void Initialize()
        {
            // TODO: Add your initialization logic here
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
            IInputSource input = new Controls(Keys.Left, Keys.Right, Keys.Up, Keys.Down);
            IMovementBehavior snowmanMovementBehavior = new StatueBehavior();

            Vector2 startPosition = new Vector2(GraphicsDevice.Viewport.Width / 2f, GraphicsDevice.Viewport.Height / 3f);
            _skier = new Skier(skierTexture, startPosition, input, GraphicsDevice.Viewport.Width, GraphicsDevice.Viewport.Height);

            Vector2 stumpPosition = new Vector2(GraphicsDevice.Viewport.Width / 2f, GraphicsDevice.Viewport.Height);
            _stump = new Stump(stumpTexture, stumpPosition);

            _snowman = new Snowman(snowmanTexture, new Vector2(GraphicsDevice.Viewport.Width / 3f, GraphicsDevice.Viewport.Height), snowmanMovementBehavior);

            _obstacles = new List<Obstacle> { _stump, _snowman };

            _collision = new Collision();

            _skiers = new List<Skier> { _skier };

            _session = new Session();
            // TODO: use this.Content to load your game content here
        }



        protected override void Update(GameTime gameTime)
        {
            if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
                Exit();

            // TODO: Add your update logic here
            UpdateBackgroundPosition(gameTime);

            _skier.Update(gameTime);
            _stump.Update(gameTime, BACKGROUND_SPEED);
            _collision.HandleCollision(_skiers, _obstacles, _session);
            _snowman.Update(gameTime, BACKGROUND_SPEED);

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

            // TODO: Add your drawing code here
            _spriteBatch.Begin();
            _spriteBatch.Draw(_backgroundTexture, new Vector2(_backgroundPosition.X, _backgroundPosition.Y), Color.White);
            _spriteBatch.Draw(_backgroundTexture, new Vector2(_backgroundPosition.X, _backgroundPosition.Y + _backgroundTexture.Height), Color.White);
            _stump.Draw(_spriteBatch);
            _snowman.Draw(_spriteBatch);
            _skier.Draw(_spriteBatch);
            _spriteBatch.End();
            base.Draw(gameTime);
        }
    }
}
