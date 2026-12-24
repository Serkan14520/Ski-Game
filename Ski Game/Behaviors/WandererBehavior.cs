using Microsoft.Xna.Framework;

namespace Ski_Game.Behaviors
{
    public class WandererBehavior : IMovementBehavior
    {
        private const float SPEED = 100f;

        private readonly float _screenWidth;
        private readonly float _objectWidth;
        private float _direction = 1f;

        public WandererBehavior(float screenWidth, float objectWidth)
        {
            _screenWidth = screenWidth;
            _objectWidth = objectWidth;
        }

        public Vector2 Move(Vector2 position, GameTime gameTime)
        {
            position.X += _direction * SPEED * (float)gameTime.ElapsedGameTime.TotalSeconds;

            if (position.X <= 0)
            {
                position.X = 0;
                _direction = 1f;
            }
            else if (position.X + _objectWidth >= _screenWidth)
            {
                position.X = _screenWidth - _objectWidth;
                _direction = -1f;
            }

            return position;
        }
    }
}