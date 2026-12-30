namespace FarmMgt.Exceptions;

/// <summary>Thrown when a quantity is zero, negative or larger than what is allowed.</summary>
public class InvalidQuantityException : FarmException
{
    public InvalidQuantityException(string message) : base(message)
    {
    }
}
