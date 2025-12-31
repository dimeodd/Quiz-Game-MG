using Microsoft.Xna.Framework;
using GuessWordMG.Engine.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GuessWordMG.Engine.Particles.EmitterTypes
{
    public class ConeEmitterType : IEmitterType
    {
        public Vector2 Direction { get; private set; }
        /// <summary>
        /// angle in Rads
        /// </summary>
        public float HalfSpread { get; private set; }

        private RandomNumberGenerator _rnd = new RandomNumberGenerator();

        public ConeEmitterType(Vector2 direction, float spreadRad)
        {
            Direction = direction;
            HalfSpread = spreadRad / 2f;
        }

        public Vector2 GetParticleDirection()
        {
            if (Direction == Vector2.Zero)
                return Vector2.Zero;

            var angle = MathF.Atan2(Direction.Y, Direction.X);
            var newAngle = _rnd.NextRandom(angle - HalfSpread, angle + HalfSpread);

            var particleDirection = new Vector2(MathF.Cos(newAngle), MathF.Sin(newAngle));
            particleDirection.Normalize();
            return particleDirection;
        }

        public Vector2 GetParticlePosition(Vector2 EmitterPosition)
        {
            var x = EmitterPosition.X;
            var y = EmitterPosition.Y;

            return new Vector2(x, y);
        }

        public void GetParticleCoords(Vector2 EmitterPosition, out Vector2 particlePosition, out Vector2 particleDirection)
        {
            particleDirection = GetParticleDirection();
            particlePosition = GetParticlePosition(EmitterPosition);
        }
    }
}
