using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace PawsOff.Characters.Projectiles;

public interface IProjectile
{
    Guid Id { get; }
    Vector2 Position { get; }
    void Hit();
    void GoTo(Vector2 targetCoordinates);

    void Update(GameTime gameTime);
    void Draw(SpriteBatch spriteBatch);
    Rectangle HitBox { get; }

    public Effect AttackEffect { get; }
    public int AttackPower { get; }
    public void Disappear();
}