using System.Collections.Generic;
using Microsoft.Xna.Framework;
using PawsOff.Interfaces;
using PawsOff.UI.Buttons;

namespace PawsOff.Input;

public class GameUIMediator
{
    private InputController _inputController;
    private List<KeyboardKey> _keyboardKeys;
    private List<UIButton> _uiButtons;

    private ICommand _unhandledClickCommand;

    public GameUIMediator()
    {
        _uiButtons = new List<UIButton>();
        _keyboardKeys = new List<KeyboardKey>();
    }

    public void SetInputController(InputController inputController)
    {
        _inputController = inputController;
    }

    public void SetCurrentScreenElements(List<UIButton> buttons, List<KeyboardKey> keys,
        ICommand unhandledClickCommand = null)
    {
        _uiButtons = buttons ?? new List<UIButton>();
        _keyboardKeys = keys ?? new List<KeyboardKey>();
        _unhandledClickCommand = unhandledClickCommand;
    }

    public Point GetCurrentMousePosition()
    {
        return _inputController?.CurrentMousePosition ?? Point.Zero;
    }

    public void OnMouseClick()
    {
        if (_inputController == null) return;

        var clickPosition = _inputController.CurrentMousePosition;
        var handledByUI = false;

        foreach (var button in _uiButtons)
            if (button.Bounds.Contains(clickPosition))
            {
                button.OnClick();
                handledByUI = true;
                break;
            }

        if (!handledByUI) _unhandledClickCommand?.Execute();
    }

    public void OnKeyPressed()
    {
        if (_inputController == null) return;

        var pressedKey = _inputController.LastPressedKey;

        foreach (var keyElement in _keyboardKeys)
            if (keyElement.TargetKey == pressedKey)
            {
                keyElement.OnClick();
                break;
            }
    }
}