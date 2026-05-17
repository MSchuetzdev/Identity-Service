using System.Threading;
using System.Threading.Tasks;
using Identity.Service.Application.Common.Interfaces.Persistence;
using Identity.Service.Domain.Entities.Person;
using Identity.Service.Domain.Entities.Person.Interfaces;
using TimeWarp.Mediator;

namespace Identity.Service.Application.Commands.Persons;

/// <summary>
/// Command for creating a person
/// </summary>
public class CreatePersonCommand : IBasePerson, IRequest<Person>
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

internal class CreatePersonCommandHandler(IPersonsRepository personsRepository)
    : IRequestHandler<CreatePersonCommand, Person>
{

    public async Task<Person> Handle(CreatePersonCommand request, CancellationToken cancellationToken)
    {
        return await personsRepository.CreateAsync(request);
    }
}