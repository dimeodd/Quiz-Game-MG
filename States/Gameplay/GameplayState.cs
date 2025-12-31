using GuessWordMG.Engine.Input;
using GuessWordMG.Engine.Objects.UI;
using GuessWordMG.Engine.States;
using GuessWordMG.Levels;
using GuessWordMG.States.Splash;
using GuessWordMG.UI;
using System;
using System.Collections.Generic;
using System.Diagnostics.Metrics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GuessWordMG.States.Gameplay
{
    public class GameplayState : BaseGameState
    {
        //less then 26
        private const int NB_TRIES = 10;
        private const int GRID_WIDTH = 7;
        private const int GRID_SPACE = 6;
        private const string buttonTexture = "images/button1";
        private const string SquareButtonTexture = "images/button_square";
        private const string letterFontName = "fonts/letters";
        private const string menuFontName = "fonts/menuFont";

        private SpriteFont _menuFont;
        private SpriteFont _letterFont;
        private Texture2D _squareButtonTexture;

        private readonly int _seed;
        private int _levelNb;
        private int _score;
        private LevelReader _levelReader;

        private BaseUIElement _pauseScreen;
        private BaseUIElement _gameOverScreen;
        private BaseUIElement _winScreen;
        private BaseUIElement _letterUI;
        private BaseUIElement _canvas;
        private BaseUIElement _currentButton;

        private TextObject _tryCounterText;
        private TextObject _scoreCounterText;
        private TextObject _theWordText;

        //Resetable variables
        private string _currentWord;
        private int _tryLeft;
        private List<Button> _letterButtons = new List<Button>();
        protected List<char> _selectedLetters = new List<char>();

        public GameplayState(int seed, int levelNb)
        {
            _seed = seed;
            _levelNb = levelNb;
        }

        public override void LoadContent()
        {
            _levelReader = new LevelReader(_seed);
            _menuFont = LoadFont(menuFontName);
            _letterFont = LoadFont(letterFontName);
            _squareButtonTexture = LoadTexture(SquareButtonTexture);

            _tryCounterText = new TextObject(_menuFont);
            _tryCounterText.Position = new Vector2(_viewportWidth - 200, 10);
            SetTryCount(NB_TRIES);
            AddGameObject(_tryCounterText);

            _scoreCounterText = new TextObject(_menuFont);
            _scoreCounterText.Position = new Vector2(10, 10);
            //SetScore(0);
            AddGameObject(_scoreCounterText);

            _theWordText = new TextObject(_letterFont);
            _theWordText.Position = new Vector2(0, 60);
            AddGameObject(_theWordText);

            _letterUI = CreateLetters();
            AddGameObject(_letterUI);

            _winScreen = CreateWinScreen();
            AddGameObject(_winScreen);

            Reset();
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

                var button = new Button(_squareButtonTexture, _letterFont);
                button.Position = new Vector2(x * (button.Width + GRID_SPACE), y * (button.Height + GRID_SPACE));
                button.Text = ((char)letter).ToString();
                button.OnClick += _button_OnClick;
                button.OnObjectChanged += _button_OnObjectChanged;
                _letterButtons.Add(button);
            }
            ownerCanvas.AddChildrens(_letterButtons);

            LinkButtons();

            return ownerCanvas;
        }

        private void LinkButtons()
        {
            for (int i = 0, iMax = _letterButtons.Count; i < iMax; i++)
            {
                var leftIndex = i - 1;
                var rightIndex = i + 1;
                var upIndex = i - GRID_WIDTH;
                var downIndex = i + GRID_WIDTH;

                var x = i % GRID_WIDTH;
                var y = i / GRID_WIDTH;
                var rowMaxWidth = Math.Min(GRID_WIDTH, iMax - GRID_WIDTH * y);
                var nextRowMaxWidth = Math.Min(GRID_WIDTH, iMax - GRID_WIDTH * (y + 1));

                if (i == 0)
                {
                    leftIndex = iMax - 1;
                }
                if (i == iMax - 1)
                {
                    rightIndex = 0;
                }
                if (i < GRID_WIDTH)
                {
                    if (--x < 0)
                        x = GRID_WIDTH - 1;

                    var lastRowWidth = iMax % GRID_WIDTH;
                    var maxRows = iMax / GRID_WIDTH;

                    if (lastRowWidth == 0 || x < lastRowWidth)
                        upIndex = GRID_WIDTH * maxRows + x;
                    else
                        upIndex = GRID_WIDTH * (maxRows - 1) + x;
                }
                if (downIndex >= iMax || x >= nextRowMaxWidth)
                {
                    if (++x >= GRID_WIDTH)
                        x = 0;

                    downIndex = x;
                }

                _letterButtons[i].LeftButton = _letterButtons[leftIndex];
                _letterButtons[i].RightButton = _letterButtons[rightIndex];
                _letterButtons[i].UpButton = _letterButtons[upIndex];
                _letterButtons[i].DownButton = _letterButtons[downIndex];
            }

            Button Get(int x, int y)
            {
                var index = GRID_WIDTH * y + x;
                if (index >= _letterButtons.Count)
                    return null;

                var button = _letterButtons[index];
                if (!button.Enabled)
                    return null;

                return button;
            }
        }

        private BaseUIElement CreateWinScreen()
        {
            var canvas = new ColoredRect(new Color(0f, 0f, 0f, 0.4f), _viewportWidth, _viewportHeight);
            canvas.OnObjectChanged += _canvas_OnObjectChanged;
            canvas.Enabled = false;

            var offsetY = 120;

            var winText = new TextObject(_letterFont);
            winText.Text = Resources.Resources.level_complete;
            winText.Position = new Vector2((canvas.Width - winText.Width) / 2f, offsetY);

            var buttonTex = LoadTexture(buttonTexture);

            var button1 = new Button(buttonTex, _menuFont);
            button1.Text = "[PH] Continue";
            button1.Position = new Vector2((canvas.Width - button1.Width) / 2f, offsetY + 70);
            button1.OnObjectChanged += _button_OnObjectChanged;
            button1.OnClick += (_, _) =>
            {
                _levelNb++;
                Reset();
            };

            var button2 = new Button(buttonTex, _menuFont);
            button2.Text = "[PH] Main menu";
            button2.Position = new Vector2((canvas.Width - button2.Width) / 2f, offsetY + 130);
            button2.OnObjectChanged += _button_OnObjectChanged;
            button2.OnClick += (_, _) => SwitchState(new SplashState());

            button1.UpButton = button1.DownButton = button1.LeftButton = button1.RightButton
                = button2;
            button2.UpButton = button2.DownButton = button2.LeftButton = button2.RightButton
               = button1;

            canvas.AddChildrens(new BaseUIElement[]{
                winText,
                button1,
                button2
            });

            return canvas;
        }

        private void Reset()
        {
            foreach (var button in _letterButtons)
            {
                button.Enabled = true;
            }

            _selectedLetters = new List<char>();
            _tryLeft = NB_TRIES;
            _currentWord = _levelReader.LoadLevel(_levelNb);
            UpdateUiWord();

            //_pauseScreen.Enabled =
            //_gameOverScreen.Enabled =
            _winScreen.Enabled = false;
            SetCanvas(_letterUI);
        }

        private void SetCanvas(BaseUIElement canvas)
        {
            _canvas = canvas;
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
            SelectButton(button.RightButton);

            CheckSelectedLetter(letter[0]);
        }

        private void CheckSelectedLetter(char letter)
        {
            if (_currentWord.Contains(letter))
                _selectedLetters.Add(letter);
            else
                _tryLeft--;

            UpdateUiWord();
            SetTryCount(_tryLeft);

            var notOpenedLettersNb = _currentWord.Where(x => !_selectedLetters.Contains(x)).Count();

            if (notOpenedLettersNb == 0)
            {
                ShowWinScreen();
            }
            else if (_tryLeft <= 0)
            {
                //ShowGameOverScreen();
            }
        }

        private void ShowWinScreen()
        {
            _winScreen.Enabled = true;
            SetCanvas(_winScreen);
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
