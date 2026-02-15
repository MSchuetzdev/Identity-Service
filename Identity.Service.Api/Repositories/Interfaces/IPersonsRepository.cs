using Identity.Service.Api.Models.Person;
using Identity.Service.Api.Models.Request.Person;

namespace Identity.Service.Api.Repositories.Interfaces;

public interface IPersonsRepository
{
    /// <summary>
    /// Creates a new Person
    /// </summary>
    /// <returns></returns>
    public Task<Person> CreateAsync(CreatePersonRequest request); 
}