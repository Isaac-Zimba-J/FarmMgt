namespace FarmMgt.Models;

/// <summary>Yield is counted in cobs: a number of stalks per plot, with two cobs on each.</summary>
public class Corn : Crop
{
    private const int GrowingDays = 8;
    private const int StalksPerPlot = 25;
    private const int CobsPerStalk = 2;

    public Corn(string name, int plots, FarmCalendar calendar)
        : base(name, ProductType.CornCobs, GrowingDays, plots, calendar)
    {
    }

    protected override int YieldPerPlot => StalksPerPlot * CobsPerStalk;

    public override Product Produce() => new(ProductType.CornCobs, CalculateYield());
}
