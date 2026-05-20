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
        // Wet Bandit жирніший і повільніший
        int patience = 5; 
        float step = 125f; 
        int power = 1;
        int width = 100;
        int height = 77;
        
        var texture = (SharedSpriteFlyweight)_flyweightFactory.GetFlyweight("wetbandit_texture");
        var hitbox = new Rectangle((int)spawnNode.Position.X, (int)spawnNode.Position.Y, width, height);
        
        // Підключаємо стратегію для Wet Bandit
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