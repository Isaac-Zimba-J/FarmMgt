using FarmMgt.Exceptions;

namespace FarmMgt.Services;

/// <summary>Manages several farms and remembers which one is currently in use.</summary>
public class FarmManager
{
    private readonly List<Farm> _farms = new();

    public FarmManager(string firstFarmName)
    {
        ActiveFarm = new Farm(firstFarmName);
        _farms.Add(ActiveFarm);
    }

    public Farm ActiveFarm { get; private set; }

    public IReadOnlyList<Farm> Farms => _farms.AsReadOnly();

    public decimal TotalNetProfit => _farms.Sum(farm => farm.NetProfit);

    /// <summary>Creates a farm and makes it the active one.</summary>
    public void CreateFarm(string name)
    {
        ActiveFarm = new Farm(name);
        _farms.Add(ActiveFarm);
    }

    public void SwitchTo(int farmId)
    {
        ActiveFarm = _farms.FirstOrDefault(farm => farm.Id == farmId)
            ?? throw new EntityNotFoundException("farm", farmId);
    }
}
