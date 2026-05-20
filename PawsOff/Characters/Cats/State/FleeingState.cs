using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using PawsOff.Level.Graph;

namespace PawsOff.Characters.Cats.State;

public class FleeingState : ICatState
{
    private static readonly Random _random = new();

    public bool IsImmuneTo(BaseCat cat, Effect effect)
    {
        return true;
    }

    public void Update(BaseCat cat, GameTime gameTime)
    {
        var deltaTime = (float)gameTime.ElapsedGameTime.TotalSeconds;
        var moveDistance = cat.Step * 1.5f * deltaTime;

        var distanceToNode = Vector2.Distance(cat.ExactPosition, cat.TargetNode.Position);

        if (distanceToNode <= moveDistance || distanceToNode <= 2f)
        {
            var maxDistance = -1;
            foreach (var neighbor in cat.TargetNode.Neighbors)
                if (neighbor.DistanceToTarget > maxDistance)
                    maxDistance = neighbor.DistanceToTarget;

            if (maxDistance <= cat.TargetNode.DistanceToTarget)
            {
                cat.Mediator.NotifyCatDestroyed(cat);
                return;
            }

            var candidates = new List<RoomNode>();
            foreach (var neighbor in cat.TargetNode.Neighbors)
                if (neighbor.DistanceToTarget == maxDistance)
                    candidates.Add(neighbor);

            cat.PreviousNode = cat.TargetNode;
            cat.TargetNode = candidates[_random.Next(candidates.Count)];
        }

        var direction = cat.TargetNode.Position - cat.ExactPosition;
        if (direction.LengthSquared() > 0.001f) direction.Normalize();

        var newExactPosition = cat.ExactPosition + direction * moveDistance;

        var newCoords = new Rectangle(
            (int)Math.Round(newExactPosition.X),
            (int)Math.Round(newExactPosition.Y),
            cat.Hitbox.Width,
            cat.Hitbox.Height);

        cat.GoTo(newExactPosition, newCoords);
    }

    public void TakeDamage(BaseCat cat, int damage, Effect effect)
    {
    }

    public int Attack(BaseCat cat)
    {
        return 0;
    }
}