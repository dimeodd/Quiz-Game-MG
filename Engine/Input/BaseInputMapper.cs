using Microsoft.Xna.Framework.Input;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GuessWordMG.Engine.Input
{
    public class BaseInputMapper
    {

        protected KeyboardState _oldKeyboarkState;
        protected MouseState _oldMouseState;
        protected GamePadState _oldGamePadState;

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

        protected bool IsPressed(KeyboardState state, Keys key)
        {
            return state.IsKeyDown(key) && !_oldKeyboarkState.IsKeyDown(key);
        }
      
        protected bool IsPressed(GamePadState state, Buttons key)
        {
            return state.IsButtonDown(key) && !_oldGamePadState.IsButtonDown(key);
        }
    }
}
