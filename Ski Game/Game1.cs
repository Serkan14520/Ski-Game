using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Ski_Game.Core;
using Ski_Game.States;

namespace Ski_Game
{
    public class Game1 : Game
    {
        private GraphicsDeviceManager _graphics;
        private SpriteBatch _spriteBatch;
        private GameStateManager _gameStateManager;

        public Game1()
        {
            _graphics = new GraphicsDeviceManager(this);
            Content.RootDirectory = "Content";
            IsMouseVisible = true;
        }

        protected override void LoadContent()
        {
            _spriteBatch = new SpriteBatch(GraphicsDevice);

            Texture2D backgroundTexture = Content.Load<Texture2D>("background");
            Texture2D skierTexture = Content.Load<Texture2D>("skiier");
            Texture2D stumpTexture = Content.Load<Texture2D>("tree-bottom");
            Texture2D snowmanTexture = Content.Load<Texture2D>("snowman");
            Texture2D rockTexture = Content.Load<Texture2D>("rock");
            SpriteFont font = Content.Load<SpriteFont>("File");

            int screenWidth = GraphicsDevice.Viewport.Width;
            int screenHeight = GraphicsDevice.Viewport.Height;

            SessionFactory sessionFactory = new SessionFactory(
                skierTexture, stumpTexture, snowmanTexture, rockTexture, screenWidth, screenHeight);

            _gameStateManager = new GameStateManager();
            StateFactory stateFactory = new StateFactory(
                _gameStateManager, sessionFactory, backgroundTexture, font, Exit);

            stateFactory.ShowMenu();
        }

        protected override void Update(GameTime gameTime)
        {
            if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed
                || Keyboard.GetState().IsKeyDown(Keys.Escape))
                Exit();

            _gameStateManager.Update(gameTime);

            base.Update(gameTime);
        }

        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.CornflowerBlue);

            _spriteBatch.Begin();
            _gameStateManager.Draw(_spriteBatch);
            _spriteBatch.End();

            base.Draw(gameTime);
        }
    }
}