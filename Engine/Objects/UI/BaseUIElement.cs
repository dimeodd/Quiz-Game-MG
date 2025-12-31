using Microsoft.Xna.Framework.Graphics;
using GuessWordMG.Engine.Objects;
using GuessWordMG.Engine.Objects.Collisions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GuessWordMG.Engine.Objects.UI
{
    public class BaseUIElement : BaseGameObject
    {
        private BaseUIElement _parent;
        private List<BaseUIElement> _childrens = new List<BaseUIElement>();
        private int _width, _height;

        public bool Enabled { get; set; } = true;

        public override int Width => _width;
        public override int Height => _height;

        public override Vector2 Position
        {
            set
            {
                var deltaPos = value - base.Position;
                base.Position = value;

                foreach (var element in _childrens)
                {
                    element.Position += deltaPos;
                }
            }
        }

        public List<BaseUIElement> Childrens => _childrens;

        public BaseUIElement(int width, int height)
        {
            zIndex = 100;

            _width = width;
            _height = height;

            AddBoundingBox(new BoundingBox(new Vector2(), width, height));
        }

        public virtual void Select() { }
        public virtual void Unselect() { }


        public event EventHandler OnMouseEnter;
        public event EventHandler OnMouseLeave;

        public void AddChildren(BaseUIElement element)
        {
            element._parent = this;
            element.Position += Position;
            element.zIndex = zIndex + 1;
            _childrens.Add(element);

            _childrens.Sort((x, y) => x.zIndex.CompareTo(y.zIndex));
        }

        public void AddChildrens(IEnumerable<BaseUIElement> elements)
        {
            foreach (var element in elements)
            {
                element._parent = this;
                element.Position += Position;
                element.zIndex++;
                _childrens.Add(element);
            }

            //Descending sort
            _childrens.Sort((x, y) => (-x.zIndex).CompareTo(-y.zIndex));
        }

        public BaseUIElement GetElementFromPos(Vector2 pos)
        {
            if (_childrens.Count == 0)
                return this;

            var pointCollisions = new PointAABBCollisionDetector<BaseUIElement>(_childrens);

            BaseUIElement element = null;
            pointCollisions.DetectCollisions(pos, x =>
            {
                if (element == null && x.Enabled)
                    element = x.GetElementFromPos(pos);
            });

            if (element == null)
                element = this;

            return element;
        }

        public override void Render(SpriteBatch spriteBatch)
        {
            foreach (var element in _childrens)
            {
                if (element.Enabled)
                    element.Render(spriteBatch);
            }
        }


        public override void RenderBoundingBox(SpriteBatch spriteBatch)
        {
            if (!Enabled)
                return;

            base.RenderBoundingBox(spriteBatch);
        }
    }
}
