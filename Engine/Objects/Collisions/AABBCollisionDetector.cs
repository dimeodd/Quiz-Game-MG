using GuessWordMG.Engine.Objects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace GuessWordMG.Engine.Objects.Collisions
{
    public class AABBCollisionDetector<P, A>
        where P : BaseGameObject
        where A : BaseGameObject
    {
        private List<P> _passiveObjects;

        public AABBCollisionDetector(List<P> passiveObjects)
        {
            _passiveObjects = passiveObjects;
        }

        public void DetectCollisions(A activeObject, Action<P, A> collisionHandler)
        {
            foreach (var passiveObject in _passiveObjects)
            {
                if (DetectCollision(passiveObject, activeObject))
                {
                    collisionHandler(passiveObject, activeObject);
                }
            }
        }

        public void DetectCollisionsList(IEnumerable<A> activeObjects, Action<P, A> collisionHandler)
        {
            foreach (var activeObject in activeObjects)
            {
                foreach (var passiveObject in _passiveObjects)
                {
                    if (DetectCollision(passiveObject, activeObject))
                    {
                        collisionHandler(passiveObject, activeObject);
                    }
                }
            }
        }

        private bool DetectCollision(P passiveObject, A activeObject)
        {
            foreach (var passiveBB in passiveObject.BoundingBoxes)
            {
                foreach (var activeBB in activeObject.BoundingBoxes)
                {
                    if (passiveBB.CollideWith(activeBB))
                    {
                        return true;
                    }

                }
            }

            return false;
        }
    }
}
