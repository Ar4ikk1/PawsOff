using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using PawsOff.Input;
using PawsOff.UI.ScreenStates;

namespace PawsOff;

public class Game1 : Game
{
    private GraphicsDeviceManager _graphics;
    private SpriteBatch _spriteBatch;

    private ScreenContext _screenContext;
    private GameUIMediator _mediator;
    private InputController _inputController;

    public Game1()
    {
        _graphics = new GraphicsDeviceManager(this);
        Content.RootDirectory = "Content";
        IsMouseVisible = true;

        _graphics.PreferredBackBufferWidth = GraphicsAdapter.DefaultAdapter.CurrentDisplayMode.Width;
        _graphics.PreferredBackBufferHeight = GraphicsAdapter.DefaultAdapter.CurrentDisplayMode.Height;

        _graphics.HardwareModeSwitch = false;

        _graphics.IsFullScreen = true;

        _graphics.ApplyChanges();
    }

    protected override void Initialize()
    {
        _mediator = new GameUIMediator();
        _inputController = new InputController(_mediator);
        _mediator.SetInputController(_inputController);

        _screenContext = new ScreenContext();

        MainMenuState mainMenu = new MainMenuState(_screenContext, _mediator, this);
        _screenContext.ChangeState(mainMenu);

        base.Initialize();
    }

    protected override void LoadContent()
    {
        _spriteBatch = new SpriteBatch(GraphicsDevice);
    }

    protected override void Update(GameTime gameTime)
    {

        _inputController.Update();

        _screenContext.Update(gameTime);

        base.Update(gameTime);
    }

    protected override void Draw(GameTime gameTime)
    {
        GraphicsDevice.Clear(Color.Black);

        _spriteBatch.Begin();

        _screenContext.Draw(_spriteBatch);

        _spriteBatch.End();

        base.Draw(gameTime);
    }
}