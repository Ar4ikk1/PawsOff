using System;
using System.Collections.Generic;
using PawsOff.Characters.Cats.FactoryMethod;
using PawsOff.Interfaces;
using PawsOff.Level.Graph;
using PawsOff.Mediator;

namespace PawsOff.Level.Commands;

public class SpawnCatCommand : ICommand
{
    private static readonly Random _random = new();
    private readonly CatFactory _factory;
    private readonly ILevelMediator _mediator;
    private readonly List<RoomNode> _spawnNodes;

    public SpawnCatCommand(CatFactory factory, List<RoomNode> spawnNodes, ILevelMediator mediator)
    {
        _factory = factory;
        _spawnNodes = spawnNodes;
        _mediator = mediator;
    }

    public void Execute()
    {
        var spawnNode = _spawnNodes[_random.Next(_spawnNodes.Count)];
        var cat = _factory.CreateCat(spawnNode);
        _mediator.AddCat(cat);
    }
}