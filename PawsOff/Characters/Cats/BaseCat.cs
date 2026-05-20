using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using PawsOff.Characters.Cats.State;
using PawsOff.Characters.Cats.Strategy;
using PawsOff.Interfaces;
using PawsOff.Level.Graph;
using PawsOff.Mediator;
using PawsOff.UI.TexturesFlyweight;

namespace PawsOff.Characters.Cats;

public class BaseCat : ICat
{
    private readonly ISpriteFlyweight _flyweight;

    private ICatState _currentState;


    public BaseCat(ILevelMediator mediator, SharedSpriteFlyweight flyweight, int patience, float step,
        RoomNode targetNode, int power, Rectangle hitbox, Guid id, ICatAdvancingStrategy advancingStrategy)
    {
        Mediator = mediator;
        _flyweight = flyweight;
        Patience = patience;
        Step = step;

        TargetNode = targetNode;
        PreviousNode = targetNode;

        Power = power;
        Hitbox = hitbox;
        ExactPosition = hitbox.Location.ToVector2();
        Id = id;

        _currentState = new AdvancingState(advancingStrategy);
    }

    public RoomNode TargetNode { get; set; }
    public RoomNode PreviousNode { get; set; }

    public int Power { get; private set; }

    public ILevelMediator Mediator { get; private set; }
    public Vector2 ExactPosition { get; private set; }
    public float Step { get; private set; }
    public int Patience { get; set; }
    public Color Tint { get; set; } = Color.White;

    public bool IsImmuneTo(Effect effect)
    {
        return _currentState.IsImmuneTo(this, effect);
    }

    public Rectangle Hitbox { get; private set; }
    public Guid Id { get; }
    public Vector2 Position => Hitbox.Location.ToVector2();

    public int Attack()
    {
        return _currentState.Attack(this);
    }

    public void GoTo(Vector2 exactPosition, Rectangle targetCoords)
    {
        Hitbox = targetCoords;
        ExactPosition = exactPosition;
    }

    public void TakeDamage(int damage, Effect effect = Effect.NullEffect)
    {
        _currentState.TakeDamage(this, damage, effect);
    }

    public void Update(GameTime gameTime)
    {
        _currentState.Update(this, gameTime);
    }

    public void Draw(SpriteBatch spriteBatch)
    {
        _flyweight.Draw(spriteBatch, Hitbox, Tint);
    }

    public void ChangeState(ICatState newState)
    {
        _currentState = newState;
    }

    public override bool Equals(object obj)
    {
        if (obj != null && obj is ICat other) return Id == other.Id;
        return false;
    }

    public override int GetHashCode()
    {
        return Id.GetHashCode();
    }
}