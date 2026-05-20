using System;
using System.Linq;
using PawsOff.Level.Graph;

namespace PawsOff.Characters.Cats.Strategy;

public class FluffyAdvancingStrategy : ICatAdvancingStrategy
{
    private const int MaxJumpHeight = 2;
    private static readonly Random _random = new();

    public bool IsImmuneTo(Effect effect)
    {
        return false;
    }

    public RoomNode ChooseNextNode(RoomNode currentNode)
    {

        var reachableNeighbors = currentNode.Neighbors.Where(n => n.Height <= MaxJumpHeight).ToList();

        if (!reachableNeighbors.Any()) return currentNode;


        var minDistance = reachableNeighbors.Min(n => n.DistanceToTarget);


        var candidates = reachableNeighbors.Where(n => n.DistanceToTarget == minDistance).ToList();


        return candidates[_random.Next(candidates.Count)];
    }

    public int CalculateDamage(int incomingDamage, Effect effect)
    {

        return incomingDamage;
    }
}