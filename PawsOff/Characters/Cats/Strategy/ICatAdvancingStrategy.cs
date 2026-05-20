using PawsOff.Level.Graph;

namespace PawsOff.Characters.Cats.Strategy;

public interface ICatAdvancingStrategy
{
    RoomNode ChooseNextNode(RoomNode currentNode);
    int CalculateDamage(int incomingDamage, Effect effect);
    bool IsImmuneTo(Effect effect);
}