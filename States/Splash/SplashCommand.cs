using QuizGameMG.Engine.Input;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuizGameMG.States.Splash
{
    public class SplashCommand : BaseInputCommand
    {
        public class MoveRight : SplashCommand { }
        public class MoveLeft : SplashCommand { }
        public class MoveDown : SplashCommand { }
        public class MoveUp : SplashCommand { }

        public class Select : SplashCommand { }
        public class Back : SplashCommand { }

        public class MovePointer : SplashCommand
        {
            public Vector2 Position { get; private set; }
        }
    }
}
