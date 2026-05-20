using PawsOff.Level.Graph;
using PawsOff.Mediator;
using PawsOff.UI.TexturesFlyweight;

namespace PawsOff.Characters.Cats.FactoryMethod;

public abstract class CatFactory
{
    protected SpriteFlyweightFactory _flyweightFactory;
    protected ILevelMediator _mediator;

    public CatFactory(ILevelMediator mediator, SpriteFlyweightFactory flyweightFactory)
    {
        _mediator = mediator;
        _flyweightFactory = flyweightFactory;
    }


    public abstract ICat CreateCat(RoomNode spawnNode);
}