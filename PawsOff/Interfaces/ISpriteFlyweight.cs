using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace PawsOff.Interfaces
{
    public interface ISpriteFlyweight
    {
        void Draw(SpriteBatch spriteBatch, Vector2 position, Color tint, float rotation = 0f, float scale = 1f);

        void Draw(SpriteBatch spriteBatch, Rectangle destinationRectangle, Color tint);
    }
}
