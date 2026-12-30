namespace FarmMgt.Models;

/// <summary>Lays one egg for every unit of feed.</summary>
public class Chicken : Animal
{
    private const int AppetitePerDay = 2;

    public Chicken(string name, FarmCalendar calendar)
        : base(name, ProductType.Eggs, AppetitePerDay, calendar)
    {
    }

    protected override int FeedPerItem => 1;

    public override Product Produce() => new(ProductType.Eggs, ReadyItems);

    public override string MakeSound() => "Cluck cluck!";
}
