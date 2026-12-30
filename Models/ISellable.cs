using FarmMgt.Exceptions;

namespace FarmMgt.Models;

/// <summary>Anything that can be sold for a profit.</summary>
public interface ISellable
{
    /// <summary>Sells the given quantity and returns the profit made.</summary>
    /// <exception cref="InvalidQuantityException">
    /// The quantity is not positive or exceeds the stock.
    /// </exception>
    decimal Sell(int quantity);
}
