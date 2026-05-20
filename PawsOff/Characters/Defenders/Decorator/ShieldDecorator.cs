using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace PawsOff.Characters.Defenders.Decorator;

public class ShieldDecorator : DefenderDecorator
{
    public int ShieldHP { get; private set; }

    public ShieldDecorator(IDefender innerDefender, int shieldHp) : base(innerDefender)
    {
        ShieldHP = shieldHp;
    }

    public override void TakeDamage(int damage)
    {
        if (ShieldHP > 0)
        {
            ShieldHP -= damage;

            if (ShieldHP < 0)
            {
                base.TakeDamage(Math.Abs(ShieldHP));
                ShieldHP = 0;
            }
        }
        else
        {
            base.TakeDamage(damage);
        }
    }

    public override void Draw(SpriteBatch spriteBatch, Color tint)
    {
        if (ShieldHP > 0)
        {
            Color shieldTint = Color.Lerp(tint, Color.Yellow, 0.5f);

            base.Draw(spriteBatch, shieldTint);
        }
        else
        {
            base.Draw(spriteBatch, tint);
        }
    }
}