using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using PawsOff.Characters.Cats.FactoryMethod;
using PawsOff.Characters.Defenders.Decorator;
using PawsOff.Characters.Defenders.FactoryMethod;
using PawsOff.Input;
using PawsOff.Interfaces;
using PawsOff.Level;
using PawsOff.Level.LevelBuilders;
using PawsOff.Level.Scenario;
using PawsOff.Mediator;
using PawsOff.UI.Buttons;
using PawsOff.UI.Controlers;
using PawsOff.UI.ScreenCommands;
using PawsOff.UI.TexturesFlyweight;

namespace PawsOff.UI.ScreenStates;

public class GameplayState : BaseGameState
{
    private readonly Game _gameInstance;
    private readonly int _levelId;
    private readonly GameUIMediator _mediator;
    private ICommand _fieldClickCommand;

    private bool _isInitialized;
    private List<KeyboardKey> _keys;

    private LevelModel _level;
    private LevelMediator _levelMediator;
    private Texture2D _pixelTexture;
    private PlacementController _placementController;

    private List<UIButton> _uiButtons;
    private WaveManager _waveManager;

    public GameplayState(ScreenContext context, GameUIMediator mediator, Game gameInstance, int levelId,
        SpriteFlyweightFactory flyweightFactory) : base(context, flyweightFactory)
    {
        _mediator = mediator;
        _gameInstance = gameInstance;
        _levelId = levelId;
    }

    public override void Enter()
    {
        if (_isInitialized)
        {
            _mediator.SetCurrentScreenElements(_uiButtons, _keys, _fieldClickCommand);
            return;
        }

        _backgroundSprite = _flyweightFactory.GetFlyweight("level");

        _levelMediator = new LevelMediator();

        CatFactory fluffyFactory = new FluffyFactory(_levelMediator, _flyweightFactory);
        CatFactory banditFactory = new WetBanditFactory(_levelMediator, _flyweightFactory);

        AbstractLevelBuilder builder = _levelId == 1 ? new LevelOneBuilder() : new LevelTwoBuilder();
        var director = new LevelDirector();
        director.BuildLevel(builder, fluffyFactory, banditFactory, _levelMediator);
        _level = builder.GetResult();

        _levelMediator.SetTargetPosition(_level.TargetNodes[0].Position);

        _waveManager = new WaveManager(_level.ScenarioLevel);

        var defenderCreator = new ConcreteDefenderCreator(_flyweightFactory);
        var defenderMutator = new DefenderMutator();
        _placementController = new PlacementController(_level.SlotsLocationDefenders, _levelMediator, defenderCreator,
            defenderMutator);

        ICommand pauseCommand = new ChangeScreenCommand(_context,
            new PauseScreenState(_context, _mediator, _gameInstance, this, _levelId, _flyweightFactory));
        ICommand selectWoolly = new SelectDefenderCommand(_placementController, DefenderType.WoollyBully);
        ICommand selectSpray = new SelectDefenderCommand(_placementController, DefenderType.BadKittySpray);

        _fieldClickCommand = new FieldClickCommand(_mediator, _placementController);

        var woollyIcon = _flyweightFactory.GetFlyweight("Defenders/WoollyBully");
        var sprayIcon = _flyweightFactory.GetFlyweight("Defenders/BadKittySpray");

        _uiButtons = new List<UIButton>
        {
            new(_mediator, new Rectangle(50, 50, 100, 100), selectWoolly, woollyIcon),
            new(_mediator, new Rectangle(160, 50, 100, 100), selectSpray, sprayIcon)
        };

        _keys = new List<KeyboardKey> { new(_mediator, Keys.Escape, pauseCommand) };

        _mediator.SetCurrentScreenElements(_uiButtons, _keys, _fieldClickCommand);

        _pixelTexture = new Texture2D(_gameInstance.GraphicsDevice, 1, 1);
        _pixelTexture.SetData(new[] { Color.White });

        _isInitialized = true;
    }

    public override void Update(GameTime gameTime)
    {
        _levelMediator.Update(gameTime);
        _waveManager.Update(gameTime);

        if (_levelMediator.IsChickenDead)
            _context.ChangeState(new LoseScreenState(_context, _mediator, _gameInstance, this, _flyweightFactory));
        else if (_waveManager.IsLevelComplete && _levelMediator.CatsCount == 0) _context.ChangeState(new WinScreenState(_context, _mediator, _gameInstance, this, _flyweightFactory));
    }

    public override void Draw(SpriteBatch spriteBatch)
    {
        base.Draw(spriteBatch);
        _placementController.Draw(spriteBatch, _pixelTexture);
        _levelMediator.Draw(spriteBatch);
        foreach (var button in _uiButtons) button.Draw(spriteBatch);
    }
}