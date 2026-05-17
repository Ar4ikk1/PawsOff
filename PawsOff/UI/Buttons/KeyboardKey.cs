using Microsoft.Xna.Framework.Input;
using PawsOff.Input;
using PawsOff.Interfaces;

namespace PawsOff.UI.Buttons
{
    public class KeyboardKey : Clickable
    {
        public Keys TargetKey { get; private set; }

        public KeyboardKey(GameUIMediator mediator, Keys targetKey, ICommand command)
            : base(mediator, command)
        {
            TargetKey = targetKey;
        }
    }
}
