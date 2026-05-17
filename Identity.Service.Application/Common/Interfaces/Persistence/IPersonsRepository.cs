using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Identity.Service.Application.Commands;
using Identity.Service.Application.Commands.Persons;
using Identity.Service.Domain.Entities.Person;

namespace Identity.Service.Application.Common.Interfaces.Persistence;

public interface IPersonsRepository
{
    /// <summary>
    /// Creates a new Person
    /// </summary>
    /// <returns></returns>
    public Task<Person> CreateAsync(CreatePersonCommand command); 
    
    /// <summary>
    /// Gets an Person by its id
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    public Task<Person> GetByIdAsync(Guid id);
    
    /// <summary>
    /// Get Persons by given ids
    /// </summary>
    /// <param name="ids"></param>
    /// <returns></returns>
    public Task<IEnumerable<Person>> GetByIdsAsync(List<Guid> ids);
}