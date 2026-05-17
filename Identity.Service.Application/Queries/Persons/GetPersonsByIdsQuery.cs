using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Identity.Service.Application.Common.Interfaces.Persistence;
using Identity.Service.Domain.Entities.Person;
using TimeWarp.Mediator;

namespace Identity.Service.Application.Queries.Persons;

/// <summary>
/// Query to retrieve persons by its ids
/// </summary>
public class GetPersonsByIdsQuery : IRequest<IEnumerable<Person>>
{
    /// <summary>
    /// Ids of person retrieve
    /// </summary>
    public List<Guid> PersonIds { get; set; } = new List<Guid>();
}

internal class GetPersonsByIdsQueryHandler(
    IPersonsRepository personsRepository
) : IRequestHandler<GetPersonsByIdsQuery, IEnumerable<Person>>
{
    public async Task<IEnumerable<Person>> Handle(GetPersonsByIdsQuery request, CancellationToken cancellationToken)
    {
        return await personsRepository.GetByIdsAsync(request.PersonIds);
    }
}