using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;


namespace Ski_Game.States
{
    public interface PlayState : IGameState
    {

        void Update(GameTime gameTime);

        void Draw(SpriteBatch spriteBatch);


    }
}
