namespace QuizGameMG.Engine.Input
{
    public class BaseInputCommand
    {
        public class MouseMoveEvent : BaseInputCommand
        {
            public Vector2 Position;
            private Vector2 OldPosition;
            private Vector2 Delta;

            public MouseMoveEvent(Vector2 oldPosition, Vector2 newPosition)
            {
                Position = newPosition;
                OldPosition = oldPosition;
                Delta = newPosition - oldPosition;
            }
        }
      
        public class MouseClickEvent : BaseInputCommand
        {
            public Vector2 Position;

            public MouseClickEvent(Vector2 position)
            {
                Position = position;
            }
        }
    }
}
