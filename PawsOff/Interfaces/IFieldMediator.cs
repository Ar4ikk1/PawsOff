using Microsoft.Xna.Framework;
namespace PawsOff.Interfaces;

public interface IFieldMediator
{
    void RegisterCat(ICat cat);
    void RegisterDefender(IDefender defender);

    void CheckCatMovement(ICat cat);
    void CheckProjectileMovement(IProjectile projectile);

    void SpawnProjectile(IProjectile projectile, IDefender defender, ICat targetCat);
    ICat GetClosestCatToPosition(Vector2 position);
    ICat GetClosestCatToChicken();

    void TransmitCatAttack(IDefender target, int damage);
    void TransmitProjectileImpact(IProjectile projectile);

    void NotifyDefenderReadyToShoot(IDefender defender);
    void NotifyCatReachedTarget();

    void NotifyCatLeft(ICat cat);
    void NotifyDefenderDestroyed(IDefender defender);
    void NotifyProjectileDestroyed(IProjectile projectile);
}