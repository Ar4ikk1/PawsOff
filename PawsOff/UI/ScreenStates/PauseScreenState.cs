using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using PawsOff.Input;
using PawsOff.Interfaces;
using PawsOff.UI.Buttons;
using PawsOff.UI.ScreenCommands;
using System.Collections.Generic;

namespace PawsOff.UI.ScreenStates
{
    public class PauseScreenState : BaseGameState
    {
        private GameUIMediator _mediator;
        private Game _gameInstance;
        private IGameState _frozenGameplayState;
        private int _levelId;

        public PauseScreenState(ScreenContext context, GameUIMediator mediator, Game gameInstance, IGameState frozenGameplayState, int levelId) : base(context)
        {
            _mediator = mediator;
            _gameInstance = gameInstance;
            _frozenGameplayState = frozenGameplayState;
            _levelId = levelId;
        }

        public override void Enter()
        {
            _backgroundTexture = _gameInstance.Content.Load<Texture2D>("pause");

            ICommand resumeCommand = new ChangeScreenCommand(_context, _frozenGameplayState);

            ICommand restartCommand = new ChangeScreenCommand(_context, new GameplayState(_context, _mediator, _gameInstance, _levelId));

            ICommand LevelSelectCommand = new ChangeScreenCommand(_context, new LevelSelectScreenState(_context, _mediator, _gameInstance));

            List<UIButton> buttons = new List<UIButton>
            {
                new UIButton(_mediator, new Rectangle(780, 395, 350, 115), resumeCommand),
                new UIButton(_mediator, new Rectangle(780, 550, 350, 115), restartCommand),
                new UIButton(_mediator, new Rectangle(780, 705, 350, 115), LevelSelectCommand)
            };

            List<KeyboardKey> keys = new List<KeyboardKey>
            {
                new KeyboardKey(_mediator, Keys.Escape, resumeCommand)
            };

            _mediator.SetCurrentScreenElements(buttons, keys);
        }

        public override void Update(GameTime gameTime)
        {
        }

        public override void Draw(SpriteBatch spriteBatch)
        {
            _frozenGameplayState.Draw(spriteBatch);

            if (_backgroundTexture != null)
            {
                int screenWidth = spriteBatch.GraphicsDevice.Viewport.Width;
                int screenHeight = spriteBatch.GraphicsDevice.Viewport.Height;

                Rectangle panelBounds = new Rectangle(460, 130, 1000, 817);

                spriteBatch.Draw(_backgroundTexture, panelBounds, Color.White);
            }
        }
    }
}
