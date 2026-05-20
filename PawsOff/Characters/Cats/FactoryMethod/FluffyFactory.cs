using System;
using Microsoft.Xna.Framework;
using PawsOff.Characters.Cats.Strategy;
using PawsOff.Level.Graph;
using PawsOff.Mediator;
using PawsOff.UI.TexturesFlyweight;

namespace PawsOff.Characters.Cats.FactoryMethod;

public class FluffyFactory : CatFactory
{
    public FluffyFactory(ILevelMediator mediator, SpriteFlyweightFactory flyweightFactory) 
        : base(mediator, flyweightFactory)
    {
    }

    public override ICat CreateCat(RoomNode spawnNode)
    {
        // Характеристики Fluffy
        int patience = 3;
        float step = 100f;
        int power = 1;
        int width = 100;
        int height = 77;
        
        // Отримуємо спільну текстуру через Flyweight
        var texture = (SharedSpriteFlyweight)_flyweightFactory.GetFlyweight("fluffy_texture");
        
        // Створюємо унікальний Hitbox на основі точки спавну
        var hitbox = new Rectangle((int)spawnNode.Position.X, (int)spawnNode.Position.Y, width, height);
        
        // Підключаємо стратегію для Fluffy
        var strategy = new FluffyAdvancingStrategy();

        // Збираємо кота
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