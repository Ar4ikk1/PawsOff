using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using PawsOff.Characters.Cats;
using PawsOff.Characters.Defenders;
using PawsOff.Characters.Projectiles;

namespace PawsOff.Mediator;

public interface ILevelMediator
{
    int CatsCount { get; }
    bool IsChickenDead { get; }
    void SetTargetPosition(Vector2 position);
    void CheckCatGoTo(ICat cat, Vector2 exactPosition, Rectangle targetCoords); // Змінена сигнатура
    void CheckProjectileMovement(IProjectile projectile);
    void TransmitProjectileImpact(IProjectile projectile);
    void NotifyCatDestroyed(ICat cat);
    void NotifyProjectileDestroyed(IProjectile projectile);
    void NotifyDefenderDestroyed(IDefender defender);
    void NotifyCatReachedChicken(ICat cat);
    ICat GetClosestCatToPosition(Vector2 position);
    ICat GetClosestCatToChicken();
    void AddProjectile(IProjectile projectile, ICat target);
    void AddCat(ICat cat);
    void AddDefender(IDefender defender);
    void Update(GameTime gameTime);
    void Draw(SpriteBatch spriteBatch);
}