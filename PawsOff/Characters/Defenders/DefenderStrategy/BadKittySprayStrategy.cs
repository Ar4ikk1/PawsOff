using Microsoft.Xna.Framework;
using PawsOff.Characters.Projectiles;
using PawsOff.Interfaces;
using PawsOff.Mediator;

namespace PawsOff.Characters.Defenders.DefenderStrategy;

public class BadKittySprayStrategy : IDefenderStrategy
{
    private const float CooldownSeconds = 2f;
    private readonly ISpriteFlyweight _projectileSprite;
    private float _timer;

    public BadKittySprayStrategy(ISpriteFlyweight projectileSprite)
    {
        _projectileSprite = projectileSprite;
    }

    public void Update(IDefender context, GameTime gameTime, ILevelMediator mediator)
    {
        _timer += (float)gameTime.ElapsedGameTime.TotalSeconds;

        if (_timer >= CooldownSeconds)
        {
            var target = mediator.GetClosestCatToChicken();

            if (target != null)
            {
                IProjectile projectile = new WaterSprayProjectile(context.Position,
                    target.Position, _projectileSprite, mediator, 100,
                    100, Effect.FreezeEffect, 1);
                mediator.AddProjectile(projectile, target);
                _timer = 0f;
            }
        }
    }
}