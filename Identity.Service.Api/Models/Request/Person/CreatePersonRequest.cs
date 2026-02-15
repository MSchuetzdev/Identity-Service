using Identity.Service.Api.Models.Person.Interfaces;

namespace Identity.Service.Api.Models.Request.Person;

/// <summary>
/// Represents a request model for creating a new person
/// </summary>
public class CreatePersonRequest : IBasePerson
{
    /// <inheritdoc/>>
    public string FirstName { get; set; } = "";

    /// <inheritdoc/>>
    public string LastName { get; set; } = "";

    /// <inheritdoc/>>
    public string Email { get; set; } = "";

    /// <inheritdoc/>>
    public string PhoneNumber { get; set; } = "";
}