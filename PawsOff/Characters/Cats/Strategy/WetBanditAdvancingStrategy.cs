using System;
using System.Linq;
using PawsOff.Level.Graph;

namespace PawsOff.Characters.Cats.Strategy;

public class WetBanditAdvancingStrategy : ICatAdvancingStrategy
{
    private const int MaxJumpHeight = 3;
    private static readonly Random _random = new();

    public bool IsImmuneTo(Effect effect)
    {
        return effect == Effect.FreezeEffect;
    }

    public RoomNode ChooseNextNode(RoomNode currentNode)
    {
        var reachableNeighbors = currentNode.Neighbors.Where(n => n.Height <= MaxJumpHeight).ToList();
        if (!reachableNeighbors.Any()) return currentNode;

        var minDistance = reachableNeighbors.Min(n => n.DistanceToTarget);
        var candidates = reachableNeighbors.Where(n => n.DistanceToTarget == minDistance).ToList();

        var totalWeight = candidates.Sum(c => c.Height + 1);
        var randomValue = _random.Next(totalWeight);

        var cumulativeWeight = 0;
        foreach (var candidate in candidates)
        {
            cumulativeWeight += candidate.Height + 1;
            if (randomValue < cumulativeWeight) return candidate;
        }

        return candidates.First();
    }

    public int CalculateDamage(int incomingDamage, Effect effect)
    {
        if (effect == Effect.FreezeEffect) return 0;
        return incomingDamage;
    }
}