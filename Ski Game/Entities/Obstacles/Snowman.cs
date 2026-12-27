using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Ski_Game.Behaviors;
namespace Ski_Game.Entities.Obstacles
{
    public class Snowman : DeadlyObstacle
    {

        public override int Points => 50;

        private IMovementBehavior movementBehavior;


        public Snowman(Texture2D texture, Vector2 position, IMovementBehavior movementBehavior) : base(texture, position)
        {
            this.movementBehavior = movementBehavior;
        }



        public override void Update (GameTime gameTime, float WorldSpeed)
        {
          base.Update(gameTime, WorldSpeed);
            _position = movementBehavior.Move(_position, gameTime);

        }

    }
}
