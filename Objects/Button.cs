using QuizGameMG.Engine.Objects;
using QuizGameMG.Engine.Objects.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuizGameMG.Objects
{
    public class Button : BaseUIElement
    {
        private SpriteFont _font;
        private string _text;

        private Vector2 _textPosition;
        private bool _isSelected;

        private Button _upButton;
        private Button _downButton;
        private Button _leftButton;
        private Button _rightButton;

        #region ButtonNavigation
        public Button DownButton
        {
            get
            {
                if (_downButton == null)
                    return this;

                return _downButton;
            }
            set => _downButton = value;
        }

        public Button UpButton
        {
            get
            {
                if (_upButton == null)
                    return this;

                return _upButton;
            }
            set => _upButton = value;
        }

        #endregion ButtonNavigation

        public string Text
        {
            get => _text;
            set
            {
                _text = value;
                var textSize = _font.MeasureString(_text);
                _textPosition = new Vector2(
                    (_texture.Width - (int)textSize.X) / 2,
                    (_texture.Height - (int)textSize.Y) / 2
                    );
            }
        }

        public Button(Texture2D texture, SpriteFont font) : base(texture)
        {
            _font = font;
        }

        public override void Select()
        {
            _isSelected = true;
        }
        public override void Unselect()
        {
            _isSelected = false;
        }

        public override void Render(SpriteBatch spriteBatch)
        {
            var color = _isSelected ? Color.White : Color.Gray;
            spriteBatch.Draw(_texture, Position, _texture.Bounds, color);
            spriteBatch.DrawString(_font, _text, Position + _textPosition, Color.White);
        }
    }
}
