namespace FarmMgt.Models;

/// <summary>Quick to mature, but the yield drops each day the field is left unharvested.</summary>
public class Vegetables : Crop
{
    private const int GrowingDays = 5;
    private const int FreshKgPerPlot = 20;
    private const int MinimumKgPerPlot = 5;
    private const int KgLostPerLateDay = 2;

    public Vegetables(string name, int plots, FarmCalendar calendar)
        : base(name, ProductType.MixedVegetables, GrowingDays, plots, calendar)
    {
    }

    protected override int YieldPerPlot
    {
        get
        {
            int daysLate = DaysGrown - DaysToMaturity;
            return Math.Max(MinimumKgPerPlot, FreshKgPerPlot - daysLate * KgLostPerLateDay);
        }
    }

    public override Product Produce() => new(ProductType.MixedVegetables, CalculateYield());
}
