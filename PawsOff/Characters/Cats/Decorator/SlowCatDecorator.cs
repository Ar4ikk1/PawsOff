using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace PawsOff.Characters.Cats.Decorator;

public class SlowCatDecorator : ICat
{
    private readonly ICat _wrappedCat;
    private float _timer;

    public SlowCatDecorator(ICat wrappedCat, float durationSeconds)
    {
        _wrappedCat = wrappedCat;
        _timer = durationSeconds;
        _wrappedCat.Tint = Color.LightBlue;
    }


    public Rectangle Hitbox => _wrappedCat.Hitbox;
    public Guid Id => _wrappedCat.Id;
    public Vector2 Position => _wrappedCat.Position;

    public Color Tint
    {
        get => _wrappedCat.Tint;
        set => _wrappedCat.Tint = value;
    }

    public int Attack()
    {
        return _wrappedCat.Attack();
    }

    public void GoTo(Vector2 exactPosition, Rectangle targetCoords)
    {
        _wrappedCat.GoTo(exactPosition, targetCoords);
    }

    public void TakeDamage(int damage, Effect effect = Effect.NullEffect)
    {
        _wrappedCat.TakeDamage(damage, effect);
    }

    public bool IsImmuneTo(Effect effect)
    {
        return _wrappedCat.IsImmuneTo(effect);
    }

    public void Update(GameTime gameTime)
    {
        if (_timer > 0)
        {
            _timer -= (float)gameTime.ElapsedGameTime.TotalSeconds;


            var slowTime = new GameTime(
                gameTime.TotalGameTime,
                TimeSpan.FromSeconds(gameTime.ElapsedGameTime.TotalSeconds / 2.0));

            _wrappedCat.Update(slowTime);


            if (_timer <= 0) _wrappedCat.Tint = Color.White;
        }
        else
        {

            _wrappedCat.Update(gameTime);
        }
    }

    public void Draw(SpriteBatch spriteBatch)
    {
        _wrappedCat.Draw(spriteBatch);
    }


    public override bool Equals(object obj)
    {
        return _wrappedCat.Equals(obj);
    }

    public override int GetHashCode()
    {
        return _wrappedCat.GetHashCode();
    }
}