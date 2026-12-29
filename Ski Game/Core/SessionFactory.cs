using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Ski_Game.Entities;
using Ski_Game.Entities.Obstacles;
using Ski_Game.Input;

namespace Ski_Game.Core
{
    public class SessionFactory
    {
        private readonly Texture2D _skierTexture;
        private readonly Texture2D _stumpTexture;
        private readonly Texture2D _snowmanTexture;
        private readonly Texture2D _rockTexture;
        private readonly int _screenWidth;
        private readonly int _screenHeight;

        public SessionFactory(Texture2D skierTexture, Texture2D stumpTexture, Texture2D snowmanTexture,
                              Texture2D rockTexture, int screenWidth, int screenHeight)
        {
            _skierTexture = skierTexture;
            _stumpTexture = stumpTexture;
            _snowmanTexture = snowmanTexture;
            _rockTexture = rockTexture;
            _screenWidth = screenWidth;
            _screenHeight = screenHeight;
        }

        public Session Create(GameMode mode)
        {
            List<Skier> skiers = new List<Skier>();

            float firstX = mode == GameMode.Solo ? _screenWidth / 2f : _screenWidth / 3f;
            skiers.Add(new Skier(_skierTexture, new Vector2(firstX, _screenHeight / 3f),
                new Controls(Keys.Left, Keys.Right, Keys.Up, Keys.Down), _screenWidth, _screenHeight));

            if (mode == GameMode.Duo)
            {
                skiers.Add(new Skier(_skierTexture, new Vector2(_screenWidth * 2f / 3f, _screenHeight / 3f),
                    new Controls(Keys.Q, Keys.D, Keys.Z, Keys.S), _screenWidth, _screenHeight));
            }

            SpawnObjects spawner = new SpawnObjects(_stumpTexture, _snowmanTexture, _rockTexture, _screenWidth, _screenHeight);

            return new Session(new List<Obstacle>(), skiers, new Score(), new Collision(), spawner);
        }
    }
}