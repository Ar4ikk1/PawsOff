using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using PawsOff.Interfaces;
namespace PawsOff.UI.TexturesFlyweight
{
    public class SharedSpriteFlyweight : ISpriteFlyweight
    {
        private readonly Texture2D _intrinsicTexture;

        public SharedSpriteFlyweight(Texture2D texture)
        {
            _intrinsicTexture = texture;
        }

        public void Draw(SpriteBatch spriteBatch, Vector2 position, Color tint, float rotation = 0f, float scale = 1f)
        {
            Vector2 origin = new Vector2(_intrinsicTexture.Width / 2f, _intrinsicTexture.Height / 2f);

            spriteBatch.Draw(_intrinsicTexture, position, null, tint, rotation, origin, scale, SpriteEffects.None, 0f);
        }

        public void Draw(SpriteBatch spriteBatch, Rectangle destinationRectangle, Color tint)
        {
            spriteBatch.Draw(_intrinsicTexture, destinationRectangle, tint);
        }
    }
}
