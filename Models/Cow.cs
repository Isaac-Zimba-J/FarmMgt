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

    public override Product Produce() => new(ProductType.Milk, ConvertFeed(1) * LitresPerFeedUnit);

    public override string MakeSound() => "Moo!";
}
