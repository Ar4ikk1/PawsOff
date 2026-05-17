using PawsOff.Interfaces;
using PawsOff.UI.ScreenStates;

namespace PawsOff.UI.ScreenCommands
{
    public class ChangeScreenCommand : ICommand
    {
        private ScreenContext _context;

        private IGameState _targetState;

        public ChangeScreenCommand(ScreenContext context, IGameState targetState)
        {
            _context = context;
            _targetState = targetState;
        }

        public void Execute()
        {
            _context.ChangeState(_targetState);
        }
    }
}
