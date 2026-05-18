using Microsoft.Xna.Framework;
using PawsOff.Entities.Projectiles;
using PawsOff.Interfaces;

namespace PawsOff.Entities.Defenders
{
    public class WoollyBullyStrategy : IDefenderStrategy
    {
        private float _timer;
        private const float CooldownSeconds = 2f;
        private ISpriteFlyweight _projectileSprite;

        public WoollyBullyStrategy(ISpriteFlyweight projectileSprite)
        {
            _projectileSprite = projectileSprite;
        }

        public void Update(IDefender context, GameTime gameTime, IFieldMediator mediator)
        {
            _timer += (float)gameTime.ElapsedGameTime.TotalSeconds;

            if (_timer >= CooldownSeconds)
            {
                ICat target = mediator.GetClosestCatToPosition(context.Position);

                if (target != null)
                {
                    IProjectile projectile = new YarnBallProjectile(context.Position, target.Position, _projectileSprite, mediator);

                    mediator.SpawnProjectile(projectile, target);
                    _timer = 0f;
                }
            }
        }
    }
}
