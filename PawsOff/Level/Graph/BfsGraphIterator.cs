using System.Collections.Generic;
using PawsOff.Interfaces;

namespace PawsOff.Level.Graph;

public class BfsGraphIterator : IIterator<RoomNode>
{
    private readonly RoomGraph _graph;
    private readonly Queue<RoomNode> _queue;
    private readonly HashSet<RoomNode> _visited;
    private RoomNode _current;

    public BfsGraphIterator(RoomGraph graph)
    {
        _graph = graph;
        _queue = new Queue<RoomNode>();
        _visited = new HashSet<RoomNode>();
        First();
    }

    public RoomNode First()
    {
        _queue.Clear();
        _visited.Clear();
        _current = null;

        foreach (var node in _graph.StartNodes)
        {
            _queue.Enqueue(node);
            _visited.Add(node);
        }

        return Next();
    }

    public RoomNode Next()
    {
        if (_queue.Count == 0)
        {
            _current = null;
            return null;
        }

        _current = _queue.Dequeue();

        foreach (var neighbor in _current.Neighbors)
            if (!_visited.Contains(neighbor))
            {
                _visited.Add(neighbor);
                _queue.Enqueue(neighbor);
            }

        return _current;
    }

    public bool IsDone()
    {
        return _current == null && _queue.Count == 0;
    }

    public RoomNode CurrentItem()
    {
        return _current;
    }
}