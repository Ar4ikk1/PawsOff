using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using PawsOff.Characters.Cats;
using PawsOff.Characters.Defenders;
using PawsOff.Characters.Projectiles;

namespace PawsOff.Mediator;

public interface ILevelMediator
{
    public void CheckCatGoTo(ICat cat, Rectangle targetCoords);
    void CheckProjectileMovement(IProjectile projectile);
    void TransmitProjectileImpact(IProjectile projectile);
    void NotifyCatDestroyed(ICat cat);
    void NotifyProjectileDestroyed(IProjectile projectile);
    void NotifyDefenderDestroyed(IDefender defender);
    ICat GetClosestCatToPosition(Vector2 position);
    ICat GetClosestCatToChicken();
    public void AddProjectile(IProjectile projectile, ICat target);
    public void AddCat(ICat cat);
    public void AddDefender(IDefender defender);
    void Update(GameTime gameTime);
    void Draw(SpriteBatch spriteBatch);
}