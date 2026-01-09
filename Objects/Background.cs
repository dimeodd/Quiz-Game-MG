using GuessWordMG.Engine.Objects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GuessWordMG.Objects
{
    internal class Background : BaseGameObject
    {
        public Background(Texture2D texture)
        {
            _texture = texture;
        }
    }
}
