using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using PawsOff.Input;
using PawsOff.Interfaces;
using PawsOff.UI.Buttons;
using PawsOff.UI.ScreenCommands;
using PawsOff.UI.TexturesFlyweight;
using System.Collections.Generic;
using PawsOff.Characters.Defenders.Decorator;
using PawsOff.Characters.Defenders.FactoryMethod;
using PawsOff.Level;
using PawsOff.Level.LevelBuilders;
using PawsOff.Mediator;
using PawsOff.UI.Controlers;


namespace PawsOff.UI.ScreenStates
{
    public class GameplayState : BaseGameState
    {
        private GameUIMediator _mediator;
        private Game _gameInstance;
        private int _levelId;

        private LevelModel _level;
        private LevelMediator _levelMediator;
        private PlacementController _placementController;
        
        public GameplayState(ScreenContext context, GameUIMediator mediator, Game gameInstance, int levelId, SpriteFlyweightFactory flyweightFactory) : base(context, flyweightFactory)
        {
            _mediator = mediator;
            _gameInstance = gameInstance;
            _levelId = levelId;
        }

        public override void Enter()
        {
            AbstractLevelBuilder builder = _levelId == 1 ? new LevelOneBuilder() : new LevelTwoBuilder();
            LevelDirector director = new LevelDirector();
            director.BuildLevel(builder);
            _level = builder.GetResult();
            
            _backgroundSprite = _flyweightFactory.GetFlyweight("level");

            _levelMediator = new LevelMediator(_level.TargetNodes[0].Position);
            var defenderCreator = new ConcreteDefenderCreator(_flyweightFactory);
            var defenderMutator = new DefenderMutator();
            _placementController = new PlacementController(_level.SlotsLocationDefenders, _levelMediator, defenderCreator, defenderMutator);
            
            ICommand pauseCommand = new ChangeScreenCommand(_context, new PauseScreenState(_context, _mediator, _gameInstance, this, _levelId, _flyweightFactory));

            ICommand selectWoolly = new SelectDefenderCommand(_placementController, DefenderType.WoollyBully);
            ICommand selectSpray = new SelectDefenderCommand(_placementController, DefenderType.BadKittySpray);
            
            // Команда для кліку по ігровому полю
            ICommand fieldClickCommand = new FieldClickCommand(_mediator, _placementController);

            List<UIButton> buttons = new List<UIButton>
            {
                new UIButton(_mediator, new Rectangle(50, 50, 100, 100), selectWoolly), // Кнопка WoollyBully
                new UIButton(_mediator, new Rectangle(160, 50, 100, 100), selectSpray)  // Кнопка BadKittySpray
            };
            
            List<KeyboardKey> keys = new List<KeyboardKey>
            {
                new KeyboardKey(_mediator, Keys.Escape, pauseCommand)
            };

            _mediator.SetCurrentScreenElements(buttons, keys, fieldClickCommand);
            
            //TODO cat command
        }

        public override void Update(GameTime gameTime)
        {
            _levelMediator.Update(gameTime);
            
            //TODO cat command
        }

        public override void Draw(SpriteBatch spriteBatch)
        {
            base.Draw(spriteBatch);
            //TODO
            // Texture2D pixel = _flyweightFactory.GetFlyweight("pixel_texture").GetIntrinsicTexture(); // Або створити 1x1 текстуру
            // _placementController.Draw(spriteBatch, pixel);
            // 3. Малюємо котів, захисників і снаряди
            _levelMediator.Draw(spriteBatch);
        }
    }
}
