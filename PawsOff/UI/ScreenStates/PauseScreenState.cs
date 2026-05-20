using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using PawsOff.Input;
using PawsOff.Interfaces;
using PawsOff.UI.Buttons;
using PawsOff.UI.ScreenCommands;
using PawsOff.UI.TexturesFlyweight;

namespace PawsOff.UI.ScreenStates;

public class PauseScreenState : BaseGameState
{
    private readonly IGameState _frozenGameplayState;
    private readonly Game _gameInstance;
    private readonly int _levelId;
    private readonly GameUIMediator _mediator;

    public PauseScreenState(ScreenContext context, GameUIMediator mediator, Game gameInstance,
        IGameState frozenGameplayState, int levelId, SpriteFlyweightFactory flyweightFactory) : base(context,
        flyweightFactory)
    {
        _mediator = mediator;
        _gameInstance = gameInstance;
        _frozenGameplayState = frozenGameplayState;
        _levelId = levelId;
    }

    public override void Enter()
    {
        _backgroundSprite = _flyweightFactory.GetFlyweight("pause");

        ICommand resumeCommand = new ChangeScreenCommand(_context, _frozenGameplayState);

        ICommand restartCommand = new ChangeScreenCommand(_context,
            new GameplayState(_context, _mediator, _gameInstance, _levelId, _flyweightFactory));

        ICommand LevelSelectCommand = new ChangeScreenCommand(_context,
            new LevelSelectScreenState(_context, _mediator, _gameInstance, _flyweightFactory));

        var buttons = new List<UIButton>
        {
            new(_mediator, new Rectangle(780, 395, 350, 115), resumeCommand),
            new(_mediator, new Rectangle(780, 550, 350, 115), restartCommand),
            new(_mediator, new Rectangle(780, 705, 350, 115), LevelSelectCommand)
        };

        var keys = new List<KeyboardKey>
        {
            new(_mediator, Keys.Escape, resumeCommand)
        };

        _mediator.SetCurrentScreenElements(buttons, keys);
    }

    public override void Update(GameTime gameTime)
    {
    }

    public override void Draw(SpriteBatch spriteBatch)
    {
        _frozenGameplayState.Draw(spriteBatch);

        if (_backgroundSprite != null)
        {
            var panelBounds = new Rectangle(460, 130, 1000, 817);

            _backgroundSprite.Draw(spriteBatch, panelBounds, Color.White);
        }
    }
}