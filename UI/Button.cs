using GuessWordMG.Engine.Objects;
using GuessWordMG.Engine.Objects.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GuessWordMG.UI
{
    public class Button : BaseUIElement
    {
        protected SpriteFont _font;
        protected string _text;

        protected Vector2 _textPosition;
        protected bool _isSelected;

        protected Button _upButton;
        protected Button _downButton;
        protected Button _leftButton;
        protected Button _rightButton;

        public event EventHandler OnClick;

        #region ButtonNavigation
        public virtual Button DownButton
        {
            set => _downButton = value;
            get
            {
                if (_downButton == null)
                    return this;

                var button = this;
                var overflowProtect = 100;
                while (overflowProtect > 0)
                {
                    button = button._downButton;
                    overflowProtect--;

                    if (button.Enabled)
                        return button;
                }
                return this;
            }
        }

        public virtual Button UpButton
        {
            set => _upButton = value;
            get
            {
                if (_upButton == null)
                    return this;

                var button = this;
                var overflowProtect = 100;
                while (overflowProtect > 0)
                {
                    button = button._upButton;
                    overflowProtect--;

                    if (button.Enabled)
                        return button;
                }
                return this;
            }
        }

        public virtual Button LeftButton
        {
            set => _leftButton = value;
            get
            {
                if (_leftButton == null)
                    return this;

                var button = this;
                var overflowProtect = 100;
                while (overflowProtect > 0)
                {
                    button = button._leftButton;
                    overflowProtect--;

                    if (button.Enabled)
                        return button;
                }
                return this;
            }
        }

        public virtual Button RightButton
        {
            set => _rightButton = value;
            get
            {
                if (_rightButton == null)
                    return this;

                var button = this;
                var overflowProtect = 100;
                while (overflowProtect > 0)
                {
                    button = button._rightButton;
                    overflowProtect--;

                    if (button.Enabled)
                        return button;
                }
                return this;
            }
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
                    (_texture.Width - (int)textSize.X + _font.Spacing) / 2,
                    (_texture.Height - (int)textSize.Y) / 2
                    );
            }
        }

        public Button(Texture2D texture, SpriteFont font) : base(texture.Width, texture.Height)
        {
            _texture = texture;
            _font = font;
        }


        public void PerformClick()
        {
            OnClick?.Invoke(this, EventArgs.Empty);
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
            var color = new Color(0.65f, 0.65f, 0.65f);
            var fontColor = new Color(0.9f, 0.9f, 0.9f);
            var offset = new Vector2();
            if (_isSelected)
            {
                color = Color.White;
                fontColor = Color.LightGoldenrodYellow;
                offset = new Vector2(0, -3);
            }

            spriteBatch.Draw(_texture, offset + Position, _texture.Bounds, color);
            spriteBatch.DrawString(_font, _text, offset + Position + _textPosition, fontColor);
        }
    }
}
