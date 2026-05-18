using PawsOff.Interfaces;
namespace PawsOff.Level.Placement.Modifiers;

public interface ISlotModifier
{
    IDefender ApplyBuff(IDefender defender);
}