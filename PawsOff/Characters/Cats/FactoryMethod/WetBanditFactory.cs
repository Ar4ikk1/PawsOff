using System;
using Microsoft.Xna.Framework;
using PawsOff.Characters.Cats.Strategy;
using PawsOff.Level.Graph;
using PawsOff.Mediator;
using PawsOff.UI.TexturesFlyweight;

namespace PawsOff.Characters.Cats.FactoryMethod;

public class WetBanditFactory : CatFactory
{
    public WetBanditFactory(ILevelMediator mediator, SpriteFlyweightFactory flyweightFactory)
        : base(mediator, flyweightFactory)
    {
    }

    public override ICat CreateCat(RoomNode spawnNode)
    {

        var patience = 5;
        var step = 125f;
        var power = 1;
        var width = 100;
        var height = 77;

        var texture = (SharedSpriteFlyweight)_flyweightFactory.GetFlyweight("wetbandit_texture");
        var hitbox = new Rectangle((int)spawnNode.Position.X, (int)spawnNode.Position.Y, width, height);


        var strategy = new WetBanditAdvancingStrategy();

        var cat = new BaseCat(
            _mediator,
            texture,
            patience,
            step,
            spawnNode,
            power,
            hitbox,
            Guid.NewGuid(),
            strategy
        );

        return cat;
    }
}