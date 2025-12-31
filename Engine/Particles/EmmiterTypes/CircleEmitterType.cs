using Microsoft.Xna.Framework;
using GuessWordMG.Engine.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GuessWordMG.Engine.Particles.EmitterTypes
{
    public class CircleEmitterType : IEmitterType
    {
        public float Radius { get; private set; }

        private RandomNumberGenerator _rnd = new RandomNumberGenerator();

        public CircleEmitterType(float radius)
        {
            Radius = radius;
        }

        public void GetParticleCoords(Vector2 emitterPosition, out Vector2 particlePosition, out Vector2 particleDirection)
        {
            particleDirection = GetParticleDirection();
            particlePosition = GetParticlePosition(emitterPosition);
        }

        public Vector2 GetParticleDirection()
        {
            return new Vector2();
        }

        public Vector2 GetParticlePosition(Vector2 emitterPosition)
        {
            var angle = _rnd.NextRandom(0f, MathF.PI * 2);
            var positionVector = new Vector2(MathF.Cos(angle), MathF.Sin(angle));
            positionVector.Normalize();

            var distance = _rnd.NextRandom(0, Radius);
            var position = positionVector * distance;

            return position + emitterPosition;
        }
    }
}
