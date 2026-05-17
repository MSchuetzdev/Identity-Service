using Identity.Service.Application.Common.Interfaces.Persistence;
using Identity.Service.Infrastructure.Common.Interfaces;
using Identity.Service.Infrastructure.Persistence;
using Identity.Service.Infrastructure.Persistence.BusinessHours;
using Identity.Service.Infrastructure.Persistence.Person;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Identity.Service.Infrastructure;

public static class ConfigureServices
{
    public static void AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        // Add Sql connection provider to services
        services.AddSingleton<ISqlConnectionProvider, SqlConnectionProvider>();

        // Add repositories
        services.AddSingleton<IBusinessHoursRepository, BusinessHoursRepository>();
        services.AddSingleton<IPersonsRepository, PersonsRepository>();
    }
}