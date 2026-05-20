using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;

namespace PawsOff.Input;

public class InputController : BaseColleague
{
    private KeyboardState _previousKeyboardState;
    private MouseState _previousMouseState;

    public InputController(GameUIMediator mediator) : base(mediator)
    {
        _previousMouseState = Mouse.GetState();
        _previousKeyboardState = Keyboard.GetState();
    }

    public Point CurrentMousePosition { get; private set; }
    public Keys LastPressedKey { get; private set; }

    public void Update()
    {
        var currentMouse = Mouse.GetState();
        var currentKeyboard = Keyboard.GetState();

        if (currentMouse.LeftButton == ButtonState.Pressed && _previousMouseState.LeftButton == ButtonState.Released)
        {
            CurrentMousePosition = new Point(currentMouse.X, currentMouse.Y);
            _mediator.OnMouseClick();
        }

        var pressedKeys = currentKeyboard.GetPressedKeys();
        foreach (var key in pressedKeys)
            if (_previousKeyboardState.IsKeyUp(key))
            {
                LastPressedKey = key;
                _mediator.OnKeyPressed();
            }

        _previousMouseState = currentMouse;
        _previousKeyboardState = currentKeyboard;
    }
}