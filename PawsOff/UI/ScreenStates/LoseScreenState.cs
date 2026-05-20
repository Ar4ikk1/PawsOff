using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using PawsOff.Input;
using PawsOff.Interfaces;
using PawsOff.UI.Buttons;
using PawsOff.UI.ScreenCommands;
using PawsOff.UI.TexturesFlyweight;

namespace PawsOff.UI.ScreenStates;

public class LoseScreenState : BaseGameState
{
    private readonly IGameState _frozenGameplayState;
    private readonly Game _gameInstance;
    private readonly GameUIMediator _mediator;

    public LoseScreenState(ScreenContext context, GameUIMediator mediator, Game gameInstance,
        IGameState frozenGameplayState, SpriteFlyweightFactory flyweightFactory) : base(context, flyweightFactory)
    {
        _mediator = mediator;
        _gameInstance = gameInstance;
        _frozenGameplayState = frozenGameplayState;
    }

    public override void Enter()
    {
        ICommand LevelSelectCommand = new ChangeScreenCommand(_context,
            new LevelSelectScreenState(_context, _mediator, _gameInstance, _flyweightFactory));

        _backgroundSprite = _flyweightFactory.GetFlyweight("lose");

        var buttons = new List<UIButton>
        {
            new(_mediator, new Rectangle(815, 730, 292, 92), LevelSelectCommand)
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
            var panelBounds = new Rectangle(703, 130, 513, 800);

            _backgroundSprite.Draw(spriteBatch, panelBounds, Color.White);
        }
    }
}