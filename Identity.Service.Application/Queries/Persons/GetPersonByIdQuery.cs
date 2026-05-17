using System;
using System.Threading;
using System.Threading.Tasks;
using Identity.Service.Application.Common.Interfaces.Persistence;
using Identity.Service.Domain.Entities.Person;
using TimeWarp.Mediator;

namespace Identity.Service.Application.Queries.Persons;

/// <summary>
/// 
/// </summary>
public class GetPersonByIdQuery : IRequest<Person>
{
    /// <summary>
    /// Id of the person t
    /// </summary>
    public Guid PersonId { get; set; }
}

internal class GetPersonByIdQueryHandler(
    IPersonsRepository personsRepository
) : IRequestHandler<GetPersonByIdQuery, Person>
{
    public async Task<Person> Handle(GetPersonByIdQuery request, CancellationToken cancellationToken)
    {
        return await personsRepository.GetByIdAsync(request.PersonId);
    }
}