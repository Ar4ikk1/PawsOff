using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using PawsOff.Input;
using PawsOff.Interfaces;
namespace PawsOff.UI.Buttons
{
    public class UIButton : Clickable
    {
        public Rectangle Bounds { get; private set; }
        private ISpriteFlyweight _sprite; // Текстура кнопки

        // ВАЖЛИВО: ISpriteFlyweight sprite = null
        // Це робить параметр необов'язковим, щоб не зламати кнопки в головному меню
        public UIButton(GameUIMediator mediator, Rectangle bounds, ICommand command, ISpriteFlyweight sprite = null) 
            : base(mediator, command)
        {
            Bounds = bounds;
            _sprite = sprite;
        }

        public void Draw(SpriteBatch spriteBatch)
        {
            // Оператор ?. перевіряє, чи є текстура. Якщо її немає (null) — нічого не малюється.
            _sprite?.Draw(spriteBatch, Bounds, Color.White);
        }
    }
}
