using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using PawsOff.UI.Buttons;
using System.Collections.Generic;
namespace PawsOff.Input
{
    public class GameUIMediator
    {
        private InputController _inputController;

        private List<UIButton> _uiButtons;
        private List<KeyboardKey> _keyboardKeys;

        public GameUIMediator()
        {
            _uiButtons = new List<UIButton>();
            _keyboardKeys = new List<KeyboardKey>();
        }
        public void SetInputController(InputController inputController)
        {
            _inputController = inputController;
        }

        public void SetCurrentScreenElements(List<UIButton> buttons, List<KeyboardKey> keys)
        {
            _uiButtons = buttons ?? new List<UIButton>();
            _keyboardKeys = keys ?? new List<KeyboardKey>();
        }

        public void OnMouseClick()
        {
            Point clickPosition = _inputController.CurrentMousePosition;

            foreach (var button in _uiButtons)
            {
                if (button.Bounds.Contains(clickPosition))
                {
                    button.OnClick();
                    break;
                }
            }
        }

        public void OnKeyPressed()
        {
            Keys pressedKey = _inputController.LastPressedKey;

            foreach (var keyElement in _keyboardKeys)
            {
                if (keyElement.TargetKey == pressedKey)
                {
                    keyElement.OnClick();
                    break;
                }
            }
        }
    }
}
