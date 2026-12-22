using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Xna.Framework;
namespace Ski_Game.Behaviors
{
    public class StatueBehavior : IMovementBehavior
    {
        public Vector2 Move(Vector2 position, GameTime gameTime)
        {
            return position;
        }

     }
}
