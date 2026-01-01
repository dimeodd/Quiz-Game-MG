using GuessWordMG.Engine.Input;
using GuessWordMG.Engine.Objects.UI;
using GuessWordMG.Engine.States;
using GuessWordMG.Levels;
using GuessWordMG.Objects;
using GuessWordMG.Objects.Data;
using GuessWordMG.Objects.Save;
using GuessWordMG.States.Splash;
using GuessWordMG.UI;
using System;
using System.Collections.Generic;
using System.Diagnostics.Metrics;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;
using static System.Formats.Asn1.AsnWriter;

namespace GuessWordMG.States.Gameplay
{
    public class GameplayState : BaseGameState
    {
        public const int WORD_SPACING = 60;
        public const int WORD_SMALL_SPACING = 30;

        private const int NB_TRIES = 10;
        private const int GRID_WIDTH = 7;
        private const int GRID_SPACE = 6;
        private const string ButtonTexture = "images/button1";
        private const string SquareButtonTexture = "images/button_square";
        private const string LetterFontName = "fonts/letters";
        private const string MenuFontName = "fonts/menuFont";

        private SpriteFont _headerFont;
        private SpriteFont _standartFont;
        private Texture2D _squareButtonTexture;

        //
        //private readonly int _seed;
        //private int _levelNb;
        private LevelReader _levelReader;
        private BaseUIElement _canvas;
        private BaseUIElement _currentButton;

        private BaseUIElement _alphabet;
        private EndScreen _gameCompleteScreen;
        private EndScreen _gameOverScreen;
        private EndScreen _winScreen;
        private TextObject _scoreCounterText;
        private TextObject _tryCounterText;
        private TextObject _theWordText;

        //Resetable variables
        private string _currentWord;
        private int _score;
        private int _tryLeft;
        private SaveData _save;
        private List<Button> _letterButtons = new List<Button>();
        protected List<char> _selectedLetters = new List<char>();

        public GameplayState(SaveData save)
        {
            _save = save;
            if (_save.TryLeft < 1)
                _save.TryLeft = NB_TRIES;
        }

        public override void LoadContent()
        {
            _levelReader = new LevelReader(_save.Seed);
            _standartFont = LoadFont(MenuFontName);
            _headerFont = LoadFont(LetterFontName);
            _squareButtonTexture = LoadTexture(SquareButtonTexture);

            _tryCounterText = new TextObject(_standartFont);
            _tryCounterText.Position = new Vector2(_viewportWidth - 200, 10);
            AddGameObject(_tryCounterText);

            _scoreCounterText = new TextObject(_standartFont);
            _scoreCounterText.Position = new Vector2(10, 10);
            AddGameObject(_scoreCounterText);

            _theWordText = new TextObject(_headerFont);
            _theWordText.Position = new Vector2(0, 60);
            AddGameObject(_theWordText);

            _alphabet = CreateLetters();
            AddGameObject(_alphabet);

            _winScreen = CreateWinScreen();
            _winScreen.Enabled = false;
            AddGameObject(_winScreen);

            _gameOverScreen = CreateGameOverScreen();
            _gameOverScreen.Enabled = false;
            AddGameObject(_gameOverScreen);

            _gameCompleteScreen = CreateGameCompleteScreen();
            _gameCompleteScreen.Enabled = false;
            AddGameObject(_gameCompleteScreen);

            Reset();
        }

        private void SetScore(int v)
        {
            _scoreCounterText.Text = string.Format(Resources.Resources.score, v);
        }

        private void SetTryCount(int tryCount)
        {
            _tryCounterText.Text = string.Format(Resources.Resources.tries_left, tryCount);
        }

        private BaseUIElement CreateLetters()
        {
            var ownerCanvas = new BaseUIElement(1, 1);
            ownerCanvas.Position = new Vector2(30, 200);
            ownerCanvas.OnObjectChanged += _canvas_OnObjectChanged;

            for (int i = 0, iMax = 26; i < iMax; i++)
            {
                var x = i % GRID_WIDTH;
                var y = i / GRID_WIDTH;
                var letter = (int)'A' + i;

                var button = new Button(_squareButtonTexture, _headerFont);
                button.Position = new Vector2(x * (button.Width + GRID_SPACE), y * (button.Height + GRID_SPACE));
                button.Text = ((char)letter).ToString();
                button.OnClick += _button_OnClick;
                button.OnObjectChanged += _button_OnObjectChanged;
                _letterButtons.Add(button);
            }
            ownerCanvas.AddChildrens(_letterButtons);

            return ownerCanvas;
        }

