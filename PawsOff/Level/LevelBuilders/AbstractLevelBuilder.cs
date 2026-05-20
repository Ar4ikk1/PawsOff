using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework.Graphics;
using PawsOff.Characters.Cats.FactoryMethod;
using PawsOff.Level.Graph;
using PawsOff.Level.Placement;
using PawsOff.Level.Scenario;
using PawsOff.Mediator;

namespace PawsOff.Level.LevelBuilders;

public abstract class AbstractLevelBuilder
{
    protected Queue<ScenarioStep> _scenarioLevel;
    protected List<PlacementSlot> _slotsLocationDefenders;
    protected List<RoomNode> _startNodes;
    protected List<RoomNode> _targetNodes;

    protected AbstractLevelBuilder()
    {
        Reset();
    }

    public abstract void SetLevelGraph();
    // Оновлена сигнатура: тепер білдер отримує фабрики для створення сценарію
    public abstract void SetScenarioLevel(CatFactory fluffyFactory, CatFactory banditFactory, ILevelMediator mediator);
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

    public LevelModel GetResult()
    {
        if (_startNodes == null || _startNodes.Count < 1 ||
            _targetNodes == null || _targetNodes.Count < 1 ||
            _scenarioLevel == null ||
            _slotsLocationDefenders == null || _slotsLocationDefenders.Count < 1)
            throw new InvalidOperationException("Білдер не завершив усі кроки!");

        var result = new LevelModel
        {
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
        _startNodes = new List<RoomNode>();
        _targetNodes = new List<RoomNode>();
        _scenarioLevel = new Queue<ScenarioStep>();
        _slotsLocationDefenders = new List<PlacementSlot>();
    }
}