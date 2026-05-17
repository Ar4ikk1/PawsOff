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
    public class LevelSelectScreenState : BaseGameState
    {
        private GameUIMediator _mediator;
        private Game _gameInstance;

        public LevelSelectScreenState(ScreenContext context, GameUIMediator mediator, Game GameInstance, SpriteFlyweightFactory flyweightFactory) : base(context, flyweightFactory)
        {
            _gameInstance = GameInstance;
            _mediator = mediator;
        }

        public override void Enter()
        {
            _backgroundSprite = _flyweightFactory.GetFlyweight("levelMenu");

            ICommand backCommand = new ChangeScreenCommand(_context, new MainMenuState(_context, _mediator, _gameInstance, _flyweightFactory));

            ICommand level1Command = new ChangeScreenCommand(_context, new GameplayState(_context, _mediator, _gameInstance, 1, _flyweightFactory));

            ICommand level2Command = new ChangeScreenCommand(_context, new GameplayState(_context, _mediator, _gameInstance, 2, _flyweightFactory));

            List<UIButton> buttons = new List<UIButton>
            {
                new UIButton(_mediator, new Rectangle(663, 338, 490, 162), level1Command),
                new UIButton(_mediator, new Rectangle(663, 555, 490, 162), level2Command),
                new UIButton(_mediator, new Rectangle(663, 782, 490, 162), backCommand)
            };

            List<KeyboardKey> keys = new List<KeyboardKey>
            {
                new KeyboardKey(_mediator, Keys.Escape, backCommand)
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
