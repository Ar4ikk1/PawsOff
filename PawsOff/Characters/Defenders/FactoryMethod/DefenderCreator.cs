using Microsoft.Xna.Framework;
using PawsOff.Mediator;

namespace PawsOff.Characters.Defenders.FactoryMethod;

public abstract class DefenderCreator
{
    public abstract IDefender CreateDefender(DefenderType type, Vector2 position, ILevelMediator mediator);   
}