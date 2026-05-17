namespace PawsOff.Interfaces;

public interface IAggregate<T>
{
    IIterator<T> CreateIterator();
}