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
    public class MainMenuState : BaseGameState
    {
        private GameUIMediator _mediator;
        private Game _gameInstance;

        public MainMenuState(ScreenContext context, GameUIMediator mediator, Game gameInstance, SpriteFlyweightFactory flyweightFactory) : base(context, flyweightFactory)
        {
            _gameInstance = gameInstance;
            _mediator = mediator;
        }

        public override void Enter()
        {
            _backgroundSprite = _flyweightFactory.GetFlyweight("background");

            ICommand playCommand = new ChangeScreenCommand(_context, new LevelSelectScreenState(_context, _mediator, _gameInstance, _flyweightFactory));

            ICommand exitCommand = new QuitGameCommand(_gameInstance);

            List<UIButton> buttons = new List<UIButton>
            {
                new UIButton(_mediator, new Rectangle(720, 610, 460, 180), playCommand),
                new UIButton(_mediator, new Rectangle(720, 850, 460, 200), exitCommand)
            };

            List<KeyboardKey> keys = new List<KeyboardKey>
            {
                new KeyboardKey(_mediator, Keys.Escape, exitCommand)
            };

            _mediator.SetCurrentScreenElements(buttons, keys);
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
