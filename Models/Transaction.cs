namespace FarmMgt.Models;

/// <summary>A read-only record of one sale.</summary>
public class Transaction
{
    public DateTime Date { get; }
    public string SellerName { get; }
    public ProductType ProductType { get; }
    public int Quantity { get; }
    public decimal Profit { get; }

    public Transaction(DateTime date, string sellerName, ProductType productType, int quantity, decimal profit)
    {
        Date = date;
        SellerName = sellerName;
        ProductType = productType;
        Quantity = quantity;
        Profit = profit;
    }

    public override string ToString() =>
        $"{Date:yyyy-MM-dd}  {SellerName,-14} sold {ProductType.Describe(Quantity)}, profit ${Profit:F2}";
}
