using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace PawsOff.Interfaces;

public interface ICat
{
    Vector2 Position { get; }
    void Walk();
    void AttackObstacle();
    void TakeDamageAndEffect(int damage, object effect);
    void Disappear();


    void Update(GameTime gameTime);
    void Draw(SpriteBatch spriteBatch);
}