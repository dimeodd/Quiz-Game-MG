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
        private const float RAD_0 = 0; //3 o'clock
        private const float RAD_90 = MathF.PI / 2; //12 o'clock
        private const float RAD_45 = MathF.PI / 4;
        private const float RAD_315 = -RAD_45;
        private const float RAD_135 = MathF.PI * 3 / 4;
        private const float RAD_225 = -RAD_135;


        protected KeyboardState _oldKeyboarkState;
        protected MouseState _oldMouseState;
        protected GamePadState _oldGamePadState;

        private Dictionary<Keys, ButtonState> _keyboardRepeatButtons = new Dictionary<Keys, ButtonState>(256);
        private Dictionary<Buttons, ButtonState> _gamepadRepeatButtons = new Dictionary<Buttons, ButtonState>(32);
        private Dictionary<DigitalStick, ButtonState> _gamepadRepeatStick = new Dictionary<DigitalStick, ButtonState>(32);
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

                    if (info.IsFirstPress && pressTime > Globals.InputRepeatDelay
                        || !info.IsFirstPress && pressTime > Globals.InputRepeatInterval)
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

                    if (info.IsFirstPress && pressTime > Globals.InputRepeatDelay
                        || !info.IsFirstPress && pressTime > Globals.InputRepeatInterval)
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

        protected DigitalStick GetLeftStickDirection(GamePadState state)
        {
            var vec = state.ThumbSticks.Left;
            var length = vec.Length();
            vec.Normalize();
            var x = vec.X;
            var y = vec.Y;
            var rad = MathF.Atan2(y, x);

            if (length <= Globals.StickDeadZone)
                return DigitalStick.None;


            if (RAD_45 >= rad && rad >= RAD_315)
                return DigitalStick.Right;

            if (RAD_135 > rad && rad > RAD_45)
                return DigitalStick.Up;

            if (RAD_225 < rad && rad < RAD_315)
                return DigitalStick.Down;

            if (rad >= RAD_135 || rad <= RAD_225)
                return DigitalStick.Left;

            return DigitalStick.None;
        }

        protected bool IsRepeatPress(GamePadState state, DigitalStick key)
        {
            var newState = GetLeftStickDirection(state);
            var oldState = GetLeftStickDirection(_oldGamePadState);
            if (newState == DigitalStick.None && oldState == DigitalStick.None)
                return false;

            if (newState == key && oldState != key)
            {
                _gamepadRepeatStick.TryAdd(key, new ButtonState(true, _gameTime.TotalGameTime));
                return true;
            }

            if (_gamepadRepeatStick.TryGetValue(key, out var info))
            {
                if (newState == key && oldState == key)
                {
                    var pressTime = _gameTime.TotalGameTime - info.LastPress;

                    if (info.IsFirstPress && pressTime > Globals.InputRepeatDelay
                        || !info.IsFirstPress && pressTime > Globals.InputRepeatInterval)
                    {
                        _gamepadRepeatStick[key] = new ButtonState(false, _gameTime.TotalGameTime);
                        return true;
                    }
                }

                if (newState != key && oldState == key)
                    _gamepadRepeatStick.Remove(key);
            }

            return false;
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

    public enum DigitalStick
    {
        None = 0,
        Left = 1,
        Right = 2,
        Up = 3,
        Down = 4,
    }
}
