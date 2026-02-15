using Identity.Service.Api.Models.Person;
using Identity.Service.Api.Models.Request.Person;

namespace Identity.Service.Api.Handlers.Interfaces;

/// <summary>
/// Provides methods for handling with persons
/// </summary>
public interface IPersonsHandler
{
    /// <summary>
    /// Creates a new person
    /// </summary>
    /// <param name="request"></param>
    /// <returns></returns>
    public Task<Person> CreateAsync(CreatePersonRequest request);
}