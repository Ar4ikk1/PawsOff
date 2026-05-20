using Microsoft.Xna.Framework;
using PawsOff.Characters.Cats;
using PawsOff.Characters.Projectiles;
using PawsOff.Interfaces;
using PawsOff.Mediator;

namespace PawsOff.Characters.Defenders.DefenderStrategy;

public class BadKittySprayStrategy : IDefenderStrategy
{
    private float _timer;
    private const float CooldownSeconds = 2f;
    private ISpriteFlyweight _projectileSprite;

    public BadKittySprayStrategy(ISpriteFlyweight projectileSprite)
    {
        _projectileSprite = projectileSprite;
    }

    public void Update(IDefender context, GameTime gameTime, ILevelMediator mediator)
    {
        _timer += (float)gameTime.ElapsedGameTime.TotalSeconds;

        if (_timer >= CooldownSeconds)
        {
            ICat target = mediator.GetClosestCatToChicken();

            if (target != null)
            {
                IProjectile projectile = new WaterSprayProjectile(startPosition: context.Position,
                    targetPosition: target.Position, sprite: _projectileSprite, mediator: mediator, width: 100,
                    height: 100, attackEffect: Effect.FreezeEffect, attackPower: 1);
                mediator.AddProjectile(projectile, target);
                _timer = 0f;
            }
        }
    }
}