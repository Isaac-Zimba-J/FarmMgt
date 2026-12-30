namespace FarmMgt.Models;

/// <summary>The simulated date of one farm, shared by everything on that farm.</summary>
public class FarmCalendar
{
    public DateTime Today { get; private set; }

    public FarmCalendar(DateTime startDate)
    {
        Today = startDate.Date;
    }

    public void AdvanceOneDay()
    {
        Today = Today.AddDays(1);
    }
}
