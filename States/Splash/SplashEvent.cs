using GuessWordMG.Engine.States;
using GuessWordMG.Objects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GuessWordMG.States.Splash
{
    internal class SplashEvent : BaseGameStateEvent
    {
        public class SelectDown : SplashEvent;
        public class SelectUp : SplashEvent;
        public class SelectRight : SplashEvent;
        public class SelectLeft : SplashEvent;

        internal class Click : BaseGameStateEvent { }
    }
}
