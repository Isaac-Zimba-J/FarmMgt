using FarmMgt.Exceptions;
using FarmMgt.Models;

namespace FarmMgt.Services;

/// <summary>One farm: its animals, crops, food store, calendar and sales records.</summary>
public class Farm
{
    private const int MaxSimulatedDays = 365;
    private static int _nextId = 1;

    private readonly List<Animal> _animals = new();
    private readonly List<Crop> _crops = new();
    private readonly List<Transaction> _transactions = new();

    public Farm(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Farm name cannot be empty.");
        }
        Name = name.Trim();
        Id = _nextId++;
    }

    public int Id { get; }
    public string Name { get; }
    public FarmCalendar Calendar { get; } = new(DateTime.Today);
    public FoodStore FoodStore { get; } = new();

    public IReadOnlyList<Animal> Animals => _animals.AsReadOnly();
    public IReadOnlyList<Crop> Crops => _crops.AsReadOnly();
    public IReadOnlyList<Transaction> Transactions => _transactions.AsReadOnly();

    /// <summary>All animals and crops together.</summary>
    public IReadOnlyList<FarmEntity> Entities => _animals.Concat<FarmEntity>(_crops).ToList();

    /// <summary>Total profit from selling products, before the cost of animal food.</summary>
    public decimal SalesProfit => _transactions.Sum(transaction => transaction.Profit);

    public decimal NetProfit => SalesProfit - FoodStore.TotalSpent;

    public void AddAnimal(Animal animal) => _animals.Add(animal);

    public void AddCrop(Crop crop) => _crops.Add(crop);

    public Product FeedAnimal(int animalId, int amount)
    {
        Animal animal = FindAnimal(animalId);
        animal.Feed(amount, FoodStore);
        return animal.CollectProduct();
    }

    public void GrowCrop(int cropId, int days) => FindCrop(cropId).Grow(days);

    public Product HarvestCrop(int cropId) => FindCrop(cropId).Harvest();

    /// <summary>Sells an entity's product, records the transaction and returns the profit.</summary>
    public decimal SellProduct(int entityId, int quantity)
    {
        FarmEntity entity = FindEntity(entityId);
        decimal profit = entity.Sell(quantity);
        _transactions.Add(new Transaction(
            Calendar.Today, entity.Name, entity.ProductType, quantity, profit));
        return profit;
    }

    /// <summary>
    /// Lets time pass. Each day the animals are fed automatically, their products are
    /// collected and every crop grows by one day. Returns a log of what happened.
    /// </summary>
    public List<string> SimulateDays(int days)
    {
        if (days <= 0 || days > MaxSimulatedDays)
        {
            throw new InvalidQuantityException($"Days must be between 1 and {MaxSimulatedDays}.");
        }

        var log = new List<string>();
        for (int day = 0; day < days; day++)
        {
            foreach (Animal animal in _animals)
            {
                log.Add($"{Calendar.Today:yyyy-MM-dd}  {FeedAutomatically(animal)}");
            }
            foreach (FarmEntity entity in Entities)
            {
                entity.PassDay();
            }
            Calendar.AdvanceOneDay();
        }
        return log;
    }

    /// <summary>One hungry animal must not stop the simulation, so failures are reported, not thrown.</summary>
    private string FeedAutomatically(Animal animal)
    {
        int amount = animal.RemainingAppetite;
        if (amount == 0)
        {
            return $"{animal.Name} was already full.";
        }
        try
        {
            animal.Feed(amount, FoodStore);
            Product batch = animal.CollectProduct();
            return $"{animal.Name} ate {amount} unit(s)" + (batch.IsEmpty ? "." : $" and gave {batch}.");
        }
        catch (InsufficientFoodException e)
        {
            return $"WARNING: {animal.Name} went hungry. {e.Message}";
        }
    }

    public Animal FindAnimal(int id) => FindById(_animals, id, "animal");

    public Crop FindCrop(int id) => FindById(_crops, id, "crop");

    public FarmEntity FindEntity(int id) => FindById(Entities, id, "animal or crop");

    private static T FindById<T>(IEnumerable<T> entities, int id, string kind) where T : FarmEntity =>
        entities.FirstOrDefault(entity => entity.Id == id) ?? throw new EntityNotFoundException(kind, id);
}
