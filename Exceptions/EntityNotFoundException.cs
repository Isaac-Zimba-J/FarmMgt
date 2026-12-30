namespace FarmMgt.Exceptions;

/// <summary>Thrown when no animal, crop or farm has the given ID.</summary>
public class EntityNotFoundException : FarmException
{
    public EntityNotFoundException(string kind, int id)
        : base($"No {kind} found with ID {id}.")
    {
    }
}
