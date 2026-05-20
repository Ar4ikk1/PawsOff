using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using PawsOff.Characters.Cats;
using PawsOff.Mediator;

namespace PawsOff.Characters.Defenders.Decorator;

public class ThornsDecorator : DefenderDecorator
{
    private readonly ILevelMediator _mediator;
    private readonly int _thornsDamage;

    public ThornsDecorator(IDefender innerDefender, ILevelMediator mediator, int thornsDamage) : base(innerDefender)
    {
        _mediator = mediator;
        _thornsDamage = thornsDamage;
    }

    public override void TakeDamage(int damage)
    {
        base.TakeDamage(damage);

        ICat attacker = _mediator.GetClosestCatToPosition(Position);

        if (attacker != null)
        {
            //attacker.TakeDamage(_thornsDamage);
        }
    }
    public override void Draw(SpriteBatch spriteBatch, Color tint)
    {
        Color thornsTint = Color.Lerp(tint, Color.Red, 0.5f);

        base.Draw(spriteBatch, thornsTint);
    }
}