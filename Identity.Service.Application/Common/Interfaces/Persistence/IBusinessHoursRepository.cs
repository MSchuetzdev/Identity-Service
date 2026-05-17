using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Identity.Service.Domain.Entities.BusinessHours;

namespace Identity.Service.Application.Common.Interfaces.Persistence;

/// <summary>
/// Provides Methods to interact with BusinessHours in database
/// </summary>
public interface IBusinessHoursRepository
{
    /// <summary>
    /// Retrieves business hours for a specific organization
    /// </summary>
    /// <param name="organizationId"></param>
    /// <returns></returns>
    public Task<IEnumerable<BusinessHours>> GetBusinessHoursByOrganizationIdAsync(Guid organizationId);
}