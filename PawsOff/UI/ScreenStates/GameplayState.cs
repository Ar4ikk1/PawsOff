using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using PawsOff.Input;
using PawsOff.Interfaces;
using PawsOff.UI.Buttons;
using PawsOff.UI.ScreenCommands;
using PawsOff.UI.TexturesFlyweight;
using System.Collections.Generic;


namespace PawsOff.UI.ScreenStates
{
    public class GameplayState : BaseGameState
    {
        private GameUIMediator _mediator;
        private Game _gameInstance;
        private int _levelId;

        public GameplayState(ScreenContext context, GameUIMediator mediator, Game gameInstance, int levelId, SpriteFlyweightFactory flyweightFactory) : base(context, flyweightFactory)
        {
            _mediator = mediator;
            _gameInstance = gameInstance;
            _levelId = levelId;
        }

        public override void Enter()
        {
            _backgroundSprite = _flyweightFactory.GetFlyweight("level");

            ICommand pauseCommand = new ChangeScreenCommand(_context, new PauseScreenState(_context, _mediator, _gameInstance, this, _levelId, _flyweightFactory));

            List<KeyboardKey> keys = new List<KeyboardKey>
            {
                new KeyboardKey(_mediator, Keys.Escape, pauseCommand)
            };

            _mediator.SetCurrentScreenElements(null, keys);
        }

        public override void Update(GameTime gameTime)
        {

        }

        public override void Draw(SpriteBatch spriteBatch)
        {
            base.Draw(spriteBatch);
        }
    }
}
