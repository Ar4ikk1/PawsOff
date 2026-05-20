using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using PawsOff.Characters.Defenders.Decorator;
using PawsOff.Characters.Defenders.FactoryMethod;
using PawsOff.Level.Placement;
using PawsOff.Mediator;

namespace PawsOff.UI.Controlers;

public class PlacementController
{
    private readonly DefenderCreator _defenderCreator;
    private readonly DefenderMutator _defenderMutator;
    private readonly ILevelMediator _levelMediator;
    private readonly List<PlacementSlot> _slots;

    private bool _isPlacing;
    private DefenderType _selectedDefenderType;

    public PlacementController(List<PlacementSlot> slots, ILevelMediator levelMediator,
        DefenderCreator defenderCreator, DefenderMutator defenderMutator)
    {
        _slots = slots;
        _levelMediator = levelMediator;
        _defenderCreator = defenderCreator;
        _defenderMutator = defenderMutator;
    }

    public void SelectDefender(DefenderType type)
    {
        _selectedDefenderType = type;
        _isPlacing = true;
    }

    public void HandleFieldClick(Point mousePosition)
    {
        if (!_isPlacing) return;

        var placed = false;

        foreach (var slot in _slots)
            if (!slot.IsOccupied && slot.Bounds.Contains(mousePosition))
            {
                var spawnPos =
                    new Vector2(slot.Bounds.Center.X - 50, slot.Bounds.Center.Y - 50);
                var baseDefender = _defenderCreator.CreateDefender(_selectedDefenderType, spawnPos, _levelMediator);

                var mutatedDefender = _defenderMutator.Mutate(baseDefender, _levelMediator);

                _levelMediator.AddDefender(mutatedDefender);
                slot.IsOccupied = true;
                placed = true;
                break;
            }

        _isPlacing = false;
    }

    public void Draw(SpriteBatch spriteBatch, Texture2D highlightTexture)
    {
        if (!_isPlacing) return;

        foreach (var slot in _slots)
            if (!slot.IsOccupied)
                spriteBatch.Draw(highlightTexture, slot.Bounds, Color.Green * 0.5f);
    }
}