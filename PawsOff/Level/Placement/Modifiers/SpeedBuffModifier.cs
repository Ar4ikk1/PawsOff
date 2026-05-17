namespace PawsOff.Level.Placement.Modifiers;

public class SpeedBuffModifier : ISlotModifier
{
    public IDefender ApplyBuff(IDefender defender)
    {
        return new SpeedBuffDecorator(defender);
    }
}