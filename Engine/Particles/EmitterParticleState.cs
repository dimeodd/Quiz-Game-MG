using Microsoft.Xna.Framework;
using GuessWordMG.Engine.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GuessWordMG.Engine.Particles
{
    public abstract class EmitterParticleState
    {
        private RandomNumberGenerator _rnd = new RandomNumberGenerator();

        public abstract int MinLifespan { get; }
        public abstract int MaxLifespan { get; }

        public abstract float Velocity { get; }
        public abstract float VelocityDeviation { get; }
        public abstract float Acceleration { get; }
        public abstract Vector2 Gravity { get; }

        public abstract float Opacity { get; }
        public abstract float OpacityDeviation { get; }
        public abstract float OpacityFadingRate { get; }

        public abstract float Rotation { get; }
        public abstract float RotationDeviation { get; }

        public abstract float Scale { get; }
        public abstract float ScaleDeviation { get; }

        public int GenerateLifespan() => _rnd.NextRandom(MinLifespan, MaxLifespan);
        public float GenerateVelocity() => _rnd.GenerateFloat(Velocity, VelocityDeviation);
        public float GenerateOpacity() => _rnd.GenerateFloat(Opacity, VelocityDeviation);
        public float GnerateRotarion() => _rnd.GenerateFloat(Rotation, RotationDeviation);
        public float GnerateScale() => _rnd.GenerateFloat(Scale, ScaleDeviation);



    }
}
