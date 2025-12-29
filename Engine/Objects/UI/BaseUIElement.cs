using Microsoft.Xna.Framework.Graphics;
using QuizGameMG.Engine.Objects;
using QuizGameMG.Engine.Objects.Collisions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuizGameMG.Engine.Objects.UI
{
    public class BaseUIElement : BaseGameObject
    {
        private BaseUIElement _parent;
        private List<BaseUIElement> _childrens = new List<BaseUIElement>();
        private int _width, _height;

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

        public BaseUIElement(Texture2D texture) : this(texture.Width, texture.Height)
        {
            _texture = texture;
        }

        public virtual void Select() { }
        public virtual void Unselect() { }


        public event EventHandler OnClick;
        public event EventHandler OnMouseEnter;
        public event EventHandler OnMouseLeave;

        public void PerformClick()
        {
            OnClick?.Invoke(this, EventArgs.Empty);
        }

        public void AddChildren(BaseUIElement element)
        {
            element._parent = this;
            element.Position += Position;
            element.zIndex++;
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
                if (element == null)
                    element = x.GetElementFromPos(pos);
            });

            if (element == null)
                element = this;

            return element;
        }

        public override void Render(SpriteBatch spriteBatch)
        {
            if (_texture == null)
            {
                _texture = CreateEmptyTexture(spriteBatch.GraphicsDevice);
            }
            spriteBatch.Draw(_texture, new Rectangle((int)Position.X, (int)Position.Y, _width, _height), Color.White);

            foreach (var element in _childrens)
            {
                element.Render(spriteBatch);
            }
        }
    }
}
