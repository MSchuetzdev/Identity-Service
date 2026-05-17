using Dapper;
using Identity.Service.Application.Common.Interfaces.Persistence;
using Identity.Service.Domain.Entities.BusinessHours;
using Identity.Service.Infrastructure.Common.Interfaces;
using Identity.Service.Infrastructure.Common.Model.Record;

namespace Identity.Service.Infrastructure.Persistence.BusinessHours;

public class BusinessHoursRepository(ISqlConnectionProvider sqlConnectionProvider) : IBusinessHoursRepository
{
    /// <summary>
    /// Base method to select businessHours from database
    /// </summary>
    /// <param name="sqlFilter"></param>
    /// <param name="param"></param>
    /// <returns></returns>
    public async Task<IEnumerable<Domain.Entities.BusinessHours.BusinessHours>> GetAsync(string sqlFilter, object param)
    {
        const string baseQuery = """
                                 SELECT id,
                                        organization_id,
                                        weekday,
                                        start_time,
                                        end_time
                                 FROM organization_business_hours
                                 WHERE id IN (SELECT id FROM TempOrganizationBusinessHours)
                                 """;

        await using var connection = await sqlConnectionProvider.GetConnection();

        var businessHours = new List<Domain.Entities.BusinessHours.BusinessHours>();

        var records =
            (await connection.QueryAsync<BusinessHoursRecord>(sqlFilter + baseQuery, param))
            .GroupBy(x => x.OrganizationId).ToDictionary(x => x.Key, x => x.GroupBy(elem => elem.WeekDay).ToList());

        foreach (var record in records)
        {
            if (records.ContainsKey(record.Key))
            {
            }
        }


        return businessHours;
    }

    public async Task<IEnumerable<Domain.Entities.BusinessHours.BusinessHours>> GetBusinessHoursByOrganizationIdAsync(
        Guid organizationId)
    {
        const string sqlFilter = """
                                 CREATE TEMP TABLE TempOrganizationBusinessHours (id uuid PRIMARY KEY);

                                 INSERT INTO TempOrganizationBusinessHours (id)
                                 SELECT id FROM organization_business_hours
                                 WHERE organization_id = :OrganizationId;
                                 """;

        object param = new { OrganizationId = organizationId };

        return await GetAsync(sqlFilter, param);
    }
}