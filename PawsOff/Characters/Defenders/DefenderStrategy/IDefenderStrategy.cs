using Microsoft.Xna.Framework;
using PawsOff.Mediator;

namespace PawsOff.Characters.Defenders.DefenderStrategy;

public interface IDefenderStrategy
{
    void Update(IDefender context, GameTime gameTime, ILevelMediator mediator);
}