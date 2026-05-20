using System.Collections.Generic;
using Microsoft.Xna.Framework.Graphics;
using PawsOff.Interfaces;
using PawsOff.Level.Graph;
using PawsOff.Level.Placement;
using PawsOff.Level.Scenario;

namespace PawsOff.Level;

public class LevelModel
{
    public required List<RoomNode> StartNodes { get; init; }
    public required List<RoomNode> TargetNodes { get; init; }
    public required Queue<ScenarioStep> ScenarioLevel { get; init; }
    public required List<PlacementSlot> SlotsLocationDefenders { get; init; }
}