using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using PawsOff.Characters.Defenders.DefenderStrategy;
using PawsOff.Interfaces;
using PawsOff.Mediator;

namespace PawsOff.Characters.Defenders;

public class Defender : IDefender
{
    public Guid Id { get; set; }
    public Vector2 Position { get; private set; }
    public int HealthPoints { get; private set; }
    private bool _isDead = false;

    private IDefenderStrategy _strategy;
    private ILevelMediator _mediator;
    private ISpriteFlyweight _sprite;
    private int _width;
    private int _height;

    public Defender(Vector2 position, int maxHp, ISpriteFlyweight sprite, IDefenderStrategy strategy,
        ILevelMediator mediator, int width, int height)
    {
        Id = Guid.NewGuid();
        Position = position;
        HealthPoints = maxHp;
        _sprite = sprite;
        _strategy = strategy;
        _mediator = mediator;
        _width = width;
        _height = height;
    }

    public Rectangle HitBox => new((int)Position.X, (int)Position.Y, _width, _height);

    public void Update(GameTime gameTime)
    {
        if (_isDead) return;
        _strategy.Update(this, gameTime, _mediator);
    }

    public void TakeDamage(int damage)
    {
        if (_isDead) return;

        HealthPoints -= damage;

        if (HealthPoints <= 0)
        {
            _isDead = true;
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

    public void Draw(SpriteBatch spriteBatch, Color tint)
    {
        if (!_isDead)
        {
            _sprite.Draw(spriteBatch, HitBox, tint);
        }
    }

    public override bool Equals(object? obj)
    {
        if (obj is IDefender other) // Було Defender, стало IDefender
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