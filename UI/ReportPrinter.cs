using FarmMgt.Models;
using FarmMgt.Services;
// System.Action has the same name.
using Action = FarmMgt.Models.Action;

namespace FarmMgt.UI;

/// <summary>Prints farm information to the console.</summary>
public class ReportPrinter
{
    public void PrintReport(Farm farm)
    {
        Console.WriteLine($"\n========== FARM REPORT: {farm.Name} ==========");
        Console.WriteLine($"Date: {farm.Calendar.Today:yyyy-MM-dd}   Food in store: {farm.FoodStore.Quantity} units");

        Console.WriteLine("\n--- Animals ---");
        PrintEntities(farm.Animals, withHistory: true);

        Console.WriteLine("\n--- Crops ---");
        PrintEntities(farm.Crops, withHistory: true);

        Console.WriteLine("\n--- Transactions ---");
        if (farm.Transactions.Count == 0)
        {
            Console.WriteLine("(none)");
        }
        foreach (Transaction transaction in farm.Transactions)
        {
            Console.WriteLine(transaction);
        }

        Console.WriteLine("\n--- Money ---");
        Console.WriteLine($"Profit from sales: ${farm.SalesProfit:F2}");
        Console.WriteLine($"Spent on food:     ${farm.FoodStore.TotalSpent:F2}");
        Console.WriteLine($"Net profit:        ${farm.NetProfit:F2}");
    }

    public void PrintEntities(IReadOnlyList<FarmEntity> entities, bool withHistory = false)
    {
        if (entities.Count == 0)
        {
            Console.WriteLine("(none)");
        }
        foreach (FarmEntity entity in entities)
        {
            Console.WriteLine(entity);
            if (withHistory)
            {
                foreach (Action action in entity.History)
                {
                    Console.WriteLine($"      {action}");
                }
            }
        }
    }
}
