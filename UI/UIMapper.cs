using Microsoft.Xna.Framework.Input;
using GuessWordMG.Engine;
using GuessWordMG.Engine.Input;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GuessWordMG.UI
{
    internal class UIMapper : BaseInputMapper
    {
        public override IEnumerable<BaseInputCommand> GetGamepadState(GamePadState state)
        {
            var commands = new List<BaseInputCommand>();
            if (IsPressed(state, Buttons.DPadUp))
            {
                commands.Add(new UICommand.MoveUp());
            }

            if (IsPressed(state, Buttons.DPadDown))
            {
                commands.Add(new UICommand.MoveDown());
            }

            if (IsPressed(state, Buttons.DPadLeft))
            {
                commands.Add(new UICommand.MoveLeft());
            }

            if (IsPressed(state, Buttons.DPadRight))
            {
                commands.Add(new UICommand.MoveRight());
            }

            if (IsPressed(state, Buttons.A))
            {
                commands.Add(new UICommand.Accept());
            }

            return commands;
        }

        public override IEnumerable<BaseInputCommand> GetKeyboardState(KeyboardState state)
        {
            var commands = new List<BaseInputCommand>();

            if (IsPressed(state, Keys.Up))
            {
                commands.Add(new UICommand.MoveUp());
            }

            if (IsPressed(state, Keys.Down))
            {
                commands.Add(new UICommand.MoveDown());
            }

            if (IsPressed(state, Keys.Left))
            {
                commands.Add(new UICommand.MoveLeft());
            }

            if (IsPressed(state, Keys.Right))
            {
                commands.Add(new UICommand.MoveRight());
            }

            if (IsPressed(state, Keys.Enter))
            {
                commands.Add(new UICommand.Accept());
            }

            if (IsPressed(state, Keys.Escape))
            {
                commands.Add(new UICommand.Back());
            }

            return commands;
        }

        public override IEnumerable<BaseInputCommand> GetMouseState(MouseState state)
        {
            var commands = new List<BaseInputCommand>();
            if (state != _oldMouseState)
            {
                var newPos = MainGame.Instance.ConvertToRenderScreen(state.Position);
                var oldPos = MainGame.Instance.ConvertToRenderScreen(_oldMouseState.Position);

                if (state.LeftButton == ButtonState.Pressed && _oldMouseState.LeftButton == ButtonState.Released)
                {
                    commands.Add(new UICommand.MousePress(newPos));
                    commands.Add(new UICommand.MoveMouse(oldPos, newPos));
                }

                if (newPos != oldPos)
                {
                    commands.Add(new UICommand.MoveMouse(oldPos, newPos));
                }
            }


            return commands;
        }
    }
}
