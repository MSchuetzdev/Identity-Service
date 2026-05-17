using Identity.Service.Application.Common.Interfaces.Persistence;
using NUnit.Framework.Legacy;

namespace Identity.Service.IntegrationTests.Persistence.BusinessHours;

public class BusinessHoursRepositoryTests
{
    [Theory]
    public async Task GetBusinessHoursByOrganizationId_ShouldReturnBusinessHours()
    {
        var organizationId = Guid.Parse("f9bfe06a-940e-4885-8e39-d7a76d914676");

        var res = await new ApplicationFactory()
            .GetScopedService<IBusinessHoursRepository>()
            .GetBusinessHoursByOrganizationIdAsync(organizationId);


        ClassicAssert.NotNull(res);
    }
}