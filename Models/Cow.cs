namespace FarmMgt.Models;

/// <summary>Gives 2 litres of milk for every unit of feed.</summary>
public class Cow : Animal
{
    private const int AppetitePerDay = 10;
    private const int LitresPerFeedUnit = 2;

    public Cow(string name, FarmCalendar calendar)
        : base(name, ProductType.Milk, AppetitePerDay, calendar)
    {
    }

    protected override int FeedPerItem => 1;

    public override Product Produce() => new(ProductType.Milk, ReadyItems * LitresPerFeedUnit);

    public override string MakeSound() => "Moo!";
}
