namespace Ski_Game.Core
{
    public class Session
    {

        private bool _isGameOver;

        public bool IsGameOver
        {
            get { return _isGameOver; }
        }

        public void End()
        {
            _isGameOver = true;
        }


    }
}
