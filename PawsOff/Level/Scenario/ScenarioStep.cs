using PawsOff.Interfaces;

namespace PawsOff.Level.Scenario;

public class ScenarioStep
{
    private ICommand _command;
    private float _maximumTimeout; // Змінили на float

    public ScenarioStep(ICommand command, float maximumTimeout)
    {
        _command = command;
        _maximumTimeout = maximumTimeout;
    }

    public void Execute()
    {
        _command.Execute();
    }

    public bool IsReady(float currentTimeout) // Змінили на float
    {
        return currentTimeout >= _maximumTimeout;
    }
}