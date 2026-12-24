using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Ski_Game.Behaviors;
using Ski_Game.Entities.Obstacles;

namespace Ski_Game.Core
{
    public class SpawnObjects
    {
        private const int STUMP_MIN_MS = 1500;
        private const int STUMP_MAX_MS = 5000;
        private const int SNOWMAN_MIN_MS = 3000;
        private const int SNOWMAN_MAX_MS = 10000;

        private const int ROCK_MIN_MS = 500;
        private const int ROCK_MAX_MS =2000;

        private readonly Texture2D _stumpTexture;
        private readonly Texture2D _snowmanTexture;

        private readonly Texture2D _rockTexture;
        private readonly int _screenWidth;
        private readonly int _screenHeight;
        private readonly Random _random = new Random();

        private readonly Timer _stumpTimer;
        private readonly Timer _snowmanTimer;

        private readonly Timer _rockTimer;

        public SpawnObjects(Texture2D stumpTexture, Texture2D snowmanTexture, Texture2D rockTexture, int screenWidth, int screenHeight)
        {
            _stumpTexture = stumpTexture;
            _snowmanTexture = snowmanTexture;
            _rockTexture = rockTexture;
            _screenWidth = screenWidth;
            _screenHeight = screenHeight;

            _stumpTimer = new Timer(RandomInterval(STUMP_MIN_MS, STUMP_MAX_MS));
            _snowmanTimer = new Timer(RandomInterval(SNOWMAN_MIN_MS, SNOWMAN_MAX_MS));
            _rockTimer = new Timer(RandomInterval(ROCK_MIN_MS, ROCK_MAX_MS));
        }

        public List<Obstacle> Update(GameTime gameTime)
        {
            List<Obstacle> newObstacles = new List<Obstacle>();

            _stumpTimer.Update(gameTime);
            if (_stumpTimer.HasElapsed)
            {
                newObstacles.Add(new Stump(_stumpTexture, RandomStartPosition(_stumpTexture)));
                _stumpTimer.Reset(RandomInterval(STUMP_MIN_MS, STUMP_MAX_MS));
            }

            _snowmanTimer.Update(gameTime);
            if (_snowmanTimer.HasElapsed)
            {
                newObstacles.Add(CreateSnowman());
                _snowmanTimer.Reset(RandomInterval(SNOWMAN_MIN_MS, SNOWMAN_MAX_MS));
            }

            _rockTimer.Update(gameTime);

            if (_rockTimer.HasElapsed)
            {
                newObstacles.Add(new Rock(_rockTexture, RandomStartPosition(_rockTexture)));
                _rockTimer.Reset(RandomInterval(ROCK_MIN_MS, ROCK_MAX_MS));
            }


            return newObstacles;
        }

        private Snowman CreateSnowman()
        {
            IMovementBehavior behavior;
            if (_random.Next(2) == 0)
                behavior = new StatueBehavior();
            else
                behavior = new WandererBehavior(_screenWidth, _snowmanTexture.Width);

            return new Snowman(_snowmanTexture, RandomStartPosition(_snowmanTexture), behavior);
        }

        private Vector2 RandomStartPosition(Texture2D texture)
        {
            int maxX = Math.Max(1, _screenWidth - texture.Width);
            return new Vector2(_random.Next(0, maxX), _screenHeight);
        }

        private TimeSpan RandomInterval(int minMs, int maxMs)
        {
            return TimeSpan.FromMilliseconds(_random.Next(minMs, maxMs + 1));
        }
    }
}