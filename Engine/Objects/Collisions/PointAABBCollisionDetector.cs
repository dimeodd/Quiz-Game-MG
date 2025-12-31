using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GuessWordMG.Engine.Objects.Collisions
{
    public class PointAABBCollisionDetector<A>
        where A : BaseGameObject
    {
        private List<A> _passiveObjects;

        public PointAABBCollisionDetector(List<A> passiveObjects)
        {
            _passiveObjects = passiveObjects;
        }

        public void DetectCollisions(Vector2 pos, Action<A> collisionHandler)
        {
            foreach (var passiveBB in _passiveObjects)
            {
                if (DetectCollision(passiveBB, pos))
                {
                    collisionHandler(passiveBB);
                }
            }
        }

        private bool DetectCollision(A passiveBB, Vector2 p)
        {
            foreach (var item in passiveBB.BoundingBoxes)
            {
                if (DetectCollision(p, item))
                {
                    return true;
                }
            }
            return false;
        }

        private bool DetectCollision(Vector2 p, BoundingBox bb)
        {
            if (p.X > bb.Position.X
                && p.X < bb.Position.X + bb.Width
                && p.Y > bb.Position.Y
                && p.Y < bb.Position.Y + bb.Height)
            {
                return true;
            }
            return false;
        }
    }
}
