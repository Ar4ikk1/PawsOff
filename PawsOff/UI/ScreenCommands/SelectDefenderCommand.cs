using PawsOff.Characters.Defenders.FactoryMethod;
using PawsOff.Interfaces;
using PawsOff.UI.Controlers;

namespace PawsOff.UI.ScreenCommands;

public class SelectDefenderCommand : ICommand
{
    private PlacementController _placementController;
    private DefenderType _defenderType;

    public SelectDefenderCommand(PlacementController placementController, DefenderType defenderType)
    {
        _placementController = placementController;
        _defenderType = defenderType;
    }

    public void Execute()
    {
        _placementController.SelectDefender(_defenderType);
    }
}