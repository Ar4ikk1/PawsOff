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
        float deltaTime = (float)gameTime.ElapsedGameTime.TotalSeconds;
        float moveDistance = cat.Step * deltaTime;
        
        // Змінили перевірку на дистанцію, щоб кіт не проскакував ноди
        float distanceToNode = Vector2.Distance(cat.ExactPosition, cat.TargetNode.Position);

        if (distanceToNode <= moveDistance || distanceToNode <= 2f)
        {
            if (cat.TargetNode.DistanceToTarget == 0)
            {
                cat.Mediator.NotifyCatReachedChicken(cat);
                return;
            }

            cat.PreviousNode = cat.TargetNode;
            cat.TargetNode = _strategy.ChooseNextNode(cat.TargetNode);
        }

        Vector2 direction = cat.TargetNode.Position - cat.ExactPosition;
        if (direction.LengthSquared() > 0.001f) direction.Normalize();

        Vector2 newExactPosition = cat.ExactPosition + direction * moveDistance;

        var targetCoords = new Rectangle(
            (int)System.Math.Round(newExactPosition.X),
            (int)System.Math.Round(newExactPosition.Y),
            cat.Hitbox.Width, 
            cat.Hitbox.Height);

        // Передаємо обидві координати
        cat.Mediator.CheckCatGoTo(cat, newExactPosition, targetCoords);
    }

    public void TakeDamage(BaseCat cat, int damage, Effect effect)
    {
        int actualDamage = _strategy.CalculateDamage(damage, effect);
        cat.Patience -= actualDamage;
        
        if (cat.Patience <= 0)
        {
            cat.ChangeState(new FleeingState());
        }
    }   
    
    public int Attack(BaseCat cat) => cat.Power;
}