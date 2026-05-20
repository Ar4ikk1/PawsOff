using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using PawsOff.Input;
using PawsOff.Interfaces;

namespace PawsOff.UI.Buttons;

public class UIButton : Clickable
{
    private readonly ISpriteFlyweight _sprite;

    public UIButton(GameUIMediator mediator, Rectangle bounds, ICommand command, ISpriteFlyweight sprite = null)
        : base(mediator, command)
    {
        Bounds = bounds;
        _sprite = sprite;
    }

    public Rectangle Bounds { get; }

    public void Draw(SpriteBatch spriteBatch)
    {
        _sprite?.Draw(spriteBatch, Bounds, Color.White);
    }
}