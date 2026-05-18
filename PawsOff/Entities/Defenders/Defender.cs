using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using PawsOff.Interfaces;
using System;


namespace PawsOff.Entities.Defenders
{
    public class Defender : IDefender
    {
        public Guid Id { get; set; }
        public Vector2 Position { get; private set; }
        public int HP { get; private set; }
        public bool IsDead = false;

        private IDefenderStrategy _strategy;
        private IFieldMediator _mediator;
        private ISpriteFlyweight _sprite;

        public Defender(Vector2 position, int maxHp, ISpriteFlyweight sprite, IDefenderStrategy strategy, IFieldMediator mediator)
        {
            Id = Guid.NewGuid();
            Position = position;
            HP = maxHp;
            _sprite = sprite;
            _strategy = strategy;
            _mediator = mediator;
        }

        public void Update(GameTime gameTime)
        {
            if (IsDead) return;
            _strategy.Update(this, gameTime, _mediator);
        }

        public void TakeDamage(int damage)
        {
            if (IsDead) return;

            HP -= damage;

            if (HP <= 0)
            {
                IsDead = true;
                Disappear();
            }
        }

        public void Disappear()
        {
            _mediator.NotifyDefenderDestroyed(this);
            _strategy = null;
            _mediator = null;
            _sprite = null;
        }

        public void Draw(SpriteBatch spriteBatch)
        {
            if (!IsDead)
            {
                _sprite.Draw(spriteBatch, Position, Color.White);
            }
        }

        public override bool Equals(object? obj)
        {
            if (obj is Defender other)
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