        private void LinkButtons()
        {
            var yMax = _letterButtons.Count / GRID_WIDTH + (_letterButtons.Count % GRID_WIDTH > 0 ? 1 : 0);

            for (int i = 0; i < _letterButtons.Count; i++)
            {
                if (!_letterButtons[i].Enabled)
                    continue;

                _letterButtons[i].LeftButton = GetLeftButton(i);
                _letterButtons[i].RightButton = GetRightButton(i);
                _letterButtons[i].UpButton = GetUpButton(i);
                _letterButtons[i].DownButton = GetDownButton(i);
            }

            Button GetUpButton(int sourceIndex)
            {
                var sx = sourceIndex % GRID_WIDTH;
                var sy = sourceIndex / GRID_WIDTH;

                if (sy == 0)
                    return null;

                for (var y = sy - 1; y >= 0; y--)
                {
                    for (var i = 0; i < GRID_WIDTH; i++)
                    {
                        var leftX = sx - i;
                        var rightX = sx + i;

                        var button = GetButton(leftX, y);
                        if (button != null)
                            return button;

                        button = GetButton(rightX, y);
                        if (button != null)
                            return button;
                    }
                }

                return null;
            }

            Button GetDownButton(int sourceIndex)
            {
                var sx = sourceIndex % GRID_WIDTH;
                var sy = sourceIndex / GRID_WIDTH;

                if (sy == yMax - 1)
                    return null;

                for (var y = sy + 1; y < yMax; y++)
                {
                    for (var i = 0; i < GRID_WIDTH; i++)
                    {
                        var leftX = sx - i;
                        var rightX = sx + i;

                        var button = GetButton(leftX, y);
                        if (button != null)
                            return button;

                        button = GetButton(rightX, y);
                        if (button != null)
                            return button;
                    }
                }
                return null;
            }

            Button GetRightButton(int sourceIndex)
            {
                var sx = sourceIndex % GRID_WIDTH;
                var sy = sourceIndex / GRID_WIDTH;

                if (sx == GRID_WIDTH - 1)
                    return null;

                for (var x = sx + 1; x < GRID_WIDTH; x++)
                {
                    var button = GetButton(x, sy);
                    if (button != null)
                        return button;
                }
                for (var x = sx + 1; x < GRID_WIDTH; x++)
                {
                    for (var i = 0; i < yMax; i++)
                    {
                        var upY = sy - i;
                        var downY = sy + i;

                        var button = GetButton(x, upY);
                        if (button != null)
                            return button;

                        button = GetButton(x, downY);
                        if (button != null)
                            return button;
                    }
                }
                return null;
            }

            Button GetLeftButton(int sourceIndex)
            {
                var sx = sourceIndex % GRID_WIDTH;
                var sy = sourceIndex / GRID_WIDTH;

                if (sx == 0)
                    return null;

                for (var x = sx - 1; x >= 0; x--)
                {
                    var button = GetButton(x, sy);
                    if (button != null)
                        return button;
                }
                for (var x = sx - 1; x >= 0; x--)
                {
                    for (var i = 0; i < yMax; i++)
                    {
                        var upY = sy - i;
                        var downY = sy + i;

                        var button = GetButton(x, upY);
                        if (button != null)
                            return button;

                        button = GetButton(x, downY);
                        if (button != null)
                            return button;
                    }
                }
                return null;
            }

            Button GetButton(int x, int y)
            {
                var index = GRID_WIDTH * y + x;
                if (index >= _letterButtons.Count || index < 0
                    || x >= GRID_WIDTH || x < 0)
                    return null;

                var button = _letterButtons[index];
                if (!button.Enabled)
                    return null;

                return button;
            }
        }

        private EndScreen CreateWinScreen()
        {
            var buttonTex = LoadTexture(ButtonTexture);

            var button1 = new Button(buttonTex, _standartFont);
            button1.Text = Resources.Resources.contunue;
            button1.OnObjectChanged += _button_OnObjectChanged;
            button1.OnClick += (_, _) => Reset();

            var button2 = new Button(buttonTex, _standartFont);
            button2.Text = "[PH] Main menu";
            button2.OnObjectChanged += _button_OnObjectChanged;
            button2.OnClick += (_, _) => SwitchState(new SplashState());

            button1.UpButton = button1.DownButton = button1.LeftButton = button1.RightButton
                = button2;
            button2.UpButton = button2.DownButton = button2.LeftButton = button2.RightButton
               = button1;

            var canvas = new EndScreen(Resources.Resources.level_complete,
                new[] { button1, button2 },
                _headerFont, _standartFont, new Color(0f, 0f, 0f, 0.4f), _viewportWidth, _viewportHeight);
            canvas.OnObjectChanged += _canvas_OnObjectChanged;

            return canvas;
        }

