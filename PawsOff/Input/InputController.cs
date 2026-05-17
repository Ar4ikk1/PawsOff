using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;

namespace PawsOff.Input
{
    public class InputController : BaseColleague
    {
        private MouseState _previousMouseState;
        private KeyboardState _previousKeyboardState;

        public Point CurrentMousePosition { get; private set; }
        public Keys LastPressedKey { get; private set; }

        public InputController(GameUIMediator mediator) : base(mediator)
        {
            _previousMouseState = Mouse.GetState();
            _previousKeyboardState = Keyboard.GetState();
        }

        public void Update()
        {
            MouseState currentMouse = Mouse.GetState();
            KeyboardState currentKeyboard = Keyboard.GetState();

            if (currentMouse.LeftButton == ButtonState.Pressed && _previousMouseState.LeftButton == ButtonState.Released)
            {
                CurrentMousePosition = new Point(currentMouse.X, currentMouse.Y);
                _mediator.OnMouseClick();
            }

            Keys[] pressedKeys = currentKeyboard.GetPressedKeys();
            foreach (Keys key in pressedKeys)
            {
                if (_previousKeyboardState.IsKeyUp(key))
                {
                    LastPressedKey = key;
                    _mediator.OnKeyPressed();
                }
            }

            _previousMouseState = currentMouse;
            _previousKeyboardState = currentKeyboard;
        }
    }
}
