using GuessWordMG.Engine.Input;
using GuessWordMG.Engine.States;
using GuessWordMG.States.Splash;

namespace GuessWordMG.UI
{
    public class UICommand : BaseInputCommand
    {
        public class MoveRight : UICommand { }
        public class MoveLeft : UICommand { }
        public class MoveDown : UICommand { }
        public class MoveUp : UICommand { }

        public class Accept : UICommand { }
        public class Back : UICommand { }


        public class MoveMouse : UICommand
        {
            public Vector2 Position;
            private Vector2 OldPosition;
            private Vector2 Delta;

            public MoveMouse(Vector2 oldPosition, Vector2 newPosition)
            {
                Position = newPosition;
                OldPosition = oldPosition;
                Delta = newPosition - oldPosition;
            }
        }

        public class MousePress : UICommand
        {
            public Vector2 Position { get; private set; }

            public MousePress(Vector2 position)
            {
                Position = position;
            }
        }

        public class MouseRelease : UICommand
        {
            public Vector2 Position { get; private set; }

            public MouseRelease(Vector2 position)
            {
                Position = position;
            }
        }
    }
}
