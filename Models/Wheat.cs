namespace FarmMgt.Models;

/// <summary>Slow to mature, with a steady yield of grain.</summary>
public class Wheat : Crop
{
    private const int GrowingDays = 10;
    private const int KgPerPlot = 60;

    public Wheat(string name, int plots, FarmCalendar calendar)
        : base(name, ProductType.Grain, GrowingDays, plots, calendar)
    {
    }

    protected override int YieldPerPlot => KgPerPlot;

    public override Product Produce() => new(ProductType.Grain, CalculateYield());
}
