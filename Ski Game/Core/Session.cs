using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Ski_Game.Entities;
using Ski_Game.Entities.Obstacles;


namespace Ski_Game.Core
{
    public class Session
    {
        private bool _isGameOver;

        private readonly List<Obstacle> _obstacles;
        private readonly List<Skier> _skiers;
        private readonly Score _score;
        private readonly Collision _collision;
        private readonly SpawnObjects _spawner;

        public int ScoreValue => _score.Value;
        public bool IsGameOver => _isGameOver;

        public Session(List<Obstacle> obstacles, List<Skier> skiers, Score score, Collision collision, SpawnObjects spawner)
        {
            _obstacles = obstacles;
            _skiers = skiers;
            _score = score;
            _collision = collision;
            _spawner = spawner;
            _isGameOver = false;
        }

        public void End()
        {
            _isGameOver = true;
        }

        public void Update(GameTime gameTime, float worldSpeed)
        {
            foreach (Skier skier in _skiers)
            {
                skier.Update(gameTime);
            }

            _obstacles.AddRange(_spawner.Update(gameTime));

            foreach (Obstacle obstacle in _obstacles)
            {
                obstacle.Update(gameTime, worldSpeed);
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