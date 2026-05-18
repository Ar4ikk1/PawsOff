using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace PawsOff.Interfaces;

public interface IDefender
{
    void TakeDamage(int damage);
    IProjectile Shoot();
    void Disappear();

    void Update(GameTime gameTime);
    void Draw(SpriteBatch spriteBatch);
}