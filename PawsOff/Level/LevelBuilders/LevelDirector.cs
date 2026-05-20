namespace PawsOff.Level.LevelBuilders;

public class LevelDirector
{
    public void BuildLevel(AbstractLevelBuilder levelBuilder)
    {
        levelBuilder.SetLevelGraph();
        levelBuilder.CountNodesToTarget();
        levelBuilder.SetScenarioLevel();
        levelBuilder.SetSlotsLocationDefenders();
    }
}