        private EndScreen CreateGameOverScreen()
        {
            var buttonTex = LoadTexture(ButtonTexture);
            var menuButton = new Button(buttonTex, _standartFont);
            menuButton.Text = "[PH] Main menu";
            menuButton.OnObjectChanged += _button_OnObjectChanged;
            menuButton.OnClick += (_, _) => SwitchState(new SplashState());

            var canvas = new EndScreen(Resources.Resources.game_over,
                new[] { menuButton },
                _headerFont, _standartFont, new Color(0f, 0f, 0f, 0.4f), _viewportWidth, _viewportHeight);
            canvas.OnObjectChanged += _canvas_OnObjectChanged;

            return canvas;
        }

        private EndScreen CreateGameCompleteScreen()
        {
            var buttonTex = LoadTexture(ButtonTexture);
            var menuButton = new Button(buttonTex, _standartFont);
            menuButton.Text = "[PH] Main menu";
            menuButton.OnObjectChanged += _button_OnObjectChanged;
            menuButton.OnClick += (_, _) => SwitchState(new SplashState());

            var canvas = new EndScreen(Resources.Resources.game_complete,
                new[] { menuButton },
                _headerFont, _standartFont, new Color(0f, 0f, 0f, 0.4f), _viewportWidth, _viewportHeight);
            canvas.OnObjectChanged += _canvas_OnObjectChanged;

            return canvas;
        }

        private void Reset()
        {
            foreach (var button in _letterButtons)
            {
                button.Enabled = true;
            }
            LinkButtons();

            GC.Collect();

            _selectedLetters = new List<char>();

            _tryLeft = NB_TRIES;
            _currentWord = _levelReader.LoadLevel(_save.LevelNb);

            LoadGame();

            UpdateUiWord();
            SetScore(_score);
            SetTryCount(_tryLeft);

            _winScreen.Enabled = _gameOverScreen.Enabled = false;
            SetCanvas(_alphabet);
        }

        private void SetCanvas(BaseUIElement canvas)
        {
            _canvas = canvas;
            _canvas.Enabled = true;
            SelectButton(_canvas.Childrens.First(x => x is Button & x.Enabled));
        }

        private void SelectButton(BaseUIElement button)
        {
            if (button != _currentButton)
            {
                _currentButton?.Unselect();
                _currentButton = button;
                _currentButton?.Select();
            }
        }

        private void _canvas_OnObjectChanged(object sender, BaseGameStateEvent e)
        {
            var ui = sender as BaseUIElement;
            switch (e)
            {
                case SplashEvent.SelectRight:
                case SplashEvent.SelectLeft:
                case SplashEvent.SelectUp:
                case SplashEvent.SelectDown:
                    var button = ui.Childrens.First(x => x is Button & x.Enabled);
                    SelectButton(button);
                    break;
            }
        }

        private void _button_OnClick(object sender, EventArgs e)
        {
            var button = sender as Button;
            var letter = button.Text.ToLower(System.Globalization.CultureInfo.InvariantCulture);

            button.Enabled = false;
            var enabledButton = new[] { button.RightButton, button.LeftButton, button.UpButton, button.DownButton }.First(x => x.Enabled);
            LinkButtons();
            SelectButton(enabledButton);

            CheckSelectedLetter(letter[0]);
        }

        private void CheckSelectedLetter(char letter)
        {
            _selectedLetters.Add(letter);
            if (!_currentWord.Contains(letter))
                _tryLeft--;

            UpdateUiWord();
            SetTryCount(_tryLeft);

            var notOpenedLettersNb = _currentWord.Where(x => !_selectedLetters.Contains(x)).Count();

            if (notOpenedLettersNb == 0)
                Win();
            else if (_tryLeft <= 0)
                GameOver();
        }

