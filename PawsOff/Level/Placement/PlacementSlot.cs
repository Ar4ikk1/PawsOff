using Microsoft.Xna.Framework;

namespace PawsOff.Level.Placement;

public class PlacementSlot
{
    public Rectangle Bounds { get; private set; }

    public PlacementSlot(Rectangle bounds)
    {
        Bounds = bounds;
    }
}