using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GuessWordMG.Engine.Objects.Collisions
{
    public class BoundingBox
    {
        public Vector2 Position { get; set; }
        public float Width { get; set; }
        public float Height { get; set; }

        public Rectangle Rectangle => new Rectangle((int)Position.X, (int)Position.Y, (int)Width, (int)Height);

        public BoundingBox(Vector2 position, float width, float height)
        {
            Position = position;
            Width = width;
            Height = height;
        }

        public BoundingBox(int posX, int posY, float width, float height) : this(new Vector2(posX, posY), width, height) { }

        public bool CollideWith(BoundingBox otherBB)
        {
            if (Position.X < otherBB.Position.X + otherBB.Width
                && Position.X + Width > otherBB.Position.X
                && Position.Y < otherBB.Position.Y + otherBB.Height
                && Position.Y + Height > otherBB.Position.Y
                )
            {
                return true;
            }

            return false;
        }

    }
}
