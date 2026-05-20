using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using PawsOff.Interfaces;
using PawsOff.Mediator;

namespace PawsOff.Characters.Projectiles;

public class WaterSprayProjectile : IProjectile
{
    private readonly int _height;

    private readonly float _speed = 500f;

    private readonly int _width;
    private GameTime _gameTime;
    private bool _isDestroyed;
    private ILevelMediator _mediator;

    private ISpriteFlyweight _sprite;
    private Vector2 _targetCoordinates;

    public WaterSprayProjectile(Vector2 startPosition, Vector2 targetPosition, ISpriteFlyweight sprite,
        ILevelMediator mediator, int width, int height, Effect attackEffect, int attackPower)
    {
        Id = Guid.NewGuid();
        Position = startPosition;
        _sprite = sprite;
        _mediator = mediator;
        _targetCoordinates = targetPosition;
        _width = width;
        _height = height;
        AttackEffect = attackEffect;
        AttackPower = attackPower;
    }

    public Guid Id { get; set; }
    public Vector2 Position { get; private set; }

    public Effect AttackEffect { get; }
    public int AttackPower { get; }

    public Rectangle HitBox => new((int)Position.X, (int)Position.Y, _width, _height);

    public void GoTo(Vector2 targetCoordinates)
    {
        _targetCoordinates = targetCoordinates;
        var direction = _targetCoordinates - Position;
        var distance = direction.Length();
        if (distance > 0.001f)
        {
            direction.Normalize();
            Position += direction * _speed * (float)_gameTime.ElapsedGameTime.TotalSeconds;
        }
    }

    public void Update(GameTime gameTime)
    {
        if (_isDestroyed) return;

        _gameTime = gameTime;
        _mediator.CheckProjectileMovement(this);
    }

    public void Hit()
    {
        if (_isDestroyed) return;
        _isDestroyed = true;

        _mediator?.TransmitProjectileImpact(this);
        Disappear();
    }

    public void Disappear()
    {
        _mediator?.NotifyProjectileDestroyed(this);

        _mediator = null;
        _sprite = null;
    }

    public void Draw(SpriteBatch spriteBatch)
    {
        if (!_isDestroyed && _sprite != null) _sprite.Draw(spriteBatch, HitBox, Color.White);
    }

    public override bool Equals(object? obj)
    {
        if (obj is WaterSprayProjectile other) return Id == other.Id;

        return false;
    }

    public override int GetHashCode()
    {
        return Id.GetHashCode();
    }
}