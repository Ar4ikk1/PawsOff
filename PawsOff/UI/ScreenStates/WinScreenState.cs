using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using PawsOff.Input;
using PawsOff.Interfaces;
using PawsOff.UI.Buttons;
using PawsOff.UI.ScreenCommands;
using System.Collections.Generic;

namespace PawsOff.UI.ScreenStates
{
    public class WinScreenState : BaseGameState
    {
        private GameUIMediator _mediator;
        private Game _gameInstance;

        public WinScreenState(ScreenContext context, GameUIMediator mediator, Game gameInstance) : base(context)
        {
            _mediator = mediator;
            _gameInstance = gameInstance;
        }

        public override void Enter()
        {
            ICommand LevelSelectCommand = new ChangeScreenCommand(_context, new LevelSelectScreenState(_context, _mediator, _gameInstance));

            List<UIButton> buttons = new List<UIButton>
            {
                new UIButton(_mediator, new Rectangle(100, 300, 200, 50), LevelSelectCommand)
            };

            _mediator.SetCurrentScreenElements(buttons, null);
        }

        public override void Update(GameTime gameTime)
        {

        }

        public override void Draw(SpriteBatch spriteBatch)
        {

        }
    }
}
