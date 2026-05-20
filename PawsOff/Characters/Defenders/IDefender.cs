using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace PawsOff.Characters.Defenders;

public interface IDefender
{
    public Rectangle HitBox { get;}
    public void TakeDamage(int damage);
    Guid Id { get; }
    Vector2 Position { get; }
    void Disappear();
    void Update(GameTime gameTime);
    void Draw(SpriteBatch spriteBatch, Color tint);
    int HealthPoints { get; }
}