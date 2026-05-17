using PawsOff.Interfaces;

namespace PawsOff.Level.Scenario;

public class ScenarioStep
{
    private ICommand _command;
    private int _minNumberOfCats;
    private int _maximumTimeout;

    public ScenarioStep(ICommand command, int minNumberOfCats, int maximumTimeout)
    {
        _command = command;
        _minNumberOfCats = minNumberOfCats;
        _maximumTimeout = maximumTimeout;
    }

    public void Execute()
    {
        _command.Execute();
    }

    public bool IsReady(int currentNumberOfCats, int currentTimeout)
    {
        return currentNumberOfCats <= _minNumberOfCats || currentTimeout >= _maximumTimeout;
    }
}