using System;
using Microsoft.Xna.Framework;
using PawsOff.Characters.Cats.Strategy;

namespace PawsOff.Characters.Cats.State;

public class AdvancingState : ICatState
{
    private readonly ICatAdvancingStrategy _strategy;

    public AdvancingState(ICatAdvancingStrategy strategy)
    {
        _strategy = strategy;
    }

    public bool IsImmuneTo(BaseCat cat, Effect effect)
    {
        return _strategy.IsImmuneTo(effect);
    }

    public void Update(BaseCat cat, GameTime gameTime)
    {
        var deltaTime = (float)gameTime.ElapsedGameTime.TotalSeconds;
        var moveDistance = cat.Step * deltaTime;

        var distanceToNode = Vector2.Distance(cat.ExactPosition, cat.TargetNode.Position);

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

        var direction = cat.TargetNode.Position - cat.ExactPosition;
        if (direction.LengthSquared() > 0.001f) direction.Normalize();

        var newExactPosition = cat.ExactPosition + direction * moveDistance;

        var targetCoords = new Rectangle(
            (int)Math.Round(newExactPosition.X),
            (int)Math.Round(newExactPosition.Y),
            cat.Hitbox.Width,
            cat.Hitbox.Height);

        cat.Mediator.CheckCatGoTo(cat, newExactPosition, targetCoords);
    }

    public void TakeDamage(BaseCat cat, int damage, Effect effect)
    {
        var actualDamage = _strategy.CalculateDamage(damage, effect);
        cat.Patience -= actualDamage;

        if (cat.Patience <= 0) cat.ChangeState(new FleeingState());
    }

    public int Attack(BaseCat cat)
    {
        return cat.Power;
    }
}