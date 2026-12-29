using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Ski_Game.Entities;
using Ski_Game.Entities.Obstacles;

namespace Ski_Game.Core
{
    public class Session
    {
        private const float START_SPEED = 150f;
        private const float SPEED_STEP = 10f;
        private const int SPEED_INTERVAL_SECONDS = 15;

        private bool _isGameOver;
        private float _worldSpeed;

        private readonly List<Obstacle> _obstacles;
        private readonly List<Skier> _skiers;
        private readonly Score _score;
        private readonly Collision _collision;
        private readonly SpawnObjects _spawner;
        private readonly Timer _speedTimer;

        public float WorldSpeed => _worldSpeed;
        public int ScoreValue => _score.Value;
        public bool IsGameOver => _isGameOver;

        public Session(List<Obstacle> obstacles, List<Skier> skiers, Score score, Collision collision, SpawnObjects spawner)
        {
            _obstacles = obstacles;
            _skiers = skiers;
            _score = score;
            _collision = collision;
            _spawner = spawner;
            _worldSpeed = START_SPEED;
            _speedTimer = new Timer(TimeSpan.FromSeconds(SPEED_INTERVAL_SECONDS));
            _isGameOver = false;
        }

        public void End()
        {
            _isGameOver = true;
        }

        public void Update(GameTime gameTime)
        {
            _speedTimer.Update(gameTime);
            if (_speedTimer.HasElapsed)
            {
                _worldSpeed += SPEED_STEP;
                _speedTimer.Reset(TimeSpan.FromSeconds(SPEED_INTERVAL_SECONDS));
            }

            foreach (Skier skier in _skiers)
            {
                skier.Update(gameTime);
            }

            _obstacles.AddRange(_spawner.Update(gameTime));

            foreach (Obstacle obstacle in _obstacles)
            {
                obstacle.Update(gameTime, _worldSpeed);
            }

            _collision.HandleCollision(_skiers, _obstacles, this);
            _obstacles.RemoveAll(o => o.HasHit);

            foreach (Obstacle obstacle in _obstacles)
            {
                if (obstacle.IsAvoided)
                {
                    _score.Add(obstacle.Points);
                }
            }

            _obstacles.RemoveAll(o => o.Position.Y + o.Height < 0);
        }

        public void Draw(SpriteBatch spriteBatch)
        {
            foreach (Obstacle obstacle in _obstacles)
            {
                obstacle.Draw(spriteBatch);
            }

            foreach (Skier skier in _skiers)
            {
                skier.Draw(spriteBatch);
            }
        }
    }
}