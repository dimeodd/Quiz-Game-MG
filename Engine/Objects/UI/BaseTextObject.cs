using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GuessWordMG.Engine.Objects.UI
{
    public abstract class BaseTextObject : BaseUIElement
    {
        protected SpriteFont _font;

        protected BaseTextObject() : base(1, 1) { }

        public string Text { get; set; } = string.Empty;

        public Vector2 Size => _font.MeasureString(Text);

        public override int Width => (int)Size.X;
        public override int Height => (int)Size.Y;

        public override void Render(SpriteBatch spriteBatch)
        {
            spriteBatch.DrawString(_font, Text, Position, Color.White);
        }
    }
}
