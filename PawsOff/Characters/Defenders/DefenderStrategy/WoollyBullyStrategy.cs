using Microsoft.Xna.Framework;
using PawsOff.Characters.Projectiles;
using PawsOff.Interfaces;
using PawsOff.Mediator;

namespace PawsOff.Characters.Defenders.DefenderStrategy;

public class WoollyBullyStrategy : IDefenderStrategy
{
    private const float CooldownSeconds = 2f;
    private readonly ISpriteFlyweight _projectileSprite;
    private float _timer;

    public WoollyBullyStrategy(ISpriteFlyweight projectileSprite)
    {
        _projectileSprite = projectileSprite;
    }

    public void Update(IDefender context, GameTime gameTime, ILevelMediator mediator)
    {
        _timer += (float)gameTime.ElapsedGameTime.TotalSeconds;

        if (_timer >= CooldownSeconds)
        {
            var target = mediator.GetClosestCatToPosition(context.Position);

            if (target != null)
            {
                IProjectile projectile = new YarnBallProjectile(context.Position,
                    target.Position, _projectileSprite, mediator, 100,
                    100, attackPower: 1, attackEffect: Effect.NullEffect);

                mediator.AddProjectile(projectile, target);
                _timer = 0f;
            }
        }
    }
}