using PawsOff.Level.Graph;
using PawsOff.Mediator;
using PawsOff.UI.TexturesFlyweight;

namespace PawsOff.Characters.Cats.FactoryMethod;

public abstract class CatFactory
{
    protected ILevelMediator _mediator;
    protected SpriteFlyweightFactory _flyweightFactory;

    public CatFactory(ILevelMediator mediator, SpriteFlyweightFactory flyweightFactory)
    {
        _mediator = mediator;
        _flyweightFactory = flyweightFactory;
    }

    // Той самий Фабричний метод
    public abstract ICat CreateCat(RoomNode spawnNode);
}