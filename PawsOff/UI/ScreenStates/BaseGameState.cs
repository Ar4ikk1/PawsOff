using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using PawsOff.Interfaces;

namespace PawsOff.UI.ScreenStates
{
    public abstract class BaseGameState : IGameState
    {
        protected ScreenContext _context;
        protected Texture2D _backgroundTexture;

        public BaseGameState(ScreenContext context)
        {
            _context = context;
        }
        public abstract void Enter();

        public abstract void Update(GameTime gameTime);

        public virtual void Draw(SpriteBatch spriteBatch)
        {
            if (_backgroundTexture != null)
            {
                Rectangle screenBounds = new Rectangle(0, 0, spriteBatch.GraphicsDevice.Viewport.Width, spriteBatch.GraphicsDevice.Viewport.Height);

                spriteBatch.Draw(_backgroundTexture, screenBounds, Color.White);
            }
        }
    }
}
