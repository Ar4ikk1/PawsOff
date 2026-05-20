using System.Collections.Generic;
using Microsoft.Xna.Framework;

namespace PawsOff.Level.Scenario;

public class WaveManager
{
    private readonly Queue<ScenarioStep> _scenario;
    private float _levelTimer;

    public WaveManager(Queue<ScenarioStep> scenario)
    {
        _scenario = scenario;
    }

    public bool IsLevelComplete => _scenario.Count == 0;

    public void Update(GameTime gameTime)
    {
        _levelTimer += (float)gameTime.ElapsedGameTime.TotalSeconds;

        while (_scenario.Count > 0)
        {
            var nextStep = _scenario.Peek();

            if (nextStep.IsReady(_levelTimer))
            {
                _scenario.Dequeue().Execute();
                _levelTimer = 0f;
            }
            else
            {
                break;
            }
        }
    }
}