using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using PawsOff.Characters.Cats;
using PawsOff.Characters.Defenders;
using PawsOff.Characters.Projectiles;
using Effect = PawsOff.Characters.Effect;

namespace PawsOff.Mediator;

public class LevelMediator : ILevelMediator
{
    private List<ICat> _cats;
    private List<IDefender> _defenders;
    private List<IProjectile> _projectiles;
    private Dictionary<IProjectile, ICat> _targetsForProjectiles;
    private Vector2 _targetPosition;

    public int CatsCount => _cats.Count;
    public bool IsChickenDead { get; private set; } = false;

    public LevelMediator()
    {
        _cats = new List<ICat>();
        _defenders = new List<IDefender>();
        _projectiles = new List<IProjectile>();
        _targetsForProjectiles = new Dictionary<IProjectile, ICat>();
    }

    public void SetTargetPosition(Vector2 position)
    {
        _targetPosition = position;
    }

    public void AddCat(ICat cat)
    {
        if (!_cats.Contains(cat)) _cats.Add(cat);
    }

    // ... Інші методи залишаються без змін (AddDefender, AddProjectile, CheckCatGoTo, CheckProjectileMovement, TransmitProjectileImpact, ApplyDecorator, Notify...Destroyed) ...
    // Встав тут свої існуючі методи з LevelMediator, вони правильні.

    public void NotifyCatDestroyed(ICat cat)
    {
        _cats.Remove(cat);
    }

    public void NotifyProjectileDestroyed(IProjectile projectile)
    {
        _projectiles.Remove(projectile);
        _targetsForProjectiles.Remove(projectile);
    }

    public void NotifyDefenderDestroyed(IDefender defender)
    {
        _defenders.Remove(defender);
    }

    public void NotifyCatReachedChicken(ICat cat)
    {
        IsChickenDead = true;
    }

    public ICat GetClosestCatToPosition(Vector2 position)
    {
        if (_cats.Count == 0) return null;

        ICat result = _cats[0];
        float closestDistance = Vector2.Distance(result.Position, position);

        for (int i = 1; i < _cats.Count; i++)
        {
            if (Vector2.Distance(_cats[i].Position, position) < closestDistance)
            {
                result = _cats[i];
                closestDistance = Vector2.Distance(result.Position, position);
            }
        }

        return result;
    }

    public ICat GetClosestCatToChicken() => GetClosestCatToPosition(_targetPosition);

    public void Update(GameTime gameTime)
    {
        for (int i = _defenders.Count - 1; i >= 0; i--) _defenders[i].Update(gameTime);
        for (int i = _cats.Count - 1; i >= 0; i--) _cats[i].Update(gameTime);
        for (int i = _projectiles.Count - 1; i >= 0; i--) _projectiles[i].Update(gameTime);
    }

    public void Draw(SpriteBatch spriteBatch)
    {
        foreach (var defender in _defenders) defender.Draw(spriteBatch, Color.White);
        foreach (var cat in _cats) cat.Draw(spriteBatch);
        foreach (var projectile in _projectiles) projectile.Draw(spriteBatch);
    }

    public LevelMediator(Vector2 targetPosition)
    {
        _cats = new List<ICat>();
        _defenders = new List<IDefender>();
        _projectiles = new List<IProjectile>();
        _targetsForProjectiles = new Dictionary<IProjectile, ICat>();
        _targetPosition = targetPosition;
    }

    public void AddDefender(IDefender defender)
    {
        if (!_defenders.Contains(defender)) _defenders.Add(defender);
    }

    public void AddProjectile(IProjectile projectile, ICat target)
    {
        _projectiles.Add(projectile);
        _targetsForProjectiles[projectile] = target;
    }

    public void CheckCatGoTo(ICat cat, Vector2 exactPosition, Rectangle targetCoords)
    {
        for (int i = _defenders.Count - 1; i >= 0; i--)
        {
            if (cat.Hitbox.Intersects(_defenders[i].HitBox))
            {
                _defenders[i].TakeDamage(cat.Attack());
                return; // Кіт б'є і не рухається
            }
        }
        cat.GoTo(exactPosition, targetCoords); // Передаємо точну позицію
    }

    public void CheckProjectileMovement(IProjectile projectile)
    {
        if (!_targetsForProjectiles.TryGetValue(projectile, out ICat target) || !_cats.Contains(target))
        {
            projectile.Disappear();
            return;
        }

        if (projectile.HitBox.Intersects(target.Hitbox))
        {
            projectile.Hit();
            return;
        }

        var targetCoords = target.Hitbox.Center.ToVector2();
        projectile.GoTo(targetCoords);
    }

    public void TransmitProjectileImpact(IProjectile projectile)
    {
        var target = _targetsForProjectiles[projectile];

        // Наносимо шкоду (WetBandit поверне 0 через свою стратегію)
        target.TakeDamage(projectile.AttackPower, projectile.AttackEffect);

        // Якщо це вода і кіт не має імунітету
        if (projectile.AttackEffect == Effect.FreezeEffect && !target.IsImmuneTo(Effect.FreezeEffect))
        {
            // Умова: це перший пшик (тобто кіт ще не обгорнутий SlowCatDecorator)
            if (!(target is PawsOff.Characters.Cats.Decorator.SlowCatDecorator))
            {
                // Обгортаємо кота декоратором на 10 секунд
                var decoratedCat = new PawsOff.Characters.Cats.Decorator.SlowCatDecorator(target, 10f);
                ApplyDecorator(target, decoratedCat);
            }
        }
    }

    private void ApplyDecorator(ICat original, ICat decorated)
    {
        int index = _cats.IndexOf(original);
        if (index != -1)
        {
            _cats[index] = decorated; // Замінюємо в головному списку

            // Оновлюємо цілі для снарядів, які вже летять у цього кота
            foreach (var key in _targetsForProjectiles.Keys.ToList())
            {
                if (_targetsForProjectiles[key] == original)
                {
                    _targetsForProjectiles[key] = decorated;
                }
            }
        }
    }
}