namespace PawsOff.Level.Placement.Modifiers;

public class NullModifier : ISlotModifier
{
    public IDefender ApplyBuff(IDefender defender)
    {
        return defender;
    }
}