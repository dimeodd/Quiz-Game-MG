using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

namespace QuizGameMG.UI
{
    internal class LetterButton : Button
    {

        public LetterButton(Texture2D texture, SpriteFont font) : base(texture, font)
        {
        }

        public override void Render(SpriteBatch spriteBatch)
        {
            var color = Color.White;
            var offset = new Vector2();
            if (_isSelected)
            {
                color = Color.Gray;
                offset = new Vector2(0, 3);
            }

            spriteBatch.Draw(_texture, offset + Position, _texture.Bounds, color);
            spriteBatch.DrawString(_font, _text, offset + Position + _textPosition, Color.White);
        }
    }
}
