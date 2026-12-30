namespace FarmMgt.Exceptions;

/// <summary>Thrown when someone tries to harvest a crop too early.</summary>
public class CropNotMatureException : FarmException
{
    public CropNotMatureException(string cropName, int daysLeft)
        : base($"{cropName} is not ready to harvest: {daysLeft} more day(s) of growth needed.")
    {
    }
}
