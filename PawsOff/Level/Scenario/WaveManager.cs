using System.Collections.Generic;
using Microsoft.Xna.Framework;
using PawsOff.Mediator;

namespace PawsOff.Level.Scenario;

public class WaveManager
{
    private Queue<ScenarioStep> _scenario;
    private float _levelTimer = 0f;

    public bool IsLevelComplete => _scenario.Count == 0;

    public WaveManager(Queue<ScenarioStep> scenario)
    {
        _scenario = scenario;
    }

    public void Update(GameTime gameTime)
    {
        _levelTimer += (float)gameTime.ElapsedGameTime.TotalSeconds;

        while (_scenario.Count > 0)
        {
            var nextStep = _scenario.Peek();
            
            // Передаємо _levelTimer без (int)
            if (nextStep.IsReady(_levelTimer))
            {
                _scenario.Dequeue().Execute();
                _levelTimer = 0f; // Скидаємо таймер для наступного кота
            }
            else
            {
                break;
            }
        }
    }
}