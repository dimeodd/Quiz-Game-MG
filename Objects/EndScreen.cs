using GuessWordMG.Engine.Objects.UI;
using GuessWordMG.Levels;
using GuessWordMG.States.Gameplay;
using GuessWordMG.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Formats.Asn1.AsnWriter;

namespace GuessWordMG.Objects
{
    public class EndScreen : ColoredRect
    {
        private TextObject _wordText;
        private TextObject _scoreText;
        private TextObject _recordText;
        private TextObject _progressText;

        public EndScreen(string header, Button[] buttons, SpriteFont headerFont, SpriteFont standartFont, Color color, int width, int height) : base(color, width, height)
        {
            var offsetY = 120;
            var offsetX = Width / 2 + 40;

            var gameOverText = GetText(header, headerFont, offsetY);
            offsetY += gameOverText.Height + 10;
            AddChildren(gameOverText);

            for (int i = 0; i < buttons.Length; i++)
            {
                buttons[i].Position = new Vector2((Width - buttons[i].Width) / 2f, offsetY);
                offsetY += GameplayState.WORD_SPACING;
            }
            AddChildrens(buttons);

            _wordText = GetText(Resources.Resources.word, standartFont, offsetY);
            _wordText.Position = new Vector2(offsetX - _wordText.Width, offsetY);
            offsetY += GameplayState.WORD_SMALL_SPACING;

            _scoreText = GetText(Resources.Resources.score, standartFont, offsetY);
            _scoreText.Position = new Vector2(offsetX - _scoreText.Width, offsetY);
            offsetY += GameplayState.WORD_SMALL_SPACING;

            _recordText = GetText(Resources.Resources.record, standartFont, offsetY);
            _recordText.Position = new Vector2(offsetX - _recordText.Width, offsetY);
            offsetY += GameplayState.WORD_SMALL_SPACING;

            _progressText = GetText(Resources.Resources.progress, standartFont, offsetY);
            _progressText.Position = new Vector2(offsetX - _progressText.Width, offsetY);

            AddChildrens(new BaseUIElement[]{
                _wordText,
                _scoreText,
                _recordText,
                _progressText
            });
        }

        public void SetData(string word, string score, int record, string progress)
        {
            _wordText.Text = string.Format(Resources.Resources.word, word);
            _scoreText.Text = string.Format(Resources.Resources.score, score);
            _recordText.Text = string.Format(Resources.Resources.record, record);
            _progressText.Text = string.Format(Resources.Resources.progress, progress);
        }

        private TextObject GetText(string text, SpriteFont font, int posY)
        {
            var textObject = new TextObject(font);
            textObject.Text = text;
            textObject.Position = new Vector2((Width - textObject.Width) / 2f, posY);
            return textObject;
        }
    }
}
