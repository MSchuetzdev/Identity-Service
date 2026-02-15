using Identity.Service.Api.Handlers.Interfaces;
using Identity.Service.Api.Models.Person;
using Identity.Service.Api.Models.Request.Person;
using Identity.Service.Api.Repositories.Interfaces;

namespace Identity.Service.Api.Handlers;

public class PersonsHandler(
    IPersonsRepository personsRepository
) : IPersonsHandler
{
    public async Task<Person> CreateAsync(CreatePersonRequest request)
    {
        return await personsRepository.CreateAsync(request);
    }
}