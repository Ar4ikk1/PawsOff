using System;
using Microsoft.Xna.Framework;
using PawsOff.Characters.Defenders.DefenderStrategy;
using PawsOff.Interfaces;
using PawsOff.Mediator;
using PawsOff.UI.TexturesFlyweight;

namespace PawsOff.Characters.Defenders.FactoryMethod;

public class ConcreteDefenderCreator : DefenderCreator
{
    private readonly SpriteFlyweightFactory _spriteFactory;

    public ConcreteDefenderCreator(SpriteFlyweightFactory spriteFactory)
    {
        _spriteFactory = spriteFactory ?? throw new ArgumentNullException(nameof(spriteFactory));
    }

    public override IDefender CreateDefender(DefenderType type, Vector2 position, ILevelMediator mediator)
    {
        switch (type)
        {
            case DefenderType.WoollyBully:
                return CreateWoollyBully(position, mediator);

            case DefenderType.BadKittySpray:
                return CreateBadKittySpray(position, mediator);

            default:
                throw new ArgumentException($"Defender of type {type} is not supported.", nameof(type));
        }
    }

    private IDefender CreateWoollyBully(Vector2 position, ILevelMediator mediator)
    {
        ISpriteFlyweight sprite = _spriteFactory.GetFlyweight("Defenders/WoollyBully");
        ISpriteFlyweight projectileSprite = _spriteFactory.GetFlyweight("Projectiles/YarnBall");

        IDefenderStrategy strategy = new WoollyBullyStrategy(projectileSprite);

        return new Defender(position, 5, sprite, strategy, mediator, 100, 100);
    }

    private IDefender CreateBadKittySpray(Vector2 position, ILevelMediator mediator)
    {
        ISpriteFlyweight sprite = _spriteFactory.GetFlyweight("Defenders/BadKittySpray");
        ISpriteFlyweight projectileSprite = _spriteFactory.GetFlyweight("Projectiles/WaterSpray");

        IDefenderStrategy strategy = new BadKittySprayStrategy(projectileSprite);

        return new Defender(position, 5, sprite, strategy, mediator, 100, 100);
    }
}