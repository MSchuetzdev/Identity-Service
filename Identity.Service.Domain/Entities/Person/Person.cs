using System;
using Identity.Service.Domain.Entities.Person.Interfaces;

namespace Identity.Service.Domain.Entities.Person;

/// <summary>
/// Represents a Person
/// </summary>
public class Person : IBasePerson
{
    /// <summary>
    /// Id of the person
    /// </summary>
    public Guid Id { get; set; }

    /// <inheritdoc/>>
    public string FirstName { get; set; } = "";

    /// <inheritdoc/>>
    public string LastName { get; set; } = "";

    /// <inheritdoc/>>
    public string Email { get; set; } = "";

    /// <inheritdoc/>>
    public string PhoneNumber { get; set; } = "";
}