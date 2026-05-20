using Microsoft.Xna.Framework;

namespace PawsOff.Level.Placement;

public class PlacementSlot
{
    public PlacementSlot(Rectangle bounds)
    {
        Bounds = bounds;
    }

    public Rectangle Bounds { get; private set; }
    public bool IsOccupied { get; set; } = false;
}