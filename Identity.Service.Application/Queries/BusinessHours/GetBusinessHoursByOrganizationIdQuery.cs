using System;
using System.Threading;
using System.Threading.Tasks;
using TimeWarp.Mediator;

namespace Identity.Service.Application.Queries.BusinessHours;

public class GetBusinessHoursByOrganizationIdQuery : IRequest<Domain.Entities.BusinessHours.BusinessHours>
{
    public Guid OrganizationId { get; set; }
}

internal class GetBusinessHoursByOrganizationIdQueryHandler()
    : IRequestHandler<GetBusinessHoursByOrganizationIdQuery, Domain.Entities.BusinessHours.BusinessHours>
{
    public Task<Domain.Entities.BusinessHours.BusinessHours> Handle(GetBusinessHoursByOrganizationIdQuery request,
        CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }
}