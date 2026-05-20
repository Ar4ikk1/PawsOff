using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace PawsOff.Characters.Cats.Decorator;

public class SlowCatDecorator : ICat
{
    private ICat _wrappedCat;
    private float _timer;

    public SlowCatDecorator(ICat wrappedCat, float durationSeconds)
    {
        _wrappedCat = wrappedCat;
        _timer = durationSeconds;
        _wrappedCat.Tint = Color.LightBlue; // Одразу фарбуємо в синій
    }

    // Делегуємо всі властивості оригінальному коту
    public Rectangle Hitbox => _wrappedCat.Hitbox;
    public Guid Id => _wrappedCat.Id;
    public Vector2 Position => _wrappedCat.Position;
    
    public Color Tint 
    { 
        get => _wrappedCat.Tint; 
        set => _wrappedCat.Tint = value; 
    }

    public int Attack() => _wrappedCat.Attack();
    public void GoTo(Vector2 exactPosition, Rectangle targetCoords) => _wrappedCat.GoTo(exactPosition, targetCoords);
    public void TakeDamage(int damage, Effect effect = Effect.NullEffect) => _wrappedCat.TakeDamage(damage, effect);
    public bool IsImmuneTo(Effect effect) => _wrappedCat.IsImmuneTo(effect);

    public void Update(GameTime gameTime)
    {
        if (_timer > 0)
        {
            _timer -= (float)gameTime.ElapsedGameTime.TotalSeconds;

            // МАГІЯ: Створюємо фейковий GameTime, де час пройшов у 2 рази менше
            var slowTime = new GameTime(
                gameTime.TotalGameTime, 
                TimeSpan.FromSeconds(gameTime.ElapsedGameTime.TotalSeconds / 2.0));
            
            _wrappedCat.Update(slowTime); // Кіт рухається вдвічі повільніше

            // Якщо час вийшов під час цього кадру - повертаємо нормальний колір
            if (_timer <= 0)
            {
                _wrappedCat.Tint = Color.White;
            }
        }
        else
        {
            // Ефект закінчився, передаємо нормальний час
            _wrappedCat.Update(gameTime);
        }
    }

    public void Draw(SpriteBatch spriteBatch)
    {
        _wrappedCat.Draw(spriteBatch);
    }

    // Це критично важливо для List.Remove() у Медіаторі
    public override bool Equals(object obj) => _wrappedCat.Equals(obj);
    public override int GetHashCode() => _wrappedCat.GetHashCode();
}