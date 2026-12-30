using FarmMgt.Exceptions;

namespace FarmMgt.Models;

/// <summary>An amount of one product, such as "20 litres of Milk".</summary>
public class Product : ISellable
{
    public ProductType Type { get; }
    public int Quantity { get; private set; }
    public bool IsEmpty => Quantity == 0;

    public Product(ProductType type, int quantity)
    {
        if (quantity < 0)
        {
            throw new ArgumentException("Product quantity cannot be negative.");
        }
        Type = type;
        Quantity = quantity;
    }

    /// <summary>Adds a freshly produced batch of the same type to this one.</summary>
    public void Add(Product batch)
    {
        if (batch.Type != Type)
        {
            throw new ArgumentException($"Cannot mix {batch.Type} with {Type}.");
        }
        Quantity += batch.Quantity;
    }

    public decimal Sell(int quantity)
    {
        if (quantity <= 0)
        {
            throw new InvalidQuantityException("Quantity to sell must be greater than 0.");
        }
        if (quantity > Quantity)
        {
            throw new InvalidQuantityException($"Cannot sell {quantity}: only {this} in stock.");
        }
        Quantity -= quantity;
        return quantity * Type.ProfitPerUnit;
    }

    public override string ToString() => Type.Describe(Quantity);
}
