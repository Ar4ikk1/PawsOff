using Microsoft.Xna.Framework;
using PawsOff.Level.Placement.Modifiers;

namespace PawsOff.Level.Placement;

public class PlacementSlot
{
    public Rectangle Bounds { get; private set; }
    private ISlotModifier _modifier;

    public PlacementSlot(Rectangle bounds, ISlotModifier modifier)
    {
        Bounds = bounds;
        _modifier = modifier;
    }

    public IDefender PlaceDefender(IDefender defender)
    {
        return _modifier.ApplyBuff(defender);
    }
}