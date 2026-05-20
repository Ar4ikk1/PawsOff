using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using PawsOff.Input;
using PawsOff.Interfaces;
using PawsOff.UI.Buttons;
using PawsOff.UI.ScreenCommands;
using PawsOff.UI.TexturesFlyweight;
using System.Collections.Generic;
using PawsOff.Characters.Cats.FactoryMethod;
using PawsOff.Characters.Defenders.Decorator;
using PawsOff.Characters.Defenders.FactoryMethod;
using PawsOff.Level;
using PawsOff.Level.LevelBuilders;
using PawsOff.Level.Scenario;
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
        private WaveManager _waveManager;
        
        private List<UIButton> _uiButtons;
        private Texture2D _pixelTexture; 

        // Додані поля для збереження стану між паузами
        private bool _isInitialized = false;
        private List<KeyboardKey> _keys;
        private ICommand _fieldClickCommand;

        public GameplayState(ScreenContext context, GameUIMediator mediator, Game gameInstance, int levelId, SpriteFlyweightFactory flyweightFactory) : base(context, flyweightFactory) {
            _mediator = mediator;
            _gameInstance = gameInstance;
            _levelId = levelId;
        }

        public override void Enter() {
            // Якщо повертаємося з паузи, просто відновлюємо керування та виходимо
            if (_isInitialized) {
                _mediator.SetCurrentScreenElements(_uiButtons, _keys, _fieldClickCommand);
                return;
            }

            _backgroundSprite = _flyweightFactory.GetFlyweight("level");

            // 1. Створюємо медіатора ДО білдера
            _levelMediator = new LevelMediator();

            // 2. Створюємо фабрики котів (вони потрібні білдеру для сценарію)
            CatFactory fluffyFactory = new FluffyFactory(_levelMediator, _flyweightFactory);
            CatFactory banditFactory = new WetBanditFactory(_levelMediator, _flyweightFactory);

            // 3. Будуємо рівень і передаємо йому фабрики
            AbstractLevelBuilder builder = _levelId == 1 ? new LevelOneBuilder() : new LevelTwoBuilder();
            LevelDirector director = new LevelDirector();
            director.BuildLevel(builder, fluffyFactory, banditFactory, _levelMediator);
            _level = builder.GetResult();
            
            // 4. Тепер граф готовий, повідомляємо медіатору координати курочки
            _levelMediator.SetTargetPosition(_level.TargetNodes[0].Position);

            // 5. Ініціалізуємо WaveManager
            _waveManager = new WaveManager(_level.ScenarioLevel);

            // 6. Ініціалізуємо PlacementController
            var defenderCreator = new ConcreteDefenderCreator(_flyweightFactory);
            var defenderMutator = new DefenderMutator();
            _placementController = new PlacementController(_level.SlotsLocationDefenders, _levelMediator, defenderCreator, defenderMutator);
            
            // 7. Налаштовуємо UI
            ICommand pauseCommand = new ChangeScreenCommand(_context, new PauseScreenState(_context, _mediator, _gameInstance, this, _levelId, _flyweightFactory));
            ICommand selectWoolly = new SelectDefenderCommand(_placementController, DefenderType.WoollyBully);
            ICommand selectSpray = new SelectDefenderCommand(_placementController, DefenderType.BadKittySpray);
            
            // Зберігаємо команду в поле класу
            _fieldClickCommand = new FieldClickCommand(_mediator, _placementController);

            var woollyIcon = _flyweightFactory.GetFlyweight("Defenders/WoollyBully"); 
            var sprayIcon = _flyweightFactory.GetFlyweight("Defenders/BadKittySpray");

            _uiButtons = new List<UIButton> {
                new UIButton(_mediator, new Rectangle(50, 50, 100, 100), selectWoolly, woollyIcon), 
                new UIButton(_mediator, new Rectangle(160, 50, 100, 100), selectSpray, sprayIcon)  
            };
            
            // Зберігаємо клавіші в поле класу
            _keys = new List<KeyboardKey> { new KeyboardKey(_mediator, Keys.Escape, pauseCommand) };
            
            _mediator.SetCurrentScreenElements(_uiButtons, _keys, _fieldClickCommand);
            
            _pixelTexture = new Texture2D(_gameInstance.GraphicsDevice, 1, 1);
            _pixelTexture.SetData(new[] { Color.White });

            // Позначаємо рівень як успішно ініціалізований
            _isInitialized = true;
        }

        public override void Update(GameTime gameTime) {
            // Оновлюємо фізику і таймери появи хвиль
            _levelMediator.Update(gameTime);
            _waveManager.Update(gameTime);

            // ОРКЕСТРАЦІЯ: Перевіряємо умови перемоги та поразки
            if (_levelMediator.IsChickenDead) {
                // Кіт дійшов до курочки! 
                _context.ChangeState(new LoseScreenState(_context, _mediator, _gameInstance, _flyweightFactory));
            }
            else if (_waveManager.IsLevelComplete && _levelMediator.CatsCount == 0) {
                // Всі коти заспавнилися і всіх переможено (втекли)
                _context.ChangeState(new WinScreenState(_context, _mediator, _gameInstance, _flyweightFactory));
            }
        }

        public override void Draw(SpriteBatch spriteBatch) {
            base.Draw(spriteBatch);
            _placementController.Draw(spriteBatch, _pixelTexture);
            _levelMediator.Draw(spriteBatch);
            foreach (var button in _uiButtons) button.Draw(spriteBatch);
        }
    }
}
