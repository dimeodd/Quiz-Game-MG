using QuizGameMG.Engine.Input;
using QuizGameMG.Engine.Objects.UI;
using QuizGameMG.Engine.States;
using QuizGameMG.Levels;
using QuizGameMG.States.Splash;
using QuizGameMG.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuizGameMG.States.Gameplay
{
    public class GameplayState : BaseGameState
    {
        //less then 26
        private const int GRID_WIDTH = 7;
        private const int GRID_SPACE = 6;
        private const string SquareButtonTexture = "images/button_square";
        private const string letterFontName = "fonts/letters";

        private SpriteFont _letterFont;

        private readonly int _seed;
        private int _levelNb;
        private LevelReader _levelReader;


        private string _currentWord = "test";

        private List<Button> _letterButtons = new List<Button>();
        protected List<char> _selectedLetters = new List<char>();


        private BaseUIElement _letterUI;
        private BaseUIElement _canvas;
        private BaseUIElement _currentButton;

        public GameplayState(int seed, int levelNb)
        {
            _seed = seed;
            _levelNb = levelNb;
        }

        public override void LoadContent()
        {
            _levelReader = new LevelReader(_seed);
            _letterFont = LoadFont(letterFontName);

            _letterUI = CreateLetters();

            Reset();
        }

        private BaseUIElement CreateLetters()
        {
            var ownerCanvas = new BaseUIElement(1, 1);
            ownerCanvas.Position = new Vector2(30, 200);
            ownerCanvas.OnObjectChanged += _canvas_OnObjectChanged;
            AddGameObject(ownerCanvas);

            var squareButtonTexture = LoadTexture(SquareButtonTexture);
            for (int i = 0, iMax = 26; i < iMax; i++)
            {
                var x = i % GRID_WIDTH;
                var y = i / GRID_WIDTH;
                var letter = (int)'A' + i;

                var button = new LetterButton(squareButtonTexture, _letterFont);
                button.Position = new Vector2(x * (button.Width + GRID_SPACE), y * (button.Height + GRID_SPACE));
                button.Text = ((char)letter).ToString();
                button.OnClick += _button_OnClick;
                button.OnObjectChanged += _button_OnObjectChanged;
                _letterButtons.Add(button);
            }
            ownerCanvas.AddChildrens(_letterButtons);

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

            return ownerCanvas;
        }

        private void Reset()
        {
            foreach (var button in _letterButtons)
            {
                button.Enabled = true;
            }
            SetCanvas(_letterUI);
        }

        private void SetCanvas(BaseUIElement canvas)
        {
            _canvas = canvas;
            SelectButton(_canvas.Childrens.First(x => x.Enabled));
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
                    var button = ui.Childrens.First(x => x.Enabled);
                    SelectButton(button);
                    break;
            }
        }
        private void _button_OnClick(object sender, EventArgs e)
        {
            var button = sender as LetterButton;
            var letter = button.Text.ToLower(System.Globalization.CultureInfo.InvariantCulture);

            _selectedLetters.Add(letter[0]);
            button.Enabled = false;
            SelectButton(button.RightButton);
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

                if (x is UICommand.MoveMouse e)
                {
                    var element = _canvas.GetElementFromPos(e.Position);
                    SelectButton(element);
                }

                if (x is UICommand.MousePress c)
                {
                    var element = _canvas.GetElementFromPos(c.Position);
                    SelectButton(element);
                    element?.SendEvent(new SplashEvent.Click());
                }
            });
        }

        protected override void SetInputManager()
        {
            InputManager = new InputManager(new UIMapper());
        }
    }
}
