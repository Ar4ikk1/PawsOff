using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace PawsOff.Interfaces;

public interface IDefender
{
    Vector2 Position { get; }
    int HP { get; }
    void TakeDamage(int damage);
    void Disappear();

    void Update(GameTime gameTime);
    void Draw(SpriteBatch spriteBatch);
}