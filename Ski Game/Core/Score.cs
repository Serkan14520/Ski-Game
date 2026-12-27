using Ski_Game.Entities.Obstacles;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ski_Game.Core
{
    public class Score
    {

        public int Value { get; private set; }


        public void Add(int points)
        {
            Value += points;
        }


    }
}
