using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using PawsOff.Interfaces;
using PawsOff.UI.TexturesFlyweight;

namespace PawsOff.UI.ScreenStates
{
    public abstract class BaseGameState : IGameState
    {
        protected ScreenContext _context;
        protected ISpriteFlyweight _backgroundSprite;
        protected SpriteFlyweightFactory _flyweightFactory;

        public BaseGameState(ScreenContext context, SpriteFlyweightFactory flyweightFactory)
        {
            _context = context;
            _flyweightFactory = flyweightFactory;
        }
        public abstract void Enter();

        public abstract void Update(GameTime gameTime);

        public virtual void Draw(SpriteBatch spriteBatch)
        {
            if (_backgroundSprite != null)
            {
                Rectangle screenBounds = new Rectangle(0, 0, spriteBatch.GraphicsDevice.Viewport.Width, spriteBatch.GraphicsDevice.Viewport.Height);

                _backgroundSprite.Draw(spriteBatch, screenBounds, Color.White);
            }
        }
    }
}
