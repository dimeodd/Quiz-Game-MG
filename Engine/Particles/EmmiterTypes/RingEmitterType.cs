using Microsoft.Xna.Framework;
using GuessWordMG.Engine.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GuessWordMG.Engine.Particles.EmitterTypes
{
    public class RingEmitterType : IEmitterType
    {
        public float OuterRadius { get; private set; }
        public float InnerRadius { get; private set; }

        private RandomNumberGenerator _rnd = new RandomNumberGenerator();

        public RingEmitterType(float outerRadius, float innerRadius)
        {
            OuterRadius = outerRadius;
            InnerRadius = innerRadius;
        }

        public Vector2 GetParticleDirection()
        {
            var angle = _rnd.NextRandom(0, MathF.PI * 2);
            var direction = new Vector2(MathF.Cos(angle), MathF.Sin(angle));
            direction.Normalize();
            return direction;
        }

        public Vector2 GetParticlePosition(Vector2 emitterPosition)
        {
            var dir = GetParticleDirection();
            var position = emitterPosition + dir * _rnd.NextRandom(InnerRadius, OuterRadius);
            return position;
        }

        public void GetParticleCoords(Vector2 emitterPosition, out Vector2 particlePosition, out Vector2 particleDirection)
        {
            particleDirection = GetParticleDirection();
            particlePosition = emitterPosition + particleDirection * _rnd.NextRandom(InnerRadius, OuterRadius);
        }
    }
}
