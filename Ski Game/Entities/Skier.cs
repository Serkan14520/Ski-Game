using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Ski_Game.Extensions;
using Ski_Game.Input;
using System;


namespace Ski_Game.Entities
{

    public class Skier
    {
        private const float SKIER_SCALE = 1.70f;
        private const float SKIER_SPEED = 300f;

        private const float DRIFT_SPEED = 40f;

        private readonly Texture2D _texture;
        private readonly IInputSource _input;
        private Vector2 _position;

        public Vector2 Position => _position;
        public float Width => _texture.Width * SKIER_SCALE;
        public float Height => _texture.Height * SKIER_SCALE;

        private readonly int _screenWidth;
        private readonly int _screenHeight;

        public Skier(Texture2D texture, Vector2 startPosition, IInputSource input, int screenWidth, int screenHeight)
        {
            _texture = texture;
            _position = startPosition;
            _input = input;
            _screenWidth = screenWidth;
            _screenHeight = screenHeight;
        }

        public Rectangle Bounds
        {
            get
            {
                int left = (int)Math.Floor(Position.X);
                int top = (int)Math.Floor(Position.Y);
                int right = (int)Math.Ceiling(Position.X + Width);
                int bottom = (int)Math.Ceiling(Position.Y + Height);
                return new Rectangle(left, top, right - left, bottom - top);
            }
        }


        private void KeepWithinScreenBounds()
        {
            _position.X = MathHelper.Clamp(_position.X, 0, _screenWidth - Width);
            _position.Y = MathHelper.Clamp(_position.Y, 0, _screenHeight - Height);
        }


        public void Update(GameTime gameTime)
        {
            float seconds = (float)gameTime.ElapsedGameTime.TotalSeconds;
            Vector2 direction = _input.GetDirection();

            _position += direction * SKIER_SPEED * seconds;

            if (direction == Vector2.Zero)
            {
                _position.Y -= DRIFT_SPEED * seconds;
            }

            KeepWithinScreenBounds();
        }
        public void Draw(SpriteBatch spriteBatch)
        {
            spriteBatch.Draw(_texture, _position, SKIER_SCALE);
        }


        public void PushBack(float distance)
        {
            _position.Y -= distance;
            KeepWithinScreenBounds();
        }


    }
};
