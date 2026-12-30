using FarmMgt.Exceptions;

namespace FarmMgt.Models;

/// <summary>A field of one crop. It must mature before harvest and is replanted afterwards.</summary>
public abstract class Crop : FarmEntity
{
    private const int MaxPlots = 100;
    private const int MaxGrowDays = 365;

    private int _plots;

    protected Crop(string name, ProductType productType, int daysToMaturity, int plots, FarmCalendar calendar)
        : base(name, productType, calendar)
    {
        DaysToMaturity = daysToMaturity;
        Plots = plots;
    }

    public int DaysToMaturity { get; }

    public int DaysGrown { get; private set; }

    public bool IsMature => DaysGrown >= DaysToMaturity;

    public int Plots
    {
        get => _plots;
        set
        {
            if (value <= 0 || value > MaxPlots)
            {
                throw new InvalidQuantityException($"Number of plots must be between 1 and {MaxPlots}.");
            }
            _plots = value;
        }
    }

    public override string Status =>
        (IsMature ? "READY" : $"Day {DaysGrown}/{DaysToMaturity}") + $", {Plots} plot(s)";

    /// <summary>How much one plot yields if harvested now. Only used for mature crops.</summary>
    protected abstract int YieldPerPlot { get; }

    /// <summary>Grows the crop by one day.</summary>
    public void Grow()
    {
        DaysGrown++;
    }

    /// <summary>Tends the crop for several days at once.</summary>
    public void Grow(int days)
    {
        if (days <= 0 || days > MaxGrowDays)
        {
            throw new InvalidQuantityException($"Days to grow must be between 1 and {MaxGrowDays}.");
        }
        for (int day = 0; day < days; day++)
        {
            Grow();
        }
        RecordAction(ActionType.Grow, days);
    }

    /// <summary>Harvests the field into stock, then replants it.</summary>
    public Product Harvest()
    {
        if (!IsMature)
        {
            throw new CropNotMatureException(Name, DaysToMaturity - DaysGrown);
        }
        Product batch = Produce();
        Store(batch, ActionType.Harvest);
        DaysGrown = 0;
        return batch;
    }

    /// <summary>Yield for the whole field; an immature crop yields nothing.</summary>
    protected int CalculateYield() => IsMature ? Plots * YieldPerPlot : 0;

    public override void PassDay()
    {
        Grow();
    }
}
