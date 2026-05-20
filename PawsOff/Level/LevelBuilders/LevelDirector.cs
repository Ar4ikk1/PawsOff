using PawsOff.Characters.Cats.FactoryMethod;
using PawsOff.Mediator;

namespace PawsOff.Level.LevelBuilders;

public class LevelDirector
{
    public void BuildLevel(AbstractLevelBuilder levelBuilder, CatFactory fluffyFactory, CatFactory banditFactory,
        ILevelMediator mediator)
    {
        levelBuilder.SetLevelGraph();
        levelBuilder.CountNodesToTarget();
        levelBuilder.SetSlotsLocationDefenders();
        levelBuilder.SetScenarioLevel(fluffyFactory, banditFactory, mediator);
    }
}