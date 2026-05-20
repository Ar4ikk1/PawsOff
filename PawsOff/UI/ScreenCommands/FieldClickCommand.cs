using Microsoft.Xna.Framework;
using PawsOff.Input;
using PawsOff.Interfaces;
using PawsOff.UI.Controlers;

namespace PawsOff.UI.ScreenCommands;

public class FieldClickCommand : BaseColleague, ICommand
{
    private PlacementController _placementController;

    public FieldClickCommand(GameUIMediator mediator, PlacementController placementController):base(mediator)
    {
        _placementController = placementController;
    }

    public void Execute()
    {
        Point mousePosition = _mediator.GetCurrentMousePosition();
        _placementController.HandleFieldClick(mousePosition);
    }
}