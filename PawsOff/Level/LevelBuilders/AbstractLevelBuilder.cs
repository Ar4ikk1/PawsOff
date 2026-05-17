using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework.Graphics;
using PawsOff.Level.Graph;
using PawsOff.Level.Placement;
using PawsOff.Level.Scenario;

namespace PawsOff.Level.LevelBuilders;

public abstract class AbstractLevelBuilder
{
    protected Texture2D _background;
    protected Queue<ScenarioStep> _scenarioLevel;
    protected List<PlacementSlot> _slotsLocationDefenders;
    protected List<RoomNode> _startNodes;
    protected List<RoomNode> _targetNodes;

    protected AbstractLevelBuilder()
    {
        Reset();
    }


    public abstract void SetBackground();
    public abstract void SetLevelGraph();
    public abstract void SetScenarioLevel();
    public abstract void SetSlotsLocationDefenders();

    public void CountNodesToTarget()
    {
        if (_targetNodes == null || _targetNodes.Count == 0) return;

        foreach (var target in _targetNodes) target.DistanceToTarget = 0;

        var graph = new RoomGraph(_targetNodes);

        var iterator = graph.CreateIterator();
        var current = iterator.First();

        while (!iterator.IsDone())
        {
            foreach (var neighbor in current.Neighbors)
                if (neighbor.DistanceToTarget == int.MaxValue)
                    neighbor.DistanceToTarget = current.DistanceToTarget + 1;

            current = iterator.Next();
        }
    }

    public Level GetResult()
    {
        if (_background == null ||
            _startNodes == null || _startNodes.Count < 1 ||
            _targetNodes == null || _targetNodes.Count < 1 ||
            _scenarioLevel == null || _scenarioLevel.Count < 1 ||
            _slotsLocationDefenders == null || _slotsLocationDefenders.Count < 1)
            throw new InvalidOperationException();

        var result = new Level
        {
            Background = _background,
            StartNodes = _startNodes,
            TargetNodes = _targetNodes,
            ScenarioLevel = _scenarioLevel,
            SlotsLocationDefenders = _slotsLocationDefenders
        };
        Reset();
        return result;
    }

    private void Reset()
    {
        _background = null;
        _startNodes = new List<RoomNode>();
        _targetNodes = new List<RoomNode>();
        _scenarioLevel = new Queue<ScenarioStep>();
        _slotsLocationDefenders = new List<PlacementSlot>();
    }
}