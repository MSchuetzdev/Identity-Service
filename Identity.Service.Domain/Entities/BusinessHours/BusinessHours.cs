namespace Identity.Service.Domain.Entities.BusinessHours;

/// <summary>
/// Represents the BusinessHours Model
/// </summary>
public class BusinessHours
{
    /// <summary>
    /// Id of the organization the businessHours are valid for 
    /// </summary>
    public Guid OrganizationId { get; set; }

    /// <summary>
    /// Weekday 
    /// </summary>
    public DayOfWeek Weekday { get; set; }

    /// <summary>
    /// Working hours of the day
    /// </summary>
    public List<WorkHours> WorkHours { get; set; } = new List<WorkHours>();
}