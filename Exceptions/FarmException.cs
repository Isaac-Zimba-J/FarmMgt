namespace FarmMgt.Exceptions;

/// <summary>Common parent, so callers can catch every farm-related problem in one place.</summary>
public abstract class FarmException : Exception
{
    protected FarmException(string message) : base(message)
    {
    }
}
