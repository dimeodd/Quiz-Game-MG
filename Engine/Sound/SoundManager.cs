using GuessWordMG.Engine.States;
using Microsoft.Xna.Framework.Audio;
using System;
using System.Collections.Generic;

namespace GuessWordMG.Engine.Sound
{
    public class SoundManager
    {
        private const string emptySound = "emptySound";

        private int _soundtrackIndex = -1;
        private List<SoundEffectInstance> _soundtracks;
        private Dictionary<Type, SoundBankItem> _soundBank = new Dictionary<Type, SoundBankItem>();

        public void SetSoundtrack(List<SoundEffectInstance> soundList)
        {
            _soundtracks = soundList;
            _soundtrackIndex = _soundtracks.Count - 1;
        }

        public void OnNotify(BaseGameStateEvent gameEvent)
        {
            if (_soundBank.TryGetValue(gameEvent.GetType(), out var sound))
            {
                sound.Sound.Play(sound.Attribute.Volume, sound.Attribute.Pitch, sound.Attribute.Pan);
            }
        }

        public void PlaySoundtrack()
        {
            var nbTracks = _soundtracks?.Count ?? 0;
            if (nbTracks == 0)
                return;

            var currTrack = _soundtracks[_soundtrackIndex];

            if (currTrack.State == SoundState.Stopped)
            {
                var nextTrackIndex = (_soundtrackIndex + 1) % nbTracks;
                var nextTrack = _soundtracks[nextTrackIndex];

                nextTrack.Play();
                _soundtrackIndex = nextTrackIndex;
            }
        }

        public void RegisterSound(BaseGameStateEvent gameEvent, SoundEffect sound)
        {
            RegisterSound(gameEvent, sound, 1f, 0f, 0f);
        }

        public void RegisterSound(BaseGameStateEvent gameEvent, SoundEffect sound, float volume, float pitch, float pan)
        {
            _soundBank.Add(gameEvent.GetType(), new SoundBankItem(sound, new SoundAttribute(volume, pitch, pan)));
        }
    }
}
