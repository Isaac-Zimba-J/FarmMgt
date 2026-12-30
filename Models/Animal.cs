using FarmMgt.Exceptions;

namespace FarmMgt.Models;

/// <summary>An animal turns the food it eats into a product.</summary>
public abstract class Animal : FarmEntity
{
    private readonly int _dailyAppetite;
    private int _eatenToday;
    private int _unusedFeed; // eaten, but not yet turned into a product

    protected Animal(string name, ProductType productType, int dailyAppetite, FarmCalendar calendar)
        : base(name, productType, calendar)
    {
        _dailyAppetite = dailyAppetite;
    }

    public int RemainingAppetite => _dailyAppetite - _eatenToday;

    public override string Status => $"Eaten today: {_eatenToday}/{_dailyAppetite}";

    public abstract string MakeSound();

    /// <summary>Feeds the animal from the store. Nothing changes if an exception is thrown.</summary>
    public void Feed(int amount, FoodStore foodStore)
    {
        if (amount <= 0)
        {
            throw new InvalidQuantityException("Feed amount must be greater than 0.");
        }
        if (amount > RemainingAppetite)
        {
            throw new InvalidQuantityException(
                $"{Name} can only eat {RemainingAppetite} more unit(s) today.");
        }
        foodStore.Take(amount);
        _eatenToday += amount;
        _unusedFeed += amount;
        RecordAction(ActionType.Feed, amount);
    }

    /// <summary>Collects whatever the animal has produced and puts it in stock.</summary>
    public Product CollectProduct()
    {
        Product batch = Produce();
        _unusedFeed %= FeedPerItem;
        if (!batch.IsEmpty)
        {
            Store(batch, ActionType.Collect);
        }
        return batch;
    }

    /// <summary>Units of feed needed to make one item of product.</summary>
    protected abstract int FeedPerItem { get; }

    /// <summary>Items the uncollected feed is enough for. CollectProduct keeps the remainder.</summary>
    protected int ReadyItems => _unusedFeed / FeedPerItem;

    public override void PassDay()
    {
        _eatenToday = 0;
    }
}
