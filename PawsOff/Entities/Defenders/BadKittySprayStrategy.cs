using Microsoft.Xna.Framework;
using PawsOff.Entities.Projectiles;
using PawsOff.Interfaces;


namespace PawsOff.Entities.Defenders
{
    public class BadKittySprayStrategy : IDefenderStrategy
    {
        private float _timer;
        private const float CooldownSeconds = 2f;
        private ISpriteFlyweight _projectileSprite;

        public BadKittySprayStrategy(ISpriteFlyweight projectileSprite)
        {
            _projectileSprite = projectileSprite;
        }

        public void Update(IDefender context, GameTime gameTime, IFieldMediator mediator)
        {
            _timer += (float)gameTime.ElapsedGameTime.TotalSeconds;

            if (_timer >= CooldownSeconds)
            {
                ICat target = mediator.GetClosestCatToChicken();

                if (target != null)
                {
                    IProjectile projectile = new WaterSprayProjectile(context.Position, target.Position, _projectileSprite, mediator);
                    mediator.SpawnProjectile(projectile, target);
                    _timer = 0f;
                }
            }
        }
    }
}
