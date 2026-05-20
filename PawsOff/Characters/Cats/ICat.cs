using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace PawsOff.Characters.Cats;

public interface ICat
{
    public Rectangle Hitbox { get; }
    public Guid Id { get; }
    Vector2 Position { get; }
    Color Tint { get; set; }

    public int Attack();

    public void GoTo(Vector2 exactPosition, Rectangle targetCoords);
    public void TakeDamage(int damage, Effect effect = Effect.NullEffect);
    void Update(GameTime gameTime);
    void Draw(SpriteBatch spriteBatch);
    bool IsImmuneTo(Effect effect);
}