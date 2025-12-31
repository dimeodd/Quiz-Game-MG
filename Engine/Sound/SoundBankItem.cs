using Microsoft.Xna.Framework.Audio;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GuessWordMG.Engine.Sound
{
    public class SoundBankItem
    {
        public readonly SoundEffect Sound;
        public readonly SoundAttribute Attribute;

        public SoundBankItem(SoundEffect sound, SoundAttribute attribute)
        {
            Sound = sound;
            Attribute = attribute;
        }
    }
}
