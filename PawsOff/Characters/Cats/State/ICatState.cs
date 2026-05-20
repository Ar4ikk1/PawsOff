using Microsoft.Xna.Framework;

namespace PawsOff.Characters.Cats.State;

public interface ICatState
{
    void Update(BaseCat cat, GameTime gameTime);
    void TakeDamage(BaseCat cat, int damage, Effect effect);
    int Attack(BaseCat cat);
    bool IsImmuneTo(BaseCat cat, Effect effect);
}