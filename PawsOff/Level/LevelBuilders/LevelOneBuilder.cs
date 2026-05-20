using Microsoft.Xna.Framework;
using PawsOff.Characters.Cats.FactoryMethod;
using PawsOff.Level.Commands;
using PawsOff.Level.Graph;
using PawsOff.Level.Placement;
using PawsOff.Level.Scenario;
using PawsOff.Mediator;

namespace PawsOff.Level.LevelBuilders;

public class LevelOneBuilder : AbstractLevelBuilder
{
    public override void SetLevelGraph()
    {
        var node0 = new RoomNode(new Vector2(980f, 555f), RoomNodeType.Table, 2);
        var node1FirstWay = new RoomNode(new Vector2(620f, 615f), RoomNodeType.Table, 2);
        var node2FirstWay = new RoomNode(new Vector2(450f, 645f), RoomNodeType.CabinetShelf, 1);
        var node3FirstWay = new RoomNode(new Vector2(440f, 795f), RoomNodeType.CabinetShelf, 0);
        var node1SecondWay = new RoomNode(new Vector2(1170f, 605f), RoomNodeType.Table, 2);
        var node3SecondWay = new RoomNode(new Vector2(1115f, 905f), RoomNodeType.Floor, 0);
        var node2SecondWay = new RoomNode(new Vector2(1215f, 695f), RoomNodeType.Chair, 1);
        var node4 = new RoomNode(new Vector2(170f, 915f), RoomNodeType.Floor, 0);
        var node5 = new RoomNode(new Vector2(-250f, 1160f), RoomNodeType.Floor, 0);

        node0.AddNeighbor(node1FirstWay);
        node0.AddNeighbor(node1SecondWay);

        node1FirstWay.AddNeighbor(node0);
        node1FirstWay.AddNeighbor(node2FirstWay);
        node2FirstWay.AddNeighbor(node1FirstWay);
        node2FirstWay.AddNeighbor(node3FirstWay);
        node3FirstWay.AddNeighbor(node2FirstWay);
        node3FirstWay.AddNeighbor(node4);

        node1SecondWay.AddNeighbor(node0);
        node1SecondWay.AddNeighbor(node2SecondWay);
        node2SecondWay.AddNeighbor(node1SecondWay);
        node2SecondWay.AddNeighbor(node3SecondWay);
        node3SecondWay.AddNeighbor(node2SecondWay);
        node3SecondWay.AddNeighbor(node4);

        node4.AddNeighbor(node3FirstWay);
        node4.AddNeighbor(node3SecondWay);
        node4.AddNeighbor(node5);
        node5.AddNeighbor(node4);

        _startNodes.Add(node5);
        _targetNodes.Add(node0);
    }

    public override void SetScenarioLevel(CatFactory fluffyFactory, CatFactory banditFactory, ILevelMediator mediator)
    {
        // ХВИЛЯ 1: Один Fluffy (через 3 сек після старту)
        _scenarioLevel.Enqueue(new ScenarioStep(new SpawnCatCommand(fluffyFactory, _startNodes, mediator), 3f));

        // ХВИЛЯ 2: Два Fluffy
        _scenarioLevel.Enqueue(new ScenarioStep(new SpawnCatCommand(fluffyFactory, _startNodes, mediator), 5f)); 
        _scenarioLevel.Enqueue(new ScenarioStep(new SpawnCatCommand(fluffyFactory, _startNodes, mediator), 0.8f)); // Затримка 0.8с

        // ХВИЛЯ 3: Один WetBandit
        _scenarioLevel.Enqueue(new ScenarioStep(new SpawnCatCommand(banditFactory, _startNodes, mediator), 5f));

        // ХВИЛЯ 4 (БОС): Три коти з інтервалом
        _scenarioLevel.Enqueue(new ScenarioStep(new SpawnCatCommand(banditFactory, _startNodes, mediator), 5f));
        _scenarioLevel.Enqueue(new ScenarioStep(new SpawnCatCommand(fluffyFactory, _startNodes, mediator), 0.8f));
        _scenarioLevel.Enqueue(new ScenarioStep(new SpawnCatCommand(fluffyFactory, _startNodes, mediator), 0.8f));
    }

    public override void SetSlotsLocationDefenders()
    {
        _slotsLocationDefenders.Add(new PlacementSlot(new Rectangle(190, 950, 100, 20)));
        _slotsLocationDefenders.Add(new PlacementSlot(new Rectangle(425, 850, 100, 20)));
        _slotsLocationDefenders.Add(new PlacementSlot(new Rectangle(670, 610, 100, 20)));
        _slotsLocationDefenders.Add(new PlacementSlot(new Rectangle(870, 600, 100, 20)));
        _slotsLocationDefenders.Add(new PlacementSlot(new Rectangle(1080, 605, 100, 20)));
        _slotsLocationDefenders.Add(new PlacementSlot(new Rectangle(1135, 665, 100, 20)));
        _slotsLocationDefenders.Add(new PlacementSlot(new Rectangle(1255, 710, 100, 20)));
        _slotsLocationDefenders.Add(new PlacementSlot(new Rectangle(1030, 925, 100, 20)));
    }
}