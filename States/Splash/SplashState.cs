using GuessWordMG.Engine.Helpers;
using GuessWordMG.Engine.Input;
using GuessWordMG.Engine.Objects.UI;
using GuessWordMG.Engine.States;
using GuessWordMG.Levels;
using GuessWordMG.Objects;
using GuessWordMG.Objects.Data;
using GuessWordMG.Objects.Save;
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
        private const string BackgroundTexture = "images/background";

        private SpriteFont _standartFont;

        private BaseUIElement _mainMenu;

        private BaseUIElement _canvas;
        private BaseUIElement _currentButton;

        private int _record;
        private SaveData _save;

        public override void LoadContent()
        {
            var bgTexture = new Background(LoadTexture(BackgroundTexture));
            bgTexture.Position = new Vector2(-0.25f, -0.25f);
            AddGameObject(bgTexture);

            _standartFont = LoadFont(MenuFontName);

            var saveManager = SaveManager.Instance;
            if (saveManager.TryGetUserData(out var statistic))
            {
                Resources.Resources.Culture = statistic.GetCulture();
                _record = statistic.Record;
            }
            else
            {
                Resources.Resources.Culture = CultureInfo.InvariantCulture;
            }
            if (saveManager.TryGetSaveData(out var save))
            {
                _save = save;
            }

            _mainMenu = CreateMainMenu();
            AddGameObject(_mainMenu);

            SetCanvas(_mainMenu);
        }

        private BaseUIElement CreateMainMenu()
        {
            var mainMenu = new BaseUIElement(1, 1);
            mainMenu.Position = new Vector2(50, 120);
            mainMenu.OnObjectChanged += _mainMenu_OnObjectChanged;

            var buttonTexture = LoadTexture(ButtonTexture);
            var offset = 10;
            var posY = 0;
            var posX = 10;

            var button1 = new Button(buttonTexture, _standartFont);
            button1.Position = new Vector2(posX, posY);
            button1.Text = Resources.Resources.contunue;
            button1.OnClick += (x, e) => Continue();
            button1.OnObjectChanged += _button_OnObjectChanged;
            posY += button1.Height + offset;
            button1.Enabled = _save != null;

            var button2 = new Button(buttonTexture, _standartFont);
            button2.Position = new Vector2(posX, posY);
            button2.Text = Resources.Resources.new_game;
            button2.OnClick += (x, e) => NewGame();
            button2.OnObjectChanged += _button_OnObjectChanged;
            posY += button2.Height + offset;

            var button3 = new Button(buttonTexture, _standartFont);
            button3.Position = new Vector2(posX, posY);
            button3.Text = Resources.Resources.quit;
            button3.OnClick += (x, e) => this.NotifyEvent(new BaseGameStateEvent.GameQuit());
            button3.OnObjectChanged += _button_OnObjectChanged;
            posY += button3.Height + offset;

            button1.UpButton = button3;
            button1.DownButton = button2;

            button2.UpButton = button1;
            button2.DownButton = button3;

            button3.UpButton = button2;
            button3.DownButton = button1;

            mainMenu.AddChildrens(new[] { button1, button2, button3 });

            if (_record > 0)
            {
                var text = new TextObject(_standartFont);
                text.Position = new Vector2(posX, posY);
                text.Text = string.Format(Resources.Resources.record, _record);
                posY += text.Height + offset;
                mainMenu.AddChildren(text);
            }

            if (_save != null)
            {
                var levelreader = new LevelReader(_save.Seed);
                var text = new TextObject(_standartFont);
                text.Position = new Vector2(posX, posY);
                text.Text = string.Format(Resources.Resources.progress, $"{_save.LevelNb}/{levelreader.Count}");
                posY += text.Height + offset;
                mainMenu.AddChildren(text);
            }

            return mainMenu;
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

        private void _mainMenu_OnObjectChanged(object sender, BaseGameStateEvent e)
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
            SwitchState(new GameplayState(_save));
        }

        private void NewGame()
        {
            _save = SaveManager.Instance.NewSave();
            SwitchState(new GameplayState(_save));
        }
    }
}
