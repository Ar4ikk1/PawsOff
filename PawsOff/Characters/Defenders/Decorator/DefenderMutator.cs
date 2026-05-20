using System;
using PawsOff.Mediator;

namespace PawsOff.Characters.Defenders.Decorator;

public class DefenderMutator
{
    private readonly Random _random;

    public DefenderMutator()
    {
        _random = new Random();
    }

    public IDefender Mutate(IDefender baseDefender, ILevelMediator mediator)
    {
        double roll = _random.NextDouble();

        if (roll < 0.10)
        {
            IDefender shielded = new ShieldDecorator(baseDefender, 3);
            return new ThornsDecorator(shielded, mediator, 1);
        }

        if (roll < 0.30)
        {
            return new ThornsDecorator(baseDefender, mediator, 1);
        }

        if (roll < 0.60)
        {
            return new ShieldDecorator(baseDefender, 3);
        }

        return baseDefender;
    }
}