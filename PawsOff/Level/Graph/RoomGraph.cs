using System.Collections.Generic;
using PawsOff.Interfaces;

namespace PawsOff.Level.Graph;

public class RoomGraph : IAggregate<RoomNode>
{
    public RoomGraph(List<RoomNode> startNodes)
    {
        StartNodes = startNodes;
    }

    public List<RoomNode> StartNodes { get; private set; }

    public IIterator<RoomNode> CreateIterator()
    {
        return new BfsGraphIterator(this);
    }
}