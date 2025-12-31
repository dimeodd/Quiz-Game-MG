using GuessWordMG.Engine.States;
using GuessWordMG.Engine.Objects.Collisions;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;

namespace GuessWordMG.Engine.Objects
{
    public class BaseGameObject
    {
        protected Texture2D _texture;
        private Texture2D _boundingBoxTexture;

        private Vector2 _position = Vector2.One;
        protected List<BoundingBox> _boundingBoxes = new List<BoundingBox>();

        protected float _angle;
        protected Vector2 _direction;

        public int zIndex;
        public event EventHandler<BaseGameStateEvent> OnObjectChanged;

        public bool Destroyed { get; private set; }

        public virtual int Width => _texture.Width;
        public virtual int Height => _texture.Height;

        public virtual Vector2 Position
        {
            get => _position;
            set
            {
                var deltaPos = value - _position;
                _position = value;

                foreach (var bb in BoundingBoxes)
                {
                    bb.Position += deltaPos;
                }
            }
        }
        protected Vector2 CalculateDirection(float angleOffset = 0f)
        {
            _direction = new Vector2(MathF.Cos(_angle - angleOffset), MathF.Sin(_angle - angleOffset));
            _direction.Normalize();
            return _direction;
        }

        public List<BoundingBox> BoundingBoxes => _boundingBoxes;

        public virtual void OnNotify(BaseGameStateEvent gameEvent) { }

        public virtual void Render(SpriteBatch spriteBatch)
        {
            spriteBatch.Draw(_texture, _position, Color.White);
        }

        public virtual void RenderBoundingBox(SpriteBatch spriteBatch)
        {
            if (_boundingBoxTexture == null)
            {
                _boundingBoxTexture = CreateEmptyTexture(spriteBatch.GraphicsDevice);
            }

            foreach (var bb in _boundingBoxes)
            {
                spriteBatch.Draw(_boundingBoxTexture, bb.Rectangle, Color.Red);
            }
        }

        public void Destroy()
        {
            Destroyed = true;
        }

        public void SendEvent(BaseGameStateEvent e)
        {
            OnObjectChanged?.Invoke(this, e);
        }

        public void AddBoundingBox(BoundingBox bb)
        {
            _boundingBoxes.Add(bb);
        }

        protected static Texture2D CreateEmptyTexture(GraphicsDevice graphicsDevice)
        {
            var texture = new Texture2D(graphicsDevice, 1, 1);
            texture.SetData<Color>(new Color[] { Color.White });
            return texture;
        }
    }
}