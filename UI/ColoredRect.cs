using GuessWordMG.Engine.Objects.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GuessWordMG.UI
{
    public class ColoredRect : BaseUIElement
    {
        private Color _color;

        public ColoredRect(Color color, int width, int height) : base(width, height)
        {
            _color = color;
        }

        public override void Render(SpriteBatch spriteBatch)
        {
            if (!Enabled)
                return;

            if (_texture == null)
            {
                _texture = CreateEmptyTexture(spriteBatch.GraphicsDevice);
            }
            spriteBatch.Draw(_texture, new Rectangle((int)Position.X, (int)Position.Y, Width, Height), _color);

            base.Render(spriteBatch);
        }
    }
}
