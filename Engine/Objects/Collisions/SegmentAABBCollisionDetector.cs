using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GuessWordMG.Engine.Objects.Collisions
{
    public class SegmentAABBCollisionDetector<A>
        where A : BaseGameObject
    {
        private A _passiveObject;

        public SegmentAABBCollisionDetector(A passiveObject)
        {
            _passiveObject = passiveObject;
        }

        public void DetectCollision(Segment segment, Action<A> collisionHandler)
        {
            if (DetectCollision(_passiveObject, segment))
            {
                collisionHandler(_passiveObject);
            }
        }

        public void DetectCollisions(IEnumerable<Segment> segments, Action<A> collisionHandler)
        {
            foreach (var segment in segments)
            {
                if (DetectCollision(_passiveObject, segment))
                {
                    collisionHandler(_passiveObject);
                }
            }
        }

        private bool DetectCollision(A passiveObject, Segment segment)
        {
            foreach (var passiveBB in passiveObject.BoundingBoxes)
            {
                if (DetectCollision(segment.P1, passiveBB)
                    || DetectCollision(segment.P2, passiveBB))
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
