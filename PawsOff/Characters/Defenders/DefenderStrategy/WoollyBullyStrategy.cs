using Microsoft.Xna.Framework;
using PawsOff.Characters.Cats;
using PawsOff.Characters.Projectiles;
using PawsOff.Interfaces;
using PawsOff.Mediator;

namespace PawsOff.Characters.Defenders.DefenderStrategy;

public class WoollyBullyStrategy : IDefenderStrategy
{
    private float _timer;
    private const float CooldownSeconds = 2f;
    private ISpriteFlyweight _projectileSprite;

    public WoollyBullyStrategy(ISpriteFlyweight projectileSprite)
    {
        _projectileSprite = projectileSprite;
    }

    public void Update(IDefender context, GameTime gameTime, ILevelMediator mediator)
    {
        _timer += (float)gameTime.ElapsedGameTime.TotalSeconds;

        if (_timer >= CooldownSeconds)
        {
            ICat target = mediator.GetClosestCatToPosition(context.Position);

            if (target != null)
            {
                IProjectile projectile = new YarnBallProjectile(startPosition: context.Position,
                    targetPosition: target.Position, sprite: _projectileSprite, mediator: mediator, width: 100,
                    height: 100, attackPower: 1, attackEffect: Effect.NullEffect);

                mediator.AddProjectile(projectile, target);
                _timer = 0f;
            }
        }
    }
}