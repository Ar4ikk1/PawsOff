using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace PawsOff.Characters.Defenders.Decorator;

public abstract class DefenderDecorator : IDefender
{
    protected IDefender _innerDefender;

    protected DefenderDecorator(IDefender innerDefender)
    {
        _innerDefender = innerDefender;
    }

    public virtual Guid Id
    {
        get
        {
            return _innerDefender.Id;
        }
    }

    public virtual Vector2 Position
    {
        get
        {
            return _innerDefender.Position;
        }
    }

    public virtual int HP
    {
        get
        {
            return _innerDefender.HealthPoints;
        }
    }

    public virtual void Update(GameTime gameTime)
    {
        _innerDefender.Update(gameTime);
    }

    public Rectangle HitBox => _innerDefender.HitBox;

    public virtual void TakeDamage(int damage)
    {
        _innerDefender.TakeDamage(damage);
    }

    public virtual void Disappear()
    {
        _innerDefender.Disappear();
    }

    public virtual void Draw(SpriteBatch spriteBatch, Color tint)
    {
        _innerDefender.Draw(spriteBatch, tint);
    }

    public int HealthPoints =>  _innerDefender.HealthPoints;
    public override bool Equals(object obj)
    {
        if (obj is IDefender other) return Id == other.Id;
        return false;
    }

    public override int GetHashCode()
    {
        return Id.GetHashCode();
    }
}