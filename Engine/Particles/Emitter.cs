using GuessWordMG.Engine.Objects;
using GuessWordMG.Engine.Particles.EmitterTypes;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GuessWordMG.Engine.Particles
{
    public class Emitter : BaseGameObject
    {
        private LinkedList<Particle> _activeParticles = new LinkedList<Particle>();
        private LinkedList<Particle> _inactiveParticles = new LinkedList<Particle>();
        private EmitterParticleState _EmitterParticleState;
        private IEmitterType _EmitterType;
        private int _nbParticleEmitterPerUpdate = 0;
        private int _maxNbParticle = 0;
        private bool _active = true;

        public int Age { get; set; }

        public Emitter(Texture2D texture, Vector2 position, EmitterParticleState particleState, IEmitterType particleType, int particlePerUpdate, int maxParticles)
        {
            _texture = texture;
            _EmitterParticleState = particleState;
            _EmitterType = particleType;
            _nbParticleEmitterPerUpdate = particlePerUpdate;
            _maxNbParticle = maxParticles;

            Position = position;
        }

        public void Update(GameTime gameTime)
        {
            if (_active)
            {
                EmitParticles();
            }

            var particleNode = _activeParticles.First;
            while (particleNode != null)
            {
                var nextNode = particleNode.Next;
                var stillAlive = particleNode.Value.Update(gameTime);
                if (!stillAlive)
                {
                    _activeParticles.Remove(particleNode);
                    _inactiveParticles.AddLast(particleNode);
                }
                particleNode = nextNode;
            }

            Age++;
        }

        public void Deactivate()
        {
            _active = false;
        }

        public override void Render(SpriteBatch spriteBatch)
        {
            var sourceRectangle = new Rectangle(0, 0, _texture.Width, _texture.Height);

            foreach (var particle in _activeParticles)
            {
                spriteBatch.Draw(_texture, particle.Position, sourceRectangle,
                    Color.White * particle.Opacity,
                    0f, new Vector2(),
                    particle.Scale, SpriteEffects.None, zIndex);
            }
        }

        private void EmitParticles()
        {
            var nbActiveParticles = _activeParticles.Count;
            if (nbActiveParticles >= _maxNbParticle)
                return;

            var maxAmoutCanBeCreated = _maxNbParticle - nbActiveParticles;
            var neededParticles = Math.Min(maxAmoutCanBeCreated, _nbParticleEmitterPerUpdate);

            var nbToReuse = _inactiveParticles.Count;
            var nbToCreate = neededParticles - nbToReuse;

            for (var i = 0; i < nbToReuse; i++)
            {
                var particleNode = _inactiveParticles.First;

                EmitNewParticle(particleNode.Value);
                _inactiveParticles.Remove(particleNode);
            }

            for (var i = 0; i < nbToCreate; i++)
            {
                EmitNewParticle(new Particle());
            }
        }

        private void EmitNewParticle(Particle particle)
        {
            var lifespan = _EmitterParticleState.GenerateLifespan();
            var velocit = _EmitterParticleState.GenerateVelocity();
            var opacity = _EmitterParticleState.GenerateOpacity();
            var rotarion = _EmitterParticleState.GnerateRotarion();
            var scale = _EmitterParticleState.GnerateScale();
            var gravity = _EmitterParticleState.Gravity;
            var acceleration = _EmitterParticleState.Acceleration;
            var opacityFadingRate = _EmitterParticleState.OpacityFadingRate;

            _EmitterType.GetParticleCoords(Position, out var position, out var direction);

            particle.Activate(lifespan, position, direction, gravity, velocit, acceleration, scale, rotarion, opacity, opacityFadingRate);
            _activeParticles.AddLast(particle);
        }
    }
}
