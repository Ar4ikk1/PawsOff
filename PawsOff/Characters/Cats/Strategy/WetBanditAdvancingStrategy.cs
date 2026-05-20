using System;
using System.Linq;
using PawsOff.Level.Graph;

namespace PawsOff.Characters.Cats.Strategy;

public class WetBanditAdvancingStrategy : ICatAdvancingStrategy
{
    private static readonly Random _random = new Random();
    private const int MaxJumpHeight = 3;
    public bool IsImmuneTo(Effect effect) => effect == Effect.FreezeEffect;

    public RoomNode ChooseNextNode(RoomNode currentNode)
    {
        var reachableNeighbors = currentNode.Neighbors.Where(n => n.Height <= MaxJumpHeight).ToList();
        if (!reachableNeighbors.Any()) return currentNode;

        int minDistance = reachableNeighbors.Min(n => n.DistanceToTarget);
        var candidates = reachableNeighbors.Where(n => n.DistanceToTarget == minDistance).ToList();

        // Зважений рандом (вищій ноді віддається перевага)
        int totalWeight = candidates.Sum(c => c.Height + 1);
        int randomValue = _random.Next(totalWeight);
        
        int cumulativeWeight = 0;
        foreach (var candidate in candidates)
        {
            cumulativeWeight += (candidate.Height + 1);
            if (randomValue < cumulativeWeight)
            {
                return candidate;
            }
        }

        return candidates.First(); // Fallback
    }

    public int CalculateDamage(int incomingDamage, Effect effect)
    {
        // Wet Bandit ігнорує воду (заморозку)
        if (effect == Effect.FreezeEffect)
        {
            return 0;
        }
        return incomingDamage;
    }
}