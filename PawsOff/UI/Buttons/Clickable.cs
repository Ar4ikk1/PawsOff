using PawsOff.Input;
using PawsOff.Interfaces;

namespace PawsOff.UI.Buttons
{
    public abstract class Clickable : BaseColleague
    {
        protected ICommand _command;

        public Clickable(GameUIMediator mediator, ICommand command) : base(mediator)
        {
            _command = command;
        }

        public virtual void OnClick()
        {
            _command?.Execute();
        }
    }
}
