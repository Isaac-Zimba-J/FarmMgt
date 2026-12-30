namespace FarmMgt.Exceptions;

/// <summary>Thrown when the food store holds less food than an animal needs.</summary>
public class InsufficientFoodException : FarmException
{
    public InsufficientFoodException(int requested, int available)
        : base($"Not enough food: {requested} units needed, only {available} in store.")
    {
    }
}
