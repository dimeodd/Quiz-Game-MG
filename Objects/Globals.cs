using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GuessWordMG.Objects
{
    internal class Globals
    {
        public static TimeSpan PrimaryButtonPressTimer { get; } = TimeSpan.FromSeconds(0.4f);
        public static TimeSpan RepeatTimer { get; } = TimeSpan.FromSeconds(0.1f);
    }
}
