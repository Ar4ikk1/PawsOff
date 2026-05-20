using System;
using System.Collections.Generic;
using PawsOff.Characters.Cats;
using PawsOff.Characters.Cats.FactoryMethod;
using PawsOff.Interfaces;
using PawsOff.Level.Graph;
using PawsOff.Mediator;

namespace PawsOff.Level.Commands;

public class SpawnCatCommand : ICommand
{
    private readonly CatFactory _factory;
    private readonly List<RoomNode> _spawnNodes;
    private readonly ILevelMediator _mediator;
    private static readonly Random _random = new Random();

    // Приймаємо СПИСОК нод, щоб обробляти рівні з багатьма точками спавну
    public SpawnCatCommand(CatFactory factory, List<RoomNode> spawnNodes, ILevelMediator mediator)
    {
        _factory = factory;
        _spawnNodes = spawnNodes;
        _mediator = mediator;
    }

    public void Execute()
    {
        // Обираємо випадкову точку спавну
        RoomNode spawnNode = _spawnNodes[_random.Next(_spawnNodes.Count)];
        ICat cat = _factory.CreateCat(spawnNode);
        _mediator.AddCat(cat);
    }
}