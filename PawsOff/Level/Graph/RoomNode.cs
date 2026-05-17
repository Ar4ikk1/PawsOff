using Microsoft.Xna.Framework;
using System.Collections.Generic;

namespace PawsOff.Level.Graph;

public class RoomNode
{
    public Vector2 Position { get; private set; }

    public RoomNodeType Type { get; private set; }

    public int Height { get; private set; }

    public int DistanceToTarget { get; set; }

    public List<RoomNode> Neighbors { get; private set; }

    public RoomNode(Vector2 position, RoomNodeType type, int height)
    {
        Position = position;
        Type = type;
        Height = height;
        Neighbors = new List<RoomNode>();
        DistanceToTarget = int.MaxValue;
    }

    public void AddNeighbor(RoomNode neighbor)
    {
        if (!Neighbors.Contains(neighbor)) Neighbors.Add(neighbor);
    }
}