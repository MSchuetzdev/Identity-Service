namespace Identity.Service.Domain.Entities.Person.Interfaces;

/// <summary>
/// Represents a base person interface
/// </summary>
public interface IBasePerson
{
    /// <summary>
    /// Firstname of the person
    /// </summary>
    public string FirstName { get; set; }

    /// <summary>
    /// Lastname of the person
    /// </summary>
    public string LastName { get; set; } 

    /// <summary>
    /// Email of the person
    /// </summary>
    public string Email { get; set; } 

    /// <summary>
    /// Phone number of the person
    /// </summary>
    public string PhoneNumber { get; set; } 
}