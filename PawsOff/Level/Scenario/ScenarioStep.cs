using PawsOff.Interfaces;

namespace PawsOff.Level.Scenario;

public class ScenarioStep
{
    private readonly ICommand _command;
    private readonly float _maximumTimeout;

    public ScenarioStep(ICommand command, float maximumTimeout)
    {
        _command = command;
        _maximumTimeout = maximumTimeout;
    }

    public void Execute()
    {
        _command.Execute();
    }

    public bool IsReady(float currentTimeout)
    {
        return currentTimeout >= _maximumTimeout;
    }
}