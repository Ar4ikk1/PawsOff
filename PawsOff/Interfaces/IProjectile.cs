using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace PawsOff.Interfaces;

public interface IProjectile
{
    void Hit();
    void GoTo(Vector2 targetCoordinates);

    void Update(GameTime gameTime);
    void Draw(SpriteBatch spriteBatch);
}