using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Ski_Game.Core;


namespace Ski_Game.Entities.Obstacles
{
    public class Rock : Obstacle
    {
        public Rock(Texture2D texture, Vector2 startPosition) : base(texture, startPosition)
        {
        }
        public override void OnHit(Skier skier, Session session)
        {
            if (Hashit)
                return;

            skier.PushBack(Height);
            Hashit = true;
        }
    }
};
