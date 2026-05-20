using Microsoft.Xna.Framework;
using PawsOff.Characters.Cats.Strategy;

namespace PawsOff.Characters.Cats.State;

public class AdvancingState : ICatState
{
    private ICatAdvancingStrategy _strategy;
    public bool IsImmuneTo(BaseCat cat, Effect effect) => _strategy.IsImmuneTo(effect);
    public AdvancingState(ICatAdvancingStrategy strategy)
    {
        _strategy = strategy;
    }
    public void Update(BaseCat cat, GameTime gameTime)
    {
        // ПЕРЕВІРКА ДОСЯГНЕННЯ НОДИ
        if (cat.Hitbox.Contains((int)cat.TargetNode.Position.X, (int)cat.TargetNode.Position.Y))
        {
            if (cat.TargetNode.DistanceToTarget == 0)
            {
                // TODO: Кіт дійшов до курочки! Сповістити медіатора про програш рівня.
                return;
            }

            // Делегуємо вибір наступної ноди стратегії
            cat.TargetNode = _strategy.ChooseNextNode(cat.TargetNode);
        }

        // РУХ ДО ЦІЛІ (логіка ідентична FleeingState, але напрямок до TargetNode)
        Vector2 direction = cat.TargetNode.Position - cat.ExactPosition;
        
        if (direction.LengthSquared() > 0.001f)
        {
            direction.Normalize();
        }

        float deltaTime = (float)gameTime.ElapsedGameTime.TotalSeconds;
        Vector2 newExactPosition = cat.ExactPosition + direction * cat.Step * deltaTime;

        var targetCoords = new Rectangle(
            (int)System.Math.Round(newExactPosition.X),
            (int)System.Math.Round(newExactPosition.Y),
            cat.Hitbox.Width, 
            cat.Hitbox.Height);

        cat.Mediator.CheckCatGoTo(cat, targetCoords);
    }

    public void TakeDamage(BaseCat cat, int damage, Effect effect)
    {
        // Стратегія визначає, скільки реальної шкоди отримав кіт
        int actualDamage = _strategy.CalculateDamage(damage, effect);
        
        cat.Patience -= actualDamage;
        
        if (cat.Patience <= 0)
        {
            cat.ChangeState(new FleeingState());
        }
    }   
    public int Attack(BaseCat cat)
    {
        return cat.Power; 
    }
}