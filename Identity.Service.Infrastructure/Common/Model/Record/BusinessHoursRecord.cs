using System;

namespace Identity.Service.Infrastructure.Common.Model.Record;

/// <summary>
/// Represents a record of businessHours how the databse entries will be selected 
/// </summary>
public class BusinessHoursRecord
{
    /// <summary>
    /// Id of the database entry
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// Id of the organization the business hours a valid for
    /// </summary>
    public Guid OrganizationId { get; set; }

    /// <summary>
    /// Weekday on which the business hours are valid
    /// </summary>
    public DayOfWeek WeekDay { get; set; }

    /// <summary>
    /// StartTime on wich the day started 
    /// </summary>
    public TimeOnly StartTime { get; set; }

    /// <summary>
    /// Endtime on wich the day ended 
    /// </summary>
    public TimeOnly EndTime { get; set; }
}