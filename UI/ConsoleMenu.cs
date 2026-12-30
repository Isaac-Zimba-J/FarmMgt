using FarmMgt.Exceptions;
using FarmMgt.Models;
using FarmMgt.Services;

namespace FarmMgt.UI;

/// <summary>The text menu. It talks to the user and leaves the farm rules to the other classes.</summary>
public class ConsoleMenu
{
    private readonly InputReader _input = new();
    private readonly ReportPrinter _printer = new();
    private readonly FarmManager _manager;

    public ConsoleMenu()
    {
        Console.WriteLine("=== Farm Management System ===");
        _manager = new FarmManager(_input.ReadText("Name your farm: "));
    }

    private Farm Farm => _manager.ActiveFarm;

    public void Run()
    {
        bool running = true;
        while (running)
        {
            PrintMenu();
            int choice = _input.ReadChoice("Choose an option: ", 0, 11);
            try
            {
                running = Handle(choice);
            }
            catch (FarmException e)
            {
                Console.WriteLine($"Error: {e.Message}");
            }
        }
        Console.WriteLine("Goodbye!");
    }

    private void PrintMenu()
    {
        Console.WriteLine($"\n--- {Farm.Name} | {Farm.Calendar.Today:yyyy-MM-dd} | Food: {Farm.FoodStore.Quantity} ---");
        Console.WriteLine(" 1. Add animal            7. Sell products");
        Console.WriteLine(" 2. Add crop              8. Simulate days passing");
        Console.WriteLine(" 3. Buy food              9. Farm report");
        Console.WriteLine(" 4. Feed animal          10. Manage farms");
        Console.WriteLine(" 5. Grow crop            11. Hear the animals");
        Console.WriteLine(" 6. Harvest crop          0. Exit");
    }

    /// <summary>Runs one menu option. Returns false when the user wants to exit.</summary>
    private bool Handle(int choice)
    {
        switch (choice)
        {
            case 1: AddAnimal(); break;
            case 2: AddCrop(); break;
            case 3: BuyFood(); break;
            case 4: FeedAnimal(); break;
            case 5: GrowCrop(); break;
            case 6: HarvestCrop(); break;
            case 7: SellProducts(); break;
            case 8: SimulateDays(); break;
            case 9: _printer.PrintReport(Farm); break;
            case 10: ManageFarms(); break;
            case 11: HearAnimals(); break;
            default: return false;
        }
        return true;
    }

    private void AddAnimal()
    {
        int type = _input.ReadChoice("1. Cow  2. Chicken  3. Sheep: ", 1, 3);
        string name = _input.ReadText("Name: ");

        Animal animal = type switch
        {
            1 => new Cow(name, Farm.Calendar),
            2 => new Chicken(name, Farm.Calendar),
            _ => new Sheep(name, Farm.Calendar)
        };
        Farm.AddAnimal(animal);
        Console.WriteLine($"{animal.MakeSound()} {animal.Name} joined the farm with ID {animal.Id}.");
    }

    private void AddCrop()
    {
        int type = _input.ReadChoice("1. Wheat  2. Corn  3. Vegetables: ", 1, 3);
        string name = _input.ReadText("Field name: ");
        int plots = _input.ReadInt("Number of plots: ");

        Crop crop = type switch
        {
            1 => new Wheat(name, plots, Farm.Calendar),
            2 => new Corn(name, plots, Farm.Calendar),
            _ => new Vegetables(name, plots, Farm.Calendar)
        };
        Farm.AddCrop(crop);
        Console.WriteLine($"{crop.Name} planted with ID {crop.Id}. Ready in {crop.DaysToMaturity} days.");
    }

    private void BuyFood()
    {
        decimal cost = Farm.FoodStore.Buy(_input.ReadInt("Units of food to buy: "));
        Console.WriteLine($"Bought for ${cost:F2}.");
    }

    private void FeedAnimal()
    {
        if (NothingToShow(Farm.Animals, "animals"))
        {
            return;
        }
        Animal animal = Farm.FindAnimal(_input.ReadInt("Animal ID: "));
        int amount = _input.ReadInt($"Amount (can eat {animal.RemainingAppetite} more today): ");
        Product batch = Farm.FeedAnimal(animal.Id, amount);
        Console.WriteLine($"{animal.MakeSound()} {animal.Name} has been fed.");
        Console.WriteLine(batch.IsEmpty ? "Nothing to collect yet." : $"Collected {batch}.");
    }

    private void GrowCrop()
    {
        if (NothingToShow(Farm.Crops, "crops"))
        {
            return;
        }
        Crop crop = Farm.FindCrop(_input.ReadInt("Crop ID: "));
        Farm.GrowCrop(crop.Id, _input.ReadInt("Days of growth: "));
        Console.WriteLine(crop);
    }

    private void HarvestCrop()
    {
        if (NothingToShow(Farm.Crops, "crops"))
        {
            return;
        }
        Product batch = Farm.HarvestCrop(_input.ReadInt("Crop ID: "));
        Console.WriteLine($"Harvested {batch}. The field has been replanted.");
    }

    private void SellProducts()
    {
        if (NothingToShow(Farm.Entities, "animals or crops"))
        {
            return;
        }
        FarmEntity seller = Farm.FindEntity(_input.ReadInt("Sell products from ID: "));
        int quantity = _input.ReadInt($"Quantity ({seller.StockQuantity} in stock): ");
        Console.WriteLine($"Sold! Profit: ${Farm.SellProduct(seller.Id, quantity):F2}");
    }

    private void SimulateDays()
    {
        foreach (string line in Farm.SimulateDays(_input.ReadInt("Days to simulate: ")))
        {
            Console.WriteLine(line);
        }
        Console.WriteLine($"It is now {Farm.Calendar.Today:yyyy-MM-dd}. Crops:");
        _printer.PrintEntities(Farm.Crops);
    }

    private void ManageFarms()
    {
        foreach (Farm farm in _manager.Farms)
        {
            Console.WriteLine($"[{farm.Id}] {farm.Name,-15} Net profit: ${farm.NetProfit:F2}");
        }
        Console.WriteLine($"All farms together: ${_manager.TotalNetProfit:F2}");

        int choice = _input.ReadChoice("1. Create farm  2. Switch farm  0. Back: ", 0, 2);
        if (choice == 1)
        {
            _manager.CreateFarm(_input.ReadText("Farm name: "));
        }
        else if (choice == 2)
        {
            _manager.SwitchTo(_input.ReadInt("Farm ID: "));
        }
    }

    private void HearAnimals()
    {
        if (Farm.Animals.Count == 0)
        {
            Console.WriteLine("It is very quiet. There are no animals yet.");
        }
        foreach (Animal animal in Farm.Animals)
        {
            Console.WriteLine($"{animal.Name} says: {animal.MakeSound()}");
        }
    }

    /// <summary>Lists the entities, or says there are none and returns true.</summary>
    private bool NothingToShow(IReadOnlyList<FarmEntity> entities, string kind)
    {
        if (entities.Count == 0)
        {
            Console.WriteLine($"There are no {kind} on this farm yet.");
            return true;
        }
        _printer.PrintEntities(entities);
        return false;
    }
}
