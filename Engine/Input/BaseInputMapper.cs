using GuessWordMG.Objects;
using Microsoft.Xna.Framework.Input;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace GuessWordMG.Engine.Input
{
    public class BaseInputMapper
    {
        protected KeyboardState _oldKeyboarkState;
        protected MouseState _oldMouseState;
        protected GamePadState _oldGamePadState;

        private Dictionary<Keys, ButtonState> _keyboardRepeatButtons = new Dictionary<Keys, ButtonState>(256);
        private Dictionary<Buttons, ButtonState> _gamepadRepeatButtons = new Dictionary<Buttons, ButtonState>(256);
        private GameTime _gameTime;

        public void Update(GameTime gameTime)
        {
            _gameTime = gameTime;
        }

        internal void UpdateTemp(KeyboardState keyboardState, MouseState mouseState, GamePadState gamepadState)
        {
            _oldKeyboarkState = keyboardState;
            _oldMouseState = mouseState;
            _oldGamePadState = gamepadState;
        }

        public virtual IEnumerable<BaseInputCommand> GetKeyboardState(KeyboardState state)
        {
            return new List<BaseInputCommand>();
        }

        public virtual IEnumerable<BaseInputCommand> GetMouseState(MouseState state)
        {
            return new List<BaseInputCommand>();
        }

        public virtual IEnumerable<BaseInputCommand> GetGamepadState(GamePadState state)
        {
            return new List<BaseInputCommand>();
        }

        protected bool IsRepeatPress(KeyboardState state, Keys key)
        {
            if (!state.IsKeyDown(key) && !_oldKeyboarkState.IsKeyDown(key))
                return false;

            if (IsPressed(state, key))
            {
                _keyboardRepeatButtons.TryAdd(key, new ButtonState(true, _gameTime.TotalGameTime));
                return true;
            }

            if (_keyboardRepeatButtons.TryGetValue(key, out var info))
            {
                if (IsHold(state, key))
                {
                    var pressTime = _gameTime.TotalGameTime - info.LastPress;

                    if (info.IsFirstPress && pressTime > Globals.PrimaryButtonPressTimer
                        || !info.IsFirstPress && pressTime > Globals.RepeatTimer)
                    {
                        _keyboardRepeatButtons[key] = new ButtonState(false, _gameTime.TotalGameTime);
                        return true;
                    }
                }

                if (IsReleased(state, key))
                    _keyboardRepeatButtons.Remove(key);
            }


            return false;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        protected bool IsPressed(KeyboardState state, Keys key)
        {
            return state.IsKeyDown(key) && !_oldKeyboarkState.IsKeyDown(key);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        protected bool IsHold(KeyboardState state, Keys key)
        {
            return state.IsKeyDown(key) && _oldKeyboarkState.IsKeyDown(key);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        protected bool IsReleased(KeyboardState state, Keys key)
        {
            return !state.IsKeyDown(key) && _oldKeyboarkState.IsKeyDown(key);
        }


        protected bool IsRepeatPress(GamePadState state, Buttons key)
        {
            if (!state.IsButtonDown(key) && !_oldGamePadState.IsButtonDown(key))
                return false;

            if (IsPressed(state, key))
            {
                _gamepadRepeatButtons.TryAdd(key, new ButtonState(true, _gameTime.TotalGameTime));
                return true;
            }

            if (_gamepadRepeatButtons.TryGetValue(key, out var info))
            {
                if (IsHold(state, key))
                {
                    var pressTime = _gameTime.TotalGameTime - info.LastPress;

                    if (info.IsFirstPress && pressTime > Globals.PrimaryButtonPressTimer
                        || !info.IsFirstPress && pressTime > Globals.RepeatTimer)
                    {
                        _gamepadRepeatButtons[key] = new ButtonState(false, _gameTime.TotalGameTime);
                        return true;
                    }
                }

                if (IsReleased(state, key))
                    _gamepadRepeatButtons.Remove(key);
            }

            return false;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        protected bool IsPressed(GamePadState state, Buttons key)
        {
            return state.IsButtonDown(key) && !_oldGamePadState.IsButtonDown(key);
        }
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        protected bool IsHold(GamePadState state, Buttons key)
        {
            return state.IsButtonDown(key) && _oldGamePadState.IsButtonDown(key);
        }
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        protected bool IsReleased(GamePadState state, Buttons key)
        {
            return !state.IsButtonDown(key) && _oldGamePadState.IsButtonDown(key);
        }

        private struct ButtonState
        {
            public bool IsFirstPress;
            public TimeSpan LastPress;
            public ButtonState(bool isFirstPress, TimeSpan lastPress)
            {
                IsFirstPress = isFirstPress;
                LastPress = lastPress;
            }
        }
    }
}
