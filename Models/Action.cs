namespace FarmMgt.Models;

/// <summary>One read-only entry in an entity's history.</summary>
public class Action
{
    public ActionType ActionType { get; }
    public DateTime Date { get; }
    public int Quantity { get; }

    public Action(ActionType actionType, DateTime date, int quantity)
    {
        ActionType = actionType;
        Date = date;
        Quantity = quantity;
    }

    public override string ToString() => $"{Date:yyyy-MM-dd}  {ActionType,-8} x{Quantity}";
}
