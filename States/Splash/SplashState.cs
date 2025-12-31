using GuessWordMG.Engine.Helpers;
using GuessWordMG.Engine.Input;
using GuessWordMG.Engine.Objects.UI;
using GuessWordMG.Engine.States;
using GuessWordMG.States.Gameplay;
using GuessWordMG.UI;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace GuessWordMG.States.Splash
{
    internal class SplashState : BaseGameState
    {
        private const string ButtonTexture = "images/button1";
        private const string MenuFontName = "fonts/menuFont";

        private SpriteFont _menuFont;

        private BaseUIElement _mainMenu;

        private BaseUIElement _canvas;
        private BaseUIElement _currentButton;

        private TextObject _debugText;

        public override void LoadContent()
        {
            //LoadSaveData()

            Resources.Resources.Culture = CultureInfo.InvariantCulture;

            _menuFont = LoadFont(MenuFontName);
            _debugText = new TextObject(_menuFont);
            _debugText.Text = "";
            _debugText.zIndex = 200;
            AddGameObject(_debugText);

            _mainMenu = CreateMainMenu();
            AddGameObject(_mainMenu);

            SetCanvas(_mainMenu);
        }

        private BaseUIElement CreateMainMenu()
        {
            var mainMenu = new BaseUIElement(200, 300);
            mainMenu.Position = new Vector2(50, 50);
            mainMenu.OnObjectChanged += _mainMenu_OnObjectChanged;

            var buttonTexture = LoadTexture(ButtonTexture);
            var offset = 10;
            var posY = buttonTexture.Height + offset;

            var button1 = new Button(buttonTexture, _menuFont);
            button1.Position = new Vector2(10, offset);
            button1.Text = Resources.Resources.contunue;
            button1.OnClick += (x, e) => Continue();
            button1.OnObjectChanged += _button_OnObjectChanged;

            var button2 = new Button(buttonTexture, _menuFont);
            button2.Position = new Vector2(10, offset + posY);
            button2.Text = Resources.Resources.new_game;
            button2.OnClick += (x, e) => NewGame();
            button2.OnObjectChanged += _button_OnObjectChanged;

            var button3 = new Button(buttonTexture, _menuFont);
            button3.Position = new Vector2(10, offset + posY * 2);
            button3.Text = Resources.Resources.quit;
            button3.OnClick += (x, e) => this.NotifyEvent(new BaseGameStateEvent.GameQuit());
            button3.OnObjectChanged += _button_OnObjectChanged;

            button1.UpButton = button3;
            button1.DownButton = button2;

            button2.UpButton = button1;
            button2.DownButton = button3;

            button3.UpButton = button2;
            button3.DownButton = button1;

            mainMenu.AddChildrens(new[] { button1, button2, button3 });

            return mainMenu;
        }

        private void SetCanvas(BaseUIElement canvas)
        {
            _canvas = canvas;
            SelectButton(_canvas.Childrens[0]);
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

        private void _mainMenu_OnObjectChanged(object sender, BaseGameStateEvent e)
        {
            var ui = sender as BaseUIElement;
            switch (e)
            {
                case SplashEvent.SelectUp:
                case SplashEvent.SelectDown:
                    var button = ui.Childrens[0];
                    SelectButton(button);
                    break;
            }
        }

        private void _button_OnObjectChanged(object sender, BaseGameStateEvent e)
        {
            var button = sender as Button;
            switch (e)
            {
                case SplashEvent.Click:
                    button.PerformClick();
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

                if (x is UICommand.Accept)
                {
                    _currentButton.SendEvent(new SplashEvent.Click());
                }

                if (x is UICommand.MoveMouse e)
                {
                    _debugText.Text = e.Position.ToString();
                    _debugText.Position = e.Position;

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

        private void Continue()
        {

        }

        private void NewGame()
        {
            var rnd = new RandomNumberGenerator();
            SwitchState(new GameplayState(rnd.NextRandom(), 0));
        }
    }
}
