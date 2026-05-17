using Microsoft.Xna.Framework;
using PawsOff.Interfaces;

namespace PawsOff.UI.ScreenCommands
{
    public class QuitGameCommand : ICommand
    {
        private Game _gameInstance;

        public QuitGameCommand(Game gameInstance)
        {
            _gameInstance = gameInstance;
        }

        public void Execute()
        {
            _gameInstance.Exit();
        }
    }
}
