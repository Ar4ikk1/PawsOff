using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using PawsOff.Input;
using PawsOff.Interfaces;
using PawsOff.UI.Buttons;
using PawsOff.UI.ScreenCommands;
using PawsOff.UI.TexturesFlyweight;
using System.Collections.Generic;
namespace PawsOff.UI.ScreenStates
{
    public class LoseScreenState : BaseGameState
    {
        private GameUIMediator _mediator;
        private Game _gameInstance;
        private IGameState _frozenGameplayState;

        public LoseScreenState(ScreenContext context, GameUIMediator mediator, Game gameInstance, IGameState frozenGameplayState, SpriteFlyweightFactory flyweightFactory) : base(context, flyweightFactory)
        {
            _mediator = mediator;
            _gameInstance = gameInstance;
            _frozenGameplayState = frozenGameplayState;
        }

        public override void Enter()
        {
            ICommand LevelSelectCommand = new ChangeScreenCommand(_context, new LevelSelectScreenState(_context, _mediator, _gameInstance, _flyweightFactory));

            _backgroundSprite = _flyweightFactory.GetFlyweight("lose");

            List<UIButton> buttons = new List<UIButton>
            {
                new UIButton(_mediator, new Rectangle(815, 730, 292, 92), LevelSelectCommand)
            };

            _mediator.SetCurrentScreenElements(buttons, null);
        }

        public override void Update(GameTime gameTime)
        {
        }

        public override void Draw(SpriteBatch spriteBatch)
        {
            _frozenGameplayState.Draw(spriteBatch);

            if (_backgroundSprite != null)
            {
                Rectangle panelBounds = new Rectangle(703, 130, 513, 800);

                _backgroundSprite.Draw(spriteBatch, panelBounds, Color.White);
            }
        }
    }
}
