namespace PawsOff.Level.LevelBuilders;

public class LevelDirector
{
    public void BuildLevel(AbstractLevelBuilder levelBuilder)
    {
        levelBuilder.SetBackground();
        levelBuilder.SetLevelGraph();
        levelBuilder.CountNodesToTarget();
        levelBuilder.SetScenarioLevel();
        levelBuilder.SetSlotsLocationDefenders();
    }
}