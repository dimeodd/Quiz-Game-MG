using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GuessWordMG.Objects
{
    internal class Globals
    {
        public static TimeSpan InputRepeatDelay { get; } = TimeSpan.FromSeconds(0.4f);
        public static TimeSpan InputRepeatInterval { get; } = TimeSpan.FromSeconds(0.1f);
        public static float StickDeadZone { get; } = 0.1f;
    }
}
