using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using PawsOff.Level.Graph;

namespace PawsOff.Characters.Cats.State;

public class FleeingState : ICatState
{
    private static readonly Random _random = new Random();
    public bool IsImmuneTo(BaseCat cat, Effect effect) => true;

    public void Update(BaseCat cat, GameTime gameTime)
    {
        float deltaTime = (float)gameTime.ElapsedGameTime.TotalSeconds;
        float moveDistance = (cat.Step * 1.5f) * deltaTime;
        
        float distanceToNode = Vector2.Distance(cat.ExactPosition, cat.TargetNode.Position);

        if (distanceToNode <= moveDistance || distanceToNode <= 2f)
        {
            int maxDistance = -1;
            foreach (var neighbor in cat.TargetNode.Neighbors)
            {
                if (neighbor.DistanceToTarget > maxDistance)
                    maxDistance = neighbor.DistanceToTarget;
            }

            if (maxDistance <= cat.TargetNode.DistanceToTarget)
            {
                cat.Mediator.NotifyCatDestroyed(cat);
                return;
            }

            var candidates = new List<RoomNode>();
            foreach (var neighbor in cat.TargetNode.Neighbors)
            {
                if (neighbor.DistanceToTarget == maxDistance)
                    candidates.Add(neighbor);
            }

            cat.PreviousNode = cat.TargetNode;
            cat.TargetNode = candidates[_random.Next(candidates.Count)];
        }

        Vector2 direction = cat.TargetNode.Position - cat.ExactPosition;
        if (direction.LengthSquared() > 0.001f) direction.Normalize();

        Vector2 newExactPosition = cat.ExactPosition + direction * moveDistance;

        var newCoords = new Rectangle(
            (int)System.Math.Round(newExactPosition.X),
            (int)System.Math.Round(newExactPosition.Y),
            cat.Hitbox.Width, 
            cat.Hitbox.Height);

        cat.GoTo(newExactPosition, newCoords); // Передаємо обидві координати
    }

    public void TakeDamage(BaseCat cat, int damage, Effect effect) { }
    public int Attack(BaseCat cat) => 0;
}