        private void Win()
        {
            _score += _tryLeft;
            SetScore(_score);

            _save.Score = _score;
            _save.LevelNb = _save.LevelNb + 1;
            _save.TryLeft = NB_TRIES;
            _save.OpenedChars = new char[0];
            SaveManager.Instance.TrySetSaveData(_save);

            var statistic = SaveManager.Instance.GetUserData();
            string scoreText = _score.ToString();
            if (_score > statistic.Record)
            {
                scoreText = _score + " " + Resources.Resources.new_record;
                statistic.Record = _score;
                SaveManager.Instance.TrySetUserData(statistic);
            }

            if (_save.LevelNb < _levelReader.Count)
            {
                _winScreen.SetData(_currentWord, scoreText, statistic.Record, $"{_save.LevelNb}/{_levelReader.Count}");
                SetCanvas(_winScreen);
            }
            else
            {
                _gameCompleteScreen.SetData(_currentWord, scoreText, statistic.Record, $"{_save.LevelNb}/{_levelReader.Count}");
                SetCanvas(_gameCompleteScreen);
            }
        }

        private void GameOver()
        {
            var levelNb = _save.LevelNb;
            var statistic = SaveManager.Instance.GetUserData();
            SaveManager.Instance.DeleteSave();
            _save = SaveManager.Instance.NewSave();

            _gameOverScreen.SetData(_currentWord, _score.ToString(), statistic.Record, $"{levelNb}/{_levelReader.Count}");
            SetCanvas(_gameOverScreen);
        }

        private void SaveGame()
        {
            _save.Score = _score;
            _save.TryLeft = _tryLeft;
            _save.OpenedChars = _selectedLetters.ToArray();
            SaveManager.Instance.TrySetSaveData(_save);
        }
        private void LoadGame()
        {
            if (0 < _save.TryLeft && _save.TryLeft < NB_TRIES)
            {
                _score = _save.Score;
                _tryLeft = _save.TryLeft;
                _selectedLetters = _save.OpenedChars.ToList();

                foreach (var button in _letterButtons)
                {
                    var letter = button.Text.ToLower(CultureInfo.InvariantCulture)[0];
                    if (_selectedLetters.Contains(letter))
                    {
                        button.Enabled = false;
                    }
                }
                LinkButtons();
            }
        }

        private void UpdateUiWord()
        {
            var sb = new StringBuilder(32);

            for (int i = 0; i < _currentWord.Length; i++)
            {
                if (_selectedLetters.Contains(_currentWord[i]))
                    sb.Append(_currentWord[i]);
                else
                    sb.Append('_');

                if (i < _currentWord.Length - 1)
                    sb.Append(' ');
            }

            _theWordText.Text = sb.ToString();

            var textWidth = _theWordText.Width;
            var posX = (_viewportWidth - textWidth) / 2;
            _theWordText.Position = new Vector2(posX, _theWordText.Position.Y);
        }

        private void _button_OnObjectChanged(object sender, BaseGameStateEvent e)
        {
            var button = sender as Button;
            switch (e)
            {
                case SplashEvent.Click:
                    button.PerformClick();
                    break;

                case SplashEvent.SelectRight:
                    var rightButton = button.RightButton;
                    SelectButton(rightButton);
                    break;

                case SplashEvent.SelectLeft:
                    var leftButton = button.LeftButton;
                    SelectButton(leftButton);
                    break;

                case SplashEvent.SelectUp:
                    var upButton = button.UpButton;
                    SelectButton(upButton);
                    break;

                case SplashEvent.SelectDown:
                    var downButton = button.DownButton;
                    SelectButton(downButton);
                    break;
            }
        }

        public override void HandleInput(GameTime gameTime)
        {
            InputManager.GetCommands(x =>
            {
                if (x is UICommand.MoveDown)
                {
                    _currentButton.SendEvent(new SplashEvent.SelectDown());
                }
                else if (x is UICommand.MoveUp)
                {
                    _currentButton.SendEvent(new SplashEvent.SelectUp());
                }
                else if (x is UICommand.MoveLeft)
                {
                    _currentButton.SendEvent(new SplashEvent.SelectLeft());
                }
                else if (x is UICommand.MoveRight)
                {
                    _currentButton.SendEvent(new SplashEvent.SelectRight());
                }

                if (x is UICommand.Accept)
                {
                    _currentButton.SendEvent(new SplashEvent.Click());
                }

                if (x is UICommand.Back)
                {
                    SaveGame();
                    SwitchState(new SplashState());
                }

                if (x is UICommand.MousePress c)
                {
                    var element = _canvas.GetElementFromPos(c.Position);
                    SelectButton(element);
                    element?.SendEvent(new SplashEvent.Click());
                }

                if (x is UICommand.MoveMouse e)
                {
                    var element = _canvas.GetElementFromPos(e.Position);
                    SelectButton(element);
                }
            });
        }

        protected override void SetInputManager()
        {
            InputManager = new InputManager(new UIMapper());
        }
    }
}
