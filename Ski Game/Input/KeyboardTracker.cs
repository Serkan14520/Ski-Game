using Microsoft.Xna.Framework.Input;

namespace Ski_Game.Input
{
    public class KeyboardTracker
    {
        private KeyboardState _previous;
        private KeyboardState _current;

        public KeyboardTracker()
        {
            _current = Keyboard.GetState();
            _previous = _current;
        }

        public void Update()
        {
            _previous = _current;
            _current = Keyboard.GetState();
        }

        public bool IsNewPress(Keys key)
        {
            return _current.IsKeyDown(key) && _previous.IsKeyUp(key);
        }
    }
}