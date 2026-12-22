using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Ski_Game.Core;

namespace Ski_Game.Entities.Obstacles
{
    public abstract class DeadlyObstacle : Obstacle
    {
        protected DeadlyObstacle(Texture2D texture, Vector2 startPosition)
            : base(texture, startPosition)
        {
        }

        public override void OnHit(Skier skier, Session session)
        {
            session.End();
        }
    }
};