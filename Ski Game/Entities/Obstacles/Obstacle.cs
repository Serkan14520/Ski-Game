using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Ski_Game.Core;
using Ski_Game.Extensions;
using System;
using System.Collections.Generic;
namespace Ski_Game.Entities.Obstacles
{
    public abstract class Obstacle
    {
        private const float OBSTACLE_SCALE = 1.0f;

        protected readonly Texture2D _texture;
        protected Vector2 _position;

        public bool HasHit { get; protected set; }

        protected Obstacle(Texture2D texture, Vector2 startPosition)
        {
            _texture = texture;
            _position = startPosition;
        }

        public Vector2 Position => _position;
        public float Width => _texture.Width * OBSTACLE_SCALE;
        public float Height => _texture.Height * OBSTACLE_SCALE;


        public abstract int Points { get; }

        public bool IsAvoided => !HasHit && Position.Y + Height < 0;



        public Rectangle Bounds
        {
            get
            {
                int left = (int)Math.Floor(Position.X);
                int top = (int)Math.Floor(Position.Y);
                int right = (int)Math.Ceiling(Position.X + Width);
                int bottom = (int)Math.Ceiling(Position.Y + Height);
                return new Rectangle(left, top, right - left, bottom - top);
            }
        }

        public virtual void Update(GameTime gameTime, float worldSpeed)
        {
            _position.Y -= worldSpeed * (float)gameTime.ElapsedGameTime.TotalSeconds;
        }


        public abstract void OnHit(Skier skier, Session session);




        public void Draw(SpriteBatch spriteBatch)
        {
            spriteBatch.Draw(_texture, _position, OBSTACLE_SCALE);
        }
    }
}