using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GuessWordMG.Objects.Data
{
    [Serializable]
    public class SaveData
    {
        public int Version { get; set; } = 0;
        public int Seed { get; set; }
        public int Score { get; set; }
        public int LevelNb { get; set; }
        public int TryLeft { get; set; }
        public char[] OpenedChars { get; set; } = new char[0];
    }
}
