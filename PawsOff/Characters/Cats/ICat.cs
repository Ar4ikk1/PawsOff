using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace PawsOff.Characters.Cats;

public interface ICat
{
    public Rectangle Hitbox { get; }
    public int Attack();
    // Додаємо точну позицію в GoTo, щоб не втрачати міліпікселі руху
    public void GoTo(Vector2 exactPosition, Rectangle targetCoords);
    public void TakeDamage(int damage, Effect effect = Effect.NullEffect);
    public Guid Id { get; }
    void Update(GameTime gameTime);
    void Draw(SpriteBatch spriteBatch);
    Vector2 Position { get; }
    Color Tint { get; set; }
    bool IsImmuneTo(Effect effect);
}