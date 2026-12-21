using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;

namespace Ski_Game.Input
{
    public class Controls : IInputSource
    {
        private readonly Keys _left;
        private readonly Keys _right;
        private readonly Keys _up;
        private readonly Keys _down;

        public Controls(Keys left, Keys right, Keys up, Keys down)
        {
            _left = left;
            _right = right;
            _up = up;
            _down = down;
        }

        public Vector2 GetDirection()
        {
            Vector2 direction = Vector2.Zero;
            KeyboardState keyboardState = Keyboard.GetState();

            if (keyboardState.IsKeyDown(_left))
                direction.X -= 1;
            if (keyboardState.IsKeyDown(_right))
                direction.X += 1;
            if (keyboardState.IsKeyDown(_up))
                direction.Y -= 1;
            if (keyboardState.IsKeyDown(_down))
                direction.Y += 1;

            if (direction != Vector2.Zero)
                direction.Normalize();

            return direction;
        }
    }
}


