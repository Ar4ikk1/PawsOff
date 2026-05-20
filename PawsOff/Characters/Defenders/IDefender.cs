using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace PawsOff.Characters.Defenders;

public interface IDefender
{
    public Rectangle HitBox { get; }
    Guid Id { get; }
    Vector2 Position { get; }
    int HealthPoints { get; }
    public void TakeDamage(int damage);
    void Disappear();
    void Update(GameTime gameTime);
    void Draw(SpriteBatch spriteBatch, Color tint);
}