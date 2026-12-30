namespace FarmMgt.Models;

/// <summary>Grows wool slowly: 1 kg for every 8 units of feed, so it takes two full days.</summary>
public class Sheep : Animal
{
    private const int AppetitePerDay = 4;
    private const int FeedPerKgOfWool = 8;

    public Sheep(string name, FarmCalendar calendar)
        : base(name, ProductType.Wool, AppetitePerDay, calendar)
    {
    }

    protected override int FeedPerItem => FeedPerKgOfWool;

    public override Product Produce() => new(ProductType.Wool, ReadyItems);

    public override string MakeSound() => "Baa!";
}
