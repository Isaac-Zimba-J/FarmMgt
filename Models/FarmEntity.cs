namespace FarmMgt.Models;

/// <summary>
/// Base class for everything that lives or grows on a farm.
/// Each entity owns its stock of products and its history of actions (composition).
/// </summary>
public abstract class FarmEntity : ISellable
{
    private static int _nextId = 1;

    private readonly FarmCalendar _calendar;
    private readonly Product _stock;
    private readonly List<Action> _history = new();
    private string _name = "";

    protected FarmEntity(string name, ProductType productType, FarmCalendar calendar)
    {
        Name = name;
        _calendar = calendar;
        _stock = new Product(productType, 0);
        Id = _nextId++;
    }

    public int Id { get; }

    public string Name
    {
        get => _name;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException("Name cannot be empty.");
            }
            _name = value.Trim();
        }
    }

    public ProductType ProductType => _stock.Type;

    public int StockQuantity => _stock.Quantity;

    /// <summary>Read-only view, so the history cannot be altered from outside.</summary>
    public IReadOnlyList<Action> History => _history.AsReadOnly();

    /// <summary>A short description of the current condition, used in reports.</summary>
    public abstract string Status { get; }

    /// <summary>Returns the batch this entity yields right now; it may be empty.</summary>
    public abstract Product Produce();

    /// <summary>Updates the entity when a day ends.</summary>
    public abstract void PassDay();

    /// <summary>Sells from this entity's stock of products (not the entity itself).</summary>
    public decimal Sell(int quantity)
    {
        decimal profit = _stock.Sell(quantity);
        RecordAction(ActionType.Sell, quantity);
        return profit;
    }

    /// <summary>Moves a new batch into stock and records how it was obtained.</summary>
    protected void Store(Product batch, ActionType howObtained)
    {
        _stock.Add(batch);
        RecordAction(howObtained, batch.Quantity);
    }

    protected void RecordAction(ActionType type, int quantity)
    {
        _history.Add(new Action(type, _calendar.Today, quantity));
    }

    public override string ToString() =>
        $"[{Id}] {GetType().Name,-10} {Name,-14} {Status,-24} Stock: {_stock}";
}
