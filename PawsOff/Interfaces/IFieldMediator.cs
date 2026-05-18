namespace PawsOff.Interfaces;

public interface IFieldMediator
{
    void RegisterCat(ICat cat);
    void RegisterDefender(IDefender defender);
    void RegisterProjectile(IProjectile projectile);

    void CheckCatMovement(ICat cat);
    void CheckProjectileMovement(IProjectile projectile);

    void TransmitCatAttack(IDefender target, int damage);
    void TransmitProjectileImpact(IProjectile projectile);

    void NotifyDefenderReadyToShoot(IDefender defender);
    void NotifyCatReachedTarget();

    void NotifyCatLeft(ICat cat);
    void NotifyDefenderDestroyed(IDefender defender);
    void NotifyProjectileDestroyed(IProjectile projectile);
}