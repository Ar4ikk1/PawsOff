using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using PawsOff.Interfaces;
using System;

namespace PawsOff.Entities.Projectiles
{
    public class WaterSprayProjectile : IProjectile
    {
        public Guid Id { get; set; }
        public Vector2 Position { get; private set; }
        private Vector2 _targetCoordinates;
        private GameTime _gameTime;

        private ISpriteFlyweight _sprite;
        private IFieldMediator _mediator;

        private float _speed = 500f;
        private bool _isDestroyed = false;

        public WaterSprayProjectile(Vector2 startPosition, Vector2 targetPosition, ISpriteFlyweight sprite, IFieldMediator mediator)
        {
            Id = Guid.NewGuid();
            Position = startPosition;
            _sprite = sprite;
            _mediator = mediator;
            _targetCoordinates = targetPosition;
        }

        public void GoTo(Vector2 targetCoordinates)
        {
            _targetCoordinates = targetCoordinates;
            Vector2 direction = _targetCoordinates - Position;
            float distance = direction.Length();
            direction.Normalize();
            Position += direction * _speed * (float)_gameTime.ElapsedGameTime.TotalSeconds;
        }

        public void Update(GameTime gameTime)
        {
            if (_isDestroyed) return;

            _gameTime = gameTime;
            Vector2 direction = _targetCoordinates - Position;
            float distance = direction.Length();
            direction.Normalize();
            _mediator.CheckProjectileMovement(this, Position + direction * _speed * (float)gameTime.ElapsedGameTime.TotalSeconds);


        }

        public void Hit()
        {
            if (_isDestroyed) return;
            _isDestroyed = true;

            _mediator?.TransmitProjectileImpact(this);
            _mediator?.NotifyProjectileDestroyed(this);

            _mediator = null;
            _sprite = null;
        }

        public void Draw(SpriteBatch spriteBatch)
        {
            if (!_isDestroyed && _sprite != null)
            {
                _sprite.Draw(spriteBatch, Position, Color.White);
            }
        }
        public override bool Equals(object? obj)
        {
            if (obj is WaterSprayProjectile other)
            {
                return Id == other.Id;
            }

            return false;
        }

        public override int GetHashCode()
        {
            return Id.GetHashCode();
        }
    }
}
