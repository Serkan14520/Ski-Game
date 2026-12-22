using Ski_Game.Entities;
using System.Collections.Generic;
using Ski_Game.Entities.Obstacles;
namespace Ski_Game.Core
{
    public class Collision
    {

        public void HandleCollision( List<Skier> skiers, List<Obstacle> obstacles, Session session)
        {
           
            foreach (var skier in skiers)
            {
                foreach (var obstacle in obstacles)
                {
                    if (skier.Bounds.Intersects(obstacle.Bounds))
                    {
                        obstacle.OnHit(skier, session);
                    }
                }
            }

        }

    }
}
