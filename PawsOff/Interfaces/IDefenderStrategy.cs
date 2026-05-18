using Microsoft.Xna.Framework;

namespace PawsOff.Interfaces
{
    public interface IDefenderStrategy
    {
        void Update(IDefender context, GameTime gameTime, IFieldMediator mediator);
    }
}
