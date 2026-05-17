namespace Identity.Service.Domain.Entities.BusinessHours;

public class WorkHours
{
    /// <summary>
    /// Weekday 
    /// </summary>
    public DayOfWeek Weekday { get; set; }

    /// <summary>
    /// StartTime of the day
    /// </summary>
    public TimeOnly StartTime { get; set; }

    /// <summary>
    /// Endtime of the day
    /// </summary>
    public TimeOnly EndTime { get; set; }
}