namespace FarmMgt.Models;

/// <summary>
/// Everything the farm can produce, with its unit, price and handling cost.
/// The private constructor means only the products listed here can exist.
/// </summary>
public sealed class ProductType
{
    public static ProductType Milk { get; } = new("Milk", "litres", 1.50m, 0.40m);
    public static ProductType Eggs { get; } = new("Eggs", "", 0.30m, 0.05m);
    public static ProductType Wool { get; } = new("Wool", "kg", 12.00m, 3.00m);
    public static ProductType Grain { get; } = new("Grain", "kg", 0.80m, 0.20m);
    public static ProductType CornCobs { get; } = new("CornCobs", "", 0.60m, 0.15m);
    public static ProductType MixedVegetables { get; } = new("Mixed Vegetables", "kg", 2.00m, 0.50m);

    private readonly string _unit;
    private readonly decimal _sellingPrice;
    private readonly decimal _handlingCost;

    public string Name { get; }
    public decimal ProfitPerUnit => _sellingPrice - _handlingCost;

    private ProductType(string name, string unit, decimal sellingPrice, decimal handlingCost)
    {
        Name = name;
        _unit = unit;
        _sellingPrice = sellingPrice;
        _handlingCost = handlingCost;
    }

    /// <summary>For example "20 litres of Milk", or "6 Eggs" for products that are simply counted.</summary>
    public string Describe(int quantity) =>
        _unit == "" ? $"{quantity} {Name}" : $"{quantity} {_unit} of {Name}";

    public override string ToString() => Name;
}
