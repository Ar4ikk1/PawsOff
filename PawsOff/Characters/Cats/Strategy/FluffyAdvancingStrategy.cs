using System;
using System.Linq;
using PawsOff.Level.Graph;

namespace PawsOff.Characters.Cats.Strategy;

public class FluffyAdvancingStrategy : ICatAdvancingStrategy
{
    private static readonly Random _random = new Random();
    private const int MaxJumpHeight = 2;
    public bool IsImmuneTo(Effect effect) => false;

    public RoomNode ChooseNextNode(RoomNode currentNode)
    {
        // 1. Відфільтровуємо ноди, на які можемо застрибнути
        var reachableNeighbors = currentNode.Neighbors.Where(n => n.Height <= MaxJumpHeight).ToList();

        if (!reachableNeighbors.Any()) return currentNode; // Глухий кут

        // 2. Знаходимо мінімальну відстань до цілі серед доступних
        int minDistance = reachableNeighbors.Min(n => n.DistanceToTarget);

        // 3. Відбираємо кандидатів з цією мінімальною відстанню
        var candidates = reachableNeighbors.Where(n => n.DistanceToTarget == minDistance).ToList();

        // 4. Звичайний рандом
        return candidates[_random.Next(candidates.Count)];
    }

    public int CalculateDamage(int incomingDamage, Effect effect)
    {
        // Fluffy отримує повну шкоду від усього
        return incomingDamage;
    }
}