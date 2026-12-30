using FarmMgt.Exceptions;

namespace FarmMgt.Models;

/// <summary>The farm's supply of animal feed.</summary>
public class FoodStore
{
    private const decimal PricePerUnit = 0.25m;
    private const int Capacity = 10_000;

    public int Quantity { get; private set; }
    public decimal TotalSpent { get; private set; }

    /// <summary>Buys food and returns what it cost.</summary>
    public decimal Buy(int amount)
    {
        if (amount <= 0)
        {
            throw new InvalidQuantityException("Food amount must be greater than 0.");
        }
        if (amount > Capacity - Quantity)
        {
            throw new InvalidQuantityException(
                $"The store only has room for {Capacity - Quantity} more unit(s).");
        }
        decimal cost = amount * PricePerUnit;
        Quantity += amount;
        TotalSpent += cost;
        return cost;
    }

    public void Take(int amount)
    {
        if (amount <= 0)
        {
            throw new InvalidQuantityException("Food amount must be greater than 0.");
        }
        if (amount > Quantity)
        {
            throw new InsufficientFoodException(amount, Quantity);
        }
        Quantity -= amount;
    }
}
