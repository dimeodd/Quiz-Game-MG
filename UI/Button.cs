using QuizGameMG.Engine.Objects;
using QuizGameMG.Engine.Objects.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuizGameMG.UI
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
                try
                {
                    if (_downButton == null)
                        return this;

                    if (_downButton.Enabled)
                        return _downButton;
                    else
                        return _downButton.DownButton;
                }
                catch
                {
                    return this;
                }
            }
        }

        public virtual Button UpButton
        {
            set => _upButton = value;
            get
            {
                try
                {
                    if (_upButton == null)
                        return this;

                    if (_upButton.Enabled)
                        return _upButton;
                    else
                        return _upButton.UpButton;
                }
                catch
                {
                    return this;
                }
            }
        }

        public virtual Button LeftButton
        {
            set => _leftButton = value;
            get
            {
                try
                {
                    if (_leftButton == null)
                        return this;

                    if (_leftButton.Enabled)
                        return _leftButton;
                    else
                        return _leftButton.LeftButton;
                }
                catch
                {
                    return this;
                }
            }
        }

        public virtual Button RightButton
        {
            set => _rightButton = value;
            get
            {
                try
                {
                    if (_rightButton == null)
                        return this;

                    if (_rightButton.Enabled)
                        return _rightButton;
                    else
                        return _rightButton.RightButton;
                }
                catch
                {
                    return this;
                }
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
            var color = _isSelected ? Color.White : Color.Gray;
            spriteBatch.Draw(_texture, Position, _texture.Bounds, color);
            spriteBatch.DrawString(_font, _text, Position + _textPosition, Color.White);
        }
    }
}
