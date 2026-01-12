using Microsoft.Xna.Framework.Input;
using Microsoft.Xna.Framework.Input.Touch;
using System;

namespace GuessWordMG.Engine.Input
{
    public class InputManager
    {
        private readonly BaseInputMapper _inputMapper;

        public InputManager(BaseInputMapper inputMapper)
        {
            _inputMapper = inputMapper;
            inputMapper.UpdateTemp(Keyboard.GetState(), Mouse.GetState(), GamePad.GetState(0));
        }

        internal void Update(GameTime gameTime)
        {
            _inputMapper.Update(gameTime);
        }

        public void GetCommands(Action<BaseInputCommand> actOnState)
        {

            var keyboardState = Keyboard.GetState();
            foreach (var state in _inputMapper.GetKeyboardState(keyboardState))
            {
                actOnState(state);
            }

            var mouseState = Mouse.GetState();
            foreach (var state in _inputMapper.GetMouseState(mouseState))
            {
                actOnState(state);
            }

            var gamepadInfo = GamePad.GetCapabilities(0);
            var gamepadState = GamePad.GetState(0, GamePadDeadZone.None, GamePadDeadZone.IndependentAxes);
            if (gamepadState.IsConnected)
            {
                foreach (var state in _inputMapper.GetGamepadState(gamepadState))
                {
                    actOnState(state);
                }
            }

            _inputMapper.UpdateTemp(keyboardState, mouseState, gamepadState);
        }
    }
}
