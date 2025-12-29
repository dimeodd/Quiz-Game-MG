using QuizGameMG.Engine.Objects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuizGameMG.Objects
{
    internal class TextObject : BaseTextObject
    {
        public TextObject(SpriteFont font)
        {
            _font = font;
        }
    }
}
