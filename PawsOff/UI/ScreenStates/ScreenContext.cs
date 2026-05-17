using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using PawsOff.Interfaces;


namespace PawsOff.UI.ScreenStates
{
    public class ScreenContext
    {
        private IGameState _currentState;

        public void ChangeState(IGameState newState)
        {
            _currentState = newState;
            _currentState.Enter();
        }

        public void Update(GameTime gameTime)
        {
            _currentState.Update(gameTime);
        }

        public void Draw(SpriteBatch spriteBatch)
        {
            _currentState.Draw(spriteBatch);
        }
    }
}
