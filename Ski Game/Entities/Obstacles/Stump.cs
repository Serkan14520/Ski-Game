using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Ski_Game.Entities.Obstacles
{
    public class Stump : DeadlyObstacle
    {
        public override int Points => 20;
        public Stump(Texture2D texture, Vector2 startPosition) : base(texture, startPosition)
        {



        }
    }
}
