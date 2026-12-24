using System;
using Microsoft.Xna.Framework;

namespace Ski_Game.Core
{
    public class Timer
    {
        private TimeSpan _interval;
        private TimeSpan _elapsed;

        public Timer(TimeSpan interval)
        {
            _interval = interval;
            _elapsed = TimeSpan.Zero;
        }

        public bool HasElapsed => _elapsed >= _interval;

        public void Update(GameTime gameTime)
        {
            _elapsed += gameTime.ElapsedGameTime;
        }

        public void Reset(TimeSpan newInterval)
        {
            _interval = newInterval;
            _elapsed = TimeSpan.Zero;
        }
    }
}