using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;
using Ski_Game.Extensions;
using Ski_Game.Input;
namespace Ski_Game
{
    public class Game1 : Game
    {
        private GraphicsDeviceManager _graphics;
        private SpriteBatch _spriteBatch;

        private Texture2D _backgroundTexture;
        private Vector2 _backgroundPosition;
        private const float BACKGROUND_SPEED = 150;
        private const float SKIER_SPEED = 200;


        private Texture2D _skierTexture;
        private Vector2 _skierPosition;

        private const float SKIER_SCALE = 1.70f;


        private IInputSource _skierInput;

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
            _skierPosition = new Vector2(GraphicsDevice.Viewport.Width / 2);

            _skierInput = new Controls(Keys.Left, Keys.Right, Keys.Up, Keys.Down);


            base.Initialize();
        }

        protected override void LoadContent()
        {
            _spriteBatch = new SpriteBatch(GraphicsDevice);
            _backgroundTexture = Content.Load<Texture2D>("background");
            _skierTexture = Content.Load<Texture2D>("skiier");
            // TODO: use this.Content to load your game content here
        }

        protected override void Update(GameTime gameTime)
        {
            if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
                Exit();

            // TODO: Add your update logic here
            UpdateBackgroundPosition(gameTime);

            UpdateSkierPosition(gameTime);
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



        private void UpdateSkierPosition(GameTime gameTime)
        {
            Vector2 direction = _skierInput.GetDirection();
            _skierPosition += direction * SKIER_SPEED * (float)gameTime.ElapsedGameTime.TotalSeconds;
        }


        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.CornflowerBlue);

            // TODO: Add your drawing code here
            _spriteBatch.Begin();
            _spriteBatch.Draw(_backgroundTexture, new Vector2(_backgroundPosition.X, _backgroundPosition.Y), Color.White);
            _spriteBatch.Draw(_backgroundTexture, new Vector2(_backgroundPosition.X, _backgroundPosition.Y + _backgroundTexture.Height), Color.White);
            _spriteBatch.Draw(_skierTexture, _skierPosition, SKIER_SCALE);
            _spriteBatch.End();
            base.Draw(gameTime);
        }
    }
}
