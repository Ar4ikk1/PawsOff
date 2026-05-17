using Microsoft.Xna.Framework;
using PawsOff.Input;
using PawsOff.Interfaces;
namespace PawsOff.UI.Buttons
{
    public class UIButton : Clickable
    {
        public Rectangle Bounds { get; private set; }

        public UIButton(GameUIMediator mediator, Rectangle bounds, ICommand command) : base(mediator, command)
        {
            Bounds = bounds;
        }
    }
}
