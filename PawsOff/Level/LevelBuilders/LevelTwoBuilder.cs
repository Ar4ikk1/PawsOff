using Microsoft.Xna.Framework;
using PawsOff.Characters.Cats.FactoryMethod;
using PawsOff.Level.Commands;
using PawsOff.Level.Graph;
using PawsOff.Level.Placement;
using PawsOff.Level.Scenario;
using PawsOff.Mediator;

namespace PawsOff.Level.LevelBuilders;

public class LevelTwoBuilder : AbstractLevelBuilder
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
        var node1ThirdWay = new RoomNode(new Vector2(610f, 515f), RoomNodeType.Window, 2);
        var node2ThirdWay = new RoomNode(new Vector2(545f, 330f), RoomNodeType.Cabinet, 3);
        var node3ThirdWay = new RoomNode(new Vector2(315f, 330f), RoomNodeType.Cabinet, 3);
        var node4FirstSecondAndThirdWay = new RoomNode(new Vector2(170f, 915f), RoomNodeType.Floor, 0);
        var node5FirstSecondAndThirdWay = new RoomNode(new Vector2(-250f, 1160f), RoomNodeType.Floor, 0);
        var node1FourthWay = new RoomNode(new Vector2(1200f, 565f), RoomNodeType.Table, 2);
        var node2FourthWay = new RoomNode(new Vector2(1280f, 590f), RoomNodeType.Table, 2);
        var node3FourthWay = new RoomNode(new Vector2(1395f, 585f), RoomNodeType.Table, 2);
        var node1FifthWay = new RoomNode(new Vector2(980f, 505f), RoomNodeType.Window, 2);
        var node2FifthWay = new RoomNode(new Vector2(1275f, 500f), RoomNodeType.Window, 2);
        var node3FifthWay = new RoomNode(new Vector2(1360f, 450f), RoomNodeType.Curtain, 3);
        var node4FourthAndFifthWay = new RoomNode(new Vector2(1485f, 810f), RoomNodeType.Floor, 0);
        var node5FourthAndFifthWay = new RoomNode(new Vector2(2170f, 1123f), RoomNodeType.Floor, 0);

        node0.AddNeighbor(node1FirstWay);
        node0.AddNeighbor(node1SecondWay);
        node0.AddNeighbor(node1ThirdWay);
        node0.AddNeighbor(node1FourthWay);
        node0.AddNeighbor(node1FifthWay);

        node1FirstWay.AddNeighbor(node0);
        node1FirstWay.AddNeighbor(node2FirstWay);
        node2FirstWay.AddNeighbor(node1FirstWay);
        node2FirstWay.AddNeighbor(node3FirstWay);
        node3FirstWay.AddNeighbor(node2FirstWay);
        node3FirstWay.AddNeighbor(node4FirstSecondAndThirdWay);

        node1SecondWay.AddNeighbor(node0);
        node1SecondWay.AddNeighbor(node2SecondWay);
        node2SecondWay.AddNeighbor(node1SecondWay);
        node2SecondWay.AddNeighbor(node3SecondWay);
        node3SecondWay.AddNeighbor(node2SecondWay);
        node3SecondWay.AddNeighbor(node4FirstSecondAndThirdWay);

        node1ThirdWay.AddNeighbor(node0);
        node1ThirdWay.AddNeighbor(node2ThirdWay);
        node2ThirdWay.AddNeighbor(node1ThirdWay);
        node2ThirdWay.AddNeighbor(node3ThirdWay);
        node3ThirdWay.AddNeighbor(node2ThirdWay);
        node3ThirdWay.AddNeighbor(node4FirstSecondAndThirdWay);

        node4FirstSecondAndThirdWay.AddNeighbor(node3FirstWay);
        node4FirstSecondAndThirdWay.AddNeighbor(node3SecondWay);
        node4FirstSecondAndThirdWay.AddNeighbor(node3ThirdWay);
        node4FirstSecondAndThirdWay.AddNeighbor(node5FirstSecondAndThirdWay);
        node5FirstSecondAndThirdWay.AddNeighbor(node4FirstSecondAndThirdWay);

        node1FourthWay.AddNeighbor(node0);
        node1FourthWay.AddNeighbor(node1FourthWay);
        node2FourthWay.AddNeighbor(node1FourthWay);
        node2FourthWay.AddNeighbor(node3FourthWay);
        node3FourthWay.AddNeighbor(node2FourthWay);
        node3FourthWay.AddNeighbor(node4FourthAndFifthWay);

        node1FifthWay.AddNeighbor(node0);
        node1FifthWay.AddNeighbor(node2FifthWay);
        node2FifthWay.AddNeighbor(node1FifthWay);
        node2FifthWay.AddNeighbor(node3FifthWay);
        node3FifthWay.AddNeighbor(node2FifthWay);
        node3FifthWay.AddNeighbor(node4FourthAndFifthWay);

        node4FourthAndFifthWay.AddNeighbor(node3FourthWay);
        node4FourthAndFifthWay.AddNeighbor(node3FifthWay);
        node4FourthAndFifthWay.AddNeighbor(node5FourthAndFifthWay);
        node5FourthAndFifthWay.AddNeighbor(node4FourthAndFifthWay);

        _startNodes.Add(node5FirstSecondAndThirdWay);
        _startNodes.Add(node5FourthAndFifthWay);
        _targetNodes.Add(node0);
    }

    public override void SetScenarioLevel(CatFactory fluffyFactory, CatFactory banditFactory, ILevelMediator mediator)
    {
        // ХВИЛЯ 1
        _scenarioLevel.Enqueue(new ScenarioStep(new SpawnCatCommand(fluffyFactory, _startNodes, mediator), 2f));
        _scenarioLevel.Enqueue(new ScenarioStep(new SpawnCatCommand(fluffyFactory, _startNodes, mediator), 0.8f));

        // ХВИЛЯ 2
        _scenarioLevel.Enqueue(new ScenarioStep(new SpawnCatCommand(banditFactory, _startNodes, mediator), 5f));
        _scenarioLevel.Enqueue(new ScenarioStep(new SpawnCatCommand(fluffyFactory, _startNodes, mediator), 0.8f));

        // ХВИЛЯ 3
        _scenarioLevel.Enqueue(new ScenarioStep(new SpawnCatCommand(banditFactory, _startNodes, mediator), 5f));
        _scenarioLevel.Enqueue(new ScenarioStep(new SpawnCatCommand(banditFactory, _startNodes, mediator), 1.0f));
        _scenarioLevel.Enqueue(new ScenarioStep(new SpawnCatCommand(fluffyFactory, _startNodes, mediator), 0.6f));
        _scenarioLevel.Enqueue(new ScenarioStep(new SpawnCatCommand(fluffyFactory, _startNodes, mediator), 0.6f));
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
        _slotsLocationDefenders.Add(new PlacementSlot(new Rectangle(340, 310, 100, 20)));
        _slotsLocationDefenders.Add(new PlacementSlot(new Rectangle(445, 340, 100, 20)));
        _slotsLocationDefenders.Add(new PlacementSlot(new Rectangle(1160, 550, 100, 20)));
        _slotsLocationDefenders.Add(new PlacementSlot(new Rectangle(1475, 850, 100, 20)));
        _slotsLocationDefenders.Add(new PlacementSlot(new Rectangle(675, 510, 100, 20)));
        _slotsLocationDefenders.Add(new PlacementSlot(new Rectangle(890, 510, 100, 20)));
        _slotsLocationDefenders.Add(new PlacementSlot(new Rectangle(1190, 500, 100, 20)));
    }